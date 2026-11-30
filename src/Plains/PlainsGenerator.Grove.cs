using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08e: the Bosque do Orvalho — one per world, a circle of open grass with an ancient tree at its entrance (the side toward
/// the waking spot), dew flowers, trees spaced so the crowns leave gaps, and an open pasture in the middle where the deer
/// herd lives. Where it goes is chosen once for the journey (<see cref="PlaceGrove"/>) and kept in the save, so it never
/// moves; inside it, <see cref="FeaturesAt"/> follows <see cref="GroveFeatures"/> instead of the random rules.
/// </summary>
public sealed partial class PlainsGenerator
{
    /// <summary>The grove's centre tile (the pasture, where the herd lives), or null when the world has none.</summary>
    public Vector2I? GroveAnchor { get; private set; }

    /// <summary>The ancient tree's tile (the entrance).</summary>
    public Vector2I GroveEntrance { get; private set; }

    /// <summary>
    /// Places the grove before any block is made. <paramref name="saved"/>: the place a journey already has (kept as it is).
    /// Otherwise it tries, in an order fixed by the seed, rings of distance from the waking spot starting at the preferred
    /// angle, and takes the first circle of plain grass free of the fixed places, the test map's square and anything
    /// <paramref name="occupied"/> reports (an older journey's touched tiles: what was collected, hunted, cut or marked).
    /// Returns the place (to keep in the save), or null.
    /// </summary>
    public Vector2I? PlaceGrove(Vector2I? saved, Func<Vector2I, bool>? occupied = null)
    {
        var g = Settings.Grove;
        GroveAnchor = null;
        InvalidateLakes();
        if (!g.Enabled) return null;
        if (saved is { } s) { SetGrove(s); return s; }
        float jitter = (Rand01(0, 0, 120) * 2 - 1) * 25;
        for (float d = g.DistanceMin; d <= g.DistanceMax; d += 2)
            for (int k = 0; k < 24; k++)
            {
                // the preferred angle first, then alternating to either side of it
                float off = (k + 1) / 2 * 15f * (k % 2 == 0 ? 1 : -1);
                float a = Mathf.DegToRad(g.Angle + jitter + off);
                var c = new Vector2I(Mathf.RoundToInt(Mathf.Cos(a) * d), Mathf.RoundToInt(Mathf.Sin(a) * d));
                if (GroveFits(c, occupied)) { SetGrove(c); return c; }
            }
        return null;
    }

    private void SetGrove(Vector2I c)
    {
        GroveAnchor = c;
        InvalidateLakes(); // T09: the lakes keep clear of the grove
        Vector2 toStart = new Vector2(-c.X, -c.Y);
        toStart = toStart.LengthSquared() > 0.01f ? toStart.Normalized() : Vector2.Up;
        float r = Settings.Grove.Radius - 1;
        GroveEntrance = new Vector2I(c.X + Mathf.RoundToInt(toStart.X * r), c.Y + Mathf.RoundToInt(toStart.Y * r));
    }

    // a circle of plain grass, the margin free of fixed places and of what an older journey touched
    private bool GroveFits(Vector2I c, Func<Vector2I, bool>? occupied)
    {
        var g = Settings.Grove;
        int R = Mathf.CeilToInt(g.Radius + g.ClearMargin);
        if (StartDistance(c.X, c.Y) - g.Radius - g.ClearMargin < Settings.ClearingRadius + 4) return false;
        for (int dy = -R; dy <= R; dy++)
            for (int dx = -R; dx <= R; dx++)
            {
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist > g.Radius + g.ClearMargin) continue;
                var t = new Vector2I(c.X + dx, c.Y + dy);
                if (_forced.ContainsKey(t) || _stampTiles.ContainsKey(t)) return false;
                if (occupied != null && occupied(t)) return false;
                if (dist <= g.Radius && TileAt(t.X, t.Y) != TileKind.Grass) return false;
                if (dist <= g.Radius + 1 && TileAt(t.X, t.Y) is TileKind.Water or TileKind.Ford) return false;
            }
        return true;
    }

    /// <summary>True for the tiles of the Bosque do Orvalho.</summary>
    public bool InGrove(int tx, int ty) => GroveAnchor is { } c && (tx - c.X) * (tx - c.X) + (ty - c.Y) * (ty - c.Y) <= Settings.Grove.Radius * Settings.Grove.Radius;

    /// <summary>How far a tile is from the grove's centre (tiles), or +∞ with no grove.</summary>
    public float GroveDistance(int tx, int ty) => GroveAnchor is { } c ? new Vector2(tx - c.X, ty - c.Y).Length() : float.PositiveInfinity;

    /// <summary>The grove's centre in world pixels (the herd's pasture), or null.</summary>
    public Vector2? GrovePixel => GroveAnchor is { } c ? new Vector2((c.X + 0.5f) * Settings.TileSize, (c.Y + 0.5f) * Settings.TileSize) : null;

    // a ring tile's tree: its own roll, and the strongest within tree_spacing, so the crowns stay apart
    private bool GroveTreeCandidate(int tx, int ty)
    {
        var g = Settings.Grove;
        float d = GroveDistance(tx, ty);
        if (d <= g.PastureRadius || d > g.Radius - 0.5f) return false;
        var t = new Vector2I(tx, ty);
        if (t == GroveEntrance) return false;
        if (new Vector2(t.X - GroveEntrance.X, t.Y - GroveEntrance.Y).Length() < 2.2f) return false; // the ancient tree stands alone
        return Rand01(tx, ty, 130) < g.TreeChance;
    }

    private bool IsGroveTree(int tx, int ty)
    {
        if (!GroveTreeCandidate(tx, ty)) return false;
        int r = Mathf.Max(1, Mathf.CeilToInt(Settings.Grove.TreeSpacing));
        float mine = Rand01(tx, ty, 131);
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
            {
                if (dx == 0 && dy == 0 || dx * dx + dy * dy > Settings.Grove.TreeSpacing * Settings.Grove.TreeSpacing || !GroveTreeCandidate(tx + dx, ty + dy)) continue;
                float theirs = Rand01(tx + dx, ty + dy, 131);
                if (theirs > mine || theirs == mine && (dx > 0 || dx == 0 && dy > 0)) return false;
            }
        return true;
    }

    /// <summary>The grove's objects on a tile: the ancient tree, the herd, a spaced tree, a bush, a boulder or dew flowers.</summary>
    private IEnumerable<Feature> GroveFeatures(int tx, int ty, Vector2 origin, int variation)
    {
        var g = Settings.Grove;
        var t = new Vector2I(tx, ty);
        if (t == GroveEntrance) { yield return new Feature($"ancienttree@{tx},{ty}", FeatureKind.AncientTree, t, origin + new Vector2(16, 26), variation); yield break; }
        if (GroveAnchor is { } c && t == c) { yield return new Feature($"deerherd@{tx},{ty}", FeatureKind.DeerHerd, t, origin + new Vector2(16, 16), variation); yield break; }
        float d = GroveDistance(tx, ty);
        float nearEntrance = new Vector2(t.X - GroveEntrance.X, t.Y - GroveEntrance.Y).Length();
        if (IsGroveTree(tx, ty)) { yield return new Feature($"pine@{tx},{ty}", FeatureKind.Pine, t, origin + new Vector2(10 + Rand01(tx, ty, 132) * 12, 22 + Rand01(tx, ty, 133) * 6), variation); yield break; }
        float r = Rand01(tx, ty, 134);
        bool ring = d > g.PastureRadius;
        if (ring && nearEntrance > 1.5f && r < g.BushChance) { yield return new Feature($"bush@{tx},{ty}", FeatureKind.Bush, t, origin + new Vector2(16, 24), variation); yield break; }
        r -= g.BushChance;
        if (ring && nearEntrance > 1.5f && r < g.BoulderChance) { yield return new Feature($"boulder@{tx},{ty}", FeatureKind.Boulder, t, origin + new Vector2(12, 24), variation); yield break; }
        float flowers = g.FlowerChance * (nearEntrance < 2.6f ? 3 : 1) * (d <= g.PastureRadius ? 0.6f : 1);
        if (Rand01(tx, ty, 135) < flowers)
            yield return new Feature($"dewflowers@{tx},{ty}", FeatureKind.DewFlowers, t, origin + new Vector2(6 + Rand01(tx, ty, 136) * 20, 8 + Rand01(tx, ty, 137) * 18), variation);
    }
}
