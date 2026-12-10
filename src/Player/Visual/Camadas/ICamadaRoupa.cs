using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>Where a clothing layer sits: over the tunic ("corpo": vest, armour, robe) or on the head ("cabeca": hat, helmet).</summary>
public enum DollSlot { Corpo, Cabeca }

/// <summary>
/// A drawing of a worn item in the "Código" style, one per item id (the item's <c>wear.art</c>). It is found by <see cref="CamadasRoupa"/>
/// without any wiring: a class that implements this interface and has a parameterless constructor is registered by its <see cref="Id"/>.
/// <para>
/// <b>Order of the layers</b> (bottom to top): body and skin, trousers and boots, the tunic, the "corpo" layer (with a rim over the tunic),
/// the apron, the sash, the head and the hair, the "cabeca" layer (with a rim), the realm's marks, then the 1 px outline of the whole
/// silhouette. The arms and the weapon are live and sit over or under this (<see cref="DollFigure"/>).
/// </para>
/// <para>
/// A layer paints into the cached body picture, so it costs nothing per frame; it is repainted only when the view, the step, the bob or the
/// look changes. Draw for <c>Front</c>, <c>Back</c> and <c>Side</c> facing right only (the engine mirrors). Use the anchors for the
/// positions, <see cref="Tone"/> for three tones per material and the <see cref="ItemPalette"/> for the item's colour or rarity.
/// </para>
/// </summary>
public interface ICamadaRoupa
{
    /// <summary>The item's art id (<c>wear.art</c>), such as <c>colete_pele</c>.</summary>
    string Id { get; }

    /// <summary>"corpo" or "cabeca".</summary>
    DollSlot Slot { get; }

    /// <summary>Paints the piece into <paramref name="b"/> (a clean buffer for this layer only: leave pixels you do not draw empty).</summary>
    void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal);

    /// <summary>The colour of the rim the engine draws where this layer meets what is under it (default: the item's darkest tone).</summary>
    uint Borda(in ItemPalette pal) => pal.Main.Dark;

    /// <summary>Changes the figure's colours before it is painted (the tunic's, the trousers', the sash's, bare arms…): clothes by data. Default: nothing changes.</summary>
    DollLook Vestir(in DollLook look, in ItemPalette pal) => look;

    /// <summary>For a "cabeca" layer: true when it covers the hair's topknot and ribbon (a cap), false when they stay visible.</summary>
    bool EscondeCoque => true;

    /// <summary>For a "corpo" layer: extra drawing on an arm's sleeve (a shoulder pad, a cuff) after the sleeve is drawn; <paramref name="far"/> is the arm behind the body. Default: nothing.</summary>
    void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far) { }
}
