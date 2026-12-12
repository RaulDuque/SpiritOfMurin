using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>Turns a small <see cref="PixelBuffer"/> painted by a power (a Ki crescent, an orb) into a texture, once; the power then only draws it.</summary>
public static class TexturaPoderes
{
    /// <summary>The picture in <paramref name="b"/> as a texture (pixels <c>0xAARRGGBB</c>, 0 = empty).</summary>
    public static ImageTexture Assar(PixelBuffer b)
    {
        var bytes = new byte[b.W * b.H * 4];
        for (int i = 0; i < b.Px.Length; i++)
        {
            uint c = b.Px[i];
            bytes[i * 4] = (byte)(c >> 16); bytes[i * 4 + 1] = (byte)(c >> 8); bytes[i * 4 + 2] = (byte)c; bytes[i * 4 + 3] = (byte)(c >> 24);
        }
        using var img = Image.CreateFromData(b.W, b.H, false, Image.Format.Rgba8, bytes);
        return ImageTexture.CreateFromImage(img);
    }

    /// <summary>Paints a 1 px dark outline around everything already painted in <paramref name="b"/> (4 neighbours: a thin edge for small effects).</summary>
    public static void Contornar(PixelBuffer b, uint cor)
    {
        var src = (uint[])b.Px.Clone();
        for (int y = 0; y < b.H; y++)
            for (int x = 0; x < b.W; x++)
            {
                if (src[y * b.W + x] != 0) continue;
                bool perto = (x > 0 && src[y * b.W + x - 1] != 0) || (x < b.W - 1 && src[y * b.W + x + 1] != 0)
                          || (y > 0 && src[(y - 1) * b.W + x] != 0) || (y < b.H - 1 && src[(y + 1) * b.W + x] != 0);
                if (perto) b.Px[y * b.W + x] = cor;
            }
    }
}
