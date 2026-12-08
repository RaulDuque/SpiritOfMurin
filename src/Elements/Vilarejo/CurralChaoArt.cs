using Godot;
using SpiritOfMurin.Plains;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class CurralChaoArt
{
    public static void Draw(CanvasItem c, Rect2 yard)
    {
        for (int y = 0; y < yard.Size.Y - 3; y += 3)
        for (int x = 0; x < yard.Size.X - 3; x += 3)
        {
            var pixel = yard.Position + new Vector2(x, y);
            uint grain = PlainsGenerator.Hash(61, x, y, 83);
            var offset = (pixel - yard.GetCenter()) / (yard.Size * 0.48f);
            if (offset.LengthSquared() > 0.75f + grain % 20 * 0.02f) continue;
            R(c, pixel.X, pixel.Y, 3, 3, grain % 5 == 0 ? new Color("#87744a") : new Color("#756341"));
        }

        float bx = yard.End.X - 28f, by = yard.End.Y - 15f;
        R(c, bx, by, 20, 9, Contorno);
        R(c, bx + 1, by + 1, 18, 7, Tabua);
        R(c, bx + 2, by + 2, 16, 4, RiverDeep);
        R(c, bx + 4, by + 3, 10, 1, Ripple);
    }
}
