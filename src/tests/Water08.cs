using Vertente;
static class Water08
{
    public static void Run(string root)
    {
        void Test(bool ok, string what) { if (!ok) throw new Exception(what); }
        void Export(Project p, string name)
        {
            string file = Path.Combine(root, "VT08b-" + name); Store.Save(file + ".vertente", p);
            var w = new World(Store.Load(file + ".vertente")).Generate();
            Console.WriteLine(name + " spawn " + Java1201.SafeSpawn(w));
            new Java1201().Save(w, file); Reader.Verify(file, w);
        }
        Directory.CreateDirectory(root);
        var o = new Project { N = 128, Seed = 934, Motor = Motor.Avançado }; o.SetOcean([.. Project.Basin(63, 20), new(-40, -38, "granite")]);
        var sea = new World(o).Generate(); Test(sea.Flora.Count == 0 && sea.Map.All(c => c.H == 20 && c.Water == 62) && sea.Block(0, -39, 0) == "granite", "ocean");
        try { Project.Resolve([new(0, 319, "water")]); throw new Exception("gap"); } catch (InvalidDataException) { }
        Export(o, "Oceano");
        var sub = o.Copy(); sub.Strokes.Add(new("Rio", 0, 0, 9, 100, "sand", -64, 319, WaterSettings: new Hydro(4, 6, 60, Global: true, Adapt: true, Grade: true)));
        var edited = new World(sub).Generate(); Test(edited.At(0, 0).H == 16 && edited.At(0, 0).Water == 62, "submerged bed");
        sub.Strokes.Add(new("Gerar área", 0, 0, 1, 0, "stone", -64, 319, Area: [22, 22, 48, 22, 48, 48, 22, 48]));
        edited = new World(sub).Generate(); Test(!edited.At(30, 30).Plain && edited.At(-50, 0).Plain, "ocean lasso");
        foreach (int plane in new[] { -62, 318 }) { var extreme = o.Copy(); extreme.SetOcean(Project.Basin(plane, plane - 2)); var edge = new World(extreme).Generate(); Test(edge.Block(0, plane - 1, 0) == "water" && Java1201.SafeSpawn(edge).Y == plane, "extremes"); }
        foreach (string kind in new[] { "T", "Y", "Lago", "Serra" })
        {
            Project Build(bool flip)
            {
                var p = new Project
                {
                    N = 192,
                    Seed = 934,
                    Flow = 0,
                    Caves = false,
                    Trees = 0,
                    Erosion = false,
                    SpawnX = 0,
                    SpawnZ = -19,
                    Height = Enumerable.Range(0, 192 * 192).Select(i => (byte)(kind == "Serra" ? 76 + Math.Max(0, 76 - (int)Math.Sqrt(Math.Pow(i % 192 - 136, 2) + Math.Pow(i / 192 - 112, 2)) * 2) : 68)).ToArray()
                };
                List<Stroke> a = [], b = [];
                for (int t = -69; t <= 69; t++)
                {
                    var x = t; var z = kind == "Y" ? -Math.Abs(t) / 2 : 0;
                    if (kind != "Lago" || t == 0) a.Add(new(kind == "Lago" ? "Lago" : "Rio", x, z, kind == "Lago" ? 24 : 8, 100, "sand", -64, 319, Pass: 1, WaterSettings: new Hydro(5, 6, 70, 62, "clay", Adapt: true, Grade: true)));
                    if (t >= 0) b.Add(new("Rio", 0, t, 5, 100, "sand", -64, 319, Pass: 2, WaterSettings: new Hydro(3, 5, 60, 65, "gravel", Adapt: true, Grade: true)));
                }
                p.Strokes.AddRange(flip ? b.Concat(a) : a.Concat(b)); return p;
            }
            var p = Build(false); var w = new World(p).Generate(); var v = new World(Build(true)).Generate();
            int max = 0, wet = 0; for (int i = 0; i < w.Map.Length; i++)
            {
                var c = w.Map[i]; var d = v.Map[i];
                Test((c.H, c.Top, c.Water, c.River) == (d.H, d.Top, d.Water, d.River), "ordem");
                if (c.Water > c.H) wet++;
                if (c.BeforeWater != null) foreach (int j in new[] { i - 1, i + 1, i - 192, i + 192 }) if ((uint)j < w.Map.Length && Math.Abs(j % 192 - i % 192) < 2 && w.Map[j].BeforeWater != null) max = Math.Max(max, Math.Abs(c.H - w.Map[j].H));
            }
            for (int z = 0; z <= 69; z++) { var c = w.At(0, z); Test(c.H < c.Water && w.Block(0, c.Water, z) == "water", "canal"); }
            Console.WriteLine($"{kind} wet={wet} maxStep={max} order=OK floor={w.At(0, 0).H}"); Test(max <= 2, "salto");
            Export(p, kind);
        }
        Console.WriteLine("OK 0.8");
    }
}
