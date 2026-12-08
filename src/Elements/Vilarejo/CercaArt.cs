using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class CercaArt
{
    private static readonly Color Oak = new("#986439");
    private static readonly Color Sapwood = new("#d1a36b");
    private static readonly Color EndGrain = new("#e0b679");
    private static readonly Color DarkOak = new("#563823");
    private static readonly Color Rail = new("#795133");
    private static readonly Color Lash = new("#b39564");

    public static void CercaH(CanvasItem c, float x, float y, float len)
    {
        if (len <= 0) return;

        R(c, x + 1, y, len, 5, SombraForte);
        RailHorizontal(c, x, y - 17, len);
        RailHorizontal(c, x, y - 8, len);

        for (int i = 0; i * 7 + 4 <= len; i++)
        {
            float at = x + i * 7;
            float width = Mathf.Min(len - i * 7, i % 5 == 0 ? 7f : 6f);
            float top = y - (i % 5 == 0 ? 26 : 22 + i % 3);
            float shoulder = top + 5;
            float tip = at + Mathf.Floor(width * 0.5f);

            Polygon(c, Contorno, new(at, y + 1), new(at, shoulder),
                new(tip, top), new(at + width, shoulder), new(at + width, y + 1));
            R(c, at + 1, shoulder, width - 2, y - shoulder, Oak.Lightened(i % 3 * 0.04f));
            R(c, at + 1, shoulder, 1, y - shoulder - 1, Sapwood);
            R(c, at + width - 2, shoulder + 2, 1, y - shoulder - 2, DarkOak);
            Polygon(c, EndGrain, new(at + 1, shoulder), new(tip, top + 2), new(at + width - 1, shoulder));
            R(c, at + 1, y - 16, width - 2, 1, Lash.Darkened(0.16f));
            R(c, at + 1, y - 7, width - 2, 1, Lash.Darkened(0.20f));
            if (i % 5 == 0)
                R(c, tip, y - 12, 1, 3, TabuaEscura);
        }
    }

    public static void CercaV(CanvasItem c, float x, float y, float len)
    {
        if (len <= 0) return;

        R(c, x - 2, y + 1, 8, len, SombraForte);
        R(c, x - 3, y - 9, 7, len, Contorno);
        R(c, x - 2, y - 9, 5, len, DarkOak);
        R(c, x - 1, y - 9, 1, len, Sapwood);

        for (int i = 0; i * 7 + 2 <= len; i++)
        {
            float at = y + i * 7;
            float top = at - (i % 4 == 0 ? 25 : 22);
            float baseY = Mathf.Min(at + 2, y + len);
            Polygon(c, Contorno, new(x - 4, baseY), new(x - 4, top + 5),
                new(x - 1, top), new(x + 4, top + 4), new(x + 4, baseY - 1));
            R(c, x - 3, top + 5, 5, baseY - top - 6, Oak);
            R(c, x - 3, top + 5, 1, baseY - top - 7, Sapwood);
            R(c, x + 1, top + 5, 1, baseY - top - 6, DarkOak);
            Polygon(c, EndGrain, new(x - 3, top + 5), new(x - 1, top + 2), new(x + 2, top + 5));
            R(c, x - 2, at - 3, 5, 1, Lash);
            R(c, x - 2, at - 12, 5, 1, Lash.Darkened(0.20f));
        }
    }

    private static void RailHorizontal(CanvasItem c, float x, float y, float length)
    {
        R(c, x, y, length, 4, Contorno);
        R(c, x, y + 1, length, 2, Rail);
    }
}
