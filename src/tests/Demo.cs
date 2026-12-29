using Vertente;
using static Reader;
class Demo
{
    public static void Run(string path)
    {
        var p = new Project();
        var a = new World(p).Generate(); var b = new World(p, default, 1).Generate();
        Check(a.Map.SequenceEqual(b.Map) && a.Flora.SequenceEqual(b.Flora));
        Check(a.Map.Any(c => c.River)); Check(a.Map.All(c => c.Ore == null));
        var other = p.Copy(); other.TreeSeed = 12; Check(new World(other).Generate().Map.SequenceEqual(a.Map));
        for (int x = -102; x <= 102; x++) p.Strokes.Add(new("Estrada", x, (int)(16 * Math.Sin(x / 37d)), 3, 50, "cobblestone", -64, 319));
        p.Strokes.Add(new("Minério", 18, 32, 25, 58, "iron_ore", -25, 36, 6));
        History hist = new(); hist.Set(p); hist.Undo(); Check(hist.Current.Strokes.Count == 0); hist.Redo(); Check(hist.Current == p);
        Store.Save(path + ".vertente", p); var w = new World(Store.Load(path + ".vertente")).Generate();
        var cache = new SurfaceCache(); cache.Build(new Project(), default, _ => { }); var cached = cache.Build(p, default, _ => { }); Check(cached.Map.SequenceEqual(w.Map) && cached.Flora.SequenceEqual(w.Flora)); int ores = 0;
        for (int z = -128; z < 128; z++) for (int x = -128; x < 128; x++)
        {
            var c = w.At(x, z); if (c.Road) Check(w.Block(x, c.H + 1, z) == "air");
            for (int y = -64; y <= c.H; y++) if (w.Block(x, y, z).EndsWith("_ore"))
            {
                Check(y >= -25 && y <= 36 && c.H - y >= 6 && (x - 18) * (x - 18) + (z - 32) * (z - 32) <= 625); ores++;
            }
        }
        Check(ores > 0 && w.Flora.Count > 0); Console.WriteLine($"Veios: {ores}, canais: {w.Map.Count(c => c.River)}");
        new Java1201().Save(w, path); Reader.Verify(path, w);
        try { new Java1201().Save(w, path); throw new Exception(); } catch (IOException) { }
        Console.WriteLine("OK");
    }
}

