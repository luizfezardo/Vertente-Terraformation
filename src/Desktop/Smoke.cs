namespace Vertente;

partial class Studio
{
    public void Smoke(string dir)
    {
        WindowState = FormWindowState.Normal; ClientSize = new(1280, 800); Opacity = 0; Show(); Application.DoEvents();
        var w = new World(Store.Load(Path.Combine(dir, "Serra-Demo.vertente"))).Generate();
        if (ore.Text != "iron_ore" || material.Text != "gravel") throw new InvalidOperationException("Combo"); history.Set(w.P); grid.SelectedObject = w.P; right.AutoScrollPosition = Point.Empty; atlas.W = w;
        foreach (bool iso in new[] { false, true })
        {
            atlas.Three = iso; atlas.Render(); PerformLayout();
            using Bitmap screenshot = new(Width, Height); DrawToBitmap(screenshot, new(0, 0, Width, Height));
            screenshot.Save(Path.Combine(dir, iso ? "3D.png" : "2D.png"), System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}



