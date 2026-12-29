namespace Vertente;

partial class Studio
{
    readonly NumericUpDown riverDepth = Num(1, 16, 3), lakeDepth = Num(1, 16, 5), riverBank = Num(1, 64, 6), lakeBank = Num(1, 64, 8), riverSlope = Num(5, 100, 50), lakeSlope = Num(5, 100, 45), lakeLevel = Num(-58, 296, 63), preserve = Num(0, 100, 75);
    readonly CheckBox localLevel = new() { Text = "Usar plano global", Checked = true, AutoSize = true };
    readonly Picker bed = Combo("gravel", "clay", "sand", "stone", "mud", "andesite", "cobblestone"), shore = Combo("sand", "gravel", "grass_block", "clay", "mud", "stone");
    readonly Dictionary<Control, string> waterControls = new();
    readonly NumericUpDown roadBank = Num(1, 64, 8), roadGrade = Num(5, 100, 35);
    void WaterPanel()
    {
        void Field(string mode, string label, Control c) { Row(label, c); waterControls[c.Parent!] = mode; }
        void Add(string mode, Control c) { right.Controls.Add(c); waterControls[c] = mode; }
        Field("Estrada", "Talude", roadBank); Field("Estrada", "Inclinação %", roadGrade); Field("Suavizar", "Preservar Y %", preserve);
        Add("Rio", LabelOf("RIO    /    arraste o percurso"));
        Field("Rio", "Profundidade", riverDepth); Field("Rio", "Margem", riverBank); Field("Rio", "Inclinação %", riverSlope);
        Add("Lago", LabelOf("LAGO    /    pinte a área"));
        Add("Água", localLevel); Field("Água", "Plano Y", lakeLevel); Add("Água", buried); lakeLevel.Enabled = false;
        localLevel.CheckedChanged += (_, _) => lakeLevel.Enabled = !localLevel.Checked;
        Field("Lago", "Profundidade", lakeDepth); Field("Lago", "Borda", lakeBank); Field("Lago", "Inclinação %", lakeSlope);
        Add("Água", LabelOf("Leito")); Add("Água", bed); Add("Água", LabelOf("Margem")); Add("Água", shore);
        void PaletteButton(string mode, string caption, Action action) { var b = Btn(right, caption, action, 225); waterControls[b] = mode; }
        PaletteButton("Água", "Paleta do leito", () => { if (tool == "Rio") riverBed = BlendPanel(riverBed, bed.Text); else lakeBed = BlendPanel(lakeBed, bed.Text); });
        PaletteButton("Água", "Paleta da margem", () => { if (tool == "Rio") riverShore = BlendPanel(riverShore, shore.Text); else lakeShore = BlendPanel(lakeShore, shore.Text); });
        PaletteButton("Estrada", "Paleta da estrada", () => roadBlend = BlendPanel(roadBlend, material.Text));
    }
    Hydro? HydrologySettings() => tool switch
    {
        "Rio" => new((int)riverDepth.Value, (int)riverBank.Value, (int)riverSlope.Value, localLevel.Checked ? null : (int)lakeLevel.Value - 1, bed.Text, shore.Text, riverBed, riverShore, localLevel.Checked, buried.Checked, true, true),
        "Lago" => new((int)lakeDepth.Value, (int)lakeBank.Value, (int)lakeSlope.Value, localLevel.Checked ? null : (int)lakeLevel.Value - 1, bed.Text, shore.Text, lakeBed, lakeShore, localLevel.Checked, buried.Checked, true, true),
        "Estrada" => new Hydro(1, (int)roadBank.Value, (int)roadGrade.Value, Grade: true),
        _ => null
    };
}



