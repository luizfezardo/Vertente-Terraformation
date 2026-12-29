using System.ComponentModel;
using System.Text.Json;
namespace Vertente;

public enum CrownShape { Oval, Cone, Colunar, Pendente, Achatada }
public enum PlantMode { Automático, Vanilla, Procedural, Misto }
public sealed class Species
{
    [Category("1 • Identidade"), DisplayName("Nome")] public string Name { get; set; } = "Carvalho";
    [Category("1 • Identidade"), DisplayName("Peso na mistura")] public int Weight { get; set; } = 1;
    [Category("2 • Tronco"), DisplayName("Altura mínima")] public int Min { get; set; } = 7;
    [Category("2 • Tronco"), DisplayName("Altura máxima")] public int Max { get; set; } = 12;
    [Category("2 • Tronco"), DisplayName("Espessura")] public int Width { get; set; } = 1;
    [Category("2 • Tronco"), DisplayName("Curvatura %")] public int Curve { get; set; } = 24;
    [Category("2 • Tronco"), DisplayName("Inclinação %")] public int Lean { get; set; } = 12;
    [Category("2 • Tronco"), DisplayName("Raízes")] public int Roots { get; set; } = 2;
    [Category("3 • Galhos"), DisplayName("Quantidade")] public int Branches { get; set; } = 5;
    [Category("3 • Galhos"), DisplayName("Comprimento")] public int Length { get; set; } = 3;
    [Category("3 • Galhos"), DisplayName("Secundários por galho")] public int Forks { get; set; } = 1;
    [Category("4 • Copa"), DisplayName("Formato")] public CrownShape Shape { get; set; } = CrownShape.Oval;
    [Category("4 • Copa"), DisplayName("Diâmetro")] public int Crown { get; set; } = 8;
    [Category("4 • Copa"), DisplayName("Altura da copa")] public int Height { get; set; } = 6;
    [Category("4 • Copa"), DisplayName("Densidade %")] public int Density { get; set; } = 84;
    [Category("4 • Copa"), DisplayName("Irregularidade %")] public int Jitter { get; set; } = 32;
    [Category("5 • Ciclo"), DisplayName("Mortas %")] public int Dead { get; set; }
    [Category("5 • Ciclo"), DisplayName("Caídas %")] public int Fallen { get; set; }
    [Category("6 • Paletas"), DisplayName("Tronco")] public string Trunk { get; set; } = "oak_log";
    [Category("6 • Paletas"), DisplayName("Galhos")] public string Branch { get; set; } = "oak_log";
    [Category("6 • Paletas"), DisplayName("Raízes")] public string Root { get; set; } = "oak_wood";
    [Category("6 • Paletas"), DisplayName("Folhas")] public string Leaves { get; set; } = "oak_leaves";
    [Browsable(false)] public string? Family { get; set; }
    [Category("1 • Identidade"), DisplayName("Pesos por bioma"), Description("Exemplo: forest=8,plains=1,desert=0. Biomas omitidos usam o peso geral.")]
    public string Weights { get; set; } = "";
    public int Chance(string id)
    {
        foreach (var part in Weights.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var values = part.Split('=', StringSplitOptions.TrimEntries);
            if (values.Length != 2 || !int.TryParse(values[1], out int n) || n < 0 || n > 1000) throw new ArgumentException("Use forest=8,plains=1 com pesos de 0 a 1000.");
            if (id == values[0]) return n;
        }
        return Weight;
    }
    public Species Copy() => (Species)MemberwiseClone();
    public override string ToString() => $"{Name}   × {Weight}";
    public void Validate()
    {
        _ = Chance("*"); if (string.IsNullOrWhiteSpace(Name) || Weight is < 1 or > 1000 || Min < 1 || Max < Min || Max > 383 || Width is < 1 or > 6 || Roots is < 0 or > 16 || Branches is < 0 or > 48 || Length is < 1 or > 32 || Forks is < 0 or > 6 || Crown is < 1 or > 40 || Height is < 1 or > 64 || new[] { Curve, Lean, Density, Jitter, Dead, Fallen }.Any(n => n < 0 || n > 100) || Dead + Fallen > 100) throw new ArgumentException("Confira os parâmetros. Altura 1–383, espessura 1–6, raízes 0–16, galhos 0–48, comprimento 1–32, secundários 0–6, copa 1–40 × 1–64, peso 1–1000. Mortas + caídas ≤ 100%.");
        foreach (string palette in new[] { Trunk, Branch, Root }) Palette.Parse(palette, false); Palette.Parse(Leaves, true);
    }
}
public class ForestBrush
{
    public PlantMode Mode { get; set; }
    public List<Species> Mix { get; set; } = [new()];
    public int Spacing { get; set; } = 4;
    public string Soils { get; set; } = ""; public int ClusterScale { get; set; } = 18; public int Cluster { get; set; } = 30;
    public int Clearings { get; set; } = 10;
    public int MaxSlope { get; set; } = 3;
    public int Moisture { get; set; } = 20;
    public string Biomes { get; set; } = "";
    public string Encode() => JsonSerializer.Serialize(this);
    public static ForestBrush Read(string data) => JsonSerializer.Deserialize<ForestBrush>(data) ?? throw new InvalidDataException();
    public void Validate()
    {
        if (Spacing is < 1 or > 48 || MaxSlope is < 0 or > 64 || new[] { Moisture, Clearings, Cluster }.Any(v => v < 0 || v > 100) || Mix.Count > 64 || Mode != PlantMode.Automático && Mix.Count == 0) throw new ArgumentException("Confira a mistura e a distribuição.");
        foreach (var s in Mix) s.Validate();
    }
}
public class Palette
{
    public static readonly string[] Families = ["oak", "spruce", "birch", "jungle", "dark_oak", "acacia", "mangrove", "cherry"];
    public static readonly string[] Wood = Families.SelectMany(f => new[] { f + "_log", f + "_wood", "stripped_" + f + "_log", "stripped_" + f + "_wood" }).ToArray();
    public static readonly string[] Foliage = [.. Families.Select(f => f + "_leaves"), "azalea_leaves", "flowering_azalea_leaves"];
    readonly List<(string Id, int End)> items = [];
    public static Palette Parse(string text, bool leaf)
    {
        var p = new Palette(); int sum = 0;
        foreach (string entry in text.Split(','))
        {
            var parts = entry.Trim().Replace("minecraft:", "").Split(':'); int n = 1;
            if (parts.Length > 2 || !(leaf ? Foliage : Wood).Contains(parts[0]) || parts.Length == 2 && !int.TryParse(parts[1], out n) || n is < 1 or > 1000) throw new ArgumentException("Bloco ou peso inválido: " + entry);
            p.items.Add((parts[0], sum += n));
        }
        return p;
    }
    public string Pick(Random r) { int t = r.Next(items[^1].End); foreach (var e in items) if (t < e.End) return e.Id; throw new InvalidOperationException(); }
}


