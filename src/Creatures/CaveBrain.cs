using Godot;
using SpiritOfMurin.Caves;

namespace SpiritOfMurin.Creatures;

/// <summary>T11: what a cave creature is doing.</summary>
public enum CaveState
{
    /// <summary>At home, still (a bat hangs from the ceiling).</summary>
    Rest,
    /// <summary>It noticed the swordsman: it turns and closes in, head up.</summary>
    Alert,
    /// <summary>The warning: the body tells the attack (the badger plants its paws, the spider raises its forelegs, the bear rears).</summary>
    Warn,
    /// <summary>The attack: a straight dash or a short pounce, in the direction fixed at the warning.</summary>
    Attack,
    /// <summary>The opening: off balance, turned away (the spider backs to the wall). Now you can step in.</summary>
    Recover,
    /// <summary>Going home (the swordsman left its range).</summary>
    Return,
    /// <summary>Bats: flying off at a noise.</summary>
    Flutter,
}

/// <summary>
/// T11 — the shared behaviour of the cave creatures, from their numbers (<see cref="CaveSpeciesDef"/>): rest → notice →
/// warning (its own length) → attack (a dash or a pounce, direction fixed when the warning starts) → opening → again, inside
/// a leash from home; out of range it goes home. Bats ("revoada") only fly off at a noise and settle again. Pure: no nodes.
/// </summary>
public sealed class CaveBrain
{
    /// <summary>The numbers.</summary>
    public CaveSpeciesDef S { get; }
    /// <summary>Its home (where it rests and returns).</summary>
    public Vector2 Home { get; }
    /// <summary>Where it is.</summary>
    public Vector2 Position { get; set; }
    /// <summary>Where it faces.</summary>
    public Vector2 Facing { get; private set; } = Vector2.Right;
    /// <summary>What it does now.</summary>
    public CaveState State { get; private set; }
    /// <summary>Seconds in the state.</summary>
    public float StateTime { get; private set; }
    /// <summary>The attack's direction (fixed when the warning starts).</summary>
    public Vector2 AttackDir { get; private set; } = Vector2.Right;
    /// <summary>Health left.</summary>
    public float Health { get; private set; }
    /// <summary>Health at full.</summary>
    public float HealthMax { get; }
    /// <summary>True once it was struck (it does not go back to sleep while you are near).</summary>
    public bool Provoked { get; private set; }

    private float _cool, _travelled, _recoverFor, _seed;
    private bool _hitDone;

    /// <summary>One frame's result: the velocity and whether the attack reached the swordsman.</summary>
    public readonly record struct Step(Vector2 Velocity, bool HitPlayer);

    /// <summary>A creature of <paramref name="s"/> at <paramref name="home"/>, with <paramref name="health"/>.</summary>
    public CaveBrain(CaveSpeciesDef s, Vector2 home, float health, float seed = 0)
    {
        S = s; Home = home; Position = home; Health = HealthMax = Mathf.Max(0.1f, health); _seed = seed;
    }

    /// <summary>The share of the warning done (0-1), for the drawing.</summary>
    public float WarnProgress => State == CaveState.Warn ? Mathf.Clamp(StateTime / Mathf.Max(0.05f, S.WarnSeconds), 0, 1) : 0;

    /// <summary>The share of the opening done (0-1).</summary>
    public float RecoverProgress => State == CaveState.Recover ? Mathf.Clamp(StateTime / Mathf.Max(0.05f, _recoverFor), 0, 1) : 0;

    /// <summary>True while it threatens (warning, attack, opening): the combat assist and the focus read it.</summary>
    public bool Threatening => State is CaveState.Warn or CaveState.Attack;

    private void Enter(CaveState s) { State = s; StateTime = 0; }

    /// <summary>
    /// One frame. <paramref name="player"/> is the swordsman's position, <paramref name="sneaking"/> true with Shift (it
    /// notices at half the distance), <paramref name="noise"/> true when he runs, strikes or mines nearby (the bats fly off).
    /// </summary>
    public Step Tick(float dt, Vector2 player, bool sneaking, bool noise)
    {
        StateTime += dt;
        _cool = Mathf.Max(0, _cool - dt);
        Vector2 to = player - Position;
        float dist = to.Length();
        if (S.Attack == "revoada") return Bat(dt, dist, noise, sneaking, player);
        float sense = S.Perceive * (sneaking ? 0.5f : 1f);
        bool homeFar = player.DistanceTo(Home) > S.Leash;
        switch (State)
        {
            case CaveState.Rest:
                if (dist < sense || (Provoked && dist < S.Leash)) Enter(CaveState.Alert);
                return new Step(Vector2.Zero, false);
            case CaveState.Alert:
                if (dist > 0.01f) Facing = to / dist;
                if (homeFar || dist > sense * 1.8f) { Enter(CaveState.Return); return new Step(Vector2.Zero, false); }
                if (dist <= S.Reach && _cool <= 0) { AttackDir = Facing; Enter(CaveState.Warn); return new Step(Vector2.Zero, false); }
                return new Step(dist > S.Reach * 0.8f ? Facing * S.Speed : Vector2.Zero, false);
            case CaveState.Warn:
                if (StateTime >= S.WarnSeconds) { _travelled = 0; _hitDone = false; Enter(CaveState.Attack); }
                return new Step(Vector2.Zero, false);
            case CaveState.Attack:
            {
                _travelled += S.AttackSpeed * dt;
                bool hit = false;
                if (!_hitDone && dist < S.BodyRadius + 9) { hit = true; _hitDone = true; }
                if (_travelled >= S.AttackDistance) StartRecover(0);
                return new Step(AttackDir * S.AttackSpeed, hit);
            }
            case CaveState.Recover:
                if (StateTime >= _recoverFor) { _cool = S.Cooldown; Enter(CaveState.Alert); return new Step(Vector2.Zero, false); }
                // the dash skids on and stops, turned away; the pounce backs off toward the wall (home)
                if (S.Attack == "bote") { var back = Home - Position; return new Step(back.LengthSquared() > 16 ? back.Normalized() * S.Speed * 1.2f : Vector2.Zero, false); }
                return new Step(AttackDir * S.AttackSpeed * Mathf.Max(0, 0.35f - StateTime), false);
            case CaveState.Return:
            {
                var back = Home - Position;
                if (!homeFar && dist < sense * 0.8f) { Enter(CaveState.Alert); return new Step(Vector2.Zero, false); }
                if (back.LengthSquared() < 16) { Enter(CaveState.Rest); Provoked = false; return new Step(Vector2.Zero, false); }
                Facing = back.Normalized();
                return new Step(Facing * S.Speed, false);
            }
        }
        return new Step(Vector2.Zero, false);
    }

    // the bats: hanging still; a noise (or the swordsman close without Shift) sends them flying round their roost for a while
    private Step Bat(float dt, float dist, bool noise, bool sneaking, Vector2 player)
    {
        if (State is CaveState.Rest or CaveState.Return)
        {
            if (noise && dist < S.Perceive || !sneaking && dist < S.Perceive * 0.45f) { Enter(CaveState.Flutter); _recoverFor = 3.5f + (_seed % 1f) * 2f; }
            else if (State == CaveState.Return)
            {
                var back = Home - Position;
                if (back.LengthSquared() < 9) { Enter(CaveState.Rest); return new Step(Vector2.Zero, false); }
                Facing = back.Normalized(); return new Step(Facing * S.Speed * 0.6f, false);
            }
            else return new Step(Vector2.Zero, false);
        }
        // 2026-12-02: a provoked bat keeps fluttering round the swordsman while he stays inside its leash
        bool chasing = Provoked && S.Damage > 0 && player.DistanceTo(Home) <= S.Leash;
        if (chasing && StateTime > _recoverFor) _recoverFor = StateTime + 1.5f;
        if (StateTime > _recoverFor) { Enter(CaveState.Return); Provoked = false; return new Step(Vector2.Zero, false); }
        float t = StateTime * 2.6f + _seed;
        Vector2 centre = chasing ? player : Home;
        float rx = chasing ? 22 : 46, ry = chasing ? 14 : 28;
        var target = centre + new Vector2(Mathf.Cos(t) * rx, Mathf.Sin(t * 1.7f) * ry);
        var v = target - Position;
        Facing = v.LengthSquared() > 0.01f ? v.Normalized() : Facing;
        // the bite: a passing flier close enough, once per bite_cooldown (never every frame)
        bool bite = false;
        if (S.Damage > 0 && _cool <= 0 && dist < S.BodyRadius + S.BiteReach) { bite = true; _cool = Mathf.Max(0.2f, S.BiteCooldown); AttackDir = dist > 0.01f ? (player - Position) / dist : Facing; }
        return new Step(v.LengthSquared() > 4 ? v.Normalized() * S.Speed : Vector2.Zero, bite);
    }

    private void StartRecover(float extra) { _recoverFor = S.RecoverSeconds + extra; Enter(CaveState.Recover); }

    /// <summary>The attack met a wall: it stops off balance (the opening).</summary>
    public void Blocked() { if (State == CaveState.Attack) StartRecover(0.2f); }

    /// <summary>The swordsman parried the attack: a longer opening.</summary>
    public void Parried() { if (State is CaveState.Attack or CaveState.Warn) StartRecover(S.ParriedExtra); }

    /// <summary>Regains Vida (a bat's bite that hurt), never above the maximum. Returns what was regained.</summary>
    public float Heal(float amount)
    {
        if (Health <= 0 || amount <= 0) return 0;
        float before = Health;
        Health = Mathf.Min(HealthMax, Health + amount);
        return Health - before;
    }

    /// <summary>A blow: health down; it wakes and turns to fight (bats fly off). Returns what happened.</summary>
    public HitResult TakeHit(float damage)
    {
        if (Health <= 0) return HitResult.None;
        Health -= damage;
        Provoked = true;
        if (Health <= 0) { Health = 0; return HitResult.Killed; }
        if (S.Attack == "revoada") { if (State != CaveState.Flutter) { Enter(CaveState.Flutter); _recoverFor = 4; } }
        else if (State is CaveState.Rest or CaveState.Return) Enter(CaveState.Alert);
        return HitResult.Damaged;
    }
}
