using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Atelier 02 — the light the game already computes (the journey clock's sun and the lit campfires after dark), kept in
/// one place so the projected shadows (<see cref="PlainsShadows"/>) and the drawings that shade a side (the rocks, the
/// crossings) agree. <see cref="PlainsShadows"/> refreshes it every frame outdoors; inside a cave or in a preview it stays
/// at a neutral light from the top-left.
/// Two kinds of shadow: the <b>contact</b> shadow (the dark seam at the foot, drawn by each drawing, always there, even
/// in the rain) and the <b>projected</b> shadow (on the ground, it turns with the sun or away from a fire; the rain's
/// overcast sky softens it by <see cref="RainSoftening"/>).
/// <b>Where to change it:</b> the numbers below (fire reach, rain softening, the shadow's colour and strength) and the
/// sun's path in <see cref="Update"/>.
/// </summary>
public static class SceneLight
{
    /// <summary>How far a campfire's light throws shadows (px).</summary>
    public static float FireReach = 125;
    /// <summary>How much a full rain softens the projected shadows (0 = not at all, 1 = they vanish).</summary>
    public static float RainSoftening = 0.65f;
    /// <summary>The projected shadow's colour (its alpha is the strength at full sun).</summary>
    public static Color ShadowColor = new(.09f, .09f, .14f, .26f);
    /// <summary>The contact shadow's colour at the foot of a rock (not softened by rain).</summary>
    public static Color ContactColor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.42f);

    /// <summary>0 at night … 1 in full day.</summary>
    public static float Daylight { get; private set; } = 1;
    /// <summary>Where a 1 px tall thing's shadow falls from its foot, in daylight (px per px of height).</summary>
    public static Vector2 Sun { get; private set; } = new(.55f, .28f);
    /// <summary>The rain now (0-1).</summary>
    public static float Rain { get; private set; }
    /// <summary>True while the light is the game's (outdoors); false inside a cave, in a preview, or before the first frame.</summary>
    public static bool Live { get; private set; }

    private static readonly List<Vector2> _fires = new();

    /// <summary>The lit campfires near the view this frame.</summary>
    public static IReadOnlyList<Vector2> Fires => _fires;

    /// <summary>Recomputes the light from the clock, the rain and the lit fires (called by <see cref="PlainsShadows"/>).</summary>
    public static void Update(float hour, float rain, IEnumerable<Vector2> fires)
    {
        Live = true;
        Daylight = Mathf.Clamp(Mathf.Sin((hour - 6) * Mathf.Pi / 12) * 3, 0, 1);
        Sun = new Vector2(-Mathf.Cos((hour - 6) * Mathf.Pi / 12), .28f);
        Rain = Mathf.Clamp(rain, 0, 1);
        _fires.Clear();
        if (Daylight < 1) _fires.AddRange(fires);
    }

    /// <summary>Back to the neutral light (a cave, a preview).</summary>
    public static void Neutral() { Live = false; Daylight = 1; Sun = new Vector2(.55f, .28f); Rain = 0; _fires.Clear(); }

    /// <summary>
    /// The projected shadow at a foot: the offset of a 1 px tall thing's shadow tip (sun and nearest fire mixed) and how
    /// strong it is (0-1, already softened by the rain).
    /// </summary>
    public static (Vector2 Offset, float Strength) Shadow(Vector2 foot)
    {
        Vector2 offset = Sun * Daylight;
        float strongest = 0;
        Vector2 away = Vector2.Zero;
        foreach (var fire in _fires)
        {
            Vector2 ray = foot - fire;
            float weight = Mathf.Max(0, 1 - ray.Length() / FireReach) * (1 - Daylight);
            if (weight <= strongest) continue;
            strongest = weight;
            away = ray.Normalized();
        }
        offset += away * strongest;
        float strength = Mathf.Max(Daylight * (1 - RainSoftening * Rain), strongest);
        return (offset, strength);
    }

    /// <summary>
    /// Which side of a drawing at <paramref name="foot"/> faces the light: −1 the left, +1 the right (always a side, so a
    /// rock keeps its volume at noon and at night), and the share of fire in that light (0-1, to warm the lit side).
    /// </summary>
    public static (int Side, float Warm) LitSide(Vector2 foot)
    {
        var (offset, _) = Shadow(foot);
        float warm = 0;
        foreach (var fire in _fires)
            warm = Mathf.Max(warm, Mathf.Max(0, 1 - (foot - fire).Length() / FireReach) * (1 - Daylight));
        // the shadow falls away from the light: a shadow to the right means light from the left
        int side = offset.X > 0.02f ? -1 : offset.X < -0.02f ? 1 : -1;
        return (side, warm);
    }
}
