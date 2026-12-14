namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// Where the parts of the cached body are for one <see cref="DollSpec"/> (view, step, bob): the numbers a clothing layer needs to draw
/// itself on the tunic, the sash and the head. Pixel coordinates in the buffer BEFORE the mirror (the figure facing right in profile;
/// x grows to the figure's right as seen on screen, y grows down, (0, 0) is between the feet on the ground). The engine mirrors the whole
/// body afterwards, so a layer draws only Front, Back and Side (facing right).
/// </summary>
/// <param name="TorsoLeft">Left edge of the tunic.</param>
/// <param name="TorsoWidth">Width of the tunic (12 from the front and the back, 8 in profile).</param>
/// <param name="ShoulderY">Top row of the tunic (the shoulders), already moved by the bob.</param>
/// <param name="WaistY">Row of the sash (3 px tall).</param>
/// <param name="HemY">Last row of the tunic (over the top of the trousers).</param>
/// <param name="NeckY">Row of the neck's base (just above the shoulders).</param>
/// <param name="HeadTop">Top row of the head's matrix (the crown), moved by the bob.</param>
/// <param name="HeadLeft">Left edge of the 14-wide head matrix.</param>
/// <param name="HeadWidth">Width of the head matrix (14).</param>
/// <param name="HeadHeight">Height of the head matrix (13: crown to chin).</param>
public readonly record struct DollBodyAnchors(
    DollView View, int Frame, int TorsoLeft, int TorsoWidth, int ShoulderY, int WaistY, int HemY, int NeckY,
    int HeadTop, int HeadLeft, int HeadWidth, int HeadHeight)
{
    /// <summary>The anchors of <paramref name="s"/>.</summary>
    public static DollBodyAnchors For(in DollSpec s)
    {
        bool side = s.View == DollView.Side;
        int dy = -s.Bob;
        // B, 48 px from sole to topknot. Keep the world pivot at the feet.
        if (s.Look.Modelo == 1)
            return new DollBodyAnchors(s.View, s.Frame, side ? -4 : -6, side ? 8 : 12,
                -31 + dy, -19 + dy, -14 + dy, -33 + dy, -44 + dy, -5, 10, 11);
        return new DollBodyAnchors(s.View, s.Frame, side ? -4 : -6, side ? 8 : 12, -26 + dy, -16 + dy, -11, -28 + dy, -40 + dy, -7, 14, 13);
    }

    /// <summary>The middle column of the tunic (the sash's knot or the vest's opening).</summary>
    public int CenterX => TorsoLeft + TorsoWidth / 2;

    /// <summary>The middle column of the head.</summary>
    public int HeadCenterX => HeadLeft + HeadWidth / 2;
}

/// <summary>What an item gives a layer to colour itself with: its tint (the colour of its rarity; 0 = none), its rarity id (<c>comum</c>…<c>celestial</c>; empty = unknown) and its material id (<c>ferro</c>, <c>jade</c>…; empty = unknown).</summary>
public readonly record struct ItemPalette(uint Tint, string Rarity = "", string Material = "")
{
    /// <summary>The tint's tones, or the plain linen's when the item has none.</summary>
    public Tone Main => Tone.Of(Tint == 0 ? Tone.Rgb(0xD8D2C0) : Tint);

    /// <summary>True when the item has a rarity above "comum" (a layer may add a gleam).</summary>
    public bool Rare => !string.IsNullOrEmpty(Rarity) && Rarity != "comum"; // a default(ItemPalette) has a null rarity
}
