using System.Buffers.Binary;
namespace Vertente;

public partial class Java1201
{
    [ThreadStatic] static string[]? blockBuffer, biomeBuffer;
    public static (int X, int Y, int Z) SafeSpawn(IWorld w)
    {
        int h = w.P.N / 2; long best = long.MaxValue; (int, int, int) point = default;
        for (int z = -h + 1; z < h - 1; z++) for (int x = -h + 1; x < h - 1; x++)
        {
            long dx = x - (long)w.P.SpawnX, dz = z - (long)w.P.SpawnZ, d = dx * dx + dz * dz;
            if (d >= best) continue;
            var c = w.At(x, z); int y = c.H + 1;
            if (w.P.Ocean != null && c.Water > c.H && c.Water <= 317 && w.Block(x, c.Water, z) == "water" && w.Block(x, c.Water + 1, z) == "air" && w.Block(x, c.Water + 2, z) == "air")
            {
                point = (x, c.Water + 1, z); best = d; if (d == 0) return point; continue;
            }
            if (w is IColumnWorld column && column.ColumnTop(x, z) != c.H) continue;
            if (y > 318 || y < -63 || c.Water >= y || w.Block(x, y - 1, z) is "air" or "water" or "lava" or "cactus" or "magma_block" or "dirt_path" or "mud" || w.Block(x, y, z) != "air" || w.Block(x, y + 1, z) != "air") continue;
            bool clear = true;
            for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) { var a = w.At(x + i, z + j); if (a.H < a.Water || Math.Abs(a.H - c.H) > 1) clear = false; }
            if (clear) { point = (x, y, z); best = d; if (d == 0) return point; }
        }
        if (best == long.MaxValue) throw new InvalidDataException("Sem spawn seguro. Crie uma área seca e nivelada de 3 × 3 com dois blocos de ar acima do centro.");
        return point;
    }
    static void ValidateCoverage(string dir, int m, CancellationToken ct)
    {
        var header = new byte[4096]; int total = 0;
        foreach (var file in Directory.EnumerateFiles(Path.Combine(dir, "region"), "*.mca"))
        {
            ct.ThrowIfCancellationRequested(); var name = Path.GetFileName(file).Split('.'); int rx = int.Parse(name[1]), rz = int.Parse(name[2]);
            using var f = File.OpenRead(file); f.ReadExactly(header); var occupied = new HashSet<int>();
            for (int i = 0; i < 1024; i++)
            {
                int x = rx * 32 + i % 32, z = rz * 32 + i / 32;
                int loc = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(4 * i)); int start = loc >> 8, n = loc & 255;
                if (x < -m || z < -m || x >= m || z >= m) { if (loc != 0) throw new InvalidDataException("Chunk fora do projeto."); continue; }
                if (start < 2 || n == 0 || (start + n) * 4096L > f.Length) throw new InvalidDataException($"Chunk inválido em {x}, {z}.");
                for (int j = start; j < start + n; j++) if (!occupied.Add(j)) throw new InvalidDataException("Setor compartilhado.");
                total++;
            }
        }
        if (total != 4 * m * m) throw new InvalidDataException($"Cobertura incompleta. {total} de {4 * m * m} chunks.");
    }
}
