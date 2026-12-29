using System.IO.Compression;
using Vertente;
using Map = System.Collections.Generic.Dictionary<string, object>;
partial class Reader
{
    public static bool SpawnCase(string dir)
    {
        var p = new Project { N = 96, Height = Enumerable.Range(0, 96 * 96).Select(i => (byte)(i % 96 < 12 ? 80 : 52)).ToArray(), Flow = 0, Erosion = false, Caves = false, Trees = 0, SpawnX = 42 };
        var w = new World(p).Generate(); new Java1201().Save(w, dir);
        using var reader = new Reader(new GZipStream(File.OpenRead(dir + "/level.dat"), CompressionMode.Decompress));
        var data = (Map)reader.Root()["Data"];
        int x = (int)data["SpawnX"], y = (int)data["SpawnY"], z = (int)data["SpawnZ"];
        Console.WriteLine($"spawn solicitado 42 0 / gravado {x} {y} {z} / {w.Block(x, y - 1, z)} {w.Block(x, y, z)} {w.Block(x, y + 1, z)}");
        Verify(dir, w);
        return x < -36 && y == 81 && w.Block(x, y, z) == "air" && w.Block(x, y + 1, z) == "air";
    }
    public static void Updates(string path)
    {
        Check(SpawnCase(path + "-Spawn"));
        var sea = new World(new Project { N = 64, Relief = 0, Land = -12 }).Generate();
        try { new Java1201().Save(sea, path + "-SemPiso"); throw new Exception("unsafe spawn"); } catch (InvalidDataException) { Check(!Directory.Exists(path + "-SemPiso")); }
        var stop = new CancellationTokenSource(); stop.Cancel();
        try { new Java1201().Save(new Flat(), path + "-Cancelado", null, stop.Token); throw new Exception("cancel"); } catch (OperationCanceledException) { Check(!Directory.Exists(path + "-Cancelado")); }
        foreach (string tool in new[] { "Rio", "Lago" }) foreach (int shape in new[] { 0, 1, 2, 3 })
        {
            var p = new Project { N = 256, Flow = 0, ForestEnabled = false, Erosion = false, Caves = false, Height = Enumerable.Range(0, 65536).Select(i => (byte)(shape switch { 0 => 96, 1 => 73 + i % 256 / 5, 2 => i % 256 < 128 ? 78 : 120, _ => 80 })).ToArray() };
            var before = new World(p).Generate();
            int top = shape == 3 ? 114 : 62;
            for (int x = -40; x <= 40; x += 2) { if (tool == "Lago" && x != 0) continue; p.Strokes.Add(new(tool, x, 0, tool == "Rio" ? 9 : 18, 100, "clay", -64, 319, Pass: 1, WaterSettings: new Hydro(5, 8, 65, top, "clay", Global: shape != 3, Adapt: true))); }
            var plan = before.PlanWater(p.Strokes, default); Check(plan.Error == null);
            if (tool == "Lago") Check(plan.Wet == Enumerable.Range(0, 65536).Count(i => Math.Pow(i % 256 - 128, 2) + Math.Pow(i / 256 - 128, 2) < 324));
            var after = new World(p).Generate();
            for (int x = tool == "Rio" ? -40 : 0; x <= (tool == "Rio" ? 40 : 0); x++) Check(after.At(x, 0).H == top - 5 && after.At(x, 0).Water == top && after.Block(x, top, 0) == "water");
            int jump = 0;
            for (int i = 0; i < plan.Mask.Length; i++)
            {
                var c = after.Map[i]; if (plan.Mask[i] == 0) Check(c.Equals(before.Map[i])); else Check(c.H == plan.Floor[i]);
                if (i >= 256) jump = Math.Max(jump, Math.Abs(c.H - after.Map[i - 256].H));
            }
            Check(jump <= 1);
            Console.WriteLine($"{tool} forma={shape} nível={top} molhadas={plan.Wet} margem={plan.Bank} alcance={plan.Reach} saltoZ={jump}");
            if (shape == 2)
            {
                string folder = path + "-Talude" + tool; Store.Save(folder + ".vertente", p);
                var loaded = Store.Load(folder + ".vertente"); loaded.Strokes.AddRange(p.Strokes.Select(s => s with { Pass = 2 }));
                var again = new World(loaded).Generate(); Check(again.Map.SequenceEqual(after.Map));
                new Java1201().Save(after, folder); Verify(folder, after);
            }
            Check(before.PlanWater([p.Strokes[0] with { Min = 130 }], default).Error != null);
        }
        var f = new Project { Motor = Motor.Avançado, N = 256, Trees = 0, Relief = 0, Flow = 0, Land = 10, Seed = 934 };
        var a = new World(f).Generate();
        Check(a.FallenSites.Count <= 16 && a.BuriedRock.Count > 0);
        foreach (var (x, z) in a.FallenSites) Check(a.FallenSites.All(b => b == (x, z) || (b.X - x) * (b.X - x) + (b.Z - z) * (b.Z - z) >= 324));
        foreach (var (idx, rock) in a.BuriedRock)
        {
            int x = idx % 256 - 128, z = idx / 256 - 128; Check(a.Block(x, a.Map[idx].H, z) == rock); for (int y = a.Map[idx].H + 1; y <= a.Canopy[idx]; y++) Check(a.Block(x, y, z) != "air");
        }
        f.Nature.CaidosPorMil = 0; Check(new World(f).Generate().FallenSites.Count == 0);
        Console.WriteLine($"Caídos naturais={a.FallenSites.Count} colunas de rocha={a.BuriedRock.Count} desligado=0");
        f = new Project { N = 512, Seed = 934, RegionalTerrain = true, Motor = Motor.Avançado, Island = false, Scale = 190, Relief = 58, Land = 3 };
        var filtered = new World(f).Generate(null, "Drenagem"); f.Nature.AtenuacaoAltitude = 0; f.Nature.NascentesAltas = true; f.Nature.LagosAltos = true; f.Nature.AcimaDoMar = 295;
        var unfiltered = new World(f).Generate(null, "Drenagem");
        int High(World v) => v.Map.Count(c => c.River && c.Water >= 98);
        Check(High(unfiltered) > 0 && High(filtered) < High(unfiltered) / 2);
        Console.WriteLine($"Rios Y>=98 sem filtro={High(unfiltered)} com filtro={High(filtered)}");
    }
}


