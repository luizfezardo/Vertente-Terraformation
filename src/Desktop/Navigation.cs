namespace Vertente;

partial class Studio
{
    readonly NumericUpDown maxDepth = Num(0, 383, 383), soft = Num(0, 100, 33);
    readonly Picker tree = Combo("Automático", "Vanilla", "Procedural", "Misto");
    Control[]? catalog;
    void ContextPanel(string id)
    {
        right.SuspendLayout(); catalog ??= right.Controls.Cast<Control>().ToArray(); right.Controls.Clear(); bool oreMode = id == "Minério", brush = id != "Laço" && id != "Mundo";
        power.Maximum = oreMode ? 200 : 100;
        bool world = false, tools = false;
        foreach (Control item in catalog)
        {
            if (plantControls.Contains(item)) { if (id == "Vegetação") right.Controls.Add(item); continue; }
            if (waterControls.TryGetValue(item, out var mode)) { if (mode == id || mode == "Água" && id is "Rio" or "Lago") right.Controls.Add(item); continue; }
            if (item == slice.Parent) { slice.Parent.Controls[0].Text = atlas.Layer == 7 ? "Corte em Z" : "Corte em Y"; if (atlas.Layer is not (6 or 7)) continue; }
            if (item.Text.StartsWith("MUNDO")) world = true;
            if (item.Text == "PINCEL") tools = true;
            if (world) { if (id == "Mundo") right.Controls.Add(item); continue; }
            if (!tools) { right.Controls.Add(item); continue; }
            bool show = item == tree ? id == "Vegetação" : item == ore || item == host || item.Text.StartsWith("Minério") || item == depth.Parent || item == size.Parent || item == maxDepth.Parent || item == soft.Parent ? oreMode :
            item == material || item.Text == "Material / estrada" ? id is "Material" or "Estrada" :
            item == biome || item.Text == "Bioma" ? id == "Bioma" :
            item == power.Parent ? id is "Vegetação" or "Minério" or "Elevar" or "Baixar" or "Nivelar" or "Suavizar" :
            item == high.Parent || item == low.Parent ? brush && id != "Apagar veio" : brush; if (show) right.Controls.Add(item);
        }
        radius.Parent!.Controls[0].Text = id == "Rio" ? "Meia largura" : id == "Lago" ? "Raio do lago" : "Raio";
        power.Parent!.Controls[0].Text = id == "Suavizar" ? "Intensidade %" : oreMode ? "Por passada %" : id == "Nivelar" ? "Altitude alvo" : "Força / densidade";
        right.AutoScrollPosition = Point.Empty; right.ResumeLayout();
    }
    void Layers()
    {
        left.Controls.Add(LabelOf("CAMADAS ATIVAS", 185));
        foreach (string label in new[] { "Vegetação", "Estradas", "Minérios" })
        {
            var box = new CheckBox { Text = label, Checked = true, Width = 175 };
            left.Controls.Add(box);
            box.Click += (_, _) => { var p = P.Copy(); if (label == "Vegetação") p.ForestEnabled = box.Checked; else if (label == "Estradas") p.RoadsEnabled = box.Checked; else p.OreEnabled = box.Checked; Change(p); };
        }
    }
    void SyncLayers() { foreach (var box in left.Controls.OfType<CheckBox>()) box.Checked = box.Text switch { "Vegetação" => P.ForestEnabled, "Estradas" => P.RoadsEnabled, _ => P.OreEnabled }; }
    Form Dialog(string title, int width = 530, int height = 525) => new() { Text = title, BackColor = bg, ForeColor = Color.White, Font = Font, ClientSize = new(width, height), StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false };
    void HelpTable()
    {
        using var f = Dialog("Guia de ferramentas", 640, 500);
        var list = new ListView { Dock = DockStyle.Fill, View = View.Details, BackColor = panel, ForeColor = Color.White, FullRowSelect = true };
        list.Columns.Add("Ferramenta", 150); list.Columns.Add("Efeito no mundo", 455);
        foreach (string row in new[] { "Elevar / Baixar|Altera a altura dentro do intervalo Y.", "Nivelar|Aproxima o piso da altitude escolhida.", "Suavizar|Reduz os desníveis locais.", "Material|Troca o bloco de superfície.", "Bioma|Altera a paleta de biomas em células de 4 blocos.", "Vegetação|Misture espécies e pinte em solo seco. Y filtra a base.", "Rio|Arraste o percurso. Escolha o plano global ou local.", "Lago|Pinte a área. O plano global pode ser substituído.", "Minério|Soma até 200% por tipo. Y e profundidade limitam veios.", "Apagar veio|Remove todas as máscaras na área.", "Estrada|Nivela, pavimenta e remove árvores conflitantes.", "Laço|Limita os próximos traços até Limpar laço.", "Mundo|Ajuste o projeto. FixedSeed mantém a semente ao gerar." }) list.Items.Add(new ListViewItem(row.Split('|')));
        f.Controls.Add(list); f.ShowDialog(this);
    }
    void Home() => ShowHome(null); void ShowHome(string? test)
    {
        using var f = Dialog("Vertente Studio", 590, 670);
        var col = Column(540); col.Dock = DockStyle.Fill; col.Padding = new Padding(32, 22, 20, 20); f.Controls.Add(col);
        var title = LabelOf("⋁Λ   Vertente Studio", 450); title.Height = 60; title.Font = new Font("Segoe UI", 22, FontStyle.Bold); col.Controls.Add(title);
        var nav = new FlowLayoutPanel { Width = 510, Height = 46 }; col.Controls.Add(nav);
        var body = Column(480); body.Height = 490; col.Controls.Add(body);
        var motor = Combo("Avançado", "Legado"); var sea = Num(-58, 296, 63);
        var model = new Project { RegionalTerrain = true }; model.Nature.TentativasCaidosPct = 3; model.Nature.AcomodarRochedos = true; model.Roll();
        var name = new TextBox { Width = 390, Text = "Vale do Reno" };
        var side = Num(32, 2048, 256); side.Increment = 32;
        var kind = Combo("Ilha", "Continente", "Plano", "Mundo em branco", "Mundo Oceânico");
        var preset = Combo("Personalizado", "Campos temperados", "Cordilheiras alpinas", "Arquipélagos tropicais", "Continentes realistas", "Florestas densas", "Desertos", "Taiga", "Terrenos vulcânicos", "Cânions", "Planícies medievais", "Ilhas de sobrevivência");
        var seed = new TextBox { Width = 260, Text = model.Seed.ToString() };
        var fix = new CheckBox { Text = "Semente fixa", Width = 200, Checked = PropertiesFixed() };
        kind.SelectedIndexChanged += (_, _) => { if (kind.SelectedIndex == 3) BlankPanel(model); if (kind.SelectedIndex == 4) { if (!OceanPanel(model)) { kind.SelectItem(1); return; } sea.Minimum = -62; sea.Maximum = 318; sea.Value = model.Sea + 1; } sea.Enabled = preset.Enabled = kind.SelectedIndex != 4; };
        void NewPage()
        {
            body.Controls.Clear(); body.Controls.AddRange([LabelOf("Nome do mundo"), name, LabelOf("Lado em blocos • múltiplo de 32", 370), side, kind, preset, motor, LabelOf("Plano da água Y • topo Y−1", 355), sea, LabelOf("Semente de 64 bits"), seed, fix]);
            Btn(body, "Criar mundo", () =>
            {
                if (!long.TryParse(seed.Text, out long value) || side.Value % 32 != 0 || string.IsNullOrWhiteSpace(name.Text) || name.Text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) throw new ArgumentException("Confira nome, lado e semente.");
                settings = model.Copy(); settings.Motor = motor.SelectedIndex == 0 ? Motor.Avançado : Motor.Legado; settings.Plano = (int)sea.Value; if (kind.SelectedIndex != 4) { settings.Ocean = null; Preset(preset.SelectedIndex); } else settings.SetOcean(model.Ocean!); settings.Name = name.Text.Trim(); settings.N = (int)side.Value; settings.Seed = value; settings.FixedSeed = fix.Checked; settings.PresetName = kind.SelectedIndex == 4 ? "Mundo Oceânico" : preset.Text; settings.Island = kind.SelectedIndex == 0;
                settings.Blank = kind.SelectedIndex == 3;
                if (kind.SelectedIndex == 2) { settings.Relief = 0; settings.Land = 4; settings.Flow = 0; }
                f.Close(); Change(settings.Copy(), true);
            }, 220);
        }
        Btn(nav, "Novo mundo", NewPage); Btn(nav, "Geologia", () => NaturePanel(model));
        Btn(nav, "Meus projetos", () =>
        {
            body.Controls.Clear(); Btn(body, "Abrir arquivo .vertente", () => { f.Close(); Open(); }, 260);
            foreach (var path in Directory.GetFiles(AppContext.BaseDirectory, "*.vertente").Concat(Recent()).Distinct().Where(File.Exists))
                Btn(body, Path.GetFileName(path), () => { var p = Store.Load(path); RestoreBrush(p); f.Close(); Change(p, true); }, 340);
        });
        Btn(nav, "Configurações", () => { body.Controls.Clear(); body.Controls.Add(fix); Btn(body, "Guardar preferência", () => { Directory.CreateDirectory(Path.GetDirectoryName(recovery)!); File.WriteAllText(recovery + ".prefs", fix.Checked.ToString()); NewPage(); }, 250); });
        NewPage(); if (test != null) f.Shown += (_, _) => { using Bitmap shot = new(f.Width, f.Height); f.DrawToBitmap(shot, new Rectangle(0, 0, f.Width, f.Height)); shot.Save(Path.Combine(test, "Inicio.png"), System.Drawing.Imaging.ImageFormat.Png); f.Close(); }; f.ShowDialog(this); if (atlas.W == null && cancel == null) RefreshWorld();
    }
    bool PropertiesFixed() => File.Exists(recovery + ".prefs") && File.ReadAllText(recovery + ".prefs") == "True";
    string[] Recent() => File.Exists(recovery + ".recent") ? File.ReadAllLines(recovery + ".recent") : [];
    void Remember(string file) { Directory.CreateDirectory(Path.GetDirectoryName(recovery)!); File.WriteAllLines(recovery + ".recent", new[] { file }.Concat(Recent()).Distinct().Take(12)); }
}
