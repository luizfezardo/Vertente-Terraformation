namespace Vertente;

public sealed class SurfaceCache
{
    readonly object sync = new();
    object? last;
    Cell[]? cells;
    public World Build(Project p, CancellationToken ct, Action<string> progress)
    {
        var key = new { p.Blank, p.Seed, p.N, p.Sea, p.Scale, p.Relief, p.Land, p.Heat, p.Wet, p.Trees, p.Flow, p.Warp, p.Erosion, p.Island, p.Height, p.RegionalTerrain, p.RegionScale, p.MountainGain, p.Detail, p.BiomeBlend, p.CliffSlope, p.GroveScale, p.Motor, p.Nature };
        var w = new World(p, ct);
        if (p.Ocean != null) return w.Generate(progress); if (p.N >= 1536 && p.Strokes.Count == 0) return w.Generate(progress);
        bool reused = true; lock (sync)
        {
            if (cells == null || !key.Equals(last))
            {
                reused = false; w.Generate(progress, "Superfície");
                last = key; cells = w.Map;
            }
            w.Map = (Cell[])cells.Clone();
        }
        if (reused) w.Stages.Single(s => s.Id == "Geologia").Run(w);
        foreach (string id in new[] { "Edição", "Flora", "Cobertura" })
        {
            ct.ThrowIfCancellationRequested(); progress(id); w.Stages.Single(s => s.Id == id).Run(w);
        }
        return w;
    }
}
