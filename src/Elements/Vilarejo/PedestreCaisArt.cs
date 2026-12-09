using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

/// <summary>Clothes and gait for the residents moving around the Cais.</summary>
public static class PedestreCaisArt
{
    private readonly record struct Outfit(Color Cloth, Color Trim, Color Sash, Color Skin, Color Hair);
    private static readonly Color Boot = new("#2b2420");
    private static readonly Color Sole = new("#664e3b");
    private static readonly Outfit Indigo = new(new("#526f87"), new("#91a5ac"), new("#ba8a55"), new("#c99e79"), new("#352922"));
    private static readonly Outfit Plum = new(new("#895c71"), new("#b98c93"), new("#d4b184"), new("#c88e6b"), new("#302820"));
    private static readonly Outfit Olive = new(new("#67734b"), new("#acb074"), new("#ae844e"), new("#b98265"), new("#584135"));
    private static readonly Outfit Teal = new(new("#4d8581"), new("#86a59a"), new("#c19860"), new("#d9a880"), new("#38312a"));

    public static void Draw(CanvasItem c, int variant, Vector2 direction, float stride,
        GenteAtividade atividade = GenteAtividade.Idle, float tempo = 0f)
    {
        int kind = variant % 4;
        var o = kind switch { 1 => Plum, 2 => Olive, 3 => Teal, _ => Indigo };
        bool side = Mathf.Abs(direction.X) > Mathf.Abs(direction.Y);
        bool back = !side && direction.Y < 0f;
        bool carrying = kind == 2;
        int swing = Mathf.RoundToInt(stride * 2.6f);
        int bob = Mathf.Abs(swing) > 1 ? -1 : 0;
        int resp = Mathf.Abs(swing) <= 1 ? GentePoseArt.Respira(tempo, GentePoseArt.Fase(o.Cloth), atividade == GenteAtividade.Rest ? 1.1f : 1.9f) : 0;
        var seam = o.Cloth.Darkened(0.27f);

        GentePoseArt.Contato(c, 0, 0, 5);
        if (side && direction.X < 0f) c.DrawSetTransform(Vector2.Zero, 0, new Vector2(-1, 1));

        if (side)
        {
            Leg(c, -4 - swing, -8 + bob + resp, 7 + Mathf.Max(0, swing) - resp, seam);
            Leg(c, 1 + swing, -9 + bob + resp, 8 + Mathf.Max(0, -swing) - resp, Sole);
        }
        else
        {
            Leg(c, -5, -8 + bob - swing + resp, 7 - resp, seam);
            Leg(c, 2, -8 + bob + swing + resp, 7 - resp, Sole);
        }

        float y = bob + resp;
        if (side)
        {
            R(c, -5, y - 24, 11, 16, Contorno);
            R(c, -4, y - 24, 9, 14, o.Cloth);
            R(c, -4, y - 23, 2, 13, seam);
            R(c, 0, y - 22, 4, 2, o.Trim);
            R(c, -4, y - 14, 9, 2, o.Sash);
            R(c, 1 + (carrying ? 1 : swing), y - 20, 4, 8, seam);
            R(c, 2 + (carrying ? 1 : swing), y - 13, 3, 3, o.Skin);
        }
        else
        {
            Polygon(c, Contorno, new(-7, y - 23), new(-3, y - 26), new(3, y - 26),
                new(7, y - 23), new(8, y - 8), new(-8, y - 8));
            R(c, -6, y - 22, 12, 13, o.Cloth);
            R(c, -7, y - 11, 14, 2, seam);
            R(c, -6, y - 15, 12, 2, o.Sash);
            if (back)
            {
                R(c, -1, y - 24, 2, 8, seam);
                R(c, -4, y - 24, 8, 1, o.Trim);
            }
            else
            {
                c.DrawLine(new Vector2(-4, y - 24), new Vector2(1, y - 19), o.Trim, 2f);
                c.DrawLine(new Vector2(4, y - 24), new Vector2(-1, y - 17), o.Trim, 2f);
                R(c, 4, y - 21, 1, 6, seam);
            }

            Sleeve(c, -9, y - 22 - swing, o, seam);
            Sleeve(c, 5, y - 22 + swing, o, seam);
        }

        Head(c, y, side, back, o, kind);
        if (carrying) Basket(c, side ? 8 : -8, y - 9);
        if (atividade == GenteAtividade.Patrol)
        {
            R(c, side ? 7 : 10, y - 38, 2, 38 - y, MadeiraEscura);
            R(c, side ? 7 : 10, y - 39, 2, 2, Ferro);
        }
        if (side) c.DrawSetTransform(Vector2.Zero);
        GentePoseArt.Balao(c, 0, y - 41, atividade, tempo);
    }

    private static void Leg(CanvasItem c, float x, float y, float height, Color tone)
    {
        R(c, x, y, 4, height, Boot);
        R(c, x + 1, y + 1, 2, height - 2, tone);
        R(c, x, y + height - 1, 5, 2, Boot);
        R(c, x + 2, y + height, 3, 1, Sole);
    }

    private static void Sleeve(CanvasItem c, float x, float y, Outfit o, Color seam)
    {
        R(c, x, y, 4, 8, seam);
        R(c, x + 1, y + 1, 3, 5, o.Cloth);
        R(c, x + 1, y + 6, 3, 1, o.Trim);
        R(c, x + 1, y + 7, 2, 2, o.Skin);
    }

    private static void Head(CanvasItem c, float y, bool side, bool back, Outfit o, int kind)
    {
        R(c, -4, y - 33, 9, 8, Contorno);
        R(c, -3, y - 32, 7, 6, back ? o.Hair : o.Skin);
        R(c, -4, y - 34, 9, 5, o.Hair);
        R(c, -3, y - 34, 6, 1, o.Hair.Lightened(0.18f));
        if (side)
        {
            R(c, -3, y - 29, 3, 3, o.Hair);
            R(c, 3, y - 30, 3, 2, o.Skin);
            R(c, 3, y - 30, 1, 1, Contorno);
        }
        else if (!back)
        {
            R(c, -2, y - 29, 1, 1, Contorno);
            R(c, 2, y - 29, 1, 1, Contorno);
            R(c, 0, y - 27, 2, 1, o.Skin.Darkened(0.2f));
        }

        if (kind == 1)
        {
            R(c, side ? -5 : 0, y - 37, 5, 4, o.Hair);
            R(c, side ? -5 : 0, y - 34, 5, 1, o.Sash);
        }
        if (kind == 3)
            R(c, -5, y - 33, 10, 2, o.Trim);
    }

    private static void Basket(CanvasItem c, float x, float y)
    {
        R(c, x - 3, y - 4, 7, 7, MadeiraEscura);
        R(c, x - 2, y - 3, 5, 4, Palha);
        R(c, x - 1, y - 2, 1, 4, TabuaEscura);
        R(c, x + 1, y - 2, 1, 4, TabuaEscura);
        R(c, x - 2, y, 5, 1, Tabua);
    }
}
