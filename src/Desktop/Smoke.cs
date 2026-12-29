namespace Vertente;

partial class Studio
{
    public void Smoke(string dir)
    {
        WindowState = FormWindowState.Normal; ClientSize = new(1280, 800); Opacity = 0; Show(); Application.DoEvents();
        var w = new World(Store.Load(Path.Combine(dir, "Serra-Demo.vertente"))).Generate();
        if (ore.Text != "iron_ore" || material.Text != "gravel") throw new InvalidOperationException("Combo"); history.Set(w.P); grid.SelectedObject = w.P; right.AutoScrollPosition = Point.Empty; atlas.W = w;
        ShowHome(dir); OceanPanel(new Project(), Path.Combine(dir, "Oceano.png")); Catalog(biome, Path.Combine(dir, "Catalogo.png"));
        var testWorld = new World(Store.Load(Path.Combine(dir, "Veredas.vertente"))).Generate();
        var snapshot = testWorld.Flora.ToArray();
        foreach (bool three in new[] { false, true })
        {
            var hashes = new HashSet<string>();
            foreach (int filter in new[] { 7, 6, 5, 3, 0 })
            {
                using var testImage = Atlas.Raster(testWorld, (0, 0, false, three, 0), default, filter);
                string file = Path.Combine(dir, $"Filtro-{(three ? 3 : 2)}D-{filter}.png"); testImage.Save(file);
                hashes.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file))));
            }
            if (hashes.Count != 5 || !snapshot.SequenceEqual(testWorld.Flora)) throw new Exception("Filtros de prévia");
        }
        var testProject = new Project { N = 256, Relief = 0, Land = 34, Flow = 0, Trees = 0 };
        var flat = new World(testProject).Generate();
        var marks = Enumerable.Range(-40, 81).Select(i => new Stroke("Rio", i, (int)(12 * Math.Sin(i / 16d)), 9, 100, "clay", -64, 319, WaterSettings: new Hydro(5, 8, 65, Global: true, Adapt: true, Grade: true))).ToArray();
        var plan = flat.PlanWater(marks, default);
        using (var overlay = Atlas.Raster(flat, (0, 0, false, false, 0), default, 0, plan)) ConfirmWater(plan, overlay, Path.Combine(dir, "Margem.png"));
        var ticks = 0;
        using var heartbeat = new System.Windows.Forms.Timer { Interval = 15 };
        heartbeat.Tick += (_, _) => ticks++; heartbeat.Start();
        settings = w.P.Copy(); settings.N = 512; settings.FixedSeed = true; Generate();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        while (cancel != null && clock.Elapsed.TotalSeconds < 90) { Application.DoEvents(); Thread.Sleep(3); }
        if (cancel != null || atlas.W?.N != 512 || ticks == 0 || P.Seed != w.P.Seed) throw new Exception("loading");
        File.WriteAllText(Path.Combine(dir, "Carga.txt"), $"512 x 512 • {clock.ElapsedMilliseconds} ms • {ticks} eventos de temporizador processados durante a operação");
        heartbeat.Stop(); history.Set(w.P); atlas.W = w; grid.SelectedObject = w.P;
        Choose("Estrada"); if (!right.Contains(material) || right.Contains(ore)) throw new Exception("Estrada");
        Choose("Vegetação"); if (!right.Contains(tree) || right.Contains(material)) throw new Exception("Vegetação");
        Choose("Lago"); if (!right.Contains(localLevel) || right.Contains(riverDepth.Parent)) throw new Exception("Lago");
        Choose("Rio"); if (!right.Contains(localLevel) || !right.Contains(riverDepth.Parent)) throw new Exception("Rio");
        Choose("Suavizar"); if (!right.Contains(preserve.Parent) || right.Contains(shore)) throw new Exception("Suavizar");
        Choose("Minério"); if (!right.Contains(ore) || right.Contains(tree) || right.Contains(grid)) throw new Exception("Minério");
        Choose("Rio");
        foreach (var s in SpeciesCatalog.Presets()) Gallery(s, dir); Choose("Vegetação"); tree.SelectItem(1); EditSpecies(dir); tree.SelectItem(3); EditSpecies(dir); tree.SelectItem(2); custom = [SpeciesCatalog.Presets()[4], SpeciesCatalog.Presets()[2]]; EditSpecies(dir);
        foreach (string project in new[] { "Veredas", "Varzea", "Arboreto" })
        {
            string sample = Path.Combine(dir, project + ".vertente");
            if (!File.Exists(sample) && project != "Arboreto") continue;
            if (File.Exists(sample)) { atlas.W = new World(Store.Load(sample)).Generate(); history.Set(atlas.W.P); RestoreBrush(atlas.W.P); Text = $"Vertente   /   {P.Name}   •   {P.Seed}"; }
            foreach (bool iso in new[] { false, true })
            {
                atlas.Three = iso; var task = atlas.RenderAsync(default); while (!task.IsCompleted) { Application.DoEvents(); Thread.Sleep(5); }
                task.GetAwaiter().GetResult(); PerformLayout();
                using Bitmap screenshot = new(Width, Height); DrawToBitmap(screenshot, new(0, 0, Width, Height));
                screenshot.Save(Path.Combine(dir, (project == "Arboreto" ? "" : project + "-") + (iso ? "3D.png" : "2D.png")), System.Drawing.Imaging.ImageFormat.Png);
            }
        }
    }
}
