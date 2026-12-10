using Godot;

namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// The Casca-de-Ferro vest in the "Código" style (item <c>colete_casca_ferro</c>, the only worn piece of a rare material, so the only one
/// with a rarity): the boar's leather cut in iron-grey plates, open in front, the widest silhouette (shoulder pads 2 px past each
/// shoulder, with the boar's needle bristles), pale rivets on the plates' ends and a dark sash with a buckle. The rarity (from "incomum")
/// colours the rivets and the buckle; a lendário or celestial piece gets a 1 px gleam on the shoulder pad.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the colours: <see cref="Placa"/>, <see cref="Rebite"/>, <see cref="Cerda"/>, <see cref="Camisa"/>, <see cref="Faixa"/>;</item>
/// <item>the plates' seams: every 3 rows in <see cref="Placas"/>; the shoulder pads: <see cref="Ombreiras"/> (body) and <see cref="PintarBraco"/> (the live arm).</item>
/// </list>
/// </summary>
public sealed class ColeteCascaFerroCamada : ICamadaRoupa
{
    /// <summary>The plate, the rivets, the bristles' tips, the tunic under it and the sash.</summary>
    public static readonly uint Placa = Tone.Rgb(0x5B5852), Rebite = Tone.Rgb(0xD8D2C2), Cerda = Tone.Rgb(0xA9A395),
        Camisa = Tone.Rgb(0x8A846F), Faixa = Tone.Rgb(0x24221F);

    /// <inheritdoc />
    public string Id => "colete_casca_ferro";

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Corpo;

    /// <inheritdoc />
    public uint Borda(in ItemPalette pal) => Tone.Of(Placa).Dark;

    /// <inheritdoc />
    public DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        // VestStyle.Fur (not Plates) asks the base only for the sash's buckle: the shoulder pads are this layer's (PintarBraco), not the base's
        look with { Shirt = Camisa, Vest = Placa, VestStyle = VestStyle.Fur, Sash = Faixa, Trim = RoupaPincel.Acento(pal, Rebite), Accent = Cerda };

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        var v = Tone.Of(Placa);
        uint rivet = RoupaPincel.Acento(pal, Rebite);
        RoupaPincel.Colete(b, a, v, abas: true);
        Placas(b, a, v, rivet);
        Ombreiras(b, a, v);
        if (a.View != DollView.Back) RoupaPincel.Brilhar(b, pal, a.View == DollView.Side ? -1 : -7, a.ShoulderY);
    }

    /// <summary>The seams every 3 rows across the plates and a rivet at each plate's ends.</summary>
    private static void Placas(PixelBuffer b, in DollBodyAnchors a, in Tone v, uint rivet)
    {
        int top = a.ShoulderY, bot = a.WaistY, px = a.TorsoLeft, pw = a.TorsoWidth;
        bool front = a.View == DollView.Front;
        for (int ry = top + 3; ry < bot; ry += 3)
        {
            if (front) { b.Rect(-6, ry, 4, 1, v.Dark); b.Rect(2, ry, 4, 1, v.Dark); }
            else b.Rect(px, ry, pw, 1, v.Dark);
        }
        for (int ry = top + 1; ry < bot; ry += 3)
        {
            if (front) { b.Set(-5, ry, rivet); b.Set(-3, ry, rivet); b.Set(2, ry, rivet); b.Set(4, ry, rivet); }
            else { b.Set(px + 1, ry, rivet); b.Set(px + pw - 2, ry, rivet); }
        }
    }

    /// <summary>The shoulder pads on the body: 3×3 past each shoulder (front and back), one 4×3 over the front arm in profile, with bristles on top.</summary>
    private static void Ombreiras(PixelBuffer b, in DollBodyAnchors a, in Tone v)
    {
        var c = Tone.Of(Cerda);
        int top = a.ShoulderY;
        if (a.View == DollView.Side)
        {
            RoupaPincel.Bloco(b, -2, top, 4, 3, v);
            b.Set(-1, top - 1, c.Base); b.Set(1, top - 1, c.Light);
            return;
        }
        RoupaPincel.Bloco(b, -8, top, 3, 3, v); RoupaPincel.Bloco(b, 5, top, 3, 3, v);
        b.Set(-8, top - 1, c.Base); b.Set(-6, top - 1, c.Light); b.Set(5, top - 1, c.Light); b.Set(7, top - 1, c.Base);
    }

    /// <inheritdoc />
    public void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var v = Tone.Of(Placa);
        uint baseC = far ? Tone.Mix(v.Base, v.Dark, 0.3f) : v.Base;
        p.Rect(shoulder.X - 2, shoulder.Y - 1, 4, 3, DollArms.Col(baseC));
        p.Rect(shoulder.X - 2, shoulder.Y - 1, 4, 1, DollArms.Col(far ? v.Base : v.Light));
        p.Rect(shoulder.X - 2, shoulder.Y + 1, 4, 1, DollArms.Col(v.Shade));
        p.Rect(shoulder.X - 1, shoulder.Y, 1, 1, DollArms.Col(look.Trim)); // a rivet (the rarity's colour from "incomum", like the buckle)
    }
}
