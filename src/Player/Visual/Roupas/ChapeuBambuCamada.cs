namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// The bamboo hat in the "Código" style (item <c>chapeu_bambu</c>): its own shape, not Tomé's cone. A low flat crown (3 rows) in woven
/// bamboo, a dark-green cord and a narrow brim (16 px, 1 px past each side of the head; 3 px past the face in profile) that throws a
/// 1-row shadow on the hair. The rarity (from "incomum") colours the cord; a lendário or celestial piece gets a 1 px gleam on the crown.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the colours: <see cref="Bambu"/>, <see cref="Cordao"/>, <see cref="CordaoLuz"/>;</item>
/// <item>the shape: the crown's widths in <see cref="Pintar"/> (<c>larg</c>), the brim's width in <c>Aba</c>.</item>
/// </list>
/// </summary>
public sealed class ChapeuBambuCamada : ICamadaRoupa
{
    /// <summary>The bamboo straw, the cord and the cord's highlight (front only).</summary>
    public static readonly uint Bambu = Tone.Rgb(0x7F8757), Cordao = Tone.Rgb(0x1C4F35), CordaoLuz = Tone.Rgb(0x2F7A53);

    private static readonly Tone Palha = new(Tone.Rgb(0x98A06A), Bambu, Tone.Rgb(0x5C6340), Tone.Of(Bambu).Dark);

    /// <inheritdoc />
    public string Id => "chapeu_bambu";

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Cabeca;

    /// <inheritdoc />
    public uint Borda(in ItemPalette pal) => Palha.Dark;

    /// <inheritdoc />
    public bool EscondeCoque => true;

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        bool side = a.View == DollView.Side;
        int cx = a.HeadCenterX, top = a.HeadTop;
        int shift = side ? -1 : 0; // in profile the crown sits 1 px toward the back of the head

        // the crown: 3 low rows (8/10/10 wide), a weave pixel every 3, a light top
        int[] larg = { 8, 10, 10 };
        for (int r = 0; r < 3; r++)
        {
            int w = larg[r], x0 = cx - w / 2 + shift, y = top - 2 + r;
            b.Rect(x0, y, w, 1, r == 0 ? Palha.Light : Palha.Base);
            for (int x = x0 + (r % 3); x < x0 + w; x += 3) if (r > 0) b.Set(x, y, Palha.Shade);
        }

        // the cord
        uint cor = RoupaPincel.Acento(pal, Cordao);
        var corda = Tone.Of(cor);
        b.Rect(cx - 5 + shift, top + 1, 10, 1, cor);
        if (a.View == DollView.Front) b.Rect(cx - 3, top + 1, 2, 1, cor == Cordao ? CordaoLuz : corda.Light);

        // the brim: narrow, 16 wide; in profile it reaches 3 px past the face
        int ax = side ? cx - 7 : cx - 8;
        b.Rect(ax, top + 2, 16, 1, Palha.Base);
        b.Set(ax, top + 2, Palha.Shade); b.Set(ax + 15, top + 2, Palha.Shade);

        // the brim's shadow on the hair
        b.Rect(cx - 6 + shift, top + 3, 12, 1, Tone.Mix(Bambu, Tone.Rgb(0x0D0A10), 0.6f));

        RoupaPincel.Brilhar(b, pal, cx + 2 + shift, top - 2);
    }
}
