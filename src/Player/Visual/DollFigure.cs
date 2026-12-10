using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>What the figure holds and how the Ki lights it this frame.</summary>
public struct DollHold
{
    /// <summary>The weapon's or tool's layer (null with empty hands; for an item with no drawing the registry gives the current drawing or a generic blade, see <see cref="CamadasArma.Resolve"/>).</summary>
    public ICamadaArma? Layer;
    /// <summary>The item's colour (its rarity) and its rarity and material ids, for the layer.</summary>
    public ItemPalette Palette;
    /// <summary>The Reforço de Ki's glow strength (0..1), whether it is the tool's own reinforcement, the clock, and the glow colours.</summary>
    public float Glow, Time;
    /// <summary>True while the tool's own reinforcement is on.</summary>
    public bool ToolGlow;
    /// <summary>The halo and the light colours of the Reforço.</summary>
    public Color Halo, Light;
}

/// <summary>
/// The live layers of the "Código" doll around its cached body picture, shared by the game and the offline board:
/// <see cref="Behind"/> (what the weapon shows on the body and the arms under the body) and <see cref="InFront"/> (the
/// arms over the body, with the weapon in the hand and the Ki's glow). Both fill a <see cref="PixelPainter"/>.
/// </summary>
public static class DollFigure
{
    /// <summary>The body's bob (px up) on the passing steps of the walk.</summary>
    public static int Bob(int frame) => frame is 1 or 3 ? 1 : 0;

    private static Vector2 BackHand(FighterPose f, bool moving)
    {
        var sh = BackShoulderOf(f);
        if (f.Profile)
        {
            float opp = -f.WalkCycle * 5.5f;
            return new Vector2(sh.X + opp + (moving ? f.S * 1.5f : f.S * 2.5f), f.ShoulderY + 8.5f - Mathf.Abs(f.WalkCycle) * 1.2f);
        }
        return new Vector2(sh.X - f.Nx - f.Fx, f.ShoulderY + 9f - f.WalkCycle * 2.2f);
    }

    private static Vector2 BackShoulderOf(FighterPose f) => f.Profile
        ? new Vector2(f.LeanX + f.S * 2f, f.ShoulderY + 2f)
        : new Vector2(f.LeanX - f.Nx * 6, f.ShoulderY + 2);

    private static void BackArm(PixelPainter p, in DollAnchors a, in DollLook look)
    {
        var hand = BackHand(a.Pose, a.Pose.Moving);
        DollArms.Sleeve(p, look, a.BackShoulder, hand, true);
        DollArms.Hand(p, look, hand, true);
    }

    private static void FrontArm(PixelPainter p, in DollAnchors a, in DollLook look, in DollHold h)
    {
        var f = a.Pose;
        DollArms.Sleeve(p, look, a.Shoulder, f.Hand, false);
        if (h.Layer != null)
        {
            if (h.Glow > 0) ReinforceGlow(p, a, h);
            h.Layer.NaMao(p, a, h.Palette);
        }
        DollArms.Hand(p, look, f.Hand, false);
    }

    /// <summary>The arms under the body and what the weapon shows on it (a scabbard on the back).</summary>
    public static void Behind(PixelPainter p, in DollAnchors a, in DollLook look, in DollHold h)
    {
        h.Layer?.NoCorpo(p, a, h.Palette);
        if (a.Pose.Profile || a.Pose.Back) BackArm(p, a, look);
        if (a.Pose.Back) FrontArm(p, a, look, h);
    }

    /// <summary>The arms over the body: the free one (front view), then the one with the weapon.</summary>
    public static void InFront(PixelPainter p, in DollAnchors a, in DollLook look, in DollHold h)
    {
        if (a.Pose.Back) return;
        if (!a.Pose.Profile) BackArm(p, a, look);
        FrontArm(p, a, look, h);
    }

    /// <summary>A thing in the hand that has no drawing of its own: a plain blade in the item's colour, with a guard and a grip, so a new item never breaks the figure.</summary>
    public static void GenericBlade(PixelPainter p, FighterPose f, uint tint)
    {
        var t = Tone.Of(tint == 0 ? Tone.Rgb(0xD8D2C0) : tint);
        Vector2 hand = f.Hand, tip = f.Tip, d = (tip - hand).Normalized(), n = new(-d.Y, d.X);
        p.Line(hand.X - d.X * 2, hand.Y - d.Y * 2, hand.X + d.X * 2, hand.Y + d.Y * 2, DollArms.Col(Tone.Rgb(0x5C3A1E)), 2); // the grip
        Vector2 g = hand + d * 3;
        p.Line(g.X - n.X * 2, g.Y - n.Y * 2, g.X + n.X * 2, g.Y + n.Y * 2, DollArms.Col(t.Shade), 1);                         // the guard
        p.Line(g.X + d.X, g.Y + d.Y, tip.X, tip.Y, DollArms.Col(t.Base), 2);                                                  // the blade
        p.Line(g.X + d.X, g.Y + d.Y, tip.X, tip.Y, DollArms.Col(t.Light), 1);                                                 // its edge's light
    }

    private static void ReinforceGlow(PixelPainter p, in DollAnchors a, in DollHold h)
    {
        var weapon = h.Layer!;
        Vector2 hand = a.Hand, tip = a.Tip;
        float glow = h.Glow, pulse = 0.75f + 0.25f * Mathf.Sin(h.Time * 9f);
        Vector2 d = (tip - hand).Normalized();
        if (weapon.Curva)
        {
            Vector2 mid = weapon.Espinha(a, 0.55f);
            p.GlowLine(hand.X - d.X * 2, hand.Y - d.Y * 2, mid.X, mid.Y, new Color(h.Halo, 0.22f * glow * pulse), 5);
            p.GlowLine(mid.X, mid.Y, tip.X + d.X * 3, tip.Y + d.Y * 3, new Color(h.Halo, 0.22f * glow * pulse), 5);
            p.GlowLine(hand.X - d.X, hand.Y - d.Y, mid.X, mid.Y, new Color(h.Halo, 0.45f * glow * pulse), 3);
            p.GlowLine(mid.X, mid.Y, tip.X + d.X * 2, tip.Y + d.Y * 2, new Color(h.Halo, 0.45f * glow * pulse), 3);
        }
        else
        {
            p.GlowLine(hand.X - d.X * 2, hand.Y - d.Y * 2, tip.X + d.X * 3, tip.Y + d.Y * 3, new Color(h.Halo, 0.22f * glow * pulse), 5);
            p.GlowLine(hand.X - d.X, hand.Y - d.Y, tip.X + d.X * 2, tip.Y + d.Y * 2, new Color(h.Halo, 0.45f * glow * pulse), 3);
        }
        Vector2 n = new(-d.Y, d.X);
        if (h.ToolGlow)
        {
            float r = 3.5f + 0.8f * pulse;
            for (int k = 0; k < 6; k++)
            {
                float ang = k * Mathf.Pi / 3 + h.Time * 2f;
                Vector2 q = tip + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;
                p.GlowLine(tip.X, tip.Y, q.X, q.Y, new Color(h.Halo, 0.35f * glow * pulse), 3);
            }
            p.GlowLine(tip.X, tip.Y, tip.X, tip.Y, new Color(h.Light, 0.9f * glow), 2);
        }
        for (int k = 0; k < 3; k++)
        {
            float t = Mathf.PosMod(h.Time * 1.6f + k / 3f, 1f);
            Vector2 sp = weapon.Espinha(a, t) + n * (k % 2 == 0 ? 2 : -2);
            p.GlowLine(sp.X, sp.Y, sp.X, sp.Y, new Color(h.Light, glow * (1 - t * 0.6f)), 1);
        }
    }
}
