namespace Vertente;

static class NativeCrown
{
    public static TreeModel Grow(Species s, int seed)
    {
        var rng = new Random(seed); int h = rng.Next(s.Min, s.Max + 1);
        Dictionary<Voxel, string> blocks = [];
        void Log(int x, int y, int z, string axis = "y") => blocks[new(x, y, z)] = s.Trunk + "@" + axis;
        void Tier(int x, int y, int z, int r, bool trim = true)
        {
            for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++)
            {
                if (trim && r != 0 && Math.Abs(i) == r && Math.Abs(j) == r && rng.Next(3) != 0) continue;
                blocks.TryAdd(new(x + i, y, z + j), s.Leaves);
            }
        }
        int dx = rng.Next(2) == 0 ? -1 : 1;
        int cx = 0;
        for (int y = 1; y <= h; y++)
        {
            if ((s.Family == "acacia" || s.Family == "cherry") && y >= h - 2) { cx += dx; Log(cx, y - 1, 0, "x"); }
            for (int i = 0; i < s.Width; i++) for (int j = 0; j < s.Width; j++) Log(cx + i, y, j);
        }
        switch (s.Family)
        {
            case "spruce":
                for (int k = 0; k < h - 2; k++) Tier(0, h + 1 - k, 0, k == 0 ? 0 : Math.Min(3, (k + 1) / 2) - (k > 2 && k % 2 == 0 ? 1 : 0)); break;
            case "cherry":
            case "acacia":
                for (int side = -1; side <= 1; side += 2)
                {
                    int a = side == 1 ? cx : 0, b = side == 1 ? h : h - 3;
                    for (int i = 1; i <= 2; i++) { a += side * dx; Log(a, b, 0, "x"); Log(a, ++b, 0); }
                    int r = s.Family == "cherry" ? 3 : 2;
                    Tier(a, b, 0, r); Tier(a, b + 1, 0, r - 1); if (s.Family == "cherry") Tier(a, b - 1, 0, 2);
                }
                break;
            case "mangrove":
                for (int dir = 0; dir < 4; dir++) for (int i = 0; i <= 2; i++) { int x = dir < 2 ? (dir == 0 ? 1 : -1) * i : 0, z = dir >= 2 ? (dir == 2 ? 1 : -1) * i : 0; Log(x, 3 - i, z); Log(x, 4 - i, z); }
                goto default;
            default:
                int radius = s.Width == 2 || s.Family == "mangrove" ? 3 : 2;
                Tier(0, h - 2, 0, radius); Tier(0, h - 1, 0, radius); Tier(0, h, 0, radius - 1); Tier(0, h + 1, 0, 1); break;
        }
        BranchingTree.KeepConnected(blocks); return new(blocks, false, false);
    }
}
