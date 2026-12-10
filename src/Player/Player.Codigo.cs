using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Characters;

/// <summary>
/// The swordsman in the "Código" style (F4): the body is a cached picture made by <see cref="DollBody"/> from what he wears, and the arms,
/// the weapon in the hand and the Ki's glow are live. The pose (hands, tip, lean) is the same <see cref="Elements.FighterPose"/> the
/// current style uses, so every strike, parry, dig, step, leap and dash is the same motion with another drawing.
/// </summary>
public partial class Player
{
    /// <summary>The colour of the worn body piece's rarity (0 = none): the vest of an item with no drawing of its own.</summary>
    public uint OutfitTint { get; set; }

    /// <summary>The colour of the worn hat's rarity (0 = none).</summary>
    public uint HatTint { get; set; }

    /// <summary>The colour of the thing in hand's rarity (0 = none): the blade of an item with no drawing of its own.</summary>
    public uint WeaponTint { get; set; }

    /// <summary>The cultivation realm (0..2) for the marks and the aura of the "Código" style.</summary>
    public int DollRealm { get; set; }

    private DollLook _dollLook;
    private (string?, uint, string?, uint, int) _dollKey;
    private bool _dollLookSet;

    /// <summary>The look from the equipment and the realm, rebuilt only when one of them changes.</summary>
    private DollLook CurrentDollLook()
    {
        var key = (Outfit, OutfitTint, Hat, HatTint, DollRealm);
        if (!_dollLookSet || key != _dollKey)
        {
            _dollLook = DollLooks.ForPlayer(Outfit, OutfitTint, Hat, HatTint, DollRealm);
            _dollKey = key; _dollLookSet = true;
        }
        return _dollLook;
    }

    /// <summary>The four steps of the walk (0 and 2 the legs apart, 1 and 3 passing), −1 standing, 4 in a dash.</summary>
    private int DollFrame(Elements.FighterPose f)
    {
        if (f.Dashing) return 4;
        if (!_moving) return -1;
        return Mathf.PosMod(Mathf.FloorToInt((_walk - Mathf.Pi / 4f) / (Mathf.Pi / 2f)), 4);
    }

    private void DrawFighterCodigo()
    {
        var p = _paint;
        var look = CurrentDollLook();
        var weapon = Elements.ArmaArts.Get(HeldArt);
        var f = Pose(weapon);
        int frame = DollFrame(f);
        var hold = new DollHold
        {
            Weapon = weapon, Generic = weapon == null && HeldArt != null, Tint = WeaponTint, Time = _time, Halo = ReinforceHalo, Light = ReinforceLight,
            Glow = (ReinforceCharges > 0 && !ToolHeld) || StrikeReinforced || ToolReinforced ? 1f : _reinforcing ? ReinforceProgress : 0f,
            ToolGlow = ToolReinforced,
        };
        DollAura.Draw(this, DollRealm, _time);
        if (_act is { Kind: ActionKind.Ki })
        {
            p.Rect(f.Fx * 11 + f.Nx * 3, f.ShoulderY + 3 + f.Fy * 8, 3, 3, LearnGlow);
            p.Rect(f.Fx * 12 + f.Nx * 3, f.ShoulderY + 4 + f.Fy * 8, 1, 1, Learn);
        }
        DollFigure.Behind(p, f, look, hold);
        p.Flush(this, Outline);

        int breath = f.HeadY + 41; // 1 while the breath lifts the head
        var view = f.View switch { Elements.FighterView.Up => DollView.Back, Elements.FighterView.Side => DollView.Side, _ => DollView.Front };
        var spec = new DollSpec(view, view == DollView.Side && f.S < 0, frame, f.LeanX, DollFigure.Bob(frame) - breath, (int)(f.Time * 6f) % 3, look);
        DollTexture.Draw(this, spec);

        DollFigure.InFront(p, f, look, hold);
        p.Flush(this, Outline);
    }

    private void DrawLyingCodigo()
    {
        var p = _paint; var l = CurrentDollLook();
        Color shirt = DollArms.Col(l.Shirt), shade = DollArms.Col(Tone.Of(l.Shirt).Shade), sash = DollArms.Col(l.Sash), trim = DollArms.Col(l.Trim), pants = DollArms.Col(l.Trousers), skin = DollArms.Col(l.Skin), hair = DollArms.Col(l.Hair);
        p.Rect(-15, -7, 24, 7, shirt); p.Rect(-15, -7, 24, 2, shade);
        if (l.VestStyle != VestStyle.None) { p.Rect(-15, -7, 24, 7, DollArms.Col(l.Vest)); p.Rect(-15, -7, 24, 2, DollArms.Col(Tone.Of(l.Vest).Shade)); p.Rect(-3, -7, 5, 7, shirt); }
        p.Rect(-6, -7, 3, 7, sash); p.Rect(-15, -2, 24, 1, trim);
        p.Rect(-21, -6, 6, 3, pants); p.Rect(-21, -3, 6, 3, pants);
        p.Rect(9, -9, 9, 9, skin); p.Rect(9, -9, 9, 3, hair); p.Rect(17, -8, 3, 4, hair);
        if (l.HatStyle != HatStyle.None) p.Rect(9, -11, 9, 3, DollArms.Col(l.Hat));
        p.Rect(13, -5, 1, 1, Outline);
        float ph = Mathf.Sin(_time * 2);
        p.Line(18, -7, 23 + ph, -2, DollArms.Col(l.Ribbon), 1);
        p.Rect(-4, -10, 8, 3, DollArms.Col(l.Vest));
        p.Flush(this, Outline);
        if (Mathf.Sin(_time * 1.6f) > 0.4f) DrawRect(new Rect2(3, -10, 1, 1), new Color(LearnGlow, 0.4f));
    }

    private void DrawKneelingCodigo()
    {
        var p = _paint; var l = CurrentDollLook();
        Color shirt = DollArms.Col(l.Shirt), shade = DollArms.Col(Tone.Of(l.Shirt).Shade), vest = DollArms.Col(l.Vest), sash = DollArms.Col(l.Sash), pants = DollArms.Col(l.Trousers), skin = DollArms.Col(l.Skin), hair = DollArms.Col(l.Hair);
        bool hasVest = l.VestStyle != VestStyle.None;
        float x = 0, y = 0, k = 1 - Lying, top = y - 18 - k * 9;
        p.Rect(x - 7, y - 5, 6, 5, pants); p.Rect(x + 1, y - 8, 4, 8, pants);
        for (int r = 0; r < 14; r++)
        {
            float w = 12 + Mathf.Floor(r * 3f / 14) * 2;
            p.Rect(x - w / 2, top + r, w, 1, shirt); p.Rect(x - w / 2, top + r, 3, 1, shade);
            if (hasVest && r < 8) { p.Rect(x - w / 2, top + r, 3, 1, vest); p.Rect(x + w / 2 - 3, top + r, 3, 1, vest); }
        }
        p.Rect(x - 6, top + 6, 12, 3, sash);
        float hy = top - 11;
        p.Rect(x - 5, hy + 1, 10, 9, skin); p.Rect(x - 5, hy, 10, 4, hair); p.Rect(x - 2, hy - 3, 4, 3, hair);
        if (l.HatStyle != HatStyle.None) p.Rect(x - 6, hy - 1, 12, 3, DollArms.Col(l.Hat));
        p.Rect(x - 3, hy + 6, 1, 1, Outline); p.Rect(x + 2, hy + 6, 1, 1, Outline);
        p.Line(x + 5, top + 2, x + 11, y - 1, hasVest ? shirt : vest, 3); p.Rect(x + 10, y - 2, 2, 2, skin);
        p.Flush(this, Outline);
    }
}
