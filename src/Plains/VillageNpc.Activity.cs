using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

/// <summary>Animation state shared by the village schedule and the people drawings.</summary>
public partial class VillageNpc
{
    private Vector2 _facingBeforeTalk = Vector2.Down;
    private bool _returningHome;

    /// <summary>The current activity, selected by the village's hourly routine.</summary>
    public GenteAtividade Activity { get; private set; } = GenteAtividade.Idle;
    /// <summary>Time spent in the current activity, in seconds.</summary>
    public float ActivityTime { get; private set; }
    /// <summary>Facing in the NPC drawing's local coordinates.</summary>
    public Vector2 Facing => Mirrored ? new Vector2(-_dailyFacing.X, _dailyFacing.Y) : _dailyFacing;
    /// <summary>Current walking phase, zero while standing.</summary>
    public float Stride => _dailyStride;
    /// <summary>True when the NPC is at the first waypoint of its daily route.</summary>
    public bool IsAtRouteStart => DailyRoute.Length < 2
        || GlobalPosition.DistanceSquaredTo(DailyRoute[0]) <= 4f;
    /// <summary>True while returning along the route to its first waypoint.</summary>
    public bool IsReturningHome => _returningHome;

    /// <summary>Applies an activity and advances its animation clock.</summary>
    public void UpdateActivity(GenteAtividade activity, float delta, Vector2? faceToward = null)
    {
        GenteAtividade previous = Activity;
        bool enteringTalk = activity == GenteAtividade.Talk && previous != GenteAtividade.Talk;
        bool leavingTalk = previous == GenteAtividade.Talk && activity != GenteAtividade.Talk;
        if (enteringTalk) _facingBeforeTalk = _dailyFacing;

        if (Activity != activity)
        {
            Activity = activity;
            ActivityTime = 0;
            if (activity == GenteAtividade.Patrol && !_returningHome)
                ResumePatrolFromNearestWaypoint();
        }
        else
            ActivityTime += delta;

        if (faceToward is { } direction && direction.LengthSquared() > 0.01f)
            _dailyFacing = direction.Normalized();
        else if (leavingTalk)
            _dailyFacing = activity == GenteAtividade.Patrol
                ? FacingTowardRouteTarget() : _facingBeforeTalk;
        if (activity != GenteAtividade.Patrol)
            _dailyStride = 0;
    }

    /// <summary>Starts/ends the return leg without teleporting the NPC off its route.</summary>
    public void SetReturningHome(bool returning)
    {
        if (_returningHome == returning) return;
        _returningHome = returning;
        if (!returning || DailyRoute.Length < 2) return;

        if (_dailyDirection >= 0)
        {
            var (a, b) = CurrentRouteLeg();
            _dailyStop = GlobalPosition.DistanceSquaredTo(DailyRoute[a])
                <= GlobalPosition.DistanceSquaredTo(DailyRoute[b]) ? a : b;
            _dailyDirection = -1;
        }
        _dailyPause = 0;
    }

    private void ResumePatrolFromNearestWaypoint()
    {
        if (DailyRoute.Length < 2) return;
        var (a, b) = CurrentRouteLeg();
        _dailyStop = GlobalPosition.DistanceSquaredTo(DailyRoute[a])
            <= GlobalPosition.DistanceSquaredTo(DailyRoute[b]) ? a : b;
        if (_dailyStop == 0) _dailyDirection = 1;
        else if (_dailyStop == DailyRoute.Length - 1) _dailyDirection = -1;
        _dailyPause = 0;
    }

    private (int A, int B) CurrentRouteLeg()
    {
        int last = DailyRoute.Length - 1;
        int stop = Mathf.Clamp(_dailyStop, 0, last);
        if (_dailyDirection >= 0)
            return stop == 0 ? (0, 1) : (stop - 1, stop);
        return stop == last ? (last - 1, last) : (stop, stop + 1);
    }

    private Vector2 FacingTowardRouteTarget()
    {
        if (DailyRoute.Length < 2) return _facingBeforeTalk;
        int target = Mathf.Clamp(_dailyStop, 0, DailyRoute.Length - 1);
        Vector2 direction = DailyRoute[target] - GlobalPosition;
        if (direction.LengthSquared() <= 0.01f)
        {
            int next = target + _dailyDirection;
            if (next >= 0 && next < DailyRoute.Length)
                direction = DailyRoute[next] - GlobalPosition;
        }
        return direction.LengthSquared() > 0.01f ? direction.Normalized() : _facingBeforeTalk;
    }
}
