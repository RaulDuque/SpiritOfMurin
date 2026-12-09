using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

/// <summary>Corpo e roupa compartilhados pelos moradores do Cais.</summary>
public static class VilarejoPessoasArt
{
    /// <summary>The colours of one person.</summary>
    public sealed class Roupa
    {
        /// <summary>Robe.</summary>
        public Color Manto; /** <summary>Robe's shade.</summary> */ public Color Sombra = new(0, 0, 0, 0.25f);
        /// <summary>Skin.</summary>
        public Color Pele = new("#d0a07a"); /** <summary>Trousers.</summary> */ public Color Calca = new("#3a3a30");
        /// <summary>Apron (none when null).</summary>
        public Color? Avental; /** <summary>Sash.</summary> */ public Color? Faixa;
        /// <summary>Hair.</summary>
        public Color? Cabelo; /** <summary>Scarf.</summary> */ public Color? Lenco; /** <summary>Straw hat.</summary> */ public Color? Chapeu;
        /// <summary>Bare arms.</summary>
        public bool BracosNus;
    }

    /// <summary>A villager's body.</summary>
    public static void Pessoa(CanvasItem c, float x, float y, Roupa o)
    {
        var Contorno = VilarejoArt.Contorno;
        R(c, x - 6, y - 1, 12, 2, new Color(0, 0, 0, 0.27f));
        R(c, x - 4, y - 10, 3, 9, o.Calca); R(c, x + 1, y - 10, 3, 9, o.Calca);
        R(c, x - 7, y - 27, 14, 18, Contorno); R(c, x - 6, y - 26, 12, 16, o.Manto); R(c, x + 3, y - 26, 3, 16, o.Sombra);
        if (o.Avental is { } ap) { R(c, x - 5, y - 22, 10, 13, ap); R(c, x - 5, y - 22, 10, 1, new Color("#2a1a10")); }
        if (o.Faixa is { } fx) R(c, x - 6, y - 17, 12, 2, fx);
        var seam = o.Manto.Lerp(o.Pele, 0.2f);
        if (!(o.Manto == VilarejoArt.Silhueta))
        {
            R(c, x - 4, y - 25, 5, 1, seam);
            R(c, x + 4, y - 22, 1, 10, o.Sombra);
            R(c, x - 4, y - 13, 6, 1, seam);
        }
        if (o.BracosNus) { R(c, x - 9, y - 25, 3, 11, o.Pele); R(c, x + 6, y - 25, 3, 11, o.Pele); }
        else { R(c, x - 9, y - 25, 3, 11, o.Manto); R(c, x + 6, y - 25, 3, 11, o.Manto); R(c, x - 9, y - 15, 3, 2, o.Pele); R(c, x + 6, y - 15, 3, 2, o.Pele); }
        R(c, x - 5, y - 37, 10, 10, Contorno); R(c, x - 4, y - 36, 8, 8, o.Pele); R(c, x - 2, y - 33, 1, 1, Contorno); R(c, x + 1, y - 33, 1, 1, Contorno);
        if (o.Cabelo is { } h) R(c, x - 5, y - 38, 10, 3, h);
        if (o.Lenco is { } s) { R(c, x - 6, y - 39, 12, 5, s); R(c, x + 4, y - 35, 4, 3, s); R(c, x - 6, y - 39, 12, 1, new Color("#fff2b8")); }
        if (o.Chapeu is { } hat)
        {
            R(c, x - 11, y - 38, 22, 3, Contorno); R(c, x - 10, y - 38, 20, 2, hat); R(c, x - 5, y - 42, 10, 5, Contorno); R(c, x - 4, y - 41, 8, 4, hat);
            R(c, x - 10, y - 37, 20, 1, new Color("#7a6a3a"));
        }
    }

}
