using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The Ki orb gathering in the palm while the charged shot is held (plano do Pacote C, seção 3.3), in the "Código" style: a pixel orb of jade with a light
/// heart and a dark edge, and its soft halo, painted once per radius (2..8) and then only drawn.
/// </summary>
public static class OrbeKiArt
{
    /// <summary>The smallest and the largest radius painted.</summary>
    public const int RaioMin = 2, RaioMax = 8;

    private static readonly ImageTexture?[] Orbes = new ImageTexture?[RaioMax + 1];
    private static readonly ImageTexture?[] Halos = new ImageTexture?[RaioMax + 3];

    /// <summary>The orb of radius <paramref name="r"/> (2..8): edge, body, heart.</summary>
    public static ImageTexture Orbe(int r)
    {
        r = Mathf.Clamp(r, RaioMin, RaioMax);
        if (Orbes[r] is { } t) return t;
        var b = Novo(r);
        Disco(b, r, FamiliaPoder.U(PaletaPoderes.Ki.Sombra));
        Disco(b, r - 1, FamiliaPoder.U(PaletaPoderes.Ki.Meio));
        Disco(b, Mathf.Max(1, r / 2), FamiliaPoder.U(PaletaPoderes.Ki.Luz));
        b.Set(-r / 2, -r / 2, FamiliaPoder.U(PaletaPoderes.Ki.Luz)); // the highlight, up-left
        TexturaPoderes.Contornar(b, FamiliaPoder.U(PaletaPoderes.Contorno));
        return Orbes[r] = TexturaPoderes.Assar(b);
    }

    /// <summary>The flat halo of radius <paramref name="r"/> (drawn translucent behind the orb).</summary>
    public static ImageTexture Halo(int r)
    {
        r = Mathf.Clamp(r, RaioMin, RaioMax + 2);
        if (Halos[r] is { } t) return t;
        var b = Novo(r);
        Disco(b, r, FamiliaPoder.U(PaletaPoderes.Ki.Meio));
        return Halos[r] = TexturaPoderes.Assar(b);
    }

    /// <summary>Draws a texture of <see cref="Orbe"/> / <see cref="Halo"/> centred on <paramref name="c"/>.</summary>
    public static void DesenharEm(CanvasItem item, ImageTexture tex, Vector2 c, Color mod)
        => item.DrawTexture(tex, c.Round() - new Vector2(tex.GetWidth() / 2, tex.GetHeight() / 2), mod);

    private static PixelBuffer Novo(int r)
    {
        int lado = 2 * (r + 2) + 1;
        return new PixelBuffer(lado, lado, r + 2, r + 2);
    }

    private static void Disco(PixelBuffer b, int r, uint c)
    {
        float r2 = (r + 0.4f) * (r + 0.4f);
        for (int y = -r; y <= r; y++)
            for (int x = -r; x <= r; x++)
                if (x * x + y * y <= r2) b.Set(x, y, c);
    }
}
