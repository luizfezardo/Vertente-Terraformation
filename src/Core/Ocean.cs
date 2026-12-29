using System.ComponentModel;
namespace Vertente;

public record Stratum(int From, int To, string Block);
public partial class Project
{
    [Browsable(false)] public Stratum[]? Ocean { get; set; }
    public static string[] LayerBlocks => ["bedrock", "water", "air", .. BlockSet.Solid];
    public static Stratum[] Basin(int surface, int bottom)
    {
        if (surface > 318 || bottom < -64 || surface <= bottom + 1) throw new InvalidDataException("Reserve um fundo sólido, água e dois blocos livres no topo.");
        var result = new List<Stratum> { new(-64, -64, "bedrock") };
        if (bottom >= -59) result.Add(new(-63, bottom - 4, "stone"));
        if (bottom >= -63) result.Add(new(Math.Max(-63, bottom - 3), bottom, "sand"));
        result.Add(new(bottom + 1, surface - 1, "water")); result.Add(new(surface, 319, "air")); return result.ToArray();
    }
    public static (string[] blocks, int floor, int water) Resolve(Stratum[] list)
    {
        string[] b = new string[384]; foreach (var row in list)
        {
            if (row.From < -64 || row.To > 319 || row.To < row.From || !LayerBlocks.Contains(row.Block)) throw new InvalidDataException("Intervalo ou material inválido. Use Y −64 a 319.");
            Array.Fill(b, row.Block, row.From + 64, row.To - row.From + 1);
        }
        int gap = Array.IndexOf(b, null); if (gap >= 0) throw new InvalidDataException($"Falta definir Y {gap - 64}. Use ar para espaços vazios.");
        int w = Array.FindLastIndex(b, x => x != "air"); if (w < 1 || w > 381 || b[w] != "water") throw new InvalidDataException("Termine com água e ao menos dois blocos de ar para o nascimento.");
        int f = w; while (f >= 0 && b[f] == "water") f--;
        if (f < 0 || b[f] == "air") throw new InvalidDataException("O fundo deve ser sólido sob a água.");
        return (b, f - 64, w - 64);
    }
    public void SetOcean(Stratum[] rows) { var o = Resolve(rows); Ocean = rows; Sea = o.water; BaseY = o.floor; Blank = false; Island = false; BaseBiome = "ocean"; }
}
