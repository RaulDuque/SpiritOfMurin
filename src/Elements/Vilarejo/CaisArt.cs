using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class CaisArt
{
    public static void Cais(CanvasItem c, float x, float y, float len, float w)
    {
        R(c, x, y - 1, len, w + 2, Contorno);
        for (float i = 0; i < len; i += 5) { R(c, x + i, y, Mathf.Min(4, len - i), w, Tabua); if (i + 4 < len) R(c, x + i + 4, y, 1, w, TabuaEscura); }
        for (float i = 8; i < len; i += 22) { R(c, x + i, y + w, 3, 5, MadeiraEscura); R(c, x + i, y - 4, 3, 4, MadeiraEscura); }
        for (int i = 2; i < len - 3; i += 5)
        {
            Color wood = i % 3 == 0 ? Madeira : Tabua;
            R(c, x + i, y + 4, 1, Mathf.Max(2, w - 8), wood);
            R(c, x + i, y + 2, 1, 1, MadeiraEscura);
            R(c, x + i, y + w - 3, 1, 1, MadeiraEscura);
        }
        if (len >= 30 && w >= 12)
        {
            var rope = new Color("#a48961");
            c.DrawArc(new Vector2(x + len * 0.52f, y + w - 7), 4, 0, Mathf.Tau, 12, MadeiraEscura, 2);
            c.DrawArc(new Vector2(x + len * 0.52f, y + w - 8), 3, 0, Mathf.Tau, 12, rope, 1);
        }
    }
}
