using static System.Math;
namespace Vertente;

public partial class World
{
    // Seeds are domain-separated by field, and weights are continuous across chunk boundaries.
    double Elevation(int x, int z, double a, double b, double coast, double fractal, double ridge)
    {
        double scale = Clamp(P.RegionScale, 24, 4096);
        double continental = Noise(x / scale, z / scale, 310);
        double ranges = Noise(a * .62, b * .62, 311);
        double weight = Clamp(.5 + 1.4 * ranges + .35 * continental, 0, 1);
        double hills = .29 * fractal + .46 * continental;
        double upland = .38 * fractal + .54 * continental + (.26 + .72 * ridge) * Clamp(P.MountainGain, 0, 150) / 100d;
        double detail = Noise(a * 11, b * 11, 312) * Clamp(P.Detail, 0, 100) / 1500d;
        return P.Sea + P.Land + P.Relief * (coast + Mix(hills, upland, weight) + detail);
    }
    void Transition(int x, int z, ref Cell c)
    {
        double blend = Clamp(P.BiomeBlend, 0, 100) / 100d;
        double local = Noise(x / 13d, z / 13d, 320) * blend;
        int upwind = At(x - 10, z).H;
        c.Heat = Clamp(c.Heat + (int)Round(9 * local), 0, 100);
        c.Wet = Clamp(c.Wet + (int)Round(14 * local + Max(0, 8 - Abs(c.H - P.Sea)) - Min(18, Max(0, upwind - c.H) * .45)), 0, 100);
    }
    void SurfacePalette(int x, int z, ref Cell c)
    {
        if (c.H <= c.Water || c.River || c.H <= P.Sea + 1) return;
        int slope = Max(Abs(At(x - 1, z).H - At(x + 1, z).H), Abs(At(x, z - 1).H - At(x, z + 1).H));
        if (slope >= 2 * Clamp(P.CliffSlope, 1, 50)) { c.Top = Noise(x / 32d, z / 32d, 322) > 0 ? "andesite" : "stone"; c.Biome = "stony_peaks"; }
        else if (c.Heat < 12 && c.H > P.Sea + 50) c.Biome = "snowy_slopes";
        else if (c.Heat > 60 && c.Wet < 43 && c.Top == "grass_block") c.Biome = "savanna";
    }
    int Grove(int x, int z, Cell c)
    {
        if (c.Top != "grass_block") return 0;
        int scale = Clamp(P.GroveScale, 4, 512);
        return Clamp((int)Round(c.Trees * (1 + .92 * Noise((double)x / scale, (double)z / scale, 325))), 0, 100);
    }
}
