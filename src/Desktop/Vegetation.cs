using System.Text.Json;
namespace Vertente;

partial class Studio
{
    readonly List<Control> plantControls = [];
    readonly TextBox soils = new() { Width = 215, PlaceholderText = "grass_block,dirt • vazio = todos" }; readonly NumericUpDown grove = Num(1, 500, 18);
    readonly NumericUpDown spacing = Num(1, 48, 4), cluster = Num(0, 100, 30), gaps = Num(0, 100, 10), slope = Num(0, 64, 3), humidity = Num(0, 100, 20);
    readonly TextBox biomeFilter = new() { Width = 220, BackColor = bg, ForeColor = Color.White, PlaceholderText = "forest,plains  •  vazio = todos" };
    readonly Label mixTitle = LabelOf("Seleção por ambiente");
    List<Species> native = [SpeciesCatalog.Vanilla("oak")], custom = SpeciesCatalog.Presets().Take(1).ToList();
    List<Species> mixed = [SpeciesCatalog.Vanilla("birch"), SpeciesCatalog.Presets()[0]];
    string BrushSnapshot()
    {
        var b = new ForestBrush { Mode = (PlantMode)tree.SelectedIndex, Mix = tree.SelectedIndex switch { 1 => native, 2 => custom, 3 => mixed, _ => [] }, Soils = soils.Text.Trim(), ClusterScale = (int)grove.Value, Spacing = (int)spacing.Value, Cluster = (int)cluster.Value, Clearings = (int)gaps.Value, MaxSlope = (int)slope.Value, Moisture = (int)humidity.Value, Biomes = biomeFilter.Text.Trim().Replace("minecraft:", "") };
        b.Validate(); return b.Encode();
    }
    void RestoreBrush(Project p)
    {
        var mark = p.Strokes.LastOrDefault(s => s.ForestData != null); if (mark?.ForestData == null) return;
        var b = ForestBrush.Read(mark.ForestData); b.Validate();
        if (b.Mode == PlantMode.Misto) mixed = b.Mix; if (b.Mode == PlantMode.Vanilla) native = b.Mix; if (b.Mode == PlantMode.Procedural) custom = b.Mix;
        grove.Value = b.ClusterScale; soils.Text = b.Soils; spacing.Value = b.Spacing; cluster.Value = b.Cluster; gaps.Value = b.Clearings; slope.Value = b.MaxSlope; humidity.Value = b.Moisture; biomeFilter.Text = b.Biomes; tree.SelectItem((int)b.Mode);
        radius.Value = mark.Radius; square.Checked = mark.Square; power.Value = Math.Clamp(mark.Power, 1, 100); low.Value = mark.Min; high.Value = mark.Max;
    }
    void InspectPlanted(Point pt)
    {
        if (atlas.W is not World w || w.Stands.Count == 0) { status.Text = "Não há árvores nesta área."; return; }
        int i = Enumerable.Range(0, w.Stands.Count).MinBy(j => Math.Pow(w.Stands[j].X - pt.X, 2) + Math.Pow(w.Stands[j].Z - pt.Y, 2)); var a = w.Stands[i];
        var model = w.Individual(i);
        using var f = Dialog($"{a.Species}    /    X {a.X}   Z {a.Z}    /    seed {a.Seed}", 570, 610);
        var viewport = new TreeView3D { Dock = DockStyle.Fill, Model = model }; var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50 };
        bar.Controls.Add(LabelOf($"{model.Blocks.Count} blocos   •   topo Y {w.At(a.X, a.Z).H + model.Blocks.Keys.Max(v => v.Y)}", 295));
        Btn(bar, "Girar 90°", () => { viewport.Turn++; viewport.Invalidate(); }, 170);
        f.Controls.AddRange([viewport, bar]); f.ShowDialog(this);
    }
    void VegetationPanel()
    {
        int start = right.Controls.Count;
        right.Controls.Add(mixTitle);
        var edit = Btn(right, "Editar espécies", () => EditSpecies(null), 220);
        void RefreshMix()
        {
            var list = tree.SelectedIndex == 1 ? native : tree.SelectedIndex == 3 ? mixed : custom;
            mixTitle.Text = tree.SelectedIndex == 0 ? "Seleção por ambiente" : $"{list.Count} na mistura   •   peso {list.Sum(s => s.Weight)}";
            edit.Text = tree.SelectedIndex == 1 ? "Espécies Vanilla e pesos" : "Editor procedural e biblioteca";
        }
        tree.SelectedIndexChanged += (_, _) => RefreshMix(); RefreshMix();
        Btn(right, "Inspecionar árvore no mapa", () => { atlas.Three = false; atlas.Render(); atlas.InspectTree = InspectPlanted; status.Text = "Clique perto da base da árvore no mapa 2D."; }, 220);
        Row("Espaçamento", spacing); Row("Agrupamento %", cluster); Row("Escala do bosque", grove); right.Controls.Add(LabelOf("Solos permitidos")); right.Controls.Add(soils); Row("Clareiras %", gaps); Row("Desnível máx.", slope); Row("Umidade %", humidity);
        right.Controls.Add(LabelOf("Biomas permitidos")); right.Controls.Add(biomeFilter);
        plantControls.AddRange(right.Controls.Cast<Control>().Skip(start));
    }
    string Library => Path.Combine(Path.GetDirectoryName(recovery)!, "Especies");
    void EditSpecies(string? test)
    {
        bool vanilla = tree.SelectedIndex == 1, both = tree.SelectedIndex == 3;
        var mix = (vanilla ? native : both ? mixed : custom).Select(s => s.Copy()).ToList();
        using var f = Dialog(vanilla ? "Vertente   /   Mistura Vanilla" : "Vertente   /   Editor de espécies", 1080, 660);
        f.MaximizeBox = true; f.MinimumSize = new(930, 590); f.AutoScaleMode = AutoScaleMode.None;
        var leftCol = Column(242); leftCol.Dock = DockStyle.Left;
        var rightCol = Column(327); rightCol.Dock = DockStyle.Right;
        var center = new Panel { Dock = DockStyle.Fill, Padding = new(9) };
        f.Controls.AddRange([center, leftCol, rightCol]);
        ListBox List(int height) => new() { Width = 206, Height = height, BackColor = bg, ForeColor = Color.White, BorderStyle = BorderStyle.None, IntegralHeight = false };
        var library = List(178); var active = List(146);
        leftCol.Controls.Add(LabelOf(vanilla ? "VANILLA" : "BIBLIOTECA", 206)); leftCol.Controls.Add(library);
        foreach (var s in vanilla ? Palette.Families.Select(SpeciesCatalog.Vanilla) : SpeciesCatalog.Presets()) library.Items.Add(s);
        if (both) foreach (var family in Palette.Families) library.Items.Add(SpeciesCatalog.Vanilla(family));
        var saved = new List<Species>();
        if (!vanilla && Directory.Exists(Library)) foreach (var path in Directory.GetFiles(Library, "*.json"))
        {
            try { var s = JsonSerializer.Deserialize<Species>(File.ReadAllText(path))!; s.Validate(); saved.Add(s); library.Items.Add(s); } catch (Exception ex) { status.Text = "Biblioteca: " + ex.Message; }
        }
        library.SelectedIndex = 0;
        var preview = new TreeView3D { Dock = DockStyle.Fill };
        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 92, Padding = new(4), BackColor = panel };
        var caption = LabelOf("EXEMPLAR", 390); caption.Dock = DockStyle.Top; caption.Height = 42;
        var details = LabelOf("", 470); details.AutoEllipsis = true; details.ForeColor = Color.White;
        center.Controls.AddRange([preview, caption, footer]);
        var props = new PropertyGrid { Width = 293, Height = 440, ToolbarVisible = false, HelpVisible = false, ViewBackColor = bg, ViewForeColor = Color.White, LineColor = panel, CategoryForeColor = mint, CategorySplitterColor = panel, BackColor = panel };
        var weight = Num(1, 1000, 1);
        int variant = 0;
        Species Selected() => mix[Math.Max(0, active.SelectedIndex)];
        void Draw()
        {
            var s = Selected(); try
            {
                s.Validate();
                var seed = World.TreeKey(P.TreeSeed ?? P.Seed + 211, variant, 0);
                var model = new BranchingTree().Generate(s, seed);
                preview.Model = model; preview.Invalidate();
                caption.Text = $"    {s.Name}    /    exemplar {variant + 1}";
                details.Text = $"{model.Blocks.Count} blocos    •    {model.Blocks.Keys.Max(p => p.Y)} de altura    •    seed {seed}";
            }
            catch (Exception e) { details.Text = e.Message; preview.Model = null; preview.Invalidate(); }
        }
        void RedrawList(int index)
        {
            active.BeginUpdate(); active.Items.Clear(); foreach (var s in mix) active.Items.Add(s); active.SelectedIndex = index; active.EndUpdate();
        }
        active.SelectedIndexChanged += (_, _) => { if (active.SelectedIndex < 0) return; props.SelectedObject = Selected(); weight.Value = Math.Clamp(Selected().Weight, 1, 1000); Draw(); };
        Btn(leftCol, "+  Adicionar à mistura", () => { if (library.SelectedItem is Species s && mix.Count < 64) { mix.Add(s.Copy()); RedrawList(mix.Count - 1); } }, 205);
        Btn(leftCol, "Substituir selecionada", () => { if (library.SelectedItem is Species s) { int i = active.SelectedIndex; mix[i] = s.Copy(); RedrawList(i); } }, 205);
        leftCol.Controls.Add(LabelOf("MISTURA DO PINCEL", 200)); leftCol.Controls.Add(active);
        Btn(leftCol, "Remover da mistura", () => { if (mix.Count > 1) { mix.RemoveAt(active.SelectedIndex); RedrawList(0); } else details.Text = "Mantenha pelo menos uma espécie."; }, 205);
        if (!vanilla) Btn(leftCol, "Salvar espécie na biblioteca", () =>
        {
            var s = Selected(); s.Validate(); Directory.CreateDirectory(Library); string path = Path.Combine(Library, Guid.NewGuid() + ".json"); File.WriteAllText(path, JsonSerializer.Serialize(s)); library.SelectedIndex = library.Items.Add(s.Copy()); details.Text = "Cópia salva na biblioteca local.";
        }, 205);
        if (vanilla)
        {
            rightCol.Controls.Add(LabelOf("PESO DE DISTRIBUIÇÃO")); rightCol.Controls.Add(weight);
            weight.ValueChanged += (_, _) => { if (active.SelectedIndex >= 0 && Selected().Weight != (int)weight.Value) { Selected().Weight = (int)weight.Value; RedrawList(active.SelectedIndex); } };
            rightCol.Controls.Add(new Label { Width = 267, Height = 130, Text = "Selecione uma espécie na mistura para definir seu peso. Com pesos 3 e 1, as probabilidades de escolha são 75% e 25%. O terreno pode limitar a implantação." });
        }
        else
        {
            rightCol.Controls.Add(LabelOf(both ? "Pesos por bioma • forest=5" : "FORMA E MATERIAIS")); rightCol.Controls.Add(props);
            props.PropertyValueChanged += (_, e) => { if (e.ChangedItem?.PropertyDescriptor?.Name is not ("Weight" or "Weights")) Selected().Family = null; if (e.ChangedItem?.PropertyDescriptor?.Name is "Weight" or "Name") RedrawList(active.SelectedIndex); else Draw(); };
            Btn(rightCol, "Editar paletas e pesos", () => { PaletteDialog(f, Selected()); props.Refresh(); Draw(); }, 280);
            rightCol.Controls.Add(new Label { Width = 285, Height = 42, Text = "Bloco:peso, bloco:peso. As frequências de árvores mortas e caídas somam até 100%." });
        }
        Btn(footer, "Galeria", () => Gallery(Selected(), null)); Btn(footer, "Regenerar", () => { variant++; Draw(); });
        Btn(footer, "Girar 90°", () => { preview.Turn++; preview.Invalidate(); });
        Btn(footer, "Aplicar ao pincel", () => { foreach (var s in mix) s.Validate(); if (vanilla) native = mix; else if (both) mixed = mix; else custom = mix; tree.SelectItem(vanilla ? 1 : both ? 3 : 2); f.Close(); }, 148).BackColor = Color.FromArgb(46, 109, 71);
        footer.Controls.Add(details); RedrawList(0);
        if (test != null) { f.Opacity = 0; f.Shown += (_, _) => { f.PerformLayout(); using Bitmap capture = new(f.Width, f.Height); f.DrawToBitmap(capture, new Rectangle(0, 0, f.Width, f.Height)); capture.Save(Path.Combine(test, vanilla ? "Vanilla.png" : both ? "Misto.png" : "Especies.png")); f.Close(); }; }
        f.ShowDialog(this);
    }
    void PaletteDialog(Form parent, Species species)
    {
        using var form = Dialog("Materiais por parte da árvore", 545, 420);
        var col = Column(530); col.Dock = DockStyle.Fill; col.Padding = new(18);
        form.Controls.Add(col);
        string[] names = ["Tronco", "Galhos", "Raízes", "Folhas"];
        string[] values = [species.Trunk, species.Branch, species.Root, species.Leaves];
        var fields = new TextBox[4];
        for (int i = 0; i < 4; i++)
        {
            int k = i; col.Controls.Add(LabelOf(names[k])); var line = new FlowLayoutPanel { Width = 490, Height = 37 };
            var txt = fields[k] = new TextBox { Text = values[k], Width = 215, BackColor = bg, ForeColor = Color.White };
            var menu = new ComboBox { Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            menu.Items.AddRange(k == 3 ? Palette.Foliage : Palette.Wood); menu.SelectedIndex = 0;
            line.Controls.AddRange([txt, menu]); Btn(line, "+ bloco", () => txt.Text += (txt.Text.Trim().Length == 0 ? "" : ",") + menu.Text + ":1", 78); col.Controls.Add(line);
        }
        col.Controls.Add(new Label { Width = 480, Height = 42, Text = "Edite os pesos no campo à esquerda. Exemplo: oak_log:4,birch_log:1" });
        Btn(col, "Confirmar paletas", () => { for (int i = 0; i < 4; i++) Palette.Parse(fields[i].Text, i == 3); species.Trunk = fields[0].Text; species.Branch = fields[1].Text; species.Root = fields[2].Text; species.Leaves = fields[3].Text; form.Close(); }, 200); form.ShowDialog(parent);
    }
}





