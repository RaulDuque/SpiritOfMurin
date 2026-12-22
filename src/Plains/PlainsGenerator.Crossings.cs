using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Maestria e travessias (atelier 04): where the Planície's two crossings go. Each is a rectangle of tiles chosen once per
/// journey and kept in the save (like the grove): rings of distance from the waking spot, the preferred angle first, the
/// first rectangle of plain grass (with a margin) free of water, lakes, cave mouths, the grove, the wolves' slope, the fixed
/// places, the other crossing and what an older journey touched. Inside it no random object grows (<see cref="InCrossing"/>),
/// so the ditch and the escarpment stand on clean ground. The data: <see cref="CrossingSettings"/>.
/// </summary>
public sealed partial class PlainsGenerator
{
    private readonly Dictionary<string, Rect2I> _crossings = new();

    /// <summary>The crossings placed (id → tiles), for the game and the save.</summary>
    public IReadOnlyDictionary<string, Rect2I> Crossings => _crossings;

    /// <summary>
    /// Places one crossing. <paramref name="saved"/>: the corner tile a journey already has (kept as it is). Otherwise the
    /// search described above; returns the corner tile, or null when nothing fits (the crossing is then left out).
    /// </summary>
    public Vector2I? PlaceCrossing(CrossingDef def, int margin, Vector2I? saved, Func<Vector2I, bool>? occupied = null)
    {
        _crossings.Remove(def.Id);
        var size = new Vector2I(Math.Max(1, def.Size[0]), Math.Max(1, def.Size[1]));
        if (saved is { } s) { _crossings[def.Id] = new Rect2I(s, size); return s; }
        if (Empty) return null;
        float jitter = (Rand01(0, 0, 160 + def.Id.Length) * 2 - 1) * 20;
        for (float d = def.DistanceMin; d <= def.DistanceMax; d += 1.5f)
            for (int k = 0; k < 24; k++)
            {
                float off = (k + 1) / 2 * 15f * (k % 2 == 0 ? 1 : -1);
                float a = Mathf.DegToRad(def.Angle + jitter + off);
                // the distance is to the place's centre
                var c = new Vector2I(Mathf.RoundToInt(Mathf.Cos(a) * d - size.X / 2f), Mathf.RoundToInt(Mathf.Sin(a) * d - size.Y / 2f));
                if (CrossingFits(new Rect2I(c, size), margin, occupied)) { _crossings[def.Id] = new Rect2I(c, size); return c; }
            }
        return null;
    }

    /// <summary>Places a crossing exactly at <paramref name="corner"/> (the laboratory's demonstration).</summary>
    public void SetCrossing(string id, Vector2I corner, Vector2I size) => _crossings[id] = new Rect2I(corner, size);

    // plain grass with a margin, away from everything that has its own place
    private bool CrossingFits(Rect2I r, int margin, Func<Vector2I, bool>? occupied)
    {
        var area = r.Grow(margin);
        foreach (var other in _crossings.Values) if (other.Grow(margin + 2).Intersects(area)) return false;
        for (int y = area.Position.Y; y < area.End.Y; y++)
            for (int x = area.Position.X; x < area.End.X; x++)
            {
                var t = new Vector2I(x, y);
                if (StartDistance(x, y) < Settings.ClearingRadius + 3) return false;
                if (_forced.ContainsKey(t) || _stampTiles.ContainsKey(t)) return false;
                if (occupied != null && occupied(t)) return false;
                if (TileAt(x, y) != TileKind.Grass || IsLake(x, y) || BasinEnvelope(x,y)) return false;
                if (InGrove(x, y) || InDen(x, y) || CaveAt(x, y) != null) return false;
                if (GroveDistance(x, y) < Settings.Grove.Radius + 3 || DenDistance(x, y) < Settings.WolfDen.Radius + 3) return false;
            }
        return true;
    }

    /// <summary>True for a tile inside a crossing (no random object, no dig sign grows there).</summary>
    public bool InCrossing(int tx, int ty)
    {
        if (_crossings.Count == 0) return false;
        var t = new Vector2I(tx, ty);
        foreach (var r in _crossings.Values) if (r.HasPoint(t)) return true;
        return false;
    }

    /// <summary>A crossing's corner in world pixels.</summary>
    public Vector2 CrossingPixel(Rect2I r) => new(r.Position.X * Settings.TileSize, r.Position.Y * Settings.TileSize);
}
