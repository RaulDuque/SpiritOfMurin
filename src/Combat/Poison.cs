using Godot;

namespace SpiritOfMurin.Combat;

/// <summary>
/// The viper's venom on the player (T08b), pure (unit-tested). Each bite adds <c>seconds_per_bite</c>, renewing up to the
/// cap (<c>max_seconds</c>); while it lasts it drains Vida <b>and</b> Ki (the creator's decision) per second; alone it never
/// takes Vida below <c>health_floor</c> (a light venom). The Raiz Amarga neutralizes it (<see cref="Cure"/>).
/// Numbers in <c>assets/data/plains/plains_vibora.json</c> → <c>venom</c>.
/// </summary>
public sealed class Poison
{
    private readonly Creatures.VenomSettings _s;

    /// <summary>Creates it empty.</summary>
    public Poison(Creatures.VenomSettings s) { _s = s; }

    /// <summary>Seconds of venom left (0 = clean).</summary>
    public float Seconds { get; private set; }
    /// <summary>The cap (s), for the bar.</summary>
    public float Max => _s.MaxSeconds;
    /// <summary>True while poisoned.</summary>
    public bool Active => Seconds > 0;
    /// <summary>Bites taken since the last cure (checks).</summary>
    public int Bites { get; private set; }

    /// <summary>A bite: adds its seconds, up to the cap. Returns the seconds now.</summary>
    public float Bite() { Bites++; Seconds = Mathf.Min(_s.MaxSeconds, Seconds + _s.SecondsPerBite); return Seconds; }

    /// <summary>Sets the seconds left (a loaded journey), clamped to the cap.</summary>
    public void Set(float seconds) => Seconds = Mathf.Clamp(seconds, 0, _s.MaxSeconds);

    /// <summary>Neutralized (the Raiz Amarga). Returns true when there was venom to neutralize.</summary>
    public bool Cure() { bool had = Active; Seconds = 0; Bites = 0; return had; }

    /// <summary>
    /// Advances by <paramref name="dt"/>: how much Vida and Ki the venom takes now, given the current Vida (it stops taking
    /// Vida at the floor; the Ki keeps draining to 0).
    /// </summary>
    public (float Health, float Ki) Tick(float dt, float health)
    {
        if (!Active) return (0, 0);
        float t = Mathf.Min(dt, Seconds);
        Seconds = Mathf.Max(0, Seconds - dt);
        float hp = Mathf.Clamp(health - _s.HealthFloor, 0, _s.HealthPerSecond * t);
        return (hp, _s.KiPerSecond * t);
    }
}
