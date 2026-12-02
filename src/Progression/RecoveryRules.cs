using System;

namespace SpiritOfMurin.Progression;

/// <summary>
/// The body's own recovery (pedido do criador 2026-12-02, "vitais"): while Vida or Ki is low, each comes back over
/// time paying Vigor for every point; Vigor itself comes back more slowly. Read from
/// <c>plains_progression.json</c> → <c>recovery</c>. Design: <c>design/gdd/plains-progression.md</c> §3.3.1.
/// </summary>
public sealed class RecoveryData
{
    /// <summary>Master switch: false turns the Vigor-fueled recovery off (the free Ki and Vigor regen still apply).</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>Vida starts coming back when below this fraction of the maximum.</summary>
    public float LifeLow { get; set; } = 0.5f;
    /// <summary>Ki starts coming back when below this fraction of the maximum.</summary>
    public float KiLow { get; set; } = 0.5f;
    /// <summary>Fraction of the maximum where a recovery stops; 0 = stop at the start threshold (life_low / ki_low).</summary>
    public float StopAt { get; set; }
    /// <summary>Vida recovered per second.</summary>
    public float LifePerSecond { get; set; } = 0.25f;
    /// <summary>Ki recovered per second.</summary>
    public float KiPerSecond { get; set; } = 3f;
    /// <summary>Vigor paid per point of Vida recovered.</summary>
    public float VigorPerLife { get; set; } = 6f;
    /// <summary>Vigor paid per point of Ki recovered.</summary>
    public float VigorPerKi { get; set; } = 0.5f;
    /// <summary>Seconds without recovery after taking a hit.</summary>
    public float DelayAfterHit { get; set; } = 5f;
    /// <summary>Multiplier on the Vigor regen in force (below 1 is slower).</summary>
    public float VigorRegenMult { get; set; } = 0.6f;
    /// <summary>Multiplier on the old free Ki regen (<c>base.ki_regen</c>); 0 = Ki only comes back through Vigor (and meditation).</summary>
    public float KiFreeRegenMult { get; set; } = 1f;
}

/// <summary>Pure math of the Vigor-fueled recovery; used by <c>Player</c>, testable without the scene.</summary>
public static class RecoveryRules
{
    /// <summary>One frame of recovery of one resource: what it gains and the Vigor it costs.</summary>
    public readonly record struct Step(float Gain, float VigorCost);

    /// <summary>The fraction where a recovery started at <paramref name="low"/> stops (never below the start).</summary>
    public static float StopFraction(float low, float stopAt) => stopAt > 0 ? Math.Max(low, stopAt) : low;

    /// <summary>
    /// Whether the recovery runs this frame. It starts below <paramref name="low"/> of the maximum and, once
    /// running (<paramref name="running"/>), keeps on until the stop fraction (a hysteresis when stop_at is higher).
    /// </summary>
    public static bool Runs(bool running, float value, float max, float low, float stopAt)
    {
        if (max <= 0 || low <= 0) return false;
        return value < (running ? StopFraction(low, stopAt) : low) * max - 0.0001f;
    }

    /// <summary>
    /// The gain of one frame: <paramref name="perSecond"/>·dt, capped by the stop point and by the Vigor available
    /// (<paramref name="vigorPerPoint"/> each point). No Vigor, no gain.
    /// </summary>
    public static Step Advance(float value, float max, float stopFraction, float perSecond, float vigorPerPoint, float vigor, float dt)
    {
        if (max <= 0 || perSecond <= 0 || dt <= 0) return new(0, 0);
        float gain = Math.Min(perSecond * dt, stopFraction * max - value);
        if (vigorPerPoint > 0) gain = Math.Min(gain, Math.Max(0, vigor) / vigorPerPoint);
        if (gain <= 0) return new(0, 0);
        return new(gain, gain * Math.Max(0, vigorPerPoint));
    }

    /// <summary>What Vida a running recovery would still bring back (the HUD preview): up to the stop point, limited by the Vigor.</summary>
    public static float Preview(float value, float max, float stopFraction, float vigorPerPoint, float vigor)
    {
        float left = Math.Max(0, stopFraction * max - value);
        return vigorPerPoint > 0 ? Math.Min(left, Math.Max(0, vigor) / vigorPerPoint) : left;
    }
}
