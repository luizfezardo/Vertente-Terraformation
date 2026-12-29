using static System.Math;
namespace Vertente;

public partial class World
{
    public int[] Canopy { get; private set; } = [];
    public List<(int X, int Z, string Species, int Seed)> Stands { get; } = [];
    readonly List<int> placedKeys = [];
    readonly List<(int Start, int Count, bool Fallen, bool Dead)> spans = [];
    public TreeModel Individual(int index)
    {
        var tree = Stands[index]; var span = spans[index];
        var blocks = new Dictionary<Voxel, string>(span.Count); int ground = At(tree.X, tree.Z).H;
        for (int i = span.Start; i < span.Start + span.Count; i++)
        {
            int key = placedKeys[i], col = key % Map.Length;
            blocks.Add(new(col % N - N / 2 - tree.X, key / Map.Length - 64 - ground, col / N - N / 2 - tree.Z), Flora[key]);
        }
        return new(blocks, span.Fallen, span.Dead);
    }
    public ITreeGenerator Generator { get; set; } = new BranchingTree();
    public static int TreeKey(long seed, int x, int z) => (int)Hash(seed, x, z, 151);
    static readonly Dictionary<string, Species> defaults = Palette.Families.ToDictionary(x => x, x => { var v = SpeciesCatalog.Vanilla(x); v.Family = null; return v; });
    static readonly Species legacy = new();
    static Species Natural(Cell c, int slope, int sea, uint sample)
    {
        if (c.Biome is "taiga" or "snowy_slopes" || c.H > sea + 55 || c.Heat < 28 || slope >= 3) return defaults["spruce"];
        if (c.Biome == "cherry_grove") return defaults["cherry"];
        if (c.Biome == "savanna" || c.Wet < 26) return defaults["acacia"];
        if (c.Biome == "jungle") return defaults["jungle"];
        if (c.Wet > 77 && c.H < sea + 9) return defaults["mangrove"];
        if (c.Wet > 65 && sample % 4 == 0) return defaults["dark_oak"];
        return defaults[sample % 100 < (uint)Clamp(64 - c.Wet / 2, 8, 60) ? "birch" : "oak"];
    }
    void Forest()
    {
        Canopy = new int[Map.Length]; Array.Fill(Canopy, Vertical.Bottom - 1);
        Flora.Clear(); Stands.Clear(); placedKeys.Clear(); spans.Clear(); if (!P.ForestEnabled) return;
        long seed = P.TreeSeed ?? P.Seed + 211;
        var cache = new Dictionary<string, ForestBrush>();
        var standard = new ForestBrush { Spacing = 3, Cluster = 0, Clearings = 0, Moisture = 0 };
        var centers = new Dictionary<(int, int), List<(int X, int Z, int Gap)>>();
        int maxGap = 1;
        bool Excluded(Cell v) => v.Road || v.River || v.BeforeWater != null && !v.TransitionOnly || v.H < v.Water;
        for (int z = -N / 2; z < N / 2; z++) for (int x = -N / 2; x < N / 2; x++)
        {
            if (x == -N / 2) options.CancellationToken.ThrowIfCancellationRequested();
            var c = At(x, z);
            if (c.Trees == 0 || Excluded(c) || (c.Top != "grass_block" && (c.Plant == null || c.Top is not ("dirt" or "coarse_dirt" or "snow_block")))) continue;
            var brush = standard;
            if (c.Plant?.ForestData is string data)
            {
                if (!cache.TryGetValue(data, out brush)) { brush = ForestBrush.Read(data); brush.Validate(); cache[data] = brush; }
                if (brush.Soils.Length > 0 && !brush.Soils.Split(',', StringSplitOptions.TrimEntries).Contains(c.Top)) continue;
                if (brush.Biomes.Length > 0 && !brush.Biomes.Split(',', StringSplitOptions.TrimEntries).Contains(c.Biome)) continue;
            }
            uint chance = Hash(seed, x, z, 3);
            double rate = c.Trees / (c.Plant == null ? 3000d : 650d);
            if (brush.Cluster > 0) rate *= Max(0, 1 + brush.Cluster * .023 * Noise(x / Max(1d, brush.ClusterScale), z / Max(1d, brush.ClusterScale), 450));
            if (brush.Clearings > 0 && Noise(x / 23d, z / 23d, 451) > 1 - brush.Clearings * .02) continue;
            rate *= 1 + brush.Moisture * .01 * (c.Wet / 50d - 1);
            if (chance / 4294967296d >= rate) continue;
            int slope = 0; for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++) slope = Max(slope, Abs(At(x + dx, z + dz).H - c.H));
            if (slope > brush.MaxSlope) continue;
            int separation = brush.Spacing + (int)(Hash(seed, x, z, 888) % 3); bool skip = false; int search = Max(maxGap, separation);
            for (int a = (x - search) >> 3; a <= (x + search) >> 3 && !skip; a++) for (int b = (z - search) >> 3; b <= (z + search) >> 3; b++)
            {
                if (!centers.TryGetValue((a, b), out var group)) continue;
                foreach (var e in group) { int gap = Max(e.Gap, separation); if ((e.X - x) * (e.X - x) + (e.Z - z) * (e.Z - z) < gap * gap) { skip = true; break; } }
            }
            if (skip) continue;
            uint pick = Hash(seed, x, z, 4);
            Species species = Natural(c, slope, P.Sea, pick);
            if (brush.Mode != PlantMode.Automático)
            {
                int Weight(Species v) => brush.Mode == PlantMode.Misto ? v.Chance(c.Biome) : v.Weight;
                int sum = brush.Mix.Sum(Weight); if (sum == 0) continue;
                int t = (int)(pick % sum);
                foreach (var candidate in brush.Mix) if ((t -= Weight(candidate)) < 0) { species = candidate; break; }
            }
            else if (c.Plant is { ForestData: null } old)
            {
                if (old.Material == "Personalizada") species = legacy;
                else if (defaults.TryGetValue(old.Material, out var selected)) species = selected;
            }
            int treeSeed = TreeKey(seed, x, z);
            if (Advanced && brush.Mode == PlantMode.Automático) { species = species.Copy(); species.Branches = Max(3, species.Branches); species.Lean = 12; species.Min += 1; species.Max += 5; species.Crown += 2; species.Height += 2; species.Jitter = 48; species.Roots = 2; species.Dead = 0; if (species.Trunk == "birch_log") { species.Crown = 5; species.Height = 8; species.Length = 2; } if (species.Trunk == "spruce_log") { species.Height = 11; species.Branches = 7; species.Forks = 0; species.Length = 2; } }
            if (brush.Mode == PlantMode.Vanilla && species.Family == null && Palette.Families.Contains(species.Name)) species = SpeciesCatalog.Vanilla(species.Name);
            var model = Generator.Generate(species, treeSeed); var map = model.Blocks;
            bool trimmed = false;
            foreach (var point in map.Keys.ToArray())
            {
                int u = x + point.X, v = z + point.Z, y = c.H + point.Y;
                if (y > Vertical.Top || u < -N / 2 || u >= N / 2 || v < -N / 2 || v >= N / 2) { skip = true; break; }
                var ground = At(u, v);
                if (ground.Plain != c.Plain || Excluded(ground) || !Within(c.Plant?.Area, u, v) || Flora.ContainsKey(Key(u, y, v)) || y <= ground.H || model.Fallen && y != ground.H + 1)
                {
                    if (model.Fallen || point == new Voxel(0, 1, 0)) { skip = true; break; }
                    map.Remove(point); trimmed = true;
                }
            }
            if (skip) continue;
            if (trimmed)
            {
                var wood = map.Where(p => p.Value.Contains('@')).ToDictionary();
                BranchingTree.KeepConnected(wood);
                foreach (var key in map.Keys.ToArray()) if (map[key].Contains('@') && !wood.ContainsKey(key)) map.Remove(key);
                if (!model.Fallen && wood.Count < species.Min) continue;
                BranchingTree.KeepConnected(map);
            }
            if (!model.Dead && species.Density > 15 && map.Values.Count(t => t.EndsWith("_leaves")) < Min(9, species.Crown)) continue;
            if (c.Plant != null && !model.Fallen && map.Any(kv => kv.Value.Contains('@') && kv.Key.Y == 1 && At(x + kv.Key.X, z + kv.Key.Z).H < c.H)) continue;
            if (map.Count == 0 || !model.Fallen && map.Count < species.Min) continue;
            spans.Add((placedKeys.Count, map.Count, model.Fallen, model.Dead)); foreach (var (point, material) in map)
            {
                int u = x + point.X, v = z + point.Z, y = c.H + point.Y;
                placedKeys.Add(Key(u, y, v)); Flora.Add(Key(u, y, v), material); int idx = Index(u, v); Canopy[idx] = Max(Canopy[idx], y);
            }
            if (!centers.TryGetValue((x >> 3, z >> 3), out var bucket)) centers[(x >> 3, z >> 3)] = bucket = [];
            bucket.Add((x, z, separation)); maxGap = Max(maxGap, separation); Stands.Add((x, z, species.Name, treeSeed));
        }
    }
}








