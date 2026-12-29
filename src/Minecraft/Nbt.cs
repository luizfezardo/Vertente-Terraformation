using System.Buffers.Binary;
using System.Text;
namespace Vertente;

public class Nbt : MemoryStream
{
    void I(int i) { Span<byte> b = stackalloc byte[4]; BinaryPrimitives.WriteInt32BigEndian(b, i); Write(b); }
    void L(long i) { I((int)(i >> 32)); I((int)i); }
    public void Text(string v)
    {
        var b = Encoding.UTF8.GetBytes(v); WriteByte((byte)(b.Length >> 8)); WriteByte((byte)b.Length); Write(b);
    }
    void Tag(byte type, string key) { WriteByte(type); Text(key); }
    public void Num(string k, int i) { Tag(3, k); I(i); }
    public void Big(string k, long i) { Tag(4, k); L(i); }
    public void Real(string k, double d) { Tag(6, k); L(BitConverter.DoubleToInt64Bits(d)); }
    public void Byte(string k, int i) { Tag(1, k); WriteByte((byte)i); }
    public void Str(string k, string s) { Tag(8, k); Text(s); }
    public void Begin(string k) => Tag(10, k);
    public void End() => WriteByte(0);
    public void List(string k, int count, byte type = 10) { Tag(9, k); WriteByte(type); I(count); }
    public void Pack(string key, int[] data, int bits)
    {
        int stride = 64 / bits; Tag(12, key); I((data.Length + stride - 1) / stride);
        for (int i = 0; i < data.Length; i += stride)
        {
            long word = 0;
            for (int j = 0; j < stride && i + j < data.Length; j++) word |= (long)data[i + j] << (bits * j);
            L(word);
        }
    }
    [ThreadStatic] static int[]? blockIndices, biomeIndices;
    public void Air() { Begin("block_states"); List("palette", 1); Str("Name", "minecraft:air"); End(); End(); }
    public void Palette(string key, string[] cells, bool biome = false)
    {
        var ids = new Dictionary<string, int>(); var indices = biome ? (biomeIndices ??= new int[64]) : (blockIndices ??= new int[4096]);
        for (int j = 0; j < cells.Length; j++) { var s = cells[j]; if (j > 0 && ReferenceEquals(s, cells[j - 1])) { indices[j] = indices[j - 1]; continue; } if (!ids.TryGetValue(s, out int v)) ids.Add(s, v = ids.Count); indices[j] = v; }
        Begin(key); List("palette", ids.Count, (byte)(biome ? 8 : 10));
        foreach (var s in ids.Keys)
        {
            if (biome) { Text("minecraft:" + s); continue; }
            var parts = s.Split('@'); Str("Name", "minecraft:" + parts[0]);
            if (parts.Length == 2) { Begin("Properties"); Str(parts[1] is "lower" or "upper" ? "half" : "axis", parts[1]); End(); }
            if (s.EndsWith("_leaves")) { Begin("Properties"); Str("persistent", "true"); Str("distance", "1"); Str("waterlogged", "false"); End(); }
            End();
        }
        if (ids.Count > 1) Pack("data", indices, Math.Max(biome ? 1 : 4, System.Numerics.BitOperations.Log2((uint)ids.Count - 1) + 1));
        End();
    }
}



