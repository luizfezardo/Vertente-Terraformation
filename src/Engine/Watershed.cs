using static System.Math;
namespace Vertente;

public partial class World
{
    public bool Trace;
    void RouteWater()
    {
        int n = Map.Length;
        int[] parent = new int[n], order = new int[n], level = new int[n];
        float[] lake = new float[n];
        Array.Fill(parent, -2); int count = 0;
        var heap = new PriorityQueue<int, (float, uint)>();
        void Push(int i, int from, float h)
        {
            if (parent[i] != -2) return;
            parent[i] = from; lake[i] = Max(h, Map[i].Elevation);
            level[i] = (int)Round(lake[i]); heap.Enqueue(i, (lake[i], Hash(P.Seed, i % N, i / N, 887)));
        }
        for (int t = 0; t < N; t++) { Push(t, -1, P.Sea); Push(n - N + t, -1, P.Sea); Push(t * N, -1, P.Sea); Push(t * N + N - 1, -1, P.Sea); }
        while (heap.TryDequeue(out int i, out _))
        {
            if ((count & 4095) == 0) options.CancellationToken.ThrowIfCancellationRequested();
            order[count++] = i; double best = 0;
            for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
            {
                if ((uint)(i % N + dx) >= N || (uint)(i / N + dz) >= N) continue;
                int j = i + dz * N + dx;
                if (parent[j] == -2) Push(j, i, lake[i]);
                // Only strictly lower levels can replace the earlier flood predecessor.
                double drop = (lake[i] - lake[j]) * (dx * dz == 0 ? 1 : .70710678);
                if (parent[i] < 0 || drop <= 0) continue;
                double score = drop * (.06 + Hash(P.Seed + i, j % N, j / N, 92) / (double)uint.MaxValue);
                if (score > best) { best = score; parent[i] = j; }
            }
        }
        for (int k = n - 1; k >= 0; k--) { int i = order[k]; if (parent[i] >= 0) Map[parent[i]].Flow += Map[i].Flow; }
        bool relief = Map.Any(c => c.Elevation != Map[0].Elevation);
        var cfg = P.Nature;
        double exposure(int h) => Max(0, h - P.Sea - Clamp(cfg.AcimaDoMar, 0, 300)) * Clamp(cfg.AtenuacaoAltitude, 0, 100) / 1000d;
        var centers = new bool[n]; var bed = new int[n]; var water = new int[n];
        for (int i = 0; i < n; i++)
        {
            bed[i] = Map[i].H; water[i] = level[i] > bed[i] ? level[i] : -65;
            double altitude = exposure(level[i]);
            bool high = level[i] > P.Sea + Clamp(cfg.AcimaDoMar, 0, 300);
            if (high && !cfg.LagosAltos) water[i] = -65;
            if (high && water[i] > bed[i])
            {
                int cap = Clamp(cfg.ProfundidadeLagoAlto, 0, 20);
                int lowered = level[i] - Max(1, (int)Ceiling(altitude * 2.5));
                water[i] = cap == 0 || lowered <= bed[i] ? -65 : lowered;
                if (water[i] > bed[i]) bed[i] = Max(bed[i], lowered - cap);
            }
            if (!relief || P.Flow <= 0 || Map[i].Flow < P.Flow || level[i] <= P.Sea || bed[i] < level[i]) continue;
            int x = i % N - N / 2, z = i / N - N / 2;
            double gradient = Abs(At(x + 2, z).Elevation - At(x - 2, z).Elevation) + Abs(At(x, z + 2).Elevation - At(x, z - 2).Elevation);
            double basin = (At(x + 8, z).Elevation + At(x - 8, z).Elevation + At(x, z + 8).Elevation + At(x, z - 8).Elevation) * .25 - Map[i].Elevation;
            double slope = Clamp(cfg.PenalidadeDeclive, 0, 100) * .01 * Max(0, gradient * .25 - .4);
            double threshold = P.Flow * (1 + altitude * altitude * 3 + Min(1, altitude) * (slope + Max(0, -basin)));
            centers[i] = Map[i].Flow >= threshold && (!high || cfg.NascentesAltas && gradient < 5 && basin > 0);
        }
        for (int i = 0; i < n; i++)
        {
            if (!centers[i]) continue;
            int r = Clamp((int)Round(Sqrt(Map[i].Flow / (double)P.Flow) * Clamp(P.Nature.LarguraFluvial, 25, 240) * .0055), 1, 5);
            if (level[i] > P.Sea + cfg.AcimaDoMar) r = 0; else if (level[i] > P.Sea + cfg.AcimaDoMar * .65) r = Min(1, r);
            for (int dz = -r; dz <= r; dz++) for (int dx = -r; dx <= r; dx++)
            {
                int d2 = dz * dz + dx * dx;
                if (d2 > r * r || (uint)(i % N + dx) >= N || (uint)(i / N + dz) >= N) continue;
                int j = i + dz * N + dx, baseH = Map[j].H;
                if (baseH < level[i] - 1 || baseH > level[i] + 2 || level[j] > baseH) continue;
                int top = Min(level[i], baseH);
                water[j] = Max(water[j], top);
                bed[j] = Min(bed[j], Max(-60, top - 1 - (int)((r - Sqrt(d2)) * .6)));
            }
        }
        for (int i = 0; i < n; i++)
        {
            ref var c = ref Map[i]; c.River = bed[i] < c.H; c.H = bed[i]; c.Water = water[i];
        }
        if (Trace) { Route = parent; Fill = level; Channels = centers; }
    }
}





