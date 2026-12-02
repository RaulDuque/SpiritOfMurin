using System.Collections.Generic;
using System.Text.Json;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T19 — the rules of the campfire the player builds (the Fogueira de Pedras), read from
/// <c>assets/data/plains/acampamento.json</c>. The creator's decisions of 2026-12-02: the fire burns for a while and is lit
/// again with firewood (B), the rain puts out only an unsheltered fire (C), taking it down gives the stones back (B), and it
/// may go in caves and dungeons, where the smoke keeps the bats away (C). Every number is here; the code reads it.
/// <b>Where to change it:</b> the JSON file (its <c>_doc</c> explains each key); the defaults below are used when a key is missing.
/// </summary>
public sealed class CampSettings
{
    /// <summary>The data file.</summary>
    public const string DefaultPath = "res://assets/data/plains/acampamento.json";

    /// <summary>The item spent when the fire is confirmed.</summary>
    public string KitItem { get; set; } = "fogueira_pedras";
    /// <summary>Fires the journey may have at once (lit or out).</summary>
    public int MaxFires { get; set; } = 5;
    /// <summary>Least distance (px) between two fires, the clearing's included.</summary>
    public float MinDistanceBetween { get; set; } = 96;
    /// <summary>How far ahead of the feet the preview sits (px).</summary>
    public float PreviewAhead { get; set; } = 22;
    /// <summary>Cooking works up to this distance (px) from a lit fire.</summary>
    public float CookRadius { get; set; } = 48;
    /// <summary>The Planície grounds that take a fire (grass, bank).</summary>
    public List<string> ValidGround { get; set; } = new() { "grass", "bank" };
    /// <summary>The reason shown for each refused ground (water, ford, mud, bushgrass, reed).</summary>
    public Dictionary<string, string> GroundReasons { get; set; } = new();
    /// <summary>Least distance (px) from a standing tree, bamboo or rock.</summary>
    public float TreeClearance { get; set; } = 18;
    /// <summary>Least distance (px) from a marked place (the mat, the clearing's fire, a cave mouth…).</summary>
    public float PlaceClearance { get; set; } = 40;
    /// <summary>Game hours a fire burns once lit or refuelled.</summary>
    public float BurnHours { get; set; } = 24;
    /// <summary>The items that serve as firewood.</summary>
    public List<string> RefuelItems { get; set; } = new() { "galho_rijo", "tora" };
    /// <summary>Units of firewood one refuel takes.</summary>
    public int RefuelCount { get; set; } = 1;
    /// <summary>The rain rule.</summary>
    public RainRule Rain { get; set; } = new();
    /// <summary>What comes back to the bag when the fire is taken down.</summary>
    public Dictionary<string, int> PickupReturns { get; set; } = new() { ["pedra_bruta"] = 4 };
    /// <summary>Caves and dungeons.</summary>
    public CaveRule Caves { get; set; } = new();

    /// <summary>The rain and the fire.</summary>
    public sealed class RainRule
    {
        /// <summary>"sem_abrigo" (the creator's decision C), "nunca" or "chuva_forte" (any fire, sheltered or not).</summary>
        public string Policy { get; set; } = "sem_abrigo";
        /// <summary>Rain (0-1) from which a fire goes out.</summary>
        public float PutsOutFrom { get; set; } = 0.3f;
        /// <summary>A standing tree this close (px) shelters the fire.</summary>
        public float ShelterRadius { get; set; } = 44;
    }

    /// <summary>The fire below ground.</summary>
    public sealed class CaveRule
    {
        /// <summary>True when a fire may go in caves and dungeons.</summary>
        public bool Allowed { get; set; } = true;
        /// <summary>Least distance (px) from the exit (the threshold) and the sealed passage.</summary>
        public float ExitClearance { get; set; } = 48;
        /// <summary>The smoke keeps the bats away up to this distance (px) from a lit fire.</summary>
        public float SmokeRadius { get; set; } = 90;
        /// <summary>Speed (px/s) at which the bats move away.</summary>
        public float FleeSpeed { get; set; } = 70;
    }

    /// <summary>True when the rain may put out a fire with this shelter.</summary>
    public bool RainPutsOut(bool sheltered) => Rain.Policy switch { "nunca" => false, "chuva_forte" => true, _ => !sheltered };

    /// <summary>Parses the JSON (snake_case).</summary>
    public static CampSettings Parse(string json) => JsonSerializer.Deserialize<CampSettings>(json, PlainsGenSettings.Json) ?? new CampSettings();

    /// <summary>Reads the file (the defaults when it is missing).</summary>
    public static CampSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new CampSettings();
}
