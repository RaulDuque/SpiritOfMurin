using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Caves;

namespace SpiritOfMurin.Dungeons;

/// <summary>T12: one trap's place in the dungeon (its id inside the dungeon is the key of its state in <c>PlaceState.Disarmed</c>).</summary>
/// <param name="Id">Stable id ("placas#2", "galeria#0").</param>
/// <param name="Def">The trap kind's id in <c>masmorra.json → traps</c>.</param>
/// <param name="At">A plate's centre, or a strip's start (the opening in the wall), local px.</param>
/// <param name="Dir">The strip's way.</param>
/// <param name="Length">The strip's length (0 for plates).</param>
/// <param name="Offset">Seconds into its cycle at the start (the cycling ones are staggered).</param>
/// <param name="Room">The room's index.</param>
public sealed record TrapSpot(string Id, string Def, Vector2 At, Vector2 Dir, float Length, float Offset, int Room);

/// <summary>
/// T12 — a treasure dungeon's plan, from the seed and the place's id (pure: no nodes). Six or seven built rooms in a loop:
/// the <b>antessala</b> (the way back up and the first trap seen from a safe spot) → the <b>corredor das placas</b> (the
/// fork: on to the gallery, or down to the optional <b>desvio</b>) → the <b>galeria</b> of blades or darts → (a
/// <b>passagem</b>) → the <b>câmara da sentinela</b> → behind a stone gate the <b>sala do tesouro</b>, whose door, unlocked
/// from the inside, opens a short way back to the anteroom. The rooms, tunnels and floor grid are a <see cref="CaveLayout"/>
/// (the same light, walls and map as a cave); the traps, the sentinel, the chest, the gate and the shortcut door are here.
/// The same seed and id always give the same dungeon.
/// </summary>
public sealed partial class DungeonLayout
{
    /// <summary>The rooms, tunnels, grid, exit and spawn (the cave's plan format).</summary>
    public CaveLayout Map { get; } = new();
    /// <summary>The traps.</summary>
    public List<TrapSpot> Traps { get; } = new();
    /// <summary>The sentinel's place and its room.</summary>
    public Vector2 SentinelAt { get; private set; }
    /// <summary>The chest.</summary>
    public Vector2 ChestAt { get; private set; }
    /// <summary>The glint in the detour.</summary>
    public Vector2 CacheAt { get; private set; }
    /// <summary>The stone gate between the sentinel and the treasure (centre, size).</summary>
    public Rect2 Gate { get; private set; }
    /// <summary>The shortcut's door (centre, size) on the way from the treasure to the anteroom.</summary>
    public Rect2 Door { get; private set; }
    /// <summary>From the door, the way to its inside (the treasure's side, where the bolt is).</summary>
    public Vector2 DoorInside { get; private set; }
    /// <summary>The shortcut: the two rooms it joins (treasure, anteroom); drawn on the map once opened.</summary>
    public (int A, int B) Shortcut { get; private set; }
    /// <summary>The braziers (one per room).</summary>
    public List<Vector2> Braziers { get; } = new();
    /// <summary>+1 or −1: the plan's mirror (which side the plates and the treasure are).</summary>
    public int Mirror { get; private set; } = 1;

    /// <summary>The room index of a role, or -1.</summary>
    public int Room(ChamberRole r) => Map.IndexOf(r);

    /// <summary>Builds the plan of the dungeon <paramref name="placeId"/> fixed by <paramref name="seed"/>.</summary>
    public static DungeonLayout Build(int seed, string placeId, DungeonSettings s)
    {
        var D = new DungeonLayout();
        var L = D.Map;
        var rnd = new Random(unchecked((int)CaveLayout.Hash(seed, placeId + "|masmorra")));
        float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
        int m = rnd.NextDouble() < 0.5 ? 1 : -1;
        D.Mirror = m;
        int rooms = Math.Clamp(rnd.Next(s.RoomsMin, Math.Max(s.RoomsMin, s.RoomsMax) + 1), 6, 7);
        bool passage = rooms >= 7;

        int Add(string id, ChamberRole role)
        {
            var d = s.Room(id);
            float j = id == "antessala" ? 0 : s.Jitter, k = 1 + R(-s.SizeJitter, s.SizeJitter);
            var at = new Vector2((d.At.Length > 0 ? d.At[0] : 0) * m + R(-j, j), (d.At.Length > 1 ? d.At[1] : 0) + R(-j, j));
            var half = new Vector2(d.Size.Length > 0 ? d.Size[0] : 200, d.Size.Length > 1 ? d.Size[1] : 160) * k / 2;
            L.Chambers.Add(new Chamber { Id = id, Role = role, Center = at, Half = half, Radius = Mathf.Min(half.X, half.Y), Branch = 0 });
            return L.Chambers.Count - 1;
        }
        int a = Add("antessala", ChamberRole.Antessala);
        int p = Add("placas", ChamberRole.Placas);
        int g = Add("galeria", ChamberRole.Galeria);
        int x = passage ? Add("passagem", ChamberRole.Passagem) : -1;
        int sn = Add("sentinela", ChamberRole.Sentinela);
        int t = Add("tesouro", ChamberRole.Tesouro);
        int dv = Add("desvio", ChamberRole.Desvio);
        Chamber C(int i) => L.Chambers[i];

        // the tunnels: L-shaped, (from, to, vertical first)
        var routes = new List<(int A, int B, bool Vertical)> { (a, p, false), (p, dv, true), (p, g, true) };
        if (passage) { routes.Add((g, x, true)); routes.Add((x, sn, false)); } else routes.Add((g, sn, true));
        routes.Add((sn, t, false));
        foreach (var r in routes) L.Links.Add((r.A, r.B));
        D.Shortcut = (t, a);

        // the way up (the exit) at the anteroom's bottom; the spawn a little inside
        var ac = C(a);
        L.Exit = ac.Center + new Vector2(0, ac.Half.Y + 16);
        L.Spawn = ac.Center + new Vector2(0, ac.Half.Y - 28);

        // the stone gate just out of the sentinel's room, on the way to the treasure
        var sc = C(sn); float h = s.CorridorHalf;
        D.Gate = new Rect2(sc.Center + new Vector2(m * (sc.Half.X + 18), 0) - new Vector2(7, h + 4), new Vector2(14, (h + 4) * 2));
        // the shortcut's door on the way from the treasure down to the anteroom, near the anteroom (the bolt on the treasure's side)
        var tc = C(t);
        D.Door = new Rect2(new Vector2(ac.Center.X + m * (ac.Half.X + 46), ac.Center.Y) - new Vector2(7, h + 4), new Vector2(14, (h + 4) * 2));
        D.DoorInside = new Vector2(m, 0);

        // the traps
        // the anteroom: a dart opening in the top wall, its strip crossing the way to the plates (watch it from the stairs)
        float laneX = ac.Center.X - m * (ac.Half.X - 30);
        D.Traps.Add(new TrapSpot("antessala#0", "dardo_antessala", new Vector2(laneX, ac.Center.Y - ac.Half.Y), Vector2.Down, ac.Half.Y * 2, 0.6f, a));
        // the plates along the corridor, in two staggered rows, clear of its two ends
        var pc = C(p);
        int plates = rnd.Next(s.PlatesMin, Math.Max(s.PlatesMin, s.PlatesMax) + 1);
        float x0 = pc.Center.X - pc.Half.X + 46, x1 = pc.Center.X + pc.Half.X - 46;
        for (int i = 0; i < plates; i++)
        {
            float u = plates == 1 ? 0.5f : i / (float)(plates - 1);
            float px = Mathf.Lerp(x0, x1, u) + R(-8, 8), py = pc.Center.Y + (i % 2 == 0 ? -1 : 1) * pc.Half.Y * R(0.22f, 0.4f);
            D.Traps.Add(new TrapSpot($"placas#{i}", "placa", new Vector2(px, py), Vector2.Zero, 0, 0, p));
        }
        // the gallery: strips across it, staggered in time, each a blade rail or a dart opening
        var gc = C(g);
        int strips = rnd.Next(s.GalleryStripsMin, Math.Max(s.GalleryStripsMin, s.GalleryStripsMax) + 1);
        for (int i = 0; i < strips; i++)
        {
            float y = Mathf.Lerp(gc.Center.Y + gc.Half.Y * 0.55f, gc.Center.Y - gc.Half.Y * 0.55f, strips == 1 ? 0.5f : i / (float)(strips - 1));
            bool dart = rnd.NextDouble() < s.GalleryDartChance;
            string def = dart ? "dardo_galeria" : "lamina";
            float side = rnd.NextDouble() < 0.5 ? -1 : 1;
            var start = new Vector2(gc.Center.X + side * gc.Half.X, y);
            var cyc = s.Trap(def);
            float cycle = cyc.Warn + cyc.Active + cyc.Pause;
            D.Traps.Add(new TrapSpot($"galeria#{i}", def, start, new Vector2(-side, 0), gc.Half.X * 2, cycle * i / Math.Max(1, strips) + R(0, 0.2f), g));
        }
        // the detour: the vein against its far wall, the glint before it, a dart strip across, a heavy plate by the glint
        var dc = C(dv);
        L.Veins.Add(new CaveVeinSpot("veio#0", dc.Center + new Vector2(-m * dc.Half.X * 0.45f, dc.Half.Y * 0.55f), dv));
        D.CacheAt = dc.Center + new Vector2(m * dc.Half.X * 0.4f, dc.Half.Y * 0.45f);
        float side2 = rnd.NextDouble() < 0.5 ? -1 : 1;
        D.Traps.Add(new TrapSpot("desvio#0", "dardo_desvio", new Vector2(dc.Center.X + side2 * dc.Half.X, dc.Center.Y - dc.Half.Y * 0.1f), new Vector2(-side2, 0), dc.Half.X * 2, R(0, 1), dv));
        D.Traps.Add(new TrapSpot("desvio#1", "placa_desvio", D.CacheAt + new Vector2(0, -34), Vector2.Zero, 0, 0, dv));

        D.SentinelAt = sc.Center + new Vector2(0, -sc.Half.Y * 0.2f);
        D.ChestAt = tc.Center + new Vector2(0, -tc.Half.Y * 0.25f);
        foreach (var c in L.Chambers) D.Braziers.Add(c.Center + new Vector2(-c.Half.X + 18, -c.Half.Y + 16));

        D.Carve(s, routes, null);
        return D;
    }

    // the floor grid: the rooms, the tunnels, the shortcut's tunnel and the stairway up
    // T12b: the routes whose index is in <paramref name="narrow"/> are carved at the climb's width
    private void Carve(DungeonSettings s, List<(int A, int B, bool Vertical)> routes, HashSet<int>? narrow)
    {
        var L = Map; int cell = CaveLayout.Cell; float h = s.CorridorHalf;
        var rects = new List<Rect2>();
        foreach (var c in L.Chambers) rects.Add(new Rect2(c.Center - c.Half, c.Half * 2));
        void Tunnel(Vector2 from, Vector2 to, bool vertical, float half)
        {
            var corner = vertical ? new Vector2(from.X, to.Y) : new Vector2(to.X, from.Y);
            rects.Add(Span(from, corner, half)); rects.Add(Span(corner, to, half));
        }
        for (int i = 0; i < routes.Count; i++) Tunnel(L.Chambers[routes[i].A].Center, L.Chambers[routes[i].B].Center, routes[i].Vertical, narrow != null && narrow.Contains(i) ? s.ClimbHalf : h);
        Tunnel(L.Chambers[Shortcut.A].Center, L.Chambers[Shortcut.B].Center, true, h);
        rects.Add(Span(L.Chambers[0].Center, L.Exit + new Vector2(0, 12), h * 0.9f));
        float minX = rects.Min(r => r.Position.X) - 80, minY = rects.Min(r => r.Position.Y) - 80;
        float maxX = rects.Max(r => r.End.X) + 80, maxY = rects.Max(r => r.End.Y) + 80;
        var origin = new Vector2(Mathf.Floor(minX / cell) * cell, Mathf.Floor(minY / cell) * cell);
        int w = Mathf.CeilToInt((maxX - origin.X) / cell), hgt = Mathf.CeilToInt((maxY - origin.Y) / cell);
        var grid = new byte[w * hgt];
        foreach (var r in rects)
        {
            int cx0 = Mathf.FloorToInt((r.Position.X - origin.X) / cell), cy0 = Mathf.FloorToInt((r.Position.Y - origin.Y) / cell);
            int cx1 = Mathf.CeilToInt((r.End.X - origin.X) / cell) - 1, cy1 = Mathf.CeilToInt((r.End.Y - origin.Y) / cell) - 1;
            for (int y = Math.Max(0, cy0); y <= Math.Min(hgt - 1, cy1); y++)
                for (int x = Math.Max(0, cx0); x <= Math.Min(w - 1, cx1); x++) grid[y * w + x] = CaveLayout.Floor;
        }
        L.SetGrid(origin, w, hgt, grid);
    }

    // an axis-aligned stretch of tunnel between two points (with its half width all round)
    private static Rect2 Span(Vector2 a, Vector2 b, float half)
    {
        var lo = new Vector2(Mathf.Min(a.X, b.X), Mathf.Min(a.Y, b.Y)) - Vector2.One * half;
        var hi = new Vector2(Mathf.Max(a.X, b.X), Mathf.Max(a.Y, b.Y)) + Vector2.One * half;
        return new Rect2(lo, hi - lo);
    }

    /// <summary>The length of the walk from the treasure back to the anteroom: by the shortcut, and the long way round (checks).</summary>
    public (float Shortcut, float LongWay) ReturnLengths()
    {
        var c = Map.Chambers;
        Vector2 a = c[Shortcut.B].Center, t = c[Shortcut.A].Center;
        float sc = Mathf.Abs(t.Y - a.Y) + Mathf.Abs(t.X - a.X);
        float lw = 0;
        foreach (var (x, y) in Map.Links)
        {
            if (c[x].Role is ChamberRole.Desvio or ChamberRole.Fosso or ChamberRole.Cisterna || c[y].Role is ChamberRole.Desvio or ChamberRole.Fosso or ChamberRole.Cisterna) continue;
            lw += Mathf.Abs(c[x].Center.X - c[y].Center.X) + Mathf.Abs(c[x].Center.Y - c[y].Center.Y);
        }
        return (sc, lw);
    }
}
