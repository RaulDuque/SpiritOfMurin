using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Items;
using SpiritOfMurin.Progression;
using SpiritOfMurin.Save;
using SpiritOfMurin.Audio;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Vale;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    // ------------------------------------------------------------------ map (campaign delivery 3)

    /// <summary>Chunks the swordsman has entered (the map shows only these). Saved with the journey.</summary>
    public HashSet<Vector2I> Explored { get; } = new();
    /// <summary>Animals seen (within <c>seen_radius</c>) or whose trail was examined (T07): the map shows only these boars.</summary>
    public HashSet<string> SeenAnimals { get; } = new();
    /// <inheritdoc />
    private readonly List<Vector2> _plainsMapMarkers = new();
    private readonly List<Vector2> _villageMapMarkers = new();
    public List<Vector2> MapMarkers => InVillageRoom ? _villageMapMarkers : _plainsMapMarkers;
    /// <inheritdoc />
    public Vector2 MapPlayer => Player.GlobalPosition;
    /// <inheritdoc />
    public Vector2 MapFacing => Player.Facing;
    /// <inheritdoc />
    public string MapTitle => InVillageRoom ? "Cais da Lanterna" : InCave ? $"{Cave!.CaveName} · {(Cave is SpiritOfMurin.Dungeons.DungeonWorld ? "salas descobertas" : "câmaras descobertas")}" : $"Planície Verdejante · semente {SeedInUse}";
    /// <inheritdoc />
    public string MapLegend => "Chão: relva · areia: margem · azul: água e vau · marrom: lamaçal · verde-escuro: arbustos";
    /// <inheritdoc />
    public IReadOnlyList<MapIcon> LegendIcons => _legendIcons ??= new[] { MapIcon.Player, MapIcon.Campfire, MapIcon.Mat, MapIcon.Burrow, MapIcon.Boar, MapIcon.Herb, MapIcon.Coins, MapIcon.Vein, MapIcon.Cave, MapIcon.Village, MapIcon.Marker, MapIcon.Clue }
        .Where(i => i switch { MapIcon.Burrow => HudSettings.Current.MapIcons.Dens, MapIcon.Herb => HudSettings.Current.MapIcons.Herbs, _ => true }).ToArray(); // T13: no legend line for a picture the map does not draw
    private MapIcon[]? _legendIcons;
    /// <inheritdoc />
    public string MapWhere
    {
        get
        {
            if (Laboratory) return "Laboratório de testes";
            if (InVillageRoom) return "No Cais da Lanterna.";
            if (InCave) return CaveWhere(); // T11
            Vector2 p = Player.GlobalPosition, home = Gen.StartPixel;
            int steps = Mathf.RoundToInt(p.DistanceTo(home) / Gen.Settings.TileSize);
            string from = steps < 6 ? "Na clareira onde você acordou" : $"A {steps} passos a {Compass(p - home)} da clareira";
            string ground = TileUnder(p) switch { TileKind.Water => "na água", TileKind.Ford => "no vau do riacho", TileKind.Bank => "na margem do riacho", TileKind.Mud => "no lamaçal", TileKind.BushGrass => "entre arbustos", _ => "na relva" };
            return $"Planície Verdejante. {from}, {ground}, olhando para {Compass(Player.Facing)}.";
        }
    }
    /// <inheritdoc />
    public IReadOnlyList<MapNote> MapNotes => Clues.Select(c => new MapNote("Pista", c.Text, false,
        c.At.Length == 2 ? new Vector2(c.At[0], c.At[1]) : null, c.Toward.Length == 2 ? new Vector2(c.Toward[0], c.Toward[1]) : null, true)).ToList();
    /// <summary>Clues found in the Planície (saved with the journey).</summary>
    public List<Clue> Clues { get; } = new();

    /// <summary>Notes a clue in the map's notebook (one per id; an id seen again moves to the end with the new words).</summary>
    public void AddClue(string id, string text, Vector2 at, Vector2? toward = null)
    {
        Clues.RemoveAll(c => c.Id == id);
        Clues.Add(new Clue { Id = id, Text = text, At = new[] { at.X, at.Y }, Toward = toward is { } t ? new[] { t.X, t.Y } : System.Array.Empty<float>() });
    }

    private TileKind TileUnder(Vector2 p)
    {
        int n = Gen.Settings.ChunkTiles, ts = Gen.Settings.TileSize;
        var c = Gen.ChunkOfPixel(p);
        if (!_mapChunks.TryGetValue(c, out var data)) _mapChunks[c] = data = Gen.GenerateChunk(c);
        int lx = Mathf.Clamp(Mathf.FloorToInt(p.X / ts) - c.X * n, 0, n - 1), ly = Mathf.Clamp(Mathf.FloorToInt(p.Y / ts) - c.Y * n, 0, n - 1);
        return data[lx, ly];
    }

    private readonly Dictionary<Vector2I, ImageTexture> _mapTex = new();
    /// <summary>The pause menu and the map.</summary>
    public GamePanels Panels { get; private set; } = null!;
    private readonly Dictionary<Vector2I, ChunkData> _mapChunks = new();

    private static Color TileColor(TileKind k) => k switch
    {
        TileKind.Water => new Color("#5f8a8a"), TileKind.Ford => new Color("#86a8a0"), TileKind.Bank => new Color("#c4b48a"),
        TileKind.Mud => new Color("#8a6f4c"), TileKind.BushGrass => new Color("#6f8a55"), _ => new Color("#a8ae7e"),
    };

    /// <inheritdoc />
    public void DrawMap(MapView v)
    {
        if (InVillageRoom) { DrawVillageRoomMap(v); return; }
        if (InCave) { DrawCaveMap(v); return; } // T11: below, the cave's own map
        int n = Gen.Settings.ChunkTiles, ts = Gen.Settings.TileSize;
        foreach (var c in Explored)
        {
            if (!_mapTex.TryGetValue(c, out var tex))
            {
                if (!_mapChunks.TryGetValue(c, out var data)) _mapChunks[c] = data = Gen.GenerateChunk(c);
                var img = Image.CreateEmpty(n, n, false, Image.Format.Rgba8);
                for (int ly = 0; ly < n; ly++)
                    for (int lx = 0; lx < n; lx++)
                    {
                        var k = data[lx, ly];
                        var col = TileColor(k);
                        // T09: a lake has its own blue on the map and the minimap (plains_worldgen.json → lakes → map_deep / map_shallow)
                        if (k is TileKind.Water or TileKind.Ford && Gen.LakeAt(c.X * n + lx, c.Y * n + ly) is { } seen)
                        {
                            col = new Color(k == TileKind.Water ? Gen.Settings.Lakes.MapDeep : Gen.Settings.Lakes.MapShallow);
                            if (seen.Generation==3)
                                _basinLabels.TryAdd(seen.Id,(new Vector2((c.X*n+lx+.5f)*ts,(c.Y*n+ly+.5f)*ts),seen.MapLabel));
                            else _mapLakes.Add(seen.Id); // T13: a lake whose water you have seen shows whole on the map
                        }
                        img.SetPixel(lx, ly, col);
                    }
                _mapTex[c] = tex = ImageTexture.CreateFromImage(img);
            }
            v.WorldTexture(new Vector2(c.X * n * ts, c.Y * n * ts), new Vector2(n * ts, n * ts), tex);
        }
        DrawSeenLakes(v, n, ts);
        var shown = HudSettings.Current.MapIcons; // T13: the dens and the herbs have no picture unless plains_hud.json → map_icons asks
        foreach (var c in Explored)
            foreach (var f in _mapChunks[c].Features)
                switch (f.Kind)
                {
                    // each kind of place has its own picture (pedido 14.2; drawn in Game/MapIcons.cs)
                    case FeatureKind.Campfire: v.WorldIcon(f.Position, MapIcon.Campfire); break;
                    case FeatureKind.MeditationMat: v.WorldIcon(f.Position, MapIcon.Mat); break;
                    case FeatureKind.Burrow: if (shown.Dens) v.WorldIcon(f.Position, MapIcon.Burrow); break;
                    case FeatureKind.Boar: if (BoarOnMap(f)) v.WorldIcon(f.Position, MapIcon.Boar); break;
                    case FeatureKind.Herb: if (shown.Herbs && !World.State.IsCollected(f.Id)) v.WorldIcon(f.Position, MapIcon.Herb); break;
                    case FeatureKind.CoinPouch: if (!World.State.IsCollected(f.Id)) v.WorldIcon(f.Position, MapIcon.Coins); break;
                }
        DrawDigMap(v); // T10: the veins uncovered (only the confirmed ones)
        DrawCaveMouths(v); // T11: the mouths found, with their names
        DrawPlacedFires(v); // T19: the fires you built
        DrawCreekTrailMap(v);
        DrawVillageMap(v); // T15: the Cais da Lanterna, once found
        v.WorldLabel(Gen.StartPixel + new Vector2(0, -40), Laboratory ? "origem" : "clareira", MapView.Ink);
        // T09: the lakes get their name; T13: once any of their water is on the map (a vast lake's middle is rarely walked),
        // over the north shore, with the size class's name ("lago grande", "lago vasto")
        foreach (var label in _basinLabels.Values) v.WorldLabel(label.Point,label.Text,MapView.Ink);
        foreach (var id in _mapLakes)
            if (Gen.LakeById(id) is { } lake)
                v.WorldLabel(lake.CentrePixel(ts) + new Vector2(0, -lake.EdgeAt(-Mathf.Pi / 2) * ts - 20), lake.MapLabel, MapView.Ink);
    }

    // T13: the lakes seen, in the chunks you never walked: only their water (the land stays blank), so a big lake you saw
    // from one shore shows its whole outline; built once per chunk, from the lake's own shape (no chunk is generated)
    private readonly Dictionary<string,(Vector2 Point,string Text)> _basinLabels = new();
    private readonly HashSet<string> _mapLakes = new();
    private readonly Dictionary<Vector2I, ImageTexture?> _mapLakeTex = new();
    private void DrawSeenLakes(MapView v, int n, int ts)
    {
        if (Gen.HasBasins) return;
        var deep = new Color(Gen.Settings.Lakes.MapDeep);
        var shallow = new Color(Gen.Settings.Lakes.MapShallow);
        foreach (var id in _mapLakes)
        {
            if (Gen.LakeById(id) is not { } lake) continue;
            // V3 uses only the actual explored-chunk textures, including its islands.
            if (lake.Generation == PlainsGenerator.BasinGeneration) continue;
            float r = lake.Reach;
            var c0 = Gen.ChunkOfTile(Mathf.FloorToInt(lake.Centre.X - r), Mathf.FloorToInt(lake.Centre.Y - r));
            var c1 = Gen.ChunkOfTile(Mathf.FloorToInt(lake.Centre.X + r), Mathf.FloorToInt(lake.Centre.Y + r));
            for (int cy = c0.Y; cy <= c1.Y; cy++)
                for (int cx = c0.X; cx <= c1.X; cx++)
                {
                    var c = new Vector2I(cx, cy);
                    if (Explored.Contains(c)) continue;
                    if (!_mapLakeTex.TryGetValue(c, out var tex))
                    {
                        Image? img = null;
                        for (int ly = 0; ly < n; ly++)
                            for (int lx = 0; lx < n; lx++)
                            {
                                var d = lake.DepthAt(c.X * n + lx, c.Y * n + ly);
                                if (d is not (WaterDepth.Deep or WaterDepth.Shallow)) continue;
                                img ??= Image.CreateEmpty(n, n, false, Image.Format.Rgba8);
                                img.SetPixel(lx, ly, d == WaterDepth.Deep ? deep : shallow);
                            }
                        _mapLakeTex[c] = tex = img == null ? null : ImageTexture.CreateFromImage(img);
                    }
                    if (tex != null) v.WorldTexture(new Vector2(c.X * n * ts, c.Y * n * ts), new Vector2(n * ts, n * ts), tex);
                }
        }
    }

    /// <summary>True when the boar of <paramref name="f"/> shows on the map (T07): seen or tracked, and still alive.</summary>
    public bool BoarOnMap(Feature f)
    {
        string id = PlainsGenerator.CreatureIdOf(f);
        return (SeenAnimals.Contains(id) || World.State.IsTrailExamined($"trail@{f.Tile.X},{f.Tile.Y}")) && World.State.CarcassAt(id) == null;
    }

    /// <summary>The map zoom when it opens.</summary>
    public const float MapZoomDefault = 0.12f;

    /// <summary>A direction in words (8 points, screen y down).</summary>
    public static string Compass(Vector2 d)
    {
        string[] names = { "o leste", "o sudeste", "o sul", "o sudoeste", "o oeste", "o noroeste", "o norte", "o nordeste" };
        int i = Mathf.PosMod(Mathf.RoundToInt(d.Angle() / (Mathf.Pi / 4)), 8);
        return names[i];
    }

}
