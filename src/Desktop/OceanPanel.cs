namespace Vertente;

partial class Studio
{
    bool OceanPanel(Project model, string? capture = null)
    {
        using var f = Dialog("Mundo Oceânico   /   Coluna de blocos", 820, 564);
        var wrap = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        f.Controls.Add(wrap);
        FlowLayoutPanel Line(int height) { var box = new FlowLayoutPanel { Width = 780, Height = height, WrapContents = false }; wrap.Controls.Add(box); return box; }
        var top = Num(-62, 318, model.Ocean == null ? 63 : model.Sea + 1); var bottom = Num(-64, 316, model.Ocean == null ? 20 : model.BaseY);
        var depth = Num(1, 381, (int)(top.Value - bottom.Value - 1));
        var line = Line(44); line.Controls.AddRange([LabelOf("Plano Y", 72), top, LabelOf("Fundo Y", 72), bottom, LabelOf("Profundidade", 107), depth]);
        var rows = (model.Ocean ?? Project.Basin(63, 20)).ToList();
        var bar = new PictureBox { Width = 134, Height = 256 };
        var table = new ListView { Width = 605, Height = 256, FullRowSelect = true, View = View.Details, MultiSelect = false, HideSelection = false, BackColor = bg, ForeColor = Color.White };
        foreach (var (title, width) in new[] { ("Ordem", 76), ("Bloco", 228), ("De Y", 84), ("Até Y", 84), ("Espessura", 104) }) table.Columns.Add(title, width);
        var notice = LabelOf("", 760); notice.Height = 45;
        var block = Combo(Project.LayerBlocks); block.Width = 192; var lo = Num(-64, 319, -64); var hi = Num(-64, 319, -64); var size = Num(1, 384, 1);
        bool sync = false;
        void Pair(NumericUpDown a, decimal value) { if (sync) return; sync = true; a.Value = Math.Clamp(value, a.Minimum, a.Maximum); sync = false; }
        void Adjust() { Pair(depth, top.Value - bottom.Value - 1); }
        top.ValueChanged += (_, _) => Adjust(); bottom.ValueChanged += (_, _) => Adjust(); depth.ValueChanged += (_, _) => Pair(bottom, top.Value - depth.Value - 1);
        lo.ValueChanged += (_, _) => Pair(size, hi.Value - lo.Value + 1); hi.ValueChanged += (_, _) => Pair(size, hi.Value - lo.Value + 1); size.ValueChanged += (_, _) => Pair(hi, lo.Value + size.Value - 1);
        int Index() => table.SelectedIndices.Count == 0 ? -1 : table.SelectedIndices[0];
        table.SelectedIndexChanged += (_, _) => { if (Index() is int i && i >= 0 && i < rows.Count) { var a = rows[i]; block.SelectItem(Array.IndexOf(Project.LayerBlocks, a.Block)); lo.Value = a.From; hi.Value = a.To; } };
        void RefreshRows(int selected)
        {
            table.Items.Clear(); for (int i = 0; i < rows.Count; i++) { var a = rows[i]; table.Items.Add(new ListViewItem(new string[] { (i + 1).ToString(), a.Block, a.From.ToString(), a.To.ToString(), (a.To - a.From + 1).ToString() })); }
            if (rows.Count > 0) { var item = table.Items[Math.Clamp(selected, 0, rows.Count - 1)]; item.Selected = true; item.EnsureVisible(); }
            bar.Image?.Dispose(); bar.Image = null;
            try
            {
                var (b, y, w) = Project.Resolve(rows.ToArray()); var img = new Bitmap(134, 256); using var g = Graphics.FromImage(img);
                for (int j = 0; j < 256; j++) { using var pen = new Pen(b[383 - j * 384 / 256] switch { "air" => Color.FromArgb(32, 45, 54), "water" => Color.SteelBlue, "sand" => Color.Wheat, "bedrock" => Color.Black, "stone" => Color.Gray, _ => Color.DarkKhaki }); g.DrawLine(pen, 0, j, 133, j); }
                bar.Image = img; notice.ForeColor = mint; notice.Text = $"Prévia   •   Plano {w + 1}    Fundo {y}    Profundidade {w - y} blocos    Nascimento Y {w + 1}"; sync = true; top.Value = w + 1; bottom.Value = y; depth.Value = w - y; sync = false;
            }
            catch (InvalidDataException e) { notice.ForeColor = Color.Salmon; notice.Text = e.Message; }
        }
        Btn(line, "Recriar coluna", () => { var a = Project.Basin((int)top.Value, (int)bottom.Value); rows = a.ToList(); RefreshRows(0); }, 158);
        wrap.Controls.Add(LabelOf("Recriar substitui a lista. Em sobreposições, a última linha prevalece. O plano fica um bloco acima da água.", 760));
        Line(266).Controls.AddRange([table, bar]);
        Line(39).Controls.AddRange([block, LabelOf("De Y", 49), lo, LabelOf("Até Y", 52), hi, LabelOf("Espessura", 88), size]);
        var controls = Line(46);
        void Edit(bool add) { if (hi.Value < lo.Value) { notice.Text = "O fim precisa ser maior ou igual ao início."; return; } var a = new Stratum((int)lo.Value, (int)hi.Value, block.Text); int i = Index(); if (add) { i = rows.Count; rows.Add(a); } else if (i >= 0) rows[i] = a; RefreshRows(i); }
        void MoveRow(int n) { int i = Index(); if (i < 0 || i + n < 0 || i + n >= rows.Count) return; (rows[i], rows[i + n]) = (rows[i + n], rows[i]); RefreshRows(i + n); }
        Btn(controls, "Adicionar", () => Edit(true), 122); Btn(controls, "Alterar linha", () => Edit(false), 136);
        Btn(controls, "Remover", () => { int i = Index(); if (i >= 0) { rows.RemoveAt(i); RefreshRows(i); } }, 116);
        Btn(controls, "Subir", () => MoveRow(-1), 96); Btn(controls, "Descer", () => MoveRow(1), 96);
        wrap.Controls.Add(notice); var end = Line(46);
        Btn(end, "Aplicar camadas", () => { model.SetOcean(rows.ToArray()); f.DialogResult = DialogResult.OK; }, 180);
        Btn(end, "Cancelar", () => f.Close(), 120); RefreshRows(0);
        if (capture != null) { f.Opacity = 0; f.Shown += (_, _) => { using var img = new Bitmap(f.Width, f.Height); f.DrawToBitmap(img, new(0, 0, img.Width, img.Height)); img.Save(capture); f.Close(); }; }
        bool ok = f.ShowDialog() == DialogResult.OK; bar.Image?.Dispose(); return ok;
    }
}
