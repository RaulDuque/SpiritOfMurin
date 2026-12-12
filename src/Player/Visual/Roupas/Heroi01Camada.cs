using Godot;

namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// The swordsman's black coat in the "Código" style: model 01 of the character board (the creator's choice, 2026-12-12), drawn entirely in code.
/// A stand collar, a placket with two frog knots, a short skirt with a slit, and bronze on every border; the dark leather belt with the buckle is the base's
/// (<see cref="DollBody"/>'s sash), the bronze pads and bracers on the arms are live (<see cref="PintarBraco"/>), the bronze boot cuffs are the look's <c>Edge</c>.
/// It is the base outfit (<c>tunica_verde</c>, or none) in this style: <see cref="DollLooks.ForPlayer"/> uses <see cref="Instance"/> for it. It is not in the
/// registry (no public constructor), so no item can take its id by accident.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the colours: <see cref="Negro"/> (the cloth), <see cref="Bronze"/> (every border), <see cref="Faixa"/> (the belt, which is also the sleeves' cuff);</item>
/// <item>the collar: <see cref="Gola"/>; the placket and its knots: <see cref="Frente"/>; the back's seam and emblem: <see cref="Costas"/>; the skirt and its hem: <see cref="Saia"/>;</item>
/// <item>the pads and bracers: <see cref="PintarBraco"/>.</item>
/// </list>
/// <b>The three-quarter turn</b> drops the tunic's columns x = −4 and x = 3 (<c>DollBody.Turn</c>): nothing unique is painted on them (the collar is on −3 and 2, the
/// placket on 0, the back's seam on −1), so every bronze detail survives the compression and the borders that run across (hem, collar band) stay whole.
/// </summary>
public sealed class Heroi01Camada : ICamadaRoupa
{
    /// <summary>The coat's black (a little blue, so it does not sink into the outline), the bronze of its borders and the dark leather of the belt.</summary>
    public static readonly uint Negro = Tone.Rgb(0x34323C), Bronze = Tone.Rgb(0xB9833E), Faixa = Tone.Rgb(0x4A3426);

    /// <summary>The one instance (the registry does not hold it: the base robe asks for it directly).</summary>
    public static readonly Heroi01Camada Instance = new();

    private Heroi01Camada() { }

    /// <inheritdoc />
    public string Id => "_heroi01";

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Corpo;

    /// <inheritdoc />
    public uint Borda(in ItemPalette pal) => 0; // the trim is sewn into the cloth: no rim around it

    /// <inheritdoc />
    public DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        // VestStyle.Fur only asks the base for the buckle on the belt (this layer draws no vest); Trim is the buckle's colour (the realm recolours it)
        look with { Shirt = Negro, Vest = 0, VestStyle = VestStyle.Fur, Sash = Faixa, Trim = RoupaPincel.Acento(pal, Bronze) };

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        var br = Tone.Of(RoupaPincel.Acento(pal, Bronze));
        Gola(b, a, br);
        switch (a.View)
        {
            case DollView.Front: Frente(b, a, br); break;
            case DollView.Back: Costas(b, a, br); break;
            default: Perfil(b, a, br); break;
        }
        Saia(b, a, br);
        RoupaPincel.Brilhar(b, pal, a.View == DollView.Back ? 0 : -3, a.ShoulderY + 3);
    }

    /// <summary>The stand collar: a post of bronze on each side of the neck (columns −3 and 2), the dark inside of the collar under the left one.</summary>
    private static void Gola(PixelBuffer b, in DollBodyAnchors a, in Tone br)
    {
        int top = a.ShoulderY;
        b.Rect(-3, top - 2, 1, 3, br.Base); b.Set(-3, top - 2, br.Light);
        b.Rect(2, top - 2, 1, 3, br.Base); b.Set(2, top - 2, br.Light); b.Set(2, top, br.Shade);
        if (a.View == DollView.Back) b.Rect(-2, top, 4, 1, br.Base);        // the band across the back of the neck
        else if (a.View == DollView.Side) { b.Rect(-3, top - 2, 6, 1, br.Base); b.Set(2, top - 2, br.Shade); }
    }

    /// <summary>From the front: the placket (column 0, under the neck's V) with two frog knots on it.</summary>
    private static void Frente(PixelBuffer b, in DollBodyAnchors a, in Tone br)
    {
        int top = a.ShoulderY;
        b.Rect(0, top + 2, 1, a.WaistY - top - 2, br.Base);
        for (int y = top + 4; y < a.WaistY - 1; y += 3) { b.Set(-1, y, br.Base); b.Set(1, y, br.Shade); }
        b.Set(0, top + 2, br.Light);
    }

    /// <summary>From the back: the seam (column −1) and a small bronze cross between the shoulder blades.</summary>
    private static void Costas(PixelBuffer b, in DollBodyAnchors a, in Tone br)
    {
        int top = a.ShoulderY;
        b.Rect(-1, top + 2, 1, a.WaistY - top - 2, br.Shade);
        b.Set(-1, top + 4, br.Light); b.Set(-2, top + 5, br.Base); b.Set(-1, top + 5, br.Base); b.Set(0, top + 5, br.Base); b.Set(-1, top + 6, br.Base);
    }

    /// <summary>In profile: the front edge of the coat in bronze, and a frog knot on it.</summary>
    private static void Perfil(PixelBuffer b, in DollBodyAnchors a, in Tone br)
    {
        int x = a.TorsoLeft + a.TorsoWidth - 1, top = a.ShoulderY;
        b.Rect(x, top, 1, a.WaistY - top, br.Base);
        b.Set(x, top, br.Light);
        b.Set(x - 1, top + 4, br.Base); b.Set(x - 1, top + 7, br.Base);
    }

    /// <summary>The coat's skirt: two rows under the tunic (over the legs' tops) with a slit and the bronze hem on the last one.</summary>
    private static void Saia(PixelBuffer b, in DollBodyAnchors a, in Tone br)
    {
        var cloth = Tone.Of(Negro);
        bool side = a.View == DollView.Side;
        int y = a.HemY + 1, x0 = a.TorsoLeft, w = a.TorsoWidth;
        b.Rect(x0, y, w, 1, cloth.Shade);
        b.Rect(x0, y + 1, w, 1, br.Base);
        b.Rect(x0 + w - 1, y + 1, 1, 1, br.Shade);
        if (!side) { b.Set(a.View == DollView.Back ? -1 : 0, y, 0); b.Set(a.View == DollView.Back ? -1 : 0, y + 1, 0); } // the slit
    }

    /// <inheritdoc />
    public void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var br = Tone.Of(RoupaPincel.Acento(look.BodyPal, Bronze));
        uint baseC = far ? Tone.Mix(br.Base, br.Dark, 0.3f) : br.Base, lightC = far ? Tone.Mix(br.Light, br.Dark, 0.3f) : br.Light;
        // the shoulder pad: a bronze cap on the shoulder, lit on top
        p.Rect(shoulder.X - 2, shoulder.Y - 1, 4, 2, DollArms.Col(baseC));
        p.Rect(shoulder.X - 2, shoulder.Y - 1, 4, 1, DollArms.Col(lightC));
        // the bracer: two rows of bronze on the forearm, just above the leather cuff
        p.Rect(hand.X - 1, hand.Y - 4, 4, 2, DollArms.Col(baseC));
        p.Rect(hand.X - 1, hand.Y - 4, 4, 1, DollArms.Col(lightC));
    }
}
