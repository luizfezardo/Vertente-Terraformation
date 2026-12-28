using static System.Math;
namespace Vertente;

public partial class World
{

    void Replay()
    {
        for (int i = 0; i < P.Strokes.Count;)
        {
            var s = P.Strokes[i];
            if (s.Tool is "Rio" or "Lago" or "Suavizar")
            {
                int first = i++;
                while (i < P.Strokes.Count && P.Strokes[i].Tool == s.Tool && P.Strokes[i].Pass == s.Pass) i++;
                Sculpt(P.Strokes.GetRange(first, i - first)); continue;
            }
            if (s.Tool != "Estrada") { Paint(s); i++; continue; }
            int start = i; List<int> heights = [];
            while (i < P.Strokes.Count && P.Strokes[i].Tool == "Estrada")
            {
                var point = P.Strokes[i++]; var cell = At(point.X, point.Z); heights.Add(Max(cell.Water, cell.H));
            }
            for (int j = 0; j < heights.Count; j++)
            {
                int lo = Max(0, j - 3), hi = Min(heights.Count - 1, j + 3);
                Paint(P.Strokes[start + j], (int)Round(heights.GetRange(lo, hi - lo + 1).Average()));
            }
        }
    }
    public void Paint(Stroke s, int? target = null)
    {
        options.CancellationToken.ThrowIfCancellationRequested();
        if (s.Tool is "Rio" or "Lago" or "Suavizar") { Sculpt([s]); return; }
        int r = s.Radius, h = target ?? At(s.X, s.Z).H;
        for (int z = Max(-N / 2, s.Z - r); z <= Min(N / 2 - 1, s.Z + r); z++)
            for (int x = Max(-N / 2, s.X - r); x <= Min(N / 2 - 1, s.X + r); x++)
            {
                if (s.Area is { Length: >= 6 } poly) { bool inside = false; for (int i = 0, j = poly.Length - 2; i < poly.Length; j = i, i += 2) { if ((poly[i + 1] > z) != (poly[j + 1] > z) && x < (poly[j] - poly[i]) * (double)(z - poly[i + 1]) / (poly[j + 1] - poly[i + 1]) + poly[i]) inside = !inside; } if (!inside) continue; }
                int dx = x - s.X, dz = z - s.Z; double d = (s.Square ? Max(Abs(dx), Abs(dz)) : Sqrt(dx * dx + dz * dz)) / Max(1d, r);
                if (d > 1) continue; ref var c = ref Map[Index(x, z)];
                float k = (float)Min(1, (1.04 - d) * 3);
                int Limit(int a) => Clamp(a, Max(-60, s.Min), Min(295, s.Max));
                if (s.Tool == "Estrada" && !P.RoadsEnabled) continue; if (s.Tool == "Minério")
                {
                    if (!P.OreEnabled) continue; if (s.Pass > 0) k = (float)Clamp((1 - d) / Max(.001, s.Soft * .01), 0, 1);
                    c.Deposits = AddDeposit(c.Deposits, s, k * s.Power); c.Ore = s; c.Weight = c.Deposits.Amount; continue;
                }
                if (s.Tool == "Apagar veio") { c.Deposits = null; c.Ore = null; c.Weight = 0; continue; }
                if (c.H < s.Min || c.H > s.Max) continue;
                switch (s.Tool)
                {
                    case "Elevar": case "Baixar": c.BeforeWater = null; c.H = Limit(c.H + (s.Tool == "Elevar" ? 1 : -1) * (int)Round(k * s.Power / 10)); break;
                    case "Nivelar": c.BeforeWater = null; c.H = Limit((int)Round(c.H + (s.Power - c.H) * k)); break;

                    case "Estrada": c.Road = true; c.Trees = 0; c.Top = s.Material; c.H = Limit(Max(c.Water, (int)Round(c.H + (h - c.H) * k))); break;
                    case "Vegetação": if (!c.Road) { c.Trees = s.Power; c.Plant = s; if (c.H >= c.Water) c.Top = "grass_block"; } break;
                    case "Bioma": c.Biome = s.Material; break;
                    case "Material": c.Top = s.Material; break;

                }
            }
    }
    public Dictionary<int, string> Flora = new();
    int Key(int x, int y, int z) => Index(x, z) + (y + 64) * N * N;
    static Deposit AddDeposit(Deposit? first, Stroke s, float amt)
    {
        Deposit? old = null;
        Deposit? Strip(Deposit? v) { if (v == null) return null; if (v.Brush.Material == s.Material) { old = v; return v.Next; } return v with { Next = Strip(v.Next) }; }
        var rest = Strip(first); float total = old?.Amount ?? 0;
        if (s.Pass == 0) return new(s, amt, amt, rest);
        if (old?.Brush.Pass == s.Pass) { total -= old.Delta; amt = Max(amt, old.Delta); }
        return new(s, Min(200, total + amt), amt, rest);
    }
    void Forest()
    {
        Flora.Clear(); if (!P.ForestEnabled) return; long seed = P.TreeSeed ?? P.Seed + 211;
        for (int z = -N / 2 + 2; z < N / 2 - 2; z++) for (int x = -N / 2 + 2; x < N / 2 - 2; x++)
        {
            if (x == 0) options.CancellationToken.ThrowIfCancellationRequested(); var c = At(x, z); uint a = Hash(seed, x, z);
            if (c.Road || c.H < c.Water || c.Top != "grass_block" || a % (c.Plant == null ? 3000u : 650u) >= c.Trees) continue;
            bool ok = true;
            for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++)
            {
                var v = At(x + i, z + j); if (v.Road || Abs(c.H - v.H) > 3 || Flora.ContainsKey(Key(x + i, v.H + 1, z + j))) ok = false;
            }
            if (!ok) continue; int h = 5 + (int)(a % 3); string kind = c.Biome == "taiga" ? "spruce" : c.Biome == "jungle" ? "jungle" : a % 5 == 1 ? "birch" : "oak";
            if (c.Plant is Stroke plant)
            {
                if (plant.Material == "Personalizada") { h = 8; kind = "oak"; for (int j = -1; j <= 1; j += 2) Flora[Key(x + j, c.H + 5, z)] = "oak_log"; }
                else if (plant.Material is "spruce" or "birch" or "oak" or "cherry" or "jungle" or "acacia" or "dark_oak" or "mangrove") kind = plant.Material;
            }
            for (int t = h - 2; t <= h + 1; t++) for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++)
                if (i * i + j * j <= (t >= h ? 2 : 5) && c.H + t > At(x + i, z + j).H) Flora.TryAdd(Key(x + i, c.H + t, z + j), kind + "_leaves");
            for (int t = 1; t <= h; t++) Flora[Key(x, c.H + t, z)] = kind + "_log";
        }
    }
    public string Block(int x, int y, int z)
    {
        ref var c = ref Map[Index(x, z)]; int depth = c.H - y;
        if (depth < 0) return y <= c.Water ? "water" : depth >= -11 && Flora.TryGetValue(Key(x, y, z), out var tree) ? tree : "air";
        if (y == -64) return "bedrock"; if (depth == 0) return c.Top;
        if (depth < 4) return c.Top == "sand" ? "sandstone" : "dirt";
        if (P.Caves && y > -60 && depth > 7 && Abs(Noise(x / 24d, z / 24d, 91, y / 16d)) < .115 && Abs(Noise(x / 29d, z / 29d, 92, y / 18d)) < .2) return y < -48 ? "water" : "air";
        string rock = y < 0 ? "deepslate" : ((int)(y + 12 * Noise(x / 44d, z / 44d, 99) + 20) / 9 % 8) switch { 1 => "granite", 4 => "andesite", 6 => "diorite", _ => "stone" };
        for (var deposit = c.Deposits; deposit != null; deposit = deposit.Next)
            if (deposit.Brush is Stroke s && y >= s.Min && y <= s.Max && depth >= s.Depth && depth <= s.MaxDepth && (s.Host == "*" || s.Host == rock))
            {
                double size = Max(1, s.Size), v = Noise(x / size, z / size, 123, y / size * 1.6);
                if (Abs(v) < .003 * deposit.Amount && Noise(x / size, z / size, 124, y / size) > 0.22) return (y < 0 ? "deepslate_" : "") + s.Material;
            }
        return rock;
    }
}





