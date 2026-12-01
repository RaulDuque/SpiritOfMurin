using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T10 — one dig spot on the ground: the sign (before any digging), the hole in its state, and the loose find waiting in
/// it. A spot is one tile ("dig@tx,ty"); its state lives in <see cref="WorldState"/> (<see cref="DigRecord"/>), so the
/// node is only the picture and E's target: examine the sign, pick up the find. A vein the shovel uncovers is a
/// <see cref="WorldElement"/> standing in the hole (the pickaxe works it like any rock). Drawing: <see cref="EscavacaoArt"/>.
/// </summary>
public partial class DigSite : Node2D
{
    /// <summary>The spot's id ("dig@tx,ty").</summary>
    public string SpotId { get; set; } = "";
    /// <summary>The tile it belongs to.</summary>
    public Vector2I Tile { get; set; }
    /// <summary>The sign it shows while untouched (None for a spot dug where there was no sign).</summary>
    public DigSign Sign { get; set; }
    /// <summary>Seeded number for the side the drawing faces and the glints.</summary>
    public int Variation { get; set; }
    /// <summary>The world's memory (the spot's record).</summary>
    public WorldState State { get; set; } = null!;
    /// <summary>The colour of the vein below (the mineral sign's pebbles), or null.</summary>
    public Color? VeinColor { get; set; }
    /// <summary>The journey's clock (seconds) and a game day's length, for an emptied hole settling back; null = never settles.</summary>
    public System.Func<(float Now, float Day)>? Clock { get; set; }

    private float _time;

    /// <summary>The spot's record now (null while untouched).</summary>
    public DigRecord? Record => State.DigOf(SpotId);

    /// <summary>The state now.</summary>
    public DigStage Stage => Record?.Stage ?? DigStage.Intact;

    /// <summary>True when E examines it: an untouched sign.</summary>
    public bool CanExamine => Stage == DigStage.Intact && Sign != DigSign.None;

    /// <summary>True when E picks up something here: a loose find lying in the open hole.</summary>
    public bool HasLooseFind => Record is { Stage: DigStage.Revealed, Taken: false } r && !r.FindNow.IsVein && !r.FindNow.IsNothing;

    /// <summary>True when this spot is E's target now.</summary>
    public bool Interactable => CanExamine || HasLooseFind;

    /// <summary>True when the emptied hole has settled back into flat earth (the find stays taken).</summary>
    public bool Closed => Record is { } r && Clock != null && DigRules.Closed(DigSettings.Current, r.Stage, r.FindNow.IsVein, r.EmptiedAt, Clock().Now, Clock().Day);

    /// <inheritdoc />
    public override void _Ready() => AddToGroup("digsites");

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _time += (float)delta;
        if (Sign == DigSign.Mineral && Stage == DigStage.Intact || HasLooseFind) QueueRedraw(); // the glints
    }

    /// <summary>Draws again (after a strike or a pickup).</summary>
    public void Refresh() => QueueRedraw();

    /// <inheritdoc />
    public override void _Draw()
    {
        var r = Record;
        if (r == null || r.Stage == DigStage.Intact)
        {
            if (Sign != DigSign.None) EscavacaoArt.DrawSign(this, Sign == DigSign.Mineral, VeinColor, _time, Variation);
            return;
        }
        EscavacaoArt.DrawHole(this, r.Stage, Closed, Variation);
        if (HasLooseFind) EscavacaoArt.DrawLooseFind(this, r.FindNow.Item, _time);
    }
}
