using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace SpiritOfMurin.Caves;

/// <summary>T11: what a chamber is for.</summary>
public enum ChamberRole
{
    /// <summary>The entrance: the light from outside still reaches it; the exit is here.</summary>
    Entrada,
    /// <summary>The fork: two ways, one with stone chips, the other with drips, noise and movement.</summary>
    Bifurcacao,
    /// <summary>A plain chamber on the way.</summary>
    Passagem,
    /// <summary>The mining chamber: room for the pickaxe and a large vein.</summary>
    Mineracao,
    /// <summary>The dead end off the mining chamber: a reward, once.</summary>
    Beco,
    /// <summary>The inhabitant's territory: room to watch the warning, step out of range and strike back.</summary>
    Toca,
    /// <summary>The deep passage: the sealed way to the dungeon (T12).</summary>
    Funda,
    /// <summary>A side chamber (medium and large caves): more creatures, veins, pools.</summary>
    Lateral,
    /// <summary>T12 dungeon: the anteroom (the way back up; the first trap seen from a safe spot).</summary>
    Antessala,
    /// <summary>T12 dungeon: the corridor of pressure plates.</summary>
    Placas,
    /// <summary>T12 dungeon: the gallery of blades or darts.</summary>
    Galeria,
    /// <summary>T12 dungeon: the optional detour (a large vein, a glint of treasure, a trap).</summary>
    Desvio,
    /// <summary>T12 dungeon: the sentinel's chamber.</summary>
    Sentinela,
    /// <summary>T12 dungeon: the treasure room (the shortcut back opens from here).</summary>
    Tesouro,
    /// <summary>T12b dungeon: the corridor of cracked flags that give way.</summary>
    Desabamento,
    /// <summary>T12b dungeon: the dry pit under the corridor (a narrow climb back up).</summary>
    Fosso,
    /// <summary>T12b dungeon: the light shaft with the shadow clock (gate 2).</summary>
    Poco,
    /// <summary>T12b dungeon: the room crossed by the channel's surge.</summary>
    Canal,
    /// <summary>T12b dungeon: the optional cistern (a large vein).</summary>
    Cisterna,
    /// <summary>T12b dungeon: the gallery of steam vents.</summary>
    Vapores,
    /// <summary>T12b dungeon: the room of the Ki groove (gate 3).</summary>
    SalaSulco,
    /// <summary>T12b dungeon: the quiet hall before the watchers.</summary>
    Vestibulo,
    /// <summary>T12b dungeon: the watchers' chamber.</summary>
    Vigias,
}

/// <summary>T11: one chamber of a cave (local px; the entrance's centre is the origin).</summary>
public sealed class Chamber
{
    /// <summary>Stable id inside the cave ("c0", "c1"…), the key of its discovery in <c>PlaceState.Seen</c>.</summary>
    public string Id { get; init; } = "";
    /// <summary>What it is for.</summary>
    public ChamberRole Role { get; init; }
    /// <summary>Its centre.</summary>
    public Vector2 Center { get; init; }
    /// <summary>Its mean radius.</summary>
    public float Radius { get; init; }
    /// <summary>0 the trunk (entrance, fork), 1 the mining branch, 2 the lair branch, 3 a side chamber.</summary>
    public int Branch { get; init; }
    /// <summary>A shallow pool's centre and radius (radius 0 = none).</summary>
    public Vector2 PoolAt { get; set; }
    /// <summary>The pool's radius (px), 0 when it has none.</summary>
    public float PoolRadius { get; set; }
    /// <summary>The wobble of its outline (seeded phases).</summary>
    public float P1, P2;
    /// <summary>T12: half the size of a built (rectangular) room; zero for a natural chamber (round, wobbly).</summary>
    public Vector2 Half { get; init; }
    /// <summary>T12: true for a built room (rectangular).</summary>
    public bool Built => Half != Vector2.Zero;

    /// <summary>The outline's radius in a direction.</summary>
    public float EdgeAt(float angle) => Radius * (1 + 0.12f * Mathf.Sin(3 * angle + P1) + 0.07f * Mathf.Sin(5 * angle + P2));

    /// <summary>True when a local point is inside the chamber (its wobbly outline, or its rectangle when built).</summary>
    public bool Holds(Vector2 p)
    {
        var v = p - Center;
        if (Built) return Mathf.Abs(v.X) <= Half.X && Mathf.Abs(v.Y) <= Half.Y;
        return v.Length() <= EdgeAt(v.Angle());
    }

    /// <summary>The role in words (the toast and the map).</summary>
    public string RoleName => Role switch
    {
        ChamberRole.Entrada => "entrada", ChamberRole.Bifurcacao => "bifurcação", ChamberRole.Mineracao => "câmara do veio", ChamberRole.Beco => "beco",
        ChamberRole.Toca => "toca", ChamberRole.Funda => "passagem funda", ChamberRole.Lateral => "câmara lateral",
        ChamberRole.Antessala => "antessala", ChamberRole.Placas => "corredor das placas", ChamberRole.Galeria => "galeria", ChamberRole.Desvio => "desvio",
        ChamberRole.Sentinela => "câmara da sentinela", ChamberRole.Tesouro => "sala do tesouro",
        ChamberRole.Desabamento => "corredor que desaba", ChamberRole.Fosso => "fosso", ChamberRole.Poco => "poço de luz", ChamberRole.Canal => "sala do canal",
        ChamberRole.Cisterna => "cisterna", ChamberRole.Vapores => "galeria do vapor", ChamberRole.SalaSulco => "sala do sulco", ChamberRole.Vestibulo => "vestíbulo",
        ChamberRole.Vigias => "câmara dos vigias", _ => "passagem",
    };
}

/// <summary>T11: a creature's place in the cave (its id inside the cave is the key of its death in <c>PlaceState.Dead</c>).</summary>
public sealed record CaveCreatureSpot(string Id, string Species, Vector2 At, int Chamber);

/// <summary>T11: a large vein's place ("veio#n", the key of its pickaxe work in <c>PlaceState.Worked</c>).</summary>
public sealed record CaveVeinSpot(string Id, Vector2 At, int Chamber);

/// <summary>
/// T11 — a cave's plan, made from the seed and the cave's id (pure: no nodes): the chambers and what each is for, the
/// tunnels between them, the floor grid (stone, shallow pool), where the exit, the creatures, the large veins, the seal, the
/// dead end's reward, the stone chips and the drips are. The same seed and id always give the same cave.
/// </summary>
public sealed class CaveLayout
{
    /// <summary>Size of one grid cell (px).</summary>
    public const int Cell = 8;
    /// <summary>Grid values.</summary>
    public const byte Wall = 0, Floor = 1, Pool = 2;

    /// <summary>The chambers (index 0 is the entrance).</summary>
    public List<Chamber> Chambers { get; } = new();
    /// <summary>The tunnels: pairs of chamber indices.</summary>
    public List<(int A, int B)> Links { get; } = new();
    /// <summary>Where the exit is (the bottom of the entrance, where the light comes in).</summary>
    public Vector2 Exit { get; set; }
    /// <summary>Where the swordsman appears coming in.</summary>
    public Vector2 Spawn { get; set; }
    /// <summary>The creatures.</summary>
    public List<CaveCreatureSpot> Creatures { get; } = new();
    /// <summary>The large veins.</summary>
    public List<CaveVeinSpot> Veins { get; } = new();
    /// <summary>The seal of the deep passage and the way it leads.</summary>
    public Vector2 Seal { get; set; }
    /// <summary>The way the sealed passage goes.</summary>
    public Vector2 SealDir { get; set; } = Vector2.Up;
    /// <summary>The dead end's reward.</summary>
    public Vector2 Reward { get; set; }
    /// <summary>The stone chips on the mining branch (they thicken toward the vein).</summary>
    public List<Vector2> Chips { get; } = new();
    /// <summary>Where water drips (over the pools).</summary>
    public List<Vector2> Drips { get; } = new();
    /// <summary>The grid's first cell (px of its top-left corner) and size.</summary>
    public Vector2 GridOrigin { get; private set; }
    /// <summary>Grid width and height (cells).</summary>
    public int W { get; private set; }
    /// <summary>Grid height (cells).</summary>
    public int H { get; private set; }
    /// <summary>The grid (row by row): <see cref="Wall"/>, <see cref="Floor"/>, <see cref="Pool"/>.</summary>
    public byte[] Grid { get; private set; } = Array.Empty<byte>();

    /// <summary>The grid value at a cell (walls outside).</summary>
    public byte At(int cx, int cy) => cx < 0 || cy < 0 || cx >= W || cy >= H ? Wall : Grid[cy * W + cx];

    /// <summary>The cell of a local point.</summary>
    public Vector2I CellOf(Vector2 p) => new(Mathf.FloorToInt((p.X - GridOrigin.X) / Cell), Mathf.FloorToInt((p.Y - GridOrigin.Y) / Cell));

    /// <summary>The grid value under a local point.</summary>
    public byte Under(Vector2 p) { var c = CellOf(p); return At(c.X, c.Y); }

    /// <summary>The chamber that holds a local point (the nearest whose outline contains it), or -1.</summary>
    public int ChamberAt(Vector2 p)
    {
        int best = -1; float bestD = float.MaxValue;
        for (int i = 0; i < Chambers.Count; i++)
        {
            var c = Chambers[i];
            float d = (p - c.Center).Length();
            if (c.Holds(p) && d < bestD) { bestD = d; best = i; }
        }
        return best;
    }

    /// <summary>The index of the first chamber with a role, or -1.</summary>
    public int IndexOf(ChamberRole r) => Chambers.FindIndex(c => c.Role == r);

    /// <summary>The chambers linked to one.</summary>
    public IEnumerable<int> Neighbours(int i) => Links.Where(l => l.A == i || l.B == i).Select(l => l.A == i ? l.B : l.A);

    // ------------------------------------------------------------------ building

    /// <summary>
    /// Builds the plan of the cave <paramref name="caveId"/> of <paramref name="size"/>, with its <paramref name="species"/>
    /// (the first non-bat one lives in the lair), fixed by <paramref name="seed"/>.
    /// </summary>
    public static CaveLayout Build(int seed, string caveId, CaveSettings s, string size, IReadOnlyList<string> species)
    {
        var L = new CaveLayout();
        var rnd = new Random(unchecked((int)Hash(seed, caveId)));
        float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
        var sz = s.Size(size);
        int total = Math.Max(6, rnd.Next(sz.ChambersMin, Math.Max(sz.ChambersMin, sz.ChambersMax) + 1));
        int extra = total - 6;
        int trunk = Math.Min(extra, size == "grande" ? 2 : size == "media" ? 1 : 0);
        int rest = extra - trunk, aInter = rest / 3, bInter = rest / 3, laterals = rest - aInter - bInter;

        int Add(ChamberRole role, int branch, Vector2 at, float radius)
        {
            L.Chambers.Add(new Chamber { Id = "c" + L.Chambers.Count, Role = role, Branch = branch, Center = at, Radius = radius, P1 = R(0, 6.28f), P2 = R(0, 6.28f) });
            return L.Chambers.Count - 1;
        }
        int Place(int parent, float angle, ChamberRole role, int branch, float radius)
        {
            var p = L.Chambers[parent];
            Vector2 at = Vector2.Zero;
            for (int k = 0; k < 14; k++)
            {
                float a = angle + (k == 0 ? 0 : (k % 2 == 0 ? 1 : -1) * 0.22f * ((k + 1) / 2));
                float d = p.Radius + radius + R(s.TunnelMin, s.TunnelMax);
                at = p.Center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d;
                if (L.Chambers.All(c => c.Center.DistanceTo(at) > c.Radius + radius + 28) && at.Y < L.Chambers[0].Center.Y - 20) break;
            }
            int i = Add(role, branch, at, radius);
            L.Links.Add((parent, i));
            return i;
        }

        const float Up = -Mathf.Pi / 2;
        int e = Add(ChamberRole.Entrada, 0, Vector2.Zero, s.ChamberMin);
        int last = e;
        for (int i = 0; i < trunk; i++) last = Place(last, Up + R(-0.3f, 0.3f), ChamberRole.Passagem, 0, R(s.ChamberMin, s.ChamberMax));
        int fork = Place(last, Up + R(-0.25f, 0.25f), ChamberRole.Bifurcacao, 0, R(s.ChamberMin, s.ChamberMax) * 0.95f);
        float side = rnd.NextDouble() < 0.5 ? -1 : 1;
        float angA = Up + side * R(0.8f, 1.05f), angB = Up - side * R(0.8f, 1.05f);
        // branch A: the stone chips, the mining chamber and its dead end
        int a = fork;
        var aChain = new List<int>();
        for (int i = 0; i < aInter; i++) { a = Place(a, angA + R(-0.3f, 0.3f), ChamberRole.Passagem, 1, R(s.ChamberMin, s.ChamberMax)); aChain.Add(a); }
        int mine = Place(a, angA + R(-0.2f, 0.2f), ChamberRole.Mineracao, 1, s.ChamberMax * 1.08f);
        int beco = Place(mine, angA + side * R(0.9f, 1.3f), ChamberRole.Beco, 1, s.ChamberMin * 0.75f);
        // branch B: drips, noise, the lair and the deep passage
        int b = fork;
        var bChain = new List<int>();
        for (int i = 0; i < bInter; i++) { b = Place(b, angB + R(-0.3f, 0.3f), ChamberRole.Passagem, 2, R(s.ChamberMin, s.ChamberMax)); bChain.Add(b); }
        int lair = Place(b, angB + R(-0.2f, 0.2f), ChamberRole.Toca, 2, s.ChamberMax * 1.12f);
        int deep = Place(lair, Up + R(-0.35f, 0.35f), ChamberRole.Funda, 2, s.ChamberMin * 0.9f);
        // side chambers off the inner chambers (never the entrance, the dead end or the deep passage)
        var lats = new List<int>();
        var hosts = new List<int> { fork, mine, lair };
        hosts.AddRange(aChain); hosts.AddRange(bChain);
        for (int i = 0; i < laterals; i++)
        {
            int host = hosts[rnd.Next(hosts.Count)];
            var hc = L.Chambers[host].Center;
            float away = (hc - L.Chambers[0].Center).Angle() + R(-1.2f, 1.2f);
            int lat = Place(host, away, ChamberRole.Lateral, 3, R(s.ChamberMin * 0.8f, s.ChamberMax));
            lats.Add(lat); hosts.Add(lat);
        }

        // pools: the first chamber of the lair's way always has one (the drips are heard from the fork); the others by chance
        int firstB = bChain.Count > 0 ? bChain[0] : lair;
        for (int i = 1; i < L.Chambers.Count; i++)
        {
            var c = L.Chambers[i];
            if (c.Role is ChamberRole.Beco or ChamberRole.Funda or ChamberRole.Mineracao) continue;
            if (i != firstB && rnd.NextDouble() >= s.PoolChance) continue;
            float ang = R(0, 6.28f);
            c.PoolAt = c.Center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * c.Radius * 0.35f;
            c.PoolRadius = c.Radius * R(0.28f, 0.38f);
            L.Drips.Add(c.PoolAt + new Vector2(R(-6, 6), R(-4, 4)));
        }

        // the exit at the entrance's bottom; the spawn a little inside
        var ec = L.Chambers[e];
        L.Exit = ec.Center + new Vector2(0, ec.Radius + 14);
        L.Spawn = ec.Center + new Vector2(0, ec.Radius - 30);

        // the seal at the far side of the deep passage, facing on
        var dc = L.Chambers[deep];
        var dir = (dc.Center - L.Chambers[lair].Center).Normalized();
        L.SealDir = dir;
        L.Seal = dc.Center + dir * (dc.Radius - 14);
        L.Reward = L.Chambers[beco].Center + new Vector2(R(-8, 8), R(-6, 6));

        // the large veins: the first against the mining chamber's far wall, the others in side chambers (or the mining one again)
        var veinRooms = new List<int> { mine };
        veinRooms.AddRange(lats); veinRooms.AddRange(aChain);
        for (int n = 0; n < Math.Max(1, sz.Veins); n++)
        {
            int room = veinRooms[Math.Min(n, veinRooms.Count - 1)];
            var rc = L.Chambers[room];
            float ang = (rc.Center - L.Chambers[fork].Center).Angle() + (n == 0 ? R(-0.4f, 0.4f) : R(-1.4f, 1.4f));
            var at = rc.Center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rc.Radius * (room == mine && n > 0 ? 0.2f : 0.45f);
            L.Veins.Add(new CaveVeinSpot("veio#" + n, at, room));
        }

        // the stone chips: along the way from the fork to the vein, thicker near it
        var path = new List<int> { fork };
        path.AddRange(aChain); path.Add(mine);
        for (int k = 0; k + 1 < path.Count; k++)
        {
            Vector2 p0 = L.Chambers[path[k]].Center, p1 = L.Chambers[path[k + 1]].Center;
            int n = 6 + k * 3;
            for (int i = 0; i < n; i++)
            {
                float t = (i + R(0, 1)) / n;
                if (k == 0 && t < 0.35f) continue; // the fork itself stays clean: the chips start in the mouth of the branch
                var side2 = new Vector2(-(p1 - p0).Y, (p1 - p0).X).Normalized();
                L.Chips.Add(p0.Lerp(p1, t) + side2 * R(-s.TunnelHalf * 0.6f, s.TunnelHalf * 0.6f));
            }
        }
        var mc = L.Chambers[mine];
        for (int i = 0; i < 10; i++) { float ang = R(0, 6.28f); L.Chips.Add(mc.Center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * mc.Radius * R(0.2f, 0.7f)); }

        // the creatures: the first non-bat species in the lair; the bats roost on the lair's way; the rest in side and inner chambers
        var spots = new List<int>(bChain); spots.AddRange(lats);
        if (size != "pequena") spots.AddRange(aChain);
        if (spots.Count == 0) spots.Add(lair);
        int roost = bChain.Count > 0 ? bChain[0] : lair;
        string? lairSpecies = species.FirstOrDefault(id => s.Species.TryGetValue(id, out var d) && d.Attack != "revoada");
        int next = 0;
        foreach (var id in species)
        {
            if (!s.Species.TryGetValue(id, out var d)) continue;
            int room = id == lairSpecies ? lair : d.Attack == "revoada" ? roost : spots[next++ % spots.Count];
            var rc = L.Chambers[room];
            int count = rnd.Next(d.GroupMin, Math.Max(d.GroupMin, d.GroupMax) + 1);
            for (int n = 0; n < count; n++)
            {
                float ang = R(0, 6.28f), dist = rc.Radius * (d.Attack == "revoada" ? R(0.45f, 0.7f) : R(0.1f, 0.45f));
                L.Creatures.Add(new CaveCreatureSpot($"{id}#{n}", id, rc.Center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * dist, room));
            }
        }

        L.Carve(s, deep);
        return L;
    }

    // the floor grid: the chambers' wobbly outlines, the tunnels, the exit's mouth, the sealed passage's stub, the pools
    private void Carve(CaveSettings s, int deep)
    {
        float margin = 80;
        float minX = Chambers.Min(c => c.Center.X - c.Radius * 1.25f) - margin, maxX = Chambers.Max(c => c.Center.X + c.Radius * 1.25f) + margin;
        float minY = Chambers.Min(c => c.Center.Y - c.Radius * 1.25f) - margin, maxY = Math.Max(Chambers.Max(c => c.Center.Y + c.Radius * 1.25f), Exit.Y + 30) + margin;
        GridOrigin = new Vector2(Mathf.Floor(minX / Cell) * Cell, Mathf.Floor(minY / Cell) * Cell);
        W = Mathf.CeilToInt((maxX - GridOrigin.X) / Cell); H = Mathf.CeilToInt((maxY - GridOrigin.Y) / Cell);
        Grid = new byte[W * H];
        Vector2 CellCentre(int x, int y) => GridOrigin + new Vector2((x + 0.5f) * Cell, (y + 0.5f) * Cell);
        void Capsule(Vector2 a, Vector2 b, float half)
        {
            float x0 = Math.Min(a.X, b.X) - half, x1 = Math.Max(a.X, b.X) + half, y0 = Math.Min(a.Y, b.Y) - half, y1 = Math.Max(a.Y, b.Y) + half;
            var c0 = CellOf(new Vector2(x0, y0)); var c1 = CellOf(new Vector2(x1, y1));
            for (int y = Math.Max(0, c0.Y); y <= Math.Min(H - 1, c1.Y); y++)
                for (int x = Math.Max(0, c0.X); x <= Math.Min(W - 1, c1.X); x++)
                {
                    var p = CellCentre(x, y);
                    var ab = b - a; float t = ab.LengthSquared() < 0.01f ? 0 : Mathf.Clamp((p - a).Dot(ab) / ab.LengthSquared(), 0, 1);
                    float wob = half * (1 + 0.15f * Mathf.Sin(t * 9 + a.X * 0.01f));
                    if (p.DistanceTo(a + ab * t) <= wob) Grid[y * W + x] = Floor;
                }
        }
        foreach (var c in Chambers)
        {
            var c0 = CellOf(c.Center - Vector2.One * c.Radius * 1.25f); var c1 = CellOf(c.Center + Vector2.One * c.Radius * 1.25f);
            for (int y = Math.Max(0, c0.Y); y <= Math.Min(H - 1, c1.Y); y++)
                for (int x = Math.Max(0, c0.X); x <= Math.Min(W - 1, c1.X); x++)
                {
                    var v = CellCentre(x, y) - c.Center;
                    if (v.Length() <= c.EdgeAt(v.Angle())) Grid[y * W + x] = Floor;
                }
        }
        foreach (var (a, b) in Links) Capsule(Chambers[a].Center, Chambers[b].Center, s.TunnelHalf);
        Capsule(Chambers[0].Center, Exit + new Vector2(0, 10), s.TunnelHalf * 0.9f); // the way out, where the light comes in
        Capsule(Seal, Seal + SealDir * 40, 14); // the sealed passage's mouth behind the seal
        foreach (var c in Chambers)
        {
            if (c.PoolRadius <= 0) continue;
            var c0 = CellOf(c.PoolAt - Vector2.One * c.PoolRadius); var c1 = CellOf(c.PoolAt + Vector2.One * c.PoolRadius);
            for (int y = Math.Max(0, c0.Y); y <= Math.Min(H - 1, c1.Y); y++)
                for (int x = Math.Max(0, c0.X); x <= Math.Min(W - 1, c1.X); x++)
                {
                    var v = CellCentre(x, y) - c.PoolAt;
                    if (Grid[y * W + x] == Floor && v.Length() <= c.PoolRadius * (1 + 0.15f * Mathf.Sin(v.Angle() * 4 + c.P1))) Grid[y * W + x] = Pool;
                }
        }
    }

    /// <summary>T12: sets the floor grid built elsewhere (the dungeon's plan uses the same grid as a cave).</summary>
    public void SetGrid(Vector2 origin, int w, int h, byte[] grid) { GridOrigin = origin; W = w; H = h; Grid = grid; }

    /// <summary>A fixed hash of the seed and the cave's id (the cave's own random numbers).</summary>
    public static uint Hash(int seed, string id)
    {
        unchecked
        {
            uint h = 2166136261u ^ (uint)seed;
            foreach (char ch in id) { h ^= ch; h *= 16777619u; }
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; h *= 3266489917u; h ^= h >> 16;
            return h;
        }
    }

    /// <summary>
    /// The species of a cave: the first cave's fixed list; the others draw, without repeating, between the size's min and max
    /// (as many as the table has, if fewer), large-only species only in large caves. Fixed by the seed and the id.
    /// </summary>
    public static List<string> SpeciesFor(CaveSettings s, int seed, string caveId, string size, bool first)
    {
        if (first && s.FirstSpecies.Count > 0) return s.FirstSpecies.Where(s.Species.ContainsKey).ToList();
        var sz = s.Size(size);
        var rnd = new Random(unchecked((int)Hash(seed, caveId + "|fauna")));
        var pool = s.Species.Where(kv => kv.Value.Weight > 0 && (!kv.Value.LargeOnly || size == "grande")).OrderBy(kv => kv.Key, StringComparer.Ordinal).ToList();
        int want = Math.Min(pool.Count, rnd.Next(sz.SpeciesMin, Math.Max(sz.SpeciesMin, sz.SpeciesMax) + 1));
        var got = new List<string>();
        while (got.Count < want && pool.Count > 0)
        {
            float total = pool.Sum(kv => kv.Value.Weight), r = (float)rnd.NextDouble() * total;
            int pick = pool.Count - 1;
            for (int i = 0; i < pool.Count; i++) { r -= pool[i].Value.Weight; if (r < 0) { pick = i; break; } }
            got.Add(pool[pick].Key); pool.RemoveAt(pick);
        }
        // the lair needs a fighter: when only bats came, the heaviest-weighted fighter joins
        if (!got.Any(id => s.Species[id].Attack != "revoada") && pool.FirstOrDefault(kv => kv.Value.Attack != "revoada") is { Key: not null } f) got.Insert(0, f.Key);
        return got;
    }
}
