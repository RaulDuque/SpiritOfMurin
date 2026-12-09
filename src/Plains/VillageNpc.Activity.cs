using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

/// <summary>Animation state shared by the village schedule and the people drawings.</summary>
public partial class VillageNpc
{
    /// <summary>The current activity, selected by the village's hourly routine.</summary>
    public GenteAtividade Activity { get; private set; } = GenteAtividade.Idle;
    /// <summary>Time spent in the current activity, in seconds.</summary>
    public float ActivityTime { get; private set; }
    /// <summary>Facing in the NPC drawing's local coordinates.</summary>
    public Vector2 Facing => Mirrored ? new Vector2(-_dailyFacing.X, _dailyFacing.Y) : _dailyFacing;
    /// <summary>Current walking phase, zero while standing.</summary>
    public float Stride => _dailyStride;

    /// <summary>Applies an activity and advances its animation clock.</summary>
    public void UpdateActivity(GenteAtividade activity, float delta, Vector2? faceToward = null)
    {
        if (Activity != activity)
        {
            Activity = activity;
            ActivityTime = 0;
            if (activity == GenteAtividade.Patrol)
            {
                _dailyStop = 1;
                _dailyDirection = 1;
                _dailyPause = 0;
            }
        }
        else
            ActivityTime += delta;

        if (faceToward is { } direction && direction.LengthSquared() > 0.01f)
            _dailyFacing = direction.Normalized();
        if (activity != GenteAtividade.Patrol)
            _dailyStride = 0;
    }
}
