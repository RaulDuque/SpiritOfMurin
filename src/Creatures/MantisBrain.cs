using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The mantis's states.</summary>
public enum MantisState
{
    /// <summary>High guard: watching, edging closer inside its ground.</summary>
    Guard,
    /// <summary>The blade starts to move: the first strike is coming.</summary>
    Windup,
    /// <summary>The first strike (one blade).</summary>
    Strike1,
    /// <summary>The pause: the blade cocked back behind the head — the second strike is coming.</summary>
    Pause,
    /// <summary>The second strike (both blades, longer).</summary>
    Strike2,
    /// <summary>Low, blades on the ground: the opening.</summary>
    Open,
    /// <summary>Walking back to its spot.</summary>
    Return,
    /// <summary>Dead.</summary>
    Dead,
}

/// <summary>
/// The Louva-a-Deus Jade's behaviour (T08c, the Gafanhoto-Lâmina's rare), pure (no nodes; unit-tested). It waits in a
/// high guard and edges closer inside its ground; when the player is within <see cref="MantisSettings.Trigger"/> it winds
/// up and strikes <b>twice</b>: the first strike (<see cref="MantisSettings.Strike1Reach"/>), a <b>pause</b> with the blade
/// cocked back, the second strike (longer, <see cref="MantisSettings.Strike2Reach"/>), then the <b>opening</b>
/// (<see cref="MantisSettings.OpenSeconds"/>). Each strike has its own contact window and lands once. A parried strike
/// (<see cref="Parried"/>) pushes it back half a step; a parried second strike lengthens the opening.
/// </summary>
public sealed class MantisBrain
{
    /// <summary>One update's output.</summary>
    /// <param name="Position">Where it is (world).</param>
    /// <param name="Contact">0, or the strike (1 or 2) whose line reached the player this frame (once per strike).</param>
    public readonly record struct Step(Vector2 Position, int Contact);

    private readonly MantisSettings _s;
    private bool _contactThisStrike;
    private Vector2 _strikeFrom;
    private float _lunge;
    private float _openBonus;

    /// <summary>Current state.</summary>
    public MantisState State { get; private set; } = MantisState.Guard;
    /// <summary>Seconds in the current state.</summary>
    public float StateTime { get; private set; }
    /// <summary>Where it faces (and strikes).</summary>
    public Vector2 Facing { get; private set; } = Vector2.Right;
    /// <summary>Where it is (world).</summary>
    public Vector2 Position { get; private set; }
    /// <summary>Its spot (world): the tuft it took from a grasshopper.</summary>
    public Vector2 Home { get; }
    /// <summary>Health left.</summary>
    public float Health { get; private set; }
    /// <summary>Strikes that reached the player, parried or not (checks): first and second.</summary>
    public int Contacts1 { get; private set; }
    /// <summary>Second strikes that reached the player (checks).</summary>
    public int Contacts2 { get; private set; }
    /// <summary>Strikes parried (checks).</summary>
    public int ParriedCount { get; private set; }
    /// <summary>Seconds since the windup began, or −1 when no attack is running (its own clock).</summary>
    public float SinceWindup { get; private set; } = -1;

    /// <summary>Creates the brain on its spot with full health.</summary>
    public MantisBrain(MantisSettings s, Vector2 home) { _s = s; Home = home; Position = home; Health = s.Health; }

    private void Enter(MantisState st)
    {
        State = st; StateTime = 0; _contactThisStrike = false; _strikeFrom = Position;
        if (st == MantisState.Windup) SinceWindup = 0;
        else if (st is MantisState.Guard or MantisState.Return or MantisState.Dead) SinceWindup = -1;
    }

    /// <summary>The alert distance for the way the player moves.</summary>
    public static float AlertDistance(MantisSettings s, Disturbance d) => d switch { Disturbance.Still => s.AlertStill, Disturbance.Sneak => s.AlertSneak, Disturbance.Loud => s.AlertLoud, _ => s.AlertWalk };

    /// <summary>0–1 how far the current strike's blade is out.</summary>
    public float StrikeOut => State switch
    {
        MantisState.Strike1 => Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.Strike1Out), 0, 1),
        MantisState.Strike2 => Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.Strike2Out), 0, 1),
        _ => 0,
    };

    /// <summary>True during a strike's contact window.</summary>
    public bool Live => State == MantisState.Strike1 ? StateTime >= _s.Strike1Out && StateTime < _s.Strike1Out + _s.Strike1Active
        : State == MantisState.Strike2 && StateTime >= _s.Strike2Out && StateTime < _s.Strike2Out + _s.Strike2Active;

    /// <summary>The reach of the strike now (px).</summary>
    public float Reach => State == MantisState.Strike2 ? _s.Strike2Reach : _s.Strike1Reach;

    /// <summary>The tip of the strike now (world).</summary>
    public Vector2 Tip => Position + Facing * (Reach * StrikeOut);

    /// <summary>True while it is open (after the second strike): it does not strike back.</summary>
    public bool Vulnerable => State == MantisState.Open;

    /// <summary>Seconds the opening lasts this time (the parry bonus included).</summary>
    public float OpenFor => _s.OpenSeconds + _openBonus;

    /// <summary>Advances by <paramref name="dt"/> seconds; <paramref name="player"/> is where the player stands.</summary>
    public Step Update(float dt, Vector2 player, Disturbance d, bool canHit)
    {
        StateTime += dt;
        if (SinceWindup >= 0) SinceWindup += dt;
        if (State == MantisState.Dead) return new Step(Position, 0);
        float dist = player.DistanceTo(Position);
        Vector2 to = dist > 0.01f ? (player - Position) / dist : Facing;
        bool inGround = player.DistanceTo(Home) <= _s.TerritoryRadius + _s.Trigger;
        int contact = 0;
        switch (State)
        {
            case MantisState.Guard:
                if (dist <= AlertDistance(_s, d) && inGround)
                {
                    Facing = to;
                    if (dist <= _s.Trigger) Enter(MantisState.Windup);
                    else
                    {
                        Vector2 next = Position + to * _s.StalkSpeed * dt;
                        if (next.DistanceTo(Home) <= _s.TerritoryRadius) Position = next;
                    }
                }
                else if (Position.DistanceTo(Home) > 1) Enter(MantisState.Return);
                break;
            case MantisState.Windup:
                Facing = to; // it turns with the player until the strike leaves
                if (StateTime >= _s.WindupSeconds) Enter(MantisState.Strike1);
                break;
            case MantisState.Strike1:
                if (Live && !_contactThisStrike && canHit && ViperBrain.DistanceToSegment(player, Position, Tip) <= _s.ContactRadius) { _contactThisStrike = true; contact = 1; Contacts1++; }
                if (StateTime >= _s.Strike1Out + _s.Strike1Active) Enter(MantisState.Pause);
                break;
            case MantisState.Pause:
                Facing = to; // the cocked blade follows the player
                if (StateTime >= _s.PauseSeconds)
                {
                    _lunge = Mathf.Clamp(dist - _s.Strike2Gap, 0, _s.Strike2Lunge); // it steps in, but never through the player
                    Enter(MantisState.Strike2);
                }
                break;
            case MantisState.Strike2:
                // the second strike steps in as the blades sweep (the first one's hit pushed the player back)
                Position = _strikeFrom + Facing * (_lunge * Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.Strike2Out), 0, 1));
                if (Live && !_contactThisStrike && canHit && ViperBrain.DistanceToSegment(player, Position, Tip) <= _s.ContactRadius) { _contactThisStrike = true; contact = 2; Contacts2++; }
                if (StateTime >= _s.Strike2Out + _s.Strike2Active) Enter(MantisState.Open);
                break;
            case MantisState.Open:
                if (StateTime >= OpenFor) { _openBonus = 0; Enter(MantisState.Guard); }
                break;
            case MantisState.Return:
            {
                Vector2 back = Home - Position;
                float step = _s.WalkSpeed * dt;
                if (dist <= AlertDistance(_s, d) && inGround) { Enter(MantisState.Guard); break; }
                if (back.Length() <= step) { Position = Home; Enter(MantisState.Guard); }
                else { Position += back.Normalized() * step; Facing = back.Normalized(); }
                break;
            }
        }
        return new Step(Position, contact);
    }

    /// <summary>The strike <paramref name="strike"/> (1 or 2) was parried: pushed back half a step; the second one opens it longer.</summary>
    public void Parried(int strike)
    {
        if (State == MantisState.Dead) return;
        ParriedCount++;
        Position -= Facing * _s.ParryPush;
        _lunge = 0; _strikeFrom = Position; // a parried strike stops stepping in, from where the push left it
        if (strike == 2) _openBonus = _s.ParryOpenBonus;
    }

    /// <summary>A hit: it loses health (any state but dead); true when it died.</summary>
    public HitResult TakeHit(float damage)
    {
        if (State == MantisState.Dead) return HitResult.None;
        Health -= damage;
        if (Health > 0.001f) return HitResult.Damaged;
        Enter(MantisState.Dead);
        return HitResult.Killed;
    }
}
