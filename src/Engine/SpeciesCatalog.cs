namespace Vertente;

public static class SpeciesCatalog
{
    public static Species Vanilla(string family)
    {
        if (!Palette.Families.Contains(family)) family = "oak";
        var s = new Species { Name = family, Family = family, Trunk = family + "_log", Branch = family + "_log", Root = family + "_wood", Leaves = family + "_leaves", Min = 4, Max = 7, Lean = 0, Branches = 0, Roots = 0, Crown = 5, Height = 4, Density = 98, Jitter = 10 };
        switch (family)
        {
            case "spruce": s.Min = 7; s.Max = 12; s.Shape = CrownShape.Cone; s.Height = 8; s.Crown = 6; break;
            case "birch": s.Min = 6; s.Max = 9; s.Shape = CrownShape.Colunar; break;
            case "jungle": s.Min = 11; s.Max = 21; s.Width = 2; s.Branches = 4; s.Crown = 9; s.Height = 7; break;
            case "dark_oak": s.Width = 2; s.Min = 6; s.Max = 9; s.Crown = 8; s.Branches = 3; break;
            case "cherry": case "acacia": s.Shape = CrownShape.Achatada; s.Min = 6; s.Max = 9; s.Crown = 9; s.Branches = 3; s.Lean = 25; break;
            case "mangrove": s.Roots = 6; s.Min = 7; s.Max = 11; s.Crown = 7; s.Branches = 4; break;
        }
        return s;
    }
    public static Species[] Presets() => [
    new(),
 new(){Name="Pinheiro",Min=14,Max=23,Trunk="spruce_log",Branch="spruce_log",Root="spruce_wood",Leaves="spruce_leaves",Shape=CrownShape.Cone,Height=14,Crown=9,Branches=10,Forks=0,Lean=4},
 new(){Name="Abeto",Min=18,Max=30,Shape=CrownShape.Cone,Trunk="spruce_log",Branch="spruce_log",Root="spruce_wood",Leaves="spruce_leaves:5,oak_leaves:1",Height=21,Crown=7,Branches=14,Length=2,Lean=2},
 new(){Name="Bétula",Trunk="birch_log",Branch="birch_log",Root="birch_wood",Leaves="birch_leaves",Shape=CrownShape.Colunar,Crown=5,Height=8,Branches=3,Length=2},
 new(){Name="Salgueiro",Shape=CrownShape.Pendente,Crown=12,Height=8,Width=2,Roots=6,Leaves="oak_leaves:4,azalea_leaves:1"},
 new(){Name="Arbusto",Min=1,Max=2,Crown=5,Height=3,Branches=0,Roots=0,Leaves="azalea_leaves:4,flowering_azalea_leaves:1"},
 new(){Name="Árvore morta",Dead=100,Trunk="stripped_oak_log",Branch="oak_wood",Branches=6}];
}

