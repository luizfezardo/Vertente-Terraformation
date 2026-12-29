using Vertente;
if (args[0] == "--diagnose") { Diagnosis.Run(); return; }
if (args.Length > 1) Reader.Registry(args[1]); string path = Path.GetFullPath(args[0]); NaturalTests.Run(path); TreeTests.Run(path); HydroTests.Run(path); var flat = new Flat(); new Java1201().Save(flat, path); Reader.Verify(path, flat);
Regression.Run(path + "-Camadas"); Demo.Run(path + "-Demo"); class Flat : IWorld
{
    public Project P { get; } = new() { N = 32 };
    public Cell At(int x, int z) => new() { H = 64, Biome = "plains" };
    public string Block(int x, int y, int z) => y <= 64 ? "stone" : "air";
}





