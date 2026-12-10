using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SpiritOfMurin.Plains;

/// <summary>Per-tile chances (0-1) of each object in one habitat.</summary>
public sealed class HabitatChances
{
    /// <summary>Flint lying on the ground.</summary>
    public float Flint { get; set; }
    /// <summary>A hard branch lying on the ground.</summary>
    public float Branch { get; set; }
    /// <summary>A pine tree.</summary>
    public float Pine { get; set; }
    /// <summary>A reserved pine roll slot that keeps later habitat rolls stable while pine spawning is disabled.</summary>
    public float PineSuppressionSlot { get; set; }
    /// <summary>A lone boulder (may carry a herb beside it).</summary>
    public float Boulder { get; set; }
    /// <summary>A bush.</summary>
    public float Bush { get; set; }
    /// <summary>A rabbit burrow, with its rabbit.</summary>
    public float Burrow { get; set; }
    /// <summary>A patch of earth the boar rooted up (may carry a bitter root).</summary>
    public float Rooted { get; set; }
    /// <summary>A boar's home spot.</summary>
    public float Boar { get; set; }
    /// <summary>
    /// A bamboo clump (pedido 14, Entrega 5): rolled apart, only on tiles that got nothing from the other kinds,
    /// so adding bamboo never moves what a seed already had.
    /// </summary>
    public float Bamboo { get; set; }
}

/// <summary>
/// T08e: the Bosque do Orvalho, read from <c>plains_worldgen.json</c> → <c>grove</c> (each key explained in its <c>_doc</c>).
/// Distances in tiles; chances per tile (0-1).
/// </summary>
public sealed class GroveSettings
{
    /// <summary>The preferred direction from the waking spot (degrees, 0 = east, 90 = south).</summary>
    public float Angle { get; set; } = 100;
    /// <summary>Nearest distance of the grove's centre from the waking spot.</summary>
    public float DistanceMin { get; set; } = 22;
    /// <summary>Farthest distance tried.</summary>
    public float DistanceMax { get; set; } = 40;
    /// <summary>The grove's radius.</summary>
    public float Radius { get; set; } = 7;
    /// <summary>The open pasture in the middle (no trees).</summary>
    public float PastureRadius { get; set; } = 3.2f;
    /// <summary>Tiles around the grove that must be free of the fixed places (the clearing, burrows, the boar's mud, the dens).</summary>
    public float ClearMargin { get; set; } = 2;
    /// <summary>Chance of a tree on a ring tile (between the pasture and the edge).</summary>
    public float TreeChance { get; set; } = 0.5f;
    /// <summary>Two grove trees are never closer than this (gaps between the crowns).</summary>
    public float TreeSpacing { get; set; } = 2.6f;
    /// <summary>Chance of dew flowers on a free tile (three times this by the entrance).</summary>
    public float FlowerChance { get; set; } = 0.16f;
    /// <summary>Chance of a bush on a free ring tile.</summary>
    public float BushChance { get; set; } = 0.06f;
    /// <summary>Chance of a boulder on a free ring tile.</summary>
    public float BoulderChance { get; set; } = 0.025f;
    /// <summary>The ancient tree at the entrance (an element id from <c>assets/data/elements</c>).</summary>
    public string AncientTree { get; set; } = "salgueiro_anciaos";
    /// <summary>False: no grove (and no herd).</summary>
    public bool Enabled { get; set; } = true;
}

/// <summary>
/// T08f: the Encosta Cinzenta, the wolves' territory, read from <c>plains_worldgen.json</c> → <c>wolf_den</c>.
/// Distances in tiles; chances per tile (0-1).
/// </summary>
public sealed class DenSettings
{
    /// <summary>False: no territory (and no pack).</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>The preferred direction from the waking spot (degrees, 0 = east, 90 = south).</summary>
    public float Angle { get; set; } = 250;
    /// <summary>Nearest distance of the den from the waking spot.</summary>
    public float DistanceMin { get; set; } = 30;
    /// <summary>Farthest distance tried.</summary>
    public float DistanceMax { get; set; } = 54;
    /// <summary>The territory's radius.</summary>
    public float Radius { get; set; } = 6;
    /// <summary>Tiles around it that must be free of the fixed places.</summary>
    public float ClearMargin { get; set; } = 2;
    /// <summary>Chance of a rock on a tile of the slope.</summary>
    public float RockChance { get; set; } = 0.14f;
    /// <summary>Chance of a pine on a tile of the slope (few and apart).</summary>
    public float TreeChance { get; set; } = 0.18f;
    /// <summary>Chance of old bones on a free tile (three times this by the entrance).</summary>
    public float BonesChance { get; set; } = 0.06f;
    /// <summary>Length (tiles) of the trail of prints coming in at the entrance.</summary>
    public float TrailTiles { get; set; } = 6;
}

/// <summary>
/// The Planície generation rules, read from <c>res://assets/data/plains/plains_worldgen.json</c>
/// (snake_case keys: this class is the wire-format boundary). Distances are in 32 px tiles.
/// </summary>
public sealed class PlainsGenSettings
{
    /// <summary>Default path of the data file.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_worldgen.json";

    /// <summary>Coins in the pouch by the meditation mat (pedido 13).</summary>
    public int CoinPouchAmount { get; set; } = 25;

    /// <summary>Side of a chunk in tiles.</summary>
    public int ChunkTiles { get; set; } = 16;
    /// <summary>Tile size in pixels.</summary>
    public int TileSize { get; set; } = 32;
    /// <summary>Chunks loaded around the player's chunk (Chebyshev distance).</summary>
    public int LoadRadius { get; set; } = 2;
    /// <summary>Chunks farther than this from the player's chunk are freed.</summary>
    public int UnloadRadius { get; set; } = 3;
    /// <summary>Radius of the empty waking clearing, in tiles.</summary>
    public float ClearingRadius { get; set; } = 3.5f;
    /// <summary>Radius of the open starting meadow; independent of the clearance used to place caves and landmarks.</summary>
    public float StartMeadowRadius { get; set; } = 12f;
    /// <summary>How far east of the start the creek runs, in tiles.</summary>
    public float CreekOffset { get; set; } = 7f;
    /// <summary>Half width of the creek water, in tiles.</summary>
    public float CreekHalfWidth { get; set; } = 1.4f;

    /// <summary>Multiplier for the average channel width outside the clearing.</summary>
    public float CreekWidthMultiplier { get; set; } = 2.5f;

    /// <summary>Half-width variation in tiles and distance between successive wide stretches.</summary>
    public float CreekWidthVariation { get; set; } = 0.95f;
    public float CreekReachLength { get; set; } = 72f;

    /// <summary>Width of the walkable bank shelf in tiles and current speed in rapids in px/s.</summary>
    public float CreekShallowShelf { get; set; } = 0.92f;
    public float CreekRapidSpeed { get; set; } = 28.0f;
    /// <summary>Width of the bank on each side of the water, in tiles.</summary>
    public float BankWidth { get; set; } = 2.5f;
    /// <summary>Amplitude of the creek's long meander, in tiles.</summary>
    public float CreekMeander1 { get; set; } = 5.5f;
    /// <summary>Frequency of the long meander (per tile).</summary>
    public float CreekFreq1 { get; set; } = 0.05f;
    /// <summary>Amplitude of the short meander, in tiles.</summary>
    public float CreekMeander2 { get; set; } = 2.2f;
    /// <summary>Frequency of the short meander (per tile).</summary>
    public float CreekFreq2 { get; set; } = 0.14f;
    /// <summary>Distance between fords along the creek, in tiles.</summary>
    public int FordSpacing { get; set; } = 28;
    /// <summary>Length of each ford, in tiles.</summary>
    public int FordLength { get; set; } = 3;
    /// <summary>Frequency of the habitat noise.</summary>
    public float HabitatScale { get; set; } = 0.07f;
    /// <summary>Low-frequency noise scale for broad open meadows and wooded patches.</summary>
    public float MeadowMaskScale { get; set; } = 0.025f;
    /// <summary>Noise threshold above which grass belongs to an open meadow.</summary>
    public float MeadowMaskThreshold { get; set; } = 0.55f;
    /// <summary>Multiplier for pine chance inside open meadows.</summary>
    public float MeadowTreeChanceMultiplier { get; set; } = 0.02f;
    /// <summary>Multiplier for pine chance in wooded grass outside meadows.</summary>
    public float WoodTreeChanceMultiplier { get; set; } = 1.5f;
    /// <summary>Noise value above which a tile is mud.</summary>
    public float MudThreshold { get; set; } = 0.74f;
    /// <summary>Noise value above which a tile is bush field.</summary>
    public float BushThreshold { get; set; } = 0.65f;
    /// <summary>Minimum distance of the guaranteed habitats from the start, in tiles.</summary>
    public float AnchorDistanceMin { get; set; } = 21f;
    /// <summary>Maximum distance of the guaranteed habitats from the start, in tiles.</summary>
    public float AnchorDistanceMax { get; set; } = 27f;
    /// <summary>Radius of the guaranteed habitat blobs, in tiles.</summary>
    public float AnchorRadius { get; set; } = 6.5f;
    /// <summary>Direction of the guaranteed bush field (degrees; 0 = east, 90 = south).</summary>
    public float BushAnchorAngle { get; set; } = 215f;
    /// <summary>Direction of the guaranteed mud (degrees; 0 = east, 90 = south).</summary>
    public float MudAnchorAngle { get; set; } = 145f;
    /// <summary>Seeded variation of both anchor angles, ± degrees.</summary>
    public float AnchorAngleJitter { get; set; } = 20f;
    /// <summary>Object chances per habitat: keys bank, grass, bushes, mud.</summary>
    public Dictionary<string, HabitatChances> PerHabitat { get; set; } = new();
    /// <summary>Chance of a Grama Sangue-de-Coelho beside each boulder.</summary>
    public float HerbNearBoulder { get; set; } = 0.75f;
    /// <summary>T08a: chance of a pheasant flock on an empty grass tile beside the bushy ground (Campos das Tocas).</summary>
    public float PheasantFlockChance { get; set; }
    /// <summary>T08b: chance of a hot stone with a viper on a free tile of the bank or the grass beside it (its own roll).</summary>
    public float ViperStoneChance { get; set; }
    /// <summary>T08b: the drawn vipers keep at least this many tiles from the waking spot (no venom right by the clearing).</summary>
    public float ViperMinStartTiles { get; set; } = 8;
    /// <summary>T08b: chance of a turtle on a free tile of the bank (its own roll).</summary>
    public float TurtleChance { get; set; }
    /// <summary>T08c: chance of a tuft with a Gafanhoto-Lâmina on a free tile of the bushes' tall grass (its own roll).</summary>
    public float GrasshopperChance { get; set; }
    /// <summary>T08c: the drawn grasshoppers keep at least this many tiles from the waking spot.</summary>
    public float GrasshopperMinStartTiles { get; set; } = 9;
    /// <summary>T08e: the Bosque do Orvalho (where it goes, its trees, flowers and pastures).</summary>
    public GroveSettings Grove { get; set; } = new();
    /// <summary>T08f: the Encosta Cinzenta, the wolves' territory.</summary>
    public DenSettings WolfDen { get; set; } = new();
    /// <summary>T09: the lakes (one cell of chunks holds at most one).</summary>
    public LakeSettings Lakes { get; set; } = new();
    /// <summary>T08g: chance of a hawk's hunting territory centred on an open grass tile (its own roll).</summary>
    public float HawkChance { get; set; }
    /// <summary>T08g: two territories are never closer than this (tiles).</summary>
    public float HawkSpacingTiles { get; set; } = 18;
    /// <summary>T08g: the drawn territories keep at least this many tiles from the waking spot.</summary>
    public float HawkMinStartTiles { get; set; } = 10;
    /// <summary>T08d: chance of a fox's den on an open grass tile beside the bushes (its own roll).</summary>
    public float FoxChance { get; set; }
    /// <summary>T08d: two dens are never closer than this (tiles): the limit of foxes near each other.</summary>
    public float FoxSpacingTiles { get; set; } = 10;
    /// <summary>T08d: the drawn dens keep at least this many tiles from the waking spot.</summary>
    public float FoxMinStartTiles { get; set; } = 10;
    /// <summary>
    /// Espaçamento dos animais (2026-12-01): cada coelho, javali, bando de faisões, víbora, tartaruga e gafanhoto sorteia o
    /// seu raio entre o mínimo e o máximo (ladrilhos) e só nasce se nenhum outro animal de prioridade maior estiver dentro
    /// dele. Raios variados deixam vazios e grupos esparsos, sem áreas lotadas. 0 no máximo desliga a regra.
    /// </summary>
    public float AnimalSpacingMinTiles { get; set; } = 2f;
    /// <summary>O maior raio sorteado do espaçamento dos animais (ladrilhos); veja <see cref="AnimalSpacingMinTiles"/>.</summary>
    public float AnimalSpacingMaxTiles { get; set; } = 5f;
    /// <summary>Chance of a Raiz Amarga in each rooted patch.</summary>
    public float RootInRooted { get; set; } = 0.8f;
    /// <summary>Chance that an animal away from the start leaves a trail of prints.</summary>
    public float TrailChance { get; set; } = 0.6f;
    /// <summary>Shortest random trail, in tiles.</summary>
    public float TrailMinTiles { get; set; } = 4f;
    /// <summary>Longest random trail, in tiles.</summary>
    public float TrailMaxTiles { get; set; } = 7f;
    /// <summary>Pixels between prints.</summary>
    public float TrailSpacing { get; set; } = 22f;

    /// <summary>The JSON options for the data files: snake_case keys, comments and a "_doc" block ignored.</summary>
    public static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        ReadCommentHandling = JsonCommentHandling.Skip,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>Parses settings from JSON text.</summary>
    public static PlainsGenSettings Parse(string json) => JsonSerializer.Deserialize<PlainsGenSettings>(json, Json) ?? new PlainsGenSettings();

    /// <summary>Loads settings from a Godot path (res:// or user://).</summary>
    public static PlainsGenSettings Load(string path = DefaultPath) => Parse(Godot.FileAccess.GetFileAsString(path));

    /// <summary>The chances for a habitat, or zero chances when the data file leaves it out.</summary>
    public HabitatChances For(Habitat h) => PerHabitat.TryGetValue(h switch
    {
        Habitat.Bank => "bank", Habitat.Bushes => "bushes", Habitat.Mud => "mud", _ => "grass",
    }, out var c) ? c : new HabitatChances();
}