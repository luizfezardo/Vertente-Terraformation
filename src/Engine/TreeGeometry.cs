using static System.Math;
namespace Vertente;

public readonly record struct Voxel(int X, int Y, int Z)
{
    public IEnumerable<Voxel> Adjacent()
    {
        yield return new(X + 1, Y, Z); yield return new(X - 1, Y, Z); yield return new(X, Y + 1, Z); yield return new(X, Y - 1, Z); yield return new(X, Y, Z + 1); yield return new(X, Y, Z - 1);
    }
}
public record TreeModel(Dictionary<Voxel, string> Blocks, bool Fallen, bool Dead);
public interface ITreeGenerator { TreeModel Generate(Species species, int seed); }
public interface ITreeStructureReader { TreeModel Read(Stream source); }
public sealed class BranchingTree : ITreeGenerator
{
    public TreeModel Generate(Species s, int seed)
    {
        if (s.Family != null) return NativeCrown.Grow(s, seed);
        var rnd = new Random(seed);
        var trunk = Palette.Parse(s.Trunk, false); var branches = Palette.Parse(s.Branch, false);
        var roots = Palette.Parse(s.Root, false); var leaves = Palette.Parse(s.Leaves, true);
        var blocks = new Dictionary<Voxel, string>();
        int h = rnd.Next(s.Min, s.Max + 1), roll = rnd.Next(100); bool fallen = roll < s.Fallen, dead = roll < s.Fallen + s.Dead;
        double turn = rnd.NextDouble() * Tau;
        var tips = new List<Voxel>();
        double age = s.Max == s.Min ? .5 : (h - s.Min) / (double)(s.Max - s.Min);
        double vigor = .76 + .4 * age;
        double bend = (rnd.NextDouble() - .5) * s.Curve * .003 * Min(26, h);
        // Each step shares a face, including diagonal junctions.
        Voxel Line(Voxel p, Voxel q, Palette pal)
        {
            int n = Max(1, Max(Abs(p.X - q.X), Max(Abs(p.Y - q.Y), Abs(p.Z - q.Z))));
            var start = p;
            void Step(Voxel v, string axis) { if (p == v) return; blocks.TryAdd(v, pal.Pick(rnd) + axis); p = v; }
            for (int i = 1; i <= n; i++)
            {
                int Inter(int a, int b) => a + (int)Round((b - a) * i / (double)n);
                Step(new(Inter(start.X, q.X), p.Y, p.Z), "@x");
                Step(new(p.X, Inter(start.Y, q.Y), p.Z), "@y");
                Step(new(p.X, p.Y, Inter(start.Z, q.Z)), "@z");
            }
            return p;
        }
        Voxel Offset(Voxel p, double angle, double len, int rise) => new(p.X + (int)Round(Cos(angle) * len), Max(1, p.Y + rise), p.Z + (int)Round(Sin(angle) * len));
        Voxel foot = new(0, 1, 0);
        blocks[foot] = trunk.Pick(rnd) + "@y";
        if (fallen)
        {
            bool east = rnd.Next(2) == 0; blocks[foot] = trunk.Pick(rnd) + (east ? "@x" : "@z");
            Line(foot, new(east ? h - 1 : 0, 1, east ? 0 : h - 1), trunk); return new(blocks, true, true);
        }
        var spine = new Voxel[h + 1]; spine[1] = foot;
        double lean = s.Lean * .01 * (.55 + .45 * rnd.NextDouble());
        for (int y = 1; y <= h; y++)
        {
            if (y > 1) spine[y] = Line(spine[y - 1], Offset(Offset(foot, turn, (y - 1) * lean, y - 1), turn + PI / 2, bend * Sin(PI * (y - 1) / Max(1, h - 1)), 0), trunk);
            int w = y > h * .78 ? 1 : Max(1, s.Width - (y > h * .48 ? 1 : 0));
            for (int a = 0; a < w; a++) for (int b = 0; b < w; b++) blocks.TryAdd(new(spine[y].X + a - w / 2, y, spine[y].Z + b - w / 2), trunk.Pick(rnd) + "@y");
        }
        for (int k = 0; k < s.Roots; k++)
        {
            double angle = turn + Tau * k / s.Roots;
            var basePoint = spine[Min(h, 2)]; Line(basePoint, Offset(foot, angle, s.Width + rnd.Next(1, 4), 0), roots);
        }
        bool conifer = s.Shape == CrownShape.Cone;
        int firstTier = Max(1, h - (int)(s.Height * .72));
        for (int k = 0; k < s.Branches; k++)
        {
            double angle = turn + k * 2.39996 + rnd.NextDouble() * .54;
            var p = spine[Clamp((int)Round(h * (.4 + .54 * (k + rnd.NextDouble()) / s.Branches)), 1, h)];
            if (conifer) p = spine[Clamp((int)Round(firstTier + (h - firstTier) * .88 * (k + rnd.NextDouble()) / s.Branches), 1, h)];
            double len = s.Length * (.72 + .58 * rnd.NextDouble()) * vigor * (s.Shape == CrownShape.Cone ? Max(.35, 1.65 - 1.3 * p.Y / h) : 1);
            if (conifer) len = Min(len, Max(.6, s.Crown * .47 * vigor * (1 - (p.Y - firstTier) / (double)Max(1, h - firstTier))));
            var end = Offset(p, angle, len, conifer ? 0 : rnd.Next(0, Max(2, (int)len)));
            var joint = len >= 3 && !conifer ? Line(p, Offset(p, angle + .32 * Sin(turn + k), len * .53, Max(0, (end.Y - p.Y) / 3)), branches) : p;
            var tip = Line(joint, end, branches);
            tips.Add(tip); for (int f = 0; f < s.Forks; f++) tips.Add(Line(tip, Offset(tip, angle + (f % 2 == 0 ? 1 : -1) * (.5 + rnd.NextDouble()), Max(1, len * .5), conifer ? rnd.Next(-1, 1) : rnd.Next(0, 3)), branches));
        }
        if (!dead && s.Density > 0)
        {
            // Needles surround each woody tier, including secondary tips beyond the central cone.
            if (conifer)
            {
                foreach (var v in blocks.Keys.Where(v => v.Y >= firstTier && v.Y <= h).ToArray())
                {
                    foreach (var a in v.Adjacent())
                        if (a.Y > 0 && rnd.Next(100) < s.Density) blocks.TryAdd(a, leaves.Pick(rnd));
                }
            }
            double rad = s.Crown * .5 * vigor; int bottom = Max(1, h - (int)(s.Height * .68));
            for (int j = 0; j < s.Height; j++)
            {
                double t = (j + .5) / s.Height;
                double r = rad * (s.Shape switch
                {
                    CrownShape.Cone => 1.07 - t,
                    CrownShape.Colunar => Pow(Sin(PI * t), .24),
                    CrownShape.Achatada => t < .42 ? 0 : Pow(Sin(PI * (t - .42) / .58), .4),
                    _ => Sqrt(4 * t * (1 - t))
                });
                int y = bottom + j; var center = spine[Min(h, y)];
                if (s.Shape == CrownShape.Cone) r *= .56 + .54 * ((j + 2) % 3) / 2d;
                else r *= .86 + .09 * Sin(turn + 4 * t);
                for (int a = -(int)Ceiling(r); a <= Ceiling(r); a++) for (int b = -(int)Ceiling(r); b <= Ceiling(r); b++)
                {
                    double drift = s.Jitter * .01 * rad * .28 * Sin(PI * t);
                    double d = Sqrt(Pow(a - drift * Cos(turn), 2) + Pow(b - drift * Sin(turn), 2));
                    if (d > r * (1 + .16 * Sin(Atan2(a, b) * 3 + turn + t * 2) + .12 * Cos(Atan2(a, b) * 5 - turn)) * (1 + (rnd.NextDouble() - .5) * s.Jitter * .009) || rnd.Next(100) >= s.Density) continue;
                    Voxel v = new(center.X + a, y, center.Z + b);
                    blocks.TryAdd(v, leaves.Pick(rnd));
                    if (s.Shape == CrownShape.Pendente && d > rad * .77 && rnd.Next(7) == 0)
                        for (int drop = 1, limit = rnd.Next(2, s.Height + 1); drop <= limit && y - drop >= 1; drop++) blocks.TryAdd(v with { Y = y - drop }, leaves.Pick(rnd));
                }
            }
        }
        if (!dead && s.Density > 0 && s.Shape != CrownShape.Cone)
        {
            foreach (var tip in tips)
            {
                double size = Clamp(s.Crown * .28 * vigor * (.8 + rnd.NextDouble() * .45), 1, 5);
                int radius = (int)Ceiling(size);
                for (int dz = -radius; dz <= radius; dz++) for (int dx = -radius; dx <= radius; dx++) for (int dy = -radius; dy <= radius; dy++)
                {
                    double dist = dx * dx + dz * dz + dy * dy * (s.Shape == CrownShape.Achatada ? 3.5 : 1.4);
                    if (dist > size * size || tip.Y + dy <= 0 || rnd.Next(100) >= s.Density) continue;
                    blocks.TryAdd(new(tip.X + dx, tip.Y + dy, tip.Z + dz), leaves.Pick(rnd));
                }
            }
        }
        KeepConnected(blocks); return new(blocks, false, dead);
    }
    public static void KeepConnected(Dictionary<Voxel, string> map)
    {
        var connected = new HashSet<Voxel>(); var queue = new Queue<Voxel>(); Voxel root = new(0, 1, 0);
        if (!map.ContainsKey(root)) { map.Clear(); return; }
        connected.Add(root); queue.Enqueue(root);
        while (queue.TryDequeue(out var p)) foreach (var v in p.Adjacent()) if (map.ContainsKey(v) && connected.Add(v)) queue.Enqueue(v);
        if (connected.Count < map.Count) foreach (var v in map.Keys.ToArray()) if (!connected.Contains(v)) map.Remove(v);
    }
}




