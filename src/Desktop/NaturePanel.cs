namespace Vertente;

partial class Studio
{
    readonly CheckBox buried = new() { Text = "Subterrânea • manter teto", AutoSize = true };
    Blend? riverBed, riverShore, lakeBed, lakeShore, roadBlend;
    Blend? BlendPanel(Blend? current, string single)
    {
        using var f = Dialog("Paleta • " + tool, 520, 390); var col = Column(500); col.Dock = DockStyle.Fill; f.Controls.Add(col);
        var text = new TextBox { Width = 460, Multiline = true, Height = 82, Text = current?.Blocks ?? single };
        var add = Combo(BlockSet.Solid); var scale = Num(1, 256, current?.Scale ?? 8); var mode = Combo("Manchas", "Grãos", "Faixas"); mode.SelectItem((int)(current?.Pattern ?? Pattern.Manchas));
        col.Controls.AddRange([LabelOf("Edite ou remova blocos e pesos • stone:3,gravel:1", 460), text, add]);
        Btn(col, "Adicionar bloco", () => text.Text += (text.Text.Length == 0 ? "" : ",") + add.Text + ":1", 215);
        col.Controls.AddRange([LabelOf("Escala e mistura por seed"), scale, mode]);
        Btn(col, "Aplicar paleta", () => { _ = new Mixture(text.Text); current = new(text.Text, (int)scale.Value, (Pattern)mode.SelectedIndex); f.Close(); }, 215);
        Btn(col, "Voltar ao bloco único", () => { current = null; f.Close(); }, 215); f.ShowDialog(this); return current;
    }
    void NaturePanel(Project project)
    {
        using var f = Dialog("Geologia e mundo vivo   /   Avançado", 720, 615);
        var g = new PropertyGrid { Dock = DockStyle.Fill, ToolbarVisible = false, HelpVisible = false, ViewBackColor = bg, ViewForeColor = Color.White, CategoryForeColor = mint, LineColor = panel, BackColor = panel };
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 90 };
        var info = new Label { Text = "    Use bloco:peso separados por vírgula. Ative Avançado e gere para aplicar.", Height = 35, Dock = DockStyle.Top };
        f.Controls.AddRange([g, bottom, info]);
        var n = project.Nature with { }; g.SelectedObject = n;
        var presets = Combo("Sedimentar", "Vulcânico", "Calcário", "Bosque úmido", "Pradaria");
        presets.SelectedIndexChanged += (_, _) =>
        {
            n = presets.SelectedIndex switch
            {
                1 => n with { Estratos = "basalt:5,blackstone:3,tuff", Bolsões = "andesite,granite", Veios = "calcite", Espessura = 18 },
                2 => n with { Estratos = "calcite:3,diorite,stone:4", Bolsões = "tuff,clay", Espessura = 8 },
                3 => n with { Densidade = 46, Plantas = "fern:8,large_fern:3,grass:4,azure_bluet", ArbustosPorMil = 17 },
                4 => n with { Densidade = 58, Plantas = "grass:10,tall_grass:4,dandelion:2,poppy,oxeye_daisy", PedrasPorMil = 1 },
                _ => new NaturalSettings()
            }; g.SelectedObject = n;
        };
        bottom.Controls.Add(presets);
        Btn(bottom, "Blocos disponíveis", () => MessageBox.Show(string.Join(", ", BlockSet.Solid) + "\n\n" + string.Join(", ", BlockSet.Plants), "Materiais e plantas"));
        Btn(bottom, "Guardar ajustes", () => { World.Validate(n); project.Nature = n; f.Close(); });
        f.ShowDialog();
    }
}
