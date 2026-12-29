namespace Vertente;

public record Stroke(string Tool, int X, int Z, int Radius, int Power, string Material, int Min, int Max, int Depth = 0, int Size = 5, string Host = "*", bool Square = false, int[]? Area = null);
public class Project
{
    [System.ComponentModel.Browsable(false)] public int Version { get; set; } = 1;
    public long Seed { get; set; } = 78231;
    public int N { get; set; } = 256;
    public int Sea { get; set; } = 62;
    public int Scale { get; set; } = 110;
    public int Relief { get; set; } = 55;
    public int Land { get; set; } = 12;
    public int Heat { get; set; } = 50;
    public int Wet { get; set; } = 55;
    public int Trees { get; set; } = 45;
    public long? TreeSeed { get; set; }
    public int Flow { get; set; } = 350;
    public int Warp { get; set; } = 32;
    public bool Caves { get; set; } = true;
    public bool Erosion { get; set; } = true;
    public bool Island { get; set; } = true;
    public int Mode { get; set; } = 1;
    public int Difficulty { get; set; } = 2;
    public bool Void { get; set; } = true;
    public bool Border { get; set; } = true;
    public int SpawnX { get; set; }
    public int SpawnZ { get; set; }
    [System.ComponentModel.Browsable(false)] public byte[]? Height { get; set; }
    [System.ComponentModel.Browsable(false)] public List<Stroke> Strokes { get; set; } = [];
    public Project Copy() { var p = (Project)MemberwiseClone(); p.Strokes = [.. Strokes]; return p; }
}
public struct Cell
{
    public int H, Water, Heat, Wet, Flow, Trees;
    public string Biome, Top;
    public bool Road, River;
    public Stroke? Ore;
    public float Weight;
}
public interface IWorld
{
    Project P { get; }
    Cell At(int x, int z);
    string Block(int x, int y, int z);
}
public interface IExporter { void Save(IWorld w, string path, IProgress<int>? progress = null, CancellationToken token = default); }
