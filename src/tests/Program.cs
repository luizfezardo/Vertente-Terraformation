using Vertente;
string path = Path.GetFullPath(args[0]); var flat = new Flat(); new Java1201().Save(flat, path); Reader.Verify(path, flat);
Demo.Run(path + "-Demo"); class Flat : IWorld
{
    public Project P { get; } = new() { N = 32 };
    public Cell At(int x, int z) => new() { H = 64, Biome = "plains" };
    public string Block(int x, int y, int z) => y <= 64 ? "stone" : "air";
}
