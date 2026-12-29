using static System.Math;
namespace Vertente;

public partial class World
{
    bool Advanced => P.Motor == Motor.Avançado;
    readonly float[] continental;
    // Rotating the lattice per octave keeps ridge and continental scales independent.
    double Field(double x, double z, int salt, int octaves = 3)
    {
        double sum = 0, w = .56;
        for (int i = 0; i < octaves; i++) { sum += w * Noise(x, z, salt + i); w *= .48; (x, z) = (1.61 * x - 1.22 * z, 1.22 * x + 1.61 * z); }
        return sum;
    }
    double Relief(int x, int z, double coast, out float land)
    {
        double u = x + P.Warp * Field(x / 96d, z / 96d, 510), v = z + P.Warp * Field(z / 96d, x / 96d, 520);
        double scale = Clamp(P.RegionScale, 32, 4096);
        land = (float)Field((u - .41 * v) / scale, (v + .41 * u) / scale, 530, 4);
        double a = u / P.Scale, b = v / P.Scale;
        double province = Field(a * .72, b * .72, 541) + land * .58;
        double mountains = Clamp((province + .14) * 1.65, 0, 1);
        double ridge = 1 - Abs(Field(a * 1.8, b * 1.8, 551, 5));
        double valley = Exp(-Pow(Field(a * .83, b * .83, 560) * 9, 2));
        double hills = Field(a * 1.47, b * 1.47, 570, 4);
        double plains = .12 * hills + .07 * Field(a * 3, b * 3, 580);
        double peaks = Pow(ridge, 3) * Clamp(P.MountainGain, 0, 180) / 52d + .29 * hills;
        double shape = .98 * land + Mix(plains, peaks, mountains) - valley * Clamp(P.Nature.Vales, 0, 100) * .004 + coast;
        return P.Sea + P.Land + P.Relief * (shape + Field(a * 12, b * 12, 590) * Clamp(P.Detail, 0, 100) / 1550d);
    }
    void Relax()
    {
        for (int step = 0; step < Clamp(P.Nature.Erosao, 0, 8); step++)
        {
            var heights = Map.Select(c => c.Elevation).ToArray();
            Rows((x, z) =>
            {
                int i = Index(x, z); if (i % N == 0 || i % N == N - 1 || i < N || i >= Map.Length - N) return;
                float h = heights[i];
                float Transfer(int j) { float d = heights[j] - h; return .07f * d + .14f * Sign(d) * Max(0, Abs(d) - 1.4f); }
                float next = h + Transfer(i - 1) + Transfer(i + 1) + Transfer(i - N) + Transfer(i + N);
                Map[i].Elevation = next; Map[i].H = (int)Round(next);
            });
        }
    }
    void ClimateField(int x, int z, ref Cell c)
    {
        double k = Clamp(P.Nature.EscalaClima, 16, 2048), edge = Clamp(P.BiomeBlend, 0, 100) * .004;
        c.Heat = Clamp((int)(.25 * c.Heat + .75 * P.Heat + Field(x / k, z / k, 621) * 48 - (c.H - P.Sea) * .42 + edge * Noise(x / 8d, z / 8d, 630) * 10), 0, 100);
        c.Wet = Clamp((int)(.35 * c.Wet + .65 * P.Wet + Field(x / k, z / k, 640) * 57 - 18 * c.Continent + Min(12, Log2(c.Flow + 1))), 0, 100);
    }
    double Density(int x, int y, int z, Cell c)
    {
        double solid = c.H + .5 - y;
        if (!P.Caves || y <= -60 || solid < 7 || P.Nature.Cavidades <= 0) return solid;
        double strength = Clamp(P.Nature.Cavidades, 1, 100) * .0024;
        double a = Abs(Noise(x / 31d, z / 31d, 703, y / 21d)) - strength;
        if (a > 0) return Min(solid, a * 23);
        double b = Abs(Noise((x + .37 * z) / 45d, (z - .37 * x) / 45d, 704, y / 17d)) - strength * 1.85;
        return Min(solid, Max(a, b) * 23);
    }
}
