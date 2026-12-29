using System.IO.Compression;
using System.Diagnostics;
namespace Vertente;

partial class Studio
{
    bool dirty; readonly SurfaceCache cache = new();
    void Preset(int i)
    {
        if (i == 0) return;
        (settings.Scale, settings.Relief, settings.Land, settings.Heat, settings.Wet, settings.Trees, settings.Island) = i switch
        {
            1 => (130, 22, 10, 58, 45, 27, false),
            2 => (92, 108, 32, 35, 60, 36, true),
            3 => (38, 43, -6, 85, 85, 68, false),
            4 => (190, 58, 3, 55, 50, 44, false),
            5 => (99, 38, 20, 62, 87, 100, false),
            6 => (80, 30, 23, 95, 5, 0, false),
            7 => (145, 34, 24, 24, 65, 66, false),
            8 => (62, 102, 20, 90, 10, 0, true),
            9 => (48, 92, 32, 88, 18, 3, false),
            10 => (180, 19, 15, 59, 57, 31, false),
            _ => (76, 45, -1, 68, 60, 42, true)
        };
        grid.Refresh();
    }
    void Generate()
    {
        if (settings.Ocean != null) settings.SetOcean(settings.Ocean);
        if (settings.N % 32 != 0 || settings.N < 32 || settings.N > 2048 || settings.Scale < 1 || (settings.Ocean == null && settings.Sea is < -59 or > 295) || settings.Mode is < 0 or > 3 || settings.Difficulty is < 0 or > 3 || Math.Abs((long)settings.SpawnX) >= settings.N / 2 || Math.Abs((long)settings.SpawnZ) >= settings.N / 2) throw new ArgumentException("N deve ser múltiplo de 32 entre 32 e 2048. Confira Scale, Sea, Spawn, Mode e Difficulty.");
        if (settings.N != P.N) settings.Height = null;
        if (settings.Height != null && !settings.FixedSeed) status.Text = "Base PNG importada"; settings.Roll(); Change(settings.Copy(), settings.N != P.N);
    }
    void Change(Project p, bool fit = false) { if (fit) { atlas.Fit(); atlas.Selection.Clear(); } history.Set(p); dirty = true; pending = p; RefreshWorld(); }
    void Busy(bool active)
    {
        atlas.Enabled = left.Enabled = right.Enabled = bar.Enabled = !active;
        if (active) cancel = new(); else { cancel?.Dispose(); cancel = null; }
    }
    async void RefreshWorld()
    {
        SyncLayers(); settings = P.Copy(); grid.SelectedObject = settings; Busy(true); var watch = Stopwatch.StartNew();
        try
        {
            var token = cancel!.Token; IProgress<string> report = new Progress<string>(s => { int i = Array.IndexOf(new[] { "Relevo", "Erosão", "Drenagem", "Clima", "Biomas", "Geologia", "Superfície", "Edição", "Flora", "Cobertura" }, s); status.Text = $"Etapa {i + 1}/10   •   {s}   •   Esc cancela"; });
            var world = await Task.Run(() => cache.Build(P, token, report.Report)); status.Text = "Etapa 10/10   •   Renderizando mapa…"; var previous = atlas.W; atlas.W = world; try { await atlas.RenderAsync(token); } catch { atlas.W = previous; throw; }
            Text = $"Vertente   /   {P.Name}   •   {P.Seed}";
            status.Text = $"{P.N} × {P.N}    •    Semente {P.Seed}    •    {watch.ElapsedMilliseconds} ms    •    {P.Strokes.Count} marcas    •    Roda para zoom, botão direito para mover";
        }
        catch (Exception e) { if (atlas.W != null) { history.Set(atlas.W.P); pending = P; SyncLayers(); settings = P.Copy(); grid.SelectedObject = settings; } status.Text = e.Message; if (e is not OperationCanceledException) Error(e); }
        finally { Busy(false); atlas.Focus(); }
    }
    async void PaintStroke()
    {
        if (low.Value > high.Value) { status.Text = "Y mínimo deve ser menor ou igual ao máximo."; return; }
        var p = P.Copy(); var area = atlas.Selection.Count >= 3 ? atlas.Selection.SelectMany(pt => new[] { pt.X, pt.Y }).ToArray() : null;
        if (tool == "Minério" && depth.Value > maxDepth.Value) { status.Text = "Profundidade mínima acima da máxima"; return; }
        string mat = tool == "Vegetação" ? tree.Text : tool == "Minério" ? ore.Text : tool == "Bioma" ? biome.Text : material.Text;
        string? snapshot = tool == "Vegetação" ? BrushSnapshot() : null; Point? last = null;
        foreach (var pt in atlas.Draft)
        {
            var a = last ?? pt; int dx = pt.X - a.X, dz = pt.Y - a.Y; int steps = Math.Max(Math.Abs(dx), Math.Abs(dz)); int spacing = tool is "Rio" or "Lago" or "Estrada" ? 1 : Math.Max(1, atlas.Radius / 2);
            if (last != null && steps < spacing) continue;
            for (int j = 0; j <= steps; j += spacing)
            {
                if (j == 0 && last != null) continue;
                int x = a.X + dx * j / Math.Max(1, steps), z = a.Y + dz * j / Math.Max(1, steps);
                if (x < -p.N / 2 || z < -p.N / 2 || x >= p.N / 2 || z >= p.N / 2) continue;
                p.Strokes.Add(new(tool, x, z, atlas.Radius, (int)power.Value, mat, (int)low.Value, (int)high.Value, (int)depth.Value, (int)size.Value, host.Text, square.Checked, area, (int)maxDepth.Value, P.Strokes.Count + 1, (int)soft.Value, HydrologySettings(), (int)preserve.Value, snapshot, tool == "Estrada" ? roadBlend : null));
            }
            last = pt;
        }
        if (p.Strokes.Count != P.Strokes.Count)
        {
            if (tool is "Lago" or "Rio" or "Estrada" && atlas.W is World current)
            {
                var marks = p.Strokes.Skip(P.Strokes.Count).ToArray();
                if (!await PreviewWater(current, marks)) return;
                for (int i = 0; i < marks.Length; i++) p.Strokes[P.Strokes.Count + i] = marks[i];
            }
            Change(p);
        }
    }
    void Save()
    {
        using SaveFileDialog dlg = new() { Filter = "Projeto Vertente|*.vertente", FileName = P.Name, DefaultExt = "vertente" };
        if (dlg.ShowDialog() == DialogResult.OK) { Store.Save(dlg.FileName, P); Remember(dlg.FileName); dirty = false; status.Text = "Salvo em " + dlg.FileName; }
    }
    void Open() { using OpenFileDialog dlg = new() { Filter = "Projeto Vertente|*.vertente;*.bak" }; if (dlg.ShowDialog() == DialogResult.OK) { var p = Store.Load(dlg.FileName); RestoreBrush(p); Remember(dlg.FileName); _ = new World(p); Change(p, true); dirty = false; } }
    void Import()
    {
        using OpenFileDialog dlg = new() { Filter = "Altitude PNG|*.png" }; if (dlg.ShowDialog() != DialogResult.OK) return;
        using Bitmap original = new(dlg.FileName); using Bitmap scaled = new(original, P.N, P.N); var p = P.Copy(); p.Height = new byte[P.N * P.N];
        for (int i = 0; i < p.Height.Length; i++) p.Height[i] = scaled.GetPixel(i % P.N, i / P.N).R; Change(p);
    }
    async void Export()
    {
        if (atlas.W == null || atlas.W.P != P) return;
        using SaveFileDialog dlg = new() { Filter = "Pasta de mundo (digite um nome novo)|*.*|Arquivo ZIP|*.zip", AddExtension = false, OverwritePrompt = false, FileName = P.Name + "-" + P.Seed };
        var saves = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft", "saves"); if (Directory.Exists(saves)) dlg.InitialDirectory = saves;
        if (dlg.ShowDialog() != DialogResult.OK) return;
        bool zip = dlg.FilterIndex == 2; var target = dlg.FileName;
        if (zip && !target.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) target += ".zip";
        if (File.Exists(target) || Directory.Exists(target)) { Error(new IOException("Escolha outro nome. O destino existe.")); return; }
        Busy(true); status.Text = "Exportando   •   Esc cancela";
        try
        {
            var token = cancel!.Token; var progress = new Progress<int>(v => status.Text = $"{(zip && v == 100 ? "Compactando" : "Exportando")}   {v}%    •    Esc cancela");
            var w = atlas.W;
            await Task.Run(() =>
            {
                string dir = zip ? Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), Path.GetFileNameWithoutExtension(target)) : target;
                new Java1201().Save(w, dir, progress, token);
                if (zip)
                {
                    string partialZip = target + "." + Guid.NewGuid() + ".tmp";
                    try
                    {
                        using (var output = ZipFile.Open(partialZip, ZipArchiveMode.Create))
                        {
                            foreach (var file in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
                            {
                                token.ThrowIfCancellationRequested();
                                output.CreateEntryFromFile(file, Path.GetRelativePath(Path.GetDirectoryName(dir)!, file).Replace('\\', '/'), CompressionLevel.Fastest);
                            }
                        }
                        token.ThrowIfCancellationRequested(); File.Move(partialZip, target);
                    }
                    finally { if (File.Exists(partialZip)) File.Delete(partialZip); Directory.Delete(dir, true); }
                }
            });
            status.Text = "Exportado em " + target;
        }
        catch (OperationCanceledException) { status.Text = "Exportação cancelada."; }
        catch (Exception ex) { Error(ex); }
        finally { Busy(false); atlas.Focus(); }
    }
}
static class Entry
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize(); if (args.Length == 2 && args[0] == "--compare") { Compare.Run(args[1]); return; }
        if (args.Length == 2 && args[0] == "--survey") { Directory.CreateDirectory(args[1]); Survey.Run(args[1]); return; }
        if (args.Length == 2 && args[0] == "--study") { Study.Run(args[1]); return; }
        using Studio window = new();
        if (args.Length == 2 && args[0] == "--smoke") { try { window.Smoke(args[1]); } catch (Exception ex) { File.WriteAllText(Path.Combine(args[1], "smoke-error.txt"), ex.ToString()); Environment.ExitCode = 1; } return; }
        Application.Run(window);
    }
}
