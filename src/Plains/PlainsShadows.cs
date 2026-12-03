using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

/// <summary>Ground projections follow the journey clock outdoors and the live campfires after dark.</summary>
public partial class PlainsShadows : Node2D
{
    public PlainsGame Game { get; set; } = null!;
    private readonly List<Vector2> _fires = new();
    private readonly Vector2[] _outline = new Vector2[6];
    private float _elapsed;

    public override void _Process(double delta)
    {
        _elapsed += (float)delta;
        if (_elapsed < 1f / 20) return;
        _elapsed = 0;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (Game.InCave || !IsInstanceValid(Game.Player) || Game.Sky == null) return;
        float daylight = Mathf.Clamp(Mathf.Sin((Game.Sky.Hour - 6) * Mathf.Pi / 12) * 3, 0, 1);
        Vector2 sun = new(-Mathf.Cos((Game.Sky.Hour - 6) * Mathf.Pi / 12), .28f);
        var visible = GetViewportRect() * GetCanvasTransform();
        visible = visible.Grow(80);
        _fires.Clear();
        if (daylight < 1)
            foreach (var node in GetTree().GetNodesInGroup("shadow_campfires"))
                if (node is Campfire { Lit: true } fire && visible.Grow(140).HasPoint(fire.GlobalPosition))
                    _fires.Add(fire.GlobalPosition);

        void Cast(Node2D body, float height, float width)
        {
            Vector2 foot = body.GlobalPosition;
            if (!visible.HasPoint(foot) || !body.IsVisibleInTree()) return;
            Vector2 offset = sun * height * daylight;
            float strength = daylight;
            float strongest = 0;
            Vector2 away = Vector2.Zero;
            foreach (var fire in _fires)
            {
                Vector2 ray = foot - fire;
                float weight = Mathf.Max(0, 1 - ray.Length() / 125) * (1 - daylight);
                if (weight <= strongest) continue;
                strongest = weight;
                away = ray.Normalized();
            }
            offset += away * height * strongest;
            strength = Mathf.Max(strength, strongest);
            if (strength < .04f) return;
            Vector2 tip = foot + offset, side = offset.Normalized().Orthogonal() * width;
            _outline[0] = foot - side * .5f;
            _outline[1] = foot + side * .5f;
            _outline[2] = tip + side;
            _outline[3] = tip + offset * .16f + side * .45f;
            _outline[4] = tip + offset * .16f - side * .45f;
            _outline[5] = tip - side;
            if (offset.LengthSquared() > 1) DrawColoredPolygon(_outline, new Color(.09f,.09f,.14f,.26f * strength));
        }
        Cast(Game.Player, 18, 6);
        foreach (var node in GetTree().GetNodesInGroup("elements"))
            if (node is WorldElement { State: ElementState.Standing } e)
                Cast(e, e.Def.Family switch { "arvore" => 38, "bambu" => 23, "rocha" => 13, _ => 7 }, Mathf.Max(3, e.Def.BaseHalfWidth));
        foreach (var node in GetTree().GetNodesInGroup("creatures"))
            if (node is CharacterBody2D animal && animal != Game.Player) Cast(animal, 10, 4);
    }
}
