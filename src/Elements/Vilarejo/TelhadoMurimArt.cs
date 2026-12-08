using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class TelhadoMurimArt
{
    internal static void TelhadoMurim(CanvasItem c, float x, float y, float w, float h, bool red)
    {
        Color tile = red ? new("#7e3f2c") : new("#3b4249");
        Color ridge = red ? new("#c08459") : new("#899398");
        Color mortar = red ? new("#452520") : new("#23272f");
        int columns = Mathf.Max(4, Mathf.RoundToInt(w / 6f));
        int courses = Mathf.Max(2, Mathf.RoundToInt(h / 6f));

        // Each transverse course follows the same raised eaves and keeps its
        // half-round tiles aligned all the way down from the ridge.
        Vector2 At(float u, float v)
        {
            float side = 2f * u - 1f;
            float curledWing = Mathf.Pow(Mathf.Abs(side), 5f);
            float flare = Mathf.Lerp(Mathf.Min(13f, w * 0.16f), -3f, v * v);
            float lift = curledWing * Mathf.Min(h * 0.25f, 12f);
            return new Vector2(x + w * u - side * flare, y + 2f + (h - 2f) * v - lift);
        }

        for (int i = 0; i < columns; i++)
        {
            float u0 = (float)i / columns, u1 = (float)(i + 1) / columns;
            var left = At(u0, 1f);
            var right = At(u1, 1f);
            Polygon(c, SombraForte, left, right, right + new Vector2(5, 7), left + new Vector2(5, 7));
        }

        for (int row = 0; row < courses; row++)
        {
            float v0 = (float)row / courses, v1 = (float)(row + 1) / courses;
            for (int i = 0; i < columns; i++)
            {
                float u0 = (float)i / columns, u1 = (float)(i + 1) / columns;
                var a = At(u0, v0); var b = At(u1, v0);
                var d = At(u0, v1); var e = At(u1, v1);
                Color clay = tile.Lightened(0.025f + (i % 3) * 0.025f + v0 * 0.06f);
                Polygon(c, clay, a, b, e, d);
                c.DrawLine(a, d, mortar, 1f);
                c.DrawLine(a.Lerp(b, 0.32f), d.Lerp(e, 0.32f), ridge.Darkened(0.18f + v0 * 0.05f), 1f);
                c.DrawLine(d, e, mortar, row == courses - 1 ? 2f : 1f);
            }
        }

        for (int i = 0; i < columns; i++)
        {
            float u0 = (float)i / columns, u1 = (float)(i + 1) / columns;
            var a = At(u0, 0); var b = At(u1, 0);
            c.DrawLine(a, b, Contorno, 4f);
            c.DrawLine(a - Vector2.Up, b - Vector2.Up, ridge, 1f);
        }
        foreach (float wing in new[] { 0f, 1f })
        {
            var tip = At(wing, 1);
            var slant = At(wing, 0.68f);
            c.DrawLine(slant, tip, mortar, 3f);
            c.DrawLine(tip, tip + new Vector2(wing == 0 ? -3 : 3, -3), ridge, 2f);
        }
    }

    /// <summary>
    /// Telhado Murim em perfil lateral (cumeeira norte-sul com caimento para oeste e leste).
    /// </summary>
    internal static void TelhadoMurimLateral(CanvasItem c, float x, float y, float w, float h, bool red)
    {
        float ridgeX = x + w * 0.52f;
        var body = red ? Telha : InkRoof;
        var edge = red ? Telha2 : BlueTile;
        var crest = red ? TelhaVermelha : JadeTile;

        Polygon(c, SombraForte, new(x + 3, y + h - 4), new(x + w + 5, y + h - 4),
            new(x + w + 7, y + h + 6), new(x + 5, y + h + 6));

        Polygon(c, Contorno,
            new(ridgeX - 4, y), new(ridgeX + 4, y),
            new(x + w + 2, y + 12), new(x + w + 2, y + h - 2),
            new(x - 2, y + h - 2), new(x - 2, y + 12));

        // Água esquerda (oeste) e direita (leste)
        Polygon(c, body,
            new(ridgeX - 2, y + 2), new(ridgeX, y + 2),
            new(ridgeX, y + h - 4), new(x, y + h - 4), new(x, y + 13));
        Polygon(c, body.Darkened(0.12f),
            new(ridgeX, y + 2), new(ridgeX + 2, y + 2),
            new(x + w, y + 13), new(x + w, y + h - 4), new(ridgeX, y + h - 4));

        // Filetes horizontais das telhas nas duas águas
        for (float ty = y + 14; ty < y + h - 5; ty += 5)
        {
            c.DrawLine(new Vector2(x + 2, ty), new Vector2(ridgeX - 2, ty - 3), edge, 1.5f);
            c.DrawLine(new Vector2(ridgeX + 2, ty - 3), new Vector2(x + w - 2, ty), edge, 1.5f);
        }

        // Cumeeira central e pontas arrebitadas do beiral
        R(c, ridgeX - 2, y, 4, h - 3, Contorno);
        R(c, ridgeX - 1, y + 1, 2, h - 5, crest);
        R(c, x - 3, y + h - 5, 7, 2, crest);
        R(c, x + w - 4, y + h - 5, 7, 2, crest);
    }
}