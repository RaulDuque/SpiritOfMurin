using Godot;

namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// The traveller's tunic in the "Código" style (item <c>tunica_viajante</c>): worn raw linen with no vest, a crossed collar in a 1 px
/// diagonal, the sash in worn jade tied in a knot (no buckle), a patch on the skirt, an uneven hem and rolled cuffs.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the colours: <see cref="Linho"/>, <see cref="Faixa"/>, <see cref="Remendo"/>;</item>
/// <item>the collar: <see cref="Gola"/>; the patch and the hem: <see cref="Saia"/>; the rolled cuff: <see cref="PintarBraco"/>.</item>
/// </list>
/// </summary>
public sealed class TunicaViajanteCamada : ICamadaRoupa
{
    /// <summary>The raw linen, the worn-jade sash and the patch's brown.</summary>
    public static readonly uint Linho = Tone.Rgb(0xB3AD97), Faixa = Tone.Rgb(0x4F7A64), Remendo = Tone.Rgb(0x6E5A40);

    /// <inheritdoc />
    public string Id => "tunica_viajante";

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Corpo;

    /// <inheritdoc />
    public uint Borda(in ItemPalette pal) => 0; // collar, patch and hem are part of the cloth

    /// <inheritdoc />
    public DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Linho, Vest = 0, VestStyle = VestStyle.None, Sash = Faixa, Trim = RoupaPincel.Acento(pal, Remendo) };

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        var l = Tone.Of(Linho);
        Gola(b, a, l);
        Saia(b, a, l, pal);
    }

    /// <summary>The crossed collar: a diagonal from the shoulder to the sash in front, a seam down the back, the front edge in profile.</summary>
    private static void Gola(PixelBuffer b, in DollBodyAnchors a, in Tone l)
    {
        int top = a.ShoulderY;
        switch (a.View)
        {
            case DollView.Front:
                for (int r = 0; r < a.WaistY - top; r++) b.Set(-4 + r / 2, top + r, l.Shade);
                break;
            case DollView.Back:
                b.Rect(a.CenterX - 1, top + 1, 1, a.WaistY - top - 1, l.Shade);
                break;
            default:
                b.Rect(a.TorsoLeft + a.TorsoWidth - 1, top, 1, 6, l.Shade);
                break;
        }
    }

    /// <summary>The patch on the skirt (front and profile) and the uneven hem.</summary>
    private static void Saia(PixelBuffer b, in DollBodyAnchors a, in Tone l, in ItemPalette pal)
    {
        int py = a.WaistY + 3;
        if (a.View != DollView.Back && py + 1 < a.HemY)
        {
            int px = a.View == DollView.Front ? 2 : a.TorsoLeft + 2;
            var r = Tone.Of(RoupaPincel.Acento(pal, Remendo));
            b.Rect(px, py, 2, 2, r.Base);
            b.Set(px + 1, py + 1, r.Shade);
        }
        for (int x = a.TorsoLeft; x < a.TorsoLeft + a.TorsoWidth; x++)
            b.Set(x, a.HemY, (x & 1) == 0 ? l.Shade : l.Dark);
    }

    /// <inheritdoc />
    public void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        if (look.BareArms) return;
        var l = Tone.Of(look.Shirt);
        p.Rect(hand.X - 1, hand.Y - 3, 4, 1, DollArms.Col(far ? l.Base : l.Light)); // the rolled linen over the cuff
    }
}
