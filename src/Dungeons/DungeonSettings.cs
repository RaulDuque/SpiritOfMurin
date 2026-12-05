using System.Collections.Generic;
using System.Text.Json;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Dungeons;

/// <summary>T12: one room's default size and place (relative to the anteroom; x is mirrored by the seed).</summary>
public sealed class DungeonRoomDef
{
    /// <summary>[width, height] in px.</summary>
    public float[] Size { get; set; } = { 200, 160 };
    /// <summary>[x, y] of its centre from the anteroom's centre, px.</summary>
    public float[] At { get; set; } = { 0, 0 };
}

/// <summary>T12: one kind of trap (each key explained in <c>masmorra.json → _doc → traps.&lt;id&gt;</c>).</summary>
public sealed class TrapDef
{
    /// <summary>"placa", "lamina" or "dardo".</summary>
    public string Kind { get; set; } = "placa";
    /// <summary>"ciclo" (repeats by itself), "pisar" (fires when stepped on, re-arms after the pause), "uma_vez" (fires once, spent for good).</summary>
    public string Mode { get; set; } = "ciclo";
    /// <summary>True when [use] during the pause disarms it for good.</summary>
    public bool Disarmable { get; set; }
    /// <summary>The warning (the sign before the damage), s.</summary>
    public float Warn { get; set; } = 0.8f;
    /// <summary>The time it hurts, s.</summary>
    public float Active { get; set; } = 0.4f;
    /// <summary>The safe pause after, s.</summary>
    public float Pause { get; set; } = 1.5f;
    /// <summary>The reach: a plate's struck radius; a blade's or dart's strip length (0 = across the room).</summary>
    public float Reach { get; set; }
    /// <summary>A blade's or dart's strip width, px.</summary>
    public float Width { get; set; } = 16;
    /// <summary>A plate's radius under the foot, px.</summary>
    public float Trigger { get; set; } = 12;
    /// <summary>Damage of one firing (one contact per firing).</summary>
    public float Damage { get; set; } = 2;
    /// <summary>T12b: what a firing does: "dano" (damage, the default), "queda" (drops the swordsman into the pit, no damage) or "empurra" (pushes him along the strip while active, and the damage once).</summary>
    public string Effect { get; set; } = "dano";
    /// <summary>T12b: the push along the strip while active (px/s; "empurra").</summary>
    public float Push { get; set; }
    /// <summary>T12b: the walk's fraction inside the strip while it does not push (shallow water); 0 = no change.</summary>
    public float Slow { get; set; }
}

/// <summary>T12b: the ids a dungeon's memory uses (<c>PlaceState</c>), so each dungeon keeps its own names.</summary>
public sealed class DungeonIds
{
#pragma warning disable CS1591 // each key is explained in the JSON's _doc
    public string Chest { get; set; } = "bau";
    public string Shortcut { get; set; } = "atalho";
    public string Cache { get; set; } = "desvio";
    public string Gate { get; set; } = "";
    public string Laje { get; set; } = "";
    public string Sombra { get; set; } = "";
    public string Sulco { get; set; } = "";
#pragma warning restore CS1591
}

/// <summary>T12b: gate 1, the directional slab in a generated cave (the answers are what the stone shows, never the solution).</summary>
public sealed class SlabGateDef
{
#pragma warning disable CS1591 // each key is explained in masmorra_do_sulco.json → _doc → gates.laje
    public float KiCost { get; set; } = 10;
    public float SideMargin { get; set; } = 6;
    public float Offset { get; set; } = 46;
    public string Inscription { get; set; } = "";
    public Dictionary<string, string> Answers { get; set; } = new();
#pragma warning restore CS1591
    /// <summary>An answer's text ("" when missing).</summary>
    public string Answer(string k) => Answers.TryGetValue(k, out var t) ? t : "";
}

/// <summary>T12b: gate 2, the shadow-clock door in the light shaft.</summary>
public sealed class ShadowGateDef
{
#pragma warning disable CS1591 // each key is explained in masmorra_do_sulco.json → _doc → gates.sombra
    public float[] Marks { get; set; } = { 7, 9.5f, 12, 14.5f, 17 };
    public int DoorMark { get; set; } = 2;
    public float Window { get; set; } = 0.75f;
    public float TipRadius { get; set; } = 12;
    public float DialRadius { get; set; } = 84;
    public float MarkRadius { get; set; } = 52;
    public float ShadowMin { get; set; } = 30;
    public float ShadowMax { get; set; } = 64;
    public float DayStart { get; set; } = 6;
    public float DayEnd { get; set; } = 18;
    public string Inscription { get; set; } = "";
    public Dictionary<string, string> Answers { get; set; } = new();
#pragma warning restore CS1591
    /// <summary>An answer's text ("" when missing).</summary>
    public string Answer(string k) => Answers.TryGetValue(k, out var t) ? t : "";
}

/// <summary>T12b: gate 3, the Ki groove.</summary>
public sealed class GrooveGateDef
{
#pragma warning disable CS1591 // each key is explained in masmorra_do_sulco.json → _doc → gates.sulco
    public float Length { get; set; } = 172;
    public float MouthRadius { get; set; } = 14;
    public float AimDegrees { get; set; } = 15;
    public float Touch { get; set; } = 16;
    public string Inscription { get; set; } = "";
    public Dictionary<string, string> Answers { get; set; } = new();
#pragma warning restore CS1591
    /// <summary>An answer's text ("" when missing).</summary>
    public string Answer(string k) => Answers.TryGetValue(k, out var t) ? t : "";
}

/// <summary>T12b: the three gates of the Masmorra do Sulco.</summary>
public sealed class DungeonGatesDef
{
    /// <summary>Gate 1 (in the cave).</summary>
    public SlabGateDef Laje { get; set; } = new();
    /// <summary>Gate 2 (the light shaft).</summary>
    public ShadowGateDef Sombra { get; set; } = new();
    /// <summary>Gate 3 (the groove room).</summary>
    public GrooveGateDef Sulco { get; set; } = new();
}

/// <summary>T12b: the two watchers that take turns.</summary>
public sealed class WatchersDef
{
#pragma warning disable CS1591 // each key is explained in masmorra_do_sulco.json → _doc → watchers
    public int StrikesPerTurn { get; set; } = 2;
    public float SwapWarn { get; set; } = 1.2f;
    public float PlinthOffset { get; set; } = 72;
    public SentinelDef Sol { get; set; } = new() { Name = "Vigia do Sol" };
    public SentinelDef Lua { get; set; } = new() { Name = "Vigia da Lua" };
#pragma warning restore CS1591
}

/// <summary>
/// T12b: where a dungeon's entrance is searched on the Planície (<c>entrance</c>): rings of cave cells round the clearing,
/// the seal and sizes preferred, the limit, and the mouth made when nothing fits. See <c>PlainsGenerator.ChooseSulcoCave</c>.
/// </summary>
public sealed class DungeonEntranceDef
{
#pragma warning disable CS1591
    public int RingsStart { get; set; } = 0;
    public int RingsMax { get; set; } = 9;
    public List<string> Sizes { get; set; } = new() { "media", "grande" };
    public string Seal { get; set; } = "grade";
    public string FallbackSize { get; set; } = "media";
    public float FallbackFromChunks { get; set; } = 8;
    public float FallbackSpanChunks { get; set; } = 40;
#pragma warning restore CS1591
}

/// <summary>T12b: a page of the Livro given by a dungeon (the fragment's page, or the second realm's clue).</summary>
public sealed class DungeonPageDef
{
#pragma warning disable CS1591 // each key is explained in the JSON's _doc
    public string Name { get; set; } = "";
    public string Where { get; set; } = "";
    public string Full { get; set; } = "";
    public string Partial { get; set; } = "";
    public string Notice { get; set; } = "";
#pragma warning restore CS1591
}

/// <summary>T12: the dungeon's sentinel (the Estátua da Mestra).</summary>
public sealed class SentinelDef
{
#pragma warning disable CS1591 // each key is explained in masmorra.json → _doc → sentinel
    public string Name { get; set; } = "Estátua da Mestra";
    public string Temper { get; set; } = "Guardiã";
    public int Level { get; set; } = 6;
    public float Health { get; set; } = 18;
    public float Damage { get; set; } = 4;
    public float BodyRadius { get; set; } = 12;
    public float Perceive { get; set; } = 120;
    public float Wake { get; set; } = 1.4f;
    public float Speed { get; set; } = 26;
    public float Reach { get; set; } = 58;
    public float ArcDegrees { get; set; } = 150;
    public float Warn { get; set; } = 1.0f;
    public float TrackFraction { get; set; } = 0.6f;
    public float Active { get; set; } = 0.22f;
    public float Recover { get; set; } = 1.5f;
    public float ParriedExtra { get; set; } = 0.9f;
    public float Cooldown { get; set; } = 0.9f;
    public float Leash { get; set; } = 120;
    public string Glow { get; set; } = "#ffcf6a";
    public Dictionary<string, int> Drops { get; set; } = new();
    public int Xp { get; set; } = 60;
#pragma warning restore CS1591
}

/// <summary>T12: a reward given once (coins through the wallet, items by published id).</summary>
public sealed class DungeonReward
{
    /// <summary>Moedas.</summary>
    public int Coins { get; set; }
    /// <summary>Item id → count.</summary>
    public Dictionary<string, int> Items { get; set; } = new();
    /// <summary>The technique a fragment reveals ("" = none).</summary>
    public string Fragment { get; set; } = "";
}

/// <summary>T12: the slab of the Gruta do Eco's deep passage.</summary>
public sealed class SealDef
{
    /// <summary>Cuts that carve the groove's gap.</summary>
    public int CarveStrikes { get; set; } = 2;
    /// <summary>Ki the slab takes per try.</summary>
    public float KiCost { get; set; } = 10;
    /// <summary>How far from the slab's centre (px) counts as "on the cup's side".</summary>
    public float SideMargin { get; set; } = 4;
    /// <summary>The riddle carved on the slab.</summary>
    public string Inscription { get; set; } = "";
}

/// <summary>T12: the dungeon's own light.</summary>
public sealed class DungeonLightDef
{
    /// <summary>True: each room has a brazier.</summary>
    public bool Braziers { get; set; } = true;
    /// <summary>A brazier's light radius, px.</summary>
    public float BrazierRadius { get; set; } = 150;
    /// <summary>A brazier's light energy.</summary>
    public float BrazierEnergy { get; set; } = 0.55f;
    /// <summary>T12b: the light shaft's radius, px.</summary>
    public float ShaftRadius { get; set; } = 170;
    /// <summary>T12b: the shaft's energy at noon.</summary>
    public float ShaftDay { get; set; } = 0.85f;
    /// <summary>T12b: the shaft's energy by night.</summary>
    public float ShaftNight { get; set; } = 0.18f;
}

/// <summary>
/// T12 — the treasure dungeons' numbers (<c>assets/data/masmorra/masmorra.json</c>; each key explained in its <c>_doc</c>):
/// the plan, the traps, the sentinel, the chest, the detour's glint, the Gruta do Eco's slab, the light and the rooms' words.
/// </summary>
public sealed class DungeonSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/masmorra/masmorra.json";
#pragma warning disable CS1591 // each key is explained in the JSON's _doc
    public int RoomsMin { get; set; } = 6;
    public int RoomsMax { get; set; } = 7;
    public float Jitter { get; set; } = 18;
    public float SizeJitter { get; set; } = 0.1f;
    public float CorridorHalf { get; set; } = 22;
    public Dictionary<string, DungeonRoomDef> Rooms { get; set; } = new();
    public int PlatesMin { get; set; } = 4;
    public int PlatesMax { get; set; } = 6;
    public int GalleryStripsMin { get; set; } = 2;
    public int GalleryStripsMax { get; set; } = 3;
    public float GalleryDartChance { get; set; } = 0.4f;
    public Dictionary<string, TrapDef> Traps { get; set; } = new();
    public SentinelDef Sentinel { get; set; } = new();
    public DungeonReward Treasure { get; set; } = new();
    public DungeonReward DetourCache { get; set; } = new();
    public SealDef Seal { get; set; } = new();
    public DungeonLightDef Light { get; set; } = new();
    public Dictionary<string, string> RoomWords { get; set; } = new();
    // T12b
    public string Plan { get; set; } = "eco";
    public float ClimbHalf { get; set; } = 12;
    public float[] Landing { get; set; } = { 90, 34 };
    public float VaporRowsStep { get; set; } = 30;
    public float VaporColsStep { get; set; } = 35;
    public float[] VaporWave { get; set; } = { 0.55f, 0.45f };
    public float FlagSize { get; set; } = 32;
    public WatchersDef Watchers { get; set; } = new();
    public DungeonGatesDef Gates { get; set; } = new();
    public DungeonPageDef FragmentPage { get; set; } = new();
    public DungeonPageDef StarsPage { get; set; } = new();
    public DungeonIds Ids { get; set; } = new();
    public DungeonEntranceDef Entrance { get; set; } = new();
#pragma warning restore CS1591

    /// <summary>A room's size and place (a default when the file lacks it).</summary>
    public DungeonRoomDef Room(string role) => Rooms.TryGetValue(role, out var r) ? r : new DungeonRoomDef();

    /// <summary>A trap kind by id (a harmless default when missing).</summary>
    public TrapDef Trap(string id) => Traps.TryGetValue(id, out var t) ? t : new TrapDef { Damage = 0 };

    /// <summary>Parses the settings.</summary>
    public static DungeonSettings Parse(string json) => JsonSerializer.Deserialize<DungeonSettings>(json, PlainsGenSettings.Json) ?? new DungeonSettings();

    /// <summary>Loads the settings (defaults when the file is missing).</summary>
    public static DungeonSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new DungeonSettings();

    /// <summary>T12b: the data file of a dungeon: <c>assets/data/masmorra/&lt;id&gt;.json</c> when it exists, else <c>masmorra.json</c>.</summary>
    public static string PathFor(string placeId)
    {
        string own = $"res://assets/data/masmorra/{placeId}.json";
        return Godot.FileAccess.FileExists(own) ? own : DefaultPath;
    }

    private static DungeonSettings? _current;
    /// <summary>The loaded settings (read once).</summary>
    public static DungeonSettings Current { get => _current ??= Load(); set => _current = value; }
}
