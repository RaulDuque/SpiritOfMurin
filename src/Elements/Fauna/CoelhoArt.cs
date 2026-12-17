using Godot;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Elements;

/// <summary>11C · Field and Lunar share joints. Atlas specimens keep their matrices.</summary>
public static class CoelhoArt
{
    private static readonly Color Shadow = new(8/255f,10/255f,8/255f,.35f), DustC = new("#b9a77a"), LunarGlow = new("#cfe6ff");
    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);

    public static void Draw(Rabbit r)
    {
        if (r is IModeloDaFauna atlas) { Atlas(r, atlas); return; }
        bool dive = r.DiveLeft > 0;
        if (!r.Brain.Visible && !dive) return;
        float duration = Mathf.Max(.01f, FaunaSettings.Current.RabbitDiveSeconds);
        float sub = dive ? Mathf.Clamp(1 - r.DiveLeft / duration, 0, 1) : 0;
        Vector2 toHole = dive ? r.BurrowAt - r.GlobalPosition : Vector2.Zero;
        // A timeout can hide a blocked rabbit far from its burrow. Never draw it across the gap.
        bool mouth = dive && toHole.LengthSquared() <= 16;
        Vector2 offset = mouth ? (toHole * sub).Round() : Vector2.Zero;
        bool sleep = r.Brain.State == RabbitState.Sleep;
        bool closed = sleep && SonoArt.Dormindo(r.Brain.StateTime);
        float breath = sleep ? -SonoArt.Inspira(r.AnimTime, r.Brain.SleepRule, r.Variation * .13f) : 0;
        float alert = r.Brain.State == RabbitState.Alert
            ? Mathf.Clamp(r.Brain.StateTime / Mathf.Max(.01f, r.Tuning.AlertTime), 0, 1) : 0;
        Desenhar(r, r.Brain.State, r.Lunar, r.ArtSide, r.AnimTime, r.HopPhase, r.Hopping,
            alert, sub, offset, closed, breath, r.Glow, r.HitFlash);
        if (closed) SonoArt.Zzz(r, new Vector2(r.ArtSide * 4, -12), r.AnimTime, r.Brain.SleepRule, r.ArtSide, r.Variation * .29f);
        if (mouth && sub < .65f && FaunaAmbiente.Dry(r.ArtTerrain, r.GlobalPosition))
            for (int i = -1; i <= 1; i += 2)
                R(r, toHole.X + i * (5 + sub * 6), toHole.Y - 2 - sub * 4, 2, 1, new Color(DustC, .65f - sub));
    }

    internal static void Carcaca(CanvasItem c, bool lunar) =>
        Desenhar(c, RabbitState.Dead, lunar, 1, 0, 0, false, 0, 0, Vector2.Zero, true, 0, 0, 0);

    private static void Desenhar(CanvasItem c, RabbitState state, bool lunar, int side, float t,
        float u, bool hop, float alert, float sub, Vector2 offset, bool closed, float breath, float glow, float flash)
    {
        var g = FaunaPixel.Small(false, lunar, side);
        bool dead = state == RabbitState.Dead, rest = dead || state == RabbitState.Sleep;
        bool pause = state == RabbitState.Pause, dive = state == RabbitState.Hidden;
        bool dash = state is RabbitState.Dash1 or RabbitState.Dash2;
        float a = t * 3.1f;
        float grazing = state == RabbitState.Graze && !hop ? Mathf.Clamp(.6f + Mathf.Sin(t * 1.45f), 0, 1) : 0;
        // The brain changes to Dash one tick before it supplies movement.
        bool ready = dash && !hop && u == 0;
        float up = pause || ready ? 1 : Mathf.Min(1, alert * 3);
        float power = dash ? 1 : .58f;
        float load = hop ? Mathf.Max(0, 1 - Mathf.Abs(u - .1f) * 6) : pause || ready ? .6f : Mathf.Max(0, (alert - .55f) * 2);
        float stretch = hop ? power * Mathf.Max(0, 1 - Mathf.Abs(u - .49f) * 2.9f) : 0;
        float land = hop ? Mathf.Max(0, 1 - Mathf.Abs(u - .72f) * 6) : 0;
        float rise = hop && u > .27f && u < .69f ? Mathf.Sin((u - .27f) * Mathf.Pi / .42f) * (lunar ? 5 : 4.65f) * power : 0;
        if (!rest && !hop && !dive) breath = .6f * Mathf.Sin(a);
        float hip = -4 - stretch * (lunar ? 2.96f : 2.66f);
        float back = (dead ? -3 : rest ? -4 : -7) + 2 * load - rise + breath - land * 2;
        float shoulder = (lunar ? 4 : 3.66f) + stretch * 3;
        float front = (rest ? -4 : -7) - up * 2 + load * 2 - rise + land * 2 + breath + (dive ? 2 : 0);
        float radius = (8 - rise * .6f) * (1 - sub);
        if (!dead && radius > 0) c.DrawRect(new Rect2(-Mathf.Round(radius), -1, 2 * Mathf.Round(radius), 3), Shadow);
        void Patas(bool near)
        {
            float kick = hop ? power * Mathf.Max(0, 1 - Mathf.Abs(u - .38f) * 3.6f) : 0;
            float reach = hop ? Mathf.Max(0, 1 - Mathf.Abs(u - .62f) * 4) : 0;
            float knee = hip + 3 - kick * 3, heel = hip - 2 - kick * (lunar ? 6 : 5.66f);
            float ground = -1 - rise - (near ? 0 : 1);
            float toe = heel + 5 - kick * 7 + (near ? 0 : 2);
            float wrist = shoulder - 1 + reach * 4 + (near ? 0 : 2);
            float fy = ground - (hop ? Mathf.Max(0, Mathf.Sin(Mathf.Tau * (u - .06f))) * 2 : 0);
            float hy = ground - land * 3;
            if (rest) { toe = hip + (dead ? -5 : 4); wrist = shoulder + 2; }
            g.Line(hip, back, knee, back + 3, near ? 3 : 1, 3);
            g.Line(knee, back + 3, heel, hy - 2, near ? 2 : 1, 2);
            g.Line(heel, hy - 2, toe, hy, near ? 4 : 1, 2);
            g.Dot(toe, hy, near ? 5 : 2, 3);
            g.Line(shoulder, front, wrist, fy - 2, near ? 4 : 1, 2);
            g.Line(wrist, fy - 2, wrist + 2, fy, near ? 5 : 2);
            g.Dot(wrist + 1, fy, near ? 6 : 2, 2);
        }

        Patas(false);
        g.Oval(hip - 5, back + 1, 2, 2, 5);
        g.Dot(hip - 6, back, 6, 2);
        int span = Mathf.RoundToInt(shoulder - hip);
        for (int j = 0; j <= span; j++)
        {
            float v = (float)j / span, y = Mathf.Lerp(back, front, v) - 1.4f * Mathf.Sin(Mathf.Pi * v);
            g.Dot(hip + j, y - 3, 3, 1, 7);
            g.Dot(hip + j, y - 3, FaunaAmbiente.Rim && j < 5 ? 67 : 4);
            g.Dot(hip + j, y + 3, 5);
        }
        g.Oval(shoulder, front, 3, 4, 4);
        g.Oval(shoulder + 1, front + 2, 2, 2, 5);
        Patas(true);
        g.Oval(hip, back, 4, rest ? 3 : 5, 2);
        g.Oval(hip, back - 1, 4, rest ? 2 : 4, 3);
        g.Oval(hip - 1, back - 3, 2, 1, 4);
        g.Line(hip + 1, back - 2, hip + 3, back, 4);
        g.Dot(hip + 1, back + 2, 5, 2);
        float hx = shoulder + 3 - up * 2;
        float head = rest ? -4 : Mathf.Lerp(front - 4 - up * 2 + stretch * 2, -5 + Mathf.Sin(a * 2) * .55f, grazing);
        for (int j = 0; j < 2; j++)
        {
            float idle = .3f + j * .34f + .12f * Mathf.Sin(a * .61f + j * 2);
            float lift = rest || dive ? 0 : hop ? .06f : Mathf.Lerp(idle, .97f, Mathf.Clamp(up * (1 + j * .28f), 0, 1));
            float ex = hx - 1 + j * 2, ey = head - 2;
            float tx = ex - (1 - lift) * 8 + (j == 1 ? 2 : -2), ty = ey - 2 - lift * 8;
            float mx = (ex + tx) * .5f - j, my = (ey + ty) * .5f;
            g.Line(ex, ey, mx, my, j == 1 ? 4 : 2, 3);
            g.Line(mx, my, tx, ty, j == 1 ? 4 : 2, 3);
            g.Line(ex, ey, mx, my, 7);
            g.Line(mx, my, tx, ty, 7);
            g.Dot(tx + 1, ty, j == 1 ? 5 : 3);
        }
        g.Oval(hx, head, 4, 3, 4);
        g.Oval(hx - 1, head + 1, 3, 2, 5);
        g.Oval(hx + 3, head + 1, 2, 1, 5);
        g.Dot(hx + 5, head + 1 + (rest || hop ? 0 : Mathf.Sin(a * 3) * .65f), 0);
        g.Dot(hx + 1, head - 1, 0, 2, closed ? 1 : 2);
        if (!closed) g.Dot(hx + 2, head - 1, lunar ? 58 : 6);
        if (grazing > .82f) g.Line(hx + 4, head + 2, hx + 7, head + 1 + Mathf.Sin(a), 68);
        if (!rest) { g.Dot(hx - 2, head - 2, 5, 2); g.Dot(hip - 2, back - 3, 5, 2); }
        if (lunar)
        {
            g.Line(hip - 2, back - 3, hip, back - 1, 5);
            g.Dot(hip + 1, back - 2, 6);
            if (!dead) g.Line(hip, back - 5, hip + 3, back - 4, 56);
            if (hop && rise > 0)
                R(c, side * (hip - 5) - (side < 0 ? 3 : 0), back - 5, 3, 1, new Color(LunarGlow, Mathf.Min(.8f, glow + .18f)));
        }
        g.Paint(c, flash, offset.X, offset.Y + Mathf.Round(sub * 20), dive ? Mathf.RoundToInt(offset.Y) : 68);
        if (lunar && !closed && !dive && glow > 0)
            R(c, side * Mathf.Round(hx + 2) - (side < 0 ? 1 : 0), head - 1, 1, 1,
                new Color(LunarGlow, Mathf.Clamp(glow, 0, 1)));
    }

    private static void Atlas(Rabbit r, IModeloDaFauna atlas)
    {
        int s = r.Brain.Facing.X < 0 ? -1 : 1;
        var m = atlas.Modelo;
        var st = r.Brain.State;
        if (r.DiveLeft > 0)
        {
            float scale = r.DiveLeft / Mathf.Max(.01f, FaunaSettings.Current.RabbitDiveSeconds);
            m.Corpo.Pintar(r, m.Pal, s, sx: scale, sy: scale);
            return;
        }
        if (!r.Brain.Visible) return;
        R(r, -6, -1, 12, 3, Shadow);
        if (st == RabbitState.Sleep)
        {
            float breath = SonoArt.Inspira(r.AnimTime, r.Brain.SleepRule, r.Variation * .13f);
            m.Corpo.Pintar(r, m.Pal, s, dy: 2 - breath, sx: .9f, sy: .6f + breath * .06f, flash: r.HitFlash * 3);
            m.Terceira.Pintar(r, m.Pal, s, dy: 2 - breath, sx: .9f, sy: .6f);
            if (SonoArt.Dormindo(r.Brain.StateTime)) SonoArt.Zzz(r, new Vector2(s > 0 ? 3 : -6, -11), r.AnimTime, r.Brain.SleepRule, s, r.Variation * .29f);
            return;
        }
        bool run = st is RabbitState.Dash1 or RabbitState.Dash2;
        float lift = r.Velocity.LengthSquared() > 1 && !run ? -Mathf.Abs(Mathf.Sin(r.AnimTime * 14)) * 2 : 0;
        float sx = run ? 1.3f : st == RabbitState.Alert ? 1.1f : 1, sy = st == RabbitState.Alert ? 6f/7 : 1;
        m.Corpo.Pintar(r, m.Pal, s, dy: lift, sx: sx, sy: sy, flash: r.HitFlash * 3);
        (r.Brain.EarsUp ? m.Detalhe : m.Terceira).Pintar(r, m.Pal, s, dy: lift, sx: sx, sy: sy);
    }
}
