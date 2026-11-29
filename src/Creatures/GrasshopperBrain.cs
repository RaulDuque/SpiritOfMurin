using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The grasshopper's shape as data (<c>plains_gafanhoto.json</c> → <c>shape</c>); see <see cref="GafanhotoForma"/>.</summary>
public sealed class GrasshopperShapeData
{
    /// <summary>Body length, px.</summary>
    public float Comprimento { get; set; } = 12;
    /// <summary>Hind femur, px.</summary>
    public float Coxa { get; set; } = 5;
    /// <summary>Hind tibia (the blade), px.</summary>
    public float Lamina { get; set; } = 5;
    /// <summary>How much the knees rise when folded, px.</summary>
    public float Joelho { get; set; } = 3;
    /// <summary>Shadow width at rest, px.</summary>
    public float Sombra { get; set; } = 10;

    /// <summary>The drawing's shape.</summary>
    public GafanhotoForma ToForma() => new() { Comprimento = Comprimento, Coxa = Coxa, Lamina = Lamina, Joelho = Joelho, Sombra = Sombra };
}

/// <summary>The mantis's shape as data (<c>plains_gafanhoto.json</c> → <c>mantis_shape</c>); see <see cref="LouvaForma"/>.</summary>
public sealed class MantisShapeData
{
    /// <summary>Neck height, px.</summary>
    public float Pescoco { get; set; } = 8;
    /// <summary>Blade thigh, px.</summary>
    public float Braco { get; set; } = 5;
    /// <summary>Blade, px.</summary>
    public float Lamina { get; set; } = 5;
    /// <summary>Flared wings, px.</summary>
    public float Asa { get; set; } = 7;

    /// <summary>The drawing's shape.</summary>
    public LouvaForma ToForma() => new() { Pescoco = Pescoco, Braco = Braco, Lamina = Lamina, Asa = Asa };
}

/// <summary>The Louva-a-Deus Jade's numbers (T08c), in <c>plains_gafanhoto.json</c> → <c>mantis</c>.</summary>
public sealed class MantisSettings
{
    /// <summary>Alert distances (px): still, sneaking, walking, fighting.</summary>
    public float AlertStill { get; set; } = 18;
    /// <summary>Alert distance sneaking.</summary>
    public float AlertSneak { get; set; } = 30;
    /// <summary>Alert distance walking.</summary>
    public float AlertWalk { get; set; } = 60;
    /// <summary>Alert distance fighting.</summary>
    public float AlertLoud { get; set; } = 76;
    /// <summary>It starts the attack when the player is this close.</summary>
    public float Trigger { get; set; } = 26;
    /// <summary>From the high guard to the first strike (the blade starts to move).</summary>
    public float WindupSeconds { get; set; } = 0.45f;
    /// <summary>The first strike going out.</summary>
    public float Strike1Out { get; set; } = 0.1f;
    /// <summary>The first strike's contact time, at full reach.</summary>
    public float Strike1Active { get; set; } = 0.1f;
    /// <summary>The first strike's reach (px).</summary>
    public float Strike1Reach { get; set; } = 22;
    /// <summary>The pause with the blade cocked back.</summary>
    public float PauseSeconds { get; set; } = 0.6f;
    /// <summary>The second strike going out.</summary>
    public float Strike2Out { get; set; } = 0.12f;
    /// <summary>The second strike's contact time.</summary>
    public float Strike2Active { get; set; } = 0.12f;
    /// <summary>The second strike's reach (px).</summary>
    public float Strike2Reach { get; set; } = 30;
    /// <summary>How far the body steps in during the second strike (px): the first one's hit pushes the player back.</summary>
    public float Strike2Lunge { get; set; } = 18;
    /// <summary>The step of the second strike stops this far from the player (px): it never goes through them.</summary>
    public float Strike2Gap { get; set; } = 12;
    /// <summary>The opening after the second strike.</summary>
    public float OpenSeconds { get; set; } = 1.2f;
    /// <summary>Half width of each strike's line (px).</summary>
    public float ContactRadius { get; set; } = 8;
    /// <summary>Damage of each strike.</summary>
    public float Damage { get; set; } = 1;
    /// <summary>How far it is pushed back by a parry (px).</summary>
    public float ParryPush { get; set; } = 8;
    /// <summary>Extra opening when the second strike was parried (s).</summary>
    public float ParryOpenBonus { get; set; } = 0.6f;
    /// <summary>Approach speed inside its ground (px/s).</summary>
    public float StalkSpeed { get; set; } = 12;
    /// <summary>Walking back to its spot (px/s).</summary>
    public float WalkSpeed { get; set; } = 18;
    /// <summary>Its ground around its spot (px).</summary>
    public float TerritoryRadius { get; set; } = 90;
    /// <summary>Hits it takes.</summary>
    public int Health { get; set; } = 4;
    /// <summary>Body radius for the blade.</summary>
    public float BodyRadius { get; set; } = 9;
}

/// <summary>The Gafanhoto-Lâmina's numbers (T08c), from <c>assets/data/plains/plains_gafanhoto.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class GrasshopperSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_gafanhoto.json";
    /// <summary>The hot hours (it defends its tuft).</summary>
    public float HotFrom { get; set; } = 9;
    /// <summary>The hot hours.</summary>
    public float HotTo { get; set; } = 17;
    /// <summary>Alert distance (px) with the player still.</summary>
    public float AlertStill { get; set; } = 20;
    /// <summary>Alert distance sneaking.</summary>
    public float AlertSneak { get; set; } = 36;
    /// <summary>Alert distance walking.</summary>
    public float AlertWalk { get; set; } = 72;
    /// <summary>Alert distance fighting.</summary>
    public float AlertLoud { get; set; } = 92;
    /// <summary>Outside the hot hours the alert distances are multiplied by this.</summary>
    public float ColdAlertMult { get; set; } = 0.45f;
    /// <summary>The fold before the jump (the tell).</summary>
    public float FoldSeconds { get; set; } = 0.55f;
    /// <summary>Fraction of the fold the head follows the player; then the spot is fixed.</summary>
    public float TrackFraction { get; set; } = 0.7f;
    /// <summary>The longest jump (px).</summary>
    public float JumpMax { get; set; } = 110;
    /// <summary>The flight's duration.</summary>
    public float JumpSeconds { get; set; } = 0.55f;
    /// <summary>The flight's height at its middle (px).</summary>
    public float JumpHeight { get; set; } = 16;
    /// <summary>It lands this far past the fixed spot, on the same line (px).</summary>
    public float Overshoot { get; set; } = 10;
    /// <summary>The landing hits whoever is this close to where it lands (px).</summary>
    public float HitRadius { get; set; } = 12;
    /// <summary>The landing's damage.</summary>
    public float Damage { get; set; } = 1;
    /// <summary>After a landing that hit: still for this long.</summary>
    public float SettleSeconds { get; set; } = 0.6f;
    /// <summary>After a landing that missed: tipped over for this long (the opening).</summary>
    public float StaggerSeconds { get; set; } = 1.3f;
    /// <summary>Its ground around the tuft (px).</summary>
    public float TerritoryRadius { get; set; } = 120;
    /// <summary>Each hop back to the tuft (px).</summary>
    public float HopDistance { get; set; } = 22;
    /// <summary>Each hop's duration.</summary>
    public float HopSeconds { get; set; } = 0.3f;
    /// <summary>Hits it takes.</summary>
    public int Health { get; set; } = 2;
    /// <summary>Body radius for the blade.</summary>
    public float BodyRadius { get; set; } = 7;
    /// <summary>Chance of a Louva-a-Deus Jade instead (the unit of the draw is the individual).</summary>
    public float RareChance { get; set; } = 0.05f;
    /// <summary>The drawing's shape.</summary>
    public GrasshopperShapeData Shape { get; set; } = new();
    /// <summary>The Louva-a-Deus Jade.</summary>
    public MantisSettings Mantis { get; set; } = new();
    /// <summary>The mantis's drawing.</summary>
    public MantisShapeData MantisShape { get; set; } = new();

    /// <summary>Parses the data.</summary>
    public static GrasshopperSettings Parse(string json) => JsonSerializer.Deserialize<GrasshopperSettings>(json, PlainsGenSettings.Json) ?? new GrasshopperSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static GrasshopperSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new GrasshopperSettings();

    private static GrasshopperSettings? _current;
    /// <summary>The loaded data (read once; <see cref="Reload"/> after an edit).</summary>
    public static GrasshopperSettings Current => _current ??= Load();
    /// <summary>Reads the file again (the Inspeção's live edits).</summary>
    public static GrasshopperSettings Reload() => _current = Load();
    /// <summary>Uses these numbers from now on (the Inspeção, before saving).</summary>
    public static void Use(GrasshopperSettings s) => _current = s;
}

/// <summary>The grasshopper's states.</summary>
public enum GrasshopperState
{
    /// <summary>Still in its tuft.</summary>
    Rest,
    /// <summary>Folding the legs (the tell): the head follows, then the spot is fixed.</summary>
    Fold,
    /// <summary>In the air towards the fixed spot.</summary>
    Jump,
    /// <summary>Landed on the player (the hit): still for a moment.</summary>
    Settle,
    /// <summary>Landed past the player: tipped over (the opening).</summary>
    Stagger,
    /// <summary>Hopping back to its tuft.</summary>
    Return,
    /// <summary>Dead.</summary>
    Dead,
}

/// <summary>
/// The Gafanhoto-Lâmina's behaviour (T08c), pure (no nodes; unit-tested). It defends one tuft of tall grass in the hot
/// hours. When the player comes within the alert distance their way of moving allows, it <b>folds its legs</b>
/// (<see cref="GrasshopperSettings.FoldSeconds"/>): for <see cref="GrasshopperSettings.TrackFraction"/> of it the head
/// follows them, then the <b>spot is fixed</b> (where they stood, inside its ground and within
/// <see cref="GrasshopperSettings.JumpMax"/>). It <b>jumps</b> there and lands a little past it: the landing hits whoever
/// is within <see cref="GrasshopperSettings.HitRadius"/>, once per landing. If the player left the line, it lands
/// <b>tipped over</b> (<see cref="GrasshopperSettings.StaggerSeconds"/>, the opening). When the player leaves its ground it
/// <b>hops back to the tuft</b>. In the air it cannot be cut.
/// </summary>
public sealed class GrasshopperBrain
{
    /// <summary>One update's output.</summary>
    /// <param name="Position">Where it is on the ground (world; its shadow).</param>
    /// <param name="Height">How high it is above that point (px).</param>
    /// <param name="Hit">True on the landing frame that hit the player.</param>
    public readonly record struct Step(Vector2 Position, float Height, bool Hit);

    private readonly GrasshopperSettings _s;
    private Vector2 _from, _to;

    /// <summary>Current state.</summary>
    public GrasshopperState State { get; private set; } = GrasshopperState.Rest;
    /// <summary>Seconds in the current state.</summary>
    public float StateTime { get; private set; }
    /// <summary>Where it faces.</summary>
    public Vector2 Facing { get; private set; } = Vector2.Right;
    /// <summary>Its place on the ground (world).</summary>
    public Vector2 Position { get; private set; }
    /// <summary>Height above the ground (px).</summary>
    public float Height { get; private set; }
    /// <summary>Its tuft (world).</summary>
    public Vector2 Home { get; }
    /// <summary>Health left.</summary>
    public float Health { get; private set; }
    /// <summary>The spot it aims at (world): follows the player during the first part of the fold, then fixed.</summary>
    public Vector2 Target { get; private set; }
    /// <summary>Where the current (or last) jump lands (world).</summary>
    public Vector2 LandAt => _to;
    /// <summary>Where the current (or last) jump started (world).</summary>
    public Vector2 JumpFrom => _from;
    /// <summary>True once the spot is fixed (the rest of the fold and the jump).</summary>
    public bool SpotFixed => State == GrasshopperState.Jump || (State == GrasshopperState.Fold && StateTime >= _s.FoldSeconds * _s.TrackFraction);
    /// <summary>0–1 how folded the legs are.</summary>
    public float Fold => State == GrasshopperState.Fold ? Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.FoldSeconds * _s.TrackFraction), 0, 1) : 0;
    /// <summary>True while it lies tipped over after a miss (the opening).</summary>
    public bool Vulnerable => State == GrasshopperState.Stagger;
    /// <summary>Seconds since the fold began (its own clock for this alarm), or −1 at rest.</summary>
    public float SinceAlarm { get; private set; } = -1;
    /// <summary>Jumps made (checks).</summary>
    public int Jumps { get; private set; }
    /// <summary>Landings that hit (checks).</summary>
    public int Hits { get; private set; }
    /// <summary>Landings that missed (checks).</summary>
    public int Misses { get; private set; }

    /// <summary>Creates the brain in its tuft with full health.</summary>
    public GrasshopperBrain(GrasshopperSettings s, Vector2 home) { _s = s; Home = home; Position = home; Target = home; Health = s.Health; }

    private void Enter(GrasshopperState st)
    {
        State = st; StateTime = 0;
        if (st == GrasshopperState.Fold) SinceAlarm = 0; else if (st is GrasshopperState.Rest or GrasshopperState.Dead) SinceAlarm = -1;
        if (st != GrasshopperState.Jump && st != GrasshopperState.Return) Height = 0;
    }

    /// <summary>True for the hot hours (it defends its tuft); a negative hour (no sky: checks) counts as hot.</summary>
    public static bool IsHot(GrasshopperSettings s, float hour) => hour < 0 || (hour >= s.HotFrom && hour < s.HotTo);

    /// <summary>The alert distance for the way the player moves and the hour.</summary>
    public static float AlertDistance(GrasshopperSettings s, Disturbance d, float hour)
    {
        float r = d switch { Disturbance.Still => s.AlertStill, Disturbance.Sneak => s.AlertSneak, Disturbance.Loud => s.AlertLoud, _ => s.AlertWalk };
        return IsHot(s, hour) ? r : r * s.ColdAlertMult;
    }

    /// <summary>The spot it would land on to reach <paramref name="player"/> from <paramref name="from"/>: within its jump and its ground.</summary>
    public static Vector2 Aim(GrasshopperSettings s, Vector2 home, Vector2 from, Vector2 player)
    {
        Vector2 t = player, d = t - from;
        if (d.Length() > s.JumpMax) t = from + d.Normalized() * s.JumpMax;
        Vector2 h = t - home;
        if (h.Length() > s.TerritoryRadius) t = home + h.Normalized() * s.TerritoryRadius;
        return t;
    }

    private bool Engage(Vector2 player, Disturbance d, float hour) =>
        player.DistanceTo(Position) <= AlertDistance(_s, d, hour) && player.DistanceTo(Home) <= _s.TerritoryRadius + _s.HitRadius;

    /// <summary>Advances by <paramref name="dt"/> seconds; <paramref name="player"/> is where the player stands.</summary>
    public Step Update(float dt, Vector2 player, Disturbance d, float hour, bool canHit)
    {
        StateTime += dt;
        if (SinceAlarm >= 0) SinceAlarm += dt;
        if (State == GrasshopperState.Dead) return new Step(Position, 0, false);
        bool hit = false;
        switch (State)
        {
            case GrasshopperState.Rest:
                if (Engage(player, d, hour)) { Enter(GrasshopperState.Fold); Target = Aim(_s, Home, Position, player); Face(Target); }
                break;
            case GrasshopperState.Fold:
                if (StateTime < _s.FoldSeconds * _s.TrackFraction) { Target = Aim(_s, Home, Position, player); Face(Target); } // the head follows; then the spot is fixed
                if (StateTime >= _s.FoldSeconds)
                {
                    Vector2 dir = Target - Position;
                    dir = dir.LengthSquared() > 0.01f ? dir.Normalized() : Facing;
                    _from = Position; _to = Target + dir * _s.Overshoot;
                    Facing = dir; Jumps++;
                    Enter(GrasshopperState.Jump);
                }
                break;
            case GrasshopperState.Jump:
            {
                float k = Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.JumpSeconds), 0, 1);
                Position = _from.Lerp(_to, k);
                Height = 4 * _s.JumpHeight * k * (1 - k);
                if (k >= 1)
                {
                    Position = _to; Height = 0;
                    if (canHit && player.DistanceTo(_to) <= _s.HitRadius) { hit = true; Hits++; Enter(GrasshopperState.Settle); }
                    else { Misses++; Enter(GrasshopperState.Stagger); }
                }
                break;
            }
            case GrasshopperState.Settle:
                if (StateTime >= _s.SettleSeconds) Next(player, d, hour);
                break;
            case GrasshopperState.Stagger:
                if (StateTime >= _s.StaggerSeconds) Next(player, d, hour);
                break;
            case GrasshopperState.Return:
            {
                if (Engage(player, d, hour)) { Enter(GrasshopperState.Fold); Target = Aim(_s, Home, Position, player); Face(Target); break; }
                float k = Mathf.Clamp(StateTime / Mathf.Max(0.01f, _s.HopSeconds), 0, 1);
                Position = _from.Lerp(_to, k);
                Height = 4 * (_s.JumpHeight * 0.3f) * k * (1 - k);
                if (k >= 1)
                {
                    Position = _to; Height = 0;
                    if (Position.DistanceTo(Home) < 0.5f) Enter(GrasshopperState.Rest);
                    else Hop();
                }
                break;
            }
        }
        return new Step(Position, Height, hit);
    }

    // after a landing: at it again while the player stays in its ground and in sight; otherwise back to the tuft
    private void Next(Vector2 player, Disturbance d, float hour)
    {
        if (Engage(player, d, hour)) { Enter(GrasshopperState.Fold); Target = Aim(_s, Home, Position, player); Face(Target); }
        else if (Position.DistanceTo(Home) > 0.5f) Hop();
        else Enter(GrasshopperState.Rest);
    }

    private void Hop()
    {
        Vector2 back = Home - Position;
        _from = Position;
        _to = back.Length() <= _s.HopDistance ? Home : Position + back.Normalized() * _s.HopDistance;
        Face(_to);
        Enter(GrasshopperState.Return);
    }

    private void Face(Vector2 at) { Vector2 v = at - Position; if (v.LengthSquared() > 0.01f) Facing = v.Normalized(); }

    /// <summary>True while a blade can reach it (not dead, not high in the air).</summary>
    public bool CanBeHit => State != GrasshopperState.Dead && Height < 6;

    /// <summary>A hit: it loses health; true when it died. A grasshopper at rest that is hit turns on its attacker.</summary>
    public HitResult TakeHit(float damage, Vector2 from)
    {
        if (!CanBeHit) return HitResult.None;
        Health -= damage;
        if (Health <= 0.001f) { Enter(GrasshopperState.Dead); return HitResult.Killed; }
        if (State is GrasshopperState.Rest or GrasshopperState.Return) { Enter(GrasshopperState.Fold); Target = Aim(_s, Home, Position, from); Face(Target); }
        return HitResult.Damaged;
    }

    /// <summary>The Louva-a-Deus Jade instead of a grasshopper: the unit of the draw is the individual (its tuft's id) with the seed.</summary>
    public static bool IsRare(GrasshopperSettings s, int seed, string id) => FaunaRoll.Roll01(seed, id, 2) < s.RareChance;
}
