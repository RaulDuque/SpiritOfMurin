using System.Collections.Generic;
using System.Text.Json;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Caves;

/// <summary>T11: one size of cave: how many chambers, how many species, how many large veins.</summary>
public sealed class CaveSizeDef
{
    /// <summary>Weight among the generated caves.</summary>
    public float Weight { get; set; } = 1;
    /// <summary>Fewest and most chambers.</summary>
    public int ChambersMin { get; set; } = 6;
    /// <summary>Most chambers.</summary>
    public int ChambersMax { get; set; } = 6;
    /// <summary>Fewest and most species living there.</summary>
    public int SpeciesMin { get; set; } = 2;
    /// <summary>Most species.</summary>
    public int SpeciesMax { get; set; } = 3;
    /// <summary>Large veins (the mining chamber gets the first; the side chambers the rest).</summary>
    public int Veins { get; set; } = 1;
    /// <summary>The name shown ("pequena").</summary>
    public string Name { get; set; } = "";
}

/// <summary>T11: a cave creature's numbers (the drawing is the art named by <see cref="Art"/>; the behaviour is <see cref="Creatures.CaveBrain"/>).</summary>
public sealed class CaveSpeciesDef
{
    /// <summary>Name shown on the focus line.</summary>
    public string Name { get; set; } = "";
    /// <summary>The temper on the focus line.</summary>
    public string Temper { get; set; } = "Territorial";
    /// <summary>"arrancada" (a straight dash: badger, bear, cave wolf), "bote" (a short pounce, then back to the wall: spider), "revoada" (bats: fly off at a noise, harmless).</summary>
    public string Attack { get; set; } = "arrancada";
    /// <summary>Art id (<see cref="Elements.CaveFaunaArts"/>).</summary>
    public string Art { get; set; } = "";
    /// <summary>Weight among the species a cave draws.</summary>
    public float Weight { get; set; } = 1;
    /// <summary>True when only large caves may have it.</summary>
    public bool LargeOnly { get; set; }
    /// <summary>How many in a group.</summary>
    public int GroupMin { get; set; } = 1;
    /// <summary>Most in a group.</summary>
    public int GroupMax { get; set; } = 1;
    /// <summary>Level range.</summary>
    public int LevelMin { get; set; } = 4;
    /// <summary>Level range.</summary>
    public int LevelMax { get; set; } = 6;
    /// <summary>Health at its lowest level and per level above it.</summary>
    public float Health { get; set; } = 6;
    /// <summary>Health per level above <see cref="LevelMin"/>.</summary>
    public float HealthPerLevel { get; set; } = 1;
    /// <summary>Damage of its attack (0 = harmless).</summary>
    public float Damage { get; set; } = 2;
    /// <summary>Body radius (px) for the blade and its collision.</summary>
    public float BodyRadius { get; set; } = 7;
    /// <summary>Walking speed (px/s).</summary>
    public float Speed { get; set; } = 40;
    /// <summary>It notices the swordsman this close (px); half with Shift.</summary>
    public float Perceive { get; set; } = 110;
    /// <summary>It starts the warning this close (px).</summary>
    public float Reach { get; set; } = 70;
    /// <summary>How long the warning lasts (s): the body tells it before it goes.</summary>
    public float WarnSeconds { get; set; } = 0.6f;
    /// <summary>Attack speed (px/s) and distance (px).</summary>
    public float AttackSpeed { get; set; } = 220;
    /// <summary>How far the attack goes (px).</summary>
    public float AttackDistance { get; set; } = 80;
    /// <summary>The opening after the attack (s): off balance, turned away.</summary>
    public float RecoverSeconds { get; set; } = 1.1f;
    /// <summary>Extra opening when the attack was parried (s).</summary>
    public float ParriedExtra { get; set; } = 0.6f;
    /// <summary>Wait before the next warning (s).</summary>
    public float Cooldown { get; set; } = 0.8f;
    /// <summary>How far from home (px) it follows before it goes back (leave its range and it lets you go).</summary>
    public float Leash { get; set; } = 170;
    /// <summary>What it gives when it falls (once): item → count.</summary>
    public Dictionary<string, int> Drops { get; set; } = new();
    /// <summary>XP when it falls.</summary>
    public int Xp { get; set; } = 10;
    /// <summary>"revoada" with damage &gt; 0 (2026-12-02, the bat): px beyond the body where a passing flier bites.</summary>
    public float BiteReach { get; set; } = 8;
    /// <summary>"revoada" with damage &gt; 0: seconds between two bites of the same flier (one contact never repeats every frame).</summary>
    public float BiteCooldown { get; set; } = 1.4f;
    /// <summary>Vida the biter regains on a bite that hurt (read before the contact; never above its maximum). 0 = none.</summary>
    public float HealOnBite { get; set; }
    /// <summary>When true, a bite that hurt from a biter already at full Vida makes the swordsman bleed.</summary>
    public bool BleedWhenFull { get; set; }
}

/// <summary>T11: where the mouths go on the Planície.</summary>
public sealed class CavePlacementDef
{
    /// <summary>The first cave (Gruta do Eco): between these distances from the waking spot, in blocks.</summary>
    public float FirstMinChunks { get; set; } = 3;
    /// <summary>Farthest, in blocks.</summary>
    public float FirstMaxChunks { get; set; } = 5;
    /// <summary>The other caves: one cell of this many blocks holds at most one mouth.</summary>
    public int CellChunks { get; set; } = 8;
    /// <summary>Chance a cell has a cave.</summary>
    public float Chance { get; set; } = 0.55f;
    /// <summary>No generated cave closer than this to the waking spot (blocks).</summary>
    public float MinStartChunks { get; set; } = 6;
    /// <summary>Tiles kept clear around the mouth (the rock and the apron in front).</summary>
    public int HalfWidth { get; set; } = 3;
    /// <summary>Gap (tiles) from the creek, a lake, the grove and the wolves' slope.</summary>
    public float Gap { get; set; } = 3;
}

/// <summary>T11: the light inside.</summary>
public sealed class CaveLightDef
{
    /// <summary>The cave's darkness (the tint over everything).</summary>
    public string Tint { get; set; } = "#22242e";
    /// <summary>The swordsman's own light inside: radius (px) and energy.</summary>
    public float PlayerRadius { get; set; } = 140;
    /// <summary>Energy of the swordsman's light.</summary>
    public float PlayerEnergy { get; set; } = 1.0f;
    /// <summary>The daylight at the entrance: radius (px), energy by day and by night.</summary>
    public float EntranceRadius { get; set; } = 190;
    /// <summary>Energy by day.</summary>
    public float EntranceDay { get; set; } = 1.1f;
    /// <summary>Energy at night.</summary>
    public float EntranceNight { get; set; } = 0.18f;
    /// <summary>The glow a creature's eyes give during its warning (radius px, energy).</summary>
    public float WarnGlowRadius { get; set; } = 36;
    /// <summary>Energy of the warning glow.</summary>
    public float WarnGlowEnergy { get; set; } = 0.7f;
}

/// <summary>T11: the torch (an item): how much it adds to the swordsman's light and for how long.</summary>
public sealed class TorchDef
{
    /// <summary>Radius added (px).</summary>
    public float Radius { get; set; } = 110;
    /// <summary>Energy added.</summary>
    public float Energy { get; set; } = 0.5f;
    /// <summary>How long one torch burns (s).</summary>
    public float Seconds { get; set; } = 150;
}

/// <summary>T11: the sounds that guide (drips heard before the pool is seen, the echo).</summary>
public sealed class CaveSoundDef
{
    /// <summary>Seconds between drops of one drip (min, max).</summary>
    public float DripMin { get; set; } = 1.4f;
    /// <summary>Most seconds between drops.</summary>
    public float DripMax { get; set; } = 2.8f;
    /// <summary>A drip is heard this far (px), louder when near.</summary>
    public float DripHear { get; set; } = 420;
    /// <summary>The echo: how loud the repeats are (0 = none).</summary>
    public float Echo { get; set; } = 0.35f;
    /// <summary>A growl from the lair this often (s) while unseen.</summary>
    public float GrowlEvery { get; set; } = 9;
}

/// <summary>
/// T11 — the caves' numbers, from <c>res://assets/data/caverna/caverna.json</c>: where the mouths go, the sizes (chambers,
/// species, veins), the light, the torch, the sounds, the fauna table, the seals, the names and the reward of the dead end.
/// Rules: <c>design/gdd/cavernas.md</c>.
/// </summary>
public sealed class CaveSettings
{
    /// <summary>Default file.</summary>
    public const string DefaultPath = "res://assets/data/caverna/caverna.json";

    /// <summary>Where the mouths go.</summary>
    public CavePlacementDef Placement { get; set; } = new();
    /// <summary>The sizes ("pequena", "media", "grande").</summary>
    public Dictionary<string, CaveSizeDef> Sizes { get; set; } = new();
    /// <summary>The first cave's size.</summary>
    public string FirstSize { get; set; } = "pequena";
    /// <summary>The first cave's species (fixed, in this order: the first is the lair's).</summary>
    public List<string> FirstSpecies { get; set; } = new();
    /// <summary>The first cave's seal.</summary>
    public string FirstSeal { get; set; } = "ki";
    /// <summary>The species, by id.</summary>
    public Dictionary<string, CaveSpeciesDef> Species { get; set; } = new();
    /// <summary>The seals: id → weight ("ki", "desmoronamento", "grade").</summary>
    public Dictionary<string, float> Seals { get; set; } = new();
    /// <summary>The clue each seal leaves (examined): id → text ("{cave}" is the cave's name).</summary>
    public Dictionary<string, string> SealClues { get; set; } = new();
    /// <summary>The names: first words and endings.</summary>
    public List<string> NameHeads { get; set; } = new();
    /// <summary>Endings ("do Eco", "da Pedra Úmida").</summary>
    public List<string> NameTails { get; set; } = new();
    /// <summary>The dead end's reward (once): item → count.</summary>
    public Dictionary<string, int> DeadEndReward { get; set; } = new();
    /// <summary>The light.</summary>
    public CaveLightDef Light { get; set; } = new();
    /// <summary>The torch.</summary>
    public TorchDef Torch { get; set; } = new();
    /// <summary>The sounds.</summary>
    public CaveSoundDef Sound { get; set; } = new();
    /// <summary>The bleeding a bite can leave (2026-12-02, the bat).</summary>
    public Combat.BleedSettings Bleed { get; set; } = new();
    /// <summary>Chamber radius (px): min and max; the mining chamber and the lair are made a bit larger.</summary>
    public float ChamberMin { get; set; } = 70;
    /// <summary>Largest chamber radius (px).</summary>
    public float ChamberMax { get; set; } = 105;
    /// <summary>Tunnel half-width (px) and length between two chambers' edges (min, max).</summary>
    public float TunnelHalf { get; set; } = 22;
    /// <summary>Shortest tunnel (px).</summary>
    public float TunnelMin { get; set; } = 50;
    /// <summary>Longest tunnel (px).</summary>
    public float TunnelMax { get; set; } = 110;
    /// <summary>Chance a chamber (not the entrance) has a shallow pool.</summary>
    public float PoolChance { get; set; } = 0.35f;
    /// <summary>Where the inside is laid, far from the surface (px).</summary>
    public float[] InteriorAt { get; set; } = { 0, 300000 };

    /// <summary>Parses the settings.</summary>
    public static CaveSettings Parse(string json) => JsonSerializer.Deserialize<CaveSettings>(json, PlainsGenSettings.Json) ?? new CaveSettings();

    /// <summary>Loads the settings (defaults when the file is missing).</summary>
    public static CaveSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new CaveSettings();

    private static CaveSettings? _current;
    /// <summary>The settings in use.</summary>
    public static CaveSettings Current { get => _current ??= Load(); set => _current = value; }

    /// <summary>Reads the file again.</summary>
    public static void Reload() => _current = Load();

    /// <summary>A size by id (the first one when unknown).</summary>
    public CaveSizeDef Size(string id) => Sizes.TryGetValue(id, out var s) ? s : new CaveSizeDef();
}
