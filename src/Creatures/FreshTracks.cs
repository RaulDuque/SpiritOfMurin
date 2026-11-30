using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// Where an animal leaves its next print (T07, pure): every <c>spacing</c> pixels along the path it actually walked,
/// pointing the way it was going at that moment (its movement over the last few updates, not the chord since the last
/// print) — so the prints follow the turns. Teleports (a jump larger than
/// <see cref="JumpPx"/>, e.g. a chunk reload) restart the trail without a print.
/// </summary>
public sealed class TrackStepper
{
    /// <summary>A jump this big restarts the trail (px).</summary>
    public const float JumpPx = 120;
    private Vector2? _last;
    private readonly Queue<Vector2> _recent = new();
    /// <summary>How many updates back the direction is read from.</summary>
    public const int RecentSteps = 6;
    /// <summary>Pixels between prints.</summary>
    public float Spacing { get; }
    /// <summary>Prints left so far (the next print's index).</summary>
    public int Count { get; private set; }

    /// <summary>A stepper for prints <paramref name="spacing"/> pixels apart.</summary>
    public TrackStepper(float spacing) => Spacing = Mathf.Max(2, spacing);

    /// <summary>The animal is at <paramref name="pos"/>: returns the print to leave (place and direction), or null.</summary>
    public (Vector2 At, Vector2 Dir)? Step(Vector2 pos)
    {
        if (_last is not { } l || l.DistanceTo(pos) > JumpPx || (_recent.Count > 0 && _recent.Last().DistanceTo(pos) > JumpPx))
        { _last = pos; _recent.Clear(); _recent.Enqueue(pos); return null; }
        _recent.Enqueue(pos);
        while (_recent.Count > RecentSteps + 1) _recent.Dequeue();
        float d = l.DistanceTo(pos);
        if (d < Spacing) return null;
        Vector2 way = pos - _recent.Peek();
        Vector2 dir = way.LengthSquared() > 1 ? way.Normalized() : (pos - l) / d;
        _last = pos; Count++;
        return (pos, dir);
    }
}

/// <summary>
/// Leaves fresh prints behind the moving animals (T07): rabbits and boars, while visible, on the real path; each print
/// lasts <c>track_seconds</c> and fades; the oldest go first above <c>track_max</c>. The trails generated with the world
/// (the clearing's) are left untouched. Values in <c>assets/data/plains/plains_fauna.json</c>.
/// </summary>
public partial class FreshTracks : Node
{
    /// <summary>Where the prints go (the world's objects).</summary>
    public Node2D Parent { get; set; } = null!;
    /// <summary>The settings (tests inject their own).</summary>
    public FaunaSettings Settings { get; set; } = FaunaSettings.Current;
    private readonly Dictionary<string, TrackStepper> _steppers = new();
    private readonly Queue<TrackPrint> _prints = new();

    /// <summary>The fresh prints alive (oldest first).</summary>
    public IEnumerable<TrackPrint> Prints => _prints.Where(p => IsInstanceValid(p) && !p.IsQueuedForDeletion());

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        // T09: the rain washes the old prints in the mud faster
        if (FaunaWeather.TrackFade > 1.001f && FaunaWeather.Muddy is { } muddy)
            foreach (var old in _prints)
                if (IsInstanceValid(old) && muddy(old.GlobalPosition)) old.Age += (float)delta * (FaunaWeather.TrackFade - 1);
        foreach (var n in GetTree().GetNodesInGroup("creatures"))
        {
            if (n is not (Rabbit or Boar or Fox or Deer or Wolf) || n is not IHittable h || !h.CanBeHit) continue;
            if (n is Rabbit r && !r.Brain.Visible) continue;
            var body = (Node2D)n;
            bool hoof = n is Boar;
            if (!_steppers.TryGetValue(h.CreatureId, out var st))
                _steppers[h.CreatureId] = st = new TrackStepper(n is Wolf wf ? (wf.Alpha ? WolfSettings.Current.AlphaTrackSpacing : WolfSettings.Current.TrackSpacing) : n is Deer dd ? (dd.Role == DeerRole.Fawn ? DeerSettings.Current.FawnTrackSpacing : DeerSettings.Current.TrackSpacing)
                    : hoof ? Settings.TrackSpacingBoar : n is Fox ? Settings.TrackSpacingFox : Settings.TrackSpacingRabbit);
            if (n is Deer { Holding: true } holder) { HoldPrint(holder, st); continue; } // T08e: a stag at its post presses deep prints where it stands and turns
            if (st.Step(body.GlobalPosition) is not { } step) continue;
            var p = Leave(h.CreatureId, st.Count, step.At, step.Dir);
            if (n is Deer dr) { p.Small = dr.Role == DeerRole.Fawn; }
            if (n is Wolf wo) { p.Big = wo.Alpha; p.Ring = wo.Circling; } // T08f
        }
    }

    // T08e: the stag holding its post: when it turns to face the player, a deep pair where it stands, pointing the new way
    private readonly Dictionary<string, Vector2> _holdDir = new();
    private int _holdN;
    private void HoldPrint(Deer d, TrackStepper st)
    {
        Vector2 face = d.Member.Facing;
        st.Step(d.GlobalPosition); // the trail goes on from here when it moves again
        if (_holdDir.TryGetValue(d.CreatureId, out var last) && last.Dot(face) > 0.8f) return;
        _holdDir[d.CreatureId] = face;
        var p = Leave(d.CreatureId, 100000 + ++_holdN, d.GlobalPosition, face);
        p.Deep = true;
    }

    private TrackPrint Leave(string creature, int index, Vector2 at, Vector2 dir)
    {
        while (_prints.Count > 0 && (!IsInstanceValid(_prints.Peek()) || _prints.Count >= Settings.TrackMax))
        {
            var old = _prints.Dequeue();
            if (IsInstanceValid(old)) old.QueueFree();
        }
        var p = new TrackPrint
        {
            FeatureId = $"fresh@{creature}#{index}", TrailId = "fresh@" + creature, CreatureId = creature, Index = index,
            Dir = dir, Position = Parent.ToLocal(at), ZIndex = -5, Fresh = true, Life = Settings.TrackSeconds,
            Name = new string($"fresh_{creature}_{index}".Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray()),
        };
        if (FaunaWeather.DeepTracks && FaunaWeather.Muddy?.Invoke(at) == true) p.Deep = true; // T09: heavy rain, soft mud: deeper prints
        Parent.AddChild(p); _prints.Enqueue(p);
        return p;
    }
}
