using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class PosteLanternaArt
{
    public static Vector2 PosteLanterna(CanvasItem c, float x, float y, bool acesa)
    {
        R(c, x - 1, y - 34, 3, 36, Bambu); R(c, x, y - 34, 1, 36, BambuEscuro); R(c, x - 1, y - 26, 3, 1, BambuNo); R(c, x - 1, y - 14, 3, 1, BambuNo);
        R(c, x + 1, y - 34, 8, 2, BambuEscuro); R(c, x + 7, y - 32, 1, 3, Contorno);
        R(c, x + 4, y - 29, 7, 9, Contorno); R(c, x + 5, y - 28, 5, 7, Lanterna); R(c, x + 5, y - 27, 5, 1, new Color("#e8604a")); R(c, x + 5, y - 23, 5, 1, new Color("#a0301e")); R(c, x + 6, y - 20, 3, 1, Contorno);
        R(c, x - 3, y, 7, 2, SombraForte);
        var l = new Vector2(x + 7.5f, y - 24);
        if (acesa) { R(c, l.X - 2, l.Y - 4, 5, 7, LanternaClara); R(c, l.X - 1, l.Y - 3, 3, 5, new Color("#ffe0a0")); }
        R(c, x - 2, y - 5, 5, 2, BambuNo);
        R(c, x - 2, y - 3, 5, 1, BambuEscuro);
        R(c, x + 6, y - 27, 1, 5, acesa ? Parede : LanternaClara);
        R(c, x + 9, y - 27, 1, 5, new Color("#a43928"));
        return l;
    }
}
