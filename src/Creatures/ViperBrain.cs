using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The venom's numbers (T08b), in <c>plains_vibora.json</c> → <c>venom</c>.</summary>
public sealed class VenomSettings
{
    /// <summary>Seconds each bite adds.</summary>
    public float SecondsPerBite { get; set; } = 8;
    /// <summary>The cap a new bite renews up to (s).</summary>
    public float MaxSeconds { get; set; } = 20;
    /// <summary>Vida drained per second.</summary>
    public float HealthPerSecond { get; set; } = 0.12f;
    /// <summary>Ki drained per second.</summary>
    public float KiPerSecond { get; set; } = 0.6f;
    /// <summary>The venom alone never takes Vida below this.</summary>
    public float HealthFloor { get; set; } = 1;
}

/// <summary>The viper's curve as data (<c>plains_vibora.json</c> → <c>curve</c>); see <see cref="ViboraCurva"/>.</summary>
public sealed class ViperCurveData
{
    /// <summary>Body length, px.</summary>
    public float Comprimento { get; set; } = 22;
    /// <summary>The slither's wave height, px.</summary>
    public float Onda { get; set; } = 2;
    /// <summary>Waves along the body.</summary>
    public float Ondas { get; set; } = 1.5f;
    /// <summary>The S's height when coiled, px.</summary>
    public float AlturaS { get; set; } = 5;
    /// <summary>How far the head rises when coiled, px.</summary>
    public float Cabeca { get; set; } = 6;
    /// <summary>How far the head reaches in the strike, px.</summary>
    public float Alcance { get; set; } = 16;
    /// <summary>Body thickness, px.</summary>
    public float Grossura { get; set; } = 3;

    /// <summary>The drawing's curve.</summary>
    public ViboraCurva ToCurva() => new() { Comprimento = Comprimento, Onda = Onda, Ondas = Ondas, AlturaS = AlturaS, Cabeca = Cabeca, Alcance = Alcance, Grossura = Grossura };
}

/// <summary>The viper's numbers (T08b), from <c>assets/data/plains/plains_vibora.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class ViperSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_vibora.json";
    /// <summary>Hours on the stone.</summary>
    public float DayFrom { get; set; } = 7;
    /// <summary>Hours on the stone.</summary>
    public float DayTo { get; set; } = 18;
    /// <summary>The midday hours (more alert).</summary>
    public float NoonFrom { get; set; } = 11;
    /// <summary>The midday hours (more alert).</summary>
    public float NoonTo { get; set; } = 14;
    /// <summary>Alert distance multiplier at midday.</summary>
    public float NoonAlertMult { get; set; } = 1.3f;
    /// <summary>Alert distance (px) with the player still.</summary>
    public float AlertStill { get; set; } = 18;
    /// <summary>Alert distance sneaking.</summary>
    public float AlertSneak { get; set; } = 30;
    /// <summary>Alert distance walking.</summary>
    public float AlertWalk { get; set; } = 64;
    /// <summary>Alert distance fighting.</summary>
    public float AlertLoud { get; set; } = 84;
    /// <summary>The grass stirs this long before the coil.</summary>
    public float StirSeconds { get; set; } = 0.35f;
    /// <summary>The coil in S (the tell) before the strike.</summary>
    public float WarnSeconds { get; set; } = 0.6f;
    /// <summary>Fraction of the tell the head follows the player; then the strike's line is fixed.</summary>
    public float TrackFraction { get; set; } = 0.7f;
    /// <summary>Strike when the player is this close at the end of the tell.</summary>
    public float StrikeTrigger { get; set; } = 36;
    /// <summary>The strike's duration.</summary>
    public float StrikeSeconds { get; set; } = 0.2f;
    /// <summary>How far the body lunges in the strike (px).</summary>
    public float StrikeLunge { get; set; } = 10;
    /// <summary>The bite lands within this distance of the strike's line.</summary>
    public float BiteRadius { get; set; } = 7;
    /// <summary>The bite's damage.</summary>
    public float BiteDamage { get; set; } = 1;
    /// <summary>Speed of the way back to the stone (px/s).</summary>
    public float ReturnSpeed { get; set; } = 22;
    /// <summary>The way back lasts at least this (s): the opening.</summary>
    public float RecoverSeconds { get; set; } = 1.4f;
    /// <summary>At home, seconds before it can be alarmed again.</summary>
    public float RestSeconds { get; set; } = 0.8f;
    /// <summary>Coiled with nobody in reach, seconds until it relaxes.</summary>
    public float CalmSeconds { get; set; } = 1.6f;
    /// <summary>Hits it takes.</summary>
    public int Health { get; set; } = 2;
    /// <summary>Body radius for the blade.</summary>
    public float BodyRadius { get; set; } = 8;
    /// <summary>Chance of a Víbora Jade (the unit of the draw is the individual).</summary>
    public float RareChance { get; set; } = 0.05f;
    /// <summary>The venom.</summary>
    public VenomSettings Venom { get; set; } = new();
    /// <summary>The drawing's curve.</summary>
    public ViperCurveData Curve { get; set; } = new();

    /// <summary>Parses the data.</summary>
    public static ViperSettings Parse(string json) => JsonSerializer.Deserialize<ViperSettings>(json, PlainsGenSettings.Json) ?? new ViperSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static ViperSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new ViperSettings();

    private static ViperSettings? _current;
    /// <summary>The loaded data (read once; <see cref="Reload"/> after an edit).</summary>
    public static ViperSettings Current => _current ??= Load();
    /// <summary>Reads the file again (the Inspeção's live edits).</summary>
    public static ViperSettings Reload() => _current = Load();
    /// <summary>Uses these numbers from now on (the Inspeção, before saving).</summary>
    public static void Use(ViperSettings s) => _current = s;
}

/// <summary>The viper's states.</summary>
public enum ViperState
{
    /// <summary>On the hot stone.</summary>
    Basking,
    /// <summary>The grass stirs: it felt the player.</summary>
    Stir,
    /// <summary>Coiled in S (the tell); strikes at the end if the player is in reach.</summary>
    Coiled,
    /// <summary>The strike.</summary>
    Strike,
    /// <summary>Going back to the stone: the opening.</summary>
    Return,
    /// <summary>Under the stone at night.</summary>
    Hidden,
    /// <summary>Dead.</summary>
    Dead,
}

/// <summary>
/// The Víbora da Grama's behaviour (T08b), pure (no nodes; unit-tested). It basks on its hot stone; when the player comes
/// within the alert distance their way of moving allows (more at midday) the <b>grass stirs</b>, then it <b>coils in S</b>
/// facing them (the tell, <see cref="ViperSettings.WarnSeconds"/>; the head follows them for
/// <see cref="ViperSettings.TrackFraction"/> of it, then the line is fixed). If they are still within
/// <see cref="ViperSettings.StrikeTrigger"/> it <b>strikes</b> along that line — short: stepping out of the line is enough —
/// and then slithers <b>back to the stone</b> (the opening, at least <see cref="ViperSettings.RecoverSeconds"/>). It does
/// not chase: it must be home again (and rest) before another strike. At night it hides under the stone.
/// </summary>
public sealed class ViperBrain
{
    /// <summary>One update's output.</summary>
    /// <param name="Position">Where the viper's body is now (world).</param>
    /// <param name="Bit">True on the frame the strike reaches the player.</param>
    public readonly record struct Step(Vector2 Position, bool Bit);

    private readonly ViperSettings _s;
    private bool _bitThisStrike;
    private Vector2 _strikeFrom;

    /// <summary>Current state.</summary>
    public ViperState State { get; private set; } = ViperState.Basking;
    /// <summary>Seconds in the current state.</summary>
    public float StateTime { get; private set; }
    /// <summary>Where it faces (and strikes).</summary>
    public Vector2 Facing { get; private set; } = Vector2.Right;
    /// <summary>The body's position (world).</summary>
    public Vector2 Position { get; private set; }
    /// <summary>Its stone (world).</summary>
    public Vector2 Home { get; }
    /// <summary>Health left.</summary>
    public float Health { get; private set; }
    /// <summary>0–1 how far the strike is out (0 coiled, 1 at full reach).</summary>
    public float StrikeOut => State == ViperState.Strike ? Mathf.Sin(Mathf.Pi * Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.StrikeSeconds), 0, 1)) : 0;
    /// <summary>True once the tell has fixed the strike's line.</summary>
    public bool LineLocked => State == ViperState.Strike || (State == ViperState.Coiled && StateTime >= _s.WarnSeconds * _s.TrackFraction);
    /// <summary>Seconds since the grass began to stir (the viper's own clock for this alarm), or −1 while it basks.</summary>
    public float SinceAlarm { get; private set; } = -1;
    /// <summary>Strikes made (checks).</summary>
    public int Strikes { get; private set; }
    /// <summary>Seconds since the last strike ended its way back (a strike needs the viper home first).</summary>
    public float RestLeft { get; private set; }

    /// <summary>Creates the brain on its stone with full health.</summary>
    public ViperBrain(ViperSettings s, Vector2 home) { _s = s; Home = home; Position = home; Health = s.Health; }

    private void Enter(ViperState st)
    {
        State = st; StateTime = 0;
        if (st == ViperState.Stir) SinceAlarm = 0; else if (st is ViperState.Basking or ViperState.Hidden or ViperState.Dead) SinceAlarm = -1;
    }

    /// <summary>The alert distance for the way the player moves and the hour.</summary>
    public static float AlertDistance(ViperSettings s, Disturbance d, float hour)
    {
        float r = d switch { Disturbance.Still => s.AlertStill, Disturbance.Sneak => s.AlertSneak, Disturbance.Loud => s.AlertLoud, _ => s.AlertWalk };
        return IsNoon(s, hour) ? r * s.NoonAlertMult : r;
    }

    /// <summary>True for the hours the viper is on its stone.</summary>
    public static bool IsDay(ViperSettings s, float hour) => hour < 0 || (hour >= s.DayFrom && hour < s.DayTo);
    /// <summary>True for the midday hours (more alert).</summary>
    public static bool IsNoon(ViperSettings s, float hour) => hour >= s.NoonFrom && hour < s.NoonTo;

    /// <summary>
    /// The tip of the strike right now (world): from the body along the line, as far as the strike has gone. The bite lands
    /// on whoever is within <see cref="ViperSettings.BiteRadius"/> of the segment body → tip.
    /// </summary>
    public Vector2 Tip => Position + Facing * (_s.Curve.Alcance * StrikeOut);

    /// <summary>Advances by <paramref name="dt"/> seconds; <paramref name="player"/> is where the player stands.</summary>
    public Step Update(float dt, Vector2 player, Disturbance d, float hour, bool canBite)
    {
        StateTime += dt;
        if (SinceAlarm >= 0) SinceAlarm += dt;
        RestLeft = Mathf.Max(0, RestLeft - dt);
        if (State == ViperState.Dead) return new Step(Position, false);
        bool day = IsDay(_s, hour);
        if (!day && State is ViperState.Basking or ViperState.Hidden) { if (State != ViperState.Hidden) Enter(ViperState.Hidden); Position = Home; return new Step(Position, false); }
        if (day && State == ViperState.Hidden) Enter(ViperState.Basking);
        float dist = player.DistanceTo(Position);
        Vector2 toPlayer = dist > 0.01f ? (player - Position) / dist : Facing;
        bool bit = false;
        switch (State)
        {
            case ViperState.Basking:
                if (RestLeft <= 0 && dist <= AlertDistance(_s, d, hour)) { Enter(ViperState.Stir); Facing = toPlayer; }
                break;
            case ViperState.Stir:
                Facing = toPlayer;
                if (StateTime >= _s.StirSeconds) Enter(ViperState.Coiled);
                break;
            case ViperState.Coiled:
                if (StateTime < _s.WarnSeconds * _s.TrackFraction) Facing = toPlayer; // the head follows; then the line is fixed
                if (StateTime >= _s.WarnSeconds)
                {
                    if (dist <= _s.StrikeTrigger) { Enter(ViperState.Strike); _strikeFrom = Position; _bitThisStrike = false; Strikes++; }
                    else if (dist > AlertDistance(_s, d, hour) && StateTime >= _s.WarnSeconds + _s.CalmSeconds) Enter(ViperState.Basking);
                    else if (dist <= AlertDistance(_s, d, hour)) { Facing = toPlayer; StateTime = _s.WarnSeconds * _s.TrackFraction; } // still watching: a new tell, from the fixed part
                }
                break;
            case ViperState.Strike:
            {
                float k = Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.StrikeSeconds), 0, 1);
                Position = _strikeFrom + Facing * (_s.StrikeLunge * Mathf.Min(1, k * 2)); // the body lunges in the first half and stays
                if (!_bitThisStrike && canBite && DistanceToSegment(player, Position, Tip) <= _s.BiteRadius && StrikeOut > 0.5f) { bit = true; _bitThisStrike = true; }
                if (StateTime >= _s.StrikeSeconds) Enter(ViperState.Return);
                break;
            }
            case ViperState.Return:
            {
                Vector2 back = Home - Position;
                float step = _s.ReturnSpeed * dt;
                if (back.Length() <= step) Position = Home; else { Position += back.Normalized() * step; Facing = back.Normalized(); }
                if (Position == Home && StateTime >= _s.RecoverSeconds) { Enter(ViperState.Basking); RestLeft = _s.RestSeconds; }
                break;
            }
        }
        return new Step(Position, bit);
    }

    /// <summary>A hit: it loses health (any state but hidden or dead); true when it died.</summary>
    public HitResult TakeHit(float damage)
    {
        if (State is ViperState.Dead or ViperState.Hidden) return HitResult.None;
        Health -= damage;
        if (Health > 0.001f) return HitResult.Damaged;
        Enter(ViperState.Dead);
        return HitResult.Killed;
    }

    /// <summary>The distance from <paramref name="p"/> to the segment <paramref name="a"/>–<paramref name="b"/>.</summary>
    public static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float l2 = ab.LengthSquared();
        if (l2 < 0.0001f) return p.DistanceTo(a);
        float t = Mathf.Clamp((p - a).Dot(ab) / l2, 0, 1);
        return p.DistanceTo(a + ab * t);
    }

    /// <summary>The Víbora Jade: the unit of the draw is the individual (its stone's id) with the seed.</summary>
    public static bool IsRare(ViperSettings s, int seed, string id) => FaunaRoll.Roll01(seed, id, 2) < s.RareChance;
}
