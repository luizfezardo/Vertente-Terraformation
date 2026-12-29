using static System.Math;
namespace Vertente;

public sealed class Mixture
{
    readonly List<(string id, int until)> parts = []; int total;
    public Mixture(string list, bool plants = false)
    {
        foreach (string item in list.Split(','))
        {
            string[] pair = item.Trim().Replace("minecraft:", "").Split(':'); int w = 1;
            if (pair.Length > 2 || !(plants ? BlockSet.Plants : BlockSet.Solid).Contains(pair[0]) || pair.Length == 2 && !int.TryParse(pair[1], out w) || w < 1 || w > 1000) throw new ArgumentException("Bloco ou peso inválido: " + item);
            parts.Add((pair[0], total += w));
        }
    }
    public string Pick(double f) { int k = (int)(Clamp(f, 0, .99999999) * total); foreach (var p in parts) if (k < p.until) return p.id; return parts[^1].id; }
}
public partial class World
{
    readonly Dictionary<string, Mixture> mixtures = [];
    public static void Validate(NaturalSettings v)
    {
        if (v.MinY > v.MaxY || v.SoloMinY > v.SoloMaxY || v.AltitudeMin > v.AltitudeMax || v.UmidadeMin > v.UmidadeMax) throw new ArgumentException("Intervalo invertido");
        foreach (var s in new[] { v.Estratos, v.Fundacao, v.Bolsões, v.Veios, v.Solo, v.Superficie, v.Pedras }) _ = new Mixture(s); _ = new Mixture(v.Plantas, true);
    }
    void PrepareRock()
    {
        if (!Advanced) return; var v = P.Nature; Validate(v);
        foreach (var s in new[] { v.Estratos, v.Fundacao, v.Bolsões, v.Veios, v.Solo, v.Superficie, v.Pedras }) mixtures[s] = new(s);
        mixtures[v.Plantas] = new(v.Plantas, true);
    }
    string Pick(Blend? mix, string fallback, int x, int z, int salt)
    {
        if (mix == null) return fallback;
        if (!mixtures.TryGetValue(mix.Blocks, out var m)) mixtures[mix.Blocks] = m = new(mix.Blocks);
        double k = Max(1, mix.Scale), f = mix.Pattern switch { Pattern.Grãos => Hash(P.Seed, x, z, salt) / 4294967296d, Pattern.Faixas => .5 + .5 * Sin(x / k + 3 * Noise(x / k, z / k, salt)), _ => .5 + .72 * Noise(x / k, z / k, salt) };
        return m.Pick(f);
    }
    void Ground(int x, int z, ref Cell c)
    {
        var v = P.Nature; double k = Max(1, v.EscalaSolo);
        if (c.H >= v.SoloMinY && c.H <= v.SoloMaxY && c.Top == "grass_block") c.Top = mixtures[v.Superficie].Pick(.5 + .6 * Noise(x / k, z / k, 687));
        if (c.Biome is "snowy_taiga" or "frozen_peaks" or "snowy_slopes") c.Top = "snow_block";
    }
    string Lithology(int x, int y, int z, int depth)
    {
        var v = P.Nature; double k = Max(1, v.EscalaRocha), s = Max(1, v.EscalaSolo);
        if (depth < Clamp(v.EspessuraSolo, 1, 32) && y >= v.SoloMinY && y <= v.SoloMaxY) return mixtures[v.Solo].Pick(.5 + .65 * Noise(x / s, z / s, 796, y / s));
        double fold = Noise(x / k, z / k, 752, y / (2 * k));
        double contact = y + Clamp(v.Transicao, 0, 64) * fold;
        if (contact < v.MinY || contact > v.MaxY) return mixtures[v.Fundacao].Pick(.5 + .7 * fold);
        double t = y + fold * Clamp(v.Irregularidade, 0, 96);
        double volume = Noise((x + .4 * z) * 2 / k, (z - .4 * x) * 2 / k, 775, y * 2 / k);
        if (volume > 1 - Clamp(v.FrequenciaBolsões, 0, 100) * .019) return mixtures[v.Bolsões].Pick(.5 + .64 * fold);
        if (Abs(volume + .32 * fold) < Clamp(v.FrequenciaVeios, 0, 100) * .003) return mixtures[v.Veios].Pick(.5 + .6 * fold);
        int layer = (int)Floor(t / Clamp(v.Espessura, 1, 120));
        return mixtures[v.Estratos].Pick(Hash(P.Seed + 77, layer, 127) / 4294967296d);
    }
}

