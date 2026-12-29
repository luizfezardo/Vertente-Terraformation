namespace Vertente;

public record Stroke(string Tool, int X, int Z, int Radius, int Power, string Material, int Min, int Max, int Depth = 0, int Size = 5, string Host = "*", bool Square = false, int[]? Area = null, int MaxDepth = 383, int Pass = 0, int Soft = 33, Hydro? WaterSettings = null, int Preserve = 75, string? ForestData = null, Blend? RoadMix = null);
public record Hydro(int Depth = 4, int Bank = 6, int Slope = 50, int? Level = null, string Bed = "gravel", string Shore = "sand", Blend? BedMix = null, Blend? BankMix = null, bool Global = false, bool Underground = false, bool Adapt = false, bool Grade = false);
public static class Vertical { public const int Bottom = -64, Top = 319, MinGround = -60, MaxGround = 295; public static int Surface(Cell c) => Math.Max(c.H, c.Water); }
public partial class Project
{
    [System.ComponentModel.Browsable(false)] public int Version { get; set; } = 1;
    [System.ComponentModel.Category("Básicas")] public string Name { get; set; } = "Serra";
    [System.ComponentModel.DisplayName("Mundo em branco")][System.ComponentModel.Category("Básicas")] public bool Blank { get; set; }
    [System.ComponentModel.DisplayName("Altura inicial")][System.ComponentModel.Category("Básicas")] public int BaseY { get; set; } = 72;
    [System.ComponentModel.Browsable(false)] public string BaseBiome { get; set; } = "plains";
    [System.ComponentModel.Browsable(false)] public string BaseTop { get; set; } = "grass_block";
    [System.ComponentModel.Browsable(false)] public string BaseSoil { get; set; } = "dirt";
    [System.ComponentModel.Browsable(false)] public string BaseRock { get; set; } = "stone";
    public bool RegionalTerrain { get; set; }
    public int RegionScale { get; set; } = 185;
    public int MountainGain { get; set; } = 55;
    public int Detail { get; set; } = 55;
    public int BiomeBlend { get; set; } = 30;
    public int CliffSlope { get; set; } = 6;
    public int GroveScale { get; set; } = 35;
    [System.ComponentModel.Category("Básicas")] public bool FixedSeed { get; set; }
    public string PresetName { get; set; } = "Personalizado";
    public bool RoadsEnabled { get; set; } = true;
    public bool OreEnabled { get; set; } = true;
    public bool ForestEnabled { get; set; } = true;
    public void Roll() { if (!FixedSeed) Seed = BitConverter.ToInt64(System.Security.Cryptography.RandomNumberGenerator.GetBytes(8)); }
    [System.ComponentModel.Category("Básicas")] public long Seed { get; set; } = 78231;
    [System.ComponentModel.Category("Básicas")] public int N { get; set; } = 256;
    [System.ComponentModel.Browsable(false)] public int Sea { get; set; } = 62;
    [System.ComponentModel.Category("Básicas")] public int Scale { get; set; } = 110;
    [System.ComponentModel.Category("Básicas")] public int Relief { get; set; } = 55;
    public int Land { get; set; } = 12;
    public int Heat { get; set; } = 50;
    public int Wet { get; set; } = 55;
    [System.ComponentModel.Category("Básicas")] public int Trees { get; set; } = 45;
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
    public Project Copy() { var p = (Project)MemberwiseClone(); p.Strokes = [.. Strokes]; p.Nature = Nature with { }; return p; }
}
public record Deposit(Stroke Brush, float Amount, float Delta, Deposit? Next);
public struct Cell
{
    public float Elevation, Continent; public int? TunnelTop, TunnelBottom; public string? Lining; public bool Edited; public int? BeforeWater; public int H, Water, Heat, Wet, Flow, Trees;
    public string Biome, Top;
    public bool Road, River, TransitionOnly, Plain;
    public Stroke? Ore, Plant;
    public float Weight; public Deposit? Deposits;
}
public interface IWorld
{
    Project P { get; }
    Cell At(int x, int z);
    string Block(int x, int y, int z);
}
public interface IExporter { void Save(IWorld w, string path, IProgress<int>? progress = null, CancellationToken token = default); }










