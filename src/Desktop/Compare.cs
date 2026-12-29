namespace Vertente;

static class Compare
{
    public static void Run(string path)
    {
        Directory.CreateDirectory(path);
        using var log = new StreamWriter(Path.Combine(path, "medidas.csv")); log.WriteLine("cenário;molhadas;divergências_ordem;salto_entre_editadas;salto_com_vizinhas;colunas_editadas");
        foreach (string name in new[] { "T", "Y", "Serra", "Lago" })
        {
            var p = Store.Load(Path.Combine(path, "..", "..", "rio08", "VT08b-" + name + ".vertente"));
            var w = new World(p).Generate(); p = p.Copy(); p.Strokes = p.Strokes.OrderByDescending(s => s.Pass).ToList(); var r = new World(p).Generate();
            int wet = 0, diff = 0, step = 0, total = 0, count = 0;
            for (int i = 0; i < w.Map.Length; i++)
            {
                var c = w.Map[i]; var v = r.Map[i]; if (c.H < c.Water) wet++; if ((c.H, c.Water, c.Top, c.River) != (v.H, v.Water, v.Top, v.River)) diff++;
                if (c.BeforeWater == null) continue; count++;
                foreach (int j in new[] { i - 1, i + 1, i - w.N, i + w.N }) if ((uint)j < w.Map.Length && Math.Abs(j % w.N - i % w.N) < 2)
                {
                    int delta = Math.Abs(c.H - w.Map[j].H); total = Math.Max(total, delta); if (w.Map[j].BeforeWater != null) step = Math.Max(step, delta);
                }
            }
            log.WriteLine($"{name};{wet};{diff};{step};{total};{count}");
            foreach (int view in new[] { 0, 7 }) { using var img = Atlas.Raster(w, (view, 0, false, false, 0), default); img.Save(Path.Combine(path, $"{name}-{view}.png")); }
        }
    }
}
