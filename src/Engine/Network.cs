using static System.Math;
namespace Vertente;

public partial class World
{
    static bool Channel(Stroke s) => s.Tool is "Rio" or "Lago" && s.WaterSettings is { Grade: true, Underground: false };
    // Combine footprints on the same terrain. The closest, lowest channel wins material ties.
    WaterPlan Network(List<List<Stroke>> groups, CancellationToken ct)
    {
        var p = new WaterPlan(Map.Length, P.Sea) { Adaptive = true };
        var sources = groups.OrderBy(g => System.Text.Json.JsonSerializer.Serialize(g.Select(s => s with { Pass = 0 })), StringComparer.Ordinal).ToArray();
        var owners = new int[Map.Length]; p.Sources = sources.Select(g => g[0]).ToArray(); p.Owner = owners;
        var lakes = new bool[Map.Length];
        for (int k = 0; k < sources.Length; k++)
        {
            var a = Corridor(sources[k], ct); if (a.Error != null) { p.Error = a.Error; return p; }
            p.Protected += a.Protected;
            for (int i = 0; i < Map.Length; i++)
            {
                if (a.Mask[i] != 2) continue;
                lakes[i] |= sources[k][0].Tool == "Lago";
                if (P.Ocean != null && Map[i].Plain && Map[i].H < Map[i].Water)
                {
                    a.Floor[i] = (short)Max(-64, Map[i].H - (a.Surface[i] - a.Floor[i])); a.Surface[i] = (short)Map[i].Water;
                }
                int d = a.Surface[i] - a.Floor[i], prev = p.Surface[i] - p.Floor[i];
                if (p.Mask[i] == 0 || d > prev) owners[i] = k;
                p.Surface[i] = p.Mask[i] == 0 ? a.Surface[i] : Min(p.Surface[i], a.Surface[i]);
                p.Floor[i] = (short)Max(P.Ocean == null ? -60 : -64, p.Surface[i] - Max(prev, d)); p.Mask[i] = 2;
            }
        }
        var q = new PriorityQueue<int, int>();
        void Adj(int i, Action<int> visit) { if (i >= N) visit(i - N); if (i + N < Map.Length) visit(i + N); if (i % N != 0) visit(i - 1); if (i % N != N - 1) visit(i + 1); }
        // Round interior corners only where two separate channels touch.
        if (sources.Length > 1)
        {
            for (int pass = 0; pass < 3; pass++)
            {
                var widen = new List<(int i, int a, int b)>();
                for (int i = N + 1; i < Map.Length - N - 1; i++)
                {
                    if (p.Mask[i] != 0 || i % N == 0 || i % N == N - 1) continue;
                    int a = -1, b = -1;
                    Adj(i, j => { if (p.Mask[j] != 2) return; if (a < 0) a = j; else if (owners[j] != owners[a]) b = j; });
                    if (b < 0) continue;
                    var s = p.Sources[owners[a]]; var t = p.Sources[owners[b]];
                    if (!Within(s.Area, i % N - N / 2, i / N - N / 2) || !Within(t.Area, i % N - N / 2, i / N - N / 2)) continue;
                    if (pass >= Min(s.Radius, t.Radius) / 2) continue;
                    int water = Min(p.Surface[a], p.Surface[b]); if (water - 1 < Max(s.Min, t.Min) || Map[i].H > Min(s.Max, t.Max) || Map[i].H < water) continue;
                    widen.Add((i, a, b));
                }
                foreach (var (i, a, b) in widen) { p.Mask[i] = 2; owners[i] = owners[(i % N + i / N) % 2 == 0 ? a : b]; p.Surface[i] = Min(p.Surface[a], p.Surface[b]); p.Floor[i] = (short)(p.Surface[i] - 1); }
            }
        }
        // Propagate a lower outlet through connected water. A lake is one horizontal pool.
        var fixedY = new int[Map.Length];
        for (int i = 0; i < Map.Length; i++) if (p.Mask[i] == 2) { fixedY[i] = p.Surface[i] * 4; q.Enqueue(i, fixedY[i]); }
        while (q.TryDequeue(out int i, out int y))
        {
            if (y != fixedY[i]) continue;
            Adj(i, j =>
            {
                if (p.Mask[j] != 2) return; int cap = y + (lakes[i] && lakes[j] ? 0 : 1);
                if (fixedY[j] <= cap) return; fixedY[j] = cap; q.Enqueue(j, cap); cap = (int)Round(cap / 4d);
                p.Floor[j] = (short)Max(P.Ocean == null ? -60 : -64, p.Floor[j] + cap - p.Surface[j]); p.Surface[j] = (short)cap;
            });
        }
        // Limit the bed step where widths change, without deepening the entire shallow arm.
        for (int i = 0; i < Map.Length; i++) if (p.Mask[i] == 2) q.Enqueue(i, -p.Floor[i]);
        while (q.TryDequeue(out int i, out int neg))
        {
            if (-neg != p.Floor[i]) continue;
            Adj(i, j =>
            {
                if (p.Mask[j] != 2) return; int bed = Min(p.Surface[j] - 1, -neg - 1);
                if (p.Floor[j] >= bed) return; p.Floor[j] = (short)bed; q.Enqueue(j, -bed);
            });
        }
        // Least excavation satisfying the local bank grade. Stop at the original slope.
        var cost = new int[Map.Length]; Array.Fill(cost, int.MaxValue); var dist = new ushort[Map.Length];
        for (int i = 0; i < Map.Length; i++) if (p.Mask[i] == 2)
        {
            p.Wet++; p.MinLevel = Min(p.MinLevel, p.Surface[i]); p.MaxLevel = Max(p.MaxLevel, p.Surface[i]);
            cost[i] = 100 * p.Surface[i]; q.Enqueue(i, cost[i]);
        }
        while (q.TryDequeue(out int i, out int v))
        {
            if (v != cost[i]) continue; if ((i & 1023) == 0) ct.ThrowIfCancellationRequested();
            var s = p.Sources[owners[i]]; var cfg = s.WaterSettings!;
            Adj(i, j =>
            {
                if (p.Mask[j] == 2) return;
                var c = Map[j]; if (c.Water > c.H) return;
                int n = dist[i] + 1; int next = v + (n == 1 ? 0 : Clamp(cfg.Slope, 5, 100));
                if (next >= cost[j]) return;
                int h = Min(c.H, (int)Round(next * .01));
                if (n > cfg.Bank && h >= c.H) return;
                if (!Within(s.Area, j % N - N / 2, j / N - N / 2) || Min(h, c.H) < s.Min || c.H > s.Max) { p.Protected++; return; }
                cost[j] = next; dist[j] = (ushort)n; owners[j] = owners[i]; p.Mask[j] = (byte)(n <= cfg.Bank ? 1 : 3);
                p.Floor[j] = (short)h; p.Surface[j] = p.Surface[i]; p.Reach = Max(p.Reach, n + s.Radius);
                q.Enqueue(j, next);
            });
        }
        for (int i = 0; i < Map.Length; i++) if (p.Mask[i] != 0)
        {
            if (p.Mask[i] != 2) p.Bank++;
            p.Lower = Max(p.Lower, Map[i].H - p.Floor[i]); p.Raise = Max(p.Raise, p.Floor[i] - Map[i].H);
        }
        return p;
    }
    public WaterPlan PreviewNetwork(Stroke[] marks, CancellationToken ct)
    {
        if (!Channel(marks[0])) return PlanWater(marks, ct);
        var project = P.Copy(); project.Strokes.AddRange(marks);
        var copy = new World(project, ct); copy.Generate(null, "Edição");
        var p = copy.lastNetwork!; p.Wet = p.Bank = p.Lower = p.Raise = 0;
        for (int i = 0; i < Map.Length; i++)
        {
            var a = Map[i]; var b = copy.Map[i]; if (a.H == b.H && a.Water == b.Water && a.Top == b.Top) p.Mask[i] = 0;
            else
            {
                if (p.Mask[i] == 0) p.Mask[i] = 3; if (p.Mask[i] == 2) p.Wet++; else p.Bank++;
                p.Lower = Max(p.Lower, a.H - b.H); p.Raise = Max(p.Raise, b.H - a.H);
            }
        }
        return p;
    }
    WaterPlan? lastNetwork;
}
