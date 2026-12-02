using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T13 — the worn stone beside the meditation mat. Before the body's limit: a grey, weathered stone with faint scratches.
/// At the limit (awake): the scratches glow a soft Ki cyan, breathing; once read, they stay lit a little.
/// Feet at (0, 0). Edit the shapes and colours here.
/// </summary>
public static class PedraInscricaoArt
{
    private static readonly Color Outline = new("#16140f"), Stone = new("#7d7a70"), StoneLight = new("#9b978b"),
        StoneDark = new("#5b5850"), Scratch = new("#4a4740"), Ki = new("#6fd8d2"), Moss = new("#5d7a3a");

    /// <summary>Draws the stone. <paramref name="awake"/>: at the limit; <paramref name="read"/>: already read; <paramref name="t"/>: time (s).</summary>
    public static void Draw(CanvasItem c, bool awake, bool read, float t)
    {
        void R(float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);
        // shadow on the grass
        R(-8, -1, 16, 2, new Color(0, 0, 0, 0.25f));
        // the body: a rounded upright slab
        R(-6, -18, 12, 18, Outline); R(-7, -15, 14, 15, Outline);
        R(-5, -17, 10, 17, Stone); R(-6, -14, 12, 13, Stone);
        R(-5, -17, 10, 1, StoneLight); R(-6, -14, 1, 12, StoneLight);
        R(4, -14, 2, 13, StoneDark); R(-6, -2, 12, 1, StoneDark);
        R(-6, -3, 3, 2, Moss); R(3, -2, 3, 1, Moss);
        // the marks: three short columns of strokes
        float glow = !awake ? 0 : read ? 0.55f : 0.45f + 0.45f * (0.5f + 0.5f * Mathf.Sin(t * 2.2f));
        Color mark = glow > 0 ? Scratch.Lerp(Ki, glow) : Scratch;
        for (int col = 0; col < 3; col++)
        {
            float x = -3 + col * 3;
            for (int row = 0; row < 4; row++) R(x, -14 + row * 3 + (col % 2), (row + col) % 3 == 0 ? 2 : 1, 1, mark);
        }
        if (awake && !read)
            for (int i = 0; i < 3; i++) { float k = Mathf.PosMod(t * 0.6f + i / 3f, 1f); R(-2 + i * 2, -19 - k * 10, 1, 1, new Color(Ki, 0.7f * (1 - k))); }
    }
}
