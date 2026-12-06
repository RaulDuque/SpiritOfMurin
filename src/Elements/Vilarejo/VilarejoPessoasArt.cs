using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T15 — the Cais da Lanterna's three people (elements <c>tia_lumi</c>, <c>pescador_tome</c>, <c>mestre_brasa</c>), drawn as on
/// the approved board, about 38 px tall like the swordsman, each with the signature read at 1×: Lumi's yellow scarf and sash
/// (the scale hangs from her awning), Tomé's straw hat and the rod over the water, Brasa's bare arms, leather apron and
/// raised hammer (a dark silhouette against the forge at night). Feet at (x, y). Names and lines are data
/// (<c>assets/data/plains/plains_vilarejo.json</c> → people).
/// </summary>
public static class VilarejoPessoasArt
{
    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) =>
        c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), Mathf.Round(w), Mathf.Round(h)), col);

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

    /// <summary>Tia Lumi; <paramref name="balanca"/> = the little scale in her hand (the line-up).</summary>
    public static void Lumi(CanvasItem c, float x, float y, bool balanca)
    {
        Pessoa(c, x, y, new Roupa { Manto = new("#5a7a8a"), Sombra = new("#3e5a68"), Lenco = new("#e8c35a"), Faixa = new("#e8c35a"), Calca = new("#3a4048"), Cabelo = new("#2a221e") });
        if (balanca)
        {
            R(c, x + 8, y - 22, 1, 6, VilarejoArt.Ferro); R(c, x + 4, y - 16, 9, 1, VilarejoArt.FerroClaro);
            R(c, x + 3, y - 15, 4, 1, new Color("#c9a040")); R(c, x + 10, y - 15, 4, 1, new Color("#c9a040"));
        }
    }

    /// <summary>Pescador Tomé, seated or standing; the rod reaches <paramref name="ponta"/> (local px; null: no rod) with the
    /// line falling into the water (the node mirrors it on the east bank).</summary>
    public static void Tome(CanvasItem c, float x, float y, bool sentado, Vector2? ponta)
    {
        float lift = sentado ? 6 : 0;
        Pessoa(c, x, y - lift, new Roupa { Manto = new("#6a7a5a"), Sombra = new("#4a5a3e"), Chapeu = new("#c9b060"), Calca = new("#4a4030") });
        if (sentado) R(c, x - 4, y - 6, 10, 3, new Color("#4a4030"));
        if (ponta is not { } p) return;
        float sx = x + 8, sy = y - lift - 20;
        int steps = (int)Mathf.Max(Mathf.Abs(p.X - sx), Mathf.Abs(p.Y - sy));
        for (int i = 0; i <= steps; i++)
        {
            float k = steps == 0 ? 0 : (float)i / steps;
            R(c, sx + (p.X - sx) * k, sy + (p.Y - sy) * k - Mathf.Sin(k * Mathf.Pi) * 6, 1, 1, new Color("#8a6a3a"));
        }
        for (int i = 0; i < 22; i++) R(c, p.X, p.Y + i, 1, 1, new Color("#c9c4b0aa"));
        R(c, p.X - 1, p.Y + 22, 3, 2, new Color("#e8e2d0"));
    }

    /// <summary>Mestre Brasa; <paramref name="escuro"/> = the silhouette against the forge; <paramref name="martelo"/> = the hammer raised.</summary>
    public static void Brasa(CanvasItem c, float x, float y, bool escuro, bool martelo)
    {
        var o = new Roupa { Manto = new("#5a4a40"), Sombra = new("#3e322a"), Avental = new("#4a2e1e"), BracosNus = true, Pele = new("#b9805a"), Cabelo = new("#1a1410"), Calca = new("#2a221a") };
        if (escuro) { var d = VilarejoArt.Silhueta; o.Manto = o.Sombra = o.Pele = o.Calca = d; o.Avental = d; o.Cabelo = d; }
        Pessoa(c, x, y, o);
        var cabo = escuro ? VilarejoArt.Silhueta : VilarejoArt.MadeiraEscura;
        var cabeca = escuro ? VilarejoArt.Silhueta : VilarejoArt.Pedra;
        if (martelo) { R(c, x + 7, y - 34, 2, 12, cabo); R(c, x + 4, y - 38, 8, 5, cabeca); }
        else { R(c, x + 7, y - 20, 2, 10, cabo); R(c, x + 5, y - 12, 7, 4, cabeca); }
    }
}
