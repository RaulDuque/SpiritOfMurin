using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>T09: the lake's fish (ambience only; fishing is for later), read from <c>plains_ambient.json</c> → <c>fish</c>.</summary>
public sealed class FishSettings
{
    /// <summary>Fewest fish in a lake's shoal.</summary>
    public int Min { get; set; } = 5;
    /// <summary>Most fish in a lake's shoal.</summary>
    public int Max { get; set; } = 9;
    /// <summary>Cruising speed (px/s).</summary>
    public float Speed { get; set; } = 14;
    /// <summary>Speed when they scatter (px/s).</summary>
    public float ScatterSpeed { get; set; } = 70;
    /// <summary>They scatter when the swordsman is in the lake's water this close (px).</summary>
    public float ScatterRadius { get; set; } = 150;
    /// <summary>Seconds after he leaves the water (or goes far) before they come back to the open water.</summary>
    public float ReturnSeconds { get; set; } = 4;
    /// <summary>How visible they are under the surface (0-1).</summary>
    public float Opacity { get; set; } = 0.45f;
    /// <summary>Their colour (#rrggbb): dark backs seen through the water.</summary>
    public string Color { get; set; } = "#14303a";
    /// <summary>A shoal exists only while its lake is this close to the swordsman (px).</summary>
    public float NearPx { get; set; } = 900;
}

/// <summary>
/// T09: a lake's shoal — dark backs under the surface, cruising slowly through the deep middle and the shallow rim. When the
/// swordsman steps into the lake's water close by, they dart away from him and sink out of sight; a few seconds after he
/// leaves the water they drift back. Decor only: no body, nothing to catch yet.
/// </summary>
public partial class FishShoal : Node2D
{
    /// <summary>The lake.</summary>
    public Lake Lake { get; set; } = null!;
    /// <summary>The generator (tile size, seed).</summary>
    public PlainsGenerator Gen { get; set; } = null!;
    /// <summary>The numbers.</summary>
    public FishSettings Settings { get; set; } = new();
    /// <summary>The swordsman.</summary>
    public Node2D? Player { get; set; }
    /// <summary>True while the swordsman's feet are in this lake's water (the game sets it each frame).</summary>
    public bool PlayerInWater { get; set; }

    private sealed class Fish { public Vector2 P, Target; public float Fade = 1, Wiggle, Speed; }
    private readonly List<Fish> _fish = new();
    private float _calm = 99, _redraw;
    private uint _rng;
    private float Rnd() { _rng ^= _rng << 13; _rng ^= _rng >> 17; _rng ^= _rng << 5; return (_rng & 0xFFFF) / 65536f; }

    /// <summary>The fish (checks).</summary>
    public int Count => _fish.Count;
    /// <summary>True while they are scattered (checks).</summary>
    public bool Scattered { get; private set; }
    /// <summary>How visible the shoal is now, 0-1 (checks: 0 when all sank away).</summary>
    public float Showing { get { if (_fish.Count == 0) return 0; float s = 0; foreach (var f in _fish) s += f.Fade; return s / _fish.Count; } }

    /// <inheritdoc />
    public override void _Ready()
    {
        _rng = PlainsGenerator.Hash(Gen.Seed, Mathf.FloorToInt(Lake.Centre.X), Mathf.FloorToInt(Lake.Centre.Y), 990) | 1;
        int n = Settings.Min + (int)(Rnd() * (Settings.Max - Settings.Min + 1));
        for (int i = 0; i < n; i++) _fish.Add(new Fish { P = WaterPoint(), Target = WaterPoint(), Wiggle = Rnd() * 6, Speed = Settings.Speed * (0.7f + Rnd() * 0.6f) });
    }

    // a point in the water, well inside the edge
    private Vector2 WaterPoint()
    {
        int ts = Gen.Settings.TileSize;
        for (int k = 0; k < 12; k++)
        {
            float a = Rnd() * Mathf.Tau;
            float r = Lake.EdgeAt(a) * Mathf.Sqrt(Rnd()) * 0.8f;
            Vector2 p = Lake.Centre + Vector2.Right.Rotated(a) * r;
            if (Lake.InsideBy(Mathf.FloorToInt(p.X), Mathf.FloorToInt(p.Y)) > 0.7f) return p * ts;
        }
        // A v3 centre can be dry. Probe the clear outer belt beyond the archipelago.
        if (Lake.Generation == PlainsGenerator.BasinGeneration)
            for (int i=0;i<24;i++)
            {
                var q = Lake.Centre + Vector2.Right.Rotated(i*Mathf.Tau/24)*Lake.Radius*.66f;
                if (Lake.InsideBy(Mathf.FloorToInt(q.X),Mathf.FloorToInt(q.Y)) > 0) return q*ts;
            }
        return Lake.Centre * ts;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        bool near = Player != null && IsInstanceValid(Player) && PlayerInWater && Player.GlobalPosition.DistanceTo(Lake.CentrePixel(Gen.Settings.TileSize)) < (Lake.Generation == 3 ? Lake.Reach : Lake.Radius) * Gen.Settings.TileSize + Settings.ScatterRadius;
        if (near) { _calm = 0; Scattered = true; }
        else { _calm += dt; if (_calm >= Settings.ReturnSeconds) Scattered = false; }
        int ts = Gen.Settings.TileSize;
        foreach (var f in _fish)
        {
            f.Wiggle += dt * (Scattered ? 18 : 6);
            if (Scattered && Player != null)
            {
                // dart away from him and sink out of sight
                Vector2 away = f.P - Player.GlobalPosition;
                if (away.LengthSquared() < 0.01f) away = Vector2.Right;
                Vector2 next = f.P + away.Normalized() * Settings.ScatterSpeed * dt;
                var t = new Vector2I(Mathf.FloorToInt(next.X / ts), Mathf.FloorToInt(next.Y / ts));
                if (Lake.InsideBy(t.X, t.Y) > 0.4f) f.P = next;
                f.Fade = Mathf.Max(0, f.Fade - dt * 1.6f);
                f.Target = f.P;
            }
            else
            {
                f.Fade = Mathf.Min(1, f.Fade + dt * 0.5f);
                Vector2 to = f.Target - f.P;
                if (to.Length() < 4) f.Target = WaterPoint();
                else
                {
                    Vector2 next = f.P + to.Normalized()*f.Speed*dt;
                    if (Lake.Generation == 3 && Lake.InsideBy(Mathf.FloorToInt(next.X/ts),Mathf.FloorToInt(next.Y/ts)) <= .4f)
                        f.Target = WaterPoint();
                    else f.P = next;
                }
            }
        }
        _redraw -= dt;
        if (_redraw <= 0) { _redraw = 1 / 20f; QueueRedraw(); }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        var col = new Color(Settings.Color);
        foreach (var f in _fish)
        {
            float a = Settings.Opacity * f.Fade;
            if (a < 0.02f) continue;
            Vector2 way = (f.Target - f.P).LengthSquared() > 0.01f ? (f.Target - f.P).Normalized() : Vector2.Right;
            Vector2 p = (f.P - GlobalPosition).Round();
            Vector2 tail = p - way * 4 + new Vector2(-way.Y, way.X) * Mathf.Sin(f.Wiggle);
            DrawRect(new Rect2(p - new Vector2(2, 1), new Vector2(4, 2)), new Color(col, a));
            DrawRect(new Rect2(p - way * 2 - Vector2.One * 0.5f, Vector2.One * 2), new Color(col, a));
            DrawRect(new Rect2(tail.Round(), new Vector2(2, 1)), new Color(col, a * 0.8f));
        }
    }
}
