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
    /// Telhado Murim em perfil lateral (cumeeira norte-sul com caimento para oeste e leste)
    /// usando a mesma paleta e detalhamento de telhas do telhado principal.
    /// </summary>
    internal static void TelhadoMurimLateral(CanvasItem c, float x, float y, float w, float h, bool red)
    {
        Color tile = red ? new("#7e3f2c") : new("#3b4249");
        Color ridge = red ? new("#c08459") : new("#899398");
        Color mortar = red ? new("#452520") : new("#23272f");

        float ridgeX = x + w * 0.50f;
        int courses = Mathf.Max(4, Mathf.RoundToInt((h - 10f) / 5f));

        // Sombra do beiral sobre a parede (o telhado é desenhado por último)
        Polygon(c, SombraForte,
            new(x + 2, y + h - 3), new(x + w + 5, y + h - 3),
            new(x + w + 7, y + h + 6), new(x + 4, y + h + 6));

        // Contorno externo
        Polygon(c, Contorno,
            new(ridgeX - 4, y), new(ridgeX + 4, y),
            new(x + w + 3, y + 12), new(x + w + 3, y + h - 1),
            new(x - 3, y + h - 1), new(x - 3, y + 12));

        // Água oeste (iluminada) e água leste (levemente sombreada)
        Polygon(c, tile.Lightened(0.05f),
            new(ridgeX - 2, y + 2), new(ridgeX, y + 2),
            new(ridgeX, y + h - 3), new(x - 1, y + h - 3), new(x - 1, y + 13));
        Polygon(c, tile.Darkened(0.08f),
            new(ridgeX, y + 2), new(ridgeX + 2, y + 2),
            new(x + w + 1, y + 13), new(x + w + 1, y + h - 3), new(ridgeX, y + h - 3));

        // Fileiras horizontais de telhas nas duas águas
        for (int r = 0; r < courses; r++)
        {
            float t = (float)r / courses;
            float ty = Mathf.Lerp(y + 13f, y + h - 4f, t);
            c.DrawLine(new Vector2(x, ty), new Vector2(ridgeX - 2, ty - 4f), mortar, 1f);
            c.DrawLine(new Vector2(x, ty - 1f), new Vector2(ridgeX - 2, ty - 5f), ridge.Darkened(0.18f), 1f);

            c.DrawLine(new Vector2(ridgeX + 2, ty - 4f), new Vector2(x + w, ty), mortar, 1f);
            c.DrawLine(new Vector2(ridgeX + 2, ty - 5f), new Vector2(x + w, ty - 1f), ridge.Darkened(0.28f), 1f);
        }

        // Borda inferior do beiral
        c.DrawLine(new Vector2(x - 1, y + h - 3), new Vector2(x + w + 1, y + h - 3), mortar, 2f);

        // Cumeeira central e pontas arrebitadas
        R(c, ridgeX - 2, y, 4, h - 2, Contorno);
        R(c, ridgeX - 1, y + 1, 2, h - 4, ridge);
        c.DrawLine(new Vector2(x - 1, y + h - 3), new Vector2(x - 4, y + h - 6), ridge, 2f);
        c.DrawLine(new Vector2(x + w + 1, y + h - 3), new Vector2(x + w + 4, y + h - 6), ridge, 2f);
    }
}