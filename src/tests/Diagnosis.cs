using Vertente;
class Diagnosis
{
    public static void Run()
    {
        foreach (string tool in new[] { "Lago", "Suavizar" })
        {
            var p = new Project { N = 128, Flow = 0, Sea = 0, Trees = 0, Caves = false, Erosion = false, Height = Enumerable.Range(0, 16384).Select(i => (byte)(tool == "Lago" ? 120 : 120 + (i % 128 + i / 128) % 2)).ToArray() };
            for (int j = -48; j <= 48; j += 4) p.Strokes.Add(new(tool, j, 0, 8, 80, "gravel", -64, 319, Pass: 1));
            var w = new World(p).Generate(); var changes = w.Map.Select((c, i) => c.H - p.Height[i]).ToArray();
            Console.WriteLine($"{tool} min Y {w.Map.Min(c => c.H)}, delta {changes.Min()}..{changes.Max()}, soma {changes.Sum()}");
        }
    }
}
