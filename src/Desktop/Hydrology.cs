namespace Vertente;

partial class Studio
{
    readonly NumericUpDown riverDepth = Num(1, 16, 3), lakeDepth = Num(1, 16, 5), riverBank = Num(1, 64, 6), lakeBank = Num(1, 64, 8), riverSlope = Num(5, 100, 50), lakeSlope = Num(5, 100, 45), lakeLevel = Num(-59, 295, 62), preserve = Num(0, 100, 75);
    readonly CheckBox localLevel = new() { Text = "Nível local automático", Checked = true, AutoSize = true };
    readonly Picker bed = Combo("gravel", "clay", "sand", "stone", "mud", "andesite", "cobblestone"), shore = Combo("sand", "gravel", "grass_block", "clay", "mud", "stone");
    readonly Dictionary<Control, string> waterControls = new();
    void WaterPanel()
    {
        void Field(string mode, string label, Control c) { Row(label, c); waterControls[c.Parent!] = mode; }
        void Add(string mode, Control c) { right.Controls.Add(c); waterControls[c] = mode; }
        Field("Suavizar", "Preservar Y %", preserve);
        Add("Rio", LabelOf("RIO    /    arraste o percurso"));
        Field("Rio", "Profundidade", riverDepth); Field("Rio", "Margem", riverBank); Field("Rio", "Inclinação %", riverSlope);
        Add("Lago", LabelOf("LAGO    /    pinte a área"));
        Add("Lago", localLevel); Field("Lago", "Nível Y", lakeLevel); lakeLevel.Enabled = false;
        localLevel.CheckedChanged += (_, _) => lakeLevel.Enabled = !localLevel.Checked;
        Field("Lago", "Profundidade", lakeDepth); Field("Lago", "Borda", lakeBank); Field("Lago", "Inclinação %", lakeSlope);
        Add("Água", LabelOf("Leito")); Add("Água", bed); Add("Água", LabelOf("Margem")); Add("Água", shore);
    }
    Hydro? HydrologySettings() => tool switch
    {
        "Rio" => new((int)riverDepth.Value, (int)riverBank.Value, (int)riverSlope.Value, null, bed.Text, shore.Text),
        "Lago" => new((int)lakeDepth.Value, (int)lakeBank.Value, (int)lakeSlope.Value, localLevel.Checked ? null : (int)lakeLevel.Value, bed.Text, shore.Text),
        _ => null
    };
}
