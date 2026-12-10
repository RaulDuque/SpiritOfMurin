namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// The green tunic in the "Código" style (item <c>tunica_verde</c>, the base outfit; the Producer's decision of 2026-12-10: the starting
/// outfit follows the item, green and jade, and the AI reference counts only for the style): an ivory tunic with a jade crossed collar
/// and a jade hem, the deep-green sash with the gold buckle, and jade cuffs (the sleeves take the sash's colour).
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the colours: <see cref="Marfim"/>, <see cref="Jade"/>, <see cref="Faixa"/>, <see cref="Fivela"/>;</item>
/// <item>the crossed collar: <see cref="Gola"/> (the long lapel goes 1 px inward every 2 rows);</item>
/// <item>the hem: the last row of the tunic (<c>a.HemY</c>).</item>
/// </list>
/// </summary>
public sealed class TunicaVerdeCamada : ICamadaRoupa
{
    /// <summary>The tunic's ivory, the trim's jade, the sash's green and the buckle's gold.</summary>
    public static readonly uint Marfim = Tone.Rgb(0xF5EEDC), Jade = Tone.Rgb(0x2F7A53), Faixa = Tone.Rgb(0x2F7A53), Fivela = Tone.Rgb(0xF5CB5C);

    /// <inheritdoc />
    public string Id => "tunica_verde";

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Corpo;

    /// <inheritdoc />
    public uint Borda(in ItemPalette pal) => 0; // the trim is sewn into the cloth: no rim around it

    /// <inheritdoc />
    public DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        // VestStyle.Fur only asks the base for the buckle on the sash (this layer draws no vest)
        look with { Shirt = Marfim, Vest = 0, VestStyle = VestStyle.Fur, Sash = Faixa, Trim = RoupaPincel.Acento(pal, Fivela) };

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        var j = Tone.Of(Jade);
        Gola(b, a, j);
        Barra(b, a, j);
    }

    /// <summary>The collar: crossed in front, a band under the neck from behind, the front edge in profile.</summary>
    private static void Gola(PixelBuffer b, in DollBodyAnchors a, in Tone j)
    {
        int top = a.ShoulderY;
        switch (a.View)
        {
            case DollView.Front:
                for (int r = 0; r <= 8; r++) b.Set(2 - (r + 1) / 2, top + r, r < 2 ? j.Light : j.Base); // the long lapel, over the short one
                b.Set(-3, top, j.Base); b.Set(-3, top + 1, j.Base); b.Set(-2, top + 2, j.Shade);             // the short lapel
                break;
            case DollView.Back:
                b.Rect(-3, top, 6, 1, j.Base);
                b.Set(2, top, j.Shade);
                break;
            default:
                int x = a.TorsoLeft + a.TorsoWidth - 1;
                b.Rect(x, top, 1, a.WaistY - top, j.Base);
                b.Set(x, top, j.Light);
                break;
        }
    }

    /// <summary>The jade hem on the tunic's last row (shaded on its right third).</summary>
    private static void Barra(PixelBuffer b, in DollBodyAnchors a, in Tone j)
    {
        b.Rect(a.TorsoLeft, a.HemY, a.TorsoWidth, 1, j.Base);
        b.Rect(a.TorsoLeft + a.TorsoWidth * 2 / 3, a.HemY, a.TorsoWidth - a.TorsoWidth * 2 / 3, 1, j.Shade);
    }
}
