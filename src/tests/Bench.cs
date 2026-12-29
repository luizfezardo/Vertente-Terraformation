using Vertente;
using System.Diagnostics;
using System.IO.Compression;
using Map = System.Collections.Generic.Dictionary<string, object>;
partial class Reader
{
    public static void Benchmark(string dir, int n, bool legacy, long seed = 934, bool old = false)
    {
        var sw = Stopwatch.StartNew();
        var p = new Project { N = n, Motor = legacy ? Motor.Legado : Motor.Avançado, RegionalTerrain = true, Island = false, Seed = seed, Scale = 190, Relief = 58, Land = 3, Heat = 55, Wet = 50, Trees = 44 };
        var w = new SurfaceCache().Build(p, default, t => Console.WriteLine($"{sw.ElapsedMilliseconds} {t}"));
        Check(w.Map.All(c => c.Biome != null && c.Top != null && c.H >= -60 && c.H <= 295));
        var gen = sw.ElapsedMilliseconds;
        Console.WriteLine($"N={n} {p.Motor} model={gen}ms center={w.At(0, 0).H} range={w.Map.Min(c => c.H)}..{w.Map.Max(c => c.H)} trees={w.Stands.Count}");
        Console.WriteLine($"Seed {seed}");
        var guard = new Guard(dir);
        new Java1201().Save(w, dir, guard);
        Console.WriteLine($"observações={guard.Samples} visívelAntes={guard.Early} travado={guard.Locked}");
        Check(guard.Samples > 0 && guard.Early == old);
        if (old) return;
        var write = sw.ElapsedMilliseconds;
        using var level = new Reader(new GZipStream(File.OpenRead(dir + "/level.dat"), CompressionMode.Decompress));
        var info = (Map)level.Root()["Data"]; int sx = (int)info["SpawnX"], sz = (int)info["SpawnZ"], sy = (int)info["SpawnY"];
        Check(sx >= -n / 2 && sx < n / 2 && sz >= -n / 2 && sz < n / 2 && sy == w.At(sx, sz).H + 1 && w.Block(sx, sy - 1, sz) is not ("air" or "water") && w.Block(sx, sy, sz) == "air" && w.Block(sx, sy + 1, sz) == "air");
        Console.WriteLine($"spawn {sx} {sy} {sz} / {w.Block(sx, sy - 1, sz)} {w.Block(sx, sy, sz)} {w.Block(sx, sy + 1, sz)}");
        HashSet<(int, int)> seen = []; int half = n / 32, core = 0, edge = 0, corners = 0; long total = 0;
        foreach (var path in Directory.GetFiles(dir + "/region", "*.mca"))
        {
            var parts = Path.GetFileName(path).Split('.'); using var f = File.OpenRead(path); using var r = new Reader(f); var used = new HashSet<int>();
            for (int idx = 0; idx < 1024; idx++)
            {
                f.Position = idx * 4; int loc = r.Int(); if (loc == 0) continue;
                int start = loc >> 8, count = loc & 255; Check(start >= 2 && count > 0 && 4096L * (start + count) <= f.Length);
                for (int sector = start; sector < start + count; sector++) Check(used.Add(sector));
                f.Position = start * 4096; int length = r.Int(); Check(length + 4 <= count * 4096 && r.ReadByte() == 2);
                using var z = new Reader(new ZLibStream(new MemoryStream(r.ReadBytes(length - 1)), CompressionMode.Decompress));
                var m = z.Root(); int x = (int)m["xPos"], a = (int)m["zPos"];
                Check(x == int.Parse(parts[1]) * 32 + idx % 32 && a == int.Parse(parts[2]) * 32 + idx / 32 && seen.Add((x, a)));
                Check(x >= -half && a >= -half && x < half && a < half && (string)m["Status"] == "minecraft:full");
                bool ex = x == -half || x == half - 1, ez = a == -half || a == half - 1; if (ex && ez) corners++; else if (ex || ez) edge++; else core++;
                var sections = (object[])m["sections"]; Check(sections.Length == 24);
                var heights = (Map)m["Heightmaps"];
                var measured = new int[1024];
                int pos = 0;
                foreach (Map sec in sections)
                {
                    int baseY = (sbyte)(byte)sec["Y"] * 16; Check(baseY == -64 + 16 * pos++);
                    var data = (Map)sec["block_states"]; var ids = ((object[])data["palette"]).Select(o => { var entry = (Map)o; string b = ((string)entry["Name"])[10..]; if (entry.TryGetValue("Properties", out var prop)) { var state = (Map)prop; if (state.TryGetValue("axis", out var axis)) b += "@" + axis; if (state.TryGetValue("half", out var h)) b += "@" + h; } return b; }).ToArray();
                    int bits = Math.Max(4, (int)Math.Ceiling(Math.Log2(ids.Length))), stride = 64 / bits;
                    var packed = ids.Length == 1 ? null : (long[])data["data"];
                    for (int j = 0; j < 4096; j++)
                    {
                        string b = ids[packed == null ? 0 : (int)(packed[j / stride] >> (bits * (j % stride))) & ((1 << bits) - 1)];
                        int xx = x * 16 + (j & 15), zz = a * 16 + (j >> 4 & 15), yy = baseY + (j >> 8);
                        if (b != "air")
                        {
                            int k = j & 255, top = yy + 65; measured[k] = top;
                            if (!BlockSet.Plant(b)) { measured[k + 256] = top; if (b != "water") measured[k + 512] = top; if (!b.EndsWith("_leaves", StringComparison.Ordinal)) measured[k + 768] = top; }
                        }
                        if (b != w.Block(xx, yy, zz)) throw new Exception($"divergence {xx} {yy} {zz}");
                    }
                    total += 4096;
                }
                int offset = 0;
                foreach (string name in new[] { "WORLD_SURFACE", "MOTION_BLOCKING", "OCEAN_FLOOR", "MOTION_BLOCKING_NO_LEAVES" })
                {
                    var values = (long[])heights[name];
                    for (int k = 0; k < 256; k++) Check((int)(values[k / 7] >> (9 * (k % 7)) & 511) == measured[offset++]);
                }
            }
        }
        Check(seen.Count == n * n / 256 && corners == 4);
        Console.WriteLine($"OK N={n} generated={gen}ms export={write - gen}ms read={sw.ElapsedMilliseconds - write}ms expected={n * n / 256} actual={seen.Count} interior={core} edge={edge} corners={corners} voxels={total} peakMiB={Process.GetCurrentProcess().PeakWorkingSet64 / 1048576}");
    }
}


