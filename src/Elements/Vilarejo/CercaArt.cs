using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class CercaArt
{
    private static readonly Color Oak = new("#986439");
    private static readonly Color Sapwood = new("#d1a36b");
    private static readonly Color EndGrain = new("#e5be82");
    private static readonly Color DarkOak = new("#543620");
    private static readonly Color Rail = new("#795133");
    private static readonly Color Lash = new("#b89a68");

    public static void CercaH(CanvasItem c, float x, float y, float len)
    {
        if (len <= 0) return;

        // Sombra suave no chão e travessas horizontais bem visíveis nos vãos
        R(c, x + 1, y, len, 5, SombraForte);
        RailHorizontal(c, x, y - 19, len);
        RailHorizontal(c, x, y - 8, len);

        // Passo de 10 px com largura de 8 px = vão real de 2 px entre as tábuas
        const float step = 10f;
        for (int i = 0; i * step + 5f <= len; i++)
        {
            float at = x + i * step;
            float w = Mathf.Min(len - i * step, 8f);
            float top = y - (i % 4 == 0 ? 28f : 25f + (i % 2));
            float shoulder = top + 7f;
            float tip = at + w * (i % 3 == 0 ? 0.44f : 0.53f);

            // Tábua com ponta ogival arredondada
            Polygon(c, Contorno,
                new(at, y + 1),
                new(at, shoulder),
                new(at + 1.2f, top + 2.5f),
                new(tip, top),
                new(at + w - 1.2f, top + 2.5f),
                new(at + w, shoulder),
                new(at + w, y + 1));

            Color body = Oak.Lightened((i % 3) * 0.04f);
            Polygon(c, body,
                new(at + 1, y),
                new(at + 1, shoulder),
                new(at + 1.8f, top + 3f),
                new(tip, top + 1.2f),
                new(at + w - 1.8f, top + 3f),
                new(at + w - 1, shoulder),
                new(at + w - 1, y));

            // Luz na borda esquerda e sombra na borda direita
            c.DrawLine(new(at + 1.5f, shoulder), new(at + 1.5f, y - 1), Sapwood, 1f);
            c.DrawLine(new(at + w - 1.5f, shoulder + 1), new(at + w - 1.5f, y), DarkOak, 1f);

            // Bisel claro na ponta ogival
            Polygon(c, EndGrain,
                new(at + 1.5f, shoulder),
                new(tip, top + 1.8f),
                new(at + w - 1.5f, shoulder));

            // Cravos/amarrações nas travessas
            R(c, tip - 1f, y - 18, 2f, 2f, Lash);
            R(c, tip - 1f, y - 7, 2f, 2f, Lash.Darkened(0.15f));
        }
    }

    public static void CercaV(CanvasItem c, float x, float y, float len)
    {
        if (len <= 0) return;

        R(c, x - 2, y + 1, 9, len, SombraForte);
        R(c, x - 2, y - 8, 6, len, Contorno);
        R(c, x - 1, y - 8, 4, len, DarkOak);

        for (int i = 0; i * 8 + 2 <= len; i++)
        {
            float at = y + i * 8;
            float top = at - (i % 4 == 0 ? 26f : 23f);
            float baseY = Mathf.Min(at + 3f, y + len);
            float cx = x + 0.5f;

            Polygon(c, Contorno,
                new(cx - 4.5f, baseY),
                new(cx - 4.5f, top + 5f),
                new(cx - 3f, top + 1.5f),
                new(cx, top),
                new(cx + 3f, top + 1.5f),
                new(cx + 4.5f, top + 5f),
                new(cx + 4.5f, baseY - 1f));

            Polygon(c, Oak,
                new(cx - 3.5f, baseY - 1f),
                new(cx - 3.5f, top + 5f),
                new(cx, top + 1.5f),
                new(cx + 3.5f, top + 5f),
                new(cx + 3.5f, baseY - 1f));

            c.DrawCircle(new Vector2(cx, top + 4.5f), 2.4f, EndGrain);
            c.DrawLine(new(cx - 2.5f, top + 6f), new(cx - 2.5f, baseY - 2f), Sapwood, 1f);
            c.DrawLine(new(cx + 2.5f, top + 6f), new(cx + 2.5f, baseY - 2f), DarkOak, 1f);
        }
    }

    private static void RailHorizontal(CanvasItem c, float x, float y, float length)
    {
        R(c, x, y, length, 4.5f, Contorno);
        R(c, x, y + 1, length, 2.5f, Rail);
        R(c, x, y + 1, length, 1f, Sapwood.Darkened(0.15f));
    }
}