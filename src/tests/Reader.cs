using System.IO.Compression;
using System.Text;
using Map = System.Collections.Generic.Dictionary<string, object>;
partial class Reader(Stream stream) : BinaryReader(stream)
{
    int Int() => System.Net.IPAddress.NetworkToHostOrder(ReadInt32());
    string Text() => Encoding.UTF8.GetString(ReadBytes((ushort)System.Net.IPAddress.NetworkToHostOrder(ReadInt16())));
    object Value(int type)
    {
        switch (type)
        {
            case 1: return ReadByte();
            case 3: return Int();
            case 4: case 6: return System.Net.IPAddress.NetworkToHostOrder(ReadInt64());
            case 8: return Text();
            case 9: int t = ReadByte(); return Enumerable.Range(0, Int()).Select(_ => Value(t)).ToArray();
            case 10: Map m = new(); while ((t = ReadByte()) != 0) m.Add(Text(), Value(t)); return m;
            case 12: return Enumerable.Range(0, Int()).Select(_ => (long)Value(4)).ToArray();
            default: throw new InvalidDataException();
        }
    }
    Map Root() { Check(ReadByte() == 10 && Text() == ""); var m = (Map)Value(10); Check(BaseStream.ReadByte() == -1); return m; }
    public static void Check(bool b, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? label = null) { if (!b) throw new Exception(label); }
    static HashSet<string>? blocks, biomes;
    public static void Registry(string folder)
    {
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "reports/blocks.json")));
        foreach (var id in Vertente.Palette.Wood.Concat(Vertente.Palette.Foliage))
        {
            var states = doc.RootElement.GetProperty("minecraft:" + id).GetProperty("states").EnumerateArray().Select(e => e.GetProperty("properties")).ToArray();
            if (id.EndsWith("_leaves")) Check(states.Any(t => t.GetProperty("persistent").GetString() == "true" && t.GetProperty("distance").GetString() == "1" && t.GetProperty("waterlogged").GetString() == "false"));
            else foreach (string axis in new[] { "x", "y", "z" }) Check(states.Any(t => t.GetProperty("axis").GetString() == axis));
        }
        Console.WriteLine("OK: estados das 32 madeiras e 10 folhagens no registro Vanilla");
        blocks = doc.RootElement.EnumerateObject().Select(p => p.Name).ToHashSet();
        biomes = Directory.GetFiles(Path.Combine(folder, "data/minecraft/worldgen/biome"), "*.json").Select(f => "minecraft:" + Path.GetFileNameWithoutExtension(f)).ToHashSet();
        Console.WriteLine($"Vanilla: {blocks.Count} blocos, {biomes.Count} biomas");
    }
    static IEnumerable<string> Decode(Map m, bool bio)
    {
        var names = ((object[])m["palette"]).Select(v => bio ? (string)v : (string)((Map)v)["Name"]).ToArray();
        if (blocks != null) foreach (string name in names) Check((bio ? biomes! : blocks).Contains(name)); if (!bio)
        {
            int pos = 0;
            foreach (Map entry in (object[])m["palette"])
            {
                string id = names[pos]; if (id.EndsWith("_log") || id.EndsWith("_wood"))
                {
                    var axis = (string)((Map)entry["Properties"])["axis"]; Check(axis is "x" or "y" or "z"); names[pos] += "@" + axis;
                }
                if (id is "minecraft:tall_grass" or "minecraft:large_fern") { var half = (string)((Map)entry["Properties"])["half"]; Check(half is "lower" or "upper"); names[pos] += "@" + half; }
                if (id.EndsWith("_leaves")) { var state = (Map)entry["Properties"]; Check((string)state["persistent"] == "true" && (string)state["waterlogged"] == "false" && (string)state["distance"] == "1"); }
                pos++;
            }
        }
        int bits = Math.Max(bio ? 1 : 4, (int)Math.Ceiling(Math.Log2(names.Length))), n = 64 / bits;
        for (int i = 0; i < (bio ? 64 : 4096); i++) yield return names[names.Length == 1 ? 0 : (int)(((long[])m["data"])[i / n] >> (bits * (i % n))) & ((1 << bits) - 1)];
    }
    public static void Verify(string dir, Vertente.IWorld world)
    {
        new fNbt.NbtFile().LoadFromFile(dir + "/level.dat"); using var level = new Reader(new GZipStream(File.OpenRead(dir + "/level.dat"), CompressionMode.Decompress));
        var meta = (Map)level.Root()["Data"]; Check((int)meta["DataVersion"] == 3465);
        int sx = (int)meta["SpawnX"], sy = (int)meta["SpawnY"], sz = (int)meta["SpawnZ"];
        Check(Math.Abs(sx) < world.P.N / 2 && Math.Abs(sz) < world.P.N / 2 && sy <= 318 && sy == (world.P.Ocean != null ? Vertente.Vertical.Surface(world.At(sx, sz)) : world.At(sx, sz).H) + 1);
        Check((world.P.Ocean != null ? world.Block(sx, sy - 1, sz) == "water" : world.Block(sx, sy - 1, sz) is not ("air" or "water")) && world.Block(sx, sy, sz) == "air" && world.Block(sx, sy + 1, sz) == "air");
        HashSet<(int, int)> coords = []; Dictionary<string, int> counts = [];
        foreach (string path in Directory.GetFiles(dir + "/region", "*.mca"))
        {
            var parts = Path.GetFileName(path).Split('.');
            using var f = File.OpenRead(path); Check(f.Length % 4096 == 0); using var r = new Reader(f);
            for (int i = 0; i < 1024; i++)
            {
                f.Position = 4 * i; int loc = r.Int(); if (loc == 0) continue;
                f.Position = (loc >> 8) * 4096; int len = r.Int(); Check(len + 4 <= (loc & 255) * 4096 && r.ReadByte() == 2);
                var bytes = r.ReadBytes(len - 1); new fNbt.NbtFile().LoadFromBuffer(bytes, 0, bytes.Length, fNbt.NbtCompression.ZLib); using var z = new Reader(new ZLibStream(new MemoryStream(bytes), CompressionMode.Decompress)); var m = z.Root();
                int x = (int)m["xPos"], a = (int)m["zPos"]; Check(coords.Add((x, a)) && x == int.Parse(parts[1]) * 32 + i % 32 && a == int.Parse(parts[2]) * 32 + i / 32);
                Check((int)m["DataVersion"] == 3465 && ((object[])m["sections"]).Length == 24);
                if (!world.P.ForestEnabled)
                {
                    var hm = (Map)m["Heightmaps"];
                    int ReadY(string name, int idx) => (int)(((long[])hm[name])[idx / 7] >> (9 * (idx % 7)) & 511) - 65;
                    for (int k = 0; k < 256; k++) { var cell = world.At(x * 16 + k % 16, a * 16 + k / 16); Check(ReadY("WORLD_SURFACE", k) == Vertente.Vertical.Surface(cell)); Check(ReadY("OCEAN_FLOOR", k) == cell.H); }
                }
                foreach (Map s in (object[])m["sections"])
                {
                    int y = (sbyte)(byte)s["Y"] * 16; int j = 0;
                    foreach (string b in Decode((Map)s["block_states"], false))
                    {
                        Check(b == "minecraft:" + world.Block(x * 16 + j % 16, y + j / 256, a * 16 + j / 16 % 16)); j++; counts[b] = counts.GetValueOrDefault(b) + 1;
                    }
                    j = 0; foreach (string b in Decode((Map)s["biomes"], true)) { Check(b == "minecraft:" + world.At(x * 16 + j % 4 * 4, a * 16 + j / 4 % 4 * 4).Biome); j++; }
                }
            }
        }
        Check(coords.Count == world.P.N * world.P.N / 256); Console.WriteLine(coords.Count + " chunks verificados"); foreach (var kv in counts) Console.WriteLine(kv);
    }
}
