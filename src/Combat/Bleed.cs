using Godot;

namespace SpiritOfMurin.Combat;

/// <summary>
/// The bleeding's numbers (2026-12-02, the cave bat), from <c>assets/data/caverna/caverna.json</c> → <c>bleed</c>
/// (each key explained in its <c>_doc</c>). Separate from the viper's venom: the bleeding takes only Vida, in ticks.
/// </summary>
public sealed class BleedSettings
{
    /// <summary>Seconds one application lasts.</summary>
    public float Seconds { get; set; } = 6;
    /// <summary>Vida taken on each tick.</summary>
    public float TickDamage { get; set; } = 0.25f;
    /// <summary>Seconds between ticks.</summary>
    public float TickEvery { get; set; } = 1;
    /// <summary>What a new application does while bleeding: "renova" (back to <see cref="Seconds"/>), "soma" (adds, up to <see cref="MaxSeconds"/>) or "ignora".</summary>
    public string Reapply { get; set; } = "renova";
    /// <summary>The cap of "soma" (s).</summary>
    public float MaxSeconds { get; set; } = 12;
    /// <summary>The bleeding alone never takes Vida below this.</summary>
    public float HealthFloor { get; set; } = 1;
    /// <summary>When true, the Vida recovery paid with Vigor waits while bleeding (the free Ki is untouched).</summary>
    public bool BlocksLifeRecovery { get; set; } = true;
}

/// <summary>The bleeding on the swordsman: pure state, ticks Vida away; testable without the scene.</summary>
public sealed class Bleed
{
    private readonly BleedSettings _s;
    private float _tick;

    /// <summary>Creates it clean.</summary>
    public Bleed(BleedSettings s) { _s = s; }

    /// <summary>Seconds left (0 = not bleeding).</summary>
    public float Seconds { get; private set; }
    /// <summary>The longest it can last, for the bar.</summary>
    public float Max => _s.Reapply == "soma" ? Mathf.Max(_s.Seconds, _s.MaxSeconds) : _s.Seconds;
    /// <summary>True while bleeding.</summary>
    public bool Active => Seconds > 0;
    /// <summary>The settings in force.</summary>
    public BleedSettings Settings => _s;

    /// <summary>A new application, following <see cref="BleedSettings.Reapply"/>. Returns the seconds now.</summary>
    public float Apply()
    {
        if (!Active) { Seconds = _s.Seconds; _tick = 0; return Seconds; }
        Seconds = _s.Reapply switch
        {
            "soma" => Mathf.Min(Max, Seconds + _s.Seconds),
            "ignora" => Seconds,
            _ => Mathf.Max(Seconds, _s.Seconds),
        };
        return Seconds;
    }

    /// <summary>Sets the seconds left (a loaded journey), clamped to the cap.</summary>
    public void Set(float seconds) { Seconds = Mathf.Clamp(seconds, 0, Max); _tick = 0; }

    /// <summary>Stops it. Returns true when there was bleeding.</summary>
    public bool Cure() { bool had = Active; Seconds = 0; _tick = 0; return had; }

    /// <summary>Advances by <paramref name="dt"/>: the Vida taken now (ticks), never below the floor.</summary>
    public float Tick(float dt, float health)
    {
        if (!Active) return 0;
        float t = Mathf.Min(dt, Seconds);
        Seconds = Mathf.Max(0, Seconds - dt);
        _tick += t;
        float every = Mathf.Max(0.05f, _s.TickEvery), taken = 0;
        while (_tick >= every) { _tick -= every; taken += _s.TickDamage; }
        return Mathf.Clamp(health - _s.HealthFloor, 0, taken);
    }
}
