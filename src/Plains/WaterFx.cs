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
    /// <summary>2026-12-01: wave crests per lake tile (short light lines that drift, grow and fade; 0 = the old single swell).</summary>
    public int LakeWaves { get; set; } = 3;
    /// <summary>2026-12-01: current streaks per creek tile.</summary>
    public int CreekStreaks { get; set; } = 3;
    /// <summary>2026-12-01: how strong the slow dark troughs between the crests are (0-1), so the deep water never looks still.</summary>
    public float Troughs { get; set; } = 0.35f;
    /// <summary>2026-12-01: how often the surface redraws (per second).</summary>
    public float SurfaceFps { get; set; } = 20;
    /// <summary>2026-12-01: drops thrown when the swordsman jumps into deep water (and the ring's size).</summary>
    public int EnterSplashDrops { get; set; } = 12;
    /// <summary>2026-12-01: the size of the ring of entering or leaving deep water (1 = a step).</summary>
    public float EnterRippleSize { get; set; } = 1.9f;
    /// <summary>2026-12-01: seconds between the small rings of a swimmer floating still (treading water).</summary>
    public float SwimIdleRipple { get; set; } = 1.1f;
    /// <summary>2026-12-01: seconds between the strokes of a swimmer moving (a ring and a few drops at each).</summary>
    public float SwimStroke { get; set; } = 0.45f;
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
    private static readonly Color Streak = new("#5d8f95"), Glint = new("#d8f0ee"), Swell = new("#3d6e78"), Trough = new("#183540");
    private static readonly Color DockShadow = new("#263236"), BankFoam = new("#acd2ce");

    /// <summary>Water tiles drawn in the last frame (checks).</summary>
    public int TilesDrawn { get; private set; }
    /// <summary>Glints lit in the last frame (checks).</summary>
    public int GlintsLit { get; private set; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _t += (float)delta; _redraw -= (float)delta;
        if (_redraw > 0) return;
        _redraw = 1 / Mathf.Max(5f, Settings.SurfaceFps);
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
        var flow = Gen.CreekFlowDirection(ty);
        var reach = Gen.CreekReachAt(ty);
        float slope = flow.X / Mathf.Max(0.1f, flow.Y);
        float pace = 1f + 1.65f * reach.Rapid - 0.38f * reach.Pool;
        if (!ford) DrawTroughs(tx, ty, ts, Settings.CreekSpeed * 0.5f * pace, flow);
        int streaks = Mathf.Max(1, Settings.CreekStreaks + Mathf.RoundToInt(reach.Rapid * 3));
        for (int i = 0; i < streaks; i++)
        {
            uint h = PlainsGenerator.Hash(Gen.Seed, tx, i, 980);
            float lane = 4 + (h % 24);
            // each streak runs at its own pace (the middle of the creek a little faster), so the water never moves as one block
            float speed = Settings.CreekSpeed * pace * (0.75f + (h >> 20) % 50 / 100f);
            // world y of the streak: moves with time, wraps inside the tile; neighbours line up because the phase is in world px
            float wy = Mathf.PosMod(ty * ts + (h >> 8) % 32 + _t * speed, ts * 2f);
            if (wy >= ts) continue; // every other tile length: gaps between streaks
            float x = tx * ts + lane + slope * wy + Mathf.Sin(_t * 2.1f + wy * 0.25f + i) * 1.2f, y = ty * ts + wy;
            float fade = Mathf.Sin(wy / ts * Mathf.Pi); // born and gone at the ends of its run
            int len = 3 + (int)((h >> 12) % 4);
            DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), 1, len), new Color(Streak, a * fade));
            if (i == 0) DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), 1, 1), new Color(Glint, 0.35f * a * fade));
        }
        if (Gen.HasCreekRock(tx, ty - 1) && reach.Rapid > 0.4f)
        {
            uint foam = PlainsGenerator.Hash(Gen.Seed, tx, ty, 1872);
            float y = Mathf.PosMod(_t * 45f + foam % 11, ts * 0.75f);
            float x = tx * ts + ts * 0.32f + foam % 8;
            DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(ty * ts + y), 4, 1), new Color(Glint, a * reach.Rapid));
            DrawRect(new Rect2(Mathf.Round(x + 4), Mathf.Round(ty * ts + y + 4), 2, 1), new Color(Glint, a * reach.Rapid * 0.7f));
        }
        if (Gen.Village is { } village && village.Fence.Size.X >= 22
            && village.Footprint.Grow(2).HasPoint(new Vector2I(tx, ty)))
            DrawCaisReflections(tx, ty, ts, village, reach, a);

        float g = Mathf.Sin(_t * 1.7f + (PlainsGenerator.Hash(Gen.Seed, tx, ty, 981) % 628) / 100f);
        if (g > 1 - Mathf.Clamp(Settings.CreekGlint, 0, 1) * 0.25f)
        {
            uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 982);
            DrawRect(new Rect2(tx * ts + 4 + h % 22, ty * ts + 4 + (h >> 8) % 22, 3, 1), new Color(Glint, 0.8f));
            GlintsLit++;
        }
    }

    private void DrawCaisReflections(int tx, int ty, int ts, PlainsGenerator.VillagePlan village,
        PlainsGenerator.CreekReach reach, float strength)
    {
        float shore = reach.HalfWidth - Mathf.Abs(Gen.CreekOffsetAt(tx, ty));
        bool eddy = shore < 1.1f;
        for (int i = 0; i < 2; i++)
        {
            uint hash = PlainsGenerator.Hash(Gen.Seed, tx * 2 + i, ty, 1311);
            float pulse = 0.5f + 0.5f * Mathf.Sin(_t * (1.7f + i * 0.5f) + (hash % 628) / 100f);
            float width = 4f + (hash >> 6) % 10 + 3f * pulse;
            float x = tx * ts + 2f + (hash % 12) * Mathf.Max(0f, ts - width - 4f) / 12f;
            float y = ty * ts + 4f + Mathf.PosMod((hash >> 10) % 19 + _t * (eddy ? 2.5f : 6f), ts - 8f);
            float alpha = strength * pulse * (eddy ? 0.62f : 0.36f);
            if (alpha < 0.035f) continue;
            Color crest = eddy ? BankFoam : Streak.Lerp(Glint, 0.56f);
            DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), Mathf.Round(width), 1f), new Color(crest, alpha));
            if (eddy && pulse > 0.56f)
                DrawRect(new Rect2(Mathf.Round(x + width - 2f), Mathf.Round(y) - 1f, 2f, 1f), new Color(crest, alpha * 0.7f));
        }

        if (tx < village.DockFrom || tx > village.DockTo) return;
        // The short shadow and reflected light stop where the water tile stops.
        float yStart = village.DockRow * ts + 25f - ty * ts;
        float top = Mathf.Max(0f, yStart), bottom = Mathf.Min(ts, yStart + 12f);
        for (float y = top; y < bottom; y += 2f)
        {
            float fade = 1f - (y - yStart) / 12f;
            DrawRect(new Rect2(tx * ts, ty * ts + y, ts, Mathf.Min(2f, bottom - y)), new Color(DockShadow, 0.37f * fade));
        }
    }

    // the lake: a slow, faint swell drifting with the wind, much calmer than the creek
    private void DrawLake(int tx, int ty, int ts, bool shallow)
    {
        float a = Mathf.Clamp(Settings.LakeSwell, 0, 1) * (shallow ? 0.4f : 0.7f);
        if (a <= 0.01f) return;
        if (!shallow) DrawTroughs(tx, ty, ts, Settings.LakeSpeed, Wind.Dir);
        int waves = Mathf.Max(1, Settings.LakeWaves);
        float gust = 0.6f + 0.4f * Mathf.Clamp(Wind.At(new Vector2(tx * ts, ty * ts)), 0, 2.5f); // a gust ruffles the lake
        for (int i = 0; i < waves; i++)
        {
            uint h = PlainsGenerator.Hash(Gen.Seed, tx * 3 + i, ty, 983);
            Vector2 drift = Wind.Dir * _t * Settings.LakeSpeed * (0.7f + i * 0.25f);
            float x = Mathf.PosMod(h % 32 + drift.X, ts), y = Mathf.PosMod((h >> 8) % 32 + drift.Y + Mathf.Sin(_t * 0.9f + i * 2.1f) * 1.5f, ts);
            // each crest swells and fades on its own beat; its length breathes with it
            float pulse = 0.5f + 0.5f * Mathf.Sin(_t * (0.7f + i * 0.23f) + (h % 100) / 16f);
            float len = Mathf.Round(3 + 5 * pulse);
            Color col = i == 0 ? Glint : Swell;
            float alpha = (i == 0 ? 0.5f : 1f) * a * pulse * gust;
            if (alpha < 0.03f) continue;
            float wx = tx * ts + Mathf.Min(x, ts - len), wy = ty * ts + y;
            DrawRect(new Rect2(Mathf.Round(wx), Mathf.Round(wy), len, 1), new Color(col, alpha));
            if (i == 0 && pulse > 0.85f) DrawRect(new Rect2(Mathf.Round(wx + len * 0.5f), Mathf.Round(wy) - 1, 1, 1), new Color(Glint, alpha)); // a glint on the top of the crest
        }
    }

    // 2026-12-01: broad, slow dark troughs crossing the deep water in world coordinates, so the surface always breathes
    private void DrawTroughs(int tx, int ty, int ts, float speed, Vector2 dir)
    {
        float a = Mathf.Clamp(Settings.Troughs, 0, 1);
        if (a <= 0.01f) return;
        for (int row = 0; row < ts; row += 8)
        {
            float wy = ty * ts + row;
            // Cristas curtas, fase mundial e variação transversal em vez de faixas alinhadas.
            uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty * 4 + row / 8, 1812);
            float x = tx * ts + 1 + h % 18;
            wy += 1 + (h >> 8) % 5;
            float phase = (x * dir.X + wy * dir.Y) * .045f - _t * speed * .09f;
            float k = Mathf.Sin(phase + .65f * Mathf.Sin(wy * .073f + x * .041f));
            if (k < .45f) continue;
            float alpha = a * (k - .45f) * 1.14f;
            float width = 4 + (h >> 13) % 6;
            float y = Mathf.Round(wy + Mathf.Sin(phase * 1.6f));
            DrawRect(new Rect2(x, y, width, 1), new Color(Trough, alpha));
            DrawRect(new Rect2(x+width-1, y+1, 3, 1), new Color(Swell, alpha*.75f));
        }
    }
}
