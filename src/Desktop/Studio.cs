using System.Drawing.Drawing2D;
using System.IO.Compression;
using System.Diagnostics;
namespace Vertente;

partial class Studio : Form
{
    static Color bg = Color.FromArgb(20, 25, 27), panel = Color.FromArgb(25, 31, 33), mint = Color.FromArgb(182, 239, 121);
    readonly Atlas atlas = new();
    readonly History history = new();
    Project P => history.Current;
    Project settings = new();
    readonly Label status = new() { Dock = DockStyle.Bottom, Height = 34, TextAlign = ContentAlignment.MiddleLeft, Padding = new(12, 0, 0, 0) };
    readonly FlowLayoutPanel bar = new() { Dock = DockStyle.Top, Height = 60, Padding = new(7), WrapContents = false, AutoScroll = true };
    readonly FlowLayoutPanel left = Column(226), right = Column(290);
    readonly PropertyGrid grid = new() { Width = 229, Height = 423, ToolbarVisible = false, HelpVisible = false, ViewBackColor = bg, ViewForeColor = Color.White, LineColor = panel, PropertySort = PropertySort.Alphabetical };
    readonly Picker material = Combo("gravel", "dirt_path", "coarse_dirt", "oak_planks", "mud_bricks", "deepslate", "cobblestone", "stone_bricks", "andesite", "dirt", "grass_block", "sand", "snow_block"), ore = Combo("iron_ore", "diamond_ore", "gold_ore", "coal_ore", "redstone_ore", "lapis_ore", "emerald_ore", "copper_ore"), host = Combo("*", "stone", "deepslate", "granite", "andesite", "diorite"), biome = Combo(BiomeIds);
    readonly NumericUpDown radius = Num(1, 180, 8), power = Num(1, 100, 45), low = Num(-64, 319, -64), high = Num(-64, 319, 319), depth = Num(0, 380, 5), size = Num(1, 32, 5), slice = Num(-64, 319, 10);
    readonly CheckBox square = new() { Text = "Ponta quadrada", AutoSize = true };
    string tool = "Elevar";
    readonly List<Button> buttons = [];
    CancellationTokenSource? cancel;
    Project? pending;
    string recovery = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Vertente", "Auto.vertente");
    static FlowLayoutPanel Column(int w) => new() { Width = w, BackColor = panel, AutoScroll = true, WrapContents = false, FlowDirection = FlowDirection.TopDown, Padding = new(8, 6, 0, 12) };
    static NumericUpDown Num(int min, int max, int val) => new() { Minimum = min, Maximum = max, Value = val, Width = 80, BackColor = bg, ForeColor = Color.White };
    static Picker Combo(params string[] items) => new(items);
    static Label LabelOf(string text, int width = 225) => new() { Text = text, AutoSize = false, Width = width, Height = 26, ForeColor = mint, TextAlign = ContentAlignment.MiddleLeft };
    static Button Btn(Control parent, string text, Action fn, int w = 0)
    {
        var b = new Button() { Text = text, Height = 32, AutoSize = w == 0, Width = w == 0 ? 68 : w, FlatStyle = FlatStyle.Flat, BackColor = bg, ForeColor = Color.White, Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0; b.Click += (_, _) => { try { fn(); } catch (Exception ex) { Error(ex); } }; parent.Controls.Add(b); return b;
    }
    static void Error(Exception ex) => MessageBox.Show(ex.Message, "Vertente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    void Row(string label, Control input) { var row = new FlowLayoutPanel() { Width = 230, Height = 30, Margin = Padding.Empty }; row.Controls.Add(LabelOf(label, 130)); row.Controls.Add(input); right.Controls.Add(row); }
    void Choose(string id)
    {
        atlas.InspectTree = null; tool = id; ContextPanel(id); atlas.Lasso = id == "Laço"; foreach (var b in buttons) { b.BackColor = b.Text == id ? mint : bg; b.ForeColor = b.Text == id ? bg : Color.White; }
        radius.Value = id == "Vegetação" && P.Strokes.LastOrDefault(s => s.ForestData != null) is Stroke previousBrush ? previousBrush.Radius : id == "Lago" ? 18 : id == "Estrada" ? 3 : id == "Minério" ? 18 : 8;
        status.Text = id switch { "Rio" => "Trace o curso. Use o plano global ou ajuste a cota. A inclinação e a largura limitam a profundidade.", "Lago" => "A cota global define o plano da água. A prévia mostra a faixa de adaptação antes de aplicar.", "Suavizar" => "Arraste para reduzir rugosidades. Aumente Preservar Y para proteger encostas.", "Minério" => "Escolha o minério, Y mínimo e máximo, profundidade e densidade. Arraste no mapa.", "Laço" => "Contorne a seleção. As próximas pinceladas ficarão restritas ao polígono.", "Nivelar" => "A força define a altitude de destino entre 1 e 100.", _ => id + "   •   Arraste para pintar. Use o botão direito para mover e a roda para ampliar." };
    }
    public Studio()
    {
        Text = "Vertente   /   Estúdio de terrenos"; WindowState = FormWindowState.Maximized; MinimumSize = new(1000, 680); Font = new("Segoe UI", 9.5f); BackColor = bg; ForeColor = Color.White; KeyPreview = true;
        left.Dock = DockStyle.Left; right.Dock = DockStyle.Right;
        Controls.AddRange([atlas, left, right, status, bar]);
        bar.Controls.Add(LabelOf("⋁Λ   Vertente", 115));
        Btn(bar, "Novo", Home); Btn(bar, "Abrir", Open); Btn(bar, "Salvar", Save);
        Btn(bar, "Desfazer", () => { history.Undo(); dirty = true; pending = P; RefreshWorld(); }); Btn(bar, "Refazer", () => { history.Redo(); dirty = true; pending = P; RefreshWorld(); });
        Btn(bar, "Gerar", Generate); var export = Btn(bar, "Exportar", Export); export.BackColor = mint; export.ForeColor = bg;
        Btn(bar, "2D / 3D", () => { atlas.Three = !atlas.Three; atlas.Fit(); atlas.Render(); });
        Btn(bar, "Girar", () => { atlas.Three = true; atlas.Rotation++; atlas.Render(); });
        Btn(left, "Ajustar vista", atlas.Fit, 180);
        left.Controls.Add(LabelOf("MÓDULOS", 120));
        foreach (string id in new[] { "Elevar", "Baixar", "Nivelar", "Suavizar", "Material", "Bioma", "Vegetação", "Rio", "Lago", "Minério", "Apagar veio", "Estrada", "Laço" }) { var button = Btn(left, id, () => Choose(id), 180); button.Image = ToolIcon(id); button.ImageAlign = ContentAlignment.MiddleLeft; buttons.Add(button); }
        Btn(left, "Gerar área do laço", GenerateArea, 180);
        Btn(left, "Limpar laço", () => { atlas.Selection.Clear(); atlas.Invalidate(); }, 112);
        Btn(left, "Importar PNG", Import, 112);
        Btn(left, "Recuperar", () => Change(Store.Load(recovery), true), 112);
        left.Controls.Add(new Label() { Text = "Roda   Zoom\nDireito   Mover\nEsc   Cancelar", AutoSize = true, Padding = new(4, 12, 0, 0) });
        right.Controls.Add(LabelOf("VISUALIZAÇÃO"));
        var view = Combo("Paisagem", "Altitude e curvas", "Temperatura", "Umidade", "Depósitos", "Drenagem", "Corte horizontal", "Corte vertical"); right.Controls.Add(view);
        view.SelectedIndexChanged += (_, _) => { atlas.Layer = view.SelectedIndex; slice.Minimum = atlas.Layer == 7 ? -(atlas.W?.N ?? 256) / 2 : -64; slice.Maximum = atlas.Layer == 7 ? (atlas.W?.N ?? 256) / 2 - 1 : 319; ContextPanel(tool); atlas.Render(); };
        Row("Corte em Y", slice); slice.ValueChanged += (_, _) => { atlas.Slice = (int)slice.Value; atlas.Render(); };
        CheckBox lines = new() { Text = "Grade de chunks", AutoSize = true }; lines.CheckedChanged += (_, _) => { atlas.Grid = lines.Checked; atlas.Render(); }; right.Controls.Add(lines); PreviewFilters();
        right.Controls.Add(LabelOf("PINCEL")); Row("Raio", radius); radius.ValueChanged += (_, _) => atlas.Radius = (int)radius.Value; Row("Força / densidade", power); Row("Y mínimo", low); Row("Y máximo", high); right.Controls.Add(square);
        right.Controls.Add(LabelOf("Minério • rocha hospedeira")); right.Controls.Add(ore); right.Controls.Add(host); Row("Profundidade ≥", depth); Row("Até profundidade", maxDepth); Row("Suavização %", soft); Row("Escala do veio", size); right.Controls.Add(tree); VegetationPanel();
        right.Controls.Add(LabelOf("Material / estrada")); right.Controls.Add(material); right.Controls.Add(LabelOf("Bioma")); right.Controls.Add(biome); var atlasButton = Btn(right, "Catálogo de biomas", () => Catalog(biome), 225); waterControls[atlasButton] = "Bioma";
        WaterPanel(); right.Controls.Add(LabelOf("MUNDO   /   aplicar com Gerar"));
        var preset = Combo("Personalizado", "Campos temperados", "Cordilheiras alpinas", "Arquipélagos tropicais", "Continentes realistas", "Florestas densas", "Desertos", "Taiga", "Terrenos vulcânicos", "Cânions", "Planícies medievais", "Ilhas de sobrevivência"); right.Controls.Add(preset);
        preset.SelectedIndexChanged += (_, _) => { Preset(preset.SelectedIndex); settings.PresetName = preset.Text; };
        Btn(right, "Sortear semente", () => { settings.Seed = Random.Shared.NextInt64(); grid.Refresh(); }, 225);
        Btn(right, "Geologia e mundo vivo", () => NaturePanel(settings), 225); Btn(right, "Camadas oceânicas", () => { if (settings.Ocean == null) { MessageBox.Show("Selecione Mundo Oceânico em Novo mundo."); return; } if (OceanPanel(settings)) grid.Refresh(); }, 225);
        Btn(right, "Solo do mundo em branco", () => BlankPanel(settings), 225);
        var basic = new CheckBox { Text = "Configurações avançadas", AutoSize = true }; right.Controls.Add(basic);
        basic.CheckedChanged += (_, _) => { grid.BrowsableAttributes = basic.Checked ? new System.ComponentModel.AttributeCollection(System.ComponentModel.BrowsableAttribute.Yes) : new System.ComponentModel.AttributeCollection(new System.ComponentModel.CategoryAttribute("Básicas")); grid.Refresh(); };
        basic.Checked = true; basic.Checked = false;
        right.Controls.Add(grid); Btn(right, "Aplicar e gerar", Generate, 225);
        atlas.Apply = PaintStroke; atlas.Inspect = pt => { if (cancel != null || atlas.W == null) return; var c = atlas.W.At(pt.X, pt.Y); status.Text = $"X {pt.X}    Z {pt.Y}    Y {c.H}   Água {(c.Water > c.H ? c.Water.ToString() : "—")}      {c.Biome}   /   {c.Top}      Fluxo {c.Flow}      {P.N} × {P.N}   {c.Ore?.Material} {c.Weight:0}%      {GC.GetTotalMemory(false) >> 20} MB     •   {tool}"; };
        Btn(bar, "Mundo", () => Choose("Mundo")); Btn(left, "Ajuda", HelpTable, 180); Layers(); Choose(tool); Shown += (_, _) => { if (Opacity > 0) Home(); };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) cancel?.Cancel(); if (cancel != null) return;
            if (e.Control && e.KeyCode == Keys.S) Save();
            if (e.Control && e.KeyCode == Keys.Z) { history.Undo(); dirty = true; pending = P; RefreshWorld(); }
            if (e.Control && e.KeyCode == Keys.Y) { history.Redo(); dirty = true; pending = P; RefreshWorld(); }
        };
        var timer = new System.Windows.Forms.Timer() { Interval = 30000 }; timer.Tick += async (_, _) => { if (pending != null && cancel == null) { try { Directory.CreateDirectory(Path.GetDirectoryName(recovery)!); var snapshot = pending; pending = null; await Task.Run(() => Store.Save(recovery, snapshot)); } catch (Exception ex) { status.Text = ex.Message; } } }; timer.Start();
        FormClosing += (_, e) => { if (cancel != null) { cancel.Cancel(); e.Cancel = true; } else if (dirty) { var answer = MessageBox.Show("Salvar o projeto antes de sair?", "Vertente", MessageBoxButtons.YesNoCancel); if (answer == DialogResult.Yes) Save(); e.Cancel = answer == DialogResult.Cancel || answer == DialogResult.Yes && dirty; } };
    }
}
