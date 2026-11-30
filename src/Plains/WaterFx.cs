using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>T09: the water's effects, read from <c>plains_ambient.json</c> → <c>water_fx</c>.</summary>
public sealed class WaterFxSettings
{
    /// <summary>Seconds between ripples of a body walking in shallow water (the swordsman and each animal).</summary>
    public float SplashInterval { get; set; } = 0.32f;
    /// <summary>The ripple's colour (#rrggbb).</summary>
    public string RippleColor { get; set; } = "#c8e0dc";
    /// <summary>The drops' colour (#rrggbb).</summary>
    public string DropColor { get; set; } = "#e4f2f0";
    /// <summary>Drops thrown ahead with each step in the water.</summary>
    public int DropsPerStep { get; set; } = 3;
    /// <summary>Seconds a ripple lives (it spreads and fades).</summary>
    public float RippleSeconds { get; set; } = 0.8f;
    /// <summary>The most ripples at once (a herd crossing a ford never floods the screen).</summary>
    public int MaxRipples { get; set; } = 48;
    /// <summary>The most drops at once.</summary>
    public int MaxDrops { get; set; } = 90;
    /// <summary>Only bodies within this distance of the swordsman make ripples (px; the visible area).</summary>
    public float NearPx { get; set; } = 700;
    /// <summary>The creek's current: how strong the moving streaks are (0 = none, 1 = clear).</summary>
    public float CreekCurrent { get; set; } = 0.8f;
    /// <summary>How fast the creek's current runs downstream (px/s).</summary>
    public float CreekSpeed { get; set; } = 26;
    /// <summary>How often a glint lights on the creek (0-1; higher = more glints).</summary>
    public float CreekGlint { get; set; } = 0.35f;
    /// <summary>The lake's surface: how strong its slow swell is (0-1; calmer than the creek).</summary>
    public float LakeSwell { get; set; } = 0.35f;
    /// <summary>How fast the lake's swell drifts (px/s).</summary>
    public float LakeSpeed { get; set; } = 5;
}

/// <summary>
/// T09: the moving surface of the water near the swordsman — the creek's current (streaks running downstream, a few glints
/// that light and go out) and the lake's slow swell. Everything is placed in world coordinates (tile and time), so a streak
/// crosses a chunk border without a seam. Only the tiles in view are drawn.
/// </summary>
public partial class WaterSurface : Node2D
{
    /// <summary>The numbers.</summary>
    public WaterFxSettings Settings { get; set; } = new();
    /// <summary>The generator (the creek's line, the lakes).</summary>
    public PlainsGenerator Gen { get; set; } = null!;
    /// <summary>The ground at a tile (the game's cached reader).</summary>
    public Func<int, int, TileKind> Tile { get; set; } = (_, _) => TileKind.Grass;
    /// <summary>Where the view is (the swordsman).</summary>
    public Node2D? Around { get; set; }
    /// <summary>The half size of the view drawn (px).</summary>
    public Vector2 HalfView { get; set; } = new(680, 400);

    private float _t, _redraw;
    private static readonly Color Streak = new("#5d8f95"), Glint = new("#d8f0ee"), Swell = new("#3d6e78");

    /// <summary>Water tiles drawn in the last frame (checks).</summary>
    public int TilesDrawn { get; private set; }
    /// <summary>Glints lit in the last frame (checks).</summary>
    public int GlintsLit { get; private set; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _t += (float)delta; _redraw -= (float)delta;
        if (_redraw > 0) return;
        _redraw = 1 / 15f;
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        TilesDrawn = 0; GlintsLit = 0;
        if (Around == null || !IsInstanceValid(Around) || Gen == null) return;
        int ts = Gen.Settings.TileSize;
        Vector2 c = Around.GlobalPosition;
        int x0 = Mathf.FloorToInt((c.X - HalfView.X) / ts), x1 = Mathf.CeilToInt((c.X + HalfView.X) / ts);
        int y0 = Mathf.FloorToInt((c.Y - HalfView.Y) / ts), y1 = Mathf.CeilToInt((c.Y + HalfView.Y) / ts);
        for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                var k = Tile(tx, ty);
                if (k is not (TileKind.Water or TileKind.Ford)) continue;
                TilesDrawn++;
                if (Gen.IsLake(tx, ty)) DrawLake(tx, ty, ts, k == TileKind.Ford);
                else DrawCreek(tx, ty, ts, k == TileKind.Ford);
            }
    }

    // the creek: two streaks per tile flowing downstream along the creek's line, and now and then a glint
    private void DrawCreek(int tx, int ty, int ts, bool ford)
    {
        float a = Mathf.Clamp(Settings.CreekCurrent, 0, 1) * (ford ? 0.6f : 0.9f);
        if (a <= 0.01f) return;
        float slope = Gen.CreekX(ty + 1) - Gen.CreekX(ty); // tiles of x per tile of y: the way the water runs
        for (int i = 0; i < 2; i++)
        {
            uint h = PlainsGenerator.Hash(Gen.Seed, tx, i, 980);
            float lane = 4 + (h % 24);
            // world y of the streak: moves with time, wraps inside the tile; neighbours line up because the phase is in world px
            float wy = Mathf.PosMod(ty * ts + (h >> 8) % 32 + _t * Settings.CreekSpeed, ts * 2f);
            if (wy >= ts) continue; // every other tile length: gaps between streaks
            float x = tx * ts + lane + slope * wy, y = ty * ts + wy;
            DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), 1, 5), new Color(Streak, a));
        }
        float g = Mathf.Sin(_t * 1.7f + (PlainsGenerator.Hash(Gen.Seed, tx, ty, 981) % 628) / 100f);
        if (g > 1 - Mathf.Clamp(Settings.CreekGlint, 0, 1) * 0.25f)
        {
            uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 982);
            DrawRect(new Rect2(tx * ts + 4 + h % 22, ty * ts + 4 + (h >> 8) % 22, 3, 1), new Color(Glint, 0.8f));
            GlintsLit++;
        }
    }

    // the lake: a slow, faint swell drifting with the wind, much calmer than the creek
    private void DrawLake(int tx, int ty, int ts, bool shallow)
    {
        float a = Mathf.Clamp(Settings.LakeSwell, 0, 1) * (shallow ? 0.4f : 0.7f);
        if (a <= 0.01f) return;
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 983);
        Vector2 drift = Wind.Dir * _t * Settings.LakeSpeed;
        float x = Mathf.PosMod(tx * ts + h % 32 + drift.X, ts), y = Mathf.PosMod(ty * ts + (h >> 8) % 32 + drift.Y, ts);
        float pulse = 0.5f + 0.5f * Mathf.Sin(_t * 0.6f + (h % 100) / 16f);
        DrawRect(new Rect2(Mathf.Round(tx * ts + x * 0.8f), Mathf.Round(ty * ts + y), 7, 1), new Color(Swell, a * pulse));
    }
}
