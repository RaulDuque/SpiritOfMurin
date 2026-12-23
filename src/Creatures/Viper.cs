using System;
using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// The hot stone by the creek where a Víbora da Grama lives (T08b): it draws the stone and the grass tufts around it (still,
/// or stirring when the viper feels you) and keeps its viper (alive, or its carcass) so leaving the block and coming back
/// rebuilds it the same. The viper's id is the stone's (<c>viper@x,y</c>): the unit of the Víbora Jade's draw.
/// The drawing is <c>src/Elements/Fauna/ViboraArt.cs</c>; the numbers <c>assets/data/plains/plains_vibora.json</c>.
/// </summary>
public partial class ViperNest : Node2D
{
    /// <summary>The stone's place id (the generator's feature id, <c>viperstone@x,y</c>).</summary>
    public string PlaceId { get; set; } = "";
    /// <summary>The world (seed, state, levels, hour).</summary>
    public PlainsWorld World { get; set; } = null!;
    /// <summary>Who it strikes (the player).</summary>
    public Player? Target { get; set; }
    /// <summary>The viper, while alive.</summary>
    public Viper? Viper { get; private set; }

    private readonly List<Node> _owned = new();
    private float _t;

    /// <summary>The viper's id: the stone's place (<c>viper@x,y</c>).</summary>
    public string ViperId => PlaceId.Replace("viperstone@", "viper@");

    /// <summary>A carcass of its viper: it goes with the stone when the block unloads.</summary>
    public void Own(Node n) => _owned.Add(n);

    /// <inheritdoc />
    public override void _Ready()
    {
        ZIndex = -3; // the stone lies on the ground, under the viper and the player
        var s = ViperSettings.Current;
        string id = ViperId;
        bool rare = ViperBrain.IsRare(s, World.Gen.Seed, id);
        if (World.State.CarcassAt(id) is { } dead)
        {
            var parts = PlainsWorld.PartsOf("viper").FindAll(p => !World.State.IsPartTaken(id, p));
            if (parts.Count > 0) { var c = new Carcass { CreatureId = id, Kind = "viper", Rare = rare, Parts = parts, Position = dead, Name = Safe(id) + "_carcass" }; Own(c); World.Objects.CallDeferred(Node.MethodName.AddChild, c); }
            return;
        }
        Viper = new Viper { CreatureId = id, Nest = this, Rare = rare, Level = World.LevelOf("viper", id), Target = Target, Position = GlobalPosition + new Vector2(2, -2), Name = Safe(id) };
        Viper.Died += World.Fell;
        Own(Viper);
        World.Announce(Viper);
        World.Objects.CallDeferred(Node.MethodName.AddChild, Viper);
    }

    private static string Safe(string id) => id.Replace('@', '_').Replace(',', '_');

    /// <inheritdoc />
    public override void _ExitTree()
    {
        foreach (var n in _owned) if (IsInstanceValid(n) && !n.IsQueuedForDeletion()) n.QueueFree();
        _owned.Clear();
    }

    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; this.RedrawIfOnScreen(); }

    /// <summary>True while the grass around the stone stirs (the viper felt you, or is coiled).</summary>
    public bool Stirring => Viper != null && IsInstanceValid(Viper) && Viper.Brain?.State is ViperState.Stir or ViperState.Coiled; // null until the viper is in the tree

    /// <inheritdoc />
    public override void _Draw()
    {
        float hour = World.Hour?.Invoke() ?? -1;
        ViboraArt.PedraQuente(this, _t, ViperBrain.IsDay(ViperSettings.Current, hour) && hour >= 9 && hour < 16);
        DrawSetTransform(new Vector2(4, 6));
        ViboraArt.Capim(this, _t, Stirring);
        DrawSetTransform(Vector2.Zero);
    }
}

/// <summary>
/// The Víbora da Grama (T08b): basks on its stone, the grass stirs when it feels you, it coils in S (the tell), strikes along
/// a short line and slithers back to the stone (the opening). Behaviour in <see cref="ViperBrain"/>; the bite (and the
/// venom) lands only when the strike's line reaches the player.
/// </summary>
public partial class Viper : Node2D, IHittable
{
    /// <summary>Its stone.</summary>
    public ViperNest? Nest { get; set; }
    /// <summary>True for the Víbora Jade.</summary>
    public bool Rare { get; set; }
    /// <summary>The player it strikes.</summary>
    public Player? Target { get; set; }
    /// <summary>The behaviour.</summary>
    public ViperBrain Brain { get; private set; } = null!;
    /// <summary>Raised when the strike bites the player (the damage landed): the game adds the venom.</summary>
    public event Action<Viper>? Bit;

    private float _t, _flash;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => ViperSettings.Current.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain.State is not (ViperState.Dead or ViperState.Hidden);
    /// <inheritdoc />
    public string Kind => "viper";
    /// <inheritdoc />
    public int Level { get; set; } = 2;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Brain.Health) - 0.001f);
    /// <inheritdoc />
    public int HealthMax => ViperSettings.Current.Health;
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Brain.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    /// <inheritdoc />
    public override void _Ready()
    {
        Brain = new ViperBrain(ViperSettings.Current, GlobalPosition);
        uint pattern = IndividualAnatomy.Sample(CreatureId,11);
        _shape = (int)(pattern%5);
        _clock = (pattern>>8)%137*.1f;
        AddToGroup("creatures");
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        if (Brain.State == ViperState.Dead) return;
        float hour = Nest?.World.Hour?.Invoke() ?? -1;
        Vector2 player = Target?.GlobalPosition ?? new Vector2(1e6f, 1e6f);
        var d = Target?.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        bool canBite = Target != null && Target.Health > 0 && !Target.Invulnerable;
        var step = Brain.Update(dt, player, d, hour, canBite);
        if (Brain.State != ViperState.Hidden)
            _travel = (_travel + GlobalPosition.DistanceTo(step.Position)) % 32f;
        bool bask = Brain.State == ViperState.Basking;
        _settle = Mathf.MoveToward(_settle,bask ? 1 : 0,dt*(bask ? 1.55f : 4.5f));
        _coil = Brain.State switch
        {
            ViperState.Basking => Mathf.MoveToward(_coil,0,dt*1.55f),
            ViperState.Stir => Mathf.MoveToward(_coil,.54f,dt*3),
            ViperState.Coiled => 1,
            _ => 0
        };
        _clock += dt;
        GlobalPosition = step.Position;
        Visible = Brain.State != ViperState.Hidden;
        if (step.Bit && Target != null && Target.TakeDamage(ViperSettings.Current.BiteDamage, Brain.Position)) Bit?.Invoke(this);
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage)
    {
        var r = Brain.TakeHit(damage);
        if (r == HitResult.Killed) Died?.Invoke(this, GlobalPosition);
        else if (r == HitResult.Damaged) _flash = 0.25f;
        return r;
    }

    /// <summary>The drawing's pose now (also the Inspeção's and the board's).</summary>
    public ViboraPose Pose()
    {
        var pose = PoseOf(Brain.State, Brain.Facing, _t, Brain.StrikeOut, Rare, _flash);
        pose.Travel = _travel;
        pose.Settle = Brain.State is ViperState.Coiled or ViperState.Strike or ViperState.Dead ? 0 : _settle;
        pose.QuietClock = _clock;
        pose.RestShape = _shape;
        if (Brain.State is ViperState.Basking or ViperState.Stir) pose.CoilBlend = _coil;
        return pose;
    }

    private float _travel, _clock, _coil, _settle = 1;
    private int _shape;

    /// <summary>The drawing's pose for a state.</summary>
    public static ViboraPose PoseOf(ViperState st, Vector2 facing, float t, float strikeOut, bool rare, float flash = 0) => new()
    {
        Fase = st switch { ViperState.Stir => ViboraFase.Alerta, ViperState.Coiled => ViboraFase.Enrolada, ViperState.Strike => ViboraFase.Bote, ViperState.Return => ViboraFase.Voltando, ViperState.Dead => ViboraFase.Morta, _ => ViboraFase.Aquecendo },
        Lado = facing.X < 0 ? -1 : 1, T = t, Bote = strikeOut, Jade = rare, Flash = flash, Curva = ViperSettings.Current.Curve.ToCurva(),
    };

    /// <inheritdoc />
    public override void _Draw()
    {
        if (SpiritOfMurin.Game.Assist.Areas) DrawAssist();
        var pose = Pose();
        // the strike reads along its real line: drawn turned a quarter when it goes mostly up or down (pixel-exact rotation)
        if (Brain.State == ViperState.Strike && Mathf.Abs(Brain.Facing.Y) > Mathf.Abs(Brain.Facing.X))
        {
            pose.Lado = 1;
            DrawSetTransform(Vector2.Zero, Brain.Facing.Y > 0 ? Mathf.Pi / 2 : -Mathf.Pi / 2);
            ViboraArt.Draw(this, pose);
            DrawSetTransform(Vector2.Zero);
            return;
        }
        ViboraArt.Draw(this, pose);
    }

    // the assist mode: the strike's line from the brain's own numbers — dashed while the head follows, solid once fixed, the
    // live strike filled, the way back an open ring (hit it now)
    private void DrawAssist()
    {
        var s = ViperSettings.Current;
        float len = s.Curve.Alcance + s.StrikeLunge;
        var st = Brain.State;
        if (st is ViperState.Coiled or ViperState.Strike)
        {
            var pts = SpiritOfMurin.Game.Assist.Corridor(Vector2.Zero, Brain.Facing, len, s.BiteRadius);
            var c = new Color(SpiritOfMurin.Game.Assist.ThreatC, st == ViperState.Strike ? 0.45f : 0.2f);
            DrawColoredPolygon(pts, c);
            for (int i = 0; i < 4; i++)
                if (Brain.LineLocked) DrawLine(pts[i], pts[(i + 1) % 4], SpiritOfMurin.Game.Assist.ThreatC, 1);
                else SpiritOfMurin.Game.Assist.Line(this, pts[i], pts[(i + 1) % 4], new Color(SpiritOfMurin.Game.Assist.ThreatC, 0.9f), 1, 4);
        }
        else if (st == ViperState.Return)
            SpiritOfMurin.Game.Assist.Arc(this, Vector2.Zero, 0, Mathf.Pi, 12 + 3 * Mathf.Sin(Brain.StateTime * 8), new Color(SpiritOfMurin.Game.Assist.OpenC, 0.9f), 2, 4);
    }
}
