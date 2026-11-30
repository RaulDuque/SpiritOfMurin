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

    private float _t, _redraw;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _t += (float)delta; _redraw += (float)delta;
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
