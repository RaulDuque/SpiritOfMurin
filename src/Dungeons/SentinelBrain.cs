using Godot;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Dungeons;

/// <summary>T12: what the sentinel is doing.</summary>
public enum SentinelState
{
    /// <summary>A statue on its plinth.</summary>
    Still,
    /// <summary>Waking: dust from the shoulders, the eyes lighting.</summary>
    Wake,
    /// <summary>Walking slowly toward the swordsman (never out of its chamber).</summary>
    Approach,
    /// <summary>The warning: the sword raised, the dust, the eyes bright. The way follows you, then locks.</summary>
    Warn,
    /// <summary>The wide arc.</summary>
    Strike,
    /// <summary>The opening: the stone cracked, off balance.</summary>
    Recover,
    /// <summary>Back to its plinth (the swordsman left the chamber).</summary>
    Return,
    /// <summary>Fallen in pieces.</summary>
    Fallen,
}

/// <summary>
/// T12 — the Estátua da Mestra's rhythm, pure (no nodes): still until the swordsman comes within <c>perceive</c> → wakes →
/// walks slowly → within reach, the warning (the sword raised; the way follows you for a fraction of it, then locks) → a wide
/// slow arc (<c>reach</c>, <c>arc_degrees</c>) → a long opening (longer when parried) → again. It never leaves its chamber
/// (<c>leash</c>): out of it, the swordsman is let go and it walks back to its plinth.
/// </summary>
public sealed class SentinelBrain
{
    /// <summary>The numbers.</summary>
    public SentinelDef S { get; }
    /// <summary>Its plinth.</summary>
    public Vector2 Home { get; }
    /// <summary>Where it is.</summary>
    public Vector2 Position { get; set; }
    /// <summary>Where it faces.</summary>
    public Vector2 Facing { get; private set; } = Vector2.Down;
    /// <summary>The state.</summary>
    public SentinelState State { get; private set; }
    /// <summary>Seconds in the state.</summary>
    public float StateTime { get; private set; }
    /// <summary>Health left.</summary>
    public float Health { get; private set; }
    /// <summary>Strikes so far (one contact each).</summary>
    public int Strikes { get; private set; }

    private float _cool, _extra;
    private int _hitStrike = -1;

    /// <summary>One frame's result: where it walks and whether its strike reached the swordsman.</summary>
    public readonly record struct Step(Vector2 Velocity, bool HitPlayer);

    /// <summary>A sentinel of <paramref name="s"/> on its plinth at <paramref name="home"/>.</summary>
    public SentinelBrain(SentinelDef s, Vector2 home) { S = s; Home = home; Position = home; Health = s.Health; }

    private void Enter(SentinelState st) { State = st; StateTime = 0; }

    /// <summary>Progress in the state (0 → 1) for the drawing.</summary>
    public float Progress => State switch
    {
        SentinelState.Wake => Mathf.Clamp(StateTime / Mathf.Max(0.01f, S.Wake), 0, 1),
        SentinelState.Warn => Mathf.Clamp(StateTime / Mathf.Max(0.01f, S.Warn), 0, 1),
        SentinelState.Strike => Mathf.Clamp(StateTime / Mathf.Max(0.01f, S.Active), 0, 1),
        SentinelState.Recover => Mathf.Clamp(StateTime / Mathf.Max(0.01f, S.Recover + _extra), 0, 1),
        _ => 0,
    };

    /// <summary>True while the warning or the strike is on (the near bar, the threat).</summary>
    public bool Threatening => State is SentinelState.Warn or SentinelState.Strike;

    /// <summary>The strike's half angle (radians).</summary>
    public float HalfArc => Mathf.DegToRad(S.ArcDegrees / 2);

    /// <summary>True when a point (with its body radius) is inside the strike's arc now (the same area the assist mode draws).</summary>
    public bool InArc(Vector2 p, float bodyRadius)
    {
        var v = p - Position;
        float d = v.Length();
        if (d > S.Reach + bodyRadius) return false;
        if (d < 4) return true;
        return Mathf.Abs(Facing.AngleTo(v)) <= HalfArc + Mathf.Atan2(bodyRadius, d);
    }

    /// <summary>Advances it; <paramref name="player"/> is the swordsman's feet.</summary>
    public Step Tick(float dt, Vector2 player, float playerRadius)
    {
        StateTime += dt; _cool = Mathf.Max(0, _cool - dt);
        if (State == SentinelState.Fallen) return default;
        Vector2 to = player - Position;
        float d = to.Length();
        bool inside = player.DistanceTo(Home) <= S.Leash + S.Reach;
        switch (State)
        {
            case SentinelState.Still:
                if (d <= S.Perceive) Enter(SentinelState.Wake);
                return default;
            case SentinelState.Wake:
                if (d > 1) Facing = to / d;
                if (StateTime >= S.Wake) Enter(SentinelState.Approach);
                return default;
            case SentinelState.Approach:
                if (!inside) { Enter(SentinelState.Return); return default; }
                if (d > 1) Facing = to / d;
                if (d <= S.Reach * 0.85f && _cool <= 0) { Enter(SentinelState.Warn); return default; }
                if (d <= S.Reach * 0.6f) return default;
                var next = Position + Facing * S.Speed * dt;
                if (next.DistanceTo(Home) > S.Leash) return default;
                return new Step(Facing * S.Speed, false);
            case SentinelState.Warn:
                if (StateTime < S.Warn * S.TrackFraction && d > 1) Facing = to / d;
                if (StateTime >= S.Warn) { Enter(SentinelState.Strike); Strikes++; }
                return default;
            case SentinelState.Strike:
            {
                bool hit = _hitStrike != Strikes && InArc(player, playerRadius);
                if (hit) _hitStrike = Strikes;
                if (StateTime >= S.Active) { Enter(SentinelState.Recover); _extra = 0; }
                return new Step(Vector2.Zero, hit);
            }
            case SentinelState.Recover:
                if (StateTime >= S.Recover + _extra) { _cool = S.Cooldown; Enter(inside ? SentinelState.Approach : SentinelState.Return); }
                return default;
            case SentinelState.Return:
            {
                if (inside && d <= S.Perceive) { Enter(SentinelState.Approach); return default; }
                var v = Home - Position;
                if (v.Length() < 3) { Facing = Vector2.Down; Enter(SentinelState.Still); return default; }
                Facing = v.Normalized();
                return new Step(Facing * S.Speed, false);
            }
        }
        return default;
    }

    /// <summary>Its strike was parried: a longer opening.</summary>
    public void Parried() { if (State == SentinelState.Strike) { Enter(SentinelState.Recover); } _extra = S.ParriedExtra; }

    /// <summary>A hit. Struck while still, it wakes at once (T12b: unless <paramref name="wake"/> is false — a dark watcher stays dark).</summary>
    public HitResult TakeHit(float damage, bool wake = true)
    {
        if (State == SentinelState.Fallen) return HitResult.None;
        Health -= damage;
        if (Health <= 0.001f) { Enter(SentinelState.Fallen); return HitResult.Killed; }
        if (wake && State is SentinelState.Still) Enter(SentinelState.Wake);
        return HitResult.Damaged;
    }

    /// <summary>T12b: goes dark where it stands (a watcher whose turn ended): still, facing down, its strike count kept.</summary>
    public void Rest() { if (State != SentinelState.Fallen) { Facing = Vector2.Down; Enter(SentinelState.Still); } }

    /// <summary>T12b: lights up (a watcher whose turn begins): it wakes at once, wherever the swordsman is.</summary>
    public void Rouse() { if (State != SentinelState.Fallen) { _cool = 0; Enter(SentinelState.Wake); } }

    /// <summary>Fallen already (the saved state).</summary>
    public void SetFallen() { Health = 0; Enter(SentinelState.Fallen); }
}
