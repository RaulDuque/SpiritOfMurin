using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The shell's shape as data (<c>plains_tartaruga.json</c> → <c>shell</c>); see <see cref="TartarugaCasco"/>.</summary>
public sealed class TurtleShellData
{
    /// <summary>Width, px.</summary>
    public float Largura { get; set; } = 14;
    /// <summary>Dome height, px.</summary>
    public float Altura { get; set; } = 8;
    /// <summary>Scutes across the top row.</summary>
    public int Placas { get; set; } = 3;

    /// <summary>The drawing's shell.</summary>
    public TartarugaCasco ToCasco() => new() { Largura = Largura, Altura = Altura, Placas = Placas };
}

/// <summary>The turtle's numbers (T08b), from <c>assets/data/plains/plains_tartaruga.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class TurtleSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_tartaruga.json";
    /// <summary>Hours on the bank.</summary>
    public float DayFrom { get; set; } = 6;
    /// <summary>Hours on the bank.</summary>
    public float DayTo { get; set; } = 19;
    /// <summary>The slow walk (px/s).</summary>
    public float WalkSpeed { get; set; } = 6;
    /// <summary>How far it wanders from its place (px).</summary>
    public float WanderRadius { get; set; } = 30;
    /// <summary>Threat distance (px) with the player still.</summary>
    public float ThreatStill { get; set; } = 12;
    /// <summary>Threat distance sneaking.</summary>
    public float ThreatSneak { get; set; } = 18;
    /// <summary>Threat distance walking.</summary>
    public float ThreatWalk { get; set; } = 56;
    /// <summary>Threat distance fighting.</summary>
    public float ThreatLoud { get; set; } = 80;
    /// <summary>How long a threat must last before it withdraws (a hit withdraws it at once, after the damage).</summary>
    public float ReactSeconds { get; set; } = 0.3f;
    /// <summary>The wait withdrawn before peeking.</summary>
    public float WithdrawSeconds { get; set; } = 2.5f;
    /// <summary>The neck coming all the way out.</summary>
    public float PeekSeconds { get; set; } = 1.2f;
    /// <summary>Half the angle of the front (degrees).</summary>
    public float FrontHalfAngle { get; set; } = 70;
    /// <summary>Fraction of the damage the closed shell holds back from the front.</summary>
    public float FrontReduction { get; set; } = 0.9f;
    /// <summary>Hits it takes.</summary>
    public int Health { get; set; } = 3;
    /// <summary>Body radius for the blade.</summary>
    public float BodyRadius { get; set; } = 9;
    /// <summary>Chance of a Musgo-Antigo (the unit of the draw is the individual).</summary>
    public float RareChance { get; set; } = 0.05f;
    /// <summary>Reach (px) to pick the Musgo-Antigo's herb.</summary>
    public float HerbReach { get; set; } = 28;
    /// <summary>The drawing's shell.</summary>
    public TurtleShellData Shell { get; set; } = new();

    /// <summary>Parses the data.</summary>
    public static TurtleSettings Parse(string json) => JsonSerializer.Deserialize<TurtleSettings>(json, PlainsGenSettings.Json) ?? new TurtleSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static TurtleSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new TurtleSettings();

    private static TurtleSettings? _current;
    /// <summary>The loaded data (read once; <see cref="Reload"/> after an edit).</summary>
    public static TurtleSettings Current => _current ??= Load();
    /// <summary>Reads the file again (the Inspeção's live edits).</summary>
    public static TurtleSettings Reload() => _current = Load();
    /// <summary>Uses these numbers from now on (the Inspeção, before saving).</summary>
    public static void Use(TurtleSettings s) => _current = s;
}

/// <summary>The turtle's states.</summary>
public enum TurtleState
{
    /// <summary>Walking slowly or resting on the bank, head out.</summary>
    Walk,
    /// <summary>Withdrawn: the shell is closed (the front holds back the damage).</summary>
    Withdrawn,
    /// <summary>Peeking: the neck comes out bit by bit (the shell is open: the opening).</summary>
    Peek,
    /// <summary>In the creek at night.</summary>
    Hidden,
    /// <summary>Dead.</summary>
    Dead,
}

/// <summary>
/// The Tartaruga de Riacho's behaviour (T08b), pure (no nodes; unit-tested). It walks slowly around its place on the wet
/// bank; threatened (the player within the distance their way of moving allows, or a hit) it <b>withdraws</b>: the shell is
/// closed and a hit from the front loses <see cref="TurtleSettings.FrontReduction"/> of its damage. After
/// <see cref="TurtleSettings.WithdrawSeconds"/> with no new threat it <b>peeks</b>, the neck coming out over
/// <see cref="TurtleSettings.PeekSeconds"/> (the shell is open: full damage), then walks again. A threat while peeking
/// closes it again. The reduction is tied to the real state of the shell: closed ⇔ <see cref="TurtleState.Withdrawn"/>.
/// </summary>
public sealed class TurtleBrain
{
    private readonly TurtleSettings _s;
    private readonly int _variation;
    private Vector2 _wander;
    private float _wanderLeft;
    private int _wanderN;
    private float _threatTime;

    /// <summary>Current state.</summary>
    public TurtleState State { get; private set; } = TurtleState.Walk;
    /// <summary>Seconds in the current state.</summary>
    public float StateTime { get; private set; }
    /// <summary>Where it faces.</summary>
    public Vector2 Facing { get; private set; } = Vector2.Right;
    /// <summary>The body's position (world).</summary>
    public Vector2 Position { get; private set; }
    /// <summary>Its place on the bank.</summary>
    public Vector2 Home { get; }
    /// <summary>Health left.</summary>
    public float Health { get; private set; }
    /// <summary>True while the shell is closed.</summary>
    public bool ShellClosed => State == TurtleState.Withdrawn;
    /// <summary>0–1 how far the neck is out (0 withdrawn, 1 walking).</summary>
    public float Neck => State switch { TurtleState.Withdrawn => 0, TurtleState.Peek => Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.PeekSeconds), 0, 1), TurtleState.Walk => 1, _ => 0 };
    /// <summary>True while it is walking (not resting) this instant.</summary>
    public bool Moving { get; private set; }
    /// <summary>Times it withdrew (checks).</summary>
    public int Withdrawals { get; private set; }

    /// <summary>Creates the brain at its place with full health.</summary>
    public TurtleBrain(TurtleSettings s, Vector2 home, int variation) { _s = s; Home = home; Position = home; Health = s.Health; _variation = variation; }

    private void Enter(TurtleState st) { State = st; StateTime = 0; }

    /// <summary>The threat distance for the way the player moves.</summary>
    public static float ThreatDistance(TurtleSettings s, Disturbance d) => d switch { Disturbance.Still => s.ThreatStill, Disturbance.Sneak => s.ThreatSneak, Disturbance.Loud => s.ThreatLoud, _ => s.ThreatWalk };

    /// <summary>True for the hours the turtle is on the bank.</summary>
    public static bool IsDay(TurtleSettings s, float hour) => hour < 0 || (hour >= s.DayFrom && hour < s.DayTo);

    /// <summary>Advances by <paramref name="dt"/>; <paramref name="walkable"/> says whether a point is dry ground (null = anywhere).</summary>
    public void Update(float dt, Vector2 player, Disturbance d, float hour, System.Func<Vector2, bool>? walkable = null)
    {
        StateTime += dt;
        Moving = false;
        if (State == TurtleState.Dead) return;
        bool day = IsDay(_s, hour);
        if (!day && State is TurtleState.Walk or TurtleState.Hidden) { if (State != TurtleState.Hidden) Enter(TurtleState.Hidden); return; }
        if (day && State == TurtleState.Hidden) Enter(TurtleState.Walk);
        bool near = player.DistanceTo(Position) <= ThreatDistance(_s, d);
        _threatTime = near ? _threatTime + dt : 0;
        bool threat = _threatTime >= _s.ReactSeconds; // it takes a moment to react (a hit is at once)
        switch (State)
        {
            case TurtleState.Walk:
                if (threat) { Withdraw(); break; }
                _wanderLeft -= dt;
                if (_wanderLeft <= 0) PickWander();
                if (_wanderLeft > 1.2f)
                {
                    Vector2 to = _wander - Position;
                    if (to.Length() > 1)
                    {
                        Vector2 next = Position + to.Normalized() * _s.WalkSpeed * dt;
                        if (walkable == null || walkable(next)) { Position = next; Facing = to.Normalized(); Moving = true; }
                        else _wanderLeft = 0;
                    }
                }
                break;
            case TurtleState.Withdrawn:
                if (near) StateTime = 0; // still threatened: the wait starts over
                else if (StateTime >= _s.WithdrawSeconds) Enter(TurtleState.Peek);
                break;
            case TurtleState.Peek:
                if (threat) Withdraw();
                else if (StateTime >= _s.PeekSeconds) Enter(TurtleState.Walk);
                break;
        }
    }

    private void Withdraw() { Enter(TurtleState.Withdrawn); Withdrawals++; }

    // the next spot of its slow walk around its place (seeded), with a rest between walks
    private void PickWander()
    {
        _wanderN++;
        float a = Mathf.PosMod(_variation * 0.37f + _wanderN * 2.39996f, Mathf.Tau);
        float r = _s.WanderRadius * (0.3f + 0.7f * Mathf.PosMod(_variation * 0.11f + _wanderN * 0.618f, 1f));
        _wander = Home + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.6f) * r;
        _wanderLeft = 4f + Mathf.PosMod(_wanderN * 1.3f, 2f);
    }

    /// <summary>True when a hit coming from <paramref name="from"/> (world) is in front of the turtle.</summary>
    public bool IsFront(Vector2 from)
    {
        Vector2 to = from - Position;
        if (to.LengthSquared() < 0.01f) return true;
        return Mathf.RadToDeg(Mathf.Abs(Facing.AngleTo(to))) <= _s.FrontHalfAngle;
    }

    /// <summary>The damage a hit from <paramref name="from"/> does: cut by the closed shell from the front, whole otherwise.</summary>
    public float DamageFrom(float damage, Vector2 from) => ShellClosed && IsFront(from) ? damage * (1 - _s.FrontReduction) : damage;

    /// <summary>
    /// A hit from <paramref name="from"/>: <see cref="HitResult.Deflected"/> when the closed shell took it from the front (the
    /// little damage left still counts), <see cref="HitResult.Damaged"/> or <see cref="HitResult.Killed"/> otherwise. Any hit
    /// makes it withdraw (or keeps it withdrawn).
    /// </summary>
    public HitResult TakeHit(float damage, Vector2 from)
    {
        if (State is TurtleState.Dead or TurtleState.Hidden) return HitResult.None;
        bool shell = ShellClosed && IsFront(from);
        Health -= DamageFrom(damage, from);
        if (Health <= 0.001f) { Enter(TurtleState.Dead); return HitResult.Killed; }
        if (State != TurtleState.Withdrawn) Withdraw(); else StateTime = 0;
        return shell ? HitResult.Deflected : HitResult.Damaged;
    }

    /// <summary>The Musgo-Antigo: the unit of the draw is the individual (its place id) with the seed.</summary>
    public static bool IsRare(TurtleSettings s, int seed, string id) => FaunaRoll.Roll01(seed, id, 2) < s.RareChance;
}
