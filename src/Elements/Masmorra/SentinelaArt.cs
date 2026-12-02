using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Combat;

namespace SpiritOfMurin.Elements;

/// <summary>T12: what the sentinel's drawing shows now.</summary>
public struct SentinelaPose
{
    /// <summary>0 still (a statue), 1 waking, 2 walking, 3 warning, 4 striking, 5 the opening (cracked), 6 fallen.</summary>
    public int Fase;
    /// <summary>Progress in the phase (0 → 1).</summary>
    public float Progresso;
    /// <summary>Where it faces (radians).</summary>
    public float Face;
    /// <summary>Time (s).</summary>
    public float T;
    /// <summary>Walk cycle.</summary>
    public float Passo;
    /// <summary>A hit's white flash.</summary>
    public bool Flash;
}

/// <summary>
/// T12 — the Estátua da Mestra that guards the dungeon: the prologue's statue (grey stone, the bun, the guard stance — the
/// player knows it), with its own rhythm: waking, dust falls from its shoulders and its eyes light; the warning raises the
/// sword with more dust and the eyes bright; the strike is a wide slow arc; the opening shows cracks of light in the stone.
/// Fallen, it lies in pieces. Feet at (0, 0). Colours here; the numbers in <c>masmorra.json → sentinel</c>.
/// </summary>
public static class SentinelaArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Olho = new("#7ef2dc"), Poeira = new("#c4bba9"), Trinca = new("#ffe2a8"), Base = new("#4a4740"), BaseBorda = new("#6f6a60"), Caco = new("#8d9089");

    private static readonly PixelPainter Paint = new();

    /// <summary>Draws the statue.</summary>
    public static void Draw(CanvasItem c, SentinelaPose p)
    {
        // the round plinth it stood on
        c.DrawRect(new Rect2(-15, -3, 30, 6), Base); c.DrawRect(new Rect2(-15, -3, 30, 1), BaseBorda);
        if (p.Fase == 6)
        {
            for (int i = 0; i < 9; i++) c.DrawRect(new Rect2(-14 + i * 7 % 26, -8 + i * 5 % 9, 4 + i % 3, 3), Caco);
            c.DrawRect(new Rect2(-3, -12, 6, 5), FighterArt.Statue.Skin); c.DrawRect(new Rect2(-4, -14, 8, 3), FighterArt.Statue.Hair);
            return;
        }
        var pose = p.Fase switch { 3 => FighterArt.Pose.Windup, 4 => FighterArt.Pose.Strike, 5 => FighterArt.Pose.Stagger, 2 => FighterArt.Pose.Walk, _ => FighterArt.Pose.Guard };
        FighterArt.Draw(c, Paint, FighterArt.Statue, p.Face, pose, p.T, p.Passo, p.Fase == 3, false, p.Flash, false);
        // the eyes: dark while it is a statue; they light as it wakes and blaze in the warning
        float eye = p.Fase switch { 0 => 0, 1 => p.Progresso, 3 => 1, 5 => 0.3f, _ => 0.7f };
        if (eye > 0 && Mathf.Sin(p.Face) > -0.3f)
        {
            var e = new Color(Olho, eye);
            c.DrawRect(new Rect2(-3, -32, 1, 1), e); c.DrawRect(new Rect2(2, -32, 1, 1), e);
            if (p.Fase == 3) c.DrawRect(new Rect2(-4, -33, 8, 3), new Color(Olho, 0.15f));
        }
        // dust falling from the shoulders: waking, and heavier through the warning
        float dust = p.Fase == 1 ? 1 - p.Progresso * 0.5f : p.Fase == 3 ? 0.4f + p.Progresso : 0;
        if (dust > 0)
            for (int i = 0; i < 8; i++)
            {
                float fall = Mathf.PosMod(p.T * 18 + i * 5.3f, 22);
                float x = (i % 2 == 0 ? -7 : 6) + (i % 3) - 1;
                c.DrawRect(new Rect2(x, -27 + fall, 1, 1), new Color(Poeira, Mathf.Min(1, dust) * (1 - fall / 22)));
            }
        // the opening: cracks of light in the stone
        if (p.Fase == 5)
        {
            var t = new Color(Trinca, 0.9f * (1 - p.Progresso * 0.6f));
            c.DrawLine(new Vector2(-4, -24), new Vector2(-1, -18), t, 1); c.DrawLine(new Vector2(-1, -18), new Vector2(-3, -12), t, 1);
            c.DrawLine(new Vector2(3, -22), new Vector2(5, -15), t, 1);
        }
    }
}
