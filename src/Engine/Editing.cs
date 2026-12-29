using static System.Math;
namespace Vertente;

public partial class World
{

    string[]? layers;
    void Replay()
    {
        if (P.Ocean != null)
        {
            var (b, f, w) = Project.Resolve(P.Ocean); layers = b;
            var islands = P.Strokes.Where(s => s.Tool == "Gerar área" && s.Area != null).ToArray();
            Rows((x, z) => { if (islands.Any(a => Within(a.Area, x, z))) return; Map[Index(x, z)] = new Cell { Plain = true, H = f, Water = w, Top = b[f + 64], Elevation = f, Biome = "ocean", Heat = P.Heat, Wet = P.Wet, Flow = 1 }; });
        }
        else if (P.Blank)
        {
            var areas = P.Strokes.Where(s => s.Tool == "Gerar área" && s.Area != null).ToArray();
            int y = Clamp(P.BaseY, -60, 295);
            Rows((x, z) =>
            {
                if (areas.Any(a => Within(a.Area, x, z))) return;
                Map[Index(x, z)] = new Cell { Plain = true, H = y, Elevation = y, Top = P.BaseTop, Biome = P.BaseBiome, Water = -65, Heat = P.Heat, Wet = P.Wet, Flow = 1 };
            });
        }
        for (int i = 0; i < P.Strokes.Count;)
        {
            var s = P.Strokes[i];
            if (Channel(s))
            {
                List<List<Stroke>> network = [];
                int end = i; for (int j = i; j < P.Strokes.Count; j++) { var item = P.Strokes[j]; if (Channel(item)) end = j; else if (item.Tool is not ("Vegetação" or "Bioma" or "Material" or "Minério" or "Apagar veio" or "Estrada")) break; }
                var other = new List<Stroke>();
                while (i <= end)
                {
                    if (!Channel(P.Strokes[i])) { other.Add(P.Strokes[i++]); continue; }
                    var first = P.Strokes[i]; int startIndex = i++;
                    while (i < P.Strokes.Count && P.Strokes[i].Pass == first.Pass && P.Strokes[i].Tool == first.Tool && Channel(P.Strokes[i])) i++;
                    network.Add(P.Strokes.GetRange(startIndex, i - startIndex));
                }
                lastNetwork = Network(network, options.CancellationToken); ApplyCorridor(s, lastNetwork);
                for (int j = 0; j < other.Count;) { var a = other[j]; if (a.Tool == "Estrada" && a.WaterSettings?.Grade == true) { int from = j++; while (j < other.Count && other[j].Pass == a.Pass && other[j].Tool == a.Tool) j++; if (P.RoadsEnabled) ApplyCorridor(a, Corridor(other.GetRange(from, j - from), options.CancellationToken)); } else { Paint(a); j++; } }
                continue;
            }
            if (s.Tool == "Gerar área") { i++; continue; }
            if (s.Tool == "Estrada" && s.WaterSettings?.Grade == true)
            {
                int from = i++; while (i < P.Strokes.Count && P.Strokes[i].Pass == s.Pass && P.Strokes[i].Tool == s.Tool) i++;
                if (P.RoadsEnabled) ApplyCorridor(s, Corridor(P.Strokes.GetRange(from, i - from), options.CancellationToken)); continue;
            }
            if (s.Tool is "Rio" or "Lago" or "Suavizar")
            {
                int first = i++;
                while (i < P.Strokes.Count && P.Strokes[i].Tool == s.Tool && P.Strokes[i].Pass == s.Pass) i++;
                Sculpt(P.Strokes.GetRange(first, i - first)); continue;
            }
            if (s.Tool != "Estrada") { Paint(s); i++; continue; }
            int start = i; List<int> heights = [];
            while (i < P.Strokes.Count && P.Strokes[i].Tool == "Estrada" && P.Strokes[i].WaterSettings?.Grade != true)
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
                c.Edited = true; switch (s.Tool)
                {
                    case "Elevar": case "Baixar": c.BeforeWater = null; c.H = Limit(c.H + (s.Tool == "Elevar" ? 1 : -1) * (int)Round(k * s.Power / 10)); break;
                    case "Nivelar": c.BeforeWater = null; c.H = Limit((int)Round(c.H + (s.Power - c.H) * k)); break;

                    case "Estrada": c.Road = true; c.Trees = 0; c.Top = Pick(s.RoadMix, s.Material, x, z, 159); c.H = Limit(Max(c.Water, (int)Round(c.H + (h - c.H) * k))); break;
                    case "Vegetação": if (!c.Road && (c.BeforeWater == null || c.TransitionOnly) && c.H >= c.Water && !c.River) { c.Trees = s.Power; c.Plant = s; if (s.ForestData == null && c.H >= c.Water) c.Top = "grass_block"; } break;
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
    public string Block(int x, int y, int z)
    {
        ref var c = ref Map[Index(x, z)]; int depth = c.H - y;
        if (c.Road && Bridges.TryGetValue(Index(x, z), out var span))
        {
            if (span.Y == y) return span.Material;
            if (span.Y == y + 1 && span.Material is "sand" or "gravel") return "oak_planks";
        }
        if (depth < 0) return y <= c.Water ? "water" : y <= Canopy[Index(x, z)] && Flora.TryGetValue(Key(x, y, z), out var tree) ? tree : "air";
        if (y == -64 && (!c.Plain || layers == null)) return "bedrock"; if (depth == 0) return BuriedRock.GetValueOrDefault(Index(x, z), c.Top);
        if (c.TunnelTop is int roof && y <= roof && y > c.TunnelBottom) return "water";
        if (c.TunnelBottom == y) return c.Lining ?? "stone";
        if (c.TunnelTop + 1 == y) return "stone";
        if (!c.Plain && !Advanced && depth < 4) return c.Top == "sand" ? "sandstone" : "dirt";
        if (!c.Plain && Advanced && Density(x, y, z, c) < 0 && !Sealed(x, y, z)) return y < -48 ? "water" : "air";
        if (!c.Plain && !Advanced && P.Caves && !Sealed(x, y, z) && y > -60 && depth > 7 && Abs(Noise(x / 24d, z / 24d, 91, y / 16d)) < .115 && Abs(Noise(x / 29d, z / 29d, 92, y / 18d)) < .2) return y < -48 ? "water" : "air";
        string rock = c.Plain && layers != null ? (y <= P.BaseY ? layers[y + 64] : P.BaseSoil) : c.Plain ? (depth < Clamp(P.Nature.EspessuraSolo, 1, 32) ? P.BaseSoil : P.BaseRock) : Advanced ? Lithology(x, y, z, depth) : y < 0 ? "deepslate" : ((int)(y + 12 * Noise(x / 44d, z / 44d, 99) + 20) / 9 % 8) switch { 1 => "granite", 4 => "andesite", 6 => "diorite", _ => "stone" };
        if (c.Plain && layers != null && rock is "water" or "air" or "bedrock") return rock;
        for (var deposit = c.Deposits; deposit != null; deposit = deposit.Next)
            if (deposit.Brush is Stroke s && y >= s.Min && y <= s.Max && depth >= s.Depth && depth <= s.MaxDepth && (s.Host == "*" || s.Host == rock))
            {
                double size = Max(1, s.Size), v = Noise(x / size, z / size, 123, y / size * 1.6);
                if (Abs(v) < .003 * deposit.Amount && Noise(x / size, z / size, 124, y / size) > 0.22) return (y < 0 ? "deepslate_" : "") + s.Material;
            }
        return rock;
    }
}
