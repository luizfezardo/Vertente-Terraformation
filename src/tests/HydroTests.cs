using Vertente;
using static Reader;
using static System.Math;
class HydroTests
{
    static void Safety()
    {
        var p = new Project { N = 64, Relief = 0, Sea = 0, Land = 100, Flow = 0, Erosion = false, ForestEnabled = false };
        var s = new Stroke("Lago", 0, 0, 14, 100, "sand", -64, 319, Pass: 1, WaterSettings: new Hydro(5, 8, 60, 98, "clay", "grass_block"));
        var w = new World(p).Generate();
        w.Paint(s); Check(w.At(0, 0).H == 93 && w.At(0, 0).Water == 98);
        for (int n = 0; n < 20; n++) w.Paint(s);
        Check(w.At(0, 0).H == 93 && w.At(0, 0).Water == 98);
        var other = new World(p).Generate(); other.Paint(s with { WaterSettings = new Hydro(Level: -40) }); Check(other.At(0, 0).H == 100);
        other.Paint(s with { Tool = "Estrada", Material = "cobblestone", Radius = 2 }); other.Paint(s); Check(other.At(0, 0).Road && other.At(0, 0).H == 100 && other.At(0, 0).Top == "cobblestone");
        foreach (int y in new[] { -58, 295 })
        {
            var test = new World(p).Generate(); for (int i = 0; i < test.Map.Length; i++) { test.Map[i].H = y; test.Map[i].Water = -65; }
            test.Paint(s with { WaterSettings = new Hydro(16, 5, 100) }); Check(test.At(0, 0).H >= -60 && test.At(0, 0).Water == y);
            Check(test.Block(0, -64, 0) == "bedrock" && test.Block(0, 319, 0) == "air");
        }
        var plateau = new World(p).Generate(); plateau.Paint(s with { Tool = "Suavizar" }); Check(plateau.Map.All(c => c.H == 100));
        Console.WriteLine("OK: patamar, leito repetido, limites de Y, estrada e nível manual");
    }
    public static void Run(string path)
    {
        foreach (var shape in new[] { "Plano", "Montanha", "Degrau" })
            foreach (var tool in new[] { "Rio", "Lago", "Suavizar" })
            {
                var p = new Project { N = 64, Name = shape + tool, Height = new byte[4096], Sea = 0, Flow = 0, Erosion = false, ForestEnabled = false, Caves = false, FixedSeed = true };
                for (int i = 0; i < 4096; i++)
                {
                    int x = i % 64 - 32, z = i / 64 - 32;
                    int h = shape == "Plano" ? 110 : shape == "Montanha" ? 180 - (int)(Sqrt(x * x + z * z) * .55) : x < 8 ? 110 : 165;
                    p.Height[i] = (byte)(h + (tool == "Suavizar" && x == 0 && z == 0 ? 5 : 0));
                }
                var before = new World(p).Generate();
                var brush = new Stroke(tool, 0, 0, 10, 100, "gravel", -64, 319, Pass: 1, WaterSettings: new Hydro(4, 6, 60, null, "clay", "sand"), Preserve: 70);
                if (tool == "Rio") for (int x = -14; x <= 14; x++) p.Strokes.Add(brush with { X = x }); else p.Strokes.Add(brush);
                var w = new World(p).Generate();
                int wet = 0, min = 0, max = 0, jump = 0;
                for (int i = 0; i < 4096; i++)
                {
                    var cell = w.Map[i]; int x = i % 64 - 32, z = i / 64 - 32;
                    int delta = cell.H - before.Map[i].H; min = Min(min, delta); max = Max(max, delta);
                    if (Abs(z) >= 16 || Abs(x) >= 30) Check(cell.Equals(before.Map[i]));
                    if (cell.Water > cell.H) { wet++; Check(cell.Water - cell.H <= 4 && cell.Top == "clay"); }
                    Check(cell.H >= -60 && cell.H <= 295);
                    if (i % 64 > 0) jump = Max(jump, Abs(delta - (w.Map[i - 1].H - before.Map[i - 1].H)));
                    if (i >= 64) jump = Max(jump, Abs(delta - (w.Map[i - 64].H - before.Map[i - 64].H)));
                }
                Console.WriteLine($"{shape} {tool}: delta {min}..{max}, salto adicional {jump}, água {wet}, centro {before.At(0, 0).H}->{w.At(0, 0).H}");
                if (tool == "Suavizar") { Check(min < 0 && min >= -4 && wet == 0); Check(w.At(0, 0).H < before.At(0, 0).H); }
                else { Check(jump <= 1 && wet > 0 && min >= -7); if (shape == "Plano") { Check(w.At(0, 0).Water - w.At(0, 0).H == 4); Check(w.At(0, 12).Top == "sand"); } }
                var dest = path + "-" + shape + tool; Store.Save(dest + ".vertente", p);
                var cached = new SurfaceCache().Build(Store.Load(dest + ".vertente"), default, _ => { }); Check(w.Map.SequenceEqual(cached.Map));
                new Java1201().Save(w, dest); Reader.Verify(dest, w);
            }
        Safety();
        var q = new Project { RegionalTerrain = true, N = 128 };
        var r = new World(q).Generate(); Check(r.Map.SequenceEqual(new World(q, default, 1).Generate().Map));
        var variant = q.Copy(); variant.MountainGain = 130; Check(!new World(variant).Generate().Map.SequenceEqual(r.Map));
        q.FixedSeed = true; q.Name = "Nascentes"; q.N = 256; q.Seed = 5293; q.Strokes.Add(new("Lago", 0, 0, 24, 50, "sand", -64, 319, Pass: 1, WaterSettings: new Hydro(5, 10, 55)));
        for (int z = 0; z <= 100; z += 2) q.Strokes.Add(new("Rio", (int)(8 * Sin(z / 17d)), z, 6, 50, "gravel", -64, 319, Pass: 2, WaterSettings: new Hydro(3, 6, 60)));
        var demo = new World(q).Generate(); var name = path + "-Nascentes"; Store.Save(name + ".vertente", q); new Java1201().Save(demo, name); Reader.Verify(name, demo);
    }
}

