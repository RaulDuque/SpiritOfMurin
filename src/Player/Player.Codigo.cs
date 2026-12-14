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

    /// <summary>The rarity ids (<c>comum</c>…<c>celestial</c>; empty = none) of the worn body piece, the worn hat and the thing in hand, and the thing in hand's material id: for the layers by id.</summary>
    public string OutfitRarity { get; set; } = "";
    /// <summary>See <see cref="OutfitRarity"/>.</summary>
    public string HatRarity { get; set; } = "";
    /// <summary>See <see cref="OutfitRarity"/>.</summary>
    public string WeaponRarity { get; set; } = "";
    /// <summary>See <see cref="OutfitRarity"/>.</summary>
    public string WeaponMaterial { get; set; } = "";

    /// <summary>The colour the worn pieces give themselves (an item's <c>wear.color</c>; 0 = none, then the rarity's colour is used): the generic drawing's colour.</summary>
    public uint OutfitColor { get; set; }
    /// <summary>See <see cref="OutfitColor"/>.</summary>
    public uint HatColor { get; set; }

    /// <summary>The cultivation realm (0..2) for the marks and the aura of the "Código" style.</summary>
    public int DollRealm { get; set; }

    /// <summary>
    /// The art id of the thing in hand in the "Código" style: the item's own <c>weapon.art</c> / <c>tool.art</c> for every weapon and every tool (the shovel too), else the
    /// default drawing of what is equipped. The current style keeps <see cref="HeldArt"/> as it was.
    /// </summary>
    public string? HeldArtCodigo => Equipped == Weapon.None ? null : WeaponArt is { Length: > 0 } art && (Equipped is Weapon.Knife or Weapon.Sword && (Blade == null || HeldBlade != null) || Equipped is Weapon.Axe or Weapon.Pickaxe or Weapon.Shovel) ? art : HeldArt;

    private DollLook _dollLook;
    private (string?, uint, string?, uint, int, string, string, uint, uint, int) _dollKey;
    private bool _dollLookSet;
    private DollAnchors _dollAnchors;
    private DollSpec _dollSpec;
    private bool _dollAnchorsSet;

    /// <summary>The anchors of the last frame drawn in the "Código" style (the body's, the hand and the tip, the action): what the powers and the weapons read; false before the first frame.</summary>
    public bool TryGetDollAnchors(out DollAnchors anchors) { anchors = _dollAnchors; return _dollAnchorsSet; }

    /// <summary>The look from the equipment and the realm, rebuilt only when one of them changes.</summary>
    private DollLook CurrentDollLook()
    {
        int modelo = Visual.Roupas.HeroiModelos.Efetivo; // the model of the board picked in the test laboratory (always 01 elsewhere)
        var key = (Outfit, OutfitTint, Hat, HatTint, DollRealm, OutfitRarity, HatRarity, OutfitColor, HatColor, modelo);
        if (!_dollLookSet || key != _dollKey)
        {
            _dollLook = DollLooks.ForPlayer(Outfit, OutfitTint, Hat, HatTint, DollRealm, OutfitRarity, HatRarity, OutfitColor, HatColor, modelo);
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

    /// <summary>What the body is doing now, for the power layers and the weapon's: the action, the cut's number, how far along it is, the leap's height, the Ki's glow.</summary>
    private DollPowerState DollState(float reinforce)
    {
        var acao = _moving ? DollAcao.Andando : DollAcao.Parado;
        float prog = 0; int corte = 0;
        if (_act is { } a)
        {
            prog = a.Duration > 0 ? Mathf.Clamp(a.T / a.Duration, 0f, 1f) : 0f;
            acao = a.Kind switch
            {
                ActionKind.Cut => DollAcao.Corte, ActionKind.Thrust => DollAcao.Estocada, ActionKind.Parry => DollAcao.Aparo, ActionKind.Ki => DollAcao.Ki,
                ActionKind.Step or ActionKind.Side or ActionKind.Dash => DollAcao.Passo, _ => DollAcao.Parado,
            };
            if (a.Kind == ActionKind.Cut) corte = a.N;
        }
        else if (_reinforcing) acao = DollAcao.Reforco;
        float height = Mathf.Max(0f, Airborne);
        if (Leaping || height > 0f) acao = DollAcao.Salto;
        return new DollPowerState(DollRealm, acao, prog, _time, height, reinforce, Facing, corte);
    }

    // which of the three bands of the facing the body is drawn in: 0 profile, 1 three-quarters (the four diagonals), 2 facing the camera or turned away; −1 before the first frame
    private int _dollBand = -1;

    /// <summary>
    /// Chooses the view of the "Código" figure from where it faces (<see cref="Facing"/>, which the lock-on, the aim and the last step already drive, so a body
    /// that stops keeps its last pose and a locked one looks at its target): profile within 22.5° of the horizontal, three-quarters up to 67.5°, front or back beyond.
    /// The band the body is in is kept for 5° past its edge, so a target circling at the border never flips it every frame. Sets <paramref name="f"/>'s view
    /// (and the hand of a walk or a dash the pose drew for a profile) and returns true for the three-quarters.
    /// </summary>
    private bool DollTurn(Elements.FighterPose f, float len)
    {
        float a = Mathf.RadToDeg(Mathf.Atan2(Mathf.Abs(f.Fy), Mathf.Abs(f.Fx)));
        const float lo = 22.5f, hi = 67.5f, hold = 5f;
        float loT = _dollBand < 0 ? lo : _dollBand == 0 ? lo + hold : lo - hold, hiT = _dollBand < 0 ? hi : _dollBand == 2 ? hi - hold : hi + hold;
        int band = a < loT ? 0 : a < hiT ? 1 : 2;
        _dollBand = band;
        bool poseProfile = f.View == Elements.FighterView.Side;
        f.View = band == 0 ? Elements.FighterView.Side : f.Fy > 0 ? Elements.FighterView.Down : Elements.FighterView.Up;
        if (band != 1 || !poseProfile) return band == 1;
        // the pose drew the walk's and the dash's hand for a profile (it turns to the front view at 38.7°): in three-quarters it is the front's, so it does not jump inside the band
        if (_act is { Kind: ActionKind.Cut or ActionKind.Thrust or ActionKind.Parry or ActionKind.Ki }) return true;
        if (f.Dashing)
        {
            f.Hand = new Vector2(f.LeanX - f.Fx * 6 + f.Nx * 6, f.ShoulderY + 8);
            f.Tip = f.Hand + new Vector2(-f.Fx * 13, 8) * len;
        }
        else
        {
            float swing = f.WalkCycle * 1.5f;
            f.Hand = new Vector2(f.LeanX + f.Nx * 7 + f.Fx * 3, f.ShoulderY + 9 + swing);
            f.Tip = f.Hand + new Vector2(f.Fx * 14, 9 + f.Fy * 4 + swing * 0.5f) * len;
        }
        return true;
    }

    /// <summary>
    /// The phase (0 hangs, 1 sways, 2 streams out) of the topknot ribbon's streamer: it follows the step. In a dash it streams out; in a walk it is a fixed phase of each
    /// of the four frames (out at the two strides, falling and then hanging between them), so the body's cache holds a few pictures per look and not one per timer value;
    /// standing it sways slowly (0, 1, 2, 1 every second).
    /// </summary>
    private static int RibbonPhase(int frame, float time)
    {
        switch (frame)
        {
            case 4: return 2;
            case 0: return 2;
            case 1: return 1;
            case 2: return 2;
            case 3: return 0;
        }
        int k = (int)(time * 4f) & 3;
        return k == 3 ? 1 : k;
    }

    // Set by the awakening scene only. Gallery poses and restored equipment stay independent.
    internal bool AwakeningCostume { get; set; }
    internal float CoatLight { get; set; }

    private void DrawFighterCodigo()
    {
        var p = _paint;
        var look = CurrentDollLook();
        var layer = CamadasArma.Resolve(HeldArtCodigo);
        var f = Pose(layer?.Comprimento ?? 1f);
        int frame = DollFrame(f);
        float glow = (ReinforceCharges > 0 && !ToolHeld) || StrikeReinforced || ToolReinforced ? 1f : _reinforcing ? ReinforceProgress : 0f;
        var hold = new DollHold
        {
            Layer = layer, Palette = new ItemPalette(WeaponTint, WeaponRarity, WeaponMaterial), Time = _time, Halo = ReinforceHalo, Light = ReinforceLight,
            Glow = glow, ToolGlow = ToolReinforced,
        };
        int breath = f.HeadY + 41; // 1 while the breath lifts the head
        bool quarter = DollTurn(f, layer?.Comprimento ?? 1f);
        var view = f.View switch { Elements.FighterView.Up => DollView.Back, Elements.FighterView.Side => DollView.Side, _ => DollView.Front };
        int ribbonFrame = look.Modelo == 1 && frame is >= 0 and <= 3 ? (frame + 3) % 4 : frame;
        var spec = new DollSpec(view, (view == DollView.Side || quarter) && f.S < 0, frame, f.LeanX, DollFigure.Bob(frame) - breath, RibbonPhase(ribbonFrame, f.Time), look, false, quarter);
        var state = DollState(glow);
        if (look.Modelo == 1 && _act == null)
        {
            // Translate only the resting visual grip. Active techniques retain their authored endpoints.
            int offset = -4 - spec.Bob;
            if (f.Profile && f.Moving && f.S < 0)
            {
                // The cached stride mirrors at the pivot. Counter-swing must mirror too.
                float correction = -5f * f.WalkCycle;
                f.Hand.X += correction;
                f.Tip.X += correction;
            }
            f.ShoulderY += offset;
            f.Hand.Y += offset;
            f.Tip.Y += offset;
            f.HeadY = -44 - spec.Bob;
        }
        var anchors = DollAnchors.Of(f, spec, state);
        _dollAnchors = anchors; _dollSpec = spec; _dollAnchorsSet = true;

        CamadasPoder.Atras(this, p, anchors, state); // the aura and the gesture, behind the whole figure (the base layer, or the Powers Artist's)
        p.Flush(this, Outline);
        DollFigure.Behind(p, anchors, look, hold);
        p.Flush(this, Outline);

        DollTexture.Draw(this, spec);
        if (look.Modelo == 1 && CoatLight != 0 && look.BodyLayer is Visual.Roupas.Heroi01Camada)
        {
            int edge = f.Profile ? 3 : quarter ? 4 : 5;
            int x = f.LeanX + (CoatLight > 0 ? edge - 1 : -edge);
            DrawRect(new Rect2(x, anchors.Body.ShoulderY + 1, 1, 3),
                new Color(1f, 0.78f, 0.48f, 0.32f * Mathf.Abs(CoatLight)));
        }

        DollFigure.InFront(p, anchors, look, hold);
        p.Flush(this, Outline);
        CamadasPoder.Frente(this, p, anchors, state); // what goes over the figure
        p.Flush(this, Outline);
    }

    private static readonly DollLook Initial01 = DollLooks.Hero;

    private void DrawAwakening01(bool lying)
    {
        var p = _paint;
        var l = Initial01;
        Color cloth = DollArms.Col(l.Shirt), dark = DollArms.Col(Tone.Of(l.Shirt).Shade);
        Color trim = DollArms.Col(l.Edge), skin = DollArms.Col(l.Skin), hair = DollArms.Col(l.Hair);
        Color pants = DollArms.Col(l.Trousers), belt = DollArms.Col(l.Sash), ribbon = DollArms.Col(l.Ribbon);
        if (lying)
        {
            p.Rect(-22, -6, 17, 6, pants);
            p.Rect(-23, -6, 4, 6, belt);
            p.Rect(-19, -6, 1, 6, trim);
            p.Rect(-14, -9, 24, 9, cloth);
            p.Rect(-14, -3, 24, 3, dark);
            p.Rect(-14, -9, 1, 9, trim);
            p.Rect(-5, -9, 3, 9, belt);
            p.Line(9, -8, 3, -3, trim, 1);
            p.Line(6, -6, 0, -4, dark, 3);
            p.Rect(-1, -5, 3, 2, skin);
            p.Rect(9, -9, 9, 9, skin);
            p.Rect(14, -10, 5, 9, hair);
            p.Rect(11, -10, 5, 2, hair);
            p.Rect(19, -8, 3, 4, hair);
            p.Line(18, -7, 25, -1, ribbon, 1);
            p.Rect(12, -6, 1, 2, Outline);
        }
        else
        {
            // The existing 0.9 s clock drives the bracing hand, folded knee and final extension.
            float t = 1 - Lying;
            float support = Mathf.Clamp(1 - t / 0.42f, 0, 1);
            float rise = Mathf.Clamp((t - 0.55f) / 0.45f, 0, 1);
            int x = Mathf.RoundToInt(7 * support);
            int top = -21 + Mathf.RoundToInt(10 * support - 10 * rise);
            int waist = top + 12 - Mathf.RoundToInt(5 * support);
            for (int s = -1; s <= 1; s += 2)
            {
                int knee = s * (5 - Mathf.RoundToInt(2 * rise));
                p.Line(x + s * 2, waist, knee, -4 - 5 * rise, pants, 4);
                p.Line(knee, -4 - 5 * rise, knee, -2, pants, 4);
                p.Rect(knee - 2, -3, 5, 3, belt);
                p.Rect(knee - 2, -3, 4, 1, trim);
                p.Line(x + s * 3, waist, knee, Mathf.Min(-4, waist + 8), dark, 4);
            }
            p.Rect(x - 5, top, 10, waist - top, cloth);
            p.Line(x - 4, top, x + 1, top + 6, new Color("#efd4a6"), 1);
            p.Line(x + 3, top, x - 2, top + 6, trim, 2);
            p.Line(x - 2, top + 6, x - 2, waist, trim, 1);
            p.Rect(x - 5, waist, 10, 3, belt);
            p.Rect(x - 1, waist, 3, 2, trim);
            int hy = top - 13;
            p.Rect(x - 2, top - 4, 4, 4, skin);
            p.Rect(x - 5, hy, 10, 9, hair);
            p.Rect(x - 3, hy + 3, 7, 7, skin);
            p.Rect(x - 2, hy - 4, 4, 4, hair);
            p.Line(x - 1, hy - 1, x - 12, hy + 3 + support * 4, ribbon, 2);
            p.Rect(x - 4, hy + 4, 1, 7, hair);
            p.Rect(x - 2, hy + 6, 1, 1, Outline);
            p.Rect(x + 2, hy + 6, 1, 1, Outline);
            for (int s = -1; s <= 1; s += 2)
            {
                int hx = x + s * (6 + Mathf.RoundToInt(2 * support));
                int hand = Mathf.RoundToInt(-5 + 3 * support - 15 * rise);
                p.Line(x + s * 5, top + 1, hx, hand - 1, cloth, 4);
                p.Rect(hx - 2, hand - 2, 4, 1, trim);
                p.Rect(hx - 1, hand, 3, 2, skin);
            }
        }
        p.Flush(this, Outline);
    }

    private void DrawLyingCodigo()
    {
        if (AwakeningCostume) { DrawAwakening01(true); return; }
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
        if (AwakeningCostume) { DrawAwakening01(false); return; }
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
