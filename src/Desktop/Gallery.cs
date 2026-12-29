namespace Vertente;

partial class Studio
{
    void Gallery(Species s, string? path)
    {
        s.Validate(); using var form = Dialog("Vertente   /   " + s.Name, 960, 610);
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
        for (int i = 0; i < 3; i++) table.ColumnStyles.Add(new(SizeType.Percent, 33.33f));
        for (int i = 0; i < 2; i++) table.RowStyles.Add(new(SizeType.Percent, 50));
        form.Controls.Add(table);
        for (int i = 0; i < 6; i++)
        {
            int seed = World.TreeKey(P.TreeSeed ?? P.Seed + 211, i, 0); var model = new BranchingTree().Generate(s, seed);
            var cell = new Panel { Dock = DockStyle.Fill }; var title = LabelOf($"  {s.Name}   /   {i + 1}    •    {model.Blocks.Count} blocos", 310); title.Dock = DockStyle.Bottom;
            cell.Controls.AddRange([new TreeView3D { Dock = DockStyle.Fill, Model = model }, title]); table.Controls.Add(cell, i % 3, i / 3);
        }
        if (path != null) { form.Opacity = 0; form.Shown += (_, _) => { using Bitmap b = new(form.Width, form.Height); form.DrawToBitmap(b, new Rectangle(0, 0, b.Width, b.Height)); b.Save(Path.Combine(path, s.Name + ".png")); form.Close(); }; }
        form.ShowDialog(this);
    }
}
