using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// A hunted animal lying on the ground. Each part (meat, hide) is taken once with E and a blade in hand;
/// the world state remembers what was taken. The node disappears when nothing is left.
/// </summary>
public partial class Carcass : Node2D
{
    /// <summary>Id of the animal it was (world state key).</summary>
    public string CreatureId { get; set; } = "";

    /// <summary>True for a boar (drawn bigger and darker), false for a rabbit.</summary>
    public bool IsBoar { get; set; }

    private string? _kind;
    /// <summary>The animal it was ("rabbit", "boar", "pheasant"; T08a): what its parts give and how it is drawn.</summary>
    public string Kind { get => _kind ?? (IsBoar ? "boar" : "rabbit"); set => _kind = value; }

    /// <summary>T08a: true for the rare Faisão Cauda-de-Fogo (its feathers are the rare ones).</summary>
    public bool Rare { get; set; }

    /// <summary>T08f: a drawing variant (the wolf's coat: 0 black, 1 grey).</summary>
    public int Variant { get; set; }

    /// <summary>Item ids the carcass yields, in the order they are taken.</summary>
    public List<string> Parts { get; set; } = new();

    private static readonly Color Outline = new("#16140f"), Fur = new("#8a7a5e"), FurLight = new("#b8a98a"), BoarFur = new("#4a3a2c"),
        BoarDark = new("#2c2219"), Tusk = new("#e6dcc0"), Blood = new("#7a3a32");

    private void R(float x, float y, float w, float h, Color c) => DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), c);

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Kind == "viper") // T08b: limp on the ground, the same drawing as the live one
        {
            R(-8, -1, 16, 2, new Color(Blood, 0.4f));
            Elements.ViboraArt.Draw(this, new Elements.ViboraPose { Fase = Elements.ViboraFase.Morta, Lado = 1, Jade = Rare, Curva = ViperSettings.Current.Curve.ToCurva() });
            return;
        }
        if (Kind == "turtle") // T08b: on its back
        {
            Elements.TartarugaArt.Draw(this, new Elements.TartarugaPose { Fase = Elements.TartarugaFase.Morta, Lado = 1, MusgoAntigo = Rare, Casco = TurtleSettings.Current.Shell.ToCasco() });
            return;
        }
        if (Kind == "fox") // T08d: on its side, the tail out
        {
            R(-8, -1, 16, 2, new Color(Blood, 0.45f));
            Elements.RaposaArt.Draw(this, new Elements.RaposaPose { Fase = Elements.RaposaFase.Morta, Lado = 1, Prateada = Rare, Forma = FoxSettings.Current.Shape.ToForma() });
            return;
        }
        if (Kind == "hawk") // T08g: on the ground, wings spread flat
        {
            R(-8, -1, 16, 2, new Color(Blood, 0.4f));
            Elements.FalcaoArt.Ave(this, new Elements.FalcaoPose { Fase = Elements.FalcaoFase.Morto, Lado = 1, AsasDeNuvem = Rare, Forma = HawkSettings.Current.Shape.ToForma() });
            return;
        }
        if (Kind is "wolf" or "wolf_alpha" or "wolf_pup") // T08f: on its side, the tail out (the pup: pedido 2026-12-02)
        {
            R(Kind == "wolf_pup" ? -6 : -10, -1, Kind == "wolf_pup" ? 12 : 20, 2, new Color(Blood, 0.45f));
            Elements.LoboArt.Draw(this, new Elements.LoboPose { Papel = Kind == "wolf_alpha" ? Elements.LoboPapel.Alfa : Kind == "wolf_pup" ? Elements.LoboPapel.Filhote : Elements.LoboPapel.Comum, Pelagem = Variant == 1 ? Elements.LoboPelagem.Cinza : Elements.LoboPelagem.Negro, Fase = Elements.LoboFase.Morto, Lado = 1, Carmesim = Rare, Forma = WolfSettings.Current.Shape.ToForma() });
            return;
        }
        if (Kind is "deer" or "deer_fawn" or "deer_stag") // T08e: on its side, the legs out (the stag with its antlers)
        {
            R(-10, -1, 20, 2, new Color(Blood, 0.45f));
            var papel = Kind == "deer_stag" ? Elements.CervoPapel.Macho : Kind == "deer_fawn" ? Elements.CervoPapel.Filhote : Elements.CervoPapel.Femea;
            Elements.CervoArt.Draw(this, new Elements.CervoPose { Papel = papel, Fase = Elements.CervoFase.Morto, Lado = 1, Cristal = Rare && Parts.Contains("crystal"), Brilho = 0.2f, Forma = DeerSettings.Current.Shape.ToForma() });
            return;
        }
        if (Kind == "grasshopper") // T08c: on its back, legs up
        {
            Elements.GafanhotoArt.Draw(this, new Elements.GafanhotoPose { Fase = Elements.GafanhotoFase.Morto, Lado = 1, Forma = GrasshopperSettings.Current.Shape.ToForma() });
            return;
        }
        if (Kind == "mantis") // T08c: lying on its side
        {
            Elements.LouvaDeusArt.Draw(this, new Elements.LouvaPose { Fase = Elements.LouvaFase.Morto, Lado = 1, Forma = GrasshopperSettings.Current.MantisShape.ToForma() });
            return;
        }
        if (Kind == "pheasant")
        {
            // a pheasant on its side, wings loose, a few feathers around (T08a)
            R(-6, -1, 12, 2, new Color(Blood, 0.45f));
            var tail = Rare ? Elements.FaisaoArt.FogoCauda : Elements.FaisaoArt.Cauda;
            R(-12, -5, 22, 6, Outline); R(-5, -4, 10, 4, Elements.FaisaoArt.Corpo); R(-11, -3, 7, 2, tail); R(5, -3, 3, 2, Elements.FaisaoArt.Cabeca_);
            R(-2, -5, 5, 1, Elements.FaisaoArt.Dorso); R(7, 0, 2, 1, tail); R(-9, 1, 2, 1, Elements.FaisaoArt.CorpoLuz);
            return;
        }
        R(-10, -1, 20, 3, new Color(Blood, 0.55f));
        if (IsBoar && Rare) // T08i: the Casca-de-Ferro, its plates still on the back
        {
            R(-16, -10, 32, 11, Outline); R(-15, -9, 30, 9, Elements.JavaliArt.FerroFur); R(-15, -4, 30, 4, Elements.JavaliArt.FerroDark);
            for (int i = 0; i < 4; i++) { R(-12 + i * 6, -10, 4, 2, Elements.JavaliArt.FerroPlaca); R(-12 + i * 6, -10, 4, 1, Elements.JavaliArt.FerroBrilho); }
            R(14, -7, 4, 2, Elements.JavaliArt.FerroPresa);
            return;
        }
        if (!IsBoar && Rare) // T08i: the Coelho Lunar, still faintly silver
        {
            R(-7, -5, 14, 6, Outline); R(-6, -4, 12, 4, Elements.CoelhoArt.LunarFur); R(-6, -2, 12, 2, Elements.CoelhoArt.LunarFurLight); R(5, -6, 2, 3, Elements.CoelhoArt.LunarFur);
            return;
        }
        if (IsBoar)
        {
            R(-14, -9, 28, 10, Outline); R(-13, -8, 26, 8, BoarFur); R(-13, -3, 26, 3, BoarDark); R(12, -6, 3, 2, Tusk);
            R(-8, 0, 3, 2, BoarDark); R(4, 0, 3, 2, BoarDark);
        }
        else
        {
            R(-7, -5, 14, 6, Outline); R(-6, -4, 12, 4, Fur); R(-6, -2, 12, 2, FurLight); R(5, -6, 2, 3, Fur); R(-7, -3, 2, 2, FurLight);
        }
    }
}
