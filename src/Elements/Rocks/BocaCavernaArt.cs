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
            float x = -18 + Mathf.PosMod(i * 13 + v, 34), y = 4 + (i * 7) % 18;
            R(c, x - 1, y - 1, 10, 6, Contorno); R(c, x, y, 8, 4, Laje); R(c, x, y, 8, 1, Luz);
        }
        Face(c, Sombra, new(-74, -2), new(-71, -33), new(-57, -47), new(-49, -58), new(-25, -61), new(-11, -68), new(13, -63), new(30, -65), new(54, -49), new(65, -47), new(73, -25), new(74, 0), new(29, -2), new(12, -7), new(-19, -7), new(-42, 0));
        Face(c, Rocha, new(-71, -6), new(-68, -31), new(-49, -52), new(-28, -57), new(-38, -30), new(-29, -23), new(-39, -9));
        Face(c, Luz, new(-67, -30), new(-49, -55), new(-26, -61), new(-39, -48), new(-47, -44));
        Face(c, Rocha, new(-42, -33), new(-26, -60), new(-11, -67), new(14, -62), new(23, -49), new(8, -43), new(-13, -40));
        Face(c, Luz, new(-29, -53), new(-14, -65), new(12, -61), new(4, -56), new(-11, -59));
        Face(c, Rocha, new(16, -45), new(28, -62), new(49, -49), new(61, -40), new(48, -29), new(31, -26));
        Face(c, Luz, new(24, -51), new(30, -62), new(49, -48), new(38, -49));
        Face(c, BocaBorda, new(-20, 0), new(-18, -23), new(-12, -36), new(-2, -41), new(10, -36), new(19, -22), new(21, 0));
        Face(c, BocaFundo, new(-13, -1), new(-13, -21), new(-7, -30), new(1, -34), new(10, -27), new(15, -15), new(14, -1));
        Face(c, Laje, new(-20, 0), new(-9, -4), new(17, -2), new(24, 1), new(4, 3));
        Face(c, Musgo, new(-61, -37), new(-50, -46), new(-41, -47), new(-47, -42), new(-53, -40));
        Face(c, Musgo, new(33, -49), new(40, -49), new(48, -45), new(42, -45), new(38, -47));
        Marco(c, LarguraMeia - 6, 0, time);
    }

    /// <summary>The standing stone beside the mouth (seen from afar): tall, pale, a band of red ochre.</summary>
    public static void Marco(CanvasItem c, float x, float y, float time)
    {
        c.DrawSetTransform(new Vector2(x, y));
        Face(c, Sombra, new(-4, 0), new(-2, -69), new(3, -86), new(10, -80), new(13, -22), new(11, 0));
        Face(c, MarcoC, new(-3, -2), new(-1, -69), new(3, -84), new(6, -73), new(5, -4));
        Face(c, Ocre, new(-1, -59), new(6, -62), new(10, -60), new(10, -56), new(5, -58), new(-1, -54));
        c.DrawSetTransform(Vector2.Zero);
    }

    private static void Face(CanvasItem c, Color color, params Vector2[] points) =>
        c.DrawColoredPolygon(points, color);
}
