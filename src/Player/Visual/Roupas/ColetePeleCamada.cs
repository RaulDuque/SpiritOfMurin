namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// The wolf-leather vest in the "Código" style (item <c>colete_pele</c>): sleeveless grey-brown leather over a pale tunic, open in front with a
/// zigzag cord of thongs, a serrated collar of grey wolf fur that stands 1 px past the shoulders, flaps under the dark sash and its buckle.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the colours: <see cref="Couro"/>, <see cref="Pelo"/>, <see cref="Cordao"/>, <see cref="Camisa"/>, <see cref="Faixa"/>;</item>
/// <item>the fur collar: <see cref="Gola"/>; the cord: <see cref="Cordoes"/>; the panels and flaps: <see cref="RoupaPincel.Colete"/>.</item>
/// </list>
/// </summary>
public sealed class ColetePeleCamada : ICamadaRoupa
{
    /// <summary>The wolf leather, the grey fur, the thong cord, the tunic under it and the sash.</summary>
    public static readonly uint Couro = Tone.Rgb(0x5F4C3D), Pelo = Tone.Rgb(0x8A857B), Cordao = Tone.Rgb(0xC9B48A),
        Camisa = Tone.Rgb(0xC9BFA5), Faixa = Tone.Rgb(0x3B2F26);

    /// <inheritdoc />
    public string Id => "colete_pele";

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Corpo;

    /// <inheritdoc />
    public uint Borda(in ItemPalette pal) => Tone.Of(Couro).Dark;

    /// <inheritdoc />
    public DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        // VestStyle.Fur asks the base for the buckle on the sash; the vest itself is this layer
        look with { Shirt = Camisa, Vest = Couro, VestStyle = VestStyle.Fur, Sash = Faixa, Trim = RoupaPincel.Acento(pal, Cordao), Accent = Pelo };

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        RoupaPincel.Colete(b, a, Tone.Of(Couro), abas: true);
        Gola(b, a);
        Cordoes(b, a, RoupaPincel.Acento(pal, Cordao));
        if (a.View != DollView.Back) RoupaPincel.Brilhar(b, pal, a.View == DollView.Side ? 2 : -5, a.ShoulderY + 2);
    }

    /// <summary>The fur collar: two rows with the tips alternating light (the serration), 1 px past the neck behind in profile.</summary>
    private static void Gola(PixelBuffer b, in DollBodyAnchors a)
    {
        var f = Tone.Of(Pelo);
        int top = a.ShoulderY;
        bool side = a.View == DollView.Side;
        int fx = side ? a.TorsoLeft - 1 : a.TorsoLeft, fw = side ? a.TorsoWidth + 1 : a.TorsoWidth;
        b.Rect(fx, top - 1, fw, 2, f.Base);
        b.Rect(fx, top, fw, 1, f.Shade);
        for (int i = 0; i < fw; i += 2) b.Set(fx + i, top - 2, f.Light);
        for (int i = 1; i < fw; i += 2) b.Set(fx + i, top - 1, f.Light);
        if (a.View == DollView.Front) b.Rect(-2, top - 2, 4, 3, 0); // the neck stays open
    }

    /// <summary>The cord of thongs: a zigzag across the opening in front, two knots on the front edge in profile.</summary>
    private static void Cordoes(PixelBuffer b, in DollBodyAnchors a, uint c)
    {
        int top = a.ShoulderY;
        if (a.View == DollView.Front)
        {
            b.Rect(-1, top + 3, 2, 1, c); b.Set(-2, top + 4, c); b.Set(1, top + 4, c);
            b.Rect(-1, top + 5, 2, 1, c); b.Set(-2, top + 6, c); b.Set(1, top + 6, c);
        }
        else if (a.View == DollView.Side)
        {
            int x = a.TorsoLeft + a.TorsoWidth - 1;
            b.Set(x, top + 3, c); b.Set(x, top + 6, c);
        }
    }
}
