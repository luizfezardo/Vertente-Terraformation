using Vertente;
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
if (args.Length > 1) Reader.Registry(args[1]); string path = Path.GetFullPath(args[0]); Reader.Updates(path); NaturalTests.Run(path); TreeTests.Run(path); HydroTests.Run(path); var flat = new Flat(); new Java1201().Save(flat, path); Reader.Verify(path, flat);
Regression.Run(path + "-Camadas"); Demo.Run(path + "-Demo"); class Flat : IWorld
{
    public Project P { get; } = new() { N = 32 };
    public Cell At(int x, int z) => new() { H = 64, Biome = "plains" };
    public string Block(int x, int y, int z) => y <= 64 ? "stone" : "air";
}








