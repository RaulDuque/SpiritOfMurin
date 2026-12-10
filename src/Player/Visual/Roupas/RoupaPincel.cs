namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// What the clothing layers of <c>src/Player/Visual/Roupas/</c> share: the shaded block (three tones, light from the top left), the colour a
/// piece's detail takes from its rarity and the 1 px gleam of the highest rarities (plan rule 4.3: the silhouette says what the piece is,
/// the detail says how rare it is).
/// </summary>
internal static class RoupaPincel
{
    /// <summary>The gleam's colour (the same warm white as the base's generic pieces).</summary>
    public static readonly uint Brilho = Tone.Rgb(0xFFF8D8);

    /// <summary>A block in three tones: base, a light top row and left column, a shaded bottom row and right column, the dark corner.</summary>
    public static void Bloco(PixelBuffer b, int x, int y, int w, int h, in Tone t)
    {
        b.Rect(x, y, w, h, t.Base);
        if (w >= 3) b.Rect(x + w - 1, y, 1, h, t.Shade);
        if (w >= 6) b.Rect(x, y, 1, h, t.Light);
        if (h >= 4) b.Rect(x, y, w, 1, t.Light);
        if (h >= 3) b.Rect(x, y + h - 1, w, 1, t.Shade);
        if (h >= 3 && w >= 3) b.Set(x + w - 1, y + h - 1, t.Dark);
    }

    /// <summary>
    /// A sleeveless vest over the tunic, from the shoulders to the sash: open in front (two 4 px panels, the tunic showing between them),
    /// whole from behind (with a seam down the middle), one 8 px panel in profile. With <paramref name="abas"/> two rows of flaps hang under
    /// the sash (the sash itself is drawn by the base over the vest: it is belted).
    /// </summary>
    public static void Colete(PixelBuffer b, in DollBodyAnchors a, in Tone v, bool abas)
    {
        int top = a.ShoulderY, h = a.WaistY - top + 1;
        int fy = a.WaistY + 3, fh = System.Math.Min(2, a.HemY - fy);
        switch (a.View)
        {
            case DollView.Front:
                Bloco(b, -6, top, 4, h, v); Bloco(b, 2, top, 4, h, v);
                b.Set(-6, top, 0); b.Set(5, top, 0);
                if (abas && fh > 0) { b.Rect(-6, fy, 4, fh, v.Shade); b.Rect(2, fy, 4, fh, v.Shade); b.Rect(-6, fy, 1, fh, v.Base); b.Rect(2, fy, 1, fh, v.Base); }
                break;
            case DollView.Back:
                Bloco(b, -6, top, 12, h, v);
                b.Set(-6, top, 0); b.Set(5, top, 0);
                b.Rect(a.CenterX - 1, top + 2, 1, h - 3, v.Shade);
                if (abas && fh > 0) { b.Rect(-6, fy, 12, fh, v.Shade); b.Rect(a.CenterX - 1, fy, 1, fh, v.Dark); }
                break;
            default:
                Bloco(b, a.TorsoLeft, top, a.TorsoWidth, h, v);
                if (abas && fh > 0) b.Rect(a.TorsoLeft, fy, a.TorsoWidth, fh, v.Shade);
                break;
        }
    }

    /// <summary>The detail's colour (trim, buckle, rivets, cord, brim): the rarity's colour from "incomum" up, else <paramref name="proprio"/>.</summary>
    public static uint Acento(in ItemPalette pal, uint proprio) => DollLooks.Tints(pal.Rarity) && pal.Tint != 0 ? pal.Tint : proprio;

    /// <summary>One pixel of gleam at (<paramref name="x"/>, <paramref name="y"/>) for a lendário or celestial piece (it stays in the cached picture).</summary>
    public static void Brilhar(PixelBuffer b, in ItemPalette pal, int x, int y)
    {
        if (DollLooks.Gleams(pal.Rarity)) b.Set(x, y, Brilho);
    }
}
