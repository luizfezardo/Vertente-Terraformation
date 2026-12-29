namespace Vertente;

class Picker : Button
{
    public int SelectedIndex { get; private set; }
    public void SelectItem(int index) { SelectedIndex = index; Text = menu.Items[index].Text; SelectedIndexChanged?.Invoke(this, EventArgs.Empty); }
    public event EventHandler? SelectedIndexChanged;
    readonly ContextMenuStrip menu = new();
    public Picker(string[] items)
    {
        Width = 220; Height = 29; TextAlign = ContentAlignment.MiddleLeft; FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0;
        ForeColor = Color.White; BackColor = Color.FromArgb(25, 32, 36); Text = items[0];
        foreach (var item in items) menu.Items.Add(item, null, (_, _) =>
        {
            Text = item; SelectedIndex = Array.IndexOf(items, item); SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        });
        Click += (_, _) => menu.Show(this, 0, Height);
    }
    protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); e.Graphics.DrawString("▾", Font, Brushes.LightGreen, Width - 22, 5); }
    protected override void Dispose(bool disposing) { if (disposing) menu.Dispose(); base.Dispose(disposing); }
}

