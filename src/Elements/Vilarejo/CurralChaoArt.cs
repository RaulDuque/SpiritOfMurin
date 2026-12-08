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
            int wx = Mathf.RoundToInt(pixel.X), wy = Mathf.RoundToInt(pixel.Y);
            uint grain = PlainsGenerator.Hash(61, wx, wy, 83);
            var offset = (pixel - yard.GetCenter()) / (yard.Size * new Vector2(0.43f, 0.42f));
            float distance = offset.LengthSquared();
            uint patch = PlainsGenerator.Hash(61, wx / 9, wy / 9, 90);
            if (distance > 0.89f + patch % 13 * 0.026f) continue;
            if (distance > 0.72f && grain % 8 == 0) continue;

            var earth = new Color("#87704a").Darkened((patch % 7) * 0.021f);
            if (offset.Y > 0 && offset.LengthSquared() < 0.46f)
                earth = earth.Darkened(0.09f);
            R(c, pixel.X, pixel.Y, 3, 3, earth.Lightened((grain % 5) * 0.012f));
            if (grain % 29 == 0)
                R(c, pixel.X, pixel.Y + 1, 2, 1, new Color("#aa8e58"));
        }

        float bx = yard.End.X - 28f, by = yard.End.Y - 15f;
        R(c, bx, by, 20, 9, Contorno);
        R(c, bx + 1, by + 1, 18, 7, Tabua);
        R(c, bx + 2, by + 2, 16, 4, RiverDeep);
        R(c, bx + 4, by + 3, 10, 1, Ripple);
    }
}
