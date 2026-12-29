using static System.Math;
namespace Vertente;

public partial class World
{
    public Dictionary<int, (int Y, string Material)> Bridges { get; } = [];
    WaterPlan Corridor(IReadOnlyList<Stroke> marks, CancellationToken ct)
    {
        var s = marks[0]; var cfg = s.WaterSettings!;
        bool road = s.Tool == "Estrada", lake = s.Tool == "Lago";
        int limit = cfg.Global ? P.Sea : cfg.Level ?? P.Sea;
        int r = Clamp(s.Radius, 1, 180), bank = Clamp(cfg.Bank, 1, 64), depth = Clamp(cfg.Depth, 1, 16);
        double grade = Clamp(cfg.Slope, 5, 100) * .01;
        var plan = new WaterPlan(Map.Length, limit) { Adaptive = true };
        int Ground(Cell c) => c.BeforeWater ?? c.H;
        var path = marks.Where(m => m.X >= -N / 2 && m.X < N / 2 && m.Z >= -N / 2 && m.Z < N / 2).ToArray();
        if (path.Length == 0) { plan.Error = "Traçado fora do mapa."; return plan; }
        if (!road && limit <= -60) { plan.Error = "Escolha um plano acima de −59 para caber o leito."; return plan; }
        int Height(Stroke p) { var c = At(p.X, p.Z); return road ? Max(c.H, c.Water + 1) : Max(-59, Min(limit, c.Water > c.H ? c.Water : Ground(c))); }
        if (!road && Height(path[0]) < Height(path[^1])) Array.Reverse(path);
        var profile = path.Select(p => (double)Height(p)).ToArray();
        double Step(int k) => Max(1, Sqrt(Pow(path[k].X - path[k - 1].X, 2) + Pow(path[k].Z - path[k - 1].Z, 2))) * grade;
        if (road)
        {
            // Midpoint of the upper and lower grade envelopes balances cut and fill.
            var upper = (double[])profile.Clone();
            for (int k = 1; k < path.Length; k++) { upper[k] = Max(upper[k], upper[k - 1] - Step(k)); profile[k] = Min(profile[k], profile[k - 1] + Step(k)); }
            for (int k = path.Length - 2; k >= 0; k--) { upper[k] = Max(upper[k], upper[k + 1] - Step(k + 1)); profile[k] = Min(profile[k], profile[k + 1] + Step(k + 1)); }
            for (int k = 0; k < path.Length; k++) profile[k] = (profile[k] + upper[k]) * .5;
        }
        else
        {
            for (int k = 1; k < path.Length; k++) profile[k] = Min(profile[k], profile[k - 1]);
            for (int k = path.Length - 2; k >= 0; k--) profile[k] = Min(profile[k], profile[k + 1] + Step(k + 1));
        }
        var owner = new int[Map.Length]; Array.Fill(owner, -1);
        for (int k = 0; k < path.Length; k++) owner[Index(path[k].X, path[k].Z)] = k;
        int D(int i, int k) { if (k < 0) return int.MaxValue; int x = i % N - N / 2 - path[k].X, z = i / N - N / 2 - path[k].Z; return s.Square ? Max(x * x, z * z) : x * x + z * z; }
        for (int dir = 1; dir >= -1; dir -= 2) for (int i = dir > 0 ? 0 : Map.Length - 1; (uint)i < Map.Length; i += dir)
        {
            if ((i & 8191) == 0) ct.ThrowIfCancellationRequested();
            int best = D(i, owner[i]); if (best == 0) continue;
            void Try(int j) { int dt = D(i, owner[j]); if (dt < best) { best = dt; owner[i] = owner[j]; } }
            if ((i - dir) / N == i / N && (uint)(i - dir) < Map.Length) Try(i - dir);
            int up = i - dir * N; if ((uint)up < Map.Length) { Try(up); if (i % N > 0) Try(up - 1); if (i % N < N - 1) Try(up + 1); }
        }
        int basin = (int)profile.Min();
        if (lake) for (int i = 0; i < Map.Length; i++) if (D(i, owner[i]) <= (r + 1) * (r + 1))
        {
            var c = Map[i]; basin = Min(basin, Max(-59, c.Water > c.H ? c.Water : Ground(c)));
        }
        for (int i = 0; i < Map.Length; i++)
        {
            if ((i & 8191) == 0) ct.ThrowIfCancellationRequested();
            var c = Map[i]; int k = owner[i]; if (k < 0) continue;
            double d = Sqrt(D(i, k)) - r; bool core = d < 0;
            int original = road ? c.H : Ground(c);
            int top = lake ? basin : (int)Round(profile[k]);
            if (!road && !lake && c.Water <= c.H) top = Max(-59, Min(top, original));
            if (road && c.Water > c.H) top = Max(top, c.Water + 1);
            int delta = original - top; double span = Max(bank, 1.5 * Abs(delta) / grade);
            if (d >= span) continue;
            if (!core && c.Water > c.H) continue;
            double t = Clamp(d / span, 0, 1);
            int cut = road || !core ? 0 : Max(1, Min(depth, (int)Round(-d * grade)));
            int h = Clamp(top - cut + (int)Round(delta * t * t * (3 - 2 * t)), -60, 295);
            if (!core && h == original && (road || d >= bank)) continue;
            if (!Within(s.Area, i % N - N / 2, i / N - N / 2) || Min(original, h) < s.Min || Max(original, h) > s.Max) { plan.Protected++; continue; }
            plan.Mask[i] = (byte)(core ? 2 : road || d >= bank ? 3 : 1); plan.Surface[i] = (short)top; plan.Floor[i] = (short)h;
            if (core) { plan.Wet++; plan.MinLevel = Min(plan.MinLevel, top); plan.MaxLevel = Max(plan.MaxLevel, top); } else plan.Bank++;
            plan.Reach = Max(plan.Reach, (int)Ceiling(d + r)); plan.Raise = Max(plan.Raise, h - original); plan.Lower = Max(plan.Lower, original - h);
        }
        if (plan.Wet == 0 && plan.Protected == 0) plan.Error = "O percurso não alcança colunas editáveis.";
        return plan;
    }
    void ApplyCorridor(Stroke s, WaterPlan plan)
    {
        if (plan.Error != null) throw new InvalidDataException(plan.Error);
        var cfg = s.WaterSettings!; bool road = s.Tool == "Estrada";
        for (int i = 0; i < Map.Length; i++)
        {
            if (plan.Mask[i] == 0) continue;
            ref var c = ref Map[i]; int x = i % N - N / 2, z = i / N - N / 2, h = plan.Floor[i], top = plan.Surface[i];
            bool core = plan.Mask[i] == 2;
            if (road)
            {
                if (!core) { if (!c.Road && c.Water <= c.H) { c.H = h; c.BeforeWater = null; } continue; }
                string surface = Pick(s.RoadMix, s.Material, x, z, 159); c.Road = true; c.Trees = 0; c.Edited = true;
                if (c.Water > c.H) { Bridges[i] = (Max(c.Water + (surface is "sand" or "gravel" ? 2 : 1), h), surface); continue; }
                c.H = h; c.Top = surface; c.BeforeWater = null; continue;
            }
            if (plan.Owner != null) { s = plan.Sources![plan.Owner[i]]; cfg = s.WaterSettings!; }
            if (core && c.Road)
            {
                var mat = Bridges.TryGetValue(i, out var deck) ? deck.Material : c.Top;
                Bridges[i] = (top + (mat is "sand" or "gravel" ? 2 : 1), mat);
            }
            c.BeforeWater ??= c.H; c.H = h; c.TransitionOnly = plan.Mask[i] == 3;
            if (!core && c.Road) continue;
            if (c.TransitionOnly) continue;
            c.Water = core ? top : -65; c.River = core && !road && s.Tool == "Rio"; c.Trees = 0;
            c.Top = core ? Pick(cfg.BedMix, cfg.Bed, x, z, 154) : Pick(cfg.BankMix, cfg.Shore, x, z, 155);
            if (core) c.Biome = "river";
        }
    }
}
