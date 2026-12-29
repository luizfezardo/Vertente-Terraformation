using static System.Math;
namespace Vertente;

public sealed class WaterPlan(int length, int level)
{
    public bool Adaptive; public Stroke[]? Sources; public int[]? Owner;
    public int Level => level;
    public short[] Surface { get; } = new short[length];
    public int MinLevel = 320, MaxLevel = -65;
    public short[] Floor { get; } = new short[length];
    public byte[] Mask { get; } = new byte[length];
    public int Wet, Bank, Reach, Raise, Lower, Protected;
    public string? Error;
}
public partial class World
{
    // For each row take the lower envelope of squared distances to the nearest
    // stroke point in each column. This keeps wide margins circular even on plateaus.
    void Euclidean(float[] distances, CancellationToken ct)
    {
        for (int i = N; i < distances.Length; i++) distances[i] = Min(distances[i], distances[i - N] + 1);
        for (int i = distances.Length - N - 1; i >= 0; i--) distances[i] = Min(distances[i], distances[i + N] + 1);
        int[] site = new int[N]; float[] value = new float[N], boundary = new float[N];
        for (int offset = 0; offset < distances.Length; offset += N)
        {
            ct.ThrowIfCancellationRequested();
            int last = -1;
            for (int x = 0; x < N; x++)
            {
                float v = distances[offset + x]; if (!float.IsFinite(v)) continue;
                float height = v * v + x * x, left = float.NegativeInfinity;
                while (last >= 0)
                {
                    left = (height - value[last]) / (2 * (x - site[last]));
                    if (left > boundary[last]) break;
                    last--;
                }
                ++last; boundary[last] = last == 0 ? float.NegativeInfinity : left; site[last] = x; value[last] = height;
            }
            if (last < 0) continue;
            int k = 0;
            for (int x = 0; x < N; x++)
            {
                while (k < last && boundary[k + 1] <= x) k++;
                distances[offset + x] = MathF.Sqrt(value[k] + x * x - 2 * x * site[k]);
            }
        }
    }
    // Distance to the complete stroke, never to the most recently carved bed.
    public WaterPlan PlanWater(IReadOnlyList<Stroke> marks, CancellationToken ct)
    {
        var s = marks[0]; var cfg = s.WaterSettings!; if (Channel(s)) return Network([marks.ToList()], ct); if (cfg.Grade) return Corridor(marks, ct);
        int top = cfg.Global ? P.Sea : cfg.Level ?? P.Sea;
        int lo = Max(Vertical.MinGround, s.Min), hi = Min(Vertical.MaxGround, s.Max);
        var plan = new WaterPlan(Map.Length, top);
        WaterPlan Fail(string text) { plan.Error = text; return plan; }
        if (top <= lo || top > hi) return Fail("O plano não cabe na faixa Y. Amplie a faixa ou mude o plano para deixar espaço para o leito.");
        int radius = Clamp(s.Radius, 1, 180), bank = Clamp(cfg.Bank, 1, 64), depth = Clamp(cfg.Depth, 1, 16);
        double grade = Clamp(cfg.Slope, 5, 100) * .01;
        if (top - depth < lo) return Fail("A profundidade atravessa o limite inferior. Reduza a profundidade ou eleve a cota.");
        var dist = new float[Map.Length]; Array.Fill(dist, float.PositiveInfinity);
        foreach (var m in marks) if (m.X >= -N / 2 && m.X < N / 2 && m.Z >= -N / 2 && m.Z < N / 2) dist[Index(m.X, m.Z)] = 0;
        float diagonal = 1;
        if (!s.Square) Euclidean(dist, ct);
        else
            for (int sign = 1; sign >= -1; sign -= 2) for (int i = sign == 1 ? 0 : dist.Length - 1; (uint)i < dist.Length; i += sign)
            {
                if ((i & 8191) == 0) ct.ThrowIfCancellationRequested();
                int j = i - sign * N; bool left = sign > 0 ? i % N > 0 : i % N < N - 1;
                if (left) dist[i] = Min(dist[i], dist[i - sign] + 1);
                if ((uint)j >= dist.Length) continue;
                dist[i] = Min(dist[i], dist[j] + 1);
                if (left) dist[i] = Min(dist[i], dist[j - sign] + diagonal);
                if (sign > 0 ? i % N < N - 1 : i % N > 0) dist[i] = Min(dist[i], dist[j + sign] + diagonal);
            }
        for (int i = 0; i < Map.Length; i++)
        {
            if ((i & 8191) == 0) ct.ThrowIfCancellationRequested();
            ref var c = ref Map[i]; int original = c.BeforeWater ?? c.H;
            double d = dist[i] - radius;
            int offset = original - top;
            double span = Max(bank, 1.5 * Abs(offset) / grade);
            if (d >= span) continue;
            bool channel = d < 0;
            if (c.Road || original < lo || original > hi || !Within(s.Area, i % N - N / 2, i / N - N / 2))
            {
                if (channel) plan.Protected++;
                continue;
            }
            if (!channel && c.H < c.Water && c.Water == top) continue;
            double t = Clamp(d / span, 0, 1);
            int cut = channel ? Max(1, Min(depth, (int)Round(-d * grade, MidpointRounding.AwayFromZero))) : 0;
            int floor = top - cut + (int)Round(offset * t * t * (3 - 2 * t));
            if (!channel && d < 1) floor = top;
            if (!channel && d >= bank && floor == original) continue;
            if (!channel && d >= bank && c.H < c.Water) continue;
            plan.Mask[i] = (byte)(channel ? 2 : d < bank ? 1 : 3); plan.Floor[i] = (short)floor;
            if (channel) plan.Wet++; else plan.Bank++;
            plan.Reach = Max(plan.Reach, (int)Ceiling(dist[i]));
            plan.Raise = Max(plan.Raise, floor - original); plan.Lower = Max(plan.Lower, original - floor);
        }
        if (plan.Wet == 0) return Fail("Nenhum bloco editável. Confira o laço, as estradas e a faixa Y do piso.");
        for (int i = 0; i < Map.Length; i++)
        {
            if (plan.Mask[i] == 0) continue;
            bool Conflict(int j)
            {
                if (plan.Mask[j] != 0) return false;
                var a = Map[j];
                if (plan.Mask[i] == 2 && Max(a.H, a.Water) < top) return true;
                int old = Map[i].BeforeWater ?? Map[i].H;
                return Abs(plan.Floor[i] - a.H) > Max(1, Abs(old - a.H) + 1) && Abs(plan.Floor[i] - old) > 1;
            }
            if (i % N > 0 && Conflict(i - 1) || i % N < N - 1 && Conflict(i + 1) || i >= N && Conflict(i - N) || i < Map.Length - N && Conflict(i + N))
                return Corridor(marks, ct);
        }
        return plan;
    }
    void ApplyWater(List<Stroke> marks, Hydro cfg)
    {
        var plan = PlanWater(marks, options.CancellationToken); if (plan.Adaptive) { ApplyCorridor(marks[0], plan); return; }
        if (plan.Error != null) throw new InvalidDataException(plan.Error);
        for (int i = 0; i < Map.Length; i++)
        {
            if (plan.Mask[i] == 0) continue;
            ref var c = ref Map[i]; bool wet = plan.Mask[i] == 2; int x = i % N - N / 2, z = i / N - N / 2;
            if (plan.Mask[i] == 3) { c.BeforeWater ??= c.H; c.TransitionOnly = true; c.H = plan.Floor[i]; continue; }
            c.TransitionOnly = false;
            c.BeforeWater ??= c.H; c.H = plan.Floor[i]; c.Water = wet ? plan.Level : -65; c.River = wet && marks[0].Tool == "Rio"; c.Trees = 0;
            c.Top = wet ? Pick(cfg.BedMix, cfg.Bed, x, z, 154) : Pick(cfg.BankMix, cfg.Shore, x, z, 155);
            if (wet) c.Biome = "river"; else if (c.Biome == "river") c.Biome = "plains";
        }
    }
}
