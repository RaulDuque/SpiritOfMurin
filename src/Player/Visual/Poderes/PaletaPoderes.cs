using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>Three tones of one power family (shade, mid, light), as Godot colours and as <c>0xAARRGGBB</c> for the cached pictures.</summary>
public readonly record struct FamiliaPoder(Color Sombra, Color Meio, Color Luz)
{
    /// <summary>The family from three 0xRRGGBB values.</summary>
    public static FamiliaPoder Hex(int sombra, int meio, int luz) => new(Cor(sombra), Cor(meio), Cor(luz));

    private static Color Cor(int rgb) => new(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

    /// <summary>The colour as <c>0xAARRGGBB</c> (opaque).</summary>
    public static uint U(Color c) => 0xFF000000u | (uint)Mathf.RoundToInt(c.R * 255) << 16 | (uint)Mathf.RoundToInt(c.G * 255) << 8 | (uint)Mathf.RoundToInt(c.B * 255);
}

/// <summary>
/// The one palette of the swordsman's powers (plano do Pacote C, seção 2): each effect uses at most the three tones of its family and the
/// figure's 1 px outline. <b>Where to change a colour:</b> here, and every power follows.
/// </summary>
public static class PaletaPoderes
{
    /// <summary>The outline of every figure and effect.</summary>
    public static readonly Color Contorno = new("#16140f");

    /// <summary>Ki jade: the shot, the steps, the Sentido da Pedra, the first realm's aura.</summary>
    public static readonly FamiliaPoder Ki = FamiliaPoder.Hex(0x2f7a5a, 0x4eb8a0, 0xd4fbf0);

    /// <summary>The Reforço (blue): the Ki on the blade or the tool.</summary>
    public static readonly FamiliaPoder Reforco = FamiliaPoder.Hex(0x1f4f9e, 0x3d8bff, 0xbfe3ff);

    /// <summary>The realm's gold: the aura from the second realm, the breakthrough, the Brasa do Dantian.</summary>
    public static readonly FamiliaPoder Ouro = FamiliaPoder.Hex(0xa8792a, 0xf5cb5c, 0xfff0b8);

    /// <summary>Life (amber rose): the life's recovery.</summary>
    public static readonly FamiliaPoder Vida = FamiliaPoder.Hex(0x8a3d2e, 0xe0806a, 0xffd9c8);

    /// <summary>The parry (white).</summary>
    public static readonly FamiliaPoder Aparo = FamiliaPoder.Hex(0x8f8a7a, 0xe8e4d4, 0xffffff);

    /// <summary>The cinnabar of the brow mark.</summary>
    public static readonly Color Cinabrio = new("#d0503c");

    /// <summary>The family of the aura of <paramref name="estagio"/> (0..4): jade up to the first realm past the start, gold after.</summary>
    public static FamiliaPoder DoEstagio(int estagio) => estagio >= 2 ? Ouro : Ki;

    /// <summary><paramref name="c"/> with alpha <paramref name="a"/>.</summary>
    public static Color A(Color c, float a) => new(c, Mathf.Clamp(a, 0f, 1f));
}
