using System;
using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Caves;

namespace SpiritOfMurin.Dungeons;

/// <summary>
/// T12b — the Masmorra do Sulco's plan: eleven rooms in three wings, from the seed and the place's id (pure: no nodes).
/// Wing 1: the <b>antessala</b> (a safe mosaic landing where the stairs come down; a band of steam vents beside it) → the
/// <b>corredor que desaba</b> (cracked flags among whole ones; a cracked one drops the swordsman into the <b>fosso</b>, which
/// climbs back by a narrow way) → the <b>poço de luz</b> (the shadow clock; gate 2 at its top). Wing 2: the <b>canal</b> (the
/// surge crosses the way; the optional <b>cisterna</b> to the side) → the <b>galeria do vapor</b> → the <b>sala do sulco</b>
/// (the Ki groove; gate 3 at its top). Wing 3: the <b>vestíbulo</b> → the <b>câmara dos vigias</b> → the stone gate → the
/// <b>tesouro</b>, whose door, unlocked from inside, opens the long shortcut back to the anteroom. Gate 1 (the directional
/// slab) is in the cave above. The same seed and id always give the same dungeon.
/// </summary>
public sealed partial class DungeonLayout
{
    /// <summary>"eco" (the T12 plan) or "sulco" (the T12b plan).</summary>
    public string Kind { get; private set; } = "eco";
    /// <summary>T12b: the watchers' plinths (0 = Sol, 1 = Lua).</summary>
    public Vector2[] WatcherAt { get; } = new Vector2[2];
    /// <summary>T12b: the shadow door at the light shaft's top (centre, size).</summary>
    public Rect2 ShadowGate { get; private set; }
    /// <summary>T12b: the dial's centre (the pillar's foot).</summary>
    public Vector2 DialAt { get; private set; }
    /// <summary>T12b: the round door at the groove room's top (centre, size).</summary>
    public Rect2 GrooveGate { get; private set; }
    /// <summary>T12b: the groove's mouth (the carved ring).</summary>
    public Vector2 GrooveMouth { get; private set; }
    /// <summary>T12b: the groove's end at the round door.</summary>
    public Vector2 GrooveEnd { get; private set; }
    /// <summary>T12b: where a fall lands (the pit's middle).</summary>
    public Vector2 PitLanding { get; private set; }
    /// <summary>T12b: the safe mosaic landing at the stairs' foot.</summary>
    public Rect2 LandingRect { get; private set; }
    /// <summary>T12b: the flagged floor of the corridor that gives way (whole and cracked flags), and its grid.</summary>
    public Rect2 FlagArea { get; private set; }
    /// <summary>T12b: the flag's side (px).</summary>
    public float FlagSize { get; private set; } = 32;

    /// <summary>Builds the plan the data asks for (<c>plan</c>: "eco" or "sulco").</summary>
    public static DungeonLayout For(int seed, string placeId, DungeonSettings s) => s.Plan == "sulco" ? BuildSulco(seed, placeId, s) : Build(seed, placeId, s);

    /// <summary>T12b: builds the Masmorra do Sulco's plan fixed by <paramref name="seed"/> and <paramref name="placeId"/>.</summary>
    public static DungeonLayout BuildSulco(int seed, string placeId, DungeonSettings s)
    {
        var D = new DungeonLayout { Kind = "sulco", FlagSize = Mathf.Max(16, s.FlagSize) };
        var L = D.Map;
        var rnd = new Random(unchecked((int)CaveLayout.Hash(seed, placeId + "|masmorra")));
        float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
        int m = rnd.NextDouble() < 0.5 ? 1 : -1;
        D.Mirror = m;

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
        int ds = Add("desabamento", ChamberRole.Desabamento);
        int fo = Add("fosso", ChamberRole.Fosso);
        int po = Add("poco", ChamberRole.Poco);
        int ca = Add("canal", ChamberRole.Canal);
        int ci = Add("cisterna", ChamberRole.Cisterna);
        int va = Add("vapores", ChamberRole.Vapores);
        int su = Add("sulco", ChamberRole.SalaSulco);
        int ve = Add("vestibulo", ChamberRole.Vestibulo);
        int vg = Add("vigias", ChamberRole.Vigias);
        int t = Add("tesouro", ChamberRole.Tesouro);
        Chamber C(int i) => L.Chambers[i];

        var routes = new List<(int A, int B, bool Vertical)>
        {
            (a, ds, false), (ds, po, true), (fo, ds, true), (po, ca, true), (ca, ci, false), (ca, va, false), (va, su, false), (su, ve, true), (ve, vg, true), (vg, t, false),
        };
        foreach (var r in routes) L.Links.Add((r.A, r.B));
        D.Shortcut = (t, a);
        float h = s.CorridorHalf;

        // the stairs at the anteroom's bottom, the spawn on the mosaic landing
        var ac = C(a);
        L.Exit = ac.Center + new Vector2(0, ac.Half.Y + 16);
        L.Spawn = ac.Center + new Vector2(0, ac.Half.Y - 22);
        float lw = s.Landing.Length > 0 ? s.Landing[0] : 90, lh = s.Landing.Length > 1 ? s.Landing[1] : 34;
        D.LandingRect = new Rect2(ac.Center.X - lw, ac.Center.Y + ac.Half.Y - lh, lw * 2, lh);

        // the anteroom's steam band: three columns between the landing and the way out to the corridor (at −m), a wave toward it
        var vapor = s.Trap("vapor");
        float wave0 = s.VaporWave.Length > 0 ? s.VaporWave[0] : 0.55f, wave1 = s.VaporWave.Length > 1 ? s.VaporWave[1] : 0.45f;
        for (int c = 0; c < 3; c++)
        {
            float x = ac.Center.X - m * (ac.Half.X - 20 - s.VaporColsStep * c);
            int r = 0;
            for (float y = ac.Center.Y - ac.Half.Y + 20; y <= D.LandingRect.Position.Y - vapor.Reach + 2; y += s.VaporRowsStep, r++)
                D.Traps.Add(new TrapSpot($"vapor#{c}_{r}", "vapor", new Vector2(x, y), Vector2.Zero, 0, -c * wave0, a));
        }

        // the corridor that gives way: a grid of flags; the entry column (by the anteroom) whole; a safe walk of two rows per
        // column to the exit column under the way up, which is whole from its safe rows to the top; the far side cracked at random
        var dc = C(ds); float f = D.FlagSize;
        int cols = Math.Max(3, (int)((dc.Half.X * 2 - 16) / f)), rows = Math.Max(3, (int)((dc.Half.Y * 2 - 12) / f));
        D.FlagArea = new Rect2(dc.Center.X - cols * f / 2, dc.Center.Y - rows * f / 2, cols * f, rows * f);
        float ColX(int k) => dc.Center.X + m * ((cols - 1) / 2f - k) * f;
        float RowY(int r) => dc.Center.Y + (r - (rows - 1) / 2f) * f;
        int exitCol = (cols - 1) / 2;
        int safe = rnd.Next(0, rows - 1);
        for (int k = 0; k < cols; k++)
        {
            var whole = new bool[rows];
            if (k == 0) Array.Fill(whole, true);
            else if (k <= exitCol)
            {
                safe = Math.Clamp(safe + rnd.Next(-1, 2), 0, rows - 2);
                whole[safe] = whole[safe + 1] = true;
                if (k == exitCol) for (int r = 0; r <= safe + 1; r++) whole[r] = true;
            }
            else
            {
                Array.Fill(whole, true);
                for (int n = 0; n < rows / 2; n++) whole[rnd.Next(0, rows)] = false;
            }
            for (int r = 0; r < rows; r++)
                if (!whole[r]) D.Traps.Add(new TrapSpot($"desaba#{k}_{r}", "desaba", new Vector2(ColX(k), RowY(r)), Vector2.Zero, 0, 0, ds));
        }
        var fc = C(fo);
        D.PitLanding = fc.Center + new Vector2(-m * fc.Half.X * 0.25f, -fc.Half.Y * 0.1f);
        D.CacheAt = fc.Center + new Vector2(m * fc.Half.X * 0.45f, fc.Half.Y * 0.35f);

        // the light shaft: the dial in the middle; the shadow door at its top, where the way goes up to the channel
        var pc = C(po);
        D.DialAt = pc.Center + new Vector2(0, 16);
        D.ShadowGate = new Rect2(new Vector2(pc.Center.X, pc.Center.Y - pc.Half.Y - 10) - new Vector2(h + 4, 7), new Vector2((h + 4) * 2, 14));

        // the channel: a strip from the room's top to its bottom, on the way to the steam gallery (+m)
        var cc = C(ca);
        D.Traps.Add(new TrapSpot("correnteza#0", "correnteza", new Vector2(cc.Center.X + m * 72, cc.Center.Y - cc.Half.Y), Vector2.Down, cc.Half.Y * 2, R(0, 2), ca));
        var cic = C(ci);
        L.Veins.Add(new CaveVeinSpot("veio#0", cic.Center + new Vector2(-m * cic.Half.X * 0.45f, cic.Half.Y * 0.2f), ci));

        // the steam gallery: columns across the way, the wave going on (+m)
        var vc = C(va);
        int vcols = Math.Max(2, (int)((vc.Half.X * 2 - 60) / 40) + 1);
        for (int c = 0; c < vcols; c++)
        {
            float x = vc.Center.X - m * (vc.Half.X - 30 - 40 * c);
            int r = 0;
            for (float y = vc.Center.Y - vc.Half.Y + 40; y <= vc.Center.Y + vc.Half.Y - 40 + 0.5f; y += 40, r++)
                D.Traps.Add(new TrapSpot($"vapor_galeria#{c}_{r}", "vapor", new Vector2(x, y), Vector2.Zero, 0, -c * wave1, va));
        }

        // the groove room: the round door at its top (the way to the hall), the groove straight down from it to the mouth
        var sc = C(su);
        float top = sc.Center.Y - sc.Half.Y;
        D.GrooveGate = new Rect2(new Vector2(sc.Center.X, top - 10) - new Vector2(h + 4, 7), new Vector2((h + 4) * 2, 14));
        D.GrooveEnd = new Vector2(sc.Center.X, top - 2);
        D.GrooveMouth = D.GrooveEnd + new Vector2(0, Mathf.Min(s.Gates.Sulco.Length, sc.Half.Y * 2 - 24));

        // the watchers' chamber: two plinths; the stone gate on the way to the treasure (+m)
        var gc = C(vg);
        float po2 = s.Watchers.PlinthOffset;
        D.WatcherAt[0] = gc.Center + new Vector2(-m * po2, -gc.Half.Y * 0.15f);
        D.WatcherAt[1] = gc.Center + new Vector2(m * po2, -gc.Half.Y * 0.15f);
        D.SentinelAt = gc.Center;
        D.Gate = new Rect2(gc.Center + new Vector2(m * (gc.Half.X + 18), 0) - new Vector2(7, h + 4), new Vector2(14, (h + 4) * 2));

        // the treasure and the shortcut's door near the anteroom (the bolt on the treasure's side)
        var tc = C(t);
        D.ChestAt = tc.Center + new Vector2(0, -tc.Half.Y * 0.25f);
        D.Door = new Rect2(new Vector2(ac.Center.X + m * (ac.Half.X + 46), ac.Center.Y) - new Vector2(7, h + 4), new Vector2(14, (h + 4) * 2));
        D.DoorInside = new Vector2(m, 0);

        foreach (var c in L.Chambers)
            if (c.Role != ChamberRole.Poco) D.Braziers.Add(c.Center + new Vector2(-c.Half.X + 18, -c.Half.Y + 16));

        D.Carve(s, routes, new HashSet<int> { 2 });
        return D;
    }

    /// <summary>T12b: the shadow-clock's shadow at an hour: angle (radians, 0 = right, π/2 = down), length (px) and how much sun (0 → 1).</summary>
    public static (float Angle, float Length, float Day) Shadow(float hour, ShadowGateDef g)
    {
        float span = Mathf.Max(1, g.DayEnd - g.DayStart), u = (hour - g.DayStart) / span;
        float ang = Mathf.Pi - u * Mathf.Pi;
        float day = hour < g.DayStart || hour > g.DayEnd ? 0 : Mathf.Clamp(Mathf.Sin(u * Mathf.Pi) * 3, 0, 1);
        float len = g.ShadowMin + (g.ShadowMax - g.ShadowMin) * Mathf.Abs(Mathf.Cos(u * Mathf.Pi));
        return (ang, len, day);
    }

    /// <summary>T12b: a point of the dial seen in 3/4 (the dial's ellipse: y squashed to 0.75).</summary>
    public static Vector2 DialPoint(float angle, float radius) => new(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius * 0.75f);
}
