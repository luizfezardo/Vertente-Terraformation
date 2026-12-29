using Vertente;
if (args[0] == "--water") { Water08.Run(args[1]); return; }
if (args[0] == "--vale")
{
    var p = new Project { N = 1056, Seed = 6394415773392934339, Motor = Motor.Avançado, RegionalTerrain = true, Island = false, Scale = 190, Relief = 58, Land = 3, Heat = 55, Wet = 50, Trees = 44, FixedSeed = true };
    Store.Save(args[1] + ".vertente", p); new Java1201().Save(new SurfaceCache().Build(p, default, _ => { }), args[1]); return;
}
if (args[0] == "--meta")
{
    foreach (var file in args.Skip(1))
    {
        if (file.EndsWith(".vertente")) { var p = Store.Load(file); Console.WriteLine($"{p.Seed} {p.N} {p.Motor} island={p.Island} scale={p.Scale} relief={p.Relief} land={p.Land} heat={p.Heat} wet={p.Wet} trees={p.Trees} strokes={p.Strokes.Count}"); continue; }
        var f = new fNbt.NbtFile(); f.LoadFromFile(file); var d = (fNbt.NbtCompound)f.RootTag["Data"]!;
        Console.WriteLine($"{Path.GetFileName(file)} {d["BorderSize"]} {d["SpawnX"]} {d["SpawnY"]} {d["SpawnZ"]} {d["Player"]?["Pos"]}");
    }
    return;
}
if (args[0] == "--race") { Reader.Benchmark(args[1], int.Parse(args[2]), false, long.Parse(args[3]), args.Length > 4); return; }
if (args[0] == "--logs")
{
    var scene = new World(new Project { Motor = Motor.Avançado, N = 256, Trees = 0, Relief = 0, Flow = 0, Land = 10, Seed = 934 }).Generate();
    int count = 0;
    for (int z = -128; z < 128; z++) for (int x = -128; x < 128; x++)
    {
        var b = scene.Block(x, 73, z);
        if ((b.EndsWith("_log@x") && (x == -128 || scene.Block(x - 1, 73, z) != b)) || (b.EndsWith("_log@z") && (z == -128 || scene.Block(x, 73, z - 1) != b))) count++;
    }
    Console.WriteLine($"Troncos caídos em 256² sem árvores: {count}"); return;
}
if (args[0] == "--spawn") { Reader.SpawnCase(args[1]); return; }
if (args[0] == "--bench") { Reader.Benchmark(args[1], int.Parse(args[2]), args.Length > 3); return; }
if (args[0] == "--diagnose") { Diagnosis.Run(); return; }
if (args.Length > 1) Reader.Registry(args[1]); string path = Path.GetFullPath(args[0]); Release07.Run(path); Reader.Updates(path); NaturalTests.Run(path); TreeTests.Run(path); HydroTests.Run(path); var flat = new Flat(); new Java1201().Save(flat, path); Reader.Verify(path, flat);
Regression.Run(path + "-Camadas"); Demo.Run(path + "-Demo"); class Flat : IWorld
{
    public Project P { get; } = new() { N = 32 };
    public Cell At(int x, int z) => new() { H = 64, Biome = "plains" };
    public string Block(int x, int y, int z) => y <= 64 ? "stone" : "air";
}
