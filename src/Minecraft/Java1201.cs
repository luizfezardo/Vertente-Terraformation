using System.IO.Compression;
using System.Buffers.Binary;
namespace Vertente;

public partial class Java1201 : IExporter
{
    const int Version = 3465;
    static void Level(IWorld w, string path, string name)
    {
        var p = w.P; var n = new Nbt(); n.Begin(""); n.Begin("Data"); n.Num("DataVersion", Version); n.Num("version", 19133);
        n.Begin("Version"); n.Str("Name", "1.20.1"); n.Num("Id", Version); n.Str("Series", "main"); n.Byte("Snapshot", 0); n.End();
        n.Str("LevelName", name); n.Num("GameType", p.Mode); n.Byte("Difficulty", p.Difficulty); n.Byte("allowCommands", 1); n.Byte("initialized", 1);
        n.Big("LastPlayed", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()); n.Big("Time", 1000); n.Big("DayTime", 1000);
        var (x, y, z) = SafeSpawn(w); n.Num("SpawnX", x); n.Num("SpawnZ", z); n.Num("SpawnY", y);
        if (p.Border) { n.Real("BorderCenterX", 0); n.Real("BorderCenterZ", 0); n.Real("BorderSize", p.N); n.Real("BorderSizeLerpTarget", p.N); }
        n.Begin("DragonFight"); n.Byte("NeedsStateScanning", 1); n.Byte("DragonKilled", 0); n.Byte("PreviouslyKilled", 0); n.End(); n.Begin("GameRules"); n.Str("spawnRadius", "0"); n.End();
        bool boat = p.Ocean != null && w.Block(x, y - 1, z) == "water" && p.Mode != 3;
        if (boat) LaunchBoat(path, x, y, z);
        n.Begin("DataPacks"); n.List("Enabled", boat ? 2 : 1, 8); n.Text("vanilla"); if (boat) n.Text("file/vertente"); n.List("Disabled", 0, 8); n.End();
        n.Begin("WorldGenSettings"); n.Big("seed", p.Seed); n.Byte("generate_features", p.Void ? 0 : 1); n.Byte("bonus_chest", 0); n.Begin("dimensions");
        foreach (string dim in new[] { "overworld", "the_nether", "the_end" })
        {
            n.Begin("minecraft:" + dim); n.Str("type", "minecraft:" + dim); n.Begin("generator");
            if (dim == "overworld" && p.Void)
            {
                n.Str("type", "minecraft:flat"); n.Begin("settings"); n.Str("biome", "minecraft:the_void"); n.Byte("features", 0); n.Byte("lakes", 0); n.List("structure_overrides", 0, 8);
                n.List("layers", 1); n.Str("block", "minecraft:air"); n.Num("height", 1); n.End(); n.End();
            }
            else
            {
                string id = dim.Replace("the_", ""); n.Str("type", "minecraft:noise"); n.Str("settings", "minecraft:" + id); n.Begin("biome_source");
                if (id == "end") n.Str("type", "minecraft:the_end"); else { n.Str("type", "minecraft:multi_noise"); n.Str("preset", "minecraft:" + id); }
                n.End();
            }
            n.End(); n.End();
        }
        n.End(); n.End(); n.End(); n.End();
        using var file = File.Create(Path.Combine(path, "level.pending")); using var gz = new GZipStream(file, CompressionLevel.Optimal); gz.Write(n.ToArray());
    }
    static byte[] Chunk(IWorld w, int cx, int cz)
    {
        var n = new Nbt(); n.Begin(""); n.Num("DataVersion", Version); n.Num("xPos", cx); n.Num("zPos", cz); n.Num("yPos", -4); n.Str("Status", "minecraft:full");
        n.Big("InhabitedTime", 0); n.Big("LastUpdate", 0); n.Byte("isLightOn", 0); n.List("block_entities", 0); n.List("block_ticks", 0); n.List("fluid_ticks", 0);
        n.Begin("structures"); n.Begin("starts"); n.End(); n.Begin("References"); n.End(); n.End();
        var motion = new int[256]; var surface = new int[256]; var floor = new int[256]; var bare = new int[256];
        var blocks = blockBuffer ??= new string[4096]; var bio = biomeBuffer ??= new string[64];
        int roof = 319;
        if (w is IColumnWorld cw)
        {
            roof = -64;
            for (int i = 0; i < 256; i++) roof = Math.Max(roof, cw.ColumnTop(cx * 16 + i % 16, cz * 16 + i / 16));
        }
        n.List("sections", 24);
        for (int s = Vertical.Bottom / 16; s <= Vertical.Top / 16; s++)
        {
            n.Byte("Y", s);
            if (s * 16 > roof) { n.Air(); n.Palette("biomes", bio, true); n.End(); continue; }
            for (int k = 0; k < 256; k++)
            {
                int x = cx * 16 + k % 16, z = cz * 16 + k / 16; var c = w.At(x, z);
                if ((k & 51) == 0) for (int t = 0; t < 4; t++) bio[t * 16 + k / 64 * 4 + k % 16 / 4] = c.Biome;
                for (int t = 0; t < 16; t++)
                {
                    int y = s * 16 + t; string b = w.Block(x, y, z);
                    blocks[t * 256 + k] = b;
                    if (b == "air") continue; surface[k] = y - Vertical.Bottom + 1; if (y > c.H && BlockSet.Plant(b)) continue; motion[k] = surface[k]; if (b != "water") floor[k] = y - Vertical.Bottom + 1; if (y <= c.H || !b.EndsWith("_leaves", StringComparison.Ordinal)) bare[k] = y - Vertical.Bottom + 1;
                }
            }
            n.Palette("block_states", blocks); n.Palette("biomes", bio, true); n.End();
        }
        n.Begin("Heightmaps"); n.Pack("WORLD_SURFACE", surface, 9); n.Pack("OCEAN_FLOOR", floor, 9); n.Pack("MOTION_BLOCKING", motion, 9); n.Pack("MOTION_BLOCKING_NO_LEAVES", bare, 9); n.End(); n.End();
        using var buf = new MemoryStream(); using (var zip = new ZLibStream(buf, CompressionLevel.Fastest, true)) zip.Write(n.ToArray()); return buf.ToArray();
    }
    public void Save(IWorld w, string path, IProgress<int>? progress = null, CancellationToken token = default)
    {
        path = Path.GetFullPath(path); if (Directory.Exists(path) || File.Exists(path)) throw new IOException("Destino existente. Escolha outro nome.");
        string tmp = path + "." + Guid.NewGuid() + ".tmp";
        try
        {
            foreach (var d in new[] { "region", "entities", "poi", "data" }) Directory.CreateDirectory(Path.Combine(tmp, d));
            token.ThrowIfCancellationRequested();
            int m = w.P.N / 32, done = 0;
            var chunks = from z in Enumerable.Range(-m, 2 * m) from x in Enumerable.Range(-m, 2 * m) group (x, z) by (rx: x >> 5, rz: z >> 5);
            foreach (var g in chunks)
            {
                using var f = File.Create(Path.Combine(tmp, "region", $"r.{g.Key.rx}.{g.Key.rz}.mca")); byte[] header = new byte[8192]; f.Position = 8192;
                foreach (var batch in g.Chunk(16))
                {
                    var data = new byte[batch.Length][];
                    Parallel.For(0, batch.Length, new ParallelOptions { MaxDegreeOfParallelism = 6, CancellationToken = token }, i => data[i] = Chunk(w, batch[i].x, batch[i].z));
                    for (int i = 0; i < data.Length; i++)
                    {
                        var (x, z) = batch[i]; int idx = 4 * ((x & 31) + 32 * (z & 31)); var b = data[i]; int count = (b.Length + 4100) / 4096;
                        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(idx), (int)(f.Position / 4096) * 256 + count);
                        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(idx + 4096), (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                        byte[] len = new byte[4]; BinaryPrimitives.WriteInt32BigEndian(len, b.Length + 1); f.Write(len); f.WriteByte(2); f.Write(b); f.Position = (f.Position + 4095) / 4096 * 4096;
                        int prev = done * 100 / (4 * m * m); done++; int pct = done * 100 / (4 * m * m); if (pct > prev && pct < 100) progress?.Report(pct);
                    }
                }
                f.SetLength(f.Position); f.Position = 0; f.Write(header);
            }
            token.ThrowIfCancellationRequested();
            ValidateCoverage(tmp, m, token);
            // Minecraft discovers a save from level.dat. Never expose that name in staging.
            Level(w, tmp, Path.GetFileName(path));
            token.ThrowIfCancellationRequested();
            Directory.Move(tmp, path);
            File.Move(Path.Combine(path, "level.pending"), Path.Combine(path, "level.dat"));
            progress?.Report(100);
        }
        catch { if (Directory.Exists(tmp)) Directory.Delete(tmp, true); throw; }
    }
}
