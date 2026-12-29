using static System.Math;
namespace Vertente;

public partial class World
{
    // Priority flood. Each discovered cell drains to an earlier cell, including on flats.
    public int DiagnosticMode; public int[]? Route, Fill; public bool[]? Channels;
    void Drain()
    {
        int[] parent = new int[Map.Length], order = new int[Map.Length], level = new int[Map.Length]; Array.Fill(parent, -2);
        PriorityQueue<int, (int, int)> q = new(); int count = 0;
        void Add(int i, int from, int h) { if (parent[i] != -2) return; parent[i] = from; level[i] = Max(h, Map[i].H); q.Enqueue(i, (level[i], DiagnosticMode == 2 ? (int)Hash(P.Seed, i % N, i / N) : i)); }
        for (int x = 0; x < N; x++) { Add(x, -1, P.Sea); Add(N * N - N + x, -1, P.Sea); Add(x * N, -1, P.Sea); Add(x * N + N - 1, -1, P.Sea); }
        while (q.TryDequeue(out int i, out _))
        {
            if (count % 4096 == 0) options.CancellationToken.ThrowIfCancellationRequested();
            order[count++] = i;
            if (level[i] > Map[i].H) Map[i].Water = level[i];
            for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) if ((uint)(i % N + u) < N && (uint)(i / N + v) < N) Add(i + u + v * N, i, level[i]);
        }
        foreach (int i in order)
        {
            double steepest = 0;
            for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++)
            {
                if ((uint)(i % N + u) >= N || (uint)(i / N + v) >= N) continue;
                int j = i + u + v * N; double drop = (level[i] - level[j]) / (u * v == 0 ? 1 : 1.41421356);
                if (drop > steepest) { steepest = drop; parent[i] = j; }
            }
        }
        foreach (int i in order.Reverse()) if (parent[i] >= 0) Map[parent[i]].Flow += Map[i].Flow;
        Route = parent; Fill = level; Channels = new bool[Map.Length]; if (P.Flow <= 0) return;
        foreach (int i in order)
        {
            if (Map[i].Flow < P.Flow || level[i] <= P.Sea || Map[i].H < level[i]) continue;
            Channels[i] = true; int r = Min(5, (int)Sqrt(Map[i].Flow / (double)P.Flow));
            for (int v = -r; v <= r; v++) for (int u = -r; u <= r; u++)
            {
                if (u * u + v * v > r * r || (uint)(i % N + u) >= N || (uint)(i / N + v) >= N) continue;
                ref var c = ref Map[i + u + v * N]; if (c.H < level[i] - 1 || c.H > level[i] + 3) continue;
                c.River = true; c.H = Max(-60, Min(c.H, level[i] - 1 - r / 2)); c.Water = Max(c.Water, level[i]);
            }
        }
    }
}


