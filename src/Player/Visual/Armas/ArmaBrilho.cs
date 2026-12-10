using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Characters.Visual.Armas;

/// <summary>
/// What every hand-held layer of the "Código" style shares (Weapons Artist, C2): the blade's axis, the side the head of a tool or the
/// edge faces, and the rarity's gleam. All drawn live through the <see cref="PixelPainter"/>, so keep it a handful of shapes.
/// <para><b>The gleam by rarity</b> (the colour is the rarity's, from <c>assets/data/raridade.json</c>):</para>
/// <list type="bullet">
/// <item>comum: nothing;</item>
/// <item>incomum: a 1 px glint runs from the grip to the tip every ~3 s;</item>
/// <item>raro: the glint, a thin halo (3 px, 10%) and 1 spark beside the blade;</item>
/// <item>épico: the glint, a halo of 3 px at 18% and 2 sparks;</item>
/// <item>lendário: the glint, a pulsing halo of 5 px at 22%, 2 sparks and a star on the tip;</item>
/// <item>celestial: the glint, a halo of 5 px at 25%, the star and 3 motes orbiting the blade.</item>
/// </list>
/// While the Reforço de Ki lights the blade, the gleam is halved (the Ki's light wins).
/// <b>Where to change it:</b> the numbers in <see cref="Raridade"/>.
/// </summary>
public static class ArmaBrilho
{
    /// <summary>The rarity's step: 0 comum (or unknown) … 5 celestial.</summary>
    public static int Nivel(string rarity) => rarity switch
    {
        "incomum" => 1, "raro" => 2, "epico" or "épico" => 3, "lendario" or "lendário" => 4, "celestial" => 5, _ => 0,
    };

    /// <summary>The unit vector from the hand to the tip and its perpendicular (the blade's axis).</summary>
    public static (Vector2 D, Vector2 N) Eixo(in DollAnchors a)
    {
        Vector2 v = a.Tip - a.Hand;
        Vector2 d = v.LengthSquared() > 0.01f ? v.Normalized() : Vector2.Right;
        return (d, new Vector2(-d.Y, d.X));
    }

    /// <summary>
    /// The side (+1 / −1 along the axis' perpendicular) where a tool's head or a blade's edge goes: in a cut it leads the swing (odd cuts sweep
    /// one way, even cuts the other); otherwise it follows the profile's side, so the axe's head hangs the same way looking left or right.
    /// </summary>
    public static float Lado(in DollAnchors a) =>
        a.Estado.Acao == DollAcao.Corte && a.Estado.Corte > 0 ? (a.Estado.Corte % 2 == 1 ? 1f : -1f) : a.Pose.S < 0 ? -1f : 1f;

    /// <summary>
    /// The rarity's gleam on <paramref name="w"/> (call it after drawing the weapon: the glint goes over the blade). <paramref name="alem"/> is how far
    /// the drawing goes past the tip (the shovel's blade).
    /// </summary>
    public static void Raridade(PixelPainter p, ICamadaArma w, in DollAnchors a, in ItemPalette pal, float alem = 0f)
    {
        int nv = Nivel(pal.Rarity);
        if (nv == 0) return;
        float tm = a.Pose.Time, k = 1f - 0.5f * Mathf.Clamp(a.Estado.Reforco, 0f, 1f);
        Color c = DollArms.Col(pal.Tint == 0 ? Tone.Rgb(0xD8D2C0) : pal.Tint);
        Color luz = c.Lerp(Colors.White, 0.6f);
        var (d, n) = Eixo(a);
        Vector2 tip = a.Tip + d * alem;

        // the halo around the blade (under it: glow lines have no outline and are painted before the colours)
        if (nv >= 2)
        {
            float pulse = nv == 4 ? 0.8f + 0.2f * Mathf.Sin(tm * 3f) : 1f;
            float alpha = nv switch { 2 => 0.10f, 3 => 0.18f, 4 => 0.22f, _ => 0.25f } * pulse * k;
            Halo(p, w, a, tip, d, new Color(c, alpha), nv >= 4 ? 5 : 3);
        }

        // the glint running from the grip to the tip, every ~3 s (over the blade)
        float ph = Mathf.PosMod(tm + w.Id.Length * 0.37f, 3f);
        if (ph < 0.6f)
        {
            float s = Mathf.Lerp(0.15f, 1f, ph / 0.6f);
            Vector2 g = s >= 1f ? tip : w.Espinha(a, s);
            p.Rect(g.X, g.Y, 1, 1, new Color(luz, k));
        }

        // the sparks beside the blade
        int sparks = nv switch { 2 => 1, 3 or 4 => 2, _ => 0 };
        for (int i = 0; i < sparks; i++)
        {
            float t = Mathf.PosMod(tm * 0.7f + i / (float)sparks, 1f);
            Vector2 sp = w.Espinha(a, Mathf.Lerp(0.25f, 1f, t)) + n * (i % 2 == 0 ? 3 : -3);
            p.GlowLine(sp.X, sp.Y, sp.X, sp.Y, new Color(luz, 0.9f * (1f - t * 0.7f) * k), 1);
        }

        // the star on the tip (lendário and above)
        if (nv >= 4)
        {
            float st = (0.6f + 0.4f * Mathf.Sin(tm * 5f)) * k;
            Vector2 q = tip + d * 2;
            p.GlowLine(q.X - 1, q.Y, q.X + 1, q.Y, new Color(luz, 0.7f * st), 1);
            p.GlowLine(q.X, q.Y - 1, q.X, q.Y + 1, new Color(luz, 0.7f * st), 1);
            p.GlowLine(q.X, q.Y, q.X, q.Y, new Color(Colors.White, st), 1);
        }

        // three motes orbiting the blade (celestial)
        if (nv >= 5)
        {
            Vector2 mid = w.Espinha(a, 0.6f);
            for (int i = 0; i < 3; i++)
            {
                float ang = tm * 2.4f + i * Mathf.Tau / 3f;
                Vector2 m = mid + d * (Mathf.Cos(ang) * 7f) + n * (Mathf.Sin(ang) * 3.5f);
                p.GlowLine(m.X, m.Y, m.X, m.Y, new Color(luz, 0.9f * k), 1);
            }
        }
    }

    private static void Halo(PixelPainter p, ICamadaArma w, in DollAnchors a, Vector2 tip, Vector2 d, Color c, int wid)
    {
        Vector2 from = a.Hand + d * 2; // the grip stays clear
        Vector2 end = tip + d;
        if (w.Curva)
        {
            Vector2 mid = w.Espinha(a, 0.55f);
            p.GlowLine(from.X, from.Y, mid.X, mid.Y, c, wid);
            p.GlowLine(mid.X, mid.Y, end.X, end.Y, c, wid);
        }
        else p.GlowLine(from.X, from.Y, end.X, end.Y, c, wid);
    }
}
