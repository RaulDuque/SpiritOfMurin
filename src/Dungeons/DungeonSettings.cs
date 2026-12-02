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
#pragma warning restore CS1591

    /// <summary>A room's size and place (a default when the file lacks it).</summary>
    public DungeonRoomDef Room(string role) => Rooms.TryGetValue(role, out var r) ? r : new DungeonRoomDef();

    /// <summary>A trap kind by id (a harmless default when missing).</summary>
    public TrapDef Trap(string id) => Traps.TryGetValue(id, out var t) ? t : new TrapDef { Damage = 0 };

    /// <summary>Parses the settings.</summary>
    public static DungeonSettings Parse(string json) => JsonSerializer.Deserialize<DungeonSettings>(json, PlainsGenSettings.Json) ?? new DungeonSettings();

    /// <summary>Loads the settings (defaults when the file is missing).</summary>
    public static DungeonSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new DungeonSettings();

    private static DungeonSettings? _current;
    /// <summary>The loaded settings (read once).</summary>
    public static DungeonSettings Current { get => _current ??= Load(); set => _current = value; }
}
