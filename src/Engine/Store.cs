using Microsoft.Data.Sqlite;
using System.Text.Json;
using System.IO.Compression;
namespace Vertente;

public static class Store
{
    static Store() => SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_winsqlite3());
    static SqliteConnection Open(string path, SqliteOpenMode mode)
    {
        var db = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false, Mode = mode }.ToString()); db.Open(); return db;
    }
    public static void Save(string path, Project p)
    {
        string tmp = path + Guid.NewGuid() + ".tmp";
        using (var db = Open(tmp, SqliteOpenMode.ReadWriteCreate))
        {
            using var cmd = db.CreateCommand(); cmd.CommandText = "CREATE TABLE project(version INTEGER, body BLOB); INSERT INTO project VALUES(1,$body)";
            using var buffer = new MemoryStream(); using (var zip = new BrotliStream(buffer, CompressionLevel.Fastest, true)) JsonSerializer.Serialize(zip, p);
            cmd.Parameters.AddWithValue("$body", buffer.ToArray()); cmd.ExecuteNonQuery();
        }
        if (File.Exists(path)) File.Replace(tmp, path, path + ".bak"); else File.Move(tmp, path);
    }
    public static Project Load(string path)
    {
        using var db = Open(path, SqliteOpenMode.ReadOnly); using var cmd = db.CreateCommand(); cmd.CommandText = "SELECT body FROM project WHERE version=1";
        using var zip = new BrotliStream(new MemoryStream((byte[])(cmd.ExecuteScalar() ?? throw new InvalidDataException())), CompressionMode.Decompress);
        return JsonSerializer.Deserialize<Project>(zip) ?? throw new InvalidDataException();
    }
}
public class History
{
    Stack<Project> undo = [], redo = [];
    public Project Current { get; private set; } = new();
    public void Set(Project p) { undo.Push(Current); redo.Clear(); Current = p; }
    public void Undo() { if (undo.TryPop(out var p)) { redo.Push(Current); Current = p; } }
    public void Redo() { if (redo.TryPop(out var p)) { undo.Push(Current); Current = p; } }
}
