using Vertente;
static class Release07
{
    public static void Run(string path)
    {
        void Require(bool ok, string name) { if (!ok) throw new Exception(name); }
        Stroke Mark(string tool, int x, int z) => new(tool, x, z, tool == "Estrada" ? 3 : 8, 100, "cobblestone", -64, 319, Pass: 1, WaterSettings: new Hydro(4, 6, 60, Global: true, Adapt: true, Grade: true));
        foreach (int y in new[] { 45, 90 })
        {
            var p = new Project { N = 128, Blank = true, BaseY = y, Seed = 934 };
            var flat = new World(p).Generate();
            Require(flat.Map.All(c => c.H == y && c.Water < c.H) && flat.Flora.Count == 0, "base");
            var limited = flat.PlanWater([Mark("Rio", 0, 0) with { Min = 99 }], default); Require(limited.Protected > 0, "faixa");
            p.Strokes.Add(Mark("Rio", 0, 0)); var w = new World(p).Generate();
            int top = Math.Min(y, 62); Require(w.At(0, 0).H == top - 4 && w.Block(0, top, 0) == "water", "perfil");
            p.Strokes.Add(Mark("Lago", 0, 0)); Require(new World(p).Generate().At(0, 0).Water == top, "confluência");
            p.Strokes.Add(Mark("Gerar área", 0, 0) with { Area = [30, 30, 55, 30, 55, 55, 30, 55] });
            w = new World(p).Generate(); Require(!w.At(41, 41).Plain && w.At(-55, -55).H == y && w.At(0, 0).Water == top, "laço");
            Console.WriteLine($"Plano {y} água {top} fundo {top - 4} OK");
        }
        for (int shape = 0; shape < 3; shape++)
        {
            var p = new Project { N = 128, Height = Enumerable.Range(0, 16384).Select(i => (byte)(shape switch { 0 => 25 + i % 128, 1 => i % 128 < 64 ? 45 : 100, _ => 180 - Math.Abs(i % 128 - 64) })).ToArray(), Sea = 0, Flow = 0, Erosion = false, Caves = false, Trees = 0 };
            for (int x = 45; x >= -45; x--) p.Strokes.Add(Mark("Rio", x, 0) with { WaterSettings = new Hydro(4, 6, 60, 62, Adapt: true, Grade: true) });
            var w = new World(p).Generate(); int prev = 62;
            for (int x = 45; x >= -45; x--) { var c = w.At(x, 0); Require(c.Water <= prev && c.Water > c.H, "declive"); prev = c.Water; }
            Console.WriteLine($"Perfil {shape} OK");
        }
        var nature = new Project { N = 128, Motor = Motor.Avançado, Seed = 934, Land = 15 }; nature.Nature.TentativasCaidosPct = 0; nature.Nature.AcomodarRochedos = true; nature.Nature.PedrasPorMil = 40;
        var rocks = new World(nature).Generate(); Require(rocks.BuriedRock.Count > 0 && rocks.FallenSites.Count == 0, "afloramentos");
        foreach (bool reverse in new[] { true, false })
        {
            var p = new Project { Blank = true, BaseY = 75, N = 128, Seed = 934, SpawnZ = -18, FixedSeed = true };
            var river = Enumerable.Range(-60, 121).Select(x => Mark("Rio", x, 12));
            var road = Enumerable.Range(-60, 121).Select(z => Mark("Estrada", 0, z));
            p.Strokes.AddRange(reverse ? road.Concat(river) : river.Concat(road));
            var oak = SpeciesCatalog.Vanilla("oak"); oak.Weights = "forest=0,plains=5";
            Require(oak.Chance("forest") == 0 && oak.Chance("plains") == 5, "pesos");
            var brush = new ForestBrush { Mode = PlantMode.Misto, Mix = [oak, SpeciesCatalog.Presets()[1]], Spacing = 7 };
            p.Strokes.Add(new("Vegetação", 0, 0, 60, 95, "Misto", -64, 319, ForestData: brush.Encode()));
            var w = new World(p).Generate(); Require(w.Block(0, 62, 12) == "water" && w.Block(0, 63, 12) == "cobblestone", "ponte");
            Require(w.Stands.Count > 0, "misto");
            if (reverse) continue;
            string dir = path + "-Cruzamento"; Store.Save(dir + ".vertente", p); var copy = new World(Store.Load(dir + ".vertente")).Generate(); Require(copy.Bridges.Count == w.Bridges.Count && copy.Flora.Count == w.Flora.Count, "reabrir");
            new Java1201().Save(w, dir); Reader.Verify(dir, copy);
        }
    }
}


