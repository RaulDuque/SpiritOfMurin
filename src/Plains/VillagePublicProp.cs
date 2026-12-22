using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class VillagePublicProp : Node2D
{
    public enum PropKind { Shrine, Notice, Supplies, Bench }
    public PropKind Kind { get; init; }

    public Texture2D? Artwork { get; init; }
    public Vector2 ArtworkExtent { get; init; }

    public override void _Draw()
    {
        if (Artwork is { } art)
        {
            if (ArtworkExtent != Vector2.Zero)
            {
                CaisRasterPreviewArt.DrawProp(this, art, ArtworkExtent);
                if (Kind == PropKind.Shrine) CaisGarden.Shrine(this);
                return;
            }
            var size = art.GetSize() * 0.5f;
            DrawTextureRect(art, new Rect2(new Vector2(-size.X / 2f, -size.Y), size), false);
        }
        else EspacoPublicoArt.Prop(this, Kind);
        if (Kind == PropKind.Shrine) CaisGarden.Shrine(this);
    }
}

/// <summary>A pedestrian following a route along the village's public paths.</summary>
public partial class VillageWalker : Node2D
{
    public Vector2 Start { get; init; }
    public Vector2 End { get; init; }
    public Vector2[] Route { get; init; } = System.Array.Empty<Vector2>();
    public float Phase { get; init; }
    public int Variant { get; init; } = -1;
    public float Speed { get; init; } = 19f;
    public float PauseSeconds { get; init; } = 0.9f;
    public bool Loop { get; init; }
    public VillageLook? Look { get; init; }
    public float StartHour { get; init; }
    public float EndHour { get; init; }

    private readonly record struct Leg(Vector2 From, Vector2 To, float Distance, float Travel);
    private readonly List<Leg> _legs = new();
    private float _duration;
    private float _elapsed;
    private float _pause;
    private float _stride;
    private Vector2 _direction = Vector2.Down;

    public override void _Ready()
    {
        var points = Route.Length >= 2 ? Route : new[] { Start, End };
        Position = points[0];
        _pause = Mathf.Max(0f, PauseSeconds);
        float speed = Mathf.Max(1f, Speed);
        for (int i = 1; i < points.Length; i++)
            Append(points[i - 1], points[i]);
        if (Loop)
            Append(points[^1], points[0]);
        else
            for (int i = points.Length - 1; i > 0; i--)
                Append(points[i], points[i - 1]);
        if (_duration <= 0f) return;
        _elapsed = Mathf.PosMod(Phase, _duration);
        SampleRoute();

        void Append(Vector2 from, Vector2 to)
        {
            float distance = from.DistanceTo(to);
            if (distance < 0.01f) return;
            float travel = distance / speed;
            _legs.Add(new Leg(from, to, distance, travel));
            _duration += travel + _pause;
        }
    }

    public override void _Process(double delta)
    {
        if (_duration <= 0f) return;
        Visible = Look == null || VillageRules.InHours(Look.Hour, StartHour, EndHour);
        if (!Visible) return;
        _elapsed = Mathf.PosMod(_elapsed + (float)delta, _duration);
        SampleRoute();
        this.RedrawIfOnScreen();
    }

    private void SampleRoute()
    {
        float time = _elapsed;
        foreach (var leg in _legs)
        {
            if (time < leg.Travel + _pause)
            {
                float progress = Mathf.Min(time / leg.Travel, 1f);
                Position = leg.From.Lerp(leg.To, progress).Round();
                _direction = (leg.To - leg.From) / leg.Distance;
                _stride = progress < 1f ? Mathf.Sin(progress * leg.Distance * Mathf.Tau / 14f) : 0f;
                return;
            }
            time -= leg.Travel + _pause;
        }
    }

    public override void _Draw()
    {
        int variant = Variant >= 0 ? Variant : Phase > 1f ? 1 : 0;
        if (SpiritOfMurin.Characters.Visual.EstiloPersonagens.Codigo) SpiritOfMurin.Characters.Visual.DollNpc.DrawPasserby(this, variant, _direction, _stride);
        else PedestreCaisArt.Draw(this, variant, _direction, _stride);
    }
}
