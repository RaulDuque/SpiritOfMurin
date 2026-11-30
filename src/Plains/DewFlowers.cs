using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08e: a cluster of dew flowers in the Bosque do Orvalho (decor: no body, nothing to pick). The drops glint more in the
/// morning. Drawing: <c>src/Elements/Flora/OrvalhoArt.cs</c> → <c>Flores</c>.
/// </summary>
public partial class DewFlowers : Node2D
{
    /// <summary>Seeded variation (which flowers, where the drops are).</summary>
    public int Variation { get; set; }
    /// <summary>The hour (0-24) for the morning dew; null = always a little.</summary>
    public System.Func<float>? Hour { get; set; }

    private float _t, _redraw, _lean;

    /// <summary>How far the flowers lean now (radians of skew; checks).</summary>
    public float LeanNow => _lean;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _t += dt; _redraw += dt;
        // T09: the flowers lean the way a body or the Ki shot goes through them, and settle back (plains_ambient.json → vegetation)
        Vector2 lean = VegetationTouch.Lean(GlobalPosition, 0.8f);
        float target = Mathf.Clamp(lean.X / 12f, -0.45f, 0.45f);
        float rate = Mathf.Abs(target) > Mathf.Abs(_lean) ? 18f : 3f / Mathf.Max(0.1f, VegetationTouch.Settings.ReturnSeconds);
        _lean += (target - _lean) * Mathf.Min(1, rate * dt);
        Skew = _lean;
        if (_redraw > 0.12f) { _redraw = 0; QueueRedraw(); }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float hour = Hour?.Invoke() ?? -1;
        float morning = hour < 0 ? 0.5f : hour >= 5 && hour < 10 ? 1 - Mathf.Abs(hour - 7) / 3 : 0.15f;
        SpiritOfMurin.Elements.OrvalhoArt.Flores(this, Variation, _t, Mathf.Clamp(morning, 0, 1));
    }
}
