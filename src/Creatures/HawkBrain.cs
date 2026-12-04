using System.Collections.Generic;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The hawk's shape as data (<c>plains_falcao.json</c> → <c>shape</c>); see <see cref="FalcaoForma"/>.</summary>
public sealed class HawkShapeData
{
#pragma warning disable CS1591 // explained in the JSON's _doc
    public float Corpo { get; set; } = 8;
    public float Asa { get; set; } = 11;
    public float AsaMergulho { get; set; } = 4;
    public float Cauda { get; set; } = 5;
    public float Bico { get; set; } = 2;
    public float Garra { get; set; } = 2;
    public float Sombra { get; set; } = 14;
#pragma warning restore CS1591
    /// <summary>The drawing's shape.</summary>
    public FalcaoForma ToForma() => new() { Corpo = Corpo, Asa = Asa, AsaMergulho = AsaMergulho, Cauda = Cauda, Bico = Bico, Garra = Garra, Sombra = Sombra };
}

/// <summary>The Falcão-de-Vento's numbers (T08g), from <c>assets/data/plains/plains_falcao.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class HawkSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_falcao.json";
#pragma warning disable CS1591
    public float DayFrom { get; set; } = 6;
    public float DayTo { get; set; } = 19;
    public float Altitude { get; set; } = 72;
    public float CircleRadius { get; set; } = 110;
    public float CircleDegrees { get; set; } = 38;
    public float TerritoryRadius { get; set; } = 280;
    public float SpotRabbit { get; set; } = 210;
    public float SpotFawn { get; set; } = 230;
    public float SpotPlayer { get; set; } = 150;
    public bool TargetsPlayer { get; set; } = true;
    public float PlayerOpenRadius { get; set; } = 44;
    public bool SpareStartRabbits { get; set; } = true;
    public float TellSeconds { get; set; } = 0.7f;
    public float DiveSpeed { get; set; } = 240;
    public float DiveMinSeconds { get; set; } = 0.45f;
    public float CatchRadius { get; set; } = 10;
    public float HitRadius { get; set; } = 13;
    public float DiveDamage { get; set; } = 2;
    public float FawnDamage { get; set; } = 2;
    public float GroundSeconds { get; set; } = 1.2f;
    public float FeedSeconds { get; set; } = 3;
    public float ClimbSeconds { get; set; } = 1.1f;
    public float FocusMaxHeight { get; set; } = 12;
    public float DiveCooldown { get; set; } = 6;
    public float PlayerDiveCooldown { get; set; } = 9;
    public float HitPush { get; set; } = 6;
    public float Health { get; set; } = 4;
    public float BodyRadius { get; set; } = 8;
    public float MarkSeconds { get; set; } = 120;
    public int FlightFeathers { get; set; } = 2;
    public int FlightFeathersPerGrade { get; set; } = 1;
    public float RareChance { get; set; } = 0.01f;
#pragma warning restore CS1591
    /// <summary>The drawing's shape.</summary>
    public HawkShapeData Shape { get; set; } = new();

    /// <summary>Parses the data.</summary>
    public static HawkSettings Parse(string json) => JsonSerializer.Deserialize<HawkSettings>(json, PlainsGenSettings.Json) ?? new HawkSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static HawkSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new HawkSettings();
    private static HawkSettings? _current;
    /// <summary>The loaded data (read once; <see cref="Reload"/> after an edit).</summary>
    public static HawkSettings Current => _current ??= Load();
    /// <summary>Reads the file again (the Inspeção's live edits).</summary>
    public static HawkSettings Reload() => _current = Load();
}

/// <summary>The hawk's states.</summary>
public enum HawkState
{
    /// <summary>Night: gone to roost (not in the Planície).</summary>
    Roost,
    /// <summary>Circling high over its territory, its shadow on the ground.</summary>
    Soar,
    /// <summary>It saw prey: the screech, the red !, a tighter turn; the dive's point locks at the end.</summary>
    Spot,
    /// <summary>The dive: down in a straight line to the locked point.</summary>
    Dive,
    /// <summary>On the ground after the dive, wings open (the opening).</summary>
    Ground,
    /// <summary>Climbing back to its height.</summary>
    Climb,
    /// <summary>Dead.</summary>
    Dead,
}

/// <summary>What the hawk may dive at (filled by its node from the real animals and the player).</summary>
/// <param name="Id">The prey's id ("" for the player).</param>
/// <param name="Pos">Where it is (ground).</param>
/// <param name="Kind">"rabbit", "fawn" or "player".</param>
public readonly record struct HawkPrey(string Id, Vector2 Pos, string Kind);

/// <summary>
/// The Falcão-de-Vento's behaviour (T08g), pure (no nodes). By day it <b>circles</b> high over its territory (its shadow
/// marks where it is); when it sees a rabbit out of its burrow, an unguarded fawn, or you in the open, it <b>screeches</b>
/// (the red !) and turns tighter for <c>tell_seconds</c>, then the point locks and it <b>dives</b> in a straight line —
/// stepping out of the point escapes; at the bottom it takes the prey or strikes you once, then stays a moment <b>on the
/// ground with its wings open</b> (the opening: the blade and the Ki shot reach it) and <b>climbs</b> back. At night it
/// is gone to roost.
/// </summary>
public sealed class HawkBrain
{
    /// <summary>One update's output.</summary>
    /// <param name="Velocity">How its ground point moves (px/s).</param>
    /// <param name="Caught">The prey taken this frame (its id), or null.</param>
    /// <param name="HitPlayer">True on the frame its talons reach you.</param>
    /// <param name="Mark">Where the dive ended (the marks on the ground), or null.</param>
    public readonly record struct Step(Vector2 Velocity, string? Caught, bool HitPlayer, Vector2? Mark);

    private readonly HawkSettings _s;
    private float _angle, _cool, _alt0, _feed;
    private Vector2 _aim, _diveFrom;
    private HawkPrey? _target;
    private bool _caught;

    /// <summary>Its state.</summary>
    public HawkState State { get; private set; } = HawkState.Soar;
    /// <summary>Seconds in the state.</summary>
    public float StateTime { get; private set; }
    /// <summary>The territory's centre.</summary>
    public Vector2 Home { get; }
    /// <summary>Height above its shadow (px).</summary>
    public float Altitude { get; private set; }
    /// <summary>Where it faces (ground).</summary>
    public Vector2 Facing { get; private set; } = Vector2.Right;
    /// <summary>Health left.</summary>
    public float Health { get; private set; }
    /// <summary>The dive's point (the locked one during the dive; the target's during the warning).</summary>
    public Vector2 Aim => _aim;
    /// <summary>What it is after ("rabbit", "fawn", "player"), or "".</summary>
    public string TargetKind => _target?.Kind ?? "";
    /// <summary>True when the last dive took a prey.</summary>
    public bool LastCaught => _caught;
    /// <summary>Atelier 05: 0 … 1 through the dive (the descent done) or the climb — for the drawing only.</summary>
    public float Progress { get; private set; }
    /// <summary>Dives made (checks).</summary>
    public int Dives { get; private set; }

    /// <summary>Creates it circling over its territory (the angle seeded by its place).</summary>
    public HawkBrain(HawkSettings s, Vector2 home, float startAngle)
    {
        _s = s; Home = home; Health = s.Health; _angle = startAngle; Altitude = s.Altitude; _cool = 2 + startAngle % 3;
    }

    private void Enter(HawkState st) { State = st; StateTime = 0; }

    /// <summary>True in its hunting hours.</summary>
    public static bool IsDay(HawkSettings s, float hour) => hour < 0 || hour >= s.DayFrom && hour < s.DayTo;

    /// <summary>True while it can be focused and hit (low enough).</summary>
    public bool Low => State != HawkState.Dead && State != HawkState.Roost && Altitude <= _s.FocusMaxHeight;

    /// <summary>Advances it. <paramref name="pos"/> is its ground point; <paramref name="prey"/> what it may dive at now.</summary>
    public Step Update(float dt, Vector2 pos, float hour, IReadOnlyList<HawkPrey> prey, bool playerCanBeHit)
    {
        StateTime += dt; _cool = Mathf.Max(0, _cool - dt);
        bool day = IsDay(_s, hour);
        switch (State)
        {
            case HawkState.Dead:
                Altitude = 0;
                return default;
            case HawkState.Roost:
                if (day) { Enter(HawkState.Soar); Altitude = _s.Altitude; }
                return default;
            case HawkState.Soar:
            {
                if (!day) { Enter(HawkState.Roost); return default; }
                Altitude = Mathf.MoveToward(Altitude, _s.Altitude, dt * 40);
                if (_cool <= 0 && Pick(pos, prey) is { } t) { _target = t; _aim = t.Pos; Enter(HawkState.Spot); }
                return Circle(dt, pos, 1);
            }
            case HawkState.Spot:
            {
                // the warning: the screech and a tighter turn; the point follows the target, then locks
                HawkPrey? live = null;
                foreach (var p in prey) if (_target is { } tg && p.Id == tg.Id && p.Kind == tg.Kind) live = p;
                if (live is { } l) _aim = l.Pos; else if (_target?.Kind != "player") { _target = null; Enter(HawkState.Soar); return Circle(dt, pos, 1); }
                Facing = (_aim - pos).LengthSquared() > 1 ? (_aim - pos).Normalized() : Facing;
                if (StateTime >= _s.TellSeconds) { _diveFrom = pos; _alt0 = Altitude; Dives++; _caught = false; Enter(HawkState.Dive); }
                return Circle(dt, pos, 1.6f);
            }
            case HawkState.Dive:
            {
                float total = Mathf.Max(_s.DiveMinSeconds, _diveFrom.DistanceTo(_aim) / Mathf.Max(1, _s.DiveSpeed));
                float k = Mathf.Clamp(StateTime / total, 0, 1);
                Progress = k;
                Altitude = _alt0 * (1 - k) * (1 - k * 0.3f);
                Vector2 want = _diveFrom.Lerp(_aim, k);
                Vector2 v = (want - pos) / Mathf.Max(dt, 0.001f);
                if ((_aim - _diveFrom).LengthSquared() > 1) Facing = (_aim - _diveFrom).Normalized();
                if (k < 1) return new Step(v, null, false, null);
                // the bottom: the prey within reach is taken, you within reach are struck (once)
                Altitude = 0;
                string? caught = null; bool hit = false;
                foreach (var p in prey)
                {
                    if (p.Kind == "player") { if (playerCanBeHit && p.Pos.DistanceTo(_aim) <= _s.HitRadius) hit = true; continue; }
                    if (caught == null && p.Pos.DistanceTo(_aim) <= _s.CatchRadius + (p.Kind == "fawn" ? 4 : 0)) caught = p.Id;
                }
                _caught = caught != null;
                _feed = _caught && _target?.Kind == "rabbit" ? _s.FeedSeconds : 0;
                _cool = _target?.Kind == "player" ? _s.PlayerDiveCooldown : _s.DiveCooldown;
                _target = null;
                Enter(HawkState.Ground);
                return new Step(v, caught, hit, _aim);
            }
            case HawkState.Ground:
                Altitude = 0;
                if (StateTime >= _s.GroundSeconds + _feed) Enter(HawkState.Climb);
                return default;
            case HawkState.Climb:
            {
                float k = Mathf.Clamp(StateTime / Mathf.Max(0.1f, _s.ClimbSeconds), 0, 1);
                Progress = k;
                Altitude = _s.Altitude * k * k;
                if (k >= 1) Enter(day ? HawkState.Soar : HawkState.Roost);
                return Circle(dt, pos, 0.6f);
            }
        }
        return default;
    }

    // the circle over the territory; its ground point follows the circle at the circle's speed
    private Step Circle(float dt, Vector2 pos, float tight)
    {
        _angle += Mathf.DegToRad(_s.CircleDegrees * tight) * dt;
        Vector2 on = Home + Vector2.Right.Rotated(_angle) * _s.CircleRadius / Mathf.Max(1, tight * 0.8f);
        Vector2 v = on - pos;
        float speed = Mathf.DegToRad(_s.CircleDegrees * tight) * _s.CircleRadius + 20;
        if (v.Length() > 2) { v = v.Normalized() * Mathf.Min(speed * 1.5f, v.Length() / Mathf.Max(dt, 0.001f)); Facing = v.Normalized(); }
        return new Step(v, null, false, null);
    }

    // the nearest prey it sees: rabbits and fawns first, you only when there is none
    private HawkPrey? Pick(Vector2 pos, IReadOnlyList<HawkPrey> prey)
    {
        HawkPrey? best = null; float bd = float.MaxValue; HawkPrey? you = null;
        foreach (var p in prey)
        {
            if (p.Pos.DistanceTo(Home) > _s.TerritoryRadius) continue;
            float d = pos.DistanceTo(p.Pos);
            if (p.Kind == "player") { if (_s.TargetsPlayer && d <= _s.SpotPlayer) you = p; continue; }
            float reach = p.Kind == "fawn" ? _s.SpotFawn : _s.SpotRabbit;
            if (d <= reach && d < bd) { bd = d; best = p; }
        }
        return best ?? you;
    }

    /// <summary>A hit: only when it is low (on the ground after the dive, in the dive's last moment, the start of the climb).</summary>
    public HitResult TakeHit(float damage)
    {
        if (!Low) return HitResult.None;
        Health -= damage;
        if (Health <= 0.001f) { Enter(HawkState.Dead); Altitude = 0; return HitResult.Killed; }
        if (State == HawkState.Ground) StateTime = Mathf.Max(0, StateTime - 0.15f); // stunned a little: the opening lasts a moment more
        return HitResult.Damaged;
    }

    /// <summary>The Falcão Asas-de-Nuvem: the unit of the draw is the territory (its id) with the seed.</summary>
    public static bool IsRare(HawkSettings s, int seed, string id) => FaunaRoll.Roll01(seed, id, 81) < s.RareChance;
}
