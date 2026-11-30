using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08f: the Encosta Cinzenta — the wolves' territory, one per world: a stony grey slope among rocks and a few pines, far
/// from the waking spot, with signs at its entrance (old bones, claw marks on a rock and a trunk, a trail of prints going
/// in) and the pack's den in the middle. Chosen once for the journey (<see cref="PlaceWolfDen"/>) and kept in the save; it
/// never lands on the Bosque do Orvalho, the fixed places or what an older journey touched.
/// </summary>
public sealed partial class PlainsGenerator
{
    /// <summary>The den's tile (the pack's home), or null when the world has none.</summary>
    public Vector2I? DenAnchor { get; private set; }

    /// <summary>The territory's entrance tile (toward the waking spot: bones and claw marks).</summary>
    public Vector2I DenEntrance { get; private set; }

    /// <summary>
    /// Places the territory before any block is made (after the grove). <paramref name="saved"/>: the journey's own place.
    /// Otherwise rings of distance from the waking spot starting at the preferred angle; the first circle of grass or bushy
    /// ground free of water, fixed places, the grove (and its margin) and <paramref name="occupied"/> tiles wins.
    /// </summary>
    public Vector2I? PlaceWolfDen(Vector2I? saved, Func<Vector2I, bool>? occupied = null)
    {
        var g = Settings.WolfDen;
        DenAnchor = null;
        InvalidateLakes();
        if (!g.Enabled) return null;
        if (saved is { } s) { SetDen(s); return s; }
        float jitter = (Rand01(0, 0, 140) * 2 - 1) * 25;
        for (float d = g.DistanceMin; d <= g.DistanceMax; d += 2)
            for (int k = 0; k < 24; k++)
            {
                float off = (k + 1) / 2 * 15f * (k % 2 == 0 ? 1 : -1);
                float a = Mathf.DegToRad(g.Angle + jitter + off);
                var c = new Vector2I(Mathf.RoundToInt(Mathf.Cos(a) * d), Mathf.RoundToInt(Mathf.Sin(a) * d));
                if (DenFits(c, occupied)) { SetDen(c); return c; }
            }
        return null;
    }

    private void SetDen(Vector2I c)
    {
        DenAnchor = c;
        InvalidateLakes(); // T09: the lakes keep clear of the slope
        Vector2 toStart = new Vector2(-c.X, -c.Y);
        toStart = toStart.LengthSquared() > 0.01f ? toStart.Normalized() : Vector2.Up;
        float r = Settings.WolfDen.Radius - 1;
        DenEntrance = new Vector2I(c.X + Mathf.RoundToInt(toStart.X * r), c.Y + Mathf.RoundToInt(toStart.Y * r));
    }

    private bool DenFits(Vector2I c, Func<Vector2I, bool>? occupied)
    {
        var g = Settings.WolfDen;
        int R = Mathf.CeilToInt(g.Radius + g.ClearMargin);
        if (StartDistance(c.X, c.Y) - g.Radius - g.ClearMargin < Settings.ClearingRadius + 8) return false;
        if (GroveAnchor is { } gv && new Vector2(c.X - gv.X, c.Y - gv.Y).Length() < Settings.Grove.Radius + g.Radius + g.ClearMargin + 3) return false;
        for (int dy = -R; dy <= R; dy++)
            for (int dx = -R; dx <= R; dx++)
            {
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist > g.Radius + g.ClearMargin) continue;
                var t = new Vector2I(c.X + dx, c.Y + dy);
                if (_forced.ContainsKey(t) || _stampTiles.ContainsKey(t)) return false;
                if (occupied != null && occupied(t)) return false;
                var kind = TileAt(t.X, t.Y);
                if (dist <= g.Radius && kind is not (TileKind.Grass or TileKind.BushGrass)) return false;
                if (dist <= g.Radius + 1 && kind is TileKind.Water or TileKind.Ford) return false;
            }
        return true;
    }

    /// <summary>True for the tiles of the Encosta Cinzenta.</summary>
    public bool InDen(int tx, int ty) => DenAnchor is { } c && (tx - c.X) * (tx - c.X) + (ty - c.Y) * (ty - c.Y) <= Settings.WolfDen.Radius * Settings.WolfDen.Radius;

    /// <summary>How far a tile is from the den (tiles), or +∞ with none.</summary>
    public float DenDistance(int tx, int ty) => DenAnchor is { } c ? new Vector2(tx - c.X, ty - c.Y).Length() : float.PositiveInfinity;

    /// <summary>The den in world pixels, or null.</summary>
    public Vector2? DenPixel => DenAnchor is { } c ? new Vector2((c.X + 0.5f) * Settings.TileSize, (c.Y + 0.5f) * Settings.TileSize) : null;

    private bool DenTreeCandidate(int tx, int ty)
    {
        float d = DenDistance(tx, ty);
        return d > 2.2f && d <= Settings.WolfDen.Radius - 0.5f && Rand01(tx, ty, 150) < Settings.WolfDen.TreeChance;
    }

    // a pine of the slope, few and apart (the strongest roll within 2 tiles)
    private bool IsDenTree(int tx, int ty)
    {
        if (!DenTreeCandidate(tx, ty)) return false;
        float mine = Rand01(tx, ty, 151);
        for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                if (!(dx == 0 && dy == 0) && DenTreeCandidate(tx + dx, ty + dy) && Rand01(tx + dx, ty + dy, 151) > mine) return false;
        return true;
    }

    /// <summary>The territory's objects on a tile: the den, the entrance's bones and claw-marked rock with the trail going in, rocks, pines (claw-marked near the entrance), bones.</summary>
    private IEnumerable<Feature> DenFeatures(int tx, int ty, Vector2 origin, int variation)
    {
        var g = Settings.WolfDen;
        var t = new Vector2I(tx, ty);
        if (DenAnchor is { } c && t == c) { yield return new Feature($"wolfpack@{tx},{ty}", FeatureKind.WolfPack, t, origin + new Vector2(16, 16), variation); yield break; }
        float nearEntrance = new Vector2(t.X - DenEntrance.X, t.Y - DenEntrance.Y).Length();
        if (t == DenEntrance)
        {
            // the signs at the entrance: a rock with claw marks, old bones, a trail of prints coming in from outside
            var rock = origin + new Vector2(10, 24);
            yield return new Feature($"boulder@{tx},{ty}", FeatureKind.Boulder, t, rock, variation);
            yield return new Feature($"clawmarks@{tx},{ty}", FeatureKind.ClawMarks, t, rock + new Vector2(0, 1), variation);
            yield return new Feature($"bones@{tx},{ty}", FeatureKind.Bones, t, origin + new Vector2(24, 10), variation);
            foreach (var p in DenTrail(t, origin)) yield return p;
            yield break;
        }
        if (IsDenTree(tx, ty))
        {
            var at = origin + new Vector2(10 + Rand01(tx, ty, 152) * 12, 22 + Rand01(tx, ty, 153) * 6);
            yield return new Feature($"pine@{tx},{ty}", FeatureKind.Pine, t, at, variation);
            if (nearEntrance < 3.5f) yield return new Feature($"clawmarks@{tx},{ty}", FeatureKind.ClawMarks, t, at + new Vector2(0, 1), variation + 1);
            yield break;
        }
        float r = Rand01(tx, ty, 154), d = DenDistance(tx, ty);
        if (d > 2.2f && r < g.RockChance) { yield return new Feature($"boulder@{tx},{ty}", FeatureKind.Boulder, t, origin + new Vector2(8 + Rand01(tx, ty, 155) * 16, 18 + Rand01(tx, ty, 156) * 10), variation); yield break; }
        if (Rand01(tx, ty, 157) < g.BonesChance * (nearEntrance < 2.6f ? 3 : 1))
            yield return new Feature($"bones@{tx},{ty}", FeatureKind.Bones, t, origin + new Vector2(6 + Rand01(tx, ty, 158) * 20, 8 + Rand01(tx, ty, 159) * 18), variation);
    }

    // a trail of wolf prints from outside the entrance into the territory (an old one: examining it tells it is a pack)
    private IEnumerable<Feature> DenTrail(Vector2I entrance, Vector2 origin)
    {
        if (DenAnchor is not { } c) yield break;
        int ts = Settings.TileSize;
        Vector2 inward = new Vector2(c.X - entrance.X, c.Y - entrance.Y).Normalized();
        Vector2 end = origin + new Vector2(16, 16), start = end - inward * Settings.WolfDen.TrailTiles * ts;
        int n = Mathf.Max(3, Mathf.FloorToInt(start.DistanceTo(end) / 20f));
        string trail = $"trail@{entrance.X},{entrance.Y}", link = trail + "|" + $"wolf@{c.X},{c.Y}#1";
        for (int i = 0; i <= n; i++)
        {
            // two or three wolves walking in file: the prints weave a little
            Vector2 side = new Vector2(-inward.Y, inward.X) * ((i % 3) - 1) * 3f;
            yield return new Feature($"track@{entrance.X},{entrance.Y}#{i}", FeatureKind.Track, entrance, start.Lerp(end, (float)i / n) + side, i, inward, link);
        }
    }
}
