using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using static System.Math;
namespace Vertente;

class Atlas : Control
{
    public World? W;
    public int Layer, Radius = 8, Slice = 10, Rotation;
    public bool Grid, Three;
    public List<Point> Draft = [], Selection = [];
    public Action<Point>? Inspect;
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
    protected override void OnMouseDown(MouseEventArgs e) { Focus(); last = e.Location; if (W == null || Three) return; if (e.Button == MouseButtons.Left) { Draft.Clear(); Draft.Add(WorldPos(e.Location)); Capture = true; } Invalidate(); }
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
        var bitmap = await Task.Run(() => Raster(world, opt, token));
        if (id != revision || IsDisposed) { bitmap.Dispose(); return; }
        image?.Dispose(); image = bitmap; Invalidate();
    }
    static Bitmap Raster(World W, (int, int, bool, bool, int) opts, CancellationToken token)

    {
        var (Layer, Slice, Grid, Three, Rotation) = opts; var w = W; int n = w.N, m = Three ? 2 * n : n; int[] pixels = new int[m * m];
        int ColorAt(int x, int z, Cell c)
        {
            int value = c.H < c.Water ? 0x3385a9 : c.Top switch { "sand" => 0xe5cb92, "grass_block" => c.Biome switch { "forest" => 0x578552, "taiga" => 0x487464, "jungle" => 0x36864c, _ => 0x98b866 }, "snow_block" => 0xe2edf0, "gravel" => 0x998878, _ => 0x999c94 };
            if (w.Flora.ContainsKey(w.Index(x, z) + (c.H + 65) * n * n)) value = 0x174b38;
            if (c.Road) value = 0xd6a36b;
            if (c.Ore != null && Layer is 0 or 4) value = 0x513d40 + (int)(c.Weight * .75) * 0x010000 + (int)(c.Weight * .4) * 0x100;
            if (Layer == 1) value = 0x40505b + Clamp(c.H + 25, 0, 150) * 0x010101;
            if (Layer == 2) value = 0x2141ac + c.Heat * 0x020000 - c.Heat;
            if (Layer == 3) value = 0x223637 + c.Wet * 0x0102;
            if (Layer == 4 && c.Ore == null) value = 0x39464b;
            if (Layer == 5) value = c.River ? 0x54ddff : c.Water > c.H ? 0x236597 : 0x404b48;
            if (Layer == 6) value = w.Block(x, Slice, z) switch { "air" => 0x151b20, "water" => 0x3680af, "deepslate" => 0x444858, "stone" => 0x818685, "granite" => 0xa37965, "andesite" => 0x666963, "diorite" => 0xbebdae, var s when s.EndsWith("_ore") => 0xff914c, _ => 0x729860 };
            int l = Layer == 6 ? 0 : Clamp((w.At(x - 1, z).H + w.At(x, z - 1).H - 2 * c.H) * 13, -65, 55);
            if (c.Water > c.H && Layer == 0) l = -Min(55, 2 * (c.Water - c.H));
            if (Layer == 1 && c.H % 10 == 0) l -= 28;
            if (Grid && (x % 16 == 0 || z % 16 == 0)) l -= 30;
            return Color.FromArgb(Clamp((value >> 16) + l, 0, 255), Clamp((value >> 8 & 255) + l, 0, 255), Clamp((value & 255) + l, 0, 255)).ToArgb();
        }
        for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
        {
            if (i == 0) token.ThrowIfCancellationRequested(); int a = i, b = j; if (Three) for (int r = 0; r < Rotation % 4; r++) (a, b) = (b, n - 1 - a);
            int x = a - n / 2, z = b - n / 2; var c = w.At(x, z); int col = ColorAt(x, z, c);
            if (!Three) pixels[j * m + i] = col;
            else
            {
                int u = n - 1 + i - j, v = Clamp(n / 2 + (i + j) / 2 - (Vertical.Surface(c) - w.P.Sea) * Min(n, 256) / 190, 0, m - 1);
                for (int t = v; t < Min(m, v + Max(12, n / 5)); t++) { pixels[t * m + u] = pixels[t * m + u + 1] = t <= v + 1 ? col : unchecked((int)0xff514b40); }
            }
        }
        var image = new Bitmap(m, m); var d = image.LockBits(new(0, 0, m, m), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(pixels, 0, d.Scan0, pixels.Length); image.UnlockBits(d); return image;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if (image == null) return; var g = e.Graphics; g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(image, Origin.X, Origin.Y, image.Width * ScaleMap, image.Height * ScaleMap);
        if (Three) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Selection.Count > 2) g.DrawPolygon(Pens.Gold, Selection.Select(ScreenPos).ToArray());
        float r = Radius * ScaleMap;
        if (Draft.Count > 1) { using Pen pen = new(Color.FromArgb(140, 105, 245, 171), Lasso ? 2 : Max(1, 2 * r)) { LineJoin = LineJoin.Round }; g.DrawLines(pen, Draft.Select(ScreenPos).ToArray()); }
        g.DrawEllipse(Pens.White, mouse.X - r, mouse.Y - r, 2 * r, 2 * r);
    }
}



