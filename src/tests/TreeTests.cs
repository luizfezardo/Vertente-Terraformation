using Vertente;
using static Reader;
class TreeTests
{
    public static void Run(string path)
    {
        var generator = new BranchingTree();
        var presets = SpeciesCatalog.Presets();
        foreach (var s in presets.Concat(Palette.Families.Select(SpeciesCatalog.Vanilla)))
        {
            s.Validate(); var m = generator.Generate(s, 421);
            Check(m.Blocks.SequenceEqual(generator.Generate(s, 421).Blocks));
            Check(Enumerable.Range(0, 12).Any(i => !generator.Generate(s, i).Blocks.SequenceEqual(m.Blocks)));
            var logs = m.Blocks.Where(v => v.Value.Contains('@')).ToDictionary(); int count = logs.Count;
            BranchingTree.KeepConnected(logs); Check(logs.Count == count && count >= s.Min);
            if (s.Dead == 100) Check(m.Blocks.Count == count);
            Console.WriteLine($"Espécie {s.Name}: {count} lenhosos / {m.Blocks.Count} blocos");
        }
        var fallen = generator.Generate(new Species { Fallen = 100 }, 315); Check(fallen.Fallen && fallen.Blocks.All(kv => kv.Key.Y == 1 && !kv.Value.EndsWith("@y")));
        var sample = new Species { Name = "Cedro alto", Min = 28, Max = 39, Width = 2, Lean = 16, Roots = 4, Branches = 8, Length = 5, Forks = 2, Crown = 10, Height = 11, Trunk = "oak_log:3,birch_log:1", Branch = "stripped_spruce_log:1,spruce_log:2", Root = "mangrove_wood", Leaves = "spruce_leaves:4,azalea_leaves:1" };
        var brush = new ForestBrush { Mode = PlantMode.Procedural, Mix = [sample, presets[4], presets[2], presets[6], new Species { Name = "Caída", Fallen = 100 }], Spacing = 10, MaxSlope = 2, Moisture = 10, Clearings = 12 };
        brush.Validate();
        var p = new Project { N = 128, Name = "Arboreto", FixedSeed = true, Seed = 134196, Relief = 0, Land = 14, ForestEnabled = true, Trees = 0, Caves = false, Flow = 0 };
        p.Strokes.Add(new("Vegetação", 0, 0, 90, 97, "Procedural", 70, 90, ForestData: brush.Encode()));
        for (int x = -64; x < 64; x += 2) p.Strokes.Add(new("Estrada", x, 0, 3, 50, "gravel", -64, 319));
        p.Strokes.Add(new("Lago", 15, -22, 10, 100, "gravel", -64, 319, Pass: 3, WaterSettings: new()));
        var world = new World(p).Generate();
        var target = path + "-Arboreto"; Store.Save(target + ".vertente", p);
        var b = new World(Store.Load(target + ".vertente"), default, 1).Generate();
        Check(world.Flora.SequenceEqual(b.Flora) && world.Stands.SequenceEqual(b.Stands));
        Check(world.Stands.Select(v => v.Species).Distinct().Count() == 5);
        foreach (var tree in world.Stands)
        {
            Check(world.Block(tree.X, world.At(tree.X, tree.Z).H + 1, tree.Z).Contains('@'));
            foreach (var other in world.Stands) if (other != tree) Check(Math.Pow(tree.X - other.X, 2) + Math.Pow(tree.Z - other.Z, 2) >= 100);
        }
        foreach (var kv in world.Flora)
        {
            int idx = kv.Key % world.Map.Length; var cell = world.Map[idx];
            Check(!cell.Road && !cell.River && cell.Water <= cell.H && cell.BeforeWater == null);
            int y = kv.Key / world.Map.Length - 64;
            Check(y > cell.H && y <= 319 && world.Block(idx % p.N - p.N / 2, y, idx / p.N - p.N / 2) == kv.Value);
        }
        Check(world.Canopy.Max() > 105);
        int checkedBlocks = 0;
        for (int i = 0; i < world.Stands.Count; i++)
        {
            var example = world.Individual(i); var tree = world.Stands[i];
            foreach (var (pos, id) in example.Blocks)
            {
                Check(world.Block(tree.X + pos.X, world.At(tree.X, tree.Z).H + pos.Y, tree.Z + pos.Z) == id); checkedBlocks++;
            }
            var solid = example.Blocks.Where(v => v.Value.Contains('@')).ToDictionary(); int original = solid.Count; BranchingTree.KeepConnected(solid); Check(solid.Count == original);
        }
        Check(checkedBlocks == world.Flora.Count);
        Console.WriteLine("Inspeção de exemplares: " + checkedBlocks + " blocos");
        foreach (string value in new[] { "birch_log@y", "oak_log@y", "spruce_leaves", "azalea_leaves", "mangrove_wood@x" }) Check(world.Flora.ContainsValue(value));
        var otherSeed = p.Copy(); otherSeed.TreeSeed = 784; Check(!world.Flora.SequenceEqual(new World(otherSeed).Generate().Flora));
        Console.WriteLine($"Arboreto: {world.Stands.Count} árvores, {world.Flora.Count} blocos, topo Y {world.Canopy.Max()}");
        new Java1201().Save(world, target); Reader.Verify(target, world);
        brush.Mode = PlantMode.Vanilla; brush.Mix = [SpeciesCatalog.Vanilla("cherry"), SpeciesCatalog.Vanilla("birch")]; brush.Mix[1].Weight = 5;
        p.Strokes[0] = p.Strokes[0] with { ForestData = brush.Encode() }; var vanilla = new World(p).Generate();
        Check(vanilla.Stands.Count(a => a.Species == "birch") > vanilla.Stands.Count(a => a.Species == "cherry") && vanilla.Stands.Any(a => a.Species == "cherry"));
        brush.Biomes = "ocean"; p.Strokes[0] = p.Strokes[0] with { ForestData = brush.Encode() }; Check(new World(p).Generate().Flora.Count == 0);
        Console.WriteLine("OK: pesos Vanilla e filtro de bioma");
        var ceiling = new Project { N = 32, Relief = 0, Land = 233, Flow = 0, Erosion = false, Trees = 0, FixedSeed = true };
        var pole = new Species { Name = "Limite", Min = 24, Max = 24, Dead = 100, Roots = 0, Branches = 0, Lean = 0 };
        var bounds = new ForestBrush { Mode = PlantMode.Procedural, Mix = [pole], Cluster = 0, Clearings = 0, Moisture = 0 };
        ceiling.Strokes.Add(new("Vegetação", 0, 0, 16, 100, "Procedural", 295, 295, ForestData: bounds.Encode()));
        var edge = new World(ceiling).Generate();
        Check(edge.Canopy.Max() == 319); new Java1201().Save(edge, path + "-Ceu"); Reader.Verify(path + "-Ceu", edge);
        pole.Min = pole.Max = 25; ceiling.Strokes[0] = ceiling.Strokes[0] with { ForestData = bounds.Encode() }; Check(new World(ceiling).Generate().Flora.Count == 0);
        Console.WriteLine("OK: topo Y 319 exportado e exemplar acima do teto rejeitado");
        var settings = new ForestBrush { Mode = PlantMode.Procedural, Mix = [sample] };
        var round = System.Text.Json.JsonSerializer.Deserialize<Species>(System.Text.Json.JsonSerializer.Serialize(sample))!;
        Check(generator.Generate(round, 32).Blocks.SequenceEqual(generator.Generate(sample, 32).Blocks));
        var flat = new Project { N = 64, Trees = 0, Relief = 0, Land = 20, Flow = 0 };
        flat.Strokes.Add(new("Material", 0, 0, 10, 90, "stone_bricks", -64, 319));
        flat.Strokes.Add(new("Vegetação", 0, 0, 30, 95, "Procedural", 0, 319, ForestData: settings.Encode(), Area: [-30, -30, 0, -30, 0, 30, -30, 30]));
        var clipped = new World(flat).Generate();
        Check(clipped.At(-1, 0).Top == "stone_bricks" && clipped.Stands.All(t => t.X < 0 && t.X * t.X + t.Z * t.Z > 100) && clipped.Flora.Count > 0);
        Check(clipped.Flora.Keys.All(i => i % 64 < 32));
        Console.WriteLine("OK: laço, material e serialização de espécie");
    }
}


