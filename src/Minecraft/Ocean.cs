namespace Vertente;

public partial class Java1201
{
    static void LaunchBoat(string path, int x, int y, int z)
    {
        var folder = Path.Combine(path, "datapacks", "vertente");
        void Write(string name, string value) { var file = Path.Combine(folder, name); Directory.CreateDirectory(Path.GetDirectoryName(file)!); File.WriteAllText(file, value); }
        Write("pack.mcmeta", """{"pack":{"pack_format":15,"description":"Vertente • primeiro embarque"}}""");
        Write("data/vertente/advancements/entrada.json", """{"criteria":{"inicio":{"trigger":"minecraft:tick"}},"rewards":{"function":"vertente:embarcar"}}""");
        string at = FormattableString.Invariant($"{x + .5} {y} {z + .5}");
        Write("data/vertente/functions/embarcar.mcfunction",
        $"summon minecraft:boat {at} {{Type:\"oak\",Tags:[\"vertente_inicio\"]}}\n" +
        $"execute positioned {at} run ride @s mount @e[type=minecraft:boat,tag=vertente_inicio,limit=1,sort=nearest,distance=..2]\n" +
        $"execute positioned {at} run tag @e[type=minecraft:boat,tag=vertente_inicio,distance=..2] remove vertente_inicio\n");
    }
}
