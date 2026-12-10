namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// The fur cap in the "Código" style (item <c>gorro_pele</c>): a rounded brown-fur dome (5 rows, 6 to 14 wide) with a dark seam down
/// the middle and a pale tufted band over the brow, which covers the hair's top. The rarity (from "incomum") colours the band;
/// a lendário or celestial piece gets a 1 px gleam on the dome.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the colours: <see cref="Pelo"/>, <see cref="Costura"/>, <see cref="Faixa"/>;</item>
/// <item>the dome's widths in <see cref="Pintar"/> (<c>larg</c>); the band's tufts every 3 px.</item>
/// </list>
/// </summary>
public sealed class GorroPeleCamada : ICamadaRoupa
{
    /// <summary>The fur, the seam and the band.</summary>
    public static readonly uint Pelo = Tone.Rgb(0x7D6247), Costura = Tone.Rgb(0x2E2219), Faixa = Tone.Rgb(0xCDBD9E);

    private static readonly Tone Pele = new(Tone.Rgb(0xA08263), Pelo, Tone.Rgb(0x4F3D2C), Costura);
    private static readonly Tone Banda = new(Tone.Rgb(0xE8DCC2), Faixa, Tone.Rgb(0xA8977A), Tone.Of(Faixa).Dark);

    /// <inheritdoc />
    public string Id => "gorro_pele";

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Cabeca;

    /// <inheritdoc />
    public uint Borda(in ItemPalette pal) => Pele.Dark;

    /// <inheritdoc />
    public bool EscondeCoque => true;

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        bool side = a.View == DollView.Side;
        int cx = a.HeadCenterX, top = a.HeadTop;
        int shift = side ? -1 : 0; // in profile the dome sits 1 px toward the back of the head

        // the dome: 5 rows, light on the top rows, shade on the right end
        int[] larg = { 6, 10, 12, 14, 14 };
        for (int r = 0; r < larg.Length; r++)
        {
            int w = larg[r], x0 = cx - w / 2 + (r < 3 ? shift : 0), y = top - 3 + r;
            b.Rect(x0, y, w, 1, Pele.Base);
            if (r < 2) b.Rect(x0 + 1, y, w / 2, 1, Pele.Light);
            b.Set(x0 + w - 1, y, Pele.Shade);
        }

        // the seam: down the middle in front, a little off-centre behind, none in profile
        if (!side)
        {
            int sx = a.View == DollView.Front ? cx + 1 : cx;
            for (int y = top - 2; y <= top + 1; y++) b.Set(sx, y, Pele.Dark);
        }

        // the band: a tufted row and a shaded row, 14 wide; in profile it stops 1 px short of the face
        var banda = DollLooks.Tints(pal.Rarity) && pal.Tint != 0 ? Tone.Of(pal.Tint) : Banda;
        int bx = cx - 7, bw = side ? 13 : 14;
        b.Rect(bx, top + 2, bw, 1, banda.Base);
        for (int x = bx + 1; x < bx + bw; x += 3) b.Set(x, top + 2, banda.Light);
        b.Rect(bx, top + 3, bw, 1, banda.Shade);

        RoupaPincel.Brilhar(b, pal, cx - 2 + shift, top - 2);
    }
}
