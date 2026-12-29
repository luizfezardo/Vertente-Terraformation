using Vertente;
using static Reader;
class NaturalTests
{
    public static void Run(string path)
    {
        var p = new Project { N = 512, RegionalTerrain = true, Island = false, Scale = 180, Relief = 19, Land = 15, Heat = 59, Wet = 57, Trees = 31, Seed = 78231 };
        foreach (int mode in new[] { 1, 2, 0, 3 })
        {
            p.Motor = mode == 3 ? Motor.Avançado : Motor.Legado;
            var w = new World(p) { DiagnosticMode = mode, Trace = true }; w.Generate(null, "Superfície");
            var route = w.Route!; var ch = w.Channels!; int channels = 0, nw = 0, longest = 0, edges = 0;
            for (int i = 0; i < route.Length; i++)
            {
                if (!ch[i] || route[i] < 0) continue;
                channels++; int d = route[i] - i; if (d == -513) nw++;
                if (route[i] % 512 / 16 != i % 512 / 16 || route[i] / 8192 != i / 8192) edges++;
                int count = 0; for (int j = i; j >= 0 && ch[j] && route[j] - j == d; j = route[j]) { Check(count < 513); count++; }
                longest = Math.Max(longest, count);
            }
            Console.WriteLine($"Fluxo {mode}: {channels} centros, {nw} NO, reta {longest}, {edges} cruzamentos de chunk");
            Check(channels > 500 && edges > 10);
            if (mode == 1) Check(nw > channels * .5 && longest >= 40); else Check(nw < channels * .32 && longest < 35);
        }
        p.N = 128; p.Seed = 934; p.FixedSeed = true; p.Name = "Veredas"; p.Trees = 80; p.Land = 10; p.Wet = 66;
        var first = new World(p).Generate(); var parallel = new World(p, default, 1).Generate();
        Check(first.Map.SequenceEqual(parallel.Map) && first.Flora.SequenceEqual(parallel.Flora));
        Check(!first.Map.Any(c => c.Ore != null) && first.Stands.Count > 0);
        Console.WriteLine($"Veredas: {first.Stands.Count} árvores e {first.Map.Count(c => c.River)} células fluviais");
        var dir = path + "-Veredas"; Store.Save(dir + ".vertente", p); new Java1201().Save(first, dir); Reader.Verify(dir, first);
        p = new Project { Motor = Motor.Avançado, Name = "Várzea", N = 96, Sea = 62, Relief = 0, Land = 2, Flow = 0, Trees = 0, FixedSeed = true };
        p.Nature.Densidade = 75; p.Nature.PedrasPorMil = 15; p.Nature.CaidosPorMil = 10;
        p.Nature.Plantas = "grass,tall_grass,fern,large_fern,poppy";
        var bed = new Blend("clay:2,gravel", 3, Pattern.Grãos);
        var bank = new Blend("sand:2,coarse_dirt", 2, Pattern.Manchas);
        p.Strokes.Add(new("Lago", -22, 0, 10, 50, "sand", -64, 319, WaterSettings: new Hydro(4, 6, 60, BedMix: bed, BankMix: bank, Global: true)));
        for (int z = -38; z <= 38; z += 2) p.Strokes.Add(new("Rio", 18, z, 6, 50, "sand", -64, 319, Pass: 2, WaterSettings: new Hydro(3, 5, 60, BedMix: bed, BankMix: bank, Global: true)));
        p.Strokes.Add(new("Lago", -25, 30, 6, 50, "sand", -64, 319, WaterSettings: new Hydro(3, 4, 60, 26, Underground: true)));
        for (int z = -45; z <= 45; z += 2) p.Strokes.Add(new("Estrada", 0, z, 2, 50, "gravel", -64, 319, RoadMix: new Blend("cobblestone,andesite", 4, Pattern.Faixas)));
        p.Strokes.Add(new("Minério", -15, -22, 10, 150, "iron_ore", -30, 24));
        var v = new World(p).Generate(); Check(p.Plano == 63 && v.At(-22, 0).Water == 62 && v.At(-22, 0).H == 58 && v.At(18, 0).H == 59);
        Check(v.Block(-25, 26, 30) == "water" && v.Block(-25, 27, 30) == "stone" && v.Block(-25, 23, 30) == "gravel");
        Check(v.Map.Where(c => c.Road).Select(c => c.Top).Distinct().Count() == 2);
        Check(v.Map.Where(c => c.BeforeWater != null).Select(c => c.Top).Distinct().Count() >= 4);
        Check(v.Flora.Values.Any(x => x.EndsWith("@upper")) && v.Flora.Values.Any(x => x.Contains("_log@")) && v.Flora.Values.Any(x => x == "poppy"));
        foreach (int key in v.Flora.Keys) { var c = v.Map[key % v.Map.Length]; Check(!c.Road && !c.Edited && c.BeforeWater == null); }
        dir = path + "-Varzea"; Store.Save(dir + ".vertente", p); var restored = new SurfaceCache().Build(Store.Load(dir + ".vertente"), default, _ => { });
        Check(v.Map.SequenceEqual(restored.Map) && v.Flora.SequenceEqual(restored.Flora));
        new Java1201().Save(v, dir); Reader.Verify(dir, v);
        Console.WriteLine("OK: vegetação, paletas, estratos, vias, água superficial e subterrânea");
    }
}
