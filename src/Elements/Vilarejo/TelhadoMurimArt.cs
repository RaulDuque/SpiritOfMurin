using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class TelhadoMurimArt
{
    internal static void TelhadoMurim(CanvasItem c, float x, float y, float w, float h, bool red)
    {
        float peak = Mathf.Max(6, h * 0.34f);
        var body = red ? Telha : InkRoof;
        var edge = red ? Telha2 : BlueTile;
        var crest = red ? TelhaVermelha : JadeTile;
        Polygon(c, SombraForte, new(x + 4, y + h - 6), new(x + w + 4, y + h - 6),
            new(x + w + 7, y + h + 6), new(x + 8, y + h + 6));
        Polygon(c, Contorno, new(x + 15, y + 1), new(x + w - 15, y + 1),
            new(x + w - 9, y + peak + 3), new(x + w + 3, y + h - 7),
            new(x + w - 1, y + h - 1), new(x + 1, y + h - 1), new(x - 3, y + h - 7),
            new(x + 8, y + peak + 3));
        Polygon(c, body, new(x + 16, y + 3), new(x + w - 16, y + 3),
            new(x + w - 10, y + peak + 4), new(x + w - 1, y + h - 5),
            new(x + 1, y + h - 5), new(x + 9, y + peak + 4));
        for (float k = 12; k < w - 11; k += 6)
        {
            float spread = (k / w - 0.5f) * 13;
            c.DrawLine(new Vector2(x + k - spread, y + 5), new Vector2(x + k, y + h - 6), edge, 2);
            R(c, x + k, y + h - 6, 4, 2, crest);
            float band = y + 8 + (Mathf.FloorToInt(k / 6) % 3) * 2;
            if (band < y + h - 8) R(c, x + k - spread * 0.65f, band, 3, 1, crest);
        }
        R(c, x + 13, y, w - 26, 4, Contorno);
        R(c, x + 15, y, w - 30, 2, crest);
        R(c, x - 3, y + h - 9, 8, 2, crest);
        R(c, x + w - 5, y + h - 9, 8, 2, crest);
    }
}
