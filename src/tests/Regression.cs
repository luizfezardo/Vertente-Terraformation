using Vertente;
using static Reader;
class Regression
{
    public static void Run(string path)
    {
        var p = new Project { N = 64, Land = 24, Relief = 0, Trees = 0, Caves = false, Name = "Camadas" };
        var seed = p.Seed; p.Roll(); Check(seed != p.Seed); seed = p.Seed; p.FixedSeed = true; p.Roll(); Check(seed == p.Seed);
        var a = new Project { N = 64, Seed = seed }; var b = a.Copy(); b.Seed++; Check(!new World(a).Generate().Map.SequenceEqual(new World(b).Generate().Map));
        p.Strokes.Add(new("Vegetação", 0, 0, 29, 100, "Personalizada", -64, 319));
        p.Strokes.Add(new("Material", 15, 15, 4, 50, "mud_bricks", -64, 319));
        p.Strokes.Add(new("Estrada", 0, 0, 6, 50, "oak_planks", -64, 319));
        var s = new Stroke("Minério", 0, 0, 21, 35, "diamond_ore", 0, 80, 15, 5, Pass: 4, MaxDepth: 55);
        p.Strokes.Add(s); var low = new World(p).Generate(); p.Strokes.Add(s with { Power = 150, Pass = 5 });
        Store.Save(path + ".vertente", p); var loaded = Store.Load(path + ".vertente"); Check(loaded.Name == p.Name && loaded.FixedSeed && loaded.Strokes.SequenceEqual(p.Strokes));
        var w = new World(loaded).Generate(); Check(w.Map.All(c => !c.River && c.H == 86)); Check(w.At(0, 0).Weight == 185 && w.At(0, 0).Road && w.At(15, 15).Top == "mud_bricks" && w.Flora.Count > 0);
        int Count(World v) { int n = 0; for (int z = -22; z <= 22; z++) for (int x = -22; x <= 22; x++) for (int y = 0; y <= 80; y++) if (v.Block(x, y, z) == "diamond_ore") { Check(86 - y >= 15 && 86 - y <= 55); n++; } return n; }
        int l = Count(low), h = Count(w); Check(l > 0 && h > l); Console.WriteLine($"Diamante 35% = {l}, 185% = {h}");
        var source = new CancellationTokenSource(); try { new SurfaceCache().Build(p, source.Token, _ => source.Cancel()); throw new Exception("cancel"); } catch (OperationCanceledException) { }
        new Java1201().Save(w, path); Reader.Verify(path, w);
    }
}

