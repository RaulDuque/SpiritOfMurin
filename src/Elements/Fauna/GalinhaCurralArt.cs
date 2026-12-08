using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class GalinhaCurralArt
{
    public static void Draw(CanvasItem canvas, bool resting)
    {
        float dip = resting ? 2 : 0;
        R(canvas, -6, -8, 10, 8, new Color("#544236"));
        R(canvas, -5, -7, 8, 6, new Color("#dfc6a4"));
        R(canvas, -5, -6, 4, 3, new Color("#b89670"));
        R(canvas, -2, -1, 1, 2, new Color("#ae784d"));
        R(canvas, 2, -10 + dip, 5, 5, new Color("#e7d4b4"));
        R(canvas, 3, -11 + dip, 3, 2, new Color("#a6533b"));
        R(canvas, 6, -8 + dip, 3, 1, new Color("#d19849"));
        R(canvas, 5, -9 + dip, 1, 1, new Color("#2a2420"));
    }
}
