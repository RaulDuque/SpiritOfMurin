using System;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>A creature whose defence depends on where the hit comes from (the boar's hide, the turtle's shell).</summary>
public interface IDirectionalHit
{
    /// <summary>A hit from <paramref name="from"/> (world).</summary>
    HitResult ReceiveHitFrom(float damage, Vector2 from);
}

/// <summary>
/// The Tartaruga de Riacho (T08b): walks slowly on the wet bank of the creek, withdraws into its shell when threatened
/// (a hit from the front then glances off), waits, peeks and walks again. The rare Musgo-Antigo carries a spirit herb that
/// can be picked alive with a calm approach. Behaviour in <see cref="TurtleBrain"/>; drawing in
/// <c>src/Elements/Fauna/TartarugaArt.cs</c>; numbers in <c>assets/data/plains/plains_tartaruga.json</c>.
/// </summary>
public partial class Turtle : Node2D, IHittable, IDirectionalHit
{
    /// <summary>The player it fears.</summary>
    public Player? Target { get; set; }
    /// <summary>The world (hour, ground).</summary>
    public PlainsWorld? World { get; set; }
    /// <summary>Its place on the bank.</summary>
    public Vector2 HomeAt { get; set; }
    /// <summary>Seed for its walk.</summary>
    public int Variation { get; set; }
    /// <summary>True for the Musgo-Antigo.</summary>
    public bool Rare { get; set; }
    /// <summary>True once its herb was picked (alive or from the carcass).</summary>
    public bool HerbPicked { get; set; }
    /// <summary>The behaviour.</summary>
    public TurtleBrain Brain { get; private set; } = null!;
    /// <summary>Raised when the closed shell took a hit from the front.</summary>
    public event Action<Turtle>? Deflected;

    private float _t, _flash, _spark;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => TurtleSettings.Current.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain.State is not (TurtleState.Dead or TurtleState.Hidden);
    /// <inheritdoc />
    public string Kind => "turtle";
    /// <inheritdoc />
    public int Level { get; set; } = 1;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Brain.Health) - 0.001f);
    /// <inheritdoc />
    public int HealthMax => TurtleSettings.Current.Health;
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Brain.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    /// <summary>True when its herb can be picked now (a Musgo-Antigo with the herb, out of its shell).</summary>
    public bool HerbReady => Rare && !HerbPicked && Brain.State is TurtleState.Walk or TurtleState.Peek;

    /// <inheritdoc />
    public override void _Ready()
    {
        Brain = new TurtleBrain(TurtleSettings.Current, HomeAt, Variation);
        GlobalPosition = HomeAt;
        AddToGroup("creatures");
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt); _spark = Mathf.Max(0, _spark - dt);
        if (Brain.State == TurtleState.Dead) return;
        float hour = World?.Hour?.Invoke() ?? -1;
        Vector2 player = Target?.GlobalPosition ?? new Vector2(1e6f, 1e6f);
        var d = Target?.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        Brain.Update(dt, player, d, hour, World == null ? null : Dry);
        GlobalPosition = Brain.Position;
        Visible = Brain.State != TurtleState.Hidden;
        this.RedrawIfOnScreen();
    }

    // the turtle stays on the bank: never into deep water
    private bool Dry(Vector2 p)
    {
        var t = World!.Gen.TileOfPixel(p);
        return World.Gen.TileAt(t.X, t.Y) != TileKind.Water;
    }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage) => ReceiveHitFrom(damage, GlobalPosition + Brain.Facing * 10); // no side given: from the front

    /// <inheritdoc />
    public HitResult ReceiveHitFrom(float damage, Vector2 from)
    {
        var r = Brain.TakeHit(damage, from);
        if (r == HitResult.Killed) Died?.Invoke(this, GlobalPosition);
        else if (r == HitResult.Damaged) _flash = 0.25f;
        else if (r == HitResult.Deflected) { _spark = 0.3f; Deflected?.Invoke(this); }
        return r;
    }

    /// <summary>The drawing's pose now.</summary>
    public TartarugaPose Pose() => PoseOf(Brain.State, Brain.Facing, _t, Brain.Neck, Brain.Moving, Rare, HerbPicked, _flash, _spark / 0.3f);

    /// <summary>The drawing's pose for a state.</summary>
    public static TartarugaPose PoseOf(TurtleState st, Vector2 facing, float t, float neck, bool moving, bool rare, bool picked, float flash = 0, float spark = 0) => new()
    {
        Fase = st switch { TurtleState.Withdrawn => TartarugaFase.Recolhida, TurtleState.Peek => TartarugaFase.Espiando, TurtleState.Dead => TartarugaFase.Morta, _ => moving ? TartarugaFase.Andando : TartarugaFase.Parada },
        Lado = facing.X < 0 ? -1 : 1, T = t, Pescoco = neck, MusgoAntigo = rare, ErvaColhida = picked, Flash = flash, Faisca = spark,
        Casco = TurtleSettings.Current.Shell.ToCasco(),
    };

    /// <inheritdoc />
    public override void _Draw()
    {
        if (SpiritOfMurin.Game.Assist.Areas)
        {
            // the assist mode: the closed front (shield arc) while withdrawn, an open ring while the neck is out
            float a = Brain.Facing.Angle(), half = Mathf.DegToRad(TurtleSettings.Current.FrontHalfAngle);
            if (Brain.ShellClosed) DrawArc(new Vector2(0, -4), 14, a - half, a + half, 12, new Color(SpiritOfMurin.Game.Assist.GuardC, 0.8f), 2);
            else if (Brain.State == TurtleState.Peek) SpiritOfMurin.Game.Assist.Arc(this, new Vector2(0, -4), 0, Mathf.Pi, 13, new Color(SpiritOfMurin.Game.Assist.OpenC, 0.9f), 2, 4);
        }
        TartarugaArt.Draw(this, Pose());
    }
}
