using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class VacaCurralArt
{
    public static void Draw(CanvasItem canvas, bool resting)
    {
        float dip = resting ? 2 : 0;
        R(canvas, -14, -12, 25, 12, new Color("#38322b"));
        R(canvas, -13, -11, 22, 8, new Color("#d6c6a4"));
        R(canvas, -10, -11, 6, 6, new Color("#785d48"));
        R(canvas, -1, -10, 4, 6, new Color("#795f4b"));
        R(canvas, -10, -3, 3, 4, new Color("#5a4a3c"));
        R(canvas, 4, -4, 3, 5, new Color("#55463c"));
        R(canvas, 8, -11 + dip, 8, 8, new Color("#9f8665"));
        R(canvas, 13, -7 + dip, 4, 3, new Color("#ba9a7c"));
        R(canvas, 10, -13 + dip, 2, 3, new Color("#ecd4a3"));
        R(canvas, 13, -10 + dip, 1, 1, new Color("#282522"));
    }
}
