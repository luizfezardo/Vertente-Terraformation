using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using static System.Math;
namespace Vertente;

class Atlas : Control
{
    public World? W;
    public int Layer, Radius = 8, Slice = 10, Rotation;
    public bool Grid, Three; internal int VisibleKinds = 7;
    public List<Point> Draft = [], Selection = [];
    public Action<Point>? Inspect, InspectTree;
    public Action? Apply;
    public bool Lasso;
    Bitmap? image;
    PointF offset;
    Point last, mouse;
    float zoom = 1;
    public Atlas() { DoubleBuffered = true; BackColor = Color.FromArgb(17, 23, 26); Dock = DockStyle.Fill; ResizeRedraw = true; Cursor = Cursors.Cross; }
    float ScaleMap => Min(ClientSize.Width, ClientSize.Height) * .93f * zoom / (image?.Width ?? 1);
    PointF Origin => new((Width - (image?.Width ?? 0) * ScaleMap) / 2 + offset.X, (Height - (image?.Height ?? 0) * ScaleMap) / 2 + offset.Y);
    Point WorldPos(Point p) => new((int)Floor((p.X - Origin.X) / ScaleMap) - W!.N / 2, (int)Floor((p.Y - Origin.Y) / ScaleMap) - W.N / 2);
    PointF ScreenPos(Point p) => new((p.X + W!.N / 2 + .5f) * ScaleMap + Origin.X, (p.Y + W.N / 2 + .5f) * ScaleMap + Origin.Y);
    public void Fit() { offset = default; zoom = 1; Invalidate(); }
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        var old = zoom; zoom = Clamp(zoom * (e.Delta > 0 ? 1.2f : 1 / 1.2f), .4f, 64); float f = zoom / old;
        offset = new(offset.X * f + (e.X - Width / 2) * (1 - f), offset.Y * f + (e.Y - Height / 2) * (1 - f)); Invalidate();
    }
    protected override void OnMouseDown(MouseEventArgs e) { Focus(); last = e.Location; if (W == null || Three || Layer == 7) return; if (e.Button == MouseButtons.Left) { Draft.Clear(); if (InspectTree != null) { var action = InspectTree; InspectTree = null; action(WorldPos(e.Location)); return; } Draft.Add(WorldPos(e.Location)); Capture = true; } Invalidate(); }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        mouse = e.Location;
        if (e.Button == MouseButtons.Right) { offset.X += mouse.X - last.X; offset.Y += mouse.Y - last.Y; }
        last = mouse;
        if (W != null && !Three)
        {
            Point p = WorldPos(mouse); Inspect?.Invoke(p);
            if (e.Button == MouseButtons.Left && Draft.Count > 0 && Draft[^1] != p) Draft.Add(p);
        }
        Invalidate();
    }
    protected override void OnMouseUp(MouseEventArgs e) { if (e.Button == MouseButtons.Left && Draft.Count > 0) { if (Lasso) Selection = [.. Draft]; else Apply?.Invoke(); Draft.Clear(); Invalidate(); } }
    int revision;
    public async void Render() { try { await RenderAsync(default); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
    public async Task RenderAsync(CancellationToken token)
    {
        if (W == null) return;
        int id = ++revision; var world = W; var opt = (Layer, Slice, Grid, Three, Rotation);
        int mask = VisibleKinds; var bitmap = await Task.Run(() => Raster(world, opt, token, mask));
        if (id != revision || IsDisposed) { bitmap.Dispose(); return; }
        image?.Dispose(); image = bitmap; Invalidate();
    }
    internal static Bitmap Raster(World W, (int, int, bool, bool, int) opts, CancellationToken token, int visible = 7, WaterPlan? plan = null)

    {
        var (Layer, Slice, Grid, Three, Rotation) = opts; var w = W; int n = w.N, m = Three ? 2 * n : n; int[] pixels = new int[m * m];
        static int ColorBlock(string id) => id.Split('@')[0] switch
        {
            "air" => 0x161d23,
            "water" => 0x247bb6,
            "gravel" => 0x9a9084,
            "stone" => 0x838789,
            "andesite" => 0x707472,
            "diorite" => 0xc4c0ba,
            "granite" => 0xac7964,
            "calcite" => 0xe1ddd2,
            "tuff" => 0x66736b,
            "deepslate" => 0x474858,
            "mud" => 0x49424a,
            "clay" => 0x93a0ab,
            "sand" => 0xe9d99a,
            "cobblestone" => 0x686767,
            "mossy_cobblestone" => 0x69834d,
            "dirt_path" => 0xc59455,
            "grass" => 0x709f3b,
            "tall_grass" => 0x538637,
            "fern" or "large_fern" => 0x337452,
            "poppy" => 0xff5737,
            "dandelion" => 0xffdf46,
            "azure_bluet" or "oxeye_daisy" => 0xfff9ed,
            "cornflower" or "blue_orchid" => 0x548eed,
            "allium" => 0xad72db,
            "snow_block" => 0xd0e3ef,
            "dirt" => 0x895f43,
            "coarse_dirt" => 0x916647,
            "grass_block" => 0x89ac58,
            var s when s.EndsWith("_ore") => 0xff914c,
            var s when s.EndsWith("_leaves") || id.Contains('@') => TreeView3D.Tint(id),
            _ => (int)(0x635844 + (id.Aggregate(0, (h, c) => h * 31 + c) & 0x575757))
        };
        if (Layer == 7)
        {
            for (int i = 0; i < m; i++) for (int j = 0; j < m; j++) { int y = 319 - j * 384 / m; pixels[j * m + i] = unchecked((int)0xff000000) | ColorBlock(w.Block(i * n / m - n / 2, y, Clamp(Slice, -n / 2, n / 2 - 1))); }
        }
        int Crown(int x, int z)
        {
            int id = w.Index(x, z); int type = w.CoverClass.Length == 0 || w.CoverClass[id] == 0 ? 1 : w.CoverClass[id];
            return (visible & type) != 0 ? w.Canopy[id] : -65;
        }
        int ColorAt(int x, int z, Cell c)
        {
            int value = c.H < c.Water ? 0x3385a9 : c.Top switch { "sand" => 0xe5cb92, "grass_block" => c.Biome switch { "forest" => 0x578552, "taiga" => 0x487464, "jungle" => 0x36864c, _ => 0x98b866 }, "snow_block" => 0xe2edf0, "gravel" => 0x998878, _ => 0x999c94 };
            if (c.Top != "grass_block" && c.H >= c.Water) value = ColorBlock(c.Top); if (c.Water > c.H && Layer == 0 && c.BeforeWater != null) value = 0x226899 + (ColorBlock(c.Top) & 0xfcfcfc) / 4;
            int canopy = Crown(x, z); if (canopy > c.H && Layer == 0) value = ColorBlock(w.Block(x, canopy, z));
            if (c.Road) value = ColorBlock(w.Bridges.TryGetValue(w.Index(x, z), out var span) ? span.Material : c.Top);
            if (c.Ore != null && Layer is 0 or 4) value = 0x513d40 + (int)(c.Weight * .75) * 0x010000 + (int)(c.Weight * .4) * 0x100;
            if (Layer == 1) value = 0x40505b + Clamp(c.H + 25, 0, 150) * 0x010101;
            if (Layer == 2) value = 0x2141ac + c.Heat * 0x020000 - c.Heat;
            if (Layer == 3) value = 0x223637 + c.Wet * 0x0102;
            if (Layer == 4 && c.Ore == null) value = 0x39464b;
            if (Layer == 5) value = c.River ? 0x54ddff : c.Water > c.H ? 0x236597 : 0x404b48;
            if (Layer == 6) value = w.Block(x, Slice, z) switch { "air" => 0x151b20, "water" => 0x3680af, "deepslate" => 0x444858, "stone" => 0x818685, "granite" => 0xa37965, "andesite" => 0x666963, "diorite" => 0xbebdae, var s when s.EndsWith("_ore") => 0xff914c, _ => 0x729860 };
            if (Layer == 6) value = ColorBlock(w.Block(x, Slice, z)); int l = Layer == 6 ? 0 : Clamp((w.At(x - 1, z).H + w.At(x, z - 1).H - 2 * c.H) * 13, -65, 55);
            if (c.Water > c.H && Layer == 0) l = -Min(55, 2 * (c.Water - c.H));
            if (Layer == 1 && c.H % 10 == 0) l -= 28;
            if (Grid && (x % 16 == 0 || z % 16 == 0)) l -= 30;
            return Color.FromArgb(Clamp((value >> 16) + l, 0, 255), Clamp((value >> 8 & 255) + l, 0, 255), Clamp((value & 255) + l, 0, 255)).ToArgb();
        }
        if (Layer != 7) for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
        {
            if (i == 0) token.ThrowIfCancellationRequested(); int a = i, b = j; if (Three) for (int r = 0; r < Rotation % 4; r++) (a, b) = (b, n - 1 - a);
            int x = a - n / 2, z = b - n / 2; var c = w.At(x, z); int col = ColorAt(x, z, c);
            if (plan != null) { byte t = plan.Mask[j * n + i]; if (t > 0) col = t == 2 ? unchecked((int)0xff00d6ff) : unchecked((int)0xffffb64a); }
            if (!Three) pixels[j * m + i] = col;
            else
            {
                int u = n - 1 + i - j, v = Clamp(n / 2 + (i + j) / 2 - ((w.Bridges.TryGetValue(w.Index(x, z), out var bridge) ? bridge.Y : Vertical.Surface(c)) - w.P.Sea) * Min(n, 256) / 190, 0, m - 1);
                if (Layer == 0 && Crown(x, z) > c.H) col = Color.FromArgb(68, 94, 55).ToArgb();
                for (int t = v; t < Min(m, v + Max(12, n / 5)); t++) { pixels[t * m + u] = pixels[t * m + u + 1] = t <= v + 1 ? col : unchecked((int)0xff514b40); }
                if (Layer == 0) for (int y = c.H + 1; y <= Crown(x, z); y++)
                {
                    string block = w.Block(x, y, z); if (block == "air" || block == "water") continue;
                    int sy = n / 2 + (i + j) / 2 - (y - w.P.Sea) * Min(n, 256) / 190;
                    int tint = unchecked((int)0xff000000) | ColorBlock(block);
                    for (int py = sy; py <= sy + 1; py++) if ((uint)py < m) pixels[py * m + u] = pixels[py * m + u + 1] = tint;
                }
            }
        }
        var image = new Bitmap(m, m); var d = image.LockBits(new(0, 0, m, m), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(pixels, 0, d.Scan0, pixels.Length); image.UnlockBits(d); return image;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if (image == null) return; var g = e.Graphics; g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(image, Origin.X, Origin.Y, image.Width * ScaleMap, image.Height * ScaleMap);
        if (Three || Layer == 7) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Selection.Count > 2) g.DrawPolygon(Pens.Gold, Selection.Select(ScreenPos).ToArray());
        float r = Radius * ScaleMap;
        if (Draft.Count > 1) { using Pen pen = new(Color.FromArgb(140, 105, 245, 171), Lasso ? 2 : Max(1, 2 * r)) { LineJoin = LineJoin.Round }; g.DrawLines(pen, Draft.Select(ScreenPos).ToArray()); }
        if (mouse.X > 0 && mouse.Y > 0) g.DrawEllipse(Pens.White, mouse.X - r, mouse.Y - r, 2 * r, 2 * r);
    }
}














