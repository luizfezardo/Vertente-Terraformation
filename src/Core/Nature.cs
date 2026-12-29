using System.ComponentModel;
namespace Vertente;

public enum Motor { Legado, Avançado }
public enum Pattern { Manchas, Grãos, Faixas }
public record Blend(string Blocks, int Scale = 8, Pattern Pattern = Pattern.Manchas);
public partial class Project
{
    [Category("Básicas")] public Motor Motor { get; set; }
    [System.Text.Json.Serialization.JsonIgnore, Category("Básicas"), DisplayName("Plano da água Y")] public int Plano { get => Sea + 1; set => Sea = Math.Clamp(value, -58, 296) - 1; }
    [Browsable(false)] public NaturalSettings Nature { get; set; } = new();
}
public record NaturalSettings
{
    [Category("01 • Relevo")] public int Erosao { get; set; } = 2;
    [Category("01 • Relevo")] public int Vales { get; set; } = 36;
    [Category("01 • Relevo")] public int Cavidades { get; set; } = 48;
    [Category("01 • Relevo")] public int EscalaClima { get; set; } = 125;
    [Category("01 • Relevo")] public int LarguraFluvial { get; set; } = 100;
    [Category("02 • Geologia")] public string Estratos { get; set; } = "stone:6,andesite:2,granite:2,diorite,tuff,calcite";
    [Category("02 • Geologia")] public string Fundacao { get; set; } = "deepslate:8,tuff:2";
    [Category("02 • Geologia")] public string Bolsões { get; set; } = "granite:2,diorite,andesite,tuff";
    [Category("02 • Geologia")] public string Veios { get; set; } = "calcite:2,tuff";
    [Category("02 • Geologia")] public int MinY { get; set; } = -12;
    [Category("02 • Geologia")] public int MaxY { get; set; } = 295;
    [Category("02 • Geologia")] public int Espessura { get; set; } = 14;
    [Category("02 • Geologia")] public int EscalaRocha { get; set; } = 54;
    [Category("02 • Geologia")] public int Irregularidade { get; set; } = 14;
    [Category("02 • Geologia")] public int Transicao { get; set; } = 5;
    [Category("02 • Geologia")] public int FrequenciaVeios { get; set; } = 12;
    [Category("02 • Geologia")] public int FrequenciaBolsões { get; set; } = 25;
    [Category("03 • Solo")] public string Superficie { get; set; } = "grass_block:24,coarse_dirt:1";
    [Category("03 • Solo")] public string Solo { get; set; } = "dirt:8,coarse_dirt";
    [Category("03 • Solo")] public int SoloMinY { get; set; } = -60;
    [Category("03 • Solo")] public int SoloMaxY { get; set; } = 295;
    [Category("03 • Solo")] public int EspessuraSolo { get; set; } = 4;
    [Category("03 • Solo")] public int EscalaSolo { get; set; } = 19;
    [Category("04 • Sub-bosque")] public string Plantas { get; set; } = "grass:16,tall_grass:3,fern:4,poppy,dandelion,azure_bluet,oxeye_daisy";
    [Category("04 • Sub-bosque")] public int Densidade { get; set; } = 26;
    [Category("04 • Sub-bosque")] public int EscalaMancha { get; set; } = 13;
    [Category("04 • Sub-bosque")] public int UmidadeMin { get; set; } = 15;
    [Category("04 • Sub-bosque")] public int UmidadeMax { get; set; } = 100;
    [Category("04 • Sub-bosque")] public int AltitudeMin { get; set; } = -60;
    [Category("04 • Sub-bosque")] public int AltitudeMax { get; set; } = 295;
    [Category("04 • Sub-bosque")] public int DecliveMax { get; set; } = 3;
    [Category("04 • Sub-bosque")] public int ArbustosPorMil { get; set; } = 8;
    [Category("05 • Formações")] public string Pedras { get; set; } = "stone:4,andesite:3,mossy_cobblestone:2,granite";
    [Category("05 • Formações")] public int PedrasPorMil { get; set; } = 3;
    [Category("05 • Formações")] public int CaidosPorMil { get; set; } = 1;
    [Category("05 • Formações")] public int TentativasCaidosPct { get; set; } = 12;
    [Category("05 • Formações")] public int DistanciaCaidos { get; set; } = 18;
    [Category("05 • Formações")] public int MaxCaidos64 { get; set; } = 1;
    [Category("06 • Drenagem automática")] public bool NascentesAltas { get; set; }
    [Category("06 • Drenagem automática")] public bool LagosAltos { get; set; }
    [Category("06 • Drenagem automática")] public int AcimaDoMar { get; set; } = 24;
    [Category("06 • Drenagem automática")] public int AtenuacaoAltitude { get; set; } = 85;
    [Category("06 • Drenagem automática")] public int PenalidadeDeclive { get; set; } = 60;
    [Category("06 • Drenagem automática")] public int ProfundidadeLagoAlto { get; set; } = 2;
    [Category("05 • Formações")] public int RaioPedra { get; set; } = 3;
    [Category("05 • Formações")] public bool AcomodarRochedos { get; set; }
}
public static class BlockSet
{
    public static readonly string[] Solid = "stone granite andesite diorite deepslate tuff calcite grass_block dirt coarse_dirt gravel sand red_sand sandstone clay mud mud_bricks cobblestone mossy_cobblestone stone_bricks oak_planks dirt_path basalt blackstone moss_block terracotta packed_mud snow_block podzol".Split(' ');
    public static readonly string[] Plants = "grass tall_grass fern large_fern dandelion poppy azure_bluet oxeye_daisy cornflower allium blue_orchid lily_of_the_valley".Split(' ');
    public static bool Plant(string id) => id.Contains('@') ? id.EndsWith("@lower") || id.EndsWith("@upper") : Array.IndexOf(Plants, id) >= 0;
}





