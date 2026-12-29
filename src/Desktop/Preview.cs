namespace Vertente;

partial class Studio
{
    void PreviewFilters()
    {
        string path = recovery + ".view";
        try { if (File.Exists(path) && int.TryParse(File.ReadAllText(path), out int bits)) atlas.VisibleKinds = bits & 7; } catch (IOException) { }
        var row = new FlowLayoutPanel { Width = 245, Height = 58, Margin = Padding.Empty };
        foreach (var (title, bit) in new[] { ("Árvores", 1), ("Rasteiras", 2), ("Pedras e troncos caídos", 4) })
        {
            var box = new CheckBox { AutoSize = true, Text = title, Checked = (atlas.VisibleKinds & bit) != 0, Margin = new Padding(2) };
            box.CheckedChanged += (_, _) =>
            {
                atlas.VisibleKinds = box.Checked ? atlas.VisibleKinds | bit : atlas.VisibleKinds & ~bit;
                atlas.Render();
                try { Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.WriteAllText(path, $"{atlas.VisibleKinds}"); } catch (Exception ex) { status.Text = ex.Message; }
            };
            row.Controls.Add(box);
        }
        right.Controls.Add(row);
    }
    async Task<bool> PreviewWater(World current, Stroke[] marks)
    {
        if (buried.Checked)
        {
            int top = localLevel.Checked ? P.Sea : (int)lakeLevel.Value - 1;
            if (marks.All(m => current.At(m.X, m.Z).H < top + 3) || top - marks[0].WaterSettings!.Depth < Math.Max(-60, marks[0].Min))
            {
                MessageBox.Show(this, "Falta cobertura ou profundidade. Ajuste a cota, a faixa Y ou desative Subterrânea.", "Hidrografia"); return false;
            }
            return true;
        }
        Busy(true); status.Text = "Calculando alcance da água e das margens…";
        try
        {
            var token = cancel!.Token;
            var plan = await Task.Run(() => current.PlanWater(marks, token));
            if (plan.Error != null) { status.Text = plan.Error; MessageBox.Show(this, plan.Error, "Hidrografia"); return false; }
            using var bitmap = await Task.Run(() => Atlas.Raster(current, (0, 0, false, false, 0), token, 0, plan));
            if (!ConfirmWater(plan, bitmap)) { status.Text = "Traçado descartado."; return false; }
            return true;
        }
        catch (OperationCanceledException) { status.Text = "Cálculo cancelado."; return false; }
        catch (Exception ex) { Error(ex); return false; }
        finally { Busy(false); }
    }
    bool ConfirmWater(WaterPlan plan, Bitmap preview, string? test = null)
    {
        using var f = Dialog("Vertente   /   Área afetada", 650, 650);
        var pic = new PictureBox { Dock = DockStyle.Fill, Image = preview, SizeMode = PictureBoxSizeMode.Zoom };
        var info = new Label { Text = $"Azul • água {plan.Wet:N0}     Laranja • transição {plan.Bank:N0}     Protegidos {plan.Protected:N0}\nPlano Y {plan.Level + 1}     Alcance {plan.Reach} blocos     Corte máximo {plan.Lower}     Aterro máximo {plan.Raise}", Dock = DockStyle.Top, Height = 62, TextAlign = ContentAlignment.MiddleCenter };
        var bottom = new FlowLayoutPanel { Height = 48, Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft };
        Btn(bottom, "Aplicar", () => f.DialogResult = DialogResult.OK, 120);
        Btn(bottom, "Voltar", () => f.DialogResult = DialogResult.Cancel, 120);
        f.Controls.AddRange([pic, info, bottom]);
        if (test != null) { f.Opacity = 0; f.Shown += (_, _) => { using Bitmap shot = new(f.Width, f.Height); f.DrawToBitmap(shot, new(0, 0, f.Width, f.Height)); shot.Save(test); f.Close(); }; }
        return f.ShowDialog(this) == DialogResult.OK;
    }
}

