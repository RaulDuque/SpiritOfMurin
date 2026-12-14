using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// Everything a hand-held or power layer needs for one frame: the body's anchors (<see cref="Body"/>) and the live points of the pose (the hand that holds
/// the weapon, the tip, the shoulders, the waist, the top of the head) in figure pixels (origin between the feet, y down), already in the right
/// place for the view, the step and the action (strike, thrust, parry, dig, step, dash, leap…). <see cref="Pose"/> is the full pose;
/// <see cref="Estado"/> says what the body is doing (the action, the number of the cut in the combo, how far along, the leap's height, the Ki's glow)
/// and <see cref="Spec"/> names the cached body picture of the frame (so a layer can ask for its light silhouette: <see cref="DollTexture.DrawSilhouette"/>).
/// </summary>
public readonly struct DollAnchors
{
    /// <summary>The cached body's anchors for this frame.</summary>
    public DollBodyAnchors Body { get; init; }
    /// <summary>The cached body picture's key for this frame (view, mirror, step, lean, bob, look).</summary>
    public DollSpec Spec { get; init; }
    /// <summary>What the body is doing: the action, the cut's number in the combo, the progress, the leap's height, the Ki's glow, the realm.</summary>
    public DollPowerState Estado { get; init; }
    /// <summary>The full pose (view, side, lean, hands, tip, walk cycle…).</summary>
    public FighterPose Pose { get; init; }
    /// <summary>The hand that holds the weapon and the weapon's tip (the length is the layer's <see cref="ICamadaArma.Comprimento"/>).</summary>
    public Vector2 Hand { get; init; }
    /// <summary>The weapon's tip.</summary>
    public Vector2 Tip { get; init; }
    /// <summary>The shoulder of the arm in front, and the one of the arm behind.</summary>
    public Vector2 Shoulder { get; init; }
    /// <summary>The shoulder of the arm behind the body.</summary>
    public Vector2 BackShoulder { get; init; }
    /// <summary>The middle of the sash (where a scabbard hangs).</summary>
    public Vector2 Waist { get; init; }
    /// <summary>The top of the head.</summary>
    public Vector2 Head { get; init; }
    /// <summary>The unit vector from the hand to the tip (the blade's direction).</summary>
    public Vector2 Dir => (Tip - Hand).Normalized();
    /// <summary>True seen from behind, in profile.</summary>
    public bool Back => Pose.Back;
    /// <summary>True in profile.</summary>
    public bool Profile => Pose.Profile;

    /// <summary>The anchors of <paramref name="f"/> for the body picture <paramref name="spec"/>.</summary>
    public static DollAnchors Of(FighterPose f, in DollSpec spec, in DollPowerState state = default)
    {
        var b = DollBodyAnchors.For(spec);
        Vector2 shoulder = new(f.LeanX + (f.Profile ? -f.S * 1f : f.Nx * 6), f.ShoulderY + 2);
        Vector2 backShoulder = f.Profile ? new Vector2(f.LeanX + f.S * 2f, f.ShoulderY + 2f) : new Vector2(f.LeanX - f.Nx * 6, f.ShoulderY + 2);
        if (spec.Quarter && !f.Profile)
        {
            // the three-quarter turn: the chest is narrower (10 px) and pushed toward the facing side, so the shoulders sit at its edges (the weapon's on the character's right: the viewer's left when facing the camera)
            float edge = f.Nx >= 0 ? 4.5f : -4.5f, turn = f.S * 0.5f;
            shoulder = new Vector2(f.LeanX + turn + edge, f.ShoulderY + 2);
            backShoulder = new Vector2(f.LeanX + turn - edge, f.ShoulderY + 2);
        }
        if (spec.Look.Modelo == 1)
        {
            float roll = f.Moving ? Mathf.Round(f.WalkCycle) : 0;
            shoulder.Y = b.ShoulderY + 2 + roll;
            backShoulder.Y = b.ShoulderY + 2 - roll;
        }
        return new DollAnchors
        {
            Body = b, Spec = spec, Estado = state, Pose = f, Hand = f.Hand, Tip = f.Tip,
            Shoulder = shoulder, BackShoulder = backShoulder,
            Waist = new Vector2(f.LeanX, b.WaistY + 1), Head = new Vector2(f.LeanX, b.HeadTop),
        };
    }
}

/// <summary>
/// A weapon or tool in the hand, in the "Código" style, one per item id (the item's <c>weapon.art</c> or <c>tool.art</c>). Found by
/// <see cref="CamadasArma"/> without any wiring (a class implementing this with a parameterless constructor is registered by its
/// <see cref="Id"/>); an id with no layer falls back to the current drawing of that id (<see cref="ArmaArts"/>) and then to a generic blade in the
/// item's colour. A layer is drawn live every frame: keep it cheap (a few rectangles and lines through the <see cref="PixelPainter"/>).
/// </summary>
public interface ICamadaArma
{
    /// <summary>The item's art id (<c>weapon.art</c> / <c>tool.art</c>), such as <c>machado_jade</c>.</summary>
    string Id { get; }

    /// <summary>How far the tip is from the hand, relative to the sword (the drawn point is where it hits). Default 1.</summary>
    float Comprimento => 1f;

    /// <summary>True when the blade bends (the halo of the Ki's reinforcement follows its back).</summary>
    bool Curva => false;

    /// <summary>What the weapon shows on the body when not in the hand's way: a scabbard at the waist. Default: nothing.</summary>
    void NoCorpo(PixelPainter p, in DollAnchors a, in ItemPalette pal) { }

    /// <summary>The weapon in the hand, from the hand to the tip.</summary>
    void NaMao(PixelPainter p, in DollAnchors a, in ItemPalette pal);

    /// <summary>A point along the blade (0 = hand, 1 = tip) for the glow's sparks. Default: the straight line.</summary>
    Vector2 Espinha(in DollAnchors a, float t) => a.Hand.Lerp(a.Tip, t);
}
