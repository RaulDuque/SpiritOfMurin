using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The fox's shape as data (<c>plains_raposa.json</c> → <c>shape</c>); see <see cref="RaposaForma"/>.</summary>
public sealed class FoxShapeData
{
    /// <summary>Body length, px.</summary>
    public float Corpo { get; set; } = 14;
    /// <summary>Snout length, px.</summary>
    public float Focinho { get; set; } = 4;
    /// <summary>Ear height, px.</summary>
    public float Orelha { get; set; } = 4;
    /// <summary>Tail length, px.</summary>
    public float Cauda { get; set; } = 11;
    /// <summary>Tail thickness, px.</summary>
    public float CaudaGrossura { get; set; } = 4;
    /// <summary>Leg length, px.</summary>
    public float Perna { get; set; } = 5;

    /// <summary>The drawing's shape.</summary>
    public RaposaForma ToForma() => new() { Corpo = Corpo, Focinho = Focinho, Orelha = Orelha, Cauda = Cauda, CaudaGrossura = CaudaGrossura, Perna = Perna };
}

/// <summary>The Raposa Ruiva's numbers (T08d), from <c>assets/data/plains/plains_raposa.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class FoxSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_raposa.json";
    /// <summary>Dawn activity, hours.</summary>
    public float DawnFrom { get; set; } = 5;
    /// <summary>Dawn activity, hours.</summary>
    public float DawnTo { get; set; } = 8.5f;
    /// <summary>Dusk activity, hours.</summary>
    public float DuskFrom { get; set; } = 17;
    /// <summary>Dusk activity, hours.</summary>
    public float DuskTo { get; set; } = 20.5f;
    /// <summary>Its ground around its den (px).</summary>
    public float TerritoryRadius { get; set; } = 220;
    /// <summary>How far it senses a visible rabbit (px).</summary>
    public float PreySense { get; set; } = 170;
    /// <summary>Listening (ears to the rabbit) before it rises.</summary>
    public float ListenSeconds { get; set; } = 0.9f;
    /// <summary>Rising and turning to the rabbit before it moves.</summary>
    public float OrientSeconds { get; set; } = 0.6f;
    /// <summary>Stalking speed (px/s).</summary>
    public float StalkSpeed { get; set; } = 26;
    /// <summary>Chasing speed (px/s).</summary>
    public float ChaseSpeed { get; set; } = 150;
    /// <summary>Fleeing speed (px/s).</summary>
    public float FleeSpeed { get; set; } = 150;
    /// <summary>Walking speed (px/s).</summary>
    public float WalkSpeed { get; set; } = 40;
    /// <summary>It starts the chase this close to the rabbit (or when the rabbit bolts).</summary>
    public float ChaseAt { get; set; } = 54;
    /// <summary>The contact that settles the catch (px).</summary>
    public float CatchRadius { get; set; } = 8;
    /// <summary>It gives up a chase after this long.</summary>
    public float ChaseGiveUpSeconds { get; set; } = 3.5f;
    /// <summary>It gives up when the rabbit opens this distance (px).</summary>
    public float ChaseGiveUpDistance { get; set; } = 190;
    /// <summary>Sniffing the last point before going back.</summary>
    public float SniffSeconds { get; set; } = 2.5f;
    /// <summary>The brake at a burrow's mouth.</summary>
    public float BrakeSeconds { get; set; } = 0.5f;
    /// <summary>Eating after a catch.</summary>
    public float FeedSeconds { get; set; } = 8;
    /// <summary>Resting after a hunt before looking for another rabbit.</summary>
    public float RestAfterHunt { get; set; } = 6;
    /// <summary>It notices the player (still) this far (px).</summary>
    public float NoticeStill { get; set; } = 60;
    /// <summary>It notices the player sneaking.</summary>
    public float NoticeSneak { get; set; } = 90;
    /// <summary>It notices the player walking.</summary>
    public float NoticeWalk { get; set; } = 150;
    /// <summary>It notices the player fighting.</summary>
    public float NoticeLoud { get; set; } = 200;
    /// <summary>It flees when the player comes this close (px).</summary>
    public float FleeAt { get; set; } = 85;
    /// <summary>Watching a still player, it goes back to what it did after this long.</summary>
    public float WatchSeconds { get; set; } = 2.5f;
    /// <summary>How long a flight lasts.</summary>
    public float FleeSeconds { get; set; } = 2.6f;
    /// <summary>Each zigzag leg of a flight.</summary>
    public float ZigzagSeconds { get; set; } = 0.35f;
    /// <summary>How far each zigzag leg swerves (degrees).</summary>
    public float ZigzagDegrees { get; set; } = 35;
    /// <summary>It looks for a bush this far to hide behind (px).</summary>
    public float CoverSearch { get; set; } = 160;
    /// <summary>The rabbit hears a stalking fox this far (px).</summary>
    public float RabbitHearStalk { get; set; } = 24;
    /// <summary>The rabbit hears a running fox this far (px).</summary>
    public float RabbitHearChase { get; set; } = 120;
    /// <summary>It never hunts the rabbits of the start's guaranteed burrows.</summary>
    public bool SpareStartRabbits { get; set; } = true;
    /// <summary>Hits it takes.</summary>
    public int Health { get; set; } = 3;
    /// <summary>Body radius for the blade.</summary>
    public float BodyRadius { get; set; } = 8;
    /// <summary>Chance of a Raposa Prateada (the unit of the draw is the individual).</summary>
    public float RareChance { get; set; } = 0.05f;
    /// <summary>The Prateada notices the player from this much farther.</summary>
    public float RareNoticeMult { get; set; } = 1.3f;
    /// <summary>The drawing's shape.</summary>
    public FoxShapeData Shape { get; set; } = new();

    /// <summary>Parses the data.</summary>
    public static FoxSettings Parse(string json) => JsonSerializer.Deserialize<FoxSettings>(json, PlainsGenSettings.Json) ?? new FoxSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static FoxSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new FoxSettings();
    private static FoxSettings? _current;
    /// <summary>The loaded data (read once; <see cref="Reload"/> after an edit).</summary>
    public static FoxSettings Current => _current ??= Load();
    /// <summary>Reads the file again (the Inspeção's live edits).</summary>
    public static FoxSettings Reload() => _current = Load();
}

/// <summary>The fox's states.</summary>
public enum FoxState
{
    /// <summary>Curled asleep at its den (outside its hours).</summary>
    Sleep,
    /// <summary>Sitting at its den, ears turning to the noises.</summary>
    Rest,
    /// <summary>It heard a rabbit: ears turned to it.</summary>
    Listen,
    /// <summary>It rises and turns to the rabbit.</summary>
    Orient,
    /// <summary>Low and slow toward the rabbit.</summary>
    Stalk,
    /// <summary>Full run after the rabbit.</summary>
    Chase,
    /// <summary>Braking at the burrow the rabbit dived into.</summary>
    Brake,
    /// <summary>Sniffing the last point where it sensed the rabbit.</summary>
    Sniff,
    /// <summary>Eating its catch.</summary>
    Feed,
    /// <summary>Walking back to its den.</summary>
    Return,
    /// <summary>Standing, watching the player.</summary>
    Watch,
    /// <summary>Running from the player, in zigzag, to cover.</summary>
    Flee,
    /// <summary>Dead.</summary>
    Dead,
}

/// <summary>A rabbit the fox can see this frame (filled by the fox's node from the real rabbits).</summary>
/// <param name="Id">The rabbit's id.</param>
/// <param name="Pos">Where it is.</param>
/// <param name="Visible">False inside its burrow (or dead).</param>
/// <param name="Burrow">Its burrow.</param>
/// <param name="Running">True while it bolts (alert, dashing, pausing between dashes).</param>
public readonly record struct FoxPrey(string Id, Vector2 Pos, bool Visible, Vector2 Burrow, bool Running);

/// <summary>
/// The Raposa Ruiva's behaviour (T08d), pure (no nodes). At its den at dawn and dusk it sits and listens; a rabbit in
/// sight makes it <b>listen</b> (ears to it), <b>rise and turn</b>, then <b>stalk</b> low and slow (the rabbit hears a
/// stalking fox only very close); near enough, or when the rabbit bolts, it <b>chases</b>. Three endings: the rabbit
/// reaches its burrow first (the fox <b>brakes</b>, sniffs and gives up), the fox <b>catches</b> it on contact (once), or
/// the player interrupts (the fox <b>flees</b> in zigzag to cover, and the rabbit may escape). A rabbit that gets far
/// enough, or a chase that lasts too long, is lost: it sniffs the last point and goes back. The player, seen far, makes
/// it <b>stop and watch</b>; coming on, it lowers the tail and flees. Outside its hours it sleeps at the den.
/// </summary>
public sealed class FoxBrain
{
    /// <summary>One update's output.</summary>
    /// <param name="Velocity">Where it wants to go now (px/s); the node steers it around trunks and rocks.</param>
    /// <param name="Caught">The rabbit caught this frame, or null.</param>
    public readonly record struct Step(Vector2 Velocity, string? Caught);

    private readonly FoxSettings _s;
    private readonly bool _rare;
    private Vector2 _sniffAt, _lastSeen, _fleeDir;
    private float _watchFrom, _zig;
    private int _zigSide = 1;
    private FoxState _beforeWatch;

    /// <summary>Current state.</summary>
    public FoxState State { get; private set; } = FoxState.Rest;
    /// <summary>Seconds in the current state.</summary>
    public float StateTime { get; private set; }
    /// <summary>Where it faces.</summary>
    public Vector2 Facing { get; private set; } = Vector2.Right;
    /// <summary>Its den (world).</summary>
    public Vector2 Home { get; }
    /// <summary>Health left.</summary>
    public float Health { get; private set; }
    /// <summary>The rabbit it is after (empty when none): the one its nose and ears point at.</summary>
    public string PreyId { get; private set; } = "";
    /// <summary>−1 … +1: the tail's flick at the last turn (which way it went).</summary>
    public float TailFlick { get; private set; }
    /// <summary>−1 … +1: ears turned toward the sound behind (−1) or ahead (+1).</summary>
    public float EarTurn { get; private set; }
    /// <summary>Seconds left before it looks for another rabbit.</summary>
    public float RestLeft { get; private set; }
    /// <summary>How hunts ended (checks and the report): caught, burrow, lost, interrupted.</summary>
    public Dictionary<string, int> Outcomes { get; } = new() { ["caught"] = 0, ["burrow"] = 0, ["lost"] = 0, ["interrupted"] = 0 };

    /// <summary>Creates the brain sitting at its den.</summary>
    public FoxBrain(FoxSettings s, Vector2 home, bool rare = false) { _s = s; Home = home; Health = s.Health; _rare = rare; }

    private void Enter(FoxState st) { State = st; StateTime = 0; }

    /// <summary>True in its hours: dawn and dusk (the Prateada also all night). A negative hour (no sky) counts as active.</summary>
    public static bool IsActive(FoxSettings s, float hour, bool rare)
    {
        if (hour < 0) return true;
        bool dawn = hour >= s.DawnFrom && hour < s.DawnTo, dusk = hour >= s.DuskFrom && hour < s.DuskTo;
        bool night = rare && (hour >= s.DuskFrom || hour < s.DawnTo);
        return dawn || dusk || night;
    }

    /// <summary>How far it notices the player for the way they move.</summary>
    public float NoticeDistance(Disturbance d) => (d switch { Disturbance.Still => _s.NoticeStill, Disturbance.Sneak => _s.NoticeSneak, Disturbance.Loud => _s.NoticeLoud, _ => _s.NoticeWalk }) * (_rare ? _s.RareNoticeMult : 1);

    /// <summary>True while it is after a rabbit (the rabbit can hear it: stalking low, or chasing).</summary>
    public bool Hunting => State is FoxState.Stalk or FoxState.Chase;

    /// <summary>
    /// Advances by <paramref name="dt"/>. <paramref name="prey"/> are the rabbits it may hunt (already filtered: alive, of
    /// its ground, not the start's); <paramref name="cover"/> finds the nearest bush to hide behind from a point.
    /// </summary>
    public Step Update(float dt, Vector2 pos, Vector2 player, Disturbance d, float hour, IReadOnlyList<FoxPrey> prey, Func<Vector2, Vector2?>? cover = null)
    {
        StateTime += dt;
        RestLeft = Mathf.Max(0, RestLeft - dt);
        TailFlick = Mathf.MoveToward(TailFlick, 0, dt * 2);
        if (State == FoxState.Dead) return new Step(Vector2.Zero, null);
        float dP = pos.DistanceTo(player);
        Vector2 fromP = dP > 0.01f ? (pos - player) / dP : -Facing;

        // the player first: too close, or loud within hearing, or still coming while it watches → it flees
        if (State is not (FoxState.Flee or FoxState.Sleep))
        {
            bool loud = d == Disturbance.Loud && dP <= NoticeDistance(d);
            bool coming = State == FoxState.Watch && dP < _watchFrom - 14;
            if (dP <= _s.FleeAt || loud || coming) { StartFlee(pos, fromP, cover); }
            else if (dP <= NoticeDistance(d) && State is FoxState.Rest or FoxState.Listen or FoxState.Orient or FoxState.Stalk or FoxState.Sniff or FoxState.Return or FoxState.Feed)
            {
                _beforeWatch = State; _watchFrom = dP; Face(-fromP); Enter(FoxState.Watch);
            }
        }
        else if (State == FoxState.Sleep && dP <= NoticeDistance(d) * 0.5f) StartFlee(pos, fromP, cover);

        FoxPrey? target = null;
        foreach (var r in prey) if (r.Id == PreyId) target = r;

        switch (State)
        {
            case FoxState.Sleep:
                if (IsActive(_s, hour, _rare)) Enter(FoxState.Rest);
                return Still();
            case FoxState.Rest:
            {
                if (!IsActive(_s, hour, _rare)) { Enter(FoxState.Sleep); return Still(); }
                if (pos.DistanceTo(Home) > 12) { Enter(FoxState.Return); return Still(); }
                EarTurn = Mathf.Sin(StateTime * 0.9f) * 0.8f; // ears turning to the field's noises
                if (RestLeft <= 0 && Pick(pos, prey) is { } p) { PreyId = p.Id; _lastSeen = p.Pos; EarTurn = Mathf.Sign(p.Pos.X - pos.X) * (Facing.X >= 0 ? 1 : -1); Enter(FoxState.Listen); }
                return Still();
            }
            case FoxState.Listen:
                if (target is not { Visible: true } tl) { EndHunt(pos, "lost"); return Still(); }
                _lastSeen = tl.Pos;
                if (StateTime >= _s.ListenSeconds) { Face(tl.Pos - pos); Enter(FoxState.Orient); }
                return Still();
            case FoxState.Orient:
                if (target is not { Visible: true } to) { EndHunt(pos, "lost"); return Still(); }
                _lastSeen = to.Pos; Face(to.Pos - pos);
                if (StateTime >= _s.OrientSeconds) Enter(FoxState.Stalk);
                return Still();
            case FoxState.Stalk:
            {
                if (target is not { } ts) { EndHunt(pos, "lost"); return Still(); }
                if (!ts.Visible) { _sniffAt = ts.Burrow; Outcomes["burrow"]++; Enter(FoxState.Sniff); return Still(); }
                _lastSeen = ts.Pos;
                if (pos.DistanceTo(ts.Pos) <= _s.ChaseAt || ts.Running) { Enter(FoxState.Chase); return Go(pos, ts.Pos, _s.ChaseSpeed); }
                return Go(pos, ts.Pos, _s.StalkSpeed);
            }
            case FoxState.Chase:
            {
                if (target is not { } tc) { EndHunt(pos, "lost"); return Still(); }
                if (!tc.Visible)
                {
                    // the rabbit reached its burrow first: brake at the mouth (or sniff the last point if far from it)
                    Outcomes["burrow"]++;
                    _sniffAt = tc.Burrow;
                    Enter(pos.DistanceTo(tc.Burrow) < 48 ? FoxState.Brake : FoxState.Sniff);
                    return Still();
                }
                float dist = pos.DistanceTo(tc.Pos);
                _lastSeen = tc.Pos;
                if (dist <= _s.CatchRadius)
                {
                    Outcomes["caught"]++;
                    string id = tc.Id; PreyId = ""; Enter(FoxState.Feed);
                    return new Step(Vector2.Zero, id);
                }
                if (StateTime >= _s.ChaseGiveUpSeconds || dist >= _s.ChaseGiveUpDistance) { _sniffAt = _lastSeen; Outcomes["lost"]++; Enter(FoxState.Sniff); return Still(); }
                return Go(pos, tc.Pos, _s.ChaseSpeed);
            }
            case FoxState.Brake:
                if (StateTime >= _s.BrakeSeconds) Enter(FoxState.Sniff);
                return Still();
            case FoxState.Sniff:
                if (pos.DistanceTo(_sniffAt) > 6 && StateTime < _s.SniffSeconds * 2) return Go(pos, _sniffAt, _s.WalkSpeed);
                if (StateTime >= _s.SniffSeconds) { PreyId = ""; RestLeft = _s.RestAfterHunt; Enter(FoxState.Return); }
                return Still();
            case FoxState.Feed:
                if (StateTime >= _s.FeedSeconds) { RestLeft = _s.RestAfterHunt; Enter(FoxState.Return); }
                return Still();
            case FoxState.Return:
                if (pos.DistanceTo(Home) <= 6) { Enter(IsActive(_s, hour, _rare) ? FoxState.Rest : FoxState.Sleep); return Still(); }
                if (RestLeft <= 0 && IsActive(_s, hour, _rare) && Pick(pos, prey) is { } pr) { PreyId = pr.Id; _lastSeen = pr.Pos; Enter(FoxState.Listen); return Still(); }
                return Go(pos, Home, _s.WalkSpeed);
            case FoxState.Watch:
                Face(-fromP);
                if (StateTime >= _s.WatchSeconds && dP > NoticeDistance(d) * 0.7f) Enter(_beforeWatch is FoxState.Stalk or FoxState.Listen or FoxState.Orient ? FoxState.Orient : FoxState.Return);
                return Still();
            case FoxState.Flee:
            {
                _zig -= dt;
                if (_zig <= 0) { _zig = _s.ZigzagSeconds; _zigSide = -_zigSide; TailFlick = _zigSide; }
                if (StateTime >= _s.FleeSeconds)
                {
                    if (dP <= NoticeDistance(d)) { StateTime = _s.FleeSeconds * 0.5f; _fleeDir = (fromP + _fleeDir).Normalized(); } // still followed: keeps going
                    else { RestLeft = _s.RestAfterHunt; Enter(FoxState.Return); return Still(); }
                }
                Vector2 v = _fleeDir.Rotated(Mathf.DegToRad(_s.ZigzagDegrees) * _zigSide);
                Face(v);
                return new Step(v * _s.FleeSpeed, null);
            }
        }
        return Still();
    }

    private void StartFlee(Vector2 pos, Vector2 fromPlayer, Func<Vector2, Vector2?>? cover)
    {
        if (State is FoxState.Stalk or FoxState.Chase or FoxState.Listen or FoxState.Orient) Outcomes["interrupted"]++;
        PreyId = "";
        _fleeDir = fromPlayer;
        // toward a bush, when one lies away from the player
        if (cover?.Invoke(pos) is { } c && (c - pos).LengthSquared() > 1 && (c - pos).Normalized().Dot(fromPlayer) > 0.1f) _fleeDir = (c - pos).Normalized().Lerp(fromPlayer, 0.35f).Normalized();
        _zig = _s.ZigzagSeconds;
        Enter(FoxState.Flee);
    }

    private void EndHunt(Vector2 pos, string how) { Outcomes[how]++; PreyId = ""; _sniffAt = _lastSeen; RestLeft = _s.RestAfterHunt; Enter(FoxState.Sniff); }

    // the nearest visible rabbit it can sense, inside its ground
    private FoxPrey? Pick(Vector2 pos, IReadOnlyList<FoxPrey> prey)
    {
        FoxPrey? best = null; float bd = float.MaxValue;
        foreach (var r in prey)
        {
            if (!r.Visible) continue;
            float d = pos.DistanceTo(r.Pos);
            if (d > _s.PreySense || r.Pos.DistanceTo(Home) > _s.TerritoryRadius) continue;
            if (d < bd) { bd = d; best = r; }
        }
        return best;
    }

    private Step Still() => new(Vector2.Zero, null);

    private Step Go(Vector2 pos, Vector2 to, float speed)
    {
        Vector2 v = to - pos;
        if (v.LengthSquared() < 0.25f) return Still();
        Face(v);
        return new Step(v.Normalized() * speed, null);
    }

    // turning: the tail flicks to the side of the turn
    private void Face(Vector2 v)
    {
        if (v.LengthSquared() < 0.01f) return;
        Vector2 n = v.Normalized();
        float turn = Facing.Cross(n);
        if (Mathf.Abs(turn) > 0.25f) TailFlick = Mathf.Sign(turn);
        Facing = n;
    }

    /// <summary>A hit: it loses health; true when it died. A hit fox flees.</summary>
    public HitResult TakeHit(float damage, Vector2 from)
    {
        if (State == FoxState.Dead) return HitResult.None;
        Health -= damage;
        if (Health <= 0.001f) { Enter(FoxState.Dead); return HitResult.Killed; }
        return HitResult.Damaged;
    }

    /// <summary>Called by the node after a hit that did not kill: it runs from where the blow came.</summary>
    public void Startle(Vector2 pos, Vector2 from, Func<Vector2, Vector2?>? cover)
    {
        if (State == FoxState.Dead) return;
        Vector2 away = (pos - from).LengthSquared() > 0.01f ? (pos - from).Normalized() : -Facing;
        StartFlee(pos, away, cover);
    }

    /// <summary>The Raposa Prateada: the unit of the draw is the individual (its den's id) with the seed.</summary>
    public static bool IsRare(FoxSettings s, int seed, string id) => FaunaRoll.Roll01(seed, id, 2) < s.RareChance;
}
