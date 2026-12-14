using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The arms of the "Código" doll: live, through the painter, because the hand follows the action every frame (strikes,
/// parry, dig…). A sleeve is a line from the shoulder to the hand with its own shade and cuff; a bare arm is skin; a
/// plate vest adds a shoulder pad. The weapon in the hand is drawn between <see cref="Sleeve"/> and <see cref="Hand"/>.
/// </summary>
public static class DollArms
{
    /// <summary>A pixel colour (0xAARRGGBB) as a Godot colour.</summary>
    public static Color Col(uint c) => new(((c >> 16) & 255) / 255f, ((c >> 8) & 255) / 255f, (c & 255) / 255f, ((c >> 24) & 255) / 255f);

    /// <summary>The sleeve (or the bare arm) from <paramref name="shoulder"/> to <paramref name="hand"/>; <paramref name="far"/> is the arm behind the body (a little darker).</summary>
    public static void Sleeve(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var t = Tone.Of(look.BareArms ? look.Skin : look.Shirt);
        uint baseC = far ? Tone.Mix(t.Base, t.Dark, 0.3f) : t.Base, shadeC = far ? Tone.Mix(t.Shade, t.Dark, 0.3f) : t.Shade;
        if (look.Modelo == 1)
        {
            float elbowX = Mathf.Round((shoulder.X + hand.X) * 0.5f) + (shoulder.X < 0 ? -1 : 1);
            float elbowY = Mathf.Round((shoulder.Y + hand.Y) * 0.5f) + 1;
            p.Line(shoulder.X, shoulder.Y, elbowX, elbowY, Col(baseC), 4);
            p.Line(elbowX, elbowY, hand.X, hand.Y - 1, Col(baseC), 3);
            p.Line(shoulder.X - 1, shoulder.Y, elbowX - 1, elbowY, Col(far ? baseC : t.Light), 1);
            p.Line(elbowX + 1, elbowY, hand.X + 1, hand.Y - 1, Col(shadeC), 1);
            p.Rect(elbowX - 1, elbowY, 2, 1, Col(shadeC));
        }
        else
        {
            p.Line(shoulder.X, shoulder.Y, hand.X, hand.Y - 1, Col(baseC), 3);
            p.Line(shoulder.X + 1, shoulder.Y + 1, hand.X + 1, hand.Y - 1, Col(shadeC), 1);
            p.Line(shoulder.X - 1, shoulder.Y, hand.X - 1, hand.Y - 3, Col(far ? baseC : t.Light), 1);
        }
        if (!look.BareArms)
        {
            var cuff = Tone.Of(look.Sash != 0 ? look.Sash : look.Shirt);
            p.Rect(hand.X - 1, hand.Y - 2, 4, 2, Col(far ? Tone.Mix(cuff.Base, cuff.Dark, 0.3f) : cuff.Base));
            if (look.VestStyle == VestStyle.Plates)
            {
                var v = Tone.Of(look.Vest);
                p.Rect(shoulder.X - 2, shoulder.Y - 1, 4, 3, Col(v.Base));
                p.Rect(shoulder.X - 2, shoulder.Y - 1, 4, 1, Col(v.Light));
            }
        }
        look.BodyLayer?.PintarBraco(p, look, shoulder, hand, far); // an item's own cuff or shoulder pad, by id (src/Player/Visual/Roupas)
    }

    /// <summary>The 2×2 hand at <paramref name="hand"/>.</summary>
    public static void Hand(PixelPainter p, in DollLook look, Vector2 hand, bool far)
    {
        var s = Tone.Of(look.Skin);
        p.Rect(hand.X, hand.Y, 2, 2, Col(far ? s.Shade : s.Base));
    }
}
