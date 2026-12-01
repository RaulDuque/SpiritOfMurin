using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T11 — a cave's mouth on the Planície: a low ridge of grey rock with moss, a dark recess in its middle (darker toward the
/// back) with flat stones leading to its threshold, and, to recognise it from afar, a tall pale standing stone with a band of
/// red ochre beside it. Origin at the threshold (the middle of the recess's foot); the rock rises above it, the apron of
/// stones lies below. The collision is the region's (<c>CaveMouthNode</c>).
/// <b>Where to change it:</b> the sizes in <see cref="LarguraMeia"/>, <see cref="Altura"/>, <see cref="BocaMeia"/>,
/// <see cref="BocaAltura"/>; the colours below; the rock in <see cref="Draw"/>; the standing stone in <see cref="Marco"/>.
/// </summary>
public static class BocaCavernaArt
{
    /// <summary>Half width and height of the ridge (px), half width and height of the recess.</summary>
    public const float LarguraMeia = 74, Altura = 66, BocaMeia = 16, BocaAltura = 40;

    /// <summary>The rock, its shade, its light, the moss, the recess (edge and depth), the threshold's stones, the marker and its band.</summary>
    public static readonly Color Rocha = new("#6a6660"), Sombra = new("#4a4744"), Luz = new("#8f8a80"), Musgo = new("#4f6b3a"),
        BocaBorda = new("#1c1a1d"), BocaFundo = new("#08080a"), Laje = new("#7d786e"), MarcoC = new("#cfc8b4"), Ocre = new("#a8452e"), Contorno = new("#16140f");

    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);

    /// <summary>Draws the mouth (<paramref name="v"/> varies the rocks; <paramref name="first"/> the Gruta do Eco's marker).</summary>
    public static void Draw(CanvasItem c, int v, float time)
    {
        // the apron: flat stones leading to the threshold
        for (int i = 0; i < 6; i++)
        {
            float x = -18 + (i * 13 + v) % 34, y = 4 + (i * 7) % 18;
            R(c, x - 1, y - 1, 10, 6, Contorno); R(c, x, y, 8, 4, Laje); R(c, x, y, 8, 1, Luz);
        }
        // the ridge: three stacked masses, wider at the bottom
        float W = LarguraMeia;
        R(c, -W - 1, -Altura * 0.62f - 1, W * 2 + 2, Altura * 0.62f + 2, Contorno);
        R(c, -W, -Altura * 0.62f, W * 2, Altura * 0.62f, Rocha);
        R(c, -W * 0.78f - 1, -Altura - 1, W * 1.56f + 2, Altura * 0.42f + 2, Contorno);
        R(c, -W * 0.78f, -Altura, W * 1.56f, Altura * 0.42f, Rocha);
        R(c, -W * 0.78f, -Altura, W * 1.56f, 2, Luz);
        R(c, -W, -Altura * 0.62f, W * 2, 2, Luz);
        // shades and cracks, fixed by the variation
        for (int i = 0; i < 10; i++)
        {
            uint h = (uint)(v * 2654435761u + i * 40503u);
            float x = -W + 4 + h % (uint)(W * 2 - 12), y = -Altura + 6 + (h >> 9) % (uint)(Altura - 14);
            if (Mathf.Abs(x) < BocaMeia + 4 && y > -BocaAltura - 4) continue;
            R(c, x, y, 6 + h % 8, 3, (h & 1) == 0 ? Sombra : Luz);
            if ((h & 6) == 0) R(c, x + 2, y + 3, 1, 5, Contorno);
        }
        for (int i = 0; i < 5; i++) { uint h = (uint)(v * 97 + i * 131); R(c, -W + 6 + h % (uint)(W * 2 - 16), -Altura * 0.62f + 1, 5 + i % 3, 2, Musgo); }
        R(c, -W, -4, W * 2, 4, Sombra); // the foot's shadow
        // the recess: an arch, darker toward the back
        R(c, -BocaMeia - 2, -BocaAltura - 2, BocaMeia * 2 + 4, BocaAltura + 2, Contorno);
        R(c, -BocaMeia, -BocaAltura, BocaMeia * 2, BocaAltura, BocaBorda);
        R(c, -BocaMeia + 4, -BocaAltura + 6, BocaMeia * 2 - 8, BocaAltura - 6, BocaFundo);
        R(c, -BocaMeia + 2, -BocaAltura - 4, BocaMeia * 2 - 4, 3, Contorno); // the arch's top
        R(c, -BocaMeia - 3, -2, BocaMeia * 2 + 6, 3, Laje); // the threshold's slab
        Marco(c, W - 6, 0, time);
    }

    /// <summary>The standing stone beside the mouth (seen from afar): tall, pale, a band of red ochre.</summary>
    public static void Marco(CanvasItem c, float x, float y, float time)
    {
        R(c, x - 1, y - 88, 14, 88, Contorno);
        R(c, x, y - 87, 12, 87, MarcoC);
        R(c, x + 8, y - 87, 4, 87, Luz);
        R(c, x, y - 87, 12, 2, Colors.White);
        R(c, x, y - 64, 12, 5, Ocre);
        R(c, x + 2, y - 40, 1, 9, Sombra);
    }
}
