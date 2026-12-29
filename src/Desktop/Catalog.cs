namespace Vertente;

partial class Studio
{
    static readonly string[] BiomeIds = "forest plains taiga desert badlands ocean river jungle savanna meadow cherry_grove snowy_plains birch_forest swamp snowy_taiga frozen_peaks stony_peaks beach snowy_slopes".Split(' ');
    static readonly string[] Names = "Floresta|Planície|Taiga|Deserto|Terras áridas|Oceano|Rio|Selva|Savana|Prado|Cerejeiras|Planície nevada|Bosque de bétulas|Pântano|Taiga nevada|Picos gelados|Picos rochosos|Praia|Encosta nevada".Split('|');
    static readonly int[] colors = [0x398553, 0x97b851, 0x387775, 0xe3bd69, 0xbc653e, 0x266ab5, 0x4295bb, 0x258242, 0xc7aa52, 0x8ccd69, 0xe69bcb, 0xd0e9f6, 0x85ab41, 0x4f7040, 0x84b3ae, 0xb6d5ef, 0x818991, 0xd7c893, 0xe4f1fa];
    static Bitmap ToolIcon(string id)
    {
        var icon = new Bitmap(24, 24); using var g = Graphics.FromImage(icon); g.Clear(Color.FromArgb(48, 66, 65));
        var glyph = id switch { "Elevar" => "↑", "Baixar" => "↓", "Nivelar" => "=", "Suavizar" => "≈", "Bioma" => "◈", "Rio" => "∿", "Lago" => "●", "Vegetação" => "♠", "Estrada" => "╱", "Minério" => "♦", "Laço" => "○", "Apagar veio" => "×", _ => "■" };
        using var font = new Font("Segoe UI Symbol", 12); TextRenderer.DrawText(g, glyph, font, new Rectangle(0, 0, 24, 24), mint, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter); return icon;
    }
    void Catalog(Picker target, string? capture = null)
    {
        using var f = Dialog("Biomas   /   escolha a região", 680, 610);
        var search = new TextBox { PlaceholderText = "Buscar por nome, categoria ou ID", Dock = DockStyle.Top };
        var list = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10) };
        f.Controls.AddRange([list, search]);
        List<Button> cards = [];
        for (int i = 0; i < BiomeIds.Length; i++)
        {
            int idx = i;
            var group = i switch { 5 or 6 or 13 or 17 => "Água e costa", 3 or 4 or 8 => "Quente e seco", 11 or 14 or 15 or 18 => "Frio e neve", 1 or 9 => "Campos", 16 => "Montanha", _ => "Bosques" };
            var b = Btn(list, Names[i] + "\n" + group + "\n" + BiomeIds[i], () => { target.SelectItem(idx); f.Close(); }, 302);
            b.Height = 84; b.TextAlign = ContentAlignment.MiddleLeft; b.TextImageRelation = TextImageRelation.ImageBeforeText;
            var img = new Bitmap(92, 64); using var g = Graphics.FromImage(img); g.Clear(Color.FromArgb(160, 204, 221));
            using var cover = new SolidBrush(Color.FromArgb(unchecked((int)0xff000000) | colors[i]));
            for (int x = 0; x < 92; x += 4)
            {
                int y = 28 + (int)(Math.Sin(x * .08 + i) * 6); if (i is 15 or 16 or 18) y = 6 + Math.Abs(x - 45) * 4 / 5;
                g.FillRectangle(Brushes.SaddleBrown, x, y, 4, 64 - y); g.FillRectangle(cover, x, y, 4, 7);
                if (group == "Bosques" && x % 20 == 8) { g.FillRectangle(Brushes.SaddleBrown, x, y - 13, 3, 14); g.FillRectangle(cover, x - 6, y - 22, 16, 13); }
            }
            if (group == "Água e costa") g.FillRectangle(Brushes.SteelBlue, 0, 38, 92, 26);
            b.Image = img; cards.Add(b);
        }
        search.TextChanged += (_, _) => { foreach (var card in cards) card.Visible = card.Text.Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase); };
        if (capture != null) { f.Opacity = 0; f.Shown += (_, _) => { using Bitmap img = new(f.Width, f.Height); f.DrawToBitmap(img, new(0, 0, f.Width, f.Height)); img.Save(capture); search.Text = "cerejeiras"; if (cards.Count(b => b.Visible) != 1) throw new Exception("Busca"); f.Close(); }; }
        f.ShowDialog(); foreach (var b in cards) b.Image?.Dispose();
    }
    void BlankPanel(Project p)
    {
        using var f = Dialog("Mundo em branco   /   base editável", 420, 470); var col = Column(400); col.Dock = DockStyle.Fill; f.Controls.Add(col);
        var y = Num(-60, 295, Math.Clamp(p.BaseY, -60, 295)); var b = Combo(BiomeIds); b.SelectItem(Math.Max(0, Array.IndexOf(BiomeIds, p.BaseBiome)));
        Picker Rock(string name) { var box = Combo(BlockSet.Solid); box.SelectItem(Math.Max(0, Array.IndexOf(BlockSet.Solid, name))); return box; }
        var top = Rock(p.BaseTop); var soil = Rock(p.BaseSoil); var rock = Rock(p.BaseRock);
        col.Controls.AddRange([LabelOf("Altura do piso Y"), y, LabelOf("Bioma"), b]); Btn(col, "Abrir catálogo", () => Catalog(b), 220);
        col.Controls.AddRange([LabelOf("Superfície"), top, LabelOf("Solo"), soil, LabelOf("Rocha"), rock]);
        Btn(col, "Guardar base", () => { p.BaseY = (int)y.Value; p.BaseBiome = b.Text; p.BaseTop = top.Text; p.BaseSoil = soil.Text; p.BaseRock = rock.Text; f.Close(); }, 220); f.ShowDialog();
    }
    void GenerateArea()
    {
        if ((!P.Blank && P.Ocean == null) || atlas.Selection.Count < 3) { MessageBox.Show("Crie um Mundo em branco ou Oceânico e delimite a região com o Laço."); return; }
        var p = P.Copy(); p.Strokes.Add(new("Gerar área", 0, 0, 1, 0, "stone", -64, 319, Area: atlas.Selection.SelectMany(pt => new[] { pt.X, pt.Y }).ToArray())); Change(p);
    }
}
