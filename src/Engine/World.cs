using static System.Math;
namespace Vertente;

public record Stage(string Id, string[] Requires, Action<World> Run);
public partial class World : IColumnWorld
{
    public int ColumnTop(int x, int z) => Max(Bridges.TryGetValue(Index(x, z), out var span) ? span.Y : -65, Max(Vertical.Surface(At(x, z)), Canopy[Index(x, z)]));
    public Project P { get; }
    public int N => P.N;
    public Cell[] Map;
    public int Index(int x, int z) => x + N / 2 + (z + N / 2) * N;
    public Cell At(int x, int z) => Map[Index(Clamp(x, -N / 2, N / 2 - 1), Clamp(z, -N / 2, N / 2 - 1))];
    readonly ParallelOptions options;
    public List<Stage> Stages = [
    new("Relevo",[],w=>w.Rows(w.Terrain)),
 new("Erosão",["Relevo"],w=>{if(w.P.Erosion)w.Smooth();}),
 new("Drenagem",["Erosão"],w=>{if(w.DiagnosticMode is 1 or 2)w.Drain();else w.RouteWater();}),
 new("Clima",["Drenagem"],w=>w.Rows(w.Climate)),
 new("Biomas",["Clima"],w=>w.Rows(w.AssignBiome)),new("Geologia",["Biomas"],w=>w.PrepareRock()),new("Superfície",["Geologia"],w=>w.Rows(w.FinishGround)),new("Edição",["Superfície"],w=>{w.Replay();}),
 new("Flora",["Edição"],w=>w.Forest()),new("Cobertura",["Flora"],w=>w.Decorate())];
    public World(Project p, CancellationToken ct = default, int threads = -1)
    {
        if (p.N < 32 || p.N > 2048 || p.N % 32 != 0 || p.Scale <= 0 || p.Version != 1) throw new InvalidDataException("Projeto incompatível");
        P = p; Map = new Cell[N * N]; continental = Advanced ? new float[Map.Length] : []; options = new() { CancellationToken = ct, MaxDegreeOfParallelism = threads < 0 ? Math.Clamp(Environment.ProcessorCount - 1, 1, 8) : threads };
    }
    public World Generate(Action<string>? report = null, string until = "Cobertura")
    {
        HashSet<string> done = [], active = [];
        void Visit(string id)
        {
            if (done.Contains(id)) return; if (!active.Add(id)) throw new InvalidOperationException("Ciclo no grafo");
            var stage = Stages.Single(s => s.Id == id); foreach (var dep in stage.Requires) Visit(dep);
            options.CancellationToken.ThrowIfCancellationRequested(); report?.Invoke(id); if (P.Ocean == null || P.Strokes.Any(s => s.Tool == "Gerar área") || id is "Edição" or "Flora" or "Cobertura" or "Geologia") stage.Run(this); done.Add(id);
        }
        Visit(until); return this;
    }
    void Rows(Action<int, int> fn)
    {
        int tiles = (N + 63) / 64;
        Parallel.For(0, tiles * tiles, options, t =>
        {
            int sx = t % tiles * 64 - N / 2, sz = t / tiles * 64 - N / 2;
            for (int z = sz; z < Min(sz + 64, N / 2); z++)
                for (int x = sx; x < Min(sx + 64, N / 2); x++) fn(x, z);
        });
    }
    static uint Hash(long seed, int x, int z, int y = 0)
    {
        ulong a = (ulong)seed + (ulong)x * 0x9e3779b97f4a7c15UL + (ulong)z * 0xd1b54a32d192ed03UL + (ulong)y * 0x94d049bb133111ebUL;
        a = (a ^ (a >> 30)) * 0xbf58476d1ce4e5b9UL; a = (a ^ (a >> 27)) * 0x94d049bb133111ebUL; return (uint)(a ^ (a >> 31));
    }
    static double Mix(double a, double b, double t) => a + (b - a) * t * t * (3 - 2 * t);
    struct Sample { public bool Valid; public long Seed; public double X, Z, Low, High; public int K; }
    [ThreadStatic] static Sample[]? columnSamples;
    double Noise(double x, double z, int salt, double y = 0)
    {
        int i = (int)Floor(x), j = (int)Floor(z), k = (int)Floor(y); double u = x - i, v = z - j;
        double H(int a, int b, int c) => Hash(P.Seed + salt, a, b, c) / 2147483648.0 - 1;
        double Slice(int c) => Mix(Mix(H(i, j, c), H(i + 1, j, c), u), Mix(H(i, j + 1, c), H(i + 1, j + 1, c), u), v);
        if (salt is 703 or 704 or 752 or 775 or 796)
        {
            ref var cache = ref (columnSamples ??= new Sample[128])[salt - 700];
            if (!cache.Valid || cache.X != x || cache.Z != z || cache.K != k || cache.Seed != P.Seed)
            {
                cache = new() { Valid = true, Seed = P.Seed, X = x, Z = z, K = k, Low = Slice(k), High = Slice(k + 1) };
            }
            return Mix(cache.Low, cache.High, y - k);
        }
        return y == 0 ? Slice(0) : Mix(Slice(k), Slice(k + 1), y - k);
    }
    void Terrain(int x, int z)
    {
        int i = Index(x, z);
        if (Advanced && P.Height == null)
        {
            double shore = P.Island ? .42 - 1.12 * (x * x + z * z) * 4d / (N * N) + .15 * Field(x / 160d, z / 160d, 711) : 0;
            double h0 = Clamp(Relief(x, z, shore, out continental[i]), -58, 295);
            Map[i] = new() { Elevation = (float)h0, H = (int)Round(h0), Continent = continental[i], Water = -65, Flow = 1 }; return;
        }
        double a = (x + P.Warp * Noise(x / 75d, z / 75d, 12)) / (double)P.Scale, b = (z + P.Warp * Noise(x / 85d, z / 85d, 13)) / P.Scale;
        double f = 0, ridge = 0;
        for (int t = 0; t < 6; t++) { double k = 1 << t; f += Noise(a * k, b * k, 25 + t) / k; ridge += Pow(1 - Abs(Noise(a * k, b * k, 55 + t)), 3) / k; }
        double coast = P.Island ? 0.42 - 1.12 * (x * x + z * z) * 4.0 / (N * N) : 0;
        double h = P.Sea + P.Land + P.Relief * (coast + .42 * f + .52 * Noise(a * .45, b * .45, 8) + .48 * (ridge - .6));
        if (P.RegionalTerrain && P.Height == null) h = Elevation(x, z, a, b, coast, f, ridge);

        Map[i] = new() { Elevation = (float)Clamp(P.Height == null ? h : P.Height[i], -58, 295), Continent = Advanced ? continental[i] : 0, H = Clamp(P.Height == null ? (int)Round(h) : P.Height[i], -58, 295), Water = -65, Flow = 1 };
    }
    void Smooth()
    {
        if (Advanced) { Relax(); return; }
        var old = Map; Map = (Cell[])old.Clone();
        Rows((x, z) =>
        {
            if (Abs(x) >= N / 2 - 1 || Abs(z) >= N / 2 - 1) return; int i = Index(x, z);
            double avg = (old[i - 1].H + old[i + 1].H + old[i - N].H + old[i + N].H) * .25;
            Map[i].H += (int)Round((avg - old[i].H) * .65); Map[i].Elevation += Map[i].H - old[i].H;
        });
    }
    void Climate(int x, int z)
    {
        ref var c = ref Map[Index(x, z)];
        c.Heat = Clamp((int)(P.Heat + 30 * Noise(x / 118d, z / 118d, 103) - .55 * (c.H - P.Sea)), 0, 100);
        c.Wet = Clamp((int)(P.Wet + 36 * Noise(x / 95d, z / 95d, 105) + Min(20, c.Flow / 10)), 0, 100);
        if (P.RegionalTerrain || Advanced) Transition(x, z, ref c);
        if (Advanced) ClimateField(x, z, ref c);
    }
    void AssignBiome(int x, int z)
    {
        ref var c = ref Map[Index(x, z)];
        c.Biome = c.River ? "river" : c.H < P.Sea ? "ocean" : c.H < c.Water ? "river" : c.H <= P.Sea + 1 ? "beach" : c.Heat < 12 ? "snowy_plains" : c.Heat < 30 ? "taiga" : c.Heat > 65 && c.Wet < 40 ? "desert" : c.Wet > 70 && c.Heat > 65 ? "jungle" : c.Wet > 53 ? "forest" : "plains";
        if (Advanced && c.H > P.Sea + 1 && c.Water < c.H && !c.River)
        {
            if (c.Heat < 16) c.Biome = c.H > P.Sea + 62 ? "frozen_peaks" : "snowy_taiga";
            else if (c.Wet > 72 && c.H < P.Sea + 9) c.Biome = "swamp";
            else if (c.H > P.Sea + 40 && c.Heat < 35) c.Biome = "meadow";
            else if (c.Wet > 62 && c.Heat < 52) c.Biome = "birch_forest";
            else if (c.Heat > 59 && c.Wet < 48) c.Biome = "savanna";
        }
    }
    void FinishGround(int x, int z)
    {
        ref var c = ref Map[Index(x, z)];
        c.Top = c.Biome switch { "beach" or "desert" or "ocean" => "sand", "river" => "gravel", "snowy_plains" => "snow_block", _ => "grass_block" };
        if (P.RegionalTerrain || Advanced) SurfacePalette(x, z, ref c);
        if (Advanced) Ground(x, z, ref c);
        c.Trees = c.Biome switch { "forest" or "jungle" or "taiga" or "birch_forest" or "snowy_taiga" => P.Trees, _ => P.Trees / 6 }; if (P.RegionalTerrain) c.Trees = Grove(x, z, c);
    }
}
