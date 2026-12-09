using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;
using static SpiritOfMurin.Elements.VilarejoPessoasArt;

namespace SpiritOfMurin.Elements;

public static class TomeArt
{
    public static void Tome(CanvasItem c, float x, float y, bool sentado, Vector2? ponta, GenteAtividade atividade = GenteAtividade.Idle,
        float tempo = 0f, Vector2 direcao = default, float passo = 0f)
    {
        float lift = sentado ? 6 : 0;
        Pessoa(c, x, y - lift, new Roupa { Manto = new("#6a7a5a"), Sombra = new("#4a5a3e"), Chapeu = new("#c9b060"), Calca = new("#4a4030") }, atividade, tempo, direcao, passo);
        if (sentado) R(c, x - 4, y - 6, 10, 3, new Color("#4a4030"));
        if (ponta is { } tip) FishingLine(c, new Vector2(x + 8, y - lift - 20), tip);
    }

    public static void FishingLine(CanvasItem c, Vector2 hand, Vector2 p)
    {
        float sx = hand.X, sy = hand.Y;
        int steps = (int)Mathf.Max(Mathf.Abs(p.X - sx), Mathf.Abs(p.Y - sy));
        for (int i = 0; i <= steps; i++)
        {
            float k = steps == 0 ? 0 : (float)i / steps;
            R(c, sx + (p.X - sx) * k, sy + (p.Y - sy) * k - Mathf.Sin(k * Mathf.Pi) * 6, 1, 1, new Color("#8a6a3a"));
        }
        for (int i = 0; i < 22; i++) R(c, p.X, p.Y + i, 1, 1, new Color("#c9c4b0aa"));
        R(c, p.X - 1, p.Y + 22, 3, 2, new Color("#e8e2d0"));
    }
}
