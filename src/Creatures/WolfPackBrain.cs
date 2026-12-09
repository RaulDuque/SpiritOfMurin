using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The wolf's shape as data (<c>plains_lobo.json</c> → <c>shape</c>); see <see cref="LoboForma"/>.</summary>
public sealed class WolfShapeData
{
    /// <summary>Body length, px.</summary>
    public float Corpo { get; set; } = 16;
    /// <summary>Snout length, px.</summary>
    public float Focinho { get; set; } = 4;
    /// <summary>Ear height, px.</summary>
    public float Orelha { get; set; } = 4;
    /// <summary>Tail length, px.</summary>
    public float Cauda { get; set; } = 9;
    /// <summary>Leg length, px.</summary>
    public float Perna { get; set; } = 7;
    /// <summary>The alpha's size against a common wolf's.</summary>
    public float Alfa { get; set; } = 1.25f;
    /// <summary>The pup's size against a common wolf's (pedido 2026-12-02).</summary>
    public float Filhote { get; set; } = 0.6f;

    /// <summary>The drawing's shape.</summary>
    public LoboForma ToForma() => new() { Corpo = Corpo, Focinho = Focinho, Orelha = Orelha, Cauda = Cauda, Perna = Perna, Alfa = Alfa, Filhote = Filhote };
}

/// <summary>The wolf pack's numbers (T08f), from <c>assets/data/plains/plains_lobo.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class WolfSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_lobo.json";
#pragma warning disable CS1591 // each key is explained in the JSON's _doc
    public int PackMin { get; set; } = 5;
    public int PackMax { get; set; } = 9;
    public float BlackShare { get; set; } = 0.5f;
    public float TerritoryRadius { get; set; } = 150;
    public float RestSecondsMin { get; set; } = 4;
    public float RestSecondsMax { get; set; } = 10;
    public float PatrolSeconds { get; set; } = 4;
    public float SniffSeconds { get; set; } = 1.6f;
    public float PatrolSpeed { get; set; } = 34;
    public float NoticeStill { get; set; } = 60;
    public float NoticeSneak { get; set; } = 100;
    public float NoticeWalk { get; set; } = 200;
    public float NoticeLoud { get; set; } = 260;
    public float RestingNoticeMult { get; set; } = 0.6f;
    public float AlertSeconds { get; set; } = 0.7f;
    public float HowlSeconds { get; set; } = 1.2f;
    public float HowlBuffSeconds { get; set; } = 8;
    public float HowlCooldownMult { get; set; } = 0.6f;
    public float ChaseSpeed { get; set; } = 118;
    public float CircleSpeed { get; set; } = 92;
    public float CircleRadius { get; set; } = 72;
    public float AlphaCircleMult { get; set; } = 1.3f;
    public float OrbitDegrees { get; set; } = 22;
    public int MaxBiters { get; set; } = 1;
    public float FeintDistance { get; set; } = 26;
    public float FeintSeconds { get; set; } = 0.6f;
    public float FeintChance { get; set; } = 0.35f;
    public float TellSeconds { get; set; } = 0.55f;
    public float TellTrackFraction { get; set; } = 0.7f;
    public float LungeSpeed { get; set; } = 230;
    public float LungeDistance { get; set; } = 84;
    public float BiteRadius { get; set; } = 11;
    public float BiteDamage { get; set; } = 1.5f;
    public float AlphaBiteDamage { get; set; } = 3;
    public float RecoverSeconds { get; set; } = 0.9f;
    public float ParryRecoverBonus { get; set; } = 0.6f;
    public float ParryPush { get; set; } = 14;
    public float AttackCooldown { get; set; } = 2.4f;
    public int AlphaAttackEvery { get; set; } = 3;
    public float LeashRadius { get; set; } = 560;
    public float RetreatLosses { get; set; } = 0.4f;
    public float RetreatHealth { get; set; } = 0.45f;
    public float RetreatDistance { get; set; } = 360;
    public float AlphaCoverSeconds { get; set; } = 2.2f;
    public float RegroupSeconds { get; set; } = 10;
    public float NightFrom { get; set; } = 19.5f;
    public float NightTo { get; set; } = 5.5f;
    public float NightNoticeMult { get; set; } = 1.25f;
    public float NightCooldownMult { get; set; } = 0.7f;
    public bool DeerHunt { get; set; } = true;
    public float DeerHuntRange { get; set; } = 1800;
    public float HuntFrom { get; set; } = 18;
    public float HuntTo { get; set; } = 6;
    public float DeerCircleRadius { get; set; } = 96;
    public float HuntGiveUpSeconds { get; set; } = 40;
    public float FeedSeconds { get; set; } = 14;
    public float HuntRestSeconds { get; set; } = 120;
    public float DeerBiteDamage { get; set; } = 1.5f;
    public float HealthWolf { get; set; } = 5;
    public float HealthAlpha { get; set; } = 10;
    public float BodyRadiusWolf { get; set; } = 9;
    public float BodyRadiusAlpha { get; set; } = 12;
    public float RareChance { get; set; } = 0.01f;
    public float RareHealthMult { get; set; } = 1.4f;
    public float RareDamageMult { get; set; } = 1.3f;
    public float RareCooldownMult { get; set; } = 0.8f;
    public float TrackSpacing { get; set; } = 18;
    public float AlphaTrackSpacing { get; set; } = 22;
    // pedido do criador 2026-12-02 (vitais e lobos): the night territory, the hunt of any animal, the meal, the pups
    public float HuntTerritoryRadius { get; set; } = 320;
    public bool NightNoRetreat { get; set; } = true;
    public List<string> PreyKinds { get; set; } = new() { "rabbit", "boar", "fox", "pheasant", "deer" };
    public float PreyBiteDamage { get; set; } = 1.5f;
    public float PreyCircleRadius { get; set; } = 56;
    public float FeedGuardRadius { get; set; } = 160;
    public float FeedReach { get; set; } = 24;
    public float PupChance { get; set; } = 0.35f;
    public int PupsMin { get; set; } = 1;
    public int PupsMax { get; set; } = 3;
    public float PupHealth { get; set; } = 2;
    public float PupDamageMult { get; set; } = 1.3f;
    public float PupDenRadius { get; set; } = 36;
    public float PupSpeed { get; set; } = 40;
    public float PupRestSecondsMin { get; set; } = 1.5f;
    public float PupRestSecondsMax { get; set; } = 5;
    public float BodyRadiusPup { get; set; } = 6;
#pragma warning restore CS1591
    /// <summary>The drawing's shape.</summary>
    public WolfShapeData Shape { get; set; } = new();

    /// <summary>Parses the data.</summary>
    public static WolfSettings Parse(string json) => JsonSerializer.Deserialize<WolfSettings>(json, PlainsGenSettings.Json) ?? new WolfSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static WolfSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new WolfSettings();
    private static WolfSettings? _current;
    /// <summary>The loaded data (read once; <see cref="Reload"/> after an edit).</summary>
    public static WolfSettings Current => _current ??= Load();
    /// <summary>Reads the file again (the Inspeção's live edits).</summary>
    public static WolfSettings Reload() => _current = Load();
}

/// <summary>A wolf's coat.</summary>
public enum WolfCoat
{
    /// <summary>Black, charcoal.</summary>
    Negro,
    /// <summary>Silver-grey to white.</summary>
    Cinza,
}

/// <summary>One wolf's state.</summary>
public enum WolfState
{
    /// <summary>Lying down, resting.</summary>
    Rest,
    /// <summary>Walking the edge of the territory.</summary>
    Patrol,
    /// <summary>Nose to the ground.</summary>
    Sniff,
    /// <summary>Up, ears forward, growling: it noticed you.</summary>
    Alert,
    /// <summary>The alpha's howl (coordinates the pack).</summary>
    Howl,
    /// <summary>Running to its place in the ring.</summary>
    Chase,
    /// <summary>Circling in the ring round the target.</summary>
    Circle,
    /// <summary>A short dart in and back (it does not bite).</summary>
    Feint,
    /// <summary>The bite's warning: low, the red !, the head following, then locked.</summary>
    Tell,
    /// <summary>The bite: a straight lunge that passes through.</summary>
    Lunge,
    /// <summary>After the lunge: the opening.</summary>
    Recover,
    /// <summary>Running off (the pack retreats).</summary>
    Retreat,
    /// <summary>The alpha covering the retreat, between you and the pack.</summary>
    Cover,
    /// <summary>Eating a deer it caught.</summary>
    Feed,
    /// <summary>Walking back to the den.</summary>
    Return,
    /// <summary>Dead.</summary>
    Dead,
}

/// <summary>The whole pack's phase.</summary>
public enum PackPhase
{
    /// <summary>Resting, patrolling, sniffing at the den.</summary>
    Calm,
    /// <summary>Someone noticed: the alert, then the alpha's howl.</summary>
    Alarm,
    /// <summary>Hunting the player: the ring, feints and bites.</summary>
    Hunt,
    /// <summary>Hunting the deer herd (T08e link).</summary>
    HuntDeer,
    /// <summary>Eating a deer.</summary>
    Feed,
    /// <summary>Retreating (losses): the alpha last.</summary>
    Retreat,
    /// <summary>Walking back to the den.</summary>
    Return,
}

/// <summary>One member of the pack.</summary>
public sealed class WolfMember
{
#pragma warning disable CS1591 // a plain record of the brain's state
    public int Index;
    public bool Alpha;
    public bool Pup;
    public WolfCoat Coat;
    public WolfState State = WolfState.Rest;
    public float StateTime, ActivityLeft, Health, HealthMax, Cooldown, Travel, ExtraRecover, Slot;
    public float AlertAt = float.PositiveInfinity;
    public Vector2 Pos, Facing = Vector2.Right, Goal, Spot;
    public bool HitThis;
    public int Cycle, Salt;
    public bool Alive => State != WolfState.Dead;
#pragma warning restore CS1591
}

/// <summary>An animal the pack may hunt (filled by the pack's node from the real animals).</summary>
/// <param name="Id">The animal's id.</param>
/// <param name="Pos">Where it is.</param>
/// <param name="Antlered">True for a stag (the wolves bite the fawns, the does, the stragglers).</param>
/// <param name="Territory">True for an animal inside the hunt territory (any hour; pedido 2026-12-02); false for a deer of a herd within <c>deer_hunt_range</c> (dusk and night only).</param>
public readonly record struct WolfPrey(string Id, Vector2 Pos, bool Antlered, bool Territory = false);

/// <summary>
/// The Lobos da Planície pack's behaviour (T08f), pure (no nodes). <b>Calm:</b> each wolf to its own rhythm — lying down,
/// walking the edge of the territory, nose to the ground. <b>Alarm:</b> the first to notice you (lying, it notices later;
/// at night farther) gets up and growls; the alert spreads; the <b>alpha howls</b> (the pack gathers, attacks come faster for
/// a while). <b>Hunt:</b> the common wolves spread into a ring round you and turn it; one at a time (<c>max_biters</c>) a
/// wolf crouches with the red <b>!</b> (the head following, then locked), lunges in a line, bites once on contact and
/// passes through — the recovery is the opening; the others feint (short darts in and back) to distract; the alpha keeps
/// farther out and every few bites leads a heavier one. <b>Retreat:</b> after losses (or the alpha down) the pack runs off,
/// the alpha covering between you and them and leaving last; then they regroup and go home. At dusk and night the pack
/// also hunts a deer herd within range: it rings the herd and bites the fawns and stragglers while the stags defend.
/// </summary>
public sealed class WolfPackBrain
{
    /// <summary>One wolf's output for an update.</summary>
    /// <param name="Velocity">Where it wants to go (px/s).</param>
    /// <param name="HitPlayer">True on the frame its bite reaches the player.</param>
    /// <param name="Bit">The deer it bit this frame, or null.</param>
    public readonly record struct Step(Vector2 Velocity, bool HitPlayer, string? Bit);

    private readonly WolfSettings _s;
    private readonly int _seed;
    private readonly string _packId;
    private float _clock, _phaseTime, _buff, _huntRest, _orbit;
    private int _attacks;
    private Vector2 _retreatTo, _feedAt;
    private bool _night, _wounded, _territoryHunt;
    private string? _focus, _feedId;
    private float _feedTime;
    private readonly List<WolfMember> _alertBuffer = new();

    /// <summary>The members, by index (0 is the alpha).</summary>
    public List<WolfMember> Members { get; } = new();
    /// <summary>The phase.</summary>
    public PackPhase Phase { get; private set; } = PackPhase.Calm;
    /// <summary>The den.</summary>
    public Vector2 Home { get; }
    /// <summary>True for the Alfa Carmesim pack (the alpha is the rare one).</summary>
    public bool Crimson { get; }
    /// <summary>Bites tried (checks).</summary>
    public int Attacks => _attacks;
    /// <summary>Retreats run (checks).</summary>
    public int Retreats { get; private set; }
    /// <summary>The centre of the ring now (you, or the herd), for the tracks and the assist mode.</summary>
    public Vector2 RingCenter { get; private set; }
    /// <summary>True while the alpha's howl drives the pack.</summary>
    public bool Howling => _buff > 0;
    /// <summary>The carcass the pack is eating (or will come back to), or null.</summary>
    public string? FeedingOn => _feedId;
    /// <summary>0 … 1: how much of the meal is eaten (<c>feed_seconds</c> of eating at the carcass).</summary>
    public float FeedProgress => _feedId == null ? 0 : Mathf.Clamp(_feedTime / Mathf.Max(0.1f, _s.FeedSeconds), 0, 1);
    /// <summary>The last meal eaten to the end (its carcass is consumed), or null.</summary>
    public string? MealEaten { get; private set; }
    /// <summary>True while any pup lives (the adults bite harder: <c>pup_damage_mult</c>).</summary>
    public bool HasPups
    {
        get { foreach (var m in Members) if (m.Pup && m.Alive) return true; return false; }
    }
    /// <summary>True while the pack hunts the player for the territory (the night rule, or guarding its meal).</summary>
    public bool TerritoryHunt => _territoryHunt;

    /// <summary>Builds the pack for its id and the seed: size, the alpha, the coats, the rare alpha.</summary>
    public WolfPackBrain(WolfSettings s, int seed, string packId, Vector2 home, Func<WolfMember, float>? healthOf = null, bool forceRare = false)
    {
        _s = s; _seed = seed; _packId = packId; Home = home;
        Crimson = forceRare || IsRarePack(s, seed, packId);
        int n = Size(s, seed, packId);
        for (int i = 0; i < n; i++)
        {
            var m = new WolfMember { Index = i, Alpha = i == 0 };
            m.Salt = (int)(FaunaRoll.Hash(seed, packId, 60 + i) & 0xFFFF);
            m.Coat = m.Alpha ? WolfCoat.Negro : FaunaRoll.Roll01(seed, packId + "#" + i, 61) < s.BlackShare ? WolfCoat.Negro : WolfCoat.Cinza;
            float baseHp = m.Alpha ? s.HealthAlpha * (Crimson ? s.RareHealthMult : 1) : s.HealthWolf;
            m.HealthMax = m.Health = healthOf?.Invoke(m) ?? baseHp;
            float a = R(m, 1) * Mathf.Tau, r = m.Alpha ? 6 : s.TerritoryRadius * (0.15f + 0.45f * R(m, 2));
            m.Spot = home + new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.65f);
            m.Pos = m.Spot; m.Goal = m.Spot;
            m.Facing = R(m, 3) < 0.5f ? Vector2.Left : Vector2.Right;
            m.State = m.Alpha || R(m, 4) < 0.55f ? WolfState.Rest : WolfState.Sniff;
            m.ActivityLeft = 0.5f + R(m, 5) * 4;
            Members.Add(m);
        }
        // the pups (pedido 2026-12-02): after the adults, by the den; they never fight
        int pups = Pups(s, seed, packId);
        for (int j = 0; j < pups; j++)
        {
            var m = new WolfMember { Index = n + j, Pup = true };
            m.Salt = (int)(FaunaRoll.Hash(seed, packId, 70 + j) & 0xFFFF);
            m.Coat = FaunaRoll.Roll01(seed, packId + "#" + m.Index, 61) < s.BlackShare ? WolfCoat.Negro : WolfCoat.Cinza;
            m.HealthMax = m.Health = healthOf?.Invoke(m) ?? s.PupHealth;
            float a = R(m, 1) * Mathf.Tau, r = s.PupDenRadius * (0.3f + 0.7f * R(m, 2));
            m.Spot = home + new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.65f);
            m.Pos = m.Spot; m.Goal = m.Spot;
            m.Facing = R(m, 3) < 0.5f ? Vector2.Left : Vector2.Right;
            m.State = WolfState.Rest;
            m.ActivityLeft = 0.5f + R(m, 5) * 3;
            Members.Add(m);
        }
    }

    /// <summary>How many pups the pack has: <c>pup_chance</c> per pack, then <c>pups_min</c>–<c>pups_max</c> (fixed by the seed and the place).</summary>
    public static int Pups(WolfSettings s, int seed, string packId)
    {
        if (s.PupChance <= 0 || FaunaRoll.Roll01(seed, packId, 53) >= s.PupChance) return 0;
        int lo = Math.Max(0, s.PupsMin), hi = Math.Max(lo, s.PupsMax);
        return lo + (int)(FaunaRoll.Roll01(seed, packId, 54) * (hi - lo + 1)) % (hi - lo + 1);
    }

    /// <summary>How many wolves the pack has (fixed by the seed and the place).</summary>
    public static int Size(WolfSettings s, int seed, string packId)
    {
        int lo = Math.Max(2, s.PackMin), hi = Math.Max(lo, s.PackMax);
        return lo + (int)(FaunaRoll.Roll01(seed, packId, 51) * (hi - lo + 1));
    }

    /// <summary>The Alfa Carmesim: one draw for the whole pack (1% per eligible pack), fixed by the seed and the place.</summary>
    public static bool IsRarePack(WolfSettings s, int seed, string packId) => FaunaRoll.Roll01(seed, packId, 52) < s.RareChance;

    private float R(WolfMember m, int salt) => FaunaRoll.Roll01(_seed, _packId + "#" + m.Index, salt * 37 + m.Cycle * 11);
    private static void Enter(WolfMember m, WolfState st) { m.State = st; m.StateTime = 0; }
    private void SetPhase(PackPhase p) { Phase = p; _phaseTime = 0; }

    /// <summary>The alpha (index 0), alive or not.</summary>
    public WolfMember Alpha => Members[0];
    /// <summary>The living adult wolves (the pups never fight: see <see cref="HasPups"/>).</summary>
    public IEnumerable<WolfMember> Alive
    {
        get { foreach (var m in Members) if (m.Alive && !m.Pup) yield return m; }
    }
    /// <summary>The adults, alive or not.</summary>
    public IEnumerable<WolfMember> Adults
    {
        get { foreach (var m in Members) if (!m.Pup) yield return m; }
    }
    /// <summary>True when <paramref name="p"/> is inside the hunt territory (<c>hunt_territory_radius</c> round the den).</summary>
    public bool InTerritory(Vector2 p) => p.DistanceTo(Home) <= _s.HuntTerritoryRadius;
    // at night (night_no_retreat) the pack does not give up while you are inside its territory
    private bool NoRetreatNow(Vector2 player) => _night && _s.NightNoRetreat && InTerritory(player);
    // inside the territory, or close to the meal the pack guards
    private bool Trespassing(Vector2 player) => InTerritory(player) || (_feedId != null && player.DistanceTo(_feedAt) <= _s.FeedGuardRadius);

    /// <summary>True in the night hours (decision 3, B: the pack is more aggressive at night).</summary>
    public static bool IsNight(WolfSettings s, float hour) => hour >= 0 && (s.NightFrom > s.NightTo ? hour >= s.NightFrom || hour < s.NightTo : hour >= s.NightFrom && hour < s.NightTo);
    /// <summary>True in the deer-hunting hours.</summary>
    public static bool IsHuntHour(WolfSettings s, float hour) => hour < 0 || (s.HuntFrom > s.HuntTo ? hour >= s.HuntFrom || hour < s.HuntTo : hour >= s.HuntFrom && hour < s.HuntTo);

    /// <summary>How far a wolf notices the player for the way they move, what it is doing and the hour.</summary>
    public float NoticeDistance(WolfMember m, Disturbance d)
    {
        float b = d switch { Disturbance.Still => _s.NoticeStill, Disturbance.Sneak => _s.NoticeSneak, Disturbance.Loud => _s.NoticeLoud, _ => _s.NoticeWalk };
        if (m.State == WolfState.Rest) b *= _s.RestingNoticeMult;
        if (_night) b *= _s.NightNoticeMult;
        return b;
    }

    /// <summary>The centre of the living wolves.</summary>
    public Vector2 Center()
    {
        Vector2 c = Vector2.Zero; int count = 0;
        foreach (var m in Members) if (m.Alive && !m.Pup) { c += m.Pos; count++; }
        return count == 0 ? Home : c / count;
    }

    // the pack has lost enough to give up: a share of the wolves, a share of the summed health, or the alpha
    private bool Beaten()
    {
        int n = 0, alive = 0; float hp = 0, max = 0;
        foreach (var m in Members) if (!m.Pup)
        {
            n++; if (m.Alive) alive++;
            hp += Mathf.Max(0, m.Health); max += m.HealthMax;
        }
        return !Alpha.Alive || n - alive >= Mathf.CeilToInt(n * _s.RetreatLosses) || hp <= max * _s.RetreatHealth;
    }

    /// <summary>
    /// Advances the pack and returns each wolf's step (dead ones: zero). <paramref name="deer"/>: the deer within
    /// <c>deer_hunt_range</c> of the den (null or empty: none); <paramref name="chooseAway"/> gets the pack's centre and the
    /// way away from the player and returns where to retreat on walkable ground.
    /// </summary>
    public Step[] Update(float dt, Vector2 player, Disturbance d, float hour, bool playerCanBeHit, IReadOnlyList<WolfPrey>? deer = null, Func<Vector2, Vector2, Vector2>? chooseAway = null)
    {
        _clock += dt; _phaseTime += dt; _buff = Mathf.Max(0, _buff - dt); _huntRest = Mathf.Max(0, _huntRest - dt);
        _night = IsNight(_s, hour);
        foreach (var m in Members) { m.StateTime += dt; m.Cooldown = Mathf.Max(0, m.Cooldown - dt); }
        var steps = new Step[Members.Count];

        // noticing the player (also while hunting deer: the player comes first)
        if (Phase is PackPhase.Calm or PackPhase.Return or PackPhase.HuntDeer or PackPhase.Feed or PackPhase.Alarm)
        {
            foreach (var m in Alive)
                if (float.IsPositiveInfinity(m.AlertAt) && m.Pos.DistanceTo(player) <= NoticeDistance(m, d)) Notice(m);
            // the alert spreads through the pack
            _alertBuffer.Clear();
            foreach (var m in Members) if (m.Alive && !m.Pup && m.AlertAt <= _clock) _alertBuffer.Add(m);
            foreach (var a in _alertBuffer)
                foreach (var b in Alive)
                    if (b.AlertAt > a.AlertAt + 0.25f && a.Pos.DistanceTo(b.Pos) < _s.TerritoryRadius * 1.5f) b.AlertAt = a.AlertAt + 0.25f;
            if (Phase == PackPhase.Alarm && _phaseTime >= _s.AlertSeconds) StartHunt(player, chooseAway);
        }

        // pedido 2026-12-02: at night the player inside the hunt territory is hunted at once (no need to be noticed); at any
        // hour the pack eating stops to attack whoever comes into the territory or close to its meal
        if (HasAliveAdults() && Phase is not (PackPhase.Hunt or PackPhase.Retreat))
        {
            if ((_night && InTerritory(player)) || (Phase == PackPhase.Feed && Trespassing(player)))
            {
                foreach (var m in Alive) m.AlertAt = Mathf.Min(m.AlertAt, _clock);
                _territoryHunt = true; StartHunt(player, chooseAway);
            }
        }

        // the prey: any animal inside the hunt territory (any hour), or a deer herd in range at dusk and night; rested
        bool territoryPrey = false;
        if (deer != null) foreach (var prey in deer) if (prey.Territory && !prey.Antlered) { territoryPrey = true; break; }
        if (Phase == PackPhase.Calm && _huntRest <= 0 && deer is { Count: > 0 } && (territoryPrey || (_s.DeerHunt && IsHuntHour(_s, hour))))
        {
            SetPhase(PackPhase.HuntDeer); _orbit = 0; _focus = null; foreach (var m in Alive) Enter(m, WolfState.Chase); AssignSlots();
        }
        // a meal left behind (the pack ran or fought): back to it when nobody is near
        if (Phase is PackPhase.Calm or PackPhase.Return && _feedId != null && !Trespassing(player) && HasAliveAdults()) { SetPhase(PackPhase.Feed); foreach (var m in Alive) Enter(m, WolfState.Feed); }

        switch (Phase)
        {
            case PackPhase.Hunt:
            {
                if (_territoryHunt && !Trespassing(player)) { GoHome(); break; } // out of the territory: they let you go
                if (!NoRetreatNow(player) && Beaten()) { StartRetreat(player, chooseAway); break; }
                if (NoRetreatNow(player)) _territoryHunt = true; // a night hunt inside the territory goes on to the end
                if (!_territoryHunt && player.DistanceTo(Home) > _s.LeashRadius && Center().DistanceTo(Home) > _s.LeashRadius * 0.6f) { GoHome(); break; }
                RingCenter = player;
                break;
            }
            case PackPhase.HuntDeer:
                if (deer is not { Count: > 0 } || _phaseTime > _s.HuntGiveUpSeconds) { _huntRest = _s.HuntRestSeconds; GoHome(); break; }
                bool foundFocus = false; Vector2 focusAt = Vector2.Zero, herdCenter = Vector2.Zero;
                foreach (var prey in deer)
                {
                    herdCenter += prey.Pos;
                    if (!foundFocus && _focus != null && prey.Id == _focus) { foundFocus = true; focusAt = prey.Pos; } // the first match, as First() did
                }
                if (_focus == null || !foundFocus) _focus = PickFocus(deer);
                if (_focus != null)
                {
                    if (!foundFocus) foreach (var prey in deer) if (prey.Id == _focus) { focusAt = prey.Pos; break; }
                    RingCenter = focusAt;
                }
                else RingCenter = herdCenter / deer.Count;
                break;
            case PackPhase.Feed:
                if (_feedId == null) { GoHome(); break; }
                if (AnyAliveAdultAtFeed()) _feedTime += dt; // the clock runs while they are at the carcass
                if (_feedTime >= _s.FeedSeconds) { MealEaten = _feedId; _feedId = null; _feedTime = 0; _huntRest = _s.HuntRestSeconds; GoHome(); }
                break;
            case PackPhase.Retreat:
                if (_phaseTime >= _s.RegroupSeconds && AllAliveAdultsNot(WolfState.Cover)) GoHome();
                break;
            case PackPhase.Return:
                if (AllAliveAdultsNot(WolfState.Return)) { SetPhase(PackPhase.Calm); foreach (var m in Members) m.AlertAt = float.PositiveInfinity; }
                break;
        }

        _orbit += Mathf.DegToRad(_s.OrbitDegrees) * dt;
        int biting = 0; foreach (var m in Members) if (m.Alive && !m.Pup && m.State is WolfState.Tell or WolfState.Lunge) biting++;
        if (Phase is PackPhase.Hunt or PackPhase.HuntDeer && biting < Math.Max(1, _s.MaxBiters)) PickBiter(player, deer);

        foreach (var m in Members)
            steps[m.Index] = !m.Alive ? default : m.Pup ? PupStep(m, dt) : Phase switch
            {
                PackPhase.Hunt or PackPhase.HuntDeer => Fight(m, dt, Phase == PackPhase.Hunt ? player : RingCenter, playerCanBeHit, deer),
                PackPhase.Alarm => AlarmStep(m, dt, player),
                PackPhase.Retreat => RetreatStep(m, player),
                PackPhase.Feed => FeedStep(m),
                PackPhase.Return => ReturnStep(m, dt),
                _ => Calm(m, dt),
            };
        return steps;
    }

    private void Notice(WolfMember m)
    {
        m.AlertAt = Mathf.Min(m.AlertAt, _clock);
        if (Phase is PackPhase.Calm or PackPhase.Return or PackPhase.HuntDeer or PackPhase.Feed) SetPhase(PackPhase.Alarm);
    }

    /// <summary>A hit (or a fight close by): the pack goes straight for you (no alert to wait for) — or runs, once beaten.</summary>
    public void Provoke(Vector2 player, Func<Vector2, Vector2, Vector2>? chooseAway)
    {
        foreach (var m in Alive) m.AlertAt = Mathf.Min(m.AlertAt, _clock);
        if (Phase is not (PackPhase.Hunt or PackPhase.Retreat)) StartHunt(player, chooseAway);
    }

    private void StartHunt(Vector2 player, Func<Vector2, Vector2, Vector2>? chooseAway)
    {
        if (!NoRetreatNow(player) && (_wounded || Beaten())) { StartRetreat(player, chooseAway); return; } // a beaten pack does not come back for more (by day)
        SetPhase(PackPhase.Hunt);
        RingCenter = player;
        Vector2 c = Center() - player; _orbit = c.LengthSquared() > 1 ? c.Angle() : 0;
        AssignSlots();
        foreach (var m in Alive) { if (m.State is not (WolfState.Tell or WolfState.Lunge or WolfState.Recover)) Enter(m, WolfState.Chase); m.Cooldown = Mathf.Max(m.Cooldown, 0.6f + R(m, 6) * 1.2f); }
        if (Alpha.Alive) { Enter(Alpha, WolfState.Howl); _buff = _s.HowlBuffSeconds + _s.HowlSeconds; }
    }

    // each common wolf its place in the ring, evenly; the alpha behind them
    private void AssignSlots()
    {
        int count = 0; foreach (var m in Members) if (m.Alive && !m.Pup && !m.Alpha) count++;
        int index = 0; foreach (var m in Members) if (m.Alive && !m.Pup && !m.Alpha) m.Slot = Mathf.Tau * index++ / Math.Max(1, count);
        Alpha.Slot = Mathf.Pi / Math.Max(1, count);
    }

    private void StartRetreat(Vector2 player, Func<Vector2, Vector2, Vector2>? chooseAway)
    {
        _wounded = true; Retreats++; _territoryHunt = false;
        Vector2 c = Center(), away = c - player; away = away.LengthSquared() > 1 ? away.Normalized() : (Home - player).Normalized();
        _retreatTo = chooseAway?.Invoke(c, away) ?? c + away * _s.RetreatDistance;
        SetPhase(PackPhase.Retreat);
        bool multiple = HasMultipleAliveAdults();
        foreach (var m in Alive) Enter(m, m.Alpha && multiple ? WolfState.Cover : WolfState.Retreat);
    }

    private void GoHome() { _territoryHunt = false; _focus = null; SetPhase(PackPhase.Return); foreach (var m in Alive) { m.Cycle++; Enter(m, WolfState.Return); } }

    /// <summary>An animal the pack bit fell: they gather on its carcass (<paramref name="id"/>) and eat for <c>feed_seconds</c>.</summary>
    public void PreyKilled(Vector2 at, string? id = null)
    {
        if (Phase != PackPhase.HuntDeer) return;
        _feedAt = at; _feedId = id ?? "?"; _feedTime = 0; _focus = null; SetPhase(PackPhase.Feed);
        foreach (var m in Alive) Enter(m, WolfState.Feed);
    }

    /// <summary>The meal is gone (the player took what was left): the pack stops coming back to it.</summary>
    public void MealGone()
    {
        _feedId = null; _feedTime = 0;
        if (Phase == PackPhase.Feed) { _huntRest = _s.HuntRestSeconds; GoHome(); }
    }

    // the animal the pack goes for: the nearest inside the territory (not a stag); null = the herd as a whole
    private string? PickFocus(IReadOnlyList<WolfPrey> prey)
    {
        Vector2 c = Center();
        string? best = null; float bd = float.MaxValue;
        foreach (var x in prey) if (x.Territory && !x.Antlered && x.Pos.DistanceTo(c) < bd) { bd = x.Pos.DistanceTo(c); best = x.Id; }
        return best;
    }

    // the next bite: the alpha every few bites (the heavier one), otherwise the nearest wolf ready in the ring
    private void PickBiter(Vector2 player, IReadOnlyList<WolfPrey>? deer)
    {
        Vector2 target = Phase == PackPhase.Hunt ? player : RingCenter;
        bool alphaTurn = _attacks % Math.Max(1, _s.AlphaAttackEvery) == Math.Max(1, _s.AlphaAttackEvery) - 1;
        WolfMember? who = null;
        if (alphaTurn && Alpha.Alive && Alpha.State == WolfState.Circle && Alpha.Cooldown <= 0) who = Alpha;
        if (who == null)
        {
            float nearest = float.MaxValue;
            foreach (var m in Members) if (m.Alive && !m.Pup && !m.Alpha && m.State == WolfState.Circle && m.Cooldown <= 0)
            {
                float distance = m.Pos.DistanceTo(target);
                if (who == null || distance < nearest) { nearest = distance; who = m; } // ties keep the first, as OrderBy().FirstOrDefault() did
            }
        }
        if (who == null) return;
        if (Phase == PackPhase.HuntDeer && Prey(who, deer) is { } p) who.Facing = (p - who.Pos).Normalized();
        else if (Phase == PackPhase.Hunt) who.Facing = FaceTo(who.Facing, player - who.Pos);
        Enter(who, WolfState.Tell);
    }

    // the animal a wolf goes for: the pack's focus, else the nearest without antlers
    private Vector2? Prey(WolfMember m, IReadOnlyList<WolfPrey>? deer)
    {
        if (deer == null) return null;
        if (_focus != null) foreach (var x in deer) if (x.Id == _focus) return x.Pos;
        Vector2? best = null; float bd = float.MaxValue;
        foreach (var x in deer) if (!x.Antlered && m.Pos.DistanceTo(x.Pos) < bd) { bd = m.Pos.DistanceTo(x.Pos); best = x.Pos; }
        return best;
    }

    private static Vector2 FaceTo(Vector2 f, Vector2 v) => v.LengthSquared() > 0.01f ? v.Normalized() : f;

    private bool HasAliveAdults()
    {
        foreach (var m in Members) if (m.Alive && !m.Pup) return true;
        return false;
    }

    private bool HasMultipleAliveAdults()
    {
        int count = 0;
        foreach (var m in Members) if (m.Alive && !m.Pup && ++count > 1) return true;
        return false;
    }

    private bool AnyAliveAdultAtFeed()
    {
        foreach (var m in Members) if (m.Alive && !m.Pup && m.Pos.DistanceTo(_feedAt) <= _s.FeedReach) return true;
        return false;
    }

    private bool AnyAdultFeint()
    {
        foreach (var m in Members) if (m.Alive && !m.Pup && m.State == WolfState.Feint) return true;
        return false;
    }

    private bool AllAliveAdultsNot(WolfState state)
    {
        foreach (var m in Members) if (m.Alive && !m.Pup && m.State == state) return false;
        return true;
    }

    private float Cooldown(WolfMember m) => _s.AttackCooldown * (_buff > 0 ? _s.HowlCooldownMult : 1) * (_night ? _s.NightCooldownMult : 1) * (m.Alpha && Crimson ? _s.RareCooldownMult : 1);

    /// <summary>The bite's damage of a member on the player (the alpha's heavier; the Carmesim's heavier still; × <c>pup_damage_mult</c> while a pup lives).</summary>
    public float BiteDamage(WolfMember m) => (m.Alpha ? _s.AlphaBiteDamage * (Crimson ? _s.RareDamageMult : 1) : _s.BiteDamage) * (HasPups ? _s.PupDamageMult : 1);

    private Step Fight(WolfMember m, float dt, Vector2 target, bool canHit, IReadOnlyList<WolfPrey>? deer)
    {
        Vector2 to = target - m.Pos;
        float dist = to.Length();
        bool onDeer = Phase == PackPhase.HuntDeer;
        float radius = (onDeer ? (_focus != null ? _s.PreyCircleRadius : _s.DeerCircleRadius) : _s.CircleRadius) * (m.Alpha ? _s.AlphaCircleMult : 1);
        Vector2 slot = target + Vector2.Right.Rotated(_orbit + m.Slot) * radius;
        switch (m.State)
        {
            case WolfState.Howl:
                m.Facing = FaceTo(m.Facing, to);
                if (m.StateTime >= _s.HowlSeconds) { Enter(m, WolfState.Chase); m.Cooldown = Mathf.Max(m.Cooldown, 1.5f); }
                return default;
            case WolfState.Tell:
            {
                // low, the red !: the head follows the target, then the way locks
                Vector2 aim = onDeer && Prey(m, deer) is { } p ? p - m.Pos : to;
                if (m.StateTime < _s.TellSeconds * _s.TellTrackFraction) m.Facing = FaceTo(m.Facing, aim);
                if (m.StateTime >= _s.TellSeconds) { Enter(m, WolfState.Lunge); m.Travel = 0; m.HitThis = false; }
                return default;
            }
            case WolfState.Lunge:
            {
                m.Travel += _s.LungeSpeed * dt;
                bool hit = false; string? bit = null;
                if (!m.HitThis)
                {
                    if (!onDeer && canHit && dist < _s.BiteRadius) { hit = true; m.HitThis = true; }
                    if (onDeer && deer != null)
                        foreach (var x in deer) if (!x.Antlered && m.Pos.DistanceTo(x.Pos) < _s.BiteRadius + 4) { bit = x.Id; m.HitThis = true; break; }
                }
                if (m.Travel >= _s.LungeDistance) { Enter(m, WolfState.Recover); m.ExtraRecover = 0; _attacks++; return new Step(Vector2.Zero, hit, bit); }
                return new Step(m.Facing * _s.LungeSpeed, hit, bit);
            }
            case WolfState.Recover:
                if (m.StateTime >= _s.RecoverSeconds + m.ExtraRecover) { m.Cooldown = Cooldown(m); Enter(m, WolfState.Chase); }
                return default;
            case WolfState.Feint:
            {
                // in toward the target for half the feint, back to the ring for the other half
                float half = _s.FeintSeconds / 2;
                if (m.StateTime >= _s.FeintSeconds) { Enter(m, WolfState.Circle); return default; }
                Vector2 dir = m.StateTime < half ? FaceTo(m.Facing, to) : -FaceTo(m.Facing, to);
                m.Facing = FaceTo(m.Facing, to);
                return new Step(dir * (_s.FeintDistance / half), false, null);
            }
            default:
            {
                Vector2 go = slot - m.Pos;
                float gl = go.Length();
                if (gl > 10)
                {
                    if (m.State is not (WolfState.Chase or WolfState.Circle)) Enter(m, WolfState.Chase);
                    if (gl < 30 && m.State == WolfState.Chase) Enter(m, WolfState.Circle);
                    m.Facing = FaceTo(m.Facing, m.State == WolfState.Circle ? to : go);
                    return new Step(go / gl * (m.State == WolfState.Chase ? _s.ChaseSpeed : _s.CircleSpeed), false, null);
                }
                if (m.State != WolfState.Circle) Enter(m, WolfState.Circle);
                m.Facing = FaceTo(m.Facing, to);
                // a feint now and then, never by the alpha, never two at once
                if (!m.Alpha && m.Cooldown > 0.4f && FaunaRoll.Roll01(_seed, _packId + "#" + m.Index, (int)(_clock * 4) + 900) < _s.FeintChance * 0.25f && !AnyAdultFeint())
                    Enter(m, WolfState.Feint);
                return new Step(go * 4, false, null);
            }
        }
    }

    private Step AlarmStep(WolfMember m, float dt, Vector2 player)
    {
        if (m.AlertAt <= _clock) { if (m.State != WolfState.Alert) Enter(m, WolfState.Alert); m.Facing = FaceTo(m.Facing, player - m.Pos); return default; }
        return Calm(m, dt);
    }

    private Step RetreatStep(WolfMember m, Vector2 player)
    {
        if (m.State == WolfState.Cover)
        {
            // the alpha between you and its pack, facing you, until they are away (or its time is up)
            Vector2 sum = Vector2.Zero; int count = 0; bool clear = true;
            foreach (var x in Members) if (x.Alive && !x.Pup && !x.Alpha)
            {
                sum += x.Pos; count++;
                if (x.Pos.DistanceTo(player) <= _s.RetreatDistance * 0.6f) clear = false;
            }
            Vector2 oc = count == 0 ? m.Pos : sum / count;
            if (m.StateTime >= _s.AlphaCoverSeconds || clear) { Enter(m, WolfState.Retreat); return default; }
            Vector2 post = oc + (player - oc).Normalized() * 40;
            m.Facing = FaceTo(m.Facing, player - m.Pos);
            Vector2 g = post - m.Pos;
            return g.Length() > 6 ? new Step(g.Normalized() * _s.ChaseSpeed, false, null) : default;
        }
        Vector2 v = _retreatTo + Vector2.Right.Rotated(m.Salt % 628 / 100f) * 20 - m.Pos;
        if (v.Length() < 8) { m.Facing = FaceTo(m.Facing, player - m.Pos); return default; }
        m.Facing = FaceTo(m.Facing, v);
        return new Step(v.Normalized() * _s.ChaseSpeed, false, null);
    }

    private Step FeedStep(WolfMember m)
    {
        Vector2 at = _feedAt + Vector2.Right.Rotated(m.Salt % 628 / 100f) * (10 + m.Index * 3);
        Vector2 v = at - m.Pos;
        if (v.Length() < 6) { m.Facing = FaceTo(m.Facing, _feedAt - m.Pos); return default; }
        m.Facing = FaceTo(m.Facing, v);
        return new Step(v.Normalized() * _s.CircleSpeed, false, null);
    }

    // a pup (pedido 2026-12-02): by the den, lying or playing in short runs; when the pack fights it lies low at its spot
    private Step PupStep(WolfMember m, float dt)
    {
        if (Phase is PackPhase.Alarm or PackPhase.Hunt or PackPhase.Retreat)
        {
            Vector2 back = m.Spot - m.Pos;
            if (back.Length() > 5) { if (m.State != WolfState.Return) Enter(m, WolfState.Return); m.Facing = FaceTo(m.Facing, back); return new Step(back.Normalized() * _s.PupSpeed, false, null); }
            if (m.State != WolfState.Rest) { Enter(m, WolfState.Rest); m.ActivityLeft = 1; }
            return default;
        }
        if (m.State is not (WolfState.Rest or WolfState.Patrol)) { Enter(m, WolfState.Rest); m.ActivityLeft = 1; }
        m.ActivityLeft -= dt;
        if (m.State == WolfState.Patrol)
        {
            Vector2 g = m.Goal - m.Pos;
            if (g.Length() < 3 || m.StateTime > 3) { m.Cycle++; Enter(m, WolfState.Rest); m.ActivityLeft = Mathf.Lerp(_s.PupRestSecondsMin, _s.PupRestSecondsMax, R(m, 12)); return default; }
            m.Facing = FaceTo(m.Facing, g);
            return new Step(g.Normalized() * _s.PupSpeed, false, null);
        }
        if (m.ActivityLeft <= 0)
        {
            m.Cycle++;
            float a = R(m, 13) * Mathf.Tau, r = _s.PupDenRadius * R(m, 14);
            m.Goal = Home + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.65f) * r;
            Enter(m, WolfState.Patrol);
        }
        return default;
    }

    private Step ReturnStep(WolfMember m, float dt)
    {
        if (m.State != WolfState.Return) return Calm(m, dt);
        Vector2 v = m.Spot - m.Pos;
        if (v.Length() < 5) { Enter(m, m.Alpha ? WolfState.Rest : WolfState.Sniff); m.ActivityLeft = 1 + R(m, 7) * 3; return default; }
        m.Facing = FaceTo(m.Facing, v);
        return new Step(v.Normalized() * _s.PatrolSpeed * 1.6f, false, null);
    }

    // the calm rhythm: lying, patrolling the edge, sniffing — each wolf to its own seeded times; the alpha mostly lies at the den
    private Step Calm(WolfMember m, float dt)
    {
        if (m.State is not (WolfState.Rest or WolfState.Patrol or WolfState.Sniff)) { Enter(m, WolfState.Sniff); m.ActivityLeft = _s.SniffSeconds; }
        m.ActivityLeft -= dt;
        if (m.State == WolfState.Patrol)
        {
            Vector2 g = m.Goal - m.Pos;
            if (g.Length() < 3 || m.StateTime > _s.PatrolSeconds * 2) { NextCalm(m); return default; }
            m.Facing = FaceTo(m.Facing, g);
            return new Step(g.Normalized() * _s.PatrolSpeed, false, null);
        }
        if (m.ActivityLeft <= 0) NextCalm(m);
        return default;
    }

    private void NextCalm(WolfMember m)
    {
        m.Cycle++;
        float r = R(m, 8);
        if (m.Alpha ? r < 0.7f : r < 0.4f) { Enter(m, WolfState.Rest); m.ActivityLeft = Mathf.Lerp(_s.RestSecondsMin, _s.RestSecondsMax, R(m, 9)); return; }
        if (r < 0.65f) { Enter(m, WolfState.Sniff); m.ActivityLeft = _s.SniffSeconds; return; }
        // a stretch along the territory's edge
        float a = R(m, 10) * Mathf.Tau;
        m.Goal = Home + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.65f) * _s.TerritoryRadius * (0.7f + 0.3f * R(m, 11));
        Enter(m, WolfState.Patrol);
    }

    /// <summary>A hit on a wolf from <paramref name="from"/>: it loses health; a bite's warning is broken (it backs off).</summary>
    public HitResult TakeHit(int index, float damage, Vector2 from)
    {
        var m = Members[index];
        if (!m.Alive) return HitResult.None;
        m.Health -= damage;
        if (m.Health <= 0.001f) { Enter(m, WolfState.Dead); return HitResult.Killed; }
        if (m.State == WolfState.Tell) { Enter(m, WolfState.Recover); m.ExtraRecover = 0.2f; }
        else if (m.State == WolfState.Recover) m.ExtraRecover += 0.2f;
        return HitResult.Damaged;
    }

    /// <summary>The bite was parried: the wolf is thrown back (the node moves it) and stays open longer.</summary>
    public void Parried(int index)
    {
        var m = Members[index];
        if (!m.Alive) return;
        Enter(m, WolfState.Recover); m.ExtraRecover = _s.ParryRecoverBonus;
        m.Travel = _s.LungeDistance;
    }

    /// <summary>A member already dead when the pack is built (its carcass lies in the world).</summary>
    public void SetDead(int index) => Enter(Members[index], WolfState.Dead);
}
