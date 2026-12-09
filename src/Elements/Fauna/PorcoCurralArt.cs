using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class PorcoCurralArt
{
    public static void Draw(CanvasItem canvas, bool resting, bool wild = false)
    {
        float dip = resting ? 2 : 0;
        R(canvas, -11, -9, 20, 9, new Color("#42332d"));
        R(canvas, -10, -8, 18, 6, new Color(wild ? "#755440" : "#c38b78"));
        R(canvas, -8, -2, 2, 3, new Color("#694e41"));
        R(canvas, 3, -2, 2, 3, new Color("#694e41"));
        R(canvas, 6, -8 + dip, 6, 6, new Color(wild ? "#684938" : "#be8270"));
        R(canvas, 10, -5 + dip, 4, 3, new Color("#d2a691"));
        R(canvas, 7, -10 + dip, 2, 3, new Color("#a47457"));
        R(canvas, 10, -7 + dip, 1, 1, new Color("#2b2623"));
        R(canvas, 12, -4 + dip, 1, 1, new Color(wild ? "#e5d4a8" : "#704f46"));
    }
}
