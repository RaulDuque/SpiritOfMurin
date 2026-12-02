using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// One species' (or variant's) period of activity and sleep (T13, "sono e período de atividade"), from
/// <c>plains_fauna.json</c> → <c>sono.especies.&lt;id&gt;</c>. Every field is explained in that file's <c>_doc</c>.
/// Species that already had their own hours (pato, cervo, raposa, faisão, falcão, tartaruga, víbora, lobo) keep them in
/// their own file; for them only <see cref="Activity"/>, the wake radii and the breathing are read here.
/// </summary>
public sealed class SpeciesSleep
{
    /// <summary>"diurno", "noturno", "crepuscular" or "sempre" (never sleeps by the clock).</summary>
    public string Activity { get; set; } = "diurno";
    /// <summary>Hour (0-24) a calm animal starts walking to its shelter.</summary>
    public float SleepFrom { get; set; } = 20;
    /// <summary>Hour (0-24) it wakes calmly and resumes its routine.</summary>
    public float WakeAt { get; set; } = 6;
    /// <summary>Hours of spread per individual (fixed by its seed): not every animal goes to sleep / wakes at the same minute.</summary>
    public float SpreadHours { get; set; } = 0.5f;
    /// <summary>Px from the shelter where it lies down.</summary>
    public float ShelterDistance { get; set; } = 8;
    /// <summary>Px: a shelter farther than this is not looked for (it sleeps where it is).</summary>
    public float ShelterSearch { get; set; } = 160;
    /// <summary>Px at which the player wakes it while standing still.</summary>
    public float WakeStill { get; set; } = 8;
    /// <summary>Px at which the player wakes it while sneaking.</summary>
    public float WakeSneak { get; set; } = 18;
    /// <summary>Px at which the player wakes it while walking.</summary>
    public float WakeWalk { get; set; } = 48;
    /// <summary>Px at which the player wakes it while running or striking (loud).</summary>
    public float WakeLoud { get; set; } = 90;
    /// <summary>Px at which a predator (a wolf, a hunting fox) wakes it.</summary>
    public float WakePredator { get; set; } = 70;
    /// <summary>Seconds of one slow breath (the body swells and settles).</summary>
    public float BreathSeconds { get; set; } = 3;
    /// <summary>True: a small, faint "z" rises over it now and then.</summary>
    public bool Zzz { get; set; } = true;
    /// <summary>Herds (cervo): true keeps one member awake, lying with its head up, while the others sleep.</summary>
    public bool Sentinel { get; set; }
    /// <summary>Free note for the creator (where the species' hours live when they are not here); not read by the game.</summary>
    public string Nota { get; set; } = "";

    /// <summary>True when the clock makes this species sleep at all (diurnal animals at night).</summary>
    public bool SleepsAtNight => Activity == "diurno";
}

/// <summary>The <c>sono</c> block of <c>plains_fauna.json</c>: the switch and one entry per species / variant id.</summary>
public sealed class SleepSettings
{
    /// <summary>False turns the new sleep off (the animals keep their old routine at night).</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>Seconds in a shelter before it really sleeps (eyes closed); until then it is lying, settling.</summary>
    public float SettleSeconds { get; set; } = 2.5f;
    /// <summary>One entry per species or variant id (coelho, coelho_lunar, javali, javali_ferro, pato, cervo, ...).</summary>
    public Dictionary<string, SpeciesSleep> Especies { get; set; } = new();

    /// <summary>The entry for <paramref name="id"/>, falling back to <paramref name="fallback"/> (a variant without its own line uses its species'), or null.</summary>
    public SpeciesSleep? Of(string id, string? fallback = null)
    {
        if (!Enabled) return null;
        if (Especies.TryGetValue(id, out var s)) return s;
        return fallback != null && Especies.TryGetValue(fallback, out var f) ? f : null;
    }
}

/// <summary>
/// The pure sleep rules (T13): whether an individual sleeps at an hour (with its seeded spread), how far the player wakes
/// it by how they move, and the breathing curve the drawings use. No nodes, no RNG: the same seed and hour always give the
/// same answer, so a block loaded again at night puts the same animals asleep in the same places.
/// </summary>
public static class SleepRules
{
    /// <summary>
    /// True when the individual <paramref name="variation"/> sleeps at <paramref name="hour"/>. A negative hour (no sky:
    /// the test map, the checks) never sleeps; species that are not diurnal never sleep by the clock.
    /// </summary>
    public static bool IsSleepHour(SpeciesSleep? s, float hour, int variation)
    {
        if (s == null || hour < 0 || !s.SleepsAtNight) return false;
        float k = Spread(variation) * s.SpreadHours;
        return InRange(hour, s.SleepFrom + k, s.WakeAt + k);
    }

    /// <summary>True when <paramref name="hour"/> is inside [from, to) on a 24 h clock (wrapping past midnight).</summary>
    public static bool InRange(float hour, float from, float to)
    {
        hour = Mathf.PosMod(hour, 24); from = Mathf.PosMod(from, 24); to = Mathf.PosMod(to, 24);
        return from <= to ? hour >= from && hour < to : hour >= from || hour < to;
    }

    /// <summary>0 … 1, fixed per individual (its seeded variation).</summary>
    public static float Spread(int variation)
    {
        unchecked
        {
            uint h = (uint)variation * 2654435761u ^ 0x9E3779B9u;
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            return (h & 0xFFFF) / 65535f;
        }
    }

    /// <summary>How close the player must come to wake it, by how they move.</summary>
    public static float WakeRadius(SpeciesSleep s, Disturbance d) => d switch
    {
        Disturbance.Still => s.WakeStill,
        Disturbance.Sneak => s.WakeSneak,
        Disturbance.Loud => s.WakeLoud,
        _ => s.WakeWalk,
    };

    /// <summary>The player's noise as a <see cref="Disturbance"/>.</summary>
    public static Disturbance FromNoise(Characters.Player.NoiseLevel n) => n switch
    {
        Characters.Player.NoiseLevel.Still => Disturbance.Still,
        Characters.Player.NoiseLevel.Sneak => Disturbance.Sneak,
        Characters.Player.NoiseLevel.Walk => Disturbance.Walk,
        _ => Disturbance.Loud,
    };

    /// <summary>The breathing now, 0 (out) … 1 (in), a slow sine of <see cref="SpeciesSleep.BreathSeconds"/>.</summary>
    public static float Breath(float t, float seconds, float phase = 0) => 0.5f + 0.5f * Mathf.Sin((t / Mathf.Max(0.5f, seconds) + phase) * Mathf.Tau);
}
