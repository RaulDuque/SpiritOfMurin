using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class CoelhoCurralArt
{
    public static void Draw(CanvasItem canvas, bool resting)
    {
        float dip = resting ? 2 : 0;
        R(canvas, -5, -6, 10, 6, new Color("#534237"));
        R(canvas, -5, -5, 9, 4, new Color("#af8f6e"));
        R(canvas, -7, -5, 3, 3, new Color("#d3bc99"));
        R(canvas, 2, -8 + dip, 5, 5, new Color("#b59878"));
        R(canvas, 2, -12 + dip, 2, 5, new Color("#9b7862"));
        R(canvas, 5, -12 + dip, 2, 5, new Color("#c2a082"));
        R(canvas, 5, -7 + dip, 1, 1, new Color("#2a2420"));
    }
}
