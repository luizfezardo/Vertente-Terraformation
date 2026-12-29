using System.Drawing.Drawing2D;
namespace Vertente;

sealed class TreeView3D : Control
{
    public TreeModel? Model;
    public int Turn;
    public TreeView3D() { DoubleBuffered = true; BackColor = Color.FromArgb(16, 23, 25); ResizeRedraw = true; }
    public static int Tint(string s)
    {
        bool leaf = s.EndsWith("_leaves");
        if (s.Contains("cherry")) return leaf ? 0xf0adbf : 0x7c514d;
        if (s.Contains("flowering")) return 0xb583b3;
        if (s.Contains("birch")) return leaf ? 0x91b754 : 0xe2dac4;
        if (s.Contains("spruce")) return leaf ? 0x397963 : 0x815736;
        if (s.Contains("azalea")) return 0x95c151;
        if (s.Contains("acacia")) return leaf ? 0x97a642 : 0xbd7046;
        if (s.Contains("dark_oak")) return leaf ? 0x427044 : 0x604432;
        if (s.Contains("mangrove")) return leaf ? 0x477c3e : 0x844437;
        return leaf ? 0x67a447 : 0xaa7948;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if (Model == null || Model.Blocks.Count == 0) return;
        var g = e.Graphics;
        var cubes = Model.Blocks.Select(kv => { var (x, y, z) = kv.Key; for (int i = 0; i < Turn % 4; i++) (x, z) = (-z, x); return (x, y, z, u: x - z, v: (x + z) * .5 - y, id: kv.Value); }).OrderBy(p => p.x + p.z + p.y).ToArray();
        double minX = cubes.Min(p => p.u), maxX = cubes.Max(p => p.u), minY = cubes.Min(p => p.v), maxY = cubes.Max(p => p.v);
        float scale = (float)Math.Max(.05, Math.Min((Width - 40) / (maxX - minX + 2), (Height - 50) / (maxY - minY + 2)));
        g.TranslateTransform(Width * .5f - (float)(maxX + minX) * scale * .5f, Height * .5f - (float)(maxY + minY) * scale * .5f); g.ScaleTransform(scale, scale);
        PointF[] top = [new(-1, 0), new(0, -.5f), new(1, 0), new(0, .5f)];
        PointF[] left = [new(-1, 0), new(0, .5f), new(0, 1.5f), new(-1, 1)];
        PointF[] right = [new(1, 0), new(0, .5f), new(0, 1.5f), new(1, 1)];
        using var brush = new SolidBrush(Color.White);
        foreach (var p in cubes)
        {
            int color = Tint(p.id);
            void Face(PointF[] points, double light)
            {
                int L(int t) => Math.Clamp((int)(t * light), 0, 255);
                brush.Color = Color.FromArgb(L(color >> 16), L(color >> 8 & 255), L(color & 255)); g.FillPolygon(brush, points);
            }
            g.TranslateTransform(p.u, (float)p.v); Face(left, .88); Face(right, .63); Face(top, 1.14); g.TranslateTransform(-p.u, -(float)p.v);
        }
    }
}
