using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T11, redrawn in atelier 02 — a cave's mouth on the Planície, a natural outcrop and not a built door: three weathered
/// boulders leaning on the slope, the <b>left one higher</b>, the middle one resting over the opening, the right one lower;
/// <b>fractures that run from one stone into the next</b> (each a dark seam with a lit lip), roots coming down from the
/// grass into the cracks, moss in the damp fissures near the ground. The opening is irregular, taller on the high side, its top broken where the middle boulder rests.
/// At its foot the <b>threshold is bare, worn earth</b> (no slab), and a <b>small strip of gravel</b> leads to it, thick at
/// the threshold and thinning down the trail. Beside it, to be recognised from afar, the tall pale standing stone with its
/// band of red ochre (<see cref="Marco"/>, unchanged). Dressed blocks, regular joints and tool marks are kept for the
/// Mestra's dungeon (<c>src/Elements/Masmorra</c>).
/// Origin at the threshold, the middle of the opening's foot: the node sits at <c>CaveMouth.Threshold</c> and E answers
/// within reach of this point, so the opening is drawn centred on it. The walkable recess (<c>CaveMouthNode</c>:
/// |x| &lt; <see cref="BocaMeia"/>, down to y = 18 − <see cref="BocaAltura"/>) lies inside <see cref="Abertura"/>.
/// <b>Where to change it:</b> the sizes in the constants below (they also shape the collision: change them with care); the
/// colours below; the stones in <see cref="Faces"/> (colour + points, drawn in order), the cracks and roots in
/// <see cref="Linhas"/>, the gravel in <see cref="Cascalho"/>, the standing stone in <see cref="Marco"/>.
/// The board <c>tools/pranchas/prancha_atelier02.py</c> draws these same tables.
/// </summary>
public static class BocaCavernaArt
{
    /// <summary>Half width and height of the ridge (px), half width and height of the recess.</summary>
    public const float LarguraMeia = 74, Altura = 66, BocaMeia = 16, BocaAltura = 40;

    /// <summary>The rock, its shade, its light, the moss, the recess (edge and depth), the threshold's stones, the marker and its band.</summary>
    public static readonly Color Rocha = new("#6a6660"), Sombra = new("#4a4744"), Luz = new("#8f8a80"), Musgo = new("#4f6b3a"),
        BocaBorda = new("#1c1a1d"), BocaFundo = new("#08080a"), Laje = new("#7d786e"), MarcoC = new("#cfc8b4"), Ocre = new("#a8452e"), Contorno = new("#16140f");
    /// <summary>Atelier 02: the rock's deepest shade, the top's second light, the worn earth of the threshold and its rim,
    /// the gravel and its light, the roots, the grass on top, the contact shadow at the foot.</summary>
    public static readonly Color SombraFunda = new("#3a3835"), Luz2 = new("#7d786e"), Terra = new("#4e4230"), TerraBorda = new("#665840"),
        Seixo = new("#8a857a"), SeixoLuz = new("#aaa496"), Raiz = new("#6a4a2c"), Relva = new("#5f7d44"), Contato = new(0.03f, 0.04f, 0.03f, 0.42f);

    private static (Color Cor, Vector2[] Pontos) F(Color c, params float[] xy)
    {
        var p = new Vector2[xy.Length / 2];
        for (int i = 0; i < p.Length; i++) p[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]);
        return (c, p);
    }

    private static (Color, float, Vector2[]) L(Color c, float w, params float[] xy) => (c, w, F(c, xy).Pontos);

    /// <summary>The opening's edge (the same points as the <see cref="BocaBorda"/> face in <see cref="Faces"/>).</summary>
    public static readonly Vector2[] Abertura = F(BocaBorda, -19, 0, -21, -12, -19, -24, -15, -33, -9, -41, -4, -43, 0, -39, 5, -37, 11, -32, 15, -26, 17, -22, 19, -12, 18, 0).Pontos;

    /// <summary>The outcrop, back to front: contact shadow, the whole mass, each boulder's side then top, the opening, the threshold, the moss, the grass.</summary>
    public static readonly (Color Cor, Vector2[] Pontos)[] Faces =
    {
        F(Contato, -78, 2, -40, 4, -18, 3, 18, 3, 50, 4, 80, 2, 76, -1, -76, -1),
        // the mass (deepest shade), the left side reaching higher than the right
        F(SombraFunda, -77, 0, -75, -28, -68, -50, -55, -64, -40, -76, -24, -73, -12, -64, 2, -60, 16, -56, 30, -52, 46, -47, 60, -40, 70, -28, 75, -12, 77, 0, 52, 1, 30, -1, 18, 0, -18, 0, -40, 1),
        // A, the high boulder on the left: its side, its top, its shaded foot
        F(Rocha, -75, -2, -73, -28, -66, -46, -54, -56, -36, -58, -26, -50, -22, -34, -20, -14, -21, -2, -48, 1),
        F(Luz, -73, -30, -67, -50, -55, -64, -40, -76, -26, -72, -30, -62, -38, -58, -54, -56, -66, -46),
        F(Sombra, -75, -2, -73, -24, -68, -30, -66, -14, -64, 0),
        // B, resting over the opening, lower than A
        F(Rocha, -24, -48, -12, -58, 6, -56, 18, -50, 20, -36, 16, -24, -18, -24, -22, -36),
        F(Luz2, -24, -50, -12, -64, 2, -60, 16, -56, 18, -50, 6, -56, -12, -58),
        // C, the low boulder on the right, its far flank in shade
        F(Rocha, 16, -48, 30, -50, 46, -45, 60, -38, 68, -26, 72, -10, 74, -1, 40, 1, 22, -1, 18, -14, 16, -30),
        F(Luz, 18, -50, 30, -52, 46, -47, 60, -40, 58, -36, 44, -41, 30, -45, 20, -44),
        F(Sombra, 62, -34, 70, -26, 74, -10, 75, 0, 66, 0, 64, -14),
        // the opening: edge, depth
        F(BocaBorda, -19, 0, -21, -12, -19, -24, -15, -33, -9, -41, -4, -43, 0, -39, 5, -37, 11, -32, 15, -26, 17, -22, 19, -12, 18, 0),
        F(BocaFundo, -14, 0, -16, -12, -14, -23, -10, -31, -5, -36, -1, -33, 4, -31, 9, -27, 13, -20, 15, -11, 14, 0),
        // the threshold: bare, worn earth (no slab)
        F(TerraBorda, -21, 0, -13, -3, -2, -4, 9, -3, 19, 0, 14, 3, 3, 5, -8, 4, -15, 3),
        F(Terra, -16, 0, -10, -2, -1, -3, 8, -2, 15, 0, 10, 2, 2, 4, -7, 3, -12, 2),
        // moss in the damp fissures near the ground
        F(Musgo, -23, -10, -21, -16, -19, -12, -20, -4, -23, -3),
        F(Musgo, -31, -14, -28, -20, -26, -16, -27, -9),
        F(Musgo, 38, -16, 41, -21, 43, -16, 41, -10),
        F(Musgo, 19, -6, 21, -10, 23, -5, 21, -2),
        // grass where the outcrop meets the slope
        F(Relva, -58, -62, -54, -66, -50, -64, -46, -70, -42, -76, -38, -74, -44, -68, -52, -62),
        F(Relva, 30, -52, 36, -54, 42, -50, 48, -49, 44, -47, 36, -50),
    };

    /// <summary>Lines drawn over the stones: colour, width, points. Each long fracture is a lit lip and, one pixel up-left,
    /// its dark seam; the first two cross from one boulder into the next. Then the shorter cracks and the roots.</summary>
    public static readonly (Color Cor, float Largura, Vector2[] Pontos)[] Linhas =
    {
        L(Luz, 1, -51, -61, -45, -54, -39, -49, -32, -46, -25, -43, -19, -45, -11, -49, -3, -51),
        L(Contorno, 1, -52, -62, -46, -55, -40, -50, -33, -47, -26, -44, -20, -46, -12, -50, -4, -52),
        L(Luz, 1, 9, -54, 15, -49, 21, -45, 27, -41, 33, -37, 37, -29, 41, -21, 43, -11),
        L(Contorno, 1, 8, -55, 14, -50, 20, -46, 26, -42, 32, -38, 36, -30, 40, -22, 42, -12),
        L(Contorno, 1, -62, -40, -58, -30, -60, -20, -57, -8),
        L(Contorno, 1, -31, -30, -27, -22, -29, -10),
        L(Contorno, 1, 52, -40, 55, -30, 53, -22),
        L(Raiz, 1, -38, -75, -37, -70, -39, -66, -38, -62, -40, -57),
        L(Raiz, 1, -44, -71, -45, -66, -43, -60),
        L(Raiz, 1, -6, -60, -5, -56, -7, -52, -6, -50),
        L(Raiz, 1, 38, -51, 37, -46, 39, -42),
    };

    /// <summary>The gravel leading to the threshold: x, y, width, height of each pebble, thick at the threshold and thinning
    /// down the trail. A variation leaves out a few of the farther ones.</summary>
    public static readonly float[] Cascalho =
    {
        -9, 4, 3, 2,  -4, 6, 2, 2,  2, 5, 3, 2,  7, 4, 2, 2,  -1, 9, 3, 2,  5, 9, 2, 2,  -6, 10, 2, 1,  10, 8, 2, 1,
        3, 13, 3, 2,  -2, 15, 2, 2,  7, 15, 2, 1,  1, 19, 2, 2,  5, 21, 3, 2,  3, 26, 2, 1,  8, 28, 2, 2,  6, 33, 2, 1,
    };

    /// <summary>Draws the mouth (<paramref name="v"/> varies the gravel).</summary>
    public static void Draw(CanvasItem c, int v, float time)
    {
        for (int i = 0; i < Cascalho.Length / 4; i++)
        {
            if (i > 8 && (i + v) % 4 == 0) continue; // the farther pebbles thin out differently at each mouth
            float x = Cascalho[i * 4], y = Cascalho[i * 4 + 1], w = Cascalho[i * 4 + 2], h = Cascalho[i * 4 + 3];
            c.DrawRect(new Rect2(x - 1, y - 1, w + 2, h + 2), Contorno);
            c.DrawRect(new Rect2(x, y, w, h), Seixo);
            c.DrawRect(new Rect2(x, y, w, 1), SeixoLuz);
        }
        foreach (var (cor, pontos) in Faces) c.DrawColoredPolygon(pontos, cor);
        foreach (var (cor, largura, pontos) in Linhas) c.DrawPolyline(pontos, cor, largura);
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
