using static System.Math;
namespace Vertente;

public partial class World
{
    public byte[] CoverClass { get; private set; } = [];
    public List<(int X, int Z)> FallenSites { get; } = [];
    public Dictionary<int, string> BuriedRock { get; } = new();
    void Decorate()
    {
        if (!Advanced) return;
        CoverClass = new byte[Map.Length]; byte kind = 4;
        var quotas = new Dictionary<(int, int), int>();
        var sites = new HashSet<(int, int)>();
        bool Spaced(int x, int z)
        {
            int d = Clamp(P.Nature.DistanciaCaidos, 1, 128);
            for (int i = -d; i <= d; i++) for (int j = -d; j <= d; j++) if (i * i + j * j < d * d && sites.Contains((x + i, z + j))) return false; return true;
        }
        var v = P.Nature; double k = Max(2, v.EscalaMancha);
        bool Available(int x, int z)
        {
            if (x < -N / 2 || z < -N / 2 || x >= N / 2 || z >= N / 2) return false;
            var c = At(x, z); return !c.Plain && !c.Road && !c.River && !c.Edited && (c.BeforeWater == null || c.TransitionOnly) && c.H >= c.Water && Canopy[Index(x, z)] < c.H && c.Top is "grass_block" or "coarse_dirt" or "stone" or "andesite";
        }
        void Place(int x, int z, int h, string id) { if (h > 319) return; int i = Index(x, z); CoverClass[i] = kind; Flora[Key(x, h, z)] = id; Canopy[i] = Max(Canopy[i], h); }
        for (int pass = 0; pass < 2; pass++) for (int z = -N / 2; z < N / 2; z++)
        {
            options.CancellationToken.ThrowIfCancellationRequested();
            for (int x = -N / 2; x < N / 2; x++)
            {
                if (!Available(x, z)) continue;
                var c = At(x, z); int h = c.H + 1;
                int slope = Max(Abs(c.H - At(x + 1, z).H), Abs(c.H - At(x, z + 1).H));
                uint a = Hash(P.Seed, x, z, 854);
                if (pass == 0)
                {
                    int roll = (int)(a % 1000);
                    if (roll < v.PedrasPorMil)
                    {
                        int r = 1 + (int)(Hash(P.Seed, x, z, 879) % Clamp(v.RaioPedra, 1, 6));
                        for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++)
                        {
                            double q = r * r * (.88 + .32 * Noise((x + i) * .63, (z + j) * .63, 898)) - i * i - j * j * (1 + (a % 5) * .2) + .55 * i * j; int ground = At(x + i, z + j).H;
                            if (q < 0 || !Available(x + i, z + j) || Abs(ground - c.H) > 1) continue;
                            BuriedRock[Index(x + i, z + j)] = mixtures[v.Pedras].Pick(.5 + .7 * Noise((x + i) * .3, (z + j) * .3, 882));
                            int crown = 1 + (int)(Sqrt(q) * .74);
                            if (v.AcomodarRochedos) crown = Max(0, crown + c.H - ground - (q < r * r * .26 ? 1 : 0));
                            for (int t = 0; t < crown; t++) Place(x + i, z + j, ground + 1 + t, mixtures[v.Pedras].Pick(.5 + .7 * Noise((x + i) * .3, (z + j) * .3, 882, t * .4)));
                        }
                    }
                    else if (P.ForestEnabled && Hash(P.Seed, x, z, 953) % 100 < Clamp(v.TentativasCaidosPct, 0, 100) && Hash(P.Seed, x, z, 954) % 1000 < v.CaidosPorMil && quotas.GetValueOrDefault((x >> 6, z >> 6)) < v.MaxCaidos64 && Spaced(x, z))
                    {
                        int dx = (int)(a >> 16 & 1), dz = 1 - dx, len = 3 + (int)(a >> 8) % 5;
                        if (Enumerable.Range(0, len).All(i => Available(x + i * dx, z + i * dz) && At(x + i * dx, z + i * dz).H == c.H))
                        { sites.Add((x, z)); FallenSites.Add((x, z)); quotas[(x >> 6, z >> 6)] = 1 + quotas.GetValueOrDefault((x >> 6, z >> 6)); for (int t = 0; t < len; t++) Place(x + t * dx, z + t * dz, h, (c.Heat < 40 ? "spruce_log" : "oak_log") + (dx == 1 ? "@x" : "@z")); }
                    }
                    continue;
                }
                if (!P.ForestEnabled || c.Top != "grass_block" || c.Wet < v.UmidadeMin || c.Wet > v.UmidadeMax || slope > v.DecliveMax || c.H < v.AltitudeMin || c.H > v.AltitudeMax) continue;
                kind = 2; double patch = Field(x / k, z / k, 912), edge = Canopy[Index(Clamp(x + 2, -N / 2, N / 2 - 1), z)] > h ? 1.25 : 1;
                if (Hash(P.Seed, x, z, 919) % 1000 < v.ArbustosPorMil && patch > .08) { Place(x, z, h, c.Heat < 35 ? "spruce_leaves" : "azalea_leaves"); if (a % 2 == 0) Place(x, z, h + 1, "azalea_leaves"); continue; }
                if (a % 10000 >= v.Densidade * 100 * edge * Max(0, 1 + patch * 1.75) * (.32 + c.Wet * .011)) continue;
                double pick = .5 + .57 * Noise(x / k, z / k, 930) + .31 * (Hash(P.Seed, x, z, 931) / 4294967296d - .5);
                string plant = mixtures[v.Plantas].Pick(pick);
                if ((plant == "fern" || plant == "large_fern") && c.Wet < 40 || plant == "blue_orchid" && c.Biome != "swamp") continue;
                if (plant is "tall_grass" or "large_fern") { Place(x, z, h, plant + "@lower"); Place(x, z, h + 1, plant + "@upper"); }
                else Place(x, z, h, plant);
            }
        }
    }
}





