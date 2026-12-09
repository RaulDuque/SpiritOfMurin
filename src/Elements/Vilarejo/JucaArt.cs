using Godot;

namespace SpiritOfMurin.Elements;

public static class JucaArt
{
    private static readonly Color Outline = new("#302823"), Robe = new("#596d5b"),
        Hem = new("#879172"), Skin = new("#c79b74"), Basket = new("#aa8a54"),
        Rope = new("#d4bb80"), Water = new("#95b6ae");

    public static void Draw(Node2D canvas, int facing, int stride, bool working, bool lifted,
        GenteAtividade atividade = GenteAtividade.Idle, float tempo = 0f)
    {
        Vector2 P(float x, float y) => new(x * facing, y);
        canvas.DrawRect(new Rect2(-5, -1, 10, 1), new Color(0, 0, 0, 0.31f));
        canvas.DrawLine(P(-3, -7), P(-4 - stride, -1), Outline, 3);
        canvas.DrawLine(P(2, -7), P(4 + stride, -1), Outline, 3);
        bool rest = atividade == GenteAtividade.Rest;
        int lean = working ? (lifted ? 3 : 4) : 0; // ao erguer o balde recua 1 px (antecipacao)
        int headY = working ? -17 : -23;
        if (!working && stride == 0) headY += GentePoseArt.Respira(tempo, 0.7f, rest ? 1.1f : 1.9f);
        if (rest) headY += 2;
        canvas.DrawLine(P(-2, -8), P(lean, headY + 5), Outline, 10);
        canvas.DrawLine(P(-2, -9), P(lean, headY + 6), Robe, 8);
        canvas.DrawLine(P(-6, -9), P(3, -9), Hem, 2);
        canvas.DrawLine(P(-7, -17), P(-7, -9), Outline, 7);
        canvas.DrawLine(P(-7, -17), P(-7, -10), Basket, 5);
        canvas.DrawLine(P(-9, -14), P(-5, -14), Rope, 1);
        canvas.DrawCircle(P(lean, headY), 4, Outline);
        canvas.DrawCircle(P(lean + 1, headY + 1), 3, Skin);
        canvas.DrawLine(P(lean - 3, headY - 1), P(lean + 3, headY - 1), Hem, 2);
        GentePoseArt.Balao(canvas, lean * facing, headY - 7, atividade, tempo);
        if (!working) return;

        var grip = P(12, lifted ? -10 : -3);
        canvas.DrawLine(P(lean, headY + 5), grip, Robe, 4);
        canvas.DrawCircle(grip, 2, Skin);
        canvas.DrawLine(grip, grip + P(4, 3), Basket, 5);
        canvas.DrawLine(grip + P(1, 1), grip + P(5, 4), Rope, 1);
        if (lifted) canvas.DrawLine(grip + P(5, 5), grip + P(5, 9), Water, 1);
    }
}
