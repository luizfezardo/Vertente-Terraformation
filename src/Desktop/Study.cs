using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
namespace Vertente;

static class Study
{
    public static void Run(string path)
    {
        Directory.CreateDirectory(path);

        using var report = new StreamWriter(Path.Combine(path, "medidas.csv")); report.AutoFlush = true;
        report.WriteLine("mapa;seed;variante;ms;planos;centros;linhas16;maxReta;diagonalNO;rio;agua;arvores;biomas");
        foreach (string kind in new[] { "Medieval", "Continente", "Ilha" }) foreach (int seed in new[] { 78231, 934, 2026 }) foreach (int mode in new[] { 0, 3 })
        {
            bool plain = kind == "Medieval";
            var p = new Project { N = 512, Sea = 62, Seed = seed, RegionalTerrain = true, Island = kind == "Ilha", Scale = plain ? 180 : 190, Relief = plain ? 19 : 58, Land = plain ? 15 : 3, Heat = plain ? 59 : 55, Wet = plain ? 57 : 50, Trees = plain ? 31 : 44 };
            if (mode == 3) p.Motor = Motor.Avançado; var timer = Stopwatch.StartNew(); var w = new World(p) { Trace = true, DiagnosticMode = mode };
            string prefix = Path.Combine(path, kind + seed + "-" + mode + "-");
            bool save = seed == 78231 || seed == 934 || seed == 2026;
            void Raster(string name, Func<int, int> color)
            {
                if (!save) return;
                int[] values = Enumerable.Range(0, p.N * p.N).Select(i => unchecked((int)0xff000000) | color(i)).ToArray();
                using Bitmap img = new(p.N, p.N); var b = img.LockBits(new Rectangle(0, 0, p.N, p.N), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb); Marshal.Copy(values, 0, b.Scan0, values.Length); img.UnlockBits(b); img.Save(prefix + name + ".png");
            }
            int Grey(int h) => Math.Clamp(3 * h - 95, 0, 255) * 0x010101;
            w.Generate(id => { if (id == "Erosão") Raster("1-bruta", i => Grey(w.Map[i].H)); if (id == "Drenagem") Raster("2-erodida", i => Grey(w.Map[i].H)); }, save ? "Cobertura" : "Superfície");
            timer.Stop();
            var route = w.Route!; var levels = w.Fill!; var ch = w.Channels!; int lines = 0, max = 0, nw = 0, flat = 0;
            for (int i = 0; i < route.Length; i++)
            {
                int j = route[i]; if (j < 0) continue; if (levels[i] == levels[j]) flat++;
                if (!ch[i]) continue;
                int d = j - i, k = i, n = 0; if (d == -513) nw++;
                while (k >= 0 && ch[k] && route[k] - k == d) { n++; k = route[k]; if (n > p.N) throw new Exception("loop"); }
                if (n >= 16) lines++; max = Math.Max(n, max);
            }
            report.WriteLine($"{kind};{seed};{mode};{timer.ElapsedMilliseconds};{flat};{ch.Count(x => x)};{lines};{max};{nw};{w.Map.Count(c => c.River)};{w.Map.Count(c => c.Water > c.H)};{w.Stands.Count};{w.Map.Select(v => v.Biome).Distinct().Count()}");
            Raster("3-preenchida", i => Grey(levels[i])); Raster("4-fluxo", i => (int)Math.Min(255, Math.Log2(w.Map[i].Flow) * 20) * 0x010101);
            Raster("5-canais", i => ch[i] ? 0x69defa : 0x162535); Raster("6-agua", i => w.Map[i].Water > w.Map[i].H ? 0x2d92c1 : 0x29342d);
            if (save) { using var img = Atlas.Raster(w, (0, 10, false, false, 0), default); img.Save(prefix + "7-paisagem.png"); if (mode == 3) { using var section = Atlas.Raster(w, (7, 0, false, false, 0), default); section.Save(prefix + "8-geologia.png"); } }
        }
    }
}






