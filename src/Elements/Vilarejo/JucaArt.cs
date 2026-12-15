using Godot;

namespace SpiritOfMurin.Elements;

public static class JucaArt
{
    private static readonly Color Outline = new("#302823"), Robe = new("#596d5b"),
        Hem = new("#879172"), Skin = new("#c79b74"), Basket = new("#aa8a54"),
        Rope = new("#d4bb80"), Water = new("#95b6ae");

    public static void Draw(Node2D canvas, int facing, int stride, bool working, bool lifted,
        GenteAtividade atividade = GenteAtividade.Idle, float tempo = 0f, float cycle = -1, bool yielding = false)
    {
        Vector2 P(float x, float y) => new(Mathf.Round(x) * facing, Mathf.Round(y));
        float Ramp(float t) => Mathf.SmoothStep(0, 1, Mathf.Clamp(t, 0, 1));
        float bend = !working ? 0 : cycle < 0 ? 1 : Ramp(cycle / .72f) * (1 - Ramp((cycle - 3.6f) / .8f));
        float Lift(float t) => Ramp((t - 1.35f) / .75f) * (1 - Ramp((t - 2.95f) / .7f));
        float raise = cycle < 0 ? (lifted ? 1 : 0) : Lift(cycle);
        float weight = cycle < 0 ? raise : Lift(cycle - .15f);
        float bob = Mathf.Abs(stride) * .5f;
        float lean = bend * (5 - 2 * raise) + stride * .5f;
        float breath = stride == 0 ? GentePoseArt.Respira(tempo, .7f, 1.9f) : 0;
        float head = -24 + 7 * bend - bob + breath;
        float hip = -9 + 2 * bend - bob;
        void Stroke(Vector2 a, Vector2 b, Color c, int width) => canvas.DrawLine(a, b, c, width);
        canvas.DrawRect(new Rect2(-7, -1, 14, 2), new Color(0, 0, 0, .31f));
        for (int side = -1; side <= 1; side += 2)
        {
            var knee = P(side * 3 + 2 * bend, -5);
            var foot = P(side * (4 + stride), -1 - (stride * side > 0 ? 1 : 0));
            Stroke(P(side * 2, hip), knee, Outline, 3);
            Stroke(knee, foot, Outline, 3);
            Stroke(foot, foot + P(2,0), Rope, 1);
        }
        // The basket swings against the step and stays strapped to the shoulder.
        float bx = -7 + lean * .4f - stride * .55f, by = hip - 1 - bob;
        Stroke(P(bx, by - 10), P(bx, by), Outline, 8);
        Stroke(P(bx, by - 10), P(bx, by), Basket, 6);
        for (int j = 0; j < 4; j++) Stroke(P(bx - 3, by - 3*j), P(bx + 3, by - 3*j), Rope, 1);
        Stroke(P(bx - 1, by - 8), P(bx - 4, by - 17), Basket, 1);
        Stroke(P(-1, hip), P(lean, head + 5), Outline, 11);
        Stroke(P(-1, hip), P(lean, head + 5), Robe, 9);
        Stroke(P(lean - 3, head + 5), P(2, hip), Rope, 1);
        Stroke(P(-6, hip), P(4, hip), Hem, 2);
        canvas.DrawCircle(P(lean, head), 4, Outline);
        canvas.DrawCircle(P(lean + 1, head + 1), 3, Skin);
        Stroke(P(lean - 3, head - 1), P(lean + 3, head - 1), Hem, 2);
        Stroke(P(lean + 2, head + 1), P(lean + 3, head + 1), Outline, 1);
        GentePoseArt.Balao(canvas, lean * facing, head - 7, atividade, tempo);
        var shoulder = P(lean + 1, head + 6);
        var elbow = P(4 + 4 * bend - stride, head + 10 - raise * 3);
        var grip = P(Mathf.Lerp(5 - stride * 2, 12, bend),
            Mathf.Lerp(yielding ? -18 : hip - 1, -3 - 7 * raise, bend));
        Stroke(shoulder, elbow, Robe, 4);
        Stroke(elbow, grip, Hem, 3);
        canvas.DrawCircle(grip, 1.6f, Skin);
        if (!working) return;
        var trap = P(17, -2 - 7 * weight);
        Stroke(grip, trap, Rope, 1);
        Stroke(trap - P(3,0), trap + P(5,1), Outline, 6);
        Stroke(trap - P(3,0), trap + P(5,1), Basket, 4);
        for (int j = -2; j < 6; j += 3) Stroke(trap + P(j,-2), trap + P(j,2), Rope, 1);
        if (weight > .4f)
            for (int j = 0; j < 3; j++)
            {
                var drop = trap + P(3*j - 2, 3 + Mathf.PosMod(tempo * 11 + j * 2, 5));
                Stroke(drop, drop + Vector2.Down, Water, 1);
            }
    }
}
