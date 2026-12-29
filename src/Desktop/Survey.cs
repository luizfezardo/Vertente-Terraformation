namespace Vertente;

static class Survey
{
    public static void Run(string path)
    {
        using var log = new StreamWriter(Path.Combine(path, "amostras.csv")) { AutoFlush = true };
        log.WriteLine("n;seed;min;max;altoRio;altoLago;rios;arvores;madeiraHorizontalSolo;salto4;vazios;ate62;63a86;87mais");
        foreach (var (n, seed) in new[] { (256, 78231), (512, 934), (512, 2026), (1024, 934), (2048, 934) })
        {
            var p = new Project { N = n, Motor = Motor.Avançado, RegionalTerrain = true, Island = false, Seed = seed, Scale = 190, Relief = 58, Land = 3, Heat = 55, Wet = 50, Trees = 44 };
            var w = new SurfaceCache().Build(p, default, _ => { }); int high = 0, lakes = 0, jumps = 0, logs = 0;
            for (int i = 0; i < n * n; i++)
            {
                var c = w.Map[i]; if (c.Water >= p.Sea + 36) { if (c.River) high++; else lakes++; }
                if (i % n != 0 && Math.Abs(c.H - w.Map[i - 1].H) >= 4) jumps++;
                if (c.H < w.Canopy[i] && w.Block(i % n - n / 2, c.H + 1, i / n - n / 2) is string b && (b.EndsWith("_log@x") || b.EndsWith("_log@z"))) logs++;
            }
            using var img = Atlas.Raster(w, (0, 0, false, false, 0), default); img.Save(Path.Combine(path, $"{n}-{seed}.png"));
            int holes = 0; for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) if (img.GetPixel(i, j).A == 0) holes++;
            log.WriteLine($"{n};{seed};{w.Map.Min(c => c.H)};{w.Map.Max(c => c.H)};{high};{lakes};{w.Map.Count(c => c.River)};{w.Stands.Count};{logs};{jumps};{holes};{w.Map.Count(c => c.Water > c.H && c.Water <= 62)};{w.Map.Count(c => c.Water > c.H && c.Water is >= 63 and <= 86)};{w.Map.Count(c => c.Water > c.H && c.Water >= 87)}");
        }
        foreach (string shape in new[] { "Plano", "Rampa", "Degrau" }) foreach (string name in new[] { "Lago", "Rio" })
        {
            var p = new Project { N = 256, Height = Enumerable.Range(0, 65536).Select(i => (byte)(shape == "Plano" ? 96 : shape == "Rampa" ? 73 + i % 256 / 5 : i % 256 < 128 ? 78 : 120)).ToArray(), Flow = 0, ForestEnabled = false, Erosion = false, Caves = false };
            for (int x = -40; x <= 40; x += 2) { if (name == "Lago" && x != 0) continue; p.Strokes.Add(new(name, x, 0, name == "Lago" ? 18 : 9, 100, "clay", -64, 319, Pass: 1, WaterSettings: new Hydro(5, 8, 65, Bed: "clay", Global: true, Adapt: true, Grade: true))); }
            var w = new World(p).Generate();
            using var img = Atlas.Raster(w, (0, 0, false, false, 0), default); img.Save(Path.Combine(path, shape + name + ".png"));
            using var section = Atlas.Raster(w, (7, 0, false, false, 0), default); section.Save(Path.Combine(path, shape + name + "-Z.png"));
            File.AppendAllText(Path.Combine(path, "agua.txt"), $"{shape} {name} wet={w.Map.Count(c => c.H < c.Water)} H={w.At(0, 0).H} water={w.At(0, 0).Water}\n");
        }
    }
}



