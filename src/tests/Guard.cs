class Guard(string dest) : IProgress<int>
{
    public int Samples; public bool Early, Locked;
    public void Report(int pct)
    {
        var path = Path.GetFullPath(dest);
        if (pct == 100) { Reader.Check(File.Exists(Path.Combine(path, "level.dat"))); return; }
        foreach (var staging in Directory.EnumerateDirectories(Path.GetDirectoryName(path)!, Path.GetFileName(path) + ".*.tmp"))
        {
            Samples++; Early |= File.Exists(Path.Combine(staging, "level.dat"));
            if (Early && !Locked) foreach (var file in Directory.EnumerateFiles(Path.Combine(staging, "region"), "*.mca"))
            {
                try { using var f = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite); } catch (IOException) { Locked = true; break; }
            }
        }
        if (pct % 20 == 0) Console.WriteLine($"{pct}% visible={Early} locked={Locked}");
    }
}
