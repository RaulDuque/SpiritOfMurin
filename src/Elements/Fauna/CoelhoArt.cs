using Godot;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The Coelho de Campo's drawing (T07, element standard): body, head, tail and the <b>ears</b> — laid back while it
/// grazes, raised when it hears you, always at the back of the head for the side it faces; the body <b>crouches</b>
/// (lower, wider) in the instant before it dashes off; it stretches while running; and it <b>dives</b> into the burrow
/// (shrinking into the hole, with a puff of dust) instead of vanishing.
/// <b>Where to change it:</b> colours in the constants below; the ears in <see cref="Ears"/>; the crouch and the run in
/// <see cref="Draw"/>; the dive in <see cref="Dive"/>. How long the dive takes is in
/// <c>assets/data/plains/plains_fauna.json</c> (<c>rabbit_dive_seconds</c>); hearing and speed in
/// <c>assets/data/plains/RabbitTuning.tres</c>; the behaviour in <c>src/Creatures/RabbitBrain.cs</c>.
/// T08i, the <b>Coelho Lunar</b>: the colours <see cref="LunarFur"/>, <see cref="LunarFurLight"/>, <see cref="LunarBelly"/>,
/// <see cref="LunarEarIn"/>; the moon glow in <see cref="Brilho"/> (<see cref="LunarGlow"/>); how wary and fast it is and how
/// much it glows: <c>assets/data/plains/plains_coelho.json</c>.
/// </summary>
public static class CoelhoArt
{
    /// <summary>Colours: outline, fur, light fur, belly, inside of the ear, eye, shadow, dust.</summary>
    public static readonly Color Outline = new("#16140f"), Fur = new("#8a7a5e"), FurLight = new("#b8a98a"), Belly = new("#d8ccb0"),
        EarIn = new("#c99a8a"), Eye = new("#16140f"), Shadow = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f), DustC = new("#b9a77a");

    /// <summary>T08i, the Coelho Lunar: silver-white fur, its light, belly, inside of the ear, and the moon glow round it.</summary>
    public static readonly Color LunarFur = new("#c9d2dc"), LunarFurLight = new("#eef3f8"), LunarBelly = new("#ffffff"), LunarEarIn = new("#d9b8cc"), LunarGlow = new("#cfe6ff");

    // the colours for this rabbit (the common or the lunar one)
    private static (Color Fur, Color Light, Color Belly, Color EarIn) Pal(Rabbit r) => r.Lunar ? (LunarFur, LunarFurLight, LunarBelly, LunarEarIn) : (Fur, FurLight, Belly, EarIn);

    /// <summary>T08i: the Coelho Lunar's moon glow — a soft halo and two glints, stronger at dusk and at night (<c>plains_coelho.json</c> → <c>glow_*</c>).</summary>
    public static void Brilho(CanvasItem c, float glow, float t)
    {
        if (glow <= 0) return;
        c.DrawCircle(new Vector2(0, -5), 10, new Color(LunarGlow, 0.18f * glow));
        c.DrawCircle(new Vector2(0, -5), 6, new Color(LunarGlow, 0.22f * glow));
        for (int i = 0; i < 2; i++)
        {
            float a = t * 1.7f + i * 3.1f, k = Mathf.Max(0, Mathf.Sin(a));
            if (k > 0.7f) R(c, Mathf.Cos(a) * 7, -6 + Mathf.Sin(a * 1.3f) * 4, 1, 1, new Color(1, 1, 1, (k - 0.7f) / 0.3f * glow));
        }
    }

    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);

    /// <summary>Draws the rabbit <paramref name="r"/> on itself (local pixels, origin at its feet).</summary>
    public static void Draw(Rabbit r)
    {
        if (r.DiveLeft > 0) { Dive(r); return; }
        if (!r.Brain.Visible) return;
        int s = r.Brain.Facing.X < 0 ? -1 : 1;
        var st = r.Brain.State;
        if (st == RabbitState.Sleep) { Dormindo(r, s); return; } // T13
        bool running = st is RabbitState.Dash1 or RabbitState.Dash2, crouch = st == RabbitState.Alert;
        bool hop = r.Velocity.LengthSquared() > 1 && !running;
        float t = r.AnimTime;
        float lift = hop ? -Mathf.Abs(Mathf.Sin(t * 14f)) * 2 : 0;
        float stretch = running ? 3 : 0;
        // the crouch before the dash: lower and a little wider (the "it is about to run" frame)
        float low = crouch ? 2 : 0, wide = crouch ? 1 : 0;
        R(r, -6, -1, 12, 3, Shadow);
        if (r.Lunar) Brilho(r, r.Glow, t); // T08i
        var (fur, furLight, belly, earIn) = Pal(r);
        float bx = -5 - stretch / 2 - wide / 2, by = -7 + lift + low;
        float bw = 10 + stretch + wide, bh = 7 - low * 0.5f;
        if (r is IModeloDaFauna desenho)
        {
            var m = desenho.Modelo;
            float escalaX = bw / 10f, escalaY = bh / 7f;
            m.Corpo.Pintar(r,m.Pal,s,dy:lift,sx:escalaX,sy:escalaY,flash:r.HitFlash*3);
            var orelhas = r.Brain.EarsUp ? m.Detalhe : m.Terceira;
            orelhas.Pintar(r,m.Pal,s,dy:lift,sx:escalaX,sy:escalaY);
            return;
        }
        R(r, bx - 1, by - 1, bw + 2, bh + 2, Outline);
        R(r, bx, by, bw, bh, fur); R(r, bx, by + bh - 2, bw, 2, belly); R(r, bx + (s > 0 ? 0 : bw - 2), by + 1, 2, 2, furLight);
        float hx = s > 0 ? bx + bw - 3 : bx - 4, hy = by - 3 + low * 0.5f;
        R(r, hx - 1, hy - 1, 8, 7, Outline); R(r, hx, hy, 6, 5, fur);
        R(r, hx + (s > 0 ? 4 : 1), hy + 1, 1, 1, Eye);
        Ears(r, hx, hy, s, r.Brain.EarsUp);
        R(r, s > 0 ? bx - 2 : bx + bw, by + 1, 2, 2, belly);
        if (r.HitFlash > 0) R(r, bx, by, bw, bh, new Color(1, 1, 1, r.HitFlash * 3));
    }

    /// <summary>
    /// T13, asleep at the burrow's mouth: a low round ball (lower and shorter than grazing), the head tucked in front, the
    /// ears flat along the back, the eye a closed line, a 1 px slow breath and, now and then, a faint "z". During the first
    /// <c>sono.settle_seconds</c> it is only lying down (eye still open).
    /// </summary>
    public static void Dormindo(Rabbit r, int s)
    {
        var rule = r.Brain.SleepRule;
        float t = r.AnimTime, breath = SonoArt.Inspira(t, rule, r.Variation * 0.13f);
        bool asleep = SonoArt.Dormindo(r.Brain.StateTime);
        R(r, -6, -1, 12, 3, Shadow);
        if (r.Lunar) Brilho(r, r.Glow * 0.5f, t);
        var (fur, furLight, belly, earIn) = Pal(r);
        float bw = 9, bh = 4 + breath, bx = -5, by = -bh - 1;
        if (r is IModeloDaFauna desenho)
        {
            var m = desenho.Modelo;
            m.Corpo.Pintar(r, m.Pal, s, dy: 2 - breath, sx: 0.9f, sy: 0.6f + breath * 0.06f, flash: r.HitFlash * 3);
            m.Terceira.Pintar(r, m.Pal, s, dy: 2 - breath, sx: 0.9f, sy: 0.6f);
        }
        else
        {
            R(r, bx - 1, by - 1, bw + 2, bh + 2, Outline);
            R(r, bx, by, bw, bh, fur); R(r, bx + 1, by, bw - 2, 1, furLight); R(r, bx + 1, by + bh - 1, bw - 2, 1, belly);
            // the head tucked low against the front of the ball
            float hx = s > 0 ? bx + bw - 3 : bx - 2, hy = by + 1;
            R(r, hx - 1, hy - 1, 6, 5, Outline); R(r, hx, hy, 4, 3, fur);
            if (asleep) SonoArt.OlhoFechado(r, hx + (s > 0 ? 2 : 0), hy + 1, Eye);
            else R(r, hx + (s > 0 ? 3 : 0), hy + 1, 1, 1, Eye);
            // the ears laid flat along the back, toward the tail
            float ex = s > 0 ? bx + 1 : bx + bw - 6;
            R(r, ex - 1, by - 2, 7, 3, Outline); R(r, ex, by - 1, 5, 1, fur); R(r, ex + (s > 0 ? 3 : 1), by - 1, 1, 1, earIn);
            R(r, s > 0 ? bx - 1 : bx + bw - 1, by + 1, 2, 2, belly); // the tail
            if (r.HitFlash > 0) R(r, bx, by, bw, bh, new Color(1, 1, 1, r.HitFlash * 3));
        }
        if (asleep) SonoArt.Zzz(r, new Vector2(s > 0 ? 3 : -6, -11), t, rule, s, r.Variation * 0.29f);
    }

    /// <summary>The ears: raised (the tell) at the back of the head for the side it faces, or laid back along the body.</summary>
    public static void Ears(Rabbit r, float hx, float hy, int s, bool up)
    {
        if (up)
        {
            // facing right the head's back is its left side (hx+1, hx+3); facing left, its right side (hx+2, hx+4)
            float e = s > 0 ? hx + 1 : hx + 2;
            R(r, e - 1, hy - 7, 4, 7, Outline); R(r, e + 1, hy - 8, 4, 8, Outline);
            var (fur, furLight, _, earIn) = Pal(r);
            R(r, e, hy - 6, 2, 6, fur); R(r, e + 2, hy - 7, 2, 7, furLight); R(r, s > 0 ? e + 2 : e, hy - 6, 1, 4, earIn);
        }
        else
        {
            float ex = s > 0 ? hx - 4 : hx + 4;
            var (fur, _, _, earIn) = Pal(r);
            R(r, ex - 1, hy - 1, 8, 4, Outline); R(r, ex, hy, 6, 2, fur); R(r, ex + 1, hy, 3, 1, earIn);
        }
    }

    /// <summary>The dive: the body shrinks down into the burrow's mouth, a little dust puffs out.</summary>
    public static void Dive(Rabbit r)
    {
        float k = 1 - r.DiveLeft / Mathf.Max(0.01f, FaunaSettings.Current.RabbitDiveSeconds); // 0 → 1
        Vector2 hole = r.ToLocal(r.BurrowAt);
        float w = Mathf.Round(10 * (1 - k)), h = Mathf.Round(6 * (1 - k));
        Vector2 at = hole * k + new Vector2(0, -3 * (1 - k));
        R(r, hole.X - 4, hole.Y - 1, 8, 3, new Color(0.13f, 0.1f, 0.07f, 0.9f)); // the burrow's mouth
        if (w >= 1 && h >= 1) { R(r, at.X - w / 2 - 1, at.Y - h - 1, w + 2, h + 2, Outline); R(r, at.X - w / 2, at.Y - h, w, h, r is IModeloDaFauna desenho ? desenho.Modelo.Pal[2] : Pal(r).Fur); }
        for (int i = 0; i < 4; i++)
        {
            float a = i * 1.6f, d = 3 + k * 7;
            R(r, hole.X + Mathf.Cos(a) * d, hole.Y - 2 - k * 4 + Mathf.Sin(a) * 2, 2, 2, new Color(DustC, 1 - k));
        }
    }
}
