using System;
using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// The tuft of tall grass a Gafanhoto-Lâmina defends (T08c): it draws the tuft (stirring when its insect leaves or lands
/// back) and keeps its insect — a grasshopper or, 5% of the time, a Louva-a-Deus Jade — alive, or its carcass, so leaving
/// the block and coming back rebuilds it the same. The insect's id is the tuft's (<c>grasshopper@x,y</c>): the unit of
/// the rare's draw. The drawings are <c>src/Elements/Fauna/GafanhotoArt.cs</c> and <c>LouvaDeusArt.cs</c>; the numbers
/// <c>assets/data/plains/plains_gafanhoto.json</c>.
/// </summary>
public partial class GrasshopperTuft : Node2D
{
    /// <summary>The tuft's place id (the generator's feature id, <c>grasshopper@x,y</c>).</summary>
    public string PlaceId { get; set; } = "";
    /// <summary>The world (seed, state, levels, hour).</summary>
    public PlainsWorld World { get; set; } = null!;
    /// <summary>Who it attacks (the player).</summary>
    public Player? Target { get; set; }
    /// <summary>The grasshopper, while alive (null for a mantis or a carcass).</summary>
    public Grasshopper? Hopper { get; private set; }
    /// <summary>The mantis, while alive (the rare).</summary>
    public Mantis? Mantis { get; private set; }
    /// <summary>True when its insect is the Louva-a-Deus Jade.</summary>
    public bool Rare { get; private set; }

    private readonly List<Node> _owned = new();
    private float _t, _stir;

    /// <summary>The insect's id: the tuft's place.</summary>
    public string InsectId => PlaceId;

    /// <summary>The insect's kind: <c>grasshopper</c>, or <c>mantis</c> for the rare.</summary>
    public string InsectKind => Rare ? "mantis" : "grasshopper";

    /// <summary>A carcass of its insect: it goes with the tuft when the block unloads.</summary>
    public void Own(Node n) => _owned.Add(n);

    /// <inheritdoc />
    public override void _Ready()
    {
        ZIndex = -2; // the tuft stands on the ground, under the insect and the player
        var s = GrasshopperSettings.Current;
        string id = InsectId;
        Rare = GrasshopperBrain.IsRare(s, World.Gen.Seed, id);
        if (World.State.CarcassAt(id) is { } dead)
        {
            var parts = PlainsWorld.PartsOf(InsectKind).FindAll(p => !World.State.IsPartTaken(id, p));
            if (parts.Count > 0) { var c = new Carcass { CreatureId = id, Kind = InsectKind, Rare = Rare, Parts = parts, Position = dead, Name = Safe(id) + "_carcass" }; Own(c); World.Objects.CallDeferred(Node.MethodName.AddChild, c); }
            return;
        }
        Node2D n;
        if (Rare)
        {
            Mantis = new Mantis { CreatureId = id, Tuft = this, Level = World.LevelOf("mantis", id), Target = Target, Position = GlobalPosition + new Vector2(0, 2), Name = Safe(id) };
            Mantis.Died += World.Fell;
            n = Mantis;
        }
        else
        {
            Hopper = new Grasshopper { CreatureId = id, Tuft = this, Level = World.LevelOf("grasshopper", id), Target = Target, Position = GlobalPosition + new Vector2(0, 2), Name = Safe(id) };
            Hopper.Died += World.Fell;
            n = Hopper;
        }
        Own(n);
        World.Announce(n);
        World.Objects.CallDeferred(Node.MethodName.AddChild, n);
    }

    private static string Safe(string id) => id.Replace('@', '_').Replace(',', '_');

    /// <inheritdoc />
    public override void _ExitTree()
    {
        foreach (var n in _owned) if (IsInstanceValid(n) && !n.IsQueuedForDeletion()) n.QueueFree();
        _owned.Clear();
    }

    /// <summary>Makes the tuft sway for a moment (the grasshopper left it or landed back).</summary>
    public void Stir() => _stir = 0.5f;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _t += dt; _stir = Mathf.Max(0, _stir - dt);
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float bend = _stir > 0 ? Mathf.Round(2.5f * Mathf.Sin(_t * 22f) * _stir * 2) : Mathf.Round(Mathf.Sin(_t * 1.3f) * 0.6f);
        GafanhotoArt.Touceira(this, bend, false);
    }
}

/// <summary>
/// The Gafanhoto-Lâmina (T08c): rests in its tuft, folds its legs when you come (the tell), fixes the spot and jumps; the
/// landing hits once, or it lands tipped over past you (the opening); it hops back to the tuft when you leave its ground.
/// Behaviour in <see cref="GrasshopperBrain"/>. In the air it cannot be cut.
/// </summary>
public partial class Grasshopper : Node2D, IHittable, IDirectionalHit
{
    /// <summary>Its tuft.</summary>
    public GrasshopperTuft? Tuft { get; set; }
    /// <summary>The player it jumps at.</summary>
    public Player? Target { get; set; }
    /// <summary>The behaviour.</summary>
    public GrasshopperBrain Brain { get; private set; } = null!;
    /// <summary>Raised when a landing hits the player (the damage landed).</summary>
    public event Action<Grasshopper>? Landed;

    private float _t, _flash;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => GrasshopperSettings.Current.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain.CanBeHit;
    /// <inheritdoc />
    public string Kind => "grasshopper";
    /// <inheritdoc />
    public int Level { get; set; } = 2;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Brain.Health) - 0.001f);
    /// <inheritdoc />
    public int HealthMax => GrasshopperSettings.Current.Health;
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Brain.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    /// <inheritdoc />
    public override void _Ready()
    {
        Brain = new GrasshopperBrain(GrasshopperSettings.Current, GlobalPosition);
        AddToGroup("creatures");
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        if (Brain.State == GrasshopperState.Dead) return;
        float hour = Tuft?.World.Hour?.Invoke() ?? -1;
        Vector2 player = Target?.GlobalPosition ?? new Vector2(1e6f, 1e6f);
        var d = Target?.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        bool canHit = Target != null && Target.Health > 0;
        var before = Brain.State;
        var step = Brain.Update(dt, player, d, hour, canHit);
        GlobalPosition = step.Position;
        if (before != Brain.State && (before == GrasshopperState.Fold || Brain.State == GrasshopperState.Rest)) Tuft?.Stir(); // it leaves or lands back in its tuft
        if (step.Hit && Target != null && Target.TakeDamage(GrasshopperSettings.Current.Damage, Brain.LandAt - Brain.Facing * 4)) Landed?.Invoke(this);
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage) => ReceiveHitFrom(damage, GlobalPosition + Brain.Facing * 10);

    /// <inheritdoc />
    public HitResult ReceiveHitFrom(float damage, Vector2 from)
    {
        var r = Brain.TakeHit(damage, from);
        if (r == HitResult.Killed) Died?.Invoke(this, GlobalPosition);
        else if (r == HitResult.Damaged) _flash = 0.25f;
        return r;
    }

    /// <summary>The drawing's pose now (also the Inspeção's and the board's).</summary>
    public GafanhotoPose Pose() => PoseOf(Brain.State, Brain.Facing, _t, Brain.Fold, Brain.SpotFixed, Brain.Height, _flash);

    /// <summary>The drawing's pose for a state.</summary>
    public static GafanhotoPose PoseOf(GrasshopperState st, Vector2 facing, float t, float fold, bool fixedSpot, float height, float flash = 0) => new()
    {
        Fase = st switch
        {
            GrasshopperState.Fold => GafanhotoFase.Preparando, GrasshopperState.Jump => GafanhotoFase.Saltando, GrasshopperState.Settle => GafanhotoFase.Pousando,
            GrasshopperState.Stagger => GafanhotoFase.Desequilibrado, GrasshopperState.Return => height > 0.5f ? GafanhotoFase.Saltando : GafanhotoFase.Voltando,
            GrasshopperState.Dead => GafanhotoFase.Morto, _ => GafanhotoFase.Repouso,
        },
        Lado = facing.X < 0 ? -1 : 1, T = t, Dobra = fold, Fixo = fixedSpot, Altura = height, Flash = flash, Forma = GrasshopperSettings.Current.Shape.ToForma(),
    };

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Assist.Areas) DrawAssist();
        GafanhotoArt.Draw(this, Pose());
        // in its tuft, two blades of grass stand in front of it
        if (Brain.State is GrasshopperState.Rest or GrasshopperState.Fold && Tuft != null && GlobalPosition.DistanceTo(Tuft.GlobalPosition) < 6)
        {
            DrawSetTransform(Tuft.GlobalPosition - GlobalPosition);
            GafanhotoArt.Touceira(this, 0, true);
            DrawSetTransform(Vector2.Zero);
        }
    }

    // the assist mode: the line of the jump — dashed while the head follows, solid with the landing ring once fixed; the
    // tipped-over grasshopper an open ring (hit it now)
    private void DrawAssist()
    {
        var s = GrasshopperSettings.Current;
        var st = Brain.State;
        if (st == GrasshopperState.Fold || st == GrasshopperState.Jump)
        {
            Vector2 land = (st == GrasshopperState.Jump ? Brain.LandAt : Brain.Target) - GlobalPosition;
            var c = new Color(Assist.ThreatC, 0.9f);
            if (Brain.SpotFixed) { DrawLine(Vector2.Zero, land, c, 1); DrawArc(land, s.HitRadius, 0, Mathf.Tau, 20, c, 1); }
            else Assist.Line(this, Vector2.Zero, land, c, 1, 4);
        }
        else if (st == GrasshopperState.Stagger)
            Assist.Arc(this, Vector2.Zero, 0, Mathf.Pi, 11 + 3 * Mathf.Sin(Brain.StateTime * 8), new Color(Assist.OpenC, 0.9f), 2, 4);
    }
}

/// <summary>
/// The Louva-a-Deus Jade (T08c, the grasshopper's rare): a high guard, two strikes with a pause between them, then a low
/// opening. A strike that reaches the player is parried when the parry's window is open and faces it
/// (<see cref="Player.TryParry"/>); otherwise it hurts. Behaviour in <see cref="MantisBrain"/>.
/// </summary>
public partial class Mantis : Node2D, IHittable
{
    /// <summary>Its tuft.</summary>
    public GrasshopperTuft? Tuft { get; set; }
    /// <summary>The player it strikes.</summary>
    public Player? Target { get; set; }
    /// <summary>The behaviour.</summary>
    public MantisBrain Brain { get; private set; } = null!;
    /// <summary>Raised when a strike hurt the player: the strike (1 or 2).</summary>
    public event Action<Mantis, int>? Struck;
    /// <summary>Raised when a strike was parried: the strike (1 or 2).</summary>
    public event Action<Mantis, int>? WasParried;

    private float _t, _flash;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => GrasshopperSettings.Current.Mantis.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain.State != MantisState.Dead;
    /// <inheritdoc />
    public string Kind => "mantis";
    /// <inheritdoc />
    public int Level { get; set; } = 3;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Brain.Health) - 0.001f);
    /// <inheritdoc />
    public int HealthMax => GrasshopperSettings.Current.Mantis.Health;
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Brain.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    /// <summary>True: the Louva-a-Deus Jade is the rare.</summary>
    public bool Rare => true;

    /// <inheritdoc />
    public override void _Ready()
    {
        Brain = new MantisBrain(GrasshopperSettings.Current.Mantis, GlobalPosition);
        AddToGroup("creatures");
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        if (Brain.State == MantisState.Dead) return;
        Vector2 player = Target?.GlobalPosition ?? new Vector2(1e6f, 1e6f);
        var d = Target?.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        bool canHit = Target != null && Target.Health > 0;
        var step = Brain.Update(dt, player, d, canHit);
        GlobalPosition = step.Position;
        if (step.Contact > 0 && Target != null)
        {
            if (Target.TryParry(Brain.Position)) { Brain.Parried(step.Contact); GlobalPosition = Brain.Position; WasParried?.Invoke(this, step.Contact); }
            else if (Target.TakeDamage(GrasshopperSettings.Current.Mantis.Damage, Brain.Position)) Struck?.Invoke(this, step.Contact);
        }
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
    public LouvaPose Pose() => PoseOf(Brain.State, Brain.Facing, _t, Brain.StrikeOut, _flash);

    /// <summary>The drawing's pose for a state.</summary>
    public static LouvaPose PoseOf(MantisState st, Vector2 facing, float t, float strikeOut, float flash = 0) => new()
    {
        Fase = st switch
        {
            MantisState.Strike1 => LouvaFase.Golpe1, MantisState.Pause => LouvaFase.Pausa, MantisState.Strike2 => LouvaFase.Golpe2,
            MantisState.Open => LouvaFase.Aberta, MantisState.Return => LouvaFase.Andando, MantisState.Dead => LouvaFase.Morto,
            MantisState.Windup => LouvaFase.Golpe1, _ => LouvaFase.Guarda,
        },
        Lado = facing.X < 0 ? -1 : 1, T = t, Golpe = st == MantisState.Windup ? 0 : strikeOut, Flash = flash, Forma = GrasshopperSettings.Current.MantisShape.ToForma(),
    };

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Assist.Areas) DrawAssist();
        LouvaDeusArt.Draw(this, Pose());
    }

    // the assist mode: each strike's line from the brain's numbers — faint while it winds up or pauses, filled while live;
    // the opening an open ring
    private void DrawAssist()
    {
        var s = GrasshopperSettings.Current.Mantis;
        var st = Brain.State;
        if (st is MantisState.Windup or MantisState.Strike1 or MantisState.Pause or MantisState.Strike2)
        {
            float reach = st is MantisState.Pause or MantisState.Strike2 ? s.Strike2Reach : s.Strike1Reach;
            var pts = Assist.Corridor(Vector2.Zero, Brain.Facing, reach, s.ContactRadius);
            DrawColoredPolygon(pts, new Color(Assist.ThreatC, Brain.Live ? 0.45f : 0.15f));
            for (int i = 0; i < 4; i++) Assist.Line(this, pts[i], pts[(i + 1) % 4], new Color(Assist.ThreatC, 0.9f), 1, Brain.Live ? 0 : 4);
        }
        else if (st == MantisState.Open)
            Assist.Arc(this, Vector2.Zero, 0, Mathf.Pi, 13 + 3 * Mathf.Sin(Brain.StateTime * 8), new Color(Assist.OpenC, 0.9f), 2, 4);
    }
}
