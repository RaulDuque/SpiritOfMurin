using System;
using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Creatures;

/// <summary>Something a cut can reach.</summary>
public interface IHittable
{
    /// <summary>World state id.</summary>
    string CreatureId { get; }
    /// <summary>Feet position.</summary>
    Vector2 GlobalPosition { get; }
    /// <summary>Body radius for the blade test.</summary>
    float BodyRadius { get; }
    /// <summary>False when hidden or dead.</summary>
    bool CanBeHit { get; }
    /// <summary>Applies a blade hit.</summary>
    HitResult ReceiveHit(float damage);
    /// <summary>Raised when it dies, with where it fell.</summary>
    event Action<IHittable, Vector2>? Died;
    /// <summary>Kind for data lookups ("rabbit", "boar").</summary>
    string Kind { get; }
    /// <summary>Its level (fixed for the seed and its id).</summary>
    int Level { get; }
    /// <summary>Remaining hits it can take.</summary>
    int HealthLeft { get; }
    /// <summary>Hits it had at full health.</summary>
    int HealthMax { get; }
    /// <summary>Health left, exact (damage can be fractional: FOR, the Reforço, a critical).</summary>
    float HealthExact { get; }
}

/// <summary>
/// Coelho de Campo: grazes by its burrow, hears the player by how they move, raises its ears, runs to
/// the burrow in two dashes and hides; peeks out again later. Behaviour in <see cref="RabbitBrain"/>.
/// </summary>
public partial class Rabbit : CharacterBody2D, IHittable
{
    /// <summary>Tuning (RabbitTuning.tres).</summary>
    public RabbitTuning Tuning { get; set; } = new();
    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <summary>The player it listens for.</summary>
    public Player? Target { get; set; }
    /// <summary>Its burrow, world pixels.</summary>
    public Vector2 BurrowAt { get; set; }
    /// <summary>Seed for its hops.</summary>
    public int Variation { get; set; }
    /// <summary>The behaviour.</summary>
    public RabbitBrain Brain { get; private set; } = null!;
    /// <summary>T08i: true for the Coelho Lunar (warier, faster, a moon glow; its tuning comes already changed).</summary>
    public bool Lunar { get; set; }
    /// <summary>T08i: the hour (0-24) for the Coelho Lunar's dusk and night; null = day.</summary>
    public Func<float>? Hour { get; set; }
    /// <summary>T08i: the Coelho Lunar's glow now (0 … 1).</summary>
    public float Glow => !Lunar ? 0 : LunarRabbitSettings.Current.Night(Hour?.Invoke() ?? 12) ? LunarRabbitSettings.Current.GlowNight : LunarRabbitSettings.Current.GlowDay;
    /// <summary>The name in the focus line.</summary>
    public string DisplayName => Lunar ? "Coelho Lunar" : "Coelho de Campo";
    /// <inheritdoc />
    public float BodyRadius => Tuning.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain.Visible;
    /// <inheritdoc />
    public string Kind => "rabbit";
    /// <inheritdoc />
    public int Level { get; set; } = 1;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Brain.Health - 0.001f);
    /// <summary>Health left, exact (damage can be fractional: a reinforced knife cut takes 1.1).</summary>
    public float HealthExact => Brain.Health;
    /// <inheritdoc />
    public int HealthMax => Tuning.Health;
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    private float _time, _hitFlash, _dive;
    private bool _wasVisible = true;

    /// <summary>Seconds running (the art's animations).</summary>
    public float AnimTime => _time;
    internal Plains.PlainsGenerator? ArtTerrain { get; init; }
    internal float HopPhase { get; private set; }
    internal bool Hopping { get; private set; }
    internal int ArtSide { get; private set; } = 1;
    private RabbitState _strideState;
    /// <summary>0-0.2: the white flash of a hit.</summary>
    public float HitFlash => _hitFlash;
    /// <summary>Seconds left of the dive into the burrow (0 = not diving).</summary>
    public float DiveLeft => _dive;
    /// <summary>True from the moment it starts diving into the burrow until it is out again (checks).</summary>
    public bool Dived { get; private set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        Brain = new RabbitBrain(Tuning, BurrowAt, Variation);
        // T13: its sleep (no sky = the test map: it never sleeps; the Coelho Lunar has its own line, "sempre")
        if (Hour != null) Brain.SleepRule = FaunaSettings.Current.Sono.Of(Lunar ? "coelho_lunar" : "coelho", "coelho");
        CollisionLayer = 4; CollisionMask = 1 | Plains.PlainsWorld.WaterLayer; // deep water still blocks the animals
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 4 } });
        AddToGroup("creatures");
    }

    /// <summary>How far the target can be heard right now.</summary>
    public float HearRadius => Target == null ? 0 : Target.Noise switch
    {
        Player.NoiseLevel.Still => Tuning.HearStill,
        Player.NoiseLevel.Sneak => Tuning.HearSneak,
        Player.NoiseLevel.Walk => Tuning.HearWalk,
        _ => Tuning.HearLoud,
    };

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _time += dt; _hitFlash = Mathf.Max(0, _hitFlash - dt); _dive = Mathf.Max(0, _dive - dt);
        if (Brain.State == RabbitState.Dead) return;
        Vector2 player = Target?.GlobalPosition ?? new Vector2(1e6f, 1e6f);
        // T08d: a hunting fox is a threat too — it hears a stalking fox only very close, a running one from far; the
        // nearest threat (by how far inside its hearing it is) is the one it runs from, the same way it runs from you
        float heard = HearRadius * FaunaWeather.RabbitHearing; // T09: heavy rain hides the steps
        Brain.HideFactor = FaunaWeather.RabbitBurrow; // T09: and keeps it longer in the burrow
        var (threat, hear) = (player, heard);
        float best = heard > 0 ? GlobalPosition.DistanceTo(player) / heard : float.MaxValue;
        foreach (var n in GetTree().Cached("foxes"))
        {
            if (n is not Fox f || !IsInstanceValid(f) || !f.Brain.Hunting) continue;
            float r = f.Brain.State == FoxState.Stalk ? FoxSettings.Current.RabbitHearStalk : FoxSettings.Current.RabbitHearChase;
            float k = GlobalPosition.DistanceTo(f.GlobalPosition) / Mathf.Max(1, r);
            if (k < best) { best = k; threat = f.GlobalPosition; hear = r; }
        }
        Brain.Hour = Hour?.Invoke() ?? -1;
        if (Brain.Asleep) Brain.Startle = WakeThreat(player);
        Velocity = Brain.Update(dt, GlobalPosition, threat, hear);
        if (Lunar && Brain.State is RabbitState.Dash1 or RabbitState.Dash2 && LunarRabbitSettings.Current.Night(Hour?.Invoke() ?? 12)) Velocity *= LunarRabbitSettings.Current.NightDashMult; // T08i: faster at dusk and night
        Vector2 before = GlobalPosition;
        MoveAndSlide();
        float distance = before.DistanceTo(GlobalPosition);
        var state = Brain.State;
        if (Mathf.Abs(Brain.Facing.X) > .05f) ArtSide = Brain.Facing.X < 0 ? -1 : 1;
        // The actual path after contact drives the stride, including the Lunar speed bonus.
        bool dash = state is RabbitState.Dash1 or RabbitState.Dash2;
        bool advance = distance > .001f && (dash || state is RabbitState.Graze or RabbitState.ToShelter);
        // Keep the phase over a blocked frame. Only a new gait starts a new cycle.
        if (state != _strideState) HopPhase = 0;
        if (advance) HopPhase = Mathf.PosMod(HopPhase + distance / (dash ? 34f : 16f), 1);
        Hopping = advance;
        _strideState = state;
        // into the burrow: a short dive instead of vanishing (T07)
        if (_wasVisible && !Brain.Visible && Brain.State == RabbitState.Hidden) { _dive = FaunaSettings.Current.RabbitDiveSeconds; Dived = true; }
        if (Brain.Visible && !_wasVisible) { Dived = false; _dive = 0; }
        _wasVisible = Brain.Visible;
        Visible = Brain.Visible || _dive > 0;
        this.RedrawIfOnScreen();
    }

    /// <summary>
    /// T13: what wakes it while it sleeps: you within the wake radius for how you move (rain hides the steps as it does by
    /// day), a hunting fox or a wolf within <c>wake_predator</c>. Null when nothing does.
    /// </summary>
    private Vector2? WakeThreat(Vector2 player)
    {
        var s = Brain.SleepRule;
        if (s == null) return null;
        if (Target != null && GlobalPosition.DistanceTo(player) <= SleepRules.WakeRadius(s, SleepRules.FromNoise(Target.Noise)) * FaunaWeather.RabbitHearing) return player;
        foreach (var n in GetTree().Cached("foxes"))
            if (n is Fox f && IsInstanceValid(f) && f.Brain.Hunting && GlobalPosition.DistanceTo(f.GlobalPosition) <= s.WakePredator) return f.GlobalPosition;
        foreach (var n in GetTree().Cached("wolves"))
            if (n is Wolf w && IsInstanceValid(w) && w.CanBeHit && GlobalPosition.DistanceTo(w.GlobalPosition) <= s.WakePredator) return w.GlobalPosition;
        return null;
    }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage)
    {
        var r = Brain.TakeHit(damage);
        if (r == HitResult.Killed) Died?.Invoke(this, GlobalPosition);
        else if (r == HitResult.Damaged) _hitFlash = 0.2f;
        return r;
    }

    /// <summary>T08d: true when a fox caught it (no hunting XP for the player; its carcass is the one chance to take its parts).</summary>
    public bool CaughtByFox { get; private set; }

    /// <summary>T08d: a fox reached it in the open: it dies once (the world keeps it dead and leaves one carcass). False when it was already safe in its burrow or dead.</summary>
    public bool CatchByFox()
    {
        if (!Brain.Visible) return false;
        CaughtByFox = true;
        return ReceiveHit(1000) == HitResult.Killed;
    }

    /// <inheritdoc />
    public override void _Draw() => SpiritOfMurin.Elements.CoelhoArt.Draw(this); // the picture: src/Elements/Fauna/CoelhoArt.cs

}
