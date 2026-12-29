using static System.Math;
namespace Vertente;

public partial class World
{
    static bool Within(int[]? poly, int x, int z)
    {
        if (poly == null || poly.Length < 6) return true;
        bool inside = false;
        for (int i = 0, j = poly.Length - 2; i < poly.Length; j = i, i += 2)
            if ((poly[i + 1] > z) != (poly[j + 1] > z) && x < (poly[j] - poly[i]) * (double)(z - poly[i + 1]) / (poly[j + 1] - poly[i + 1]) + poly[i]) inside = !inside;
        return inside;
    }
    // Rasterize the union before touching the surface, so overlapping stamps never add depth.
    bool Sealed(int x, int y, int z)
    {
        if (!subsurface) return false;
        for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { var c = At(x + a, z + b); if (c.TunnelBottom - 1 <= y && y <= c.TunnelTop + 1) return true; }
        return false;
    }
    bool subsurface;
    void Sculpt(List<Stroke> points)
    {
        var s = points[0]; bool smooth = s.Tool == "Suavizar", lake = s.Tool == "Lago";
        var cfg = s.WaterSettings ?? new Hydro(Clamp(s.Power / 10, 1, 12));
        if (!smooth && cfg.Adapt && !cfg.Underground) { ApplyWater(points, cfg); return; }
        int radius = Clamp(s.Radius, 1, 180), bank = smooth ? 0 : Clamp(cfg.Bank, 1, 64), reach = radius + bank;
        int lo = Max(Vertical.MinGround, s.Min), hi = Min(Vertical.MaxGround, s.Max);
        if (lo >= hi) return;
        var distance = new Dictionary<int, double>();
        foreach (var p in points)
        {
            options.CancellationToken.ThrowIfCancellationRequested();
            for (int z = Max(-N / 2, p.Z - reach); z <= Min(N / 2 - 1, p.Z + reach); z++)
                for (int x = Max(-N / 2, p.X - reach); x <= Min(N / 2 - 1, p.X + reach); x++)
                {
                    int dx = x - p.X, dz = z - p.Z, i = Index(x, z);
                    double d = s.Square ? Max(Abs(dx), Abs(dz)) : Sqrt(dx * dx + dz * dz);
                    if (d >= reach || Map[i].Road || Map[i].H < lo || Map[i].H > hi || distance.GetValueOrDefault(i, double.PositiveInfinity) <= d || !Within(s.Area, x, z)) continue;
                    distance[i] = d;
                }
        }
        if (smooth)
        {
            var result = new List<(int, int)>();
            foreach (var (i, d) in distance)
            {
                int x = i % N - N / 2, z = i / N - N / 2, h = Map[i].H;
                double sum = 0, weights = 0, sigma = 2 + (.01 * (100 - s.Preserve)) * 30;
                for (int dz = -2; dz <= 2; dz++) for (int dx = -2; dx <= 2; dx++)
                {
                    int diff = At(x + dx, z + dz).H - h;
                    double weight = Exp(-.32 * (dx * dx + dz * dz) - diff * diff / (2 * sigma * sigma));
                    sum += weight * diff; weights += weight;
                }
                double change = Clamp(sum / weights, -4, 4) * s.Power * .01 * Min(1, 2 * (1 - d / radius));
                result.Add((i, Clamp(h + (int)Round(change), lo, hi)));
            }
            foreach (var (i, h) in result) Map[i].H = h;
            return;
        }
        int depth = Clamp(cfg.Depth, 1, 16);
        var anchor = At(s.X, s.Z);
        int level = Clamp(cfg.Global ? P.Sea : cfg.Level ?? anchor.BeforeWater ?? anchor.H, lo + 1, hi);
        var changes = new Dictionary<int, (int Floor, int Surface, bool Wet)>();
        double grade = Clamp(cfg.Slope, 5, 100) * .01;
        foreach (var (i, d) in distance)
        {
            ref Cell c = ref Map[i]; int original = c.BeforeWater ?? c.H;
            if (c.BeforeWater == null && c.Water > c.H) continue;
            // Reject incompatible lake levels instead of slicing a mountain to meet them.
            int water = lake || cfg.Global || cfg.Level != null ? level : original;
            if (cfg.Underground) { if (d < radius && original >= water + 3 && water - depth >= lo && At(i % N - N / 2 - 1, i / N - N / 2).H > water + 1 && At(i % N - N / 2 + 1, i / N - N / 2).H > water + 1 && At(i % N - N / 2, i / N - N / 2 - 1).H > water + 1 && At(i % N - N / 2, i / N - N / 2 + 1).H > water + 1 && i % N > 0 && i % N < N - 1 && i >= N && i < Map.Length - N) { subsurface = true; c.TunnelTop = water; c.TunnelBottom = water - depth; c.Lining = Pick(cfg.BedMix, cfg.Bed, i % N - N / 2, i / N - N / 2, 154); } continue; }
            int offset = water - original;
            if (Abs(offset) > Min(6, bank * grade) || water <= lo || water > hi) continue;
            double edge = Clamp((reach - d) / bank, 0, 1);
            double fade = edge * edge * (3 - 2 * edge);
            int target = original + (int)Round(offset * fade);
            int cut = (int)Round(Min(depth, Max(0, radius - d) * grade), MidpointRounding.AwayFromZero);
            if (c.BeforeWater != null && c.Water > c.H && cut == 0) continue;
            int floor = Clamp(target - cut, lo, hi);
            if (cut == 0 && d >= reach - 0.5) continue;
            changes[i] = (floor, water, cut > 0);
        }
        // Limit added relief across selection edges, roads and cliffs.
        int Base(int i) => Map[i].BeforeWater ?? Map[i].H;
        IEnumerable<int> Neighbors(int i)
        {
            if (i % N > 0) yield return i - 1; if (i % N < N - 1) yield return i + 1;
            if (i >= N) yield return i - N; if (i < Map.Length - N) yield return i + N;
        }
        var queue = new Queue<int>(changes.Keys);
        while (queue.TryDequeue(out int i))
        {
            if ((queue.Count & 2047) == 0) options.CancellationToken.ThrowIfCancellationRequested();
            var target = changes[i]; int delta = target.Floor - Base(i), bounded = delta;
            foreach (int j in Neighbors(i))
            {
                int neighbor = changes.TryGetValue(j, out var other) ? other.Floor - Base(j) : Map[j].H - Base(j);
                if (delta < 0) bounded = Max(bounded, Min(0, neighbor - 1));
                else bounded = Min(bounded, Max(0, neighbor + 1));
            }
            if (bounded == delta) continue;
            changes[i] = (Base(i) + bounded, target.Surface, target.Wet);
            foreach (int j in Neighbors(i)) if (changes.ContainsKey(j)) queue.Enqueue(j);
        }
        foreach (var (i, v) in changes)
        {
            ref Cell c = ref Map[i];
            c.BeforeWater ??= c.H; c.H = v.Floor;
            bool wet = v.Wet && v.Floor < v.Surface && v.Surface - v.Floor <= depth;
            c.Top = wet ? Pick(cfg.BedMix, cfg.Bed, i % N - N / 2, i / N - N / 2, 154) : Pick(cfg.BankMix, cfg.Shore, i % N - N / 2, i / N - N / 2, 155);
            c.Water = wet ? v.Surface : -65;
            c.Trees = 0; c.River = !lake && wet;
            if (wet) c.Biome = "river";
        }
    }
}




