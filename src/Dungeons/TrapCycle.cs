using Godot;

namespace SpiritOfMurin.Dungeons;

/// <summary>T12: where a trap is in its cycle.</summary>
public enum TrapPhase
{
    /// <summary>Armed and waiting for a foot (plates).</summary>
    Armed,
    /// <summary>The warning: the plate sinks and raises dust, the blade moves in its rail, the dart's opening shows.</summary>
    Warn,
    /// <summary>It hurts now.</summary>
    Active,
    /// <summary>The safe pause after (a disarmable trap can be disarmed now).</summary>
    Pause,
    /// <summary>Fired once and spent for good ("uma_vez"), or disarmed.</summary>
    Spent,
}

/// <summary>
/// T12 — one trap's timing and area, pure (no nodes): aviso → ativo → pausa, repeated ("ciclo"), fired by a foot and re-armed
/// ("pisar"), or once ("uma_vez"). The same geometry and times that compute the damage are what the assist mode draws.
/// One firing is one contact: <see cref="TryHit"/> answers true once per firing, however long the swordsman stays in it.
/// </summary>
public sealed class TrapCycle
{
    /// <summary>The kind's numbers.</summary>
    public TrapDef Def { get; }
    /// <summary>Where it is (a plate's centre; a blade's or dart's strip start), local px.</summary>
    public Vector2 At { get; }
    /// <summary>The strip's way (blades and darts).</summary>
    public Vector2 Dir { get; }
    /// <summary>The strip's length (blades and darts).</summary>
    public float Length { get; }
    /// <summary>The phase now.</summary>
    public TrapPhase Phase { get; private set; }
    /// <summary>Seconds in the phase.</summary>
    public float PhaseTime { get; private set; }
    /// <summary>How many times it fired (the id of the firing: one contact each).</summary>
    public int Firings { get; private set; }

    private int _hitFiring = -1;

    /// <summary>A trap of <paramref name="def"/> at <paramref name="at"/>; cycling ones start at <paramref name="offset"/> seconds into their cycle.</summary>
    public TrapCycle(TrapDef def, Vector2 at, Vector2 dir, float length, float offset = 0)
    {
        Def = def; At = at; Dir = dir.LengthSquared() > 0.001f ? dir.Normalized() : Vector2.Right; Length = length;
        if (def.Mode == "ciclo")
        {
            Phase = TrapPhase.Pause;
            Advance(Mathf.PosMod(offset, Cycle), false);
        }
        else Phase = TrapPhase.Armed;
    }

    /// <summary>A whole cycle's length (warning + active + pause).</summary>
    public float Cycle => Mathf.Max(0.05f, Def.Warn + Def.Active + Def.Pause);

    /// <summary>Progress through the warning (0 → 1).</summary>
    public float WarnProgress => Phase == TrapPhase.Warn ? Mathf.Clamp(PhaseTime / Mathf.Max(0.01f, Def.Warn), 0, 1) : Phase == TrapPhase.Active ? 1 : 0;
    /// <summary>Progress through the active part (0 → 1).</summary>
    public float ActiveProgress => Phase == TrapPhase.Active ? Mathf.Clamp(PhaseTime / Mathf.Max(0.01f, Def.Active), 0, 1) : 0;
    /// <summary>True while it hurts (T12b: a flag that gave way stays a hole through its pause).</summary>
    public bool Hurts => Phase == TrapPhase.Active || Def.Kind == "desaba" && Phase == TrapPhase.Pause;
    /// <summary>True while it may be disarmed ([use] during the pause, or while armed and quiet).</summary>
    public bool CanDisarm => Def.Disarmable && Phase is TrapPhase.Pause or TrapPhase.Armed;

    /// <summary>
    /// Advances the timing. <paramref name="stepped"/>: a foot on the plate now (a plate armed for "pisar" or "uma_vez" starts
    /// its warning). Returns true on the frame the warning starts (the sound and the dust).
    /// </summary>
    public bool Advance(float dt, bool stepped)
    {
        bool started = false;
        if (Phase == TrapPhase.Spent) return false;
        if (Phase == TrapPhase.Armed)
        {
            if (!stepped) return false;
            Enter(TrapPhase.Warn);
            return true;
        }
        PhaseTime += dt;
        for (int guard = 0; guard < 8; guard++)
        {
            float left;
            switch (Phase)
            {
                case TrapPhase.Warn:
                    left = PhaseTime - Def.Warn;
                    if (left < 0) return started;
                    Enter(TrapPhase.Active); Firings++; PhaseTime = left;
                    continue;
                case TrapPhase.Active:
                    left = PhaseTime - Def.Active;
                    if (left < 0) return started;
                    if (Def.Mode == "uma_vez") { Enter(TrapPhase.Spent); return started; }
                    Enter(TrapPhase.Pause); PhaseTime = left;
                    continue;
                case TrapPhase.Pause:
                    left = PhaseTime - Def.Pause;
                    if (left < 0) return started;
                    if (Def.Mode == "ciclo") { Enter(TrapPhase.Warn); PhaseTime = left; started = true; continue; }
                    Enter(TrapPhase.Armed);
                    return started;
                default:
                    return started;
            }
        }
        return started;
    }

    private void Enter(TrapPhase p) { Phase = p; PhaseTime = 0; }

    /// <summary>Disarmed for good (or a saved spent trap).</summary>
    public void Disarm() => Enter(TrapPhase.Spent);

    /// <summary>True when a local point is on the plate (the foot that fires it).</summary>
    public bool OnPlate(Vector2 p) => Def.Kind switch
    {
        "placa" => p.DistanceTo(At) <= Def.Trigger,
        "desaba" => Mathf.Abs(p.X - At.X) <= Def.Trigger && Mathf.Abs(p.Y - At.Y) <= Def.Trigger, // T12b: the foot on the cracked flag
        _ => false,
    };

    /// <summary>T12b: true for the kinds whose area is round (a plate, a steam vent).</summary>
    public bool Round => Def.Kind is "placa" or "vapor";

    /// <summary>T12b: true for the kinds a light leap passes over (a plate, a flag that gives way).</summary>
    public bool Underfoot => Def.Kind is "placa" or "desaba";

    /// <summary>True when a local point is inside the struck area (the plate's circle, or the strip).</summary>
    public bool Contains(Vector2 p, float bodyRadius = 0)
    {
        if (Round) return p.DistanceTo(At) <= Def.Reach + bodyRadius;
        if (Def.Kind == "desaba") return Mathf.Abs(p.X - At.X) <= Def.Reach && Mathf.Abs(p.Y - At.Y) <= Def.Reach; // the feet over the hole (the body's middle, no margin)
        var v = p - At;
        float along = v.Dot(Dir), across = Mathf.Abs(v.X * Dir.Y - v.Y * Dir.X);
        return along >= -bodyRadius && along <= Length + bodyRadius && across <= Def.Width / 2 + bodyRadius;
    }

    /// <summary>The struck strip's corners (blades and darts), for the drawing and the assist mode.</summary>
    public Vector2[] StripCorners()
    {
        var n = new Vector2(-Dir.Y, Dir.X) * (Def.Width / 2);
        return new[] { At + n, At + Dir * Length + n, At + Dir * Length - n, At - n };
    }

    /// <summary>
    /// True once per firing when the swordsman at <paramref name="p"/> is in the area while it hurts (standing on a plate for
    /// many frames is still one contact). <paramref name="airborne"/>: off the ground (a light leap) — plates do not reach.
    /// </summary>
    public bool TryHit(Vector2 p, float bodyRadius, bool airborne)
    {
        if (!Hurts || _hitFiring == Firings || Def.Damage <= 0 && Def.Effect == "dano") return false;
        if (airborne && Underfoot) return false;
        if (!Contains(p, bodyRadius)) return false;
        _hitFiring = Firings;
        return true;
    }
}
