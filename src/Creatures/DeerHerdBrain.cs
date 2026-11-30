using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The deer's shape as data (<c>plains_cervo.json</c> → <c>shape</c>); see <see cref="CervoForma"/>.</summary>
public sealed class DeerShapeData
{
    /// <summary>Body length of an adult, px.</summary>
    public float Corpo { get; set; } = 16;
    /// <summary>Leg length of an adult, px.</summary>
    public float Perna { get; set; } = 9;
    /// <summary>Neck length, px.</summary>
    public float Pescoco { get; set; } = 7;
    /// <summary>Head length, px.</summary>
    public float Cabeca { get; set; } = 5;
    /// <summary>Height of the stag's antlers, px.</summary>
    public float Galhada { get; set; } = 9;
    /// <summary>Tines on each antler beam.</summary>
    public float Pontas { get; set; } = 3;
    /// <summary>The fawn's size as a fraction of an adult's.</summary>
    public float Filhote { get; set; } = 0.62f;

    /// <summary>The drawing's shape.</summary>
    public CervoForma ToForma() => new() { Corpo = Corpo, Perna = Perna, Pescoco = Pescoco, Cabeca = Cabeca, Galhada = Galhada, Pontas = Pontas, Filhote = Filhote };
}

/// <summary>The deer herd's numbers (T08e), from <c>assets/data/plains/plains_cervo.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class DeerSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_cervo.json";
    /// <summary>Deer in a herd, all roles.</summary>
    public int HerdMin { get; set; } = 7;
    /// <summary>Deer in a herd, all roles.</summary>
    public int HerdMax { get; set; } = 13;
    /// <summary>Antlered males per herd.</summary>
    public int DefendersMin { get; set; } = 2;
    /// <summary>Antlered males per herd.</summary>
    public int DefendersMax { get; set; } = 3;
    /// <summary>Share of the non-males born fawns.</summary>
    public float FawnShare { get; set; } = 0.35f;
    /// <summary>Fewest fawns.</summary>
    public int FawnsMin { get; set; } = 1;
    /// <summary>Spread of the grazing herd (px).</summary>
    public float Spread { get; set; } = 70;
    /// <summary>Grazing time, each deer its own.</summary>
    public float GrazeSecondsMin { get; set; } = 2.5f;
    /// <summary>Grazing time, each deer its own.</summary>
    public float GrazeSecondsMax { get; set; } = 6;
    /// <summary>Looking-around time.</summary>
    public float LookSecondsMin { get; set; } = 1;
    /// <summary>Looking-around time.</summary>
    public float LookSecondsMax { get; set; } = 2.6f;
    /// <summary>A short walk between tufts: its time.</summary>
    public float StepSeconds { get; set; } = 1.4f;
    /// <summary>A short walk: its distance (px).</summary>
    public float StepDistance { get; set; } = 18;
    /// <summary>Walking speed (px/s).</summary>
    public float WalkSpeed { get; set; } = 16;
    /// <summary>A fawn left behind waits this long before trotting after its mother.</summary>
    public float FawnLagSeconds { get; set; } = 3;
    /// <summary>The fawn's catching-up trot (px/s).</summary>
    public float FawnCatchSpeed { get; set; } = 46;
    /// <summary>The fawn keeps this close to its mother (px).</summary>
    public float FawnKeepDistance { get; set; } = 12;
    /// <summary>Notice distance, the player still.</summary>
    public float NoticeStill { get; set; } = 70;
    /// <summary>Notice distance, sneaking.</summary>
    public float NoticeSneak { get; set; } = 110;
    /// <summary>Notice distance, walking.</summary>
    public float NoticeWalk { get; set; } = 190;
    /// <summary>Notice distance, fighting.</summary>
    public float NoticeLoud { get; set; } = 250;
    /// <summary>Grazing (head down), a deer notices at this fraction of the distance.</summary>
    public float GrazingNoticeMult { get; set; } = 0.55f;
    /// <summary>One deer's alert before the herd runs.</summary>
    public float AlertSeconds { get; set; } = 0.8f;
    /// <summary>The alert passes to neighbours this close (px).</summary>
    public float RelayRadius { get; set; } = 90;
    /// <summary>The delay of each hop of the alert (half of it for a neighbour right beside, 1.5× at the edge of the radius, plus up to one more of each deer's own lag).</summary>
    public float RelayDelay { get; set; } = 0.18f;
    /// <summary>Flight speed of the does (px/s).</summary>
    public float FleeSpeed { get; set; } = 120;
    /// <summary>Flight speed of the fawns (px/s).</summary>
    public float FawnSpeed { get; set; } = 112;
    /// <summary>How far one leg of the retreat goes (px).</summary>
    public float RetreatDistance { get; set; } = 300;
    /// <summary>The group is gathered when every doe and fawn is this close to the meeting point (px).</summary>
    public float RegroupRadius { get; set; } = 60;
    /// <summary>The exit choice: tiles of real ground probed per direction.</summary>
    public float ExitProbeTiles { get; set; } = 8;
    /// <summary>The exit choice: directions tried.</summary>
    public int ExitDirections { get; set; } = 16;
    /// <summary>The safe distance: the gathered group this far from the player ends the defence.</summary>
    public float SafeDistance { get; set; } = 280;
    /// <summary>Seconds the defenders keep their post after the last fawn joined the group.</summary>
    public float WithdrawDelay { get; set; } = 1.2f;
    /// <summary>Gathered and left alone, the herd stays alert this long.</summary>
    public float CalmSeconds { get; set; } = 8;
    /// <summary>Calm away from home this long, it walks back to its pasture.</summary>
    public float ReturnHomeSeconds { get; set; } = 14;
    /// <summary>The block: between the player and the herd, this far from the group (px).</summary>
    public float GuardGap { get; set; } = 46;
    /// <summary>The passage guard: this far ahead of where the herd left (px).</summary>
    public float PassOffset { get; set; } = 70;
    /// <summary>The rear guard: this far behind the last does (px).</summary>
    public float RearOffset { get; set; } = 34;
    /// <summary>The player this close to a defender (or to the group it guards) makes it announce the charge (px).</summary>
    public float ThreatDistance { get; set; } = 92;
    /// <summary>The warning before the charge.</summary>
    public float WarnSeconds { get; set; } = 0.9f;
    /// <summary>The head follows the player for this fraction of the warning, then the direction locks.</summary>
    public float WarnTrackFraction { get; set; } = 0.6f;
    /// <summary>Charge speed (px/s).</summary>
    public float ChargeSpeed { get; set; } = 200;
    /// <summary>Charge length (px).</summary>
    public float ChargeDistance { get; set; } = 120;
    /// <summary>Charge contact (px).</summary>
    public float ChargeHitRadius { get; set; } = 13;
    /// <summary>Antler damage at the kind's lowest level.</summary>
    public float ContactDamage { get; set; } = 2;
    /// <summary>The recovery after a charge (the opening).</summary>
    public float RecoverSeconds { get; set; } = 1.4f;
    /// <summary>Wait before another charge.</summary>
    public float ChargeCooldown { get; set; } = 1.6f;
    /// <summary>Only one defender charges at a time.</summary>
    public bool OneCharger { get; set; } = true;
    /// <summary>Hits a doe takes.</summary>
    public float HealthDoe { get; set; } = 4;
    /// <summary>Hits a fawn takes.</summary>
    public float HealthFawn { get; set; } = 2;
    /// <summary>Hits a stag takes.</summary>
    public float HealthStag { get; set; } = 6;
    /// <summary>Body radius of a doe.</summary>
    public float BodyRadiusDoe { get; set; } = 10;
    /// <summary>Body radius of a fawn.</summary>
    public float BodyRadiusFawn { get; set; } = 7;
    /// <summary>Body radius of a stag.</summary>
    public float BodyRadiusStag { get; set; } = 11;
    /// <summary>A hit doe or fawn bolts after this.</summary>
    public float HitFleeSeconds { get; set; } = 0.1f;
    /// <summary>Night rest from this hour.</summary>
    public float NightFrom { get; set; } = 21;
    /// <summary>Night rest to this hour.</summary>
    public float NightTo { get; set; } = 5;
    /// <summary>Chance of a Cervo de Cristal per herd.</summary>
    public float RareChance { get; set; } = 0.01f;
    /// <summary>The rare's dusk hint: from this hour.</summary>
    public float DuskFrom { get; set; } = 17;
    /// <summary>The rare's dusk hint: to this hour.</summary>
    public float DuskTo { get; set; } = 20.5f;
    /// <summary>Standing still this long reveals the hint fully.</summary>
    public float StillRevealSeconds { get; set; } = 1.5f;
    /// <summary>T08f decision A: coming this close to the Cervo de Cristal the first time gives a Livro page.</summary>
    public float DiscoverRadius { get; set; } = 90;
    /// <summary>T08f decision A: the discovery's XP (once per journey).</summary>
    public int DiscoverXp { get; set; } = 15;
    /// <summary>Px between an adult's prints.</summary>
    public float TrackSpacing { get; set; } = 18;
    /// <summary>Px between a fawn's prints.</summary>
    public float FawnTrackSpacing { get; set; } = 12;
    /// <summary>The drawing's shape.</summary>
    public DeerShapeData Shape { get; set; } = new();

    /// <summary>Parses the data.</summary>
    public static DeerSettings Parse(string json) => JsonSerializer.Deserialize<DeerSettings>(json, PlainsGenSettings.Json) ?? new DeerSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static DeerSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new DeerSettings();
    private static DeerSettings? _current;
    /// <summary>The loaded data (read once; <see cref="Reload"/> after an edit).</summary>
    public static DeerSettings Current => _current ??= Load();
    /// <summary>Reads the file again (the Inspeção's live edits).</summary>
    public static DeerSettings Reload() => _current = Load();

    /// <summary>Health of a role.</summary>
    public float HealthOf(DeerRole r) => r switch { DeerRole.Stag => HealthStag, DeerRole.Fawn => HealthFawn, _ => HealthDoe };
    /// <summary>Body radius of a role.</summary>
    public float RadiusOf(DeerRole r) => r switch { DeerRole.Stag => BodyRadiusStag, DeerRole.Fawn => BodyRadiusFawn, _ => BodyRadiusDoe };
}

/// <summary>A deer's place in the herd.</summary>
public enum DeerRole
{
    /// <summary>A doe: leads the flight to a walkable way out; a fawn follows her.</summary>
    Doe,
    /// <summary>A fawn: follows its mother, lags and catches up; the slowest in the flight.</summary>
    Fawn,
    /// <summary>An antlered male: stays behind and defends the retreat.</summary>
    Stag,
}

/// <summary>A defender's post while the herd retreats.</summary>
public enum GuardPost
{
    /// <summary>Not defending.</summary>
    None,
    /// <summary>Between the player and the herd.</summary>
    Block,
    /// <summary>At the passage the herd used.</summary>
    Pass,
    /// <summary>Behind the last does.</summary>
    Rear,
}

/// <summary>One deer's state.</summary>
public enum DeerState
{
    /// <summary>Head down, grazing.</summary>
    Graze,
    /// <summary>Head up, looking around.</summary>
    Look,
    /// <summary>A few steps to another tuft.</summary>
    Step,
    /// <summary>A fawn trotting back to its mother.</summary>
    CatchUp,
    /// <summary>Lying down at night.</summary>
    Rest,
    /// <summary>The alert: head high, ears forward, the white tail up.</summary>
    Alert,
    /// <summary>Running to the meeting point.</summary>
    Flee,
    /// <summary>At the meeting point, standing alert.</summary>
    Gather,
    /// <summary>A defender standing its post: hooves planted, antlers half down.</summary>
    Hold,
    /// <summary>A defender announcing the charge: pawing, antlers fully down.</summary>
    Warn,
    /// <summary>The charge in a straight line.</summary>
    Charge,
    /// <summary>After the charge: head up, snorting — the opening.</summary>
    Recover,
    /// <summary>A defender leaving its post to rejoin the herd.</summary>
    Withdraw,
    /// <summary>Walking back home to the pasture.</summary>
    Return,
    /// <summary>Dead.</summary>
    Dead,
}

/// <summary>The whole herd's phase.</summary>
public enum HerdPhase
{
    /// <summary>Grazing, each deer to its own rhythm.</summary>
    Calm,
    /// <summary>Someone noticed: the alert spreads.</summary>
    Alarm,
    /// <summary>Running to the meeting point while the males hold.</summary>
    Retreat,
    /// <summary>Gathered, the males withdrawing.</summary>
    Gathered,
    /// <summary>Everyone together, alert, waiting.</summary>
    Watch,
    /// <summary>Walking back to the pasture.</summary>
    Returning,
}

/// <summary>One member of the herd (its role and live state).</summary>
public sealed class DeerMember
{
    /// <summary>Index in the herd.</summary>
    public int Index;
    /// <summary>Its role.</summary>
    public DeerRole Role;
    /// <summary>For a fawn: its mother's index.</summary>
    public int Mother = -1;
    /// <summary>Its state.</summary>
    public DeerState State = DeerState.Graze;
    /// <summary>Seconds in the state.</summary>
    public float StateTime;
    /// <summary>How long the current calm activity lasts.</summary>
    public float ActivityLeft;
    /// <summary>Where it faces.</summary>
    public Vector2 Facing = Vector2.Right;
    /// <summary>Where it is (set by its node each update).</summary>
    public Vector2 Pos;
    /// <summary>Its spot in the pasture (calm).</summary>
    public Vector2 Spot;
    /// <summary>Where it walks to.</summary>
    public Vector2 Goal;
    /// <summary>Health left.</summary>
    public float Health;
    /// <summary>Health at full.</summary>
    public float HealthMax;
    /// <summary>When it becomes alert (herd clock), or +∞.</summary>
    public float AlertAt = float.PositiveInfinity;
    /// <summary>A defender's post.</summary>
    public GuardPost Post;
    /// <summary>Seconds before it may charge again.</summary>
    public float Cooldown;
    /// <summary>Px run in the current charge.</summary>
    public float Travel;
    /// <summary>The charge hit already this charge.</summary>
    public bool HitThisCharge;
    /// <summary>Extra recovery from a broken guard.</summary>
    public float ExtraRecover;
    /// <summary>A fawn: seconds spent far from its mother.</summary>
    public float Lag;
    /// <summary>Calm cycles counted (its own seeded rhythm).</summary>
    public int Cycle;
    /// <summary>Its seeded salt.</summary>
    public int Salt;

    /// <summary>True while it is alive.</summary>
    public bool Alive => State != DeerState.Dead;
    /// <summary>True for an antlered male.</summary>
    public bool Antlered => Role == DeerRole.Stag;
}

/// <summary>
/// The Cervos da Planície herd's behaviour (T08e), pure (no nodes). <b>Calm:</b> every deer has its own rhythm — head down
/// grazing, head up looking, a few steps to another tuft; a fawn lags behind and trots to catch its mother. <b>Alarm:</b> the
/// first deer to notice the player (by how they move; grazing it notices later) raises its head and tail; the alert passes
/// to the neighbours hop by hop. <b>Retreat:</b> the does run for a walkable way out (the node chooses it on real ground),
/// the fawns follow their mothers, the 2–3 stags take posts — one between the player and the herd, one at the passage, a
/// third at the rear — and hold. Pressed within <see cref="DeerSettings.ThreatDistance"/>, the stag announces the charge
/// (hooves planted, antlers down, the head following, then locked), charges in a line and must recover (the opening).
/// <b>Gathered:</b> when the last fawn reaches the group the defenders hold a moment more, then — the group far enough from
/// the player — break off and rejoin it; if the player is still close, the herd runs another leg. Then it watches, calms
/// down, and later walks back to its pasture.
/// </summary>
public sealed class DeerHerdBrain
{
    /// <summary>One deer's output for an update.</summary>
    /// <param name="Velocity">Where it wants to go (px/s); the node steers it round trunks and rocks.</param>
    /// <param name="HitPlayer">True on the frame its charge reaches the player.</param>
    public readonly record struct Step(Vector2 Velocity, bool HitPlayer);

    private readonly DeerSettings _s;
    private readonly int _seed;
    private readonly string _herdId;
    private float _clock, _phaseTime, _gatheredFor;
    private Vector2 _rally, _leftFrom, _exitDir = Vector2.Right;
    private bool _night;

    /// <summary>The members, by index.</summary>
    public List<DeerMember> Members { get; } = new();
    /// <summary>The herd's phase.</summary>
    public HerdPhase Phase { get; private set; } = HerdPhase.Calm;
    /// <summary>Its pasture (home).</summary>
    public Vector2 Home { get; private set; }
    /// <summary>Where it grazes now (home, or where it calmed down after a flight).</summary>
    public Vector2 Anchor { get; private set; }
    /// <summary>The meeting point of the current retreat.</summary>
    public Vector2 Rally => _rally;
    /// <summary>The way out the herd took.</summary>
    public Vector2 ExitDir => _exitDir;
    /// <summary>Where the herd left from in the current retreat (the passage).</summary>
    public Vector2 LeftFrom => _leftFrom;
    /// <summary>Retreats run (checks).</summary>
    public int Retreats { get; private set; }
    /// <summary>Index of the Cervo de Cristal, or −1.</summary>
    public int RareIndex { get; }

    /// <summary>Builds the herd for its id and the seed: size, roles, mothers, rare deer.</summary>
    public DeerHerdBrain(DeerSettings s, int seed, string herdId, Vector2 home, Func<DeerMember, float>? healthOf = null, bool forceRare = false)
    {
        _s = s; _seed = seed; _herdId = herdId; Home = home; Anchor = home;
        var (stags, does, fawns) = Composition(s, seed, herdId);
        int n = 0;
        for (int i = 0; i < stags; i++) Members.Add(new DeerMember { Index = n++, Role = DeerRole.Stag });
        for (int i = 0; i < does; i++) Members.Add(new DeerMember { Index = n++, Role = DeerRole.Doe });
        for (int i = 0; i < fawns; i++) Members.Add(new DeerMember { Index = n++, Role = DeerRole.Fawn, Mother = stags + i % Math.Max(1, does) });
        foreach (var m in Members)
        {
            m.Salt = (int)(FaunaRoll.Hash(seed, herdId, 40 + m.Index) & 0xFFFF);
            m.HealthMax = m.Health = healthOf?.Invoke(m) ?? s.HealthOf(m.Role);
            float a = R(m, 1) * Mathf.Tau, r = s.Spread * (m.Role == DeerRole.Stag ? 0.7f + 0.3f * R(m, 2) : 0.15f + 0.6f * R(m, 2));
            m.Spot = home + new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.65f);
            if (m.Role == DeerRole.Fawn) m.Spot = home; // placed by its mother by the node
            m.Pos = m.Spot; m.Goal = m.Spot;
            m.Facing = R(m, 3) < 0.5f ? Vector2.Left : Vector2.Right;
            m.State = R(m, 4) < 0.6f ? DeerState.Graze : DeerState.Look;
            m.ActivityLeft = 0.3f + R(m, 5) * 3f; // they never switch together on the first frame
        }
        RareIndex = forceRare ? RarePick(s, seed, herdId, Members) : IsRareHerd(s, seed, herdId) ? RarePick(s, seed, herdId, Members) : -1;
    }

    /// <summary>The herd's size and roles for its id: (stags, does, fawns). Fixed by the seed and the place.</summary>
    public static (int Stags, int Does, int Fawns) Composition(DeerSettings s, int seed, string herdId)
    {
        int lo = Math.Max(4, s.HerdMin), hi = Math.Max(lo, s.HerdMax);
        int size = lo + (int)(FaunaRoll.Roll01(seed, herdId, 21) * (hi - lo + 1));
        int dlo = Math.Max(1, s.DefendersMin), dhi = Math.Max(dlo, s.DefendersMax);
        int stags = Math.Min(size - 3, dlo + (int)(FaunaRoll.Roll01(seed, herdId, 22) * (dhi - dlo + 1)));
        int rest = size - stags;
        int fawns = Math.Clamp((int)Mathf.Round(rest * s.FawnShare), Math.Min(s.FawnsMin, rest / 2), rest / 2);
        return (stags, rest - fawns, fawns);
    }

    /// <summary>The Cervo de Cristal: one draw for the whole herd (decision: 1% per eligible herd), fixed by the seed and the place.</summary>
    public static bool IsRareHerd(DeerSettings s, int seed, string herdId) => FaunaRoll.Roll01(seed, herdId, 31) < s.RareChance;

    /// <summary>Which adult carries the variant (a second fixed draw among the does and stags).</summary>
    public static int RarePick(DeerSettings s, int seed, string herdId, IReadOnlyList<DeerMember> members)
    {
        var adults = members.Where(m => m.Role != DeerRole.Fawn).ToList();
        if (adults.Count == 0) return -1;
        return adults[Math.Min(adults.Count - 1, (int)(FaunaRoll.Roll01(seed, herdId, 32) * adults.Count))].Index;
    }

    // a fixed number for a member, its calm cycle and a salt
    private float R(DeerMember m, int salt) => FaunaRoll.Roll01(_seed, _herdId + "#" + m.Index, salt * 31 + m.Cycle * 7);

    private void Enter(DeerMember m, DeerState st) { m.State = st; m.StateTime = 0; }

    private void SetPhase(HerdPhase p) { Phase = p; _phaseTime = 0; }

    /// <summary>True in the night hours (the herd lies down).</summary>
    public static bool IsNight(DeerSettings s, float hour) => hour >= 0 && (s.NightFrom > s.NightTo ? hour >= s.NightFrom || hour < s.NightTo : hour >= s.NightFrom && hour < s.NightTo);

    /// <summary>How far a deer notices the player for the way they move, and what it is doing.</summary>
    public float NoticeDistance(DeerMember m, Disturbance d)
    {
        float baseD = d switch { Disturbance.Still => _s.NoticeStill, Disturbance.Sneak => _s.NoticeSneak, Disturbance.Loud => _s.NoticeLoud, _ => _s.NoticeWalk };
        if (m.State is DeerState.Graze) baseD *= _s.GrazingNoticeMult;
        if (m.State is DeerState.Rest) baseD *= 0.6f;
        return baseD;
    }

    /// <summary>The living does and fawns (the ones the males protect).</summary>
    public IEnumerable<DeerMember> Protected => Members.Where(m => m.Alive && m.Role != DeerRole.Stag);
    /// <summary>The living stags.</summary>
    public IEnumerable<DeerMember> Stags => Members.Where(m => m.Alive && m.Role == DeerRole.Stag);

    /// <summary>The centre of the living does and fawns (or of everyone left).</summary>
    public Vector2 GroupCenter()
    {
        var list = Protected.ToList();
        if (list.Count == 0) list = Members.Where(m => m.Alive).ToList();
        if (list.Count == 0) return Anchor;
        Vector2 c = Vector2.Zero; foreach (var m in list) c += m.Pos;
        return c / list.Count;
    }

    /// <summary>The stag that is about to charge (warning) or charging, if any: the one the posture names.</summary>
    public DeerMember? Charger => Members.FirstOrDefault(m => m.Alive && m.State is DeerState.Warn or DeerState.Charge);

    /// <summary>
    /// Advances the herd by <paramref name="dt"/> and returns each member's step (dead ones: zero). <paramref name="chooseExit"/>
    /// gets the group's centre and the way away from the player and returns the meeting point on walkable ground (the
    /// node reads the terrain); null runs straight away.
    /// </summary>
    public Step[] Update(float dt, Vector2 player, Disturbance d, float hour, bool playerCanBeHit, Func<Vector2, Vector2, Vector2>? chooseExit = null)
    {
        _clock += dt; _phaseTime += dt;
        _night = IsNight(_s, hour);
        var steps = new Step[Members.Count];
        foreach (var m in Members) { m.StateTime += dt; m.Cooldown = Mathf.Max(0, m.Cooldown - dt); }

        // perception: anyone calm, returning or watching notices the player; the alert spreads hop by hop
        if (Phase is HerdPhase.Calm or HerdPhase.Returning or HerdPhase.Watch or HerdPhase.Alarm)
        {
            foreach (var m in Members)
            {
                if (!m.Alive || !float.IsPositiveInfinity(m.AlertAt)) continue;
                float dP = m.Pos.DistanceTo(player);
                if (dP <= NoticeDistance(m, d)) Notice(m, _clock);
            }
            Relay();
            if (Phase == HerdPhase.Alarm && Members.Any(m => m.Alive && _clock - m.AlertAt >= _s.AlertSeconds)) StartRetreat(player, chooseExit);
        }
        else if (Phase is HerdPhase.Retreat or HerdPhase.Gathered) Relay();

        switch (Phase)
        {
            case HerdPhase.Gathered:
            {
                _gatheredFor += dt;
                Vector2 c = GroupCenter();
                bool close = c.DistanceTo(player) < _s.SafeDistance;
                if (close && _gatheredFor >= _s.WithdrawDelay) { StartRetreat(player, chooseExit); break; } // still pressed: another leg
                if (_gatheredFor >= _s.WithdrawDelay)
                    foreach (var st in Stags)
                        if (st.State is DeerState.Hold or DeerState.Return) { st.Post = GuardPost.None; Enter(st, DeerState.Withdraw); }
                if (Stags.All(st => st.State is DeerState.Gather))
                {
                    SetPhase(HerdPhase.Watch); Anchor = c;
                    foreach (var m in Members) m.AlertAt = float.PositiveInfinity; // watching: a new approach is noticed afresh
                }
                break;
            }
            case HerdPhase.Retreat:
                // gathered when every doe and fawn reached the meeting point (or, stuck behind something, after a fair time)
                if (Protected.All(m => m.Pos.DistanceTo(_rally) <= _s.RegroupRadius || m.State == DeerState.Gather)
                    || _phaseTime > _s.RetreatDistance / Mathf.Max(1, _s.FawnSpeed) * 2.5f + 3) { SetPhase(HerdPhase.Gathered); _gatheredFor = 0; }
                break;
            case HerdPhase.Watch:
                if (_phaseTime >= _s.CalmSeconds) CalmDown(Anchor);
                break;
            case HerdPhase.Calm:
                if (Anchor.DistanceTo(Home) > 24 && _phaseTime >= _s.ReturnHomeSeconds) { SetPhase(HerdPhase.Returning); foreach (var m in Members.Where(x => x.Alive)) { m.Spot = Home + (m.Spot - Anchor); Enter(m, DeerState.Return); } }
                break;
            case HerdPhase.Returning:
                if (Members.Where(m => m.Alive).All(m => m.State != DeerState.Return)) CalmDown(Home);
                break;
        }

        int charging = Members.Count(m => m.Alive && m.State is DeerState.Warn or DeerState.Charge);
        foreach (var m in Members)
        {
            if (!m.Alive) { steps[m.Index] = default; continue; }
            steps[m.Index] = m.Role == DeerRole.Stag && Phase is HerdPhase.Retreat or HerdPhase.Gathered && m.State is not (DeerState.Withdraw or DeerState.Gather)
                ? Defend(m, dt, player, playerCanBeHit, ref charging)
                : Move(m, dt, player);
        }
        return steps;
    }

    private void Notice(DeerMember m, float at)
    {
        m.AlertAt = Mathf.Min(m.AlertAt, at);
        if (Phase is HerdPhase.Calm or HerdPhase.Returning or HerdPhase.Watch) SetPhase(HerdPhase.Alarm);
    }

    // the alert passes to the neighbours: each alerted deer alerts those within relay_radius one hop later
    private void Relay()
    {
        foreach (var a in Members)
        {
            if (!a.Alive || a.AlertAt > _clock) continue;
            foreach (var b in Members)
            {
                if (!b.Alive || b == a) continue;
                float dist = a.Pos.DistanceTo(b.Pos);
                if (dist > _s.RelayRadius) continue;
                // the farther the neighbour, the later it hears; and each deer its own small lag, so heads never rise together
                float at = a.AlertAt + _s.RelayDelay * (0.5f + dist / Mathf.Max(1, _s.RelayRadius)) + (b.Salt % 97) / 97f * _s.RelayDelay;
                if (at < b.AlertAt) b.AlertAt = at;
            }
        }
    }

    /// <summary>A hit or a loud fight: the herd runs at once (no alert to wait for).</summary>
    public void Bolt(Vector2 player, Func<Vector2, Vector2, Vector2>? chooseExit)
    {
        foreach (var m in Members.Where(x => x.Alive)) m.AlertAt = Mathf.Min(m.AlertAt, _clock);
        if (Phase is not (HerdPhase.Retreat or HerdPhase.Gathered)) StartRetreat(player, chooseExit);
    }

    private void StartRetreat(Vector2 player, Func<Vector2, Vector2, Vector2>? chooseExit)
    {
        Vector2 c = GroupCenter();
        Vector2 away = c - player; away = away.LengthSquared() > 1 ? away.Normalized() : Vector2.Right;
        _leftFrom = c;
        _rally = chooseExit?.Invoke(c, away) ?? c + away * _s.RetreatDistance;
        _exitDir = (_rally - c).LengthSquared() > 1 ? (_rally - c).Normalized() : away;
        Retreats++;
        SetPhase(HerdPhase.Retreat);
        // the defenders' posts: the nearest to the player blocks, the next guards the passage, a third covers the rear
        var stags = Stags.OrderBy(s => s.Pos.DistanceTo(player)).ToList();
        for (int i = 0; i < stags.Count; i++)
        {
            var st = stags[i];
            st.Post = i == 0 ? GuardPost.Block : i == 1 ? GuardPost.Pass : GuardPost.Rear;
            if (st.State is not (DeerState.Warn or DeerState.Charge or DeerState.Recover)) Enter(st, DeerState.Hold);
        }
        foreach (var m in Protected) { m.AlertAt = Mathf.Min(m.AlertAt, _clock); Enter(m, DeerState.Flee); }
    }

    private void CalmDown(Vector2 at)
    {
        SetPhase(HerdPhase.Calm); Anchor = at;
        foreach (var m in Members.Where(x => x.Alive))
        {
            m.AlertAt = float.PositiveInfinity; m.Post = GuardPost.None;
            m.Spot = m.Pos; m.Goal = m.Pos; m.Cycle++;
            Enter(m, R(m, 6) < 0.5f ? DeerState.Look : DeerState.Graze);
            m.ActivityLeft = 0.5f + R(m, 7) * 2.5f;
        }
    }

    // where a defender stands
    private Vector2 PostAt(DeerMember st, Vector2 player)
    {
        Vector2 c = GroupCenter();
        Vector2 toP = player - c; toP = toP.LengthSquared() > 1 ? toP.Normalized() : -_exitDir;
        switch (st.Post)
        {
            case GuardPost.Block: return c + toP * Mathf.Min(_s.GuardGap + 30, Mathf.Max(_s.GuardGap, c.DistanceTo(player) * 0.5f));
            case GuardPost.Pass: return _leftFrom + _exitDir * _s.PassOffset;
            case GuardPost.Rear:
            {
                // behind the rearmost doe (the one nearest the player), when there is room
                var rear = Protected.OrderBy(m => m.Pos.DistanceTo(player)).FirstOrDefault();
                return (rear?.Pos ?? c) + toP * _s.RearOffset;
            }
        }
        return c;
    }

    private Step Defend(DeerMember st, float dt, Vector2 player, bool canHit, ref int charging)
    {
        Vector2 toP = player - st.Pos;
        float dP = toP.Length();
        switch (st.State)
        {
            case DeerState.Warn:
                if (st.StateTime < _s.WarnSeconds * _s.WarnTrackFraction && dP > 1) st.Facing = toP / dP;
                if (st.StateTime >= _s.WarnSeconds) { Enter(st, DeerState.Charge); st.Travel = 0; st.HitThisCharge = false; }
                return new Step(Vector2.Zero, false);
            case DeerState.Charge:
            {
                st.Travel += _s.ChargeSpeed * dt;
                bool hit = false;
                if (!st.HitThisCharge && canHit && dP < _s.ChargeHitRadius) { hit = true; st.HitThisCharge = true; }
                if (st.Travel >= _s.ChargeDistance) { Enter(st, DeerState.Recover); st.ExtraRecover = 0; return new Step(Vector2.Zero, hit); }
                return new Step(st.Facing * _s.ChargeSpeed, hit);
            }
            case DeerState.Recover:
                if (st.StateTime >= _s.RecoverSeconds + st.ExtraRecover) { st.Cooldown = _s.ChargeCooldown; Enter(st, DeerState.Hold); }
                return new Step(Vector2.Zero, false);
            default:
            {
                if (st.State != DeerState.Hold) Enter(st, DeerState.Hold);
                Vector2 post = PostAt(st, player);
                Vector2 c = GroupCenter();
                bool threatened = dP <= _s.ThreatDistance || player.DistanceTo(c) <= _s.ThreatDistance;
                bool free = !_s.OneCharger || charging == 0;
                if (threatened && free && st.Cooldown <= 0 && dP <= _s.ThreatDistance * 1.6f)
                {
                    charging++;
                    if (dP > 1) st.Facing = toP / dP;
                    Enter(st, DeerState.Warn);
                    return new Step(Vector2.Zero, false);
                }
                // to its post, then planted, facing the player
                Vector2 go = post - st.Pos;
                if (go.Length() > 6) { st.Facing = FaceToward(st.Facing, go); return new Step(go.Normalized() * Mathf.Min(_s.FleeSpeed, go.Length() * 4), false); }
                if (dP > 1) st.Facing = toP / dP;
                return new Step(Vector2.Zero, false);
            }
        }
    }

    private static Vector2 FaceToward(Vector2 f, Vector2 v) => v.LengthSquared() > 0.01f ? v.Normalized() : f;

    // a member's own slot at the meeting point (they spread around it, not on one pixel)
    private Vector2 Slot(DeerMember m)
    {
        float a = (m.Salt % 360) * Mathf.Pi / 180f, r = 10 + (m.Salt >> 9) % 30;
        return _rally + new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.6f);
    }

    private Step Move(DeerMember m, float dt, Vector2 player)
    {
        Vector2 toP = player - m.Pos;
        switch (Phase)
        {
            case HerdPhase.Alarm when m.State is not (DeerState.Return):
                // the alert: head and tail up, facing the danger, until it is time to run
                if (m.AlertAt <= _clock) { if (m.State != DeerState.Alert) Enter(m, DeerState.Alert); m.Facing = FaceToward(m.Facing, toP); return new Step(Vector2.Zero, false); }
                return Calm(m, dt);
            case HerdPhase.Retreat or HerdPhase.Gathered:
            {
                if (m.Role == DeerRole.Stag) // withdrawing: back to the group
                {
                    Vector2 g = Slot(m) - m.Pos;
                    if (m.State == DeerState.Gather || g.Length() < 8) { if (m.State != DeerState.Gather) Enter(m, DeerState.Gather); m.Facing = FaceToward(m.Facing, toP); return new Step(Vector2.Zero, false); }
                    m.Facing = FaceToward(m.Facing, g);
                    return new Step(g.Normalized() * _s.FleeSpeed, false);
                }
                Vector2 to;
                float speed;
                if (m.Role == DeerRole.Fawn && m.Mother >= 0 && Members[m.Mother].Alive && Members[m.Mother].State != DeerState.Gather)
                { to = Members[m.Mother].Pos - Members[m.Mother].Facing * 8; speed = _s.FawnSpeed; } // at its mother's heels
                else { to = Slot(m); speed = m.Role == DeerRole.Fawn ? _s.FawnSpeed : _s.FleeSpeed; }
                Vector2 v = to - m.Pos;
                if (m.Role == DeerRole.Fawn && m.Mother >= 0 && Members[m.Mother].Alive && Members[m.Mother].State != DeerState.Gather && v.Length() < 6) { m.Facing = FaceToward(m.Facing, Members[m.Mother].Facing); return new Step(Members[m.Mother].Facing * speed * 0.9f, false); }
                if (v.Length() < 8 && (m.Role != DeerRole.Fawn || to.DistanceTo(_rally) < _s.RegroupRadius))
                {
                    if (m.State != DeerState.Gather) Enter(m, DeerState.Gather);
                    m.Facing = FaceToward(m.Facing, toP);
                    return new Step(Vector2.Zero, false);
                }
                if (m.State != DeerState.Flee) Enter(m, DeerState.Flee);
                m.Facing = FaceToward(m.Facing, v);
                return new Step(v.Normalized() * speed, false);
            }
            case HerdPhase.Watch:
                if (m.State != DeerState.Gather) Enter(m, DeerState.Gather);
                m.Facing = FaceToward(m.Facing, toP);
                return new Step(Vector2.Zero, false);
            case HerdPhase.Returning:
            {
                Vector2 g = m.Spot - m.Pos;
                if (m.State != DeerState.Return) return Calm(m, dt);
                if (g.Length() < 4) { Enter(m, DeerState.Look); m.ActivityLeft = 1 + R(m, 8) * 2; return new Step(Vector2.Zero, false); }
                m.Facing = FaceToward(m.Facing, g);
                return new Step(g.Normalized() * _s.WalkSpeed * 1.8f, false);
            }
        }
        return Calm(m, dt);
    }

    // the calm rhythm: graze, look, step — each deer to its own seeded times; a fawn lags and catches up; night: lying down
    private Step Calm(DeerMember m, float dt)
    {
        if (_night && m.State is not (DeerState.Rest or DeerState.CatchUp))
        {
            if (m.State is DeerState.Graze or DeerState.Look || m.StateTime > 2) { Enter(m, DeerState.Rest); return new Step(Vector2.Zero, false); }
        }
        if (!_night && m.State == DeerState.Rest) { Enter(m, DeerState.Look); m.ActivityLeft = 1 + R(m, 9); }
        if (m.State is DeerState.Alert or DeerState.Flee or DeerState.Gather or DeerState.Hold or DeerState.Withdraw or DeerState.Warn or DeerState.Charge or DeerState.Recover or DeerState.Return)
        { Enter(m, DeerState.Look); m.ActivityLeft = 1 + R(m, 10) * 2; }

        if (m.Role == DeerRole.Fawn && m.Mother >= 0 && Members[m.Mother].Alive)
        {
            var mom = Members[m.Mother];
            Vector2 heel = mom.Pos - mom.Facing * 10 + new Vector2(0, 3);
            float far = m.Pos.DistanceTo(heel);
            if (m.State == DeerState.CatchUp)
            {
                if (far <= _s.FawnKeepDistance) { m.Lag = 0; Enter(m, DeerState.Look); m.ActivityLeft = 0.6f + R(m, 11); return new Step(Vector2.Zero, false); }
                m.Facing = FaceToward(m.Facing, heel - m.Pos);
                return new Step((heel - m.Pos).Normalized() * _s.FawnCatchSpeed, false);
            }
            if (far > _s.FawnKeepDistance * 2.5f && m.State != DeerState.Rest)
            {
                m.Lag += dt; // it lingers on a tuft, then notices and trots after her
                if (m.Lag >= _s.FawnLagSeconds) { Enter(m, DeerState.CatchUp); return new Step(Vector2.Zero, false); }
            }
        }

        m.ActivityLeft -= dt;
        switch (m.State)
        {
            case DeerState.Step:
            {
                Vector2 g = m.Goal - m.Pos;
                if (g.Length() < 2 || m.StateTime >= _s.StepSeconds * 1.6f) { Next(m); return new Step(Vector2.Zero, false); }
                m.Facing = FaceToward(m.Facing, g);
                return new Step(g.Normalized() * _s.WalkSpeed, false);
            }
            case DeerState.Rest:
                return new Step(Vector2.Zero, false);
            default:
                if (m.ActivityLeft <= 0) Next(m);
                return new Step(Vector2.Zero, false);
        }
    }

    // the next calm activity, from the deer's own seeded roll (never all at once)
    private void Next(DeerMember m)
    {
        m.Cycle++;
        float r = R(m, 12);
        if (m.State == DeerState.Graze && r < 0.55f) { Enter(m, DeerState.Look); m.ActivityLeft = Mathf.Lerp(_s.LookSecondsMin, _s.LookSecondsMax, R(m, 13)); return; }
        if (r < 0.35f || m.State == DeerState.Step)
        {
            Enter(m, DeerState.Graze); m.ActivityLeft = Mathf.Lerp(_s.GrazeSecondsMin, _s.GrazeSecondsMax, R(m, 14));
            return;
        }
        // a few steps to another tuft, staying round its spot (a stag keeps to the edge)
        float a = R(m, 15) * Mathf.Tau;
        Vector2 goal = m.Pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.6f) * _s.StepDistance;
        Vector2 back = Anchor + (m.Spot - Anchor);
        if (goal.DistanceTo(back) > _s.Spread * 0.6f) goal = m.Pos.Lerp(back, 0.5f);
        if (m.Role == DeerRole.Fawn && m.Mother >= 0 && Members[m.Mother].Alive) goal = Members[m.Mother].Pos - Members[m.Mother].Facing * 10;
        m.Goal = goal;
        Enter(m, DeerState.Step);
    }

    /// <summary>
    /// A hit on a member from <paramref name="from"/> (world). A stag warning or charging takes a frontal blow on the antlers
    /// (deflected); from the side or behind, or <paramref name="through"/> (the Lâmina), the damage lands. A hit doe or fawn
    /// bolts with the herd.
    /// </summary>
    public HitResult TakeHit(int index, float damage, Vector2 from, bool through = false)
    {
        var m = Members[index];
        if (!m.Alive) return HitResult.None;
        if (m.Role == DeerRole.Stag && m.State is DeerState.Warn or DeerState.Charge && !through)
        {
            Vector2 dir = from - m.Pos;
            if (dir.LengthSquared() < 0.01f || dir.Normalized().Dot(m.Facing) > 0.2f) return HitResult.Deflected;
        }
        m.Health -= damage;
        if (m.Health <= 0.001f)
        {
            Enter(m, DeerState.Dead);
            if (m.Post != GuardPost.None) ReassignPosts();
            return HitResult.Killed;
        }
        if (m.State == DeerState.Recover) m.ExtraRecover += 0.25f;
        return HitResult.Damaged;
    }

    // a defender fell: the others take its post (the block first)
    private void ReassignPosts()
    {
        var left = Stags.ToList();
        var order = new[] { GuardPost.Block, GuardPost.Pass, GuardPost.Rear };
        for (int i = 0; i < left.Count; i++) left[i].Post = order[Math.Min(i, 2)];
    }

    /// <summary>A member that is already dead when the herd is built (its carcass lies in the world): it takes no part.</summary>
    public void SetDead(int index) { Enter(Members[index], DeerState.Dead); ReassignPosts(); }

    /// <summary>A guard-breaking hit (the charged Ki, a reinforced strike): the warning or the charge stops; the stag stays open.</summary>
    public bool Break(int index, float seconds)
    {
        var m = Members[index];
        if (m.Role != DeerRole.Stag || m.State is not (DeerState.Warn or DeerState.Charge)) return false;
        Enter(m, DeerState.Recover); m.ExtraRecover = seconds;
        return true;
    }

    /// <summary>The charge ran into something solid: it ends there.</summary>
    public void NotifyBlocked(int index)
    {
        var m = Members[index];
        if (m.State == DeerState.Charge) { Enter(m, DeerState.Recover); m.ExtraRecover = 0; }
    }

    /// <summary>True while hits land on this member without the antlers in the way.</summary>
    public bool Vulnerable(int index) => Members[index].State is not (DeerState.Warn or DeerState.Charge);
}
