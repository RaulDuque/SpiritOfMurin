using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T15 — where the Cais da Lanterna stands: aligned to a ford of the creek, the lantern pole <c>lantern_after_ford</c> rows
/// after the ford, the north fence <c>gate_after_lantern</c> rows after the pole, the fence beside the bank so a strip of bank
/// stays outside for walking, and the dock from the fence into the water. The whole footprint (fence, bank strip, creek and
/// a margin) must be free of lakes, cave mouths, crossings, the grove, the wolves' slope, fixed places and what an older
/// journey touched, and the nearer entrance (north gate or dock) at least <c>min_entrance_px</c> from the waking spot.
/// <para>
/// The search is finite (decision 1): the preferred band on the west bank, then downriver, then a wider band on both banks,
/// then a reserve beyond the southernmost protected place; if even the reserve has no clean spot, the first ford of the
/// reserve is taken. The chosen place is saved with the journey and reused (<see cref="SetVillage"/>).
/// </para>
/// </summary>
public sealed partial class PlainsGenerator
{
    /// <summary>T15: the village's place, worked out from its fence corner.</summary>
    /// <param name="Fence">The fence's rectangle (tiles).</param>
    /// <param name="East">True when the village is on the east bank (its pieces mirrored; the dock points west).</param>
    /// <param name="LanternRow">The row of the lantern pole (the first sign).</param>
    /// <param name="DockRow">The dock's row.</param>
    /// <param name="DockFrom">The dock's first tile column (inclusive).</param>
    /// <param name="DockTo">The dock's last tile column (inclusive).</param>
    /// <param name="Footprint">Every tile the village claims (fence, bank strip, the creek beside it, the pole's row).</param>
    /// <param name="LanternPixel">The lantern pole's base (world px).</param>
    /// <param name="GatePixel">The middle of the north gate's opening (world px).</param>
    /// <param name="DockPixel">The dock's landward end, at the fence (world px).</param>
    public sealed record VillagePlan(Rect2I Fence, bool East, int LanternRow, int DockRow, int DockFrom, int DockTo, Rect2I Footprint,
        Vector2 LanternPixel, Vector2 GatePixel, Vector2 DockPixel)
    {
        /// <summary>The fence's corner in world pixels.</summary>
        public Vector2 FencePixel(int ts) => new(Fence.Position.X * ts, Fence.Position.Y * ts);
        /// <summary>The nearer entrance's straight distance from the waking spot (px).</summary>
        public float EntranceDistance => Mathf.Min(GatePixel.Length(), DockPixel.Length());
    }

    private VillagePlan? _village;

    /// <summary>T15: the village placed (null: none, as in the empty laboratory).</summary>
    public VillagePlan? Village => _village;

    /// <summary>T15: how the village's place was found ("salvo", "faixa", "rio abaixo", "faixa larga", "reserva", "reserva forçada").</summary>
    public string VillageHow { get; private set; } = "";

    /// <summary>True for a tile inside the village's fence.</summary>
    public bool InVillage(int tx, int ty) => _village is { } v && v.Fence.HasPoint(new Vector2I(tx, ty));

    /// <summary>True for a tile anywhere in the village's footprint (no dig sign, no random object).</summary>
    public bool InVillageFootprint(int tx, int ty) => _village is { } v && v.Footprint.HasPoint(new Vector2I(tx, ty));

    /// <summary>
    /// T15: places the village. <paramref name="saved"/>: the fence corner and bank a journey already has (kept as it is).
    /// Otherwise the finite search described above. <paramref name="blocked"/>: tiles an older journey touched or explored;
    /// <paramref name="protectedSouth"/>: the southernmost row of the save's protected places (for the reserve). Stamps the
    /// footprint so no random object grows there. Returns the plan, or null on an empty map.
    /// </summary>
    public VillagePlan? PlaceVillage(VillageSettings s, (Vector2I Corner, bool East)? saved, int protectedSouth, Func<Vector2I, bool>? blocked = null, int? savedHeight = null)
    {
        _village = null;
        VillageHow = "";
        if (Empty) return null;
        VillagePlan? plan = null;
        if (saved is { } sv) { plan = PlanAt(s, sv.Corner.X, sv.Corner.Y, sv.East, savedHeight); VillageHow = "salvo"; }
        else
        {
            var p = s.Placement;
            int ct = Settings.ChunkTiles;
            int band0 = p.BandChunks.Length > 0 ? p.BandChunks[0] * ct : 15 * ct, band1 = (p.BandChunks.Length > 1 ? p.BandChunks[1] + 1 : 19) * ct;
            int down = Math.Max(band1, p.DownriverChunks * ct);
            int wide0 = (p.WideChunks.Length > 0 ? p.WideChunks[0] : 40) * ct, wide1 = (p.WideChunks.Length > 1 ? p.WideChunks[1] : 60) * ct;
            plan = Search(s, band0, band1, false, blocked, true);
            if (plan != null) VillageHow = "faixa";
            plan ??= Search(s, band1, down, false, blocked, true);
            if (plan != null && VillageHow.Length == 0) VillageHow = "rio abaixo";
            if (plan == null) { plan = Search(s, wide0, wide1, false, blocked, true) ?? Search(s, wide0, wide1, true, blocked, true); if (plan != null) VillageHow = "faixa larga"; }
            if (plan == null)
            {
                // the reserve: beyond the southernmost protected place, an accessible stretch of the west bank (then the east)
                int from = Math.Max(wide1, protectedSouth + Math.Max(0, p.FallbackBeyondChunks) * ct);
                int to = from + Math.Max(1, p.FallbackSpanChunks) * ct;
                plan = Search(s, from, to, false, blocked, true) ?? Search(s, from, to, true, blocked, true);
                VillageHow = "reserva";
                if (plan == null)
                {
                    // nothing clean in the whole reserve: its first ford, whatever natural ground is there (still finite)
                    int f = NextFordEnd(from + s.Placement.LanternAfterFord, to);
                    plan = PlanFromFord(s, f >= 0 ? f : from, false);
                    VillageHow = "reserva forçada";
                }
            }
        }
        _village = plan;
        _creekReaches.Clear();
        if (plan != null) StampVillage(plan);
        return plan;
    }

    /// <summary>T15: the village exactly at a fence corner (the laboratory's demonstration and the saved place).</summary>
    public VillagePlan SetVillage(VillageSettings s, Vector2I corner, bool east)
    {
        var plan = PlanAt(s, corner.X, corner.Y, east);
        _village = plan;
        _creekReaches.Clear();
        StampVillage(plan);
        VillageHow = "salvo";
        return plan;
    }

    // the fords whose fence top falls in [from, to): each one tried, nearest first
    private VillagePlan? Search(VillageSettings s, int from, int to, bool east, Func<Vector2I, bool>? blocked, bool strict)
    {
        int lead = s.Placement.LanternAfterFord + s.Placement.GateAfterLantern;
        for (int f = NextFordEnd(from - lead, to - lead); f >= 0; f = NextFordEnd(f + 1, to - lead))
        {
            var plan = PlanFromFord(s, f, east);
            if (plan.Fence.Position.Y < from || plan.Fence.Position.Y >= to) continue;
            if (plan.EntranceDistance < s.Placement.MinEntrancePx) continue;
            if (VillageFits(s, plan, blocked, strict)) return plan;
        }
        return null;
    }

    // the last row of the next ford at or after `from` (and before `to`), or -1
    private int NextFordEnd(int from, int to)
    {
        for (int ty = from; ty < to; ty++)
            if (IsFordRow(ty) && !IsFordRow(ty + 1)) return ty;
        return -1;
    }

    // the plan whose lantern stands after the ford ending on row `fordEnd`
    private VillagePlan PlanFromFord(VillageSettings s, int fordEnd, bool east)
    {
        int top = fordEnd + s.Placement.LanternAfterFord + s.Placement.GateAfterLantern;
        int w = Math.Max(4, s.Layout.Fence.Length > 0 ? s.Layout.Fence[0] : 16), h = Math.Max(4, s.Layout.Fence.Length > 1 ? s.Layout.Fence[1] : 17);
        float minInner = float.PositiveInfinity, maxOuter = float.NegativeInfinity;
        for (int ty = top; ty < top + h; ty++)
        {
            float c = CreekX(ty), reach = CreekReachAt(ty).HalfWidth + Settings.BankWidth;
            minInner = Mathf.Min(minInner, c - reach);
            maxOuter = Mathf.Max(maxOuter, c + reach);
        }
        // west: the east fence on the last grass column before the bank; east: the west fence on the first after it
        int x0 = east ? Mathf.CeilToInt(maxOuter - 0.5f) : Mathf.FloorToInt(minInner - 0.5f) - w + 1;
        return PlanAt(s, x0, top, east);
    }

    // the plan of a fence corner: the pole, the dock, the entrances and the footprint follow from the creek
    private VillagePlan PlanAt(VillageSettings s, int x0, int top, bool east, int? savedHeight = null)
    {
        var L = s.LayoutForHeight(savedHeight);
        int ts = Settings.TileSize;
        int w = Math.Max(4, L.Fence.Length > 0 ? L.Fence[0] : 16), h = Math.Max(4, L.Fence.Length > 1 ? L.Fence[1] : 17);
        if (savedHeight is int height) h = Mathf.Clamp(height, 17, h);
        var fence = new Rect2I(x0, top, w, h);
        int lantern = top - s.Placement.GateAfterLantern;
        float minC = float.PositiveInfinity, maxC = float.NegativeInfinity;
        for (int ty = lantern - 1; ty <= top + h; ty++)
        {
            float c = CreekX(ty), reach = CreekReachAt(ty).HalfWidth + Settings.BankWidth;
            float bend = VillageCreekBend(ty, top + L.DockRow, top + h, east, w);
            minC = Mathf.Min(minC, c - reach + Mathf.Min(bend, 0));
            maxC = Mathf.Max(maxC, c + reach + Mathf.Max(bend, 0));
        }
        int dockRow = top + Math.Clamp(L.DockRow, 1, h - 2);
        float cd = CreekX(dockRow);
        float dockHalf = CreekReachAt(dockRow).HalfWidth;
        // Reach the near shoreline from the fence and leave water beyond the end of the deck.
        float intoWater = Mathf.Clamp(L.DockIntoWater, 0.5f, Mathf.Max(0.5f, dockHalf));
        int direction = east ? -1 : 1;
        int attach = east ? x0 - 1 : fence.End.X;
        int tip = Mathf.FloorToInt(cd + direction * (intoWater - dockHalf));
        int dockFrom = east ? Math.Min(attach, tip) : attach;
        int dockTo = east ? attach : Math.Max(attach, tip);
        int fx0 = east ? Mathf.FloorToInt(minC) - 1 : x0 - 1;
        int fx1 = east ? fence.End.X + 1 : Mathf.CeilToInt(maxC) + 1;
        var foot = new Rect2I(fx0, lantern - 1, fx1 - fx0, top + h + 1 - (lantern - 1));
        float cl = CreekX(lantern), lanternHalf = CreekReachAt(lantern).HalfWidth;
        var pole = new Vector2((east ? cl + lanternHalf + 0.7f : cl - lanternHalf - 0.7f) * ts, (lantern + 1) * ts);
        float gx = (L.Gate.Length > 0 ? L.Gate[0] : 250) + (L.Gate.Length > 1 ? L.Gate[1] : 40) / 2f;
        var gate = new Vector2(x0 * ts + (east ? w * ts - gx : gx), top * ts);
        var dock = new Vector2(((east ? dockTo : dockFrom) + 0.5f) * ts, (dockRow + 0.5f) * ts);
        return new VillagePlan(fence, east, lantern, dockRow, dockFrom, dockTo, foot, pole, gate, dock);
    }

    // a clean footprint: no lake (nor a lake whose reach touches it), no cave mouth, crossing, grove, slope, fixed place or
    // touched tile, a creek that winds little beside the fence, and land under the whole fence
    private bool VillageFits(VillageSettings s, VillagePlan plan, Func<Vector2I, bool>? blocked, bool strict)
    {
        int m = Math.Max(0, s.Placement.ProtectMargin);
        var area = plan.Footprint.Grow(m);
        float minC = float.PositiveInfinity, maxC = float.NegativeInfinity;
        for (int ty = plan.Fence.Position.Y; ty < plan.Fence.End.Y; ty++) { float c = CreekX(ty); minC = Mathf.Min(minC, c); maxC = Mathf.Max(maxC, c); }
        if (maxC - minC > s.Placement.CreekWobbleMax) return false;
        foreach (var r in _crossings.Values) if (r.Grow(2).Intersects(area)) return false;
        if (GroveAnchor is { } g && DistanceToRect(area, g) < Settings.Grove.Radius + 3) return false;
        if (DenAnchor is { } dn && DistanceToRect(area, dn) < Settings.WolfDen.Radius + 3) return false;
        if (StartDistance(area.GetCenter().X, area.GetCenter().Y) < Settings.ClearingRadius + 20) return false;
        // the lakes whose disc (reach + 1, the lakes' own clearance) touches the area: placing would refuse them later
        int cs = LakeCellTiles;
        var c0 = LakeCellOfTile(area.Position.X - 2 * cs, area.Position.Y - 2 * cs);
        var c1 = LakeCellOfTile(area.End.X + 2 * cs, area.End.Y + 2 * cs);
        for (int cy = c0.Y; cy <= c1.Y; cy++)
            for (int cx = c0.X; cx <= c1.X; cx++)
                if (LakeOfCell(new Vector2I(cx, cy)) is { } lake && DistanceToRect(area, lake.Centre) < lake.Reach + 1.5f) return false;
        for (int y = area.Position.Y; y < area.End.Y; y++)
            for (int x = area.Position.X; x < area.End.X; x++)
            {
                var t = new Vector2I(x, y);
                if (_forced.ContainsKey(t) || _stampTiles.ContainsKey(t)) return false;
                if (blocked != null && blocked(t)) return false;
            }
        for (int y = area.Position.Y; y < area.End.Y; y++)
            for (int x = area.Position.X; x < area.End.X; x++)
            {
                if (IsLake(x, y) || CaveAt(x, y) != null) return false;
                if (strict && plan.Fence.HasPoint(new Vector2I(x, y)) && TileAt(x, y) is TileKind.Water or TileKind.Ford) return false;
            }
        return true;
    }

    private static float DistanceToRect(Rect2I r, Vector2 p)
    {
        float dx = Mathf.Max(Mathf.Max(r.Position.X - p.X, 0), p.X - r.End.X);
        float dy = Mathf.Max(Mathf.Max(r.Position.Y - p.Y, 0), p.Y - r.End.Y);
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    private static float DistanceToRect(Rect2I r, Vector2I p) => DistanceToRect(r, new Vector2(p.X, p.Y));

    // A smooth bend away from the houses. Its ends leave the dock and downstream channel aligned.
    private static float VillageCreekBend(int row, int dockRow, int southRow, bool east, int width)
    {
        if (width < 22 || row <= dockRow + 2 || row >= southRow) return 0f;
        float t = (float)(row - dockRow - 2) / (southRow - dockRow - 2);
        float arc = Mathf.Sin(Mathf.Pi * t);
        return (east ? -3.5f : 3.5f) * arc * arc;
    }

    // Clear the village footprint of random objects. The channel remains water under the raised deck.
    private void StampVillage(VillagePlan plan)
    {
        var tiles = new List<(Vector2I, TileKind)>();
        for (int y = plan.Footprint.Position.Y; y < plan.Footprint.End.Y; y++)
            for (int x = plan.Footprint.Position.X; x < plan.Footprint.End.X; x++)
            {
                var t = new Vector2I(x, y);
                if (_stampTiles.ContainsKey(t)) continue; // a fixed place keeps its own ground
                TileKind k = plan.Fence.HasPoint(t) ? TileKind.Grass : TileAt(x, y);
                tiles.Add((t, k));
            }
        foreach (var (t, k) in tiles) { _stampTiles[t] = k; _forced[t] = new List<(FeatureKind, Vector2)>(); }
        InvalidateLakes();
    }
}
