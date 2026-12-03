using System.Collections.Generic;
using System.Text.Json;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Maestria e travessias (atelier 04): the Planície's two optional crossings, read from
/// <c>assets/data/plains/plains_travessias.json</c>. Every number is there (its <c>_doc</c> explains each key); the defaults
/// below are used when a key is missing.
/// </summary>
public sealed class CrossingSettings
{
    /// <summary>The data file.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_travessias.json";

    /// <summary>Tiles of clean grass kept around each place.</summary>
    public int ClearMargin { get; set; } = 2;
    /// <summary>Px from the gap's centre where the first arrival gives the hint and the clue.</summary>
    public float HintRadius { get; set; } = 120;
    /// <summary>Said when a step ends inside the gap.</summary>
    public string FallText { get; set; } = "";
    /// <summary>Said with the fall when the weakened step cannot reach.</summary>
    public string ShortText { get; set; } = "";
    /// <summary>The Fragmento de Ki on the escarpment.</summary>
    public FragmentDef Fragment { get; set; } = new();
    /// <summary>The crossings, in the order they are placed (the training one first).</summary>
    public List<CrossingDef> Crossings { get; set; } = new();

    /// <summary>The crossing by id, or null.</summary>
    public CrossingDef? Get(string id) => Crossings.Find(c => c.Id == id);

    /// <summary>Parses the JSON (snake_case).</summary>
    public static CrossingSettings Parse(string json) => JsonSerializer.Deserialize<CrossingSettings>(json, PlainsGenSettings.Json) ?? new CrossingSettings();

    /// <summary>Loads the data from a Godot path (missing file: no crossings).</summary>
    public static CrossingSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new CrossingSettings();
}

/// <summary>The Fragmento de Ki: a lasting rise of the Ki ceiling, taken once per journey.</summary>
public sealed class FragmentDef
{
    /// <summary>Stable id (kept among the journey's collected things).</summary>
    public string Id { get; set; } = "fragmento_ki_escarpa";
    /// <summary>Name shown.</summary>
    public string Name { get; set; } = "Fragmento de Ki";
    /// <summary>Ki ceiling added for good.</summary>
    public float MaxKi { get; set; } = 10;
    /// <summary>Said when taken ({ki} = the amount).</summary>
    public string Taken { get; set; } = "";
    /// <summary>The Livro's page name.</summary>
    public string Page { get; set; } = "Fragmento de Ki";
}

/// <summary>One crossing: its footprint, the gap, the walls, the high ground and its way down, the marks and the texts.</summary>
public sealed class CrossingDef
{
    /// <summary>Stable id (saved; never changes).</summary>
    public string Id { get; set; } = "";
    /// <summary>Name shown.</summary>
    public string Name { get; set; } = "";
    /// <summary>Width and height, tiles.</summary>
    public int[] Size { get; set; } = { 7, 7 };
    /// <summary>Least tiles from the waking spot.</summary>
    public float DistanceMin { get; set; } = 9;
    /// <summary>Most tiles from the waking spot.</summary>
    public float DistanceMax { get; set; } = 20;
    /// <summary>Preferred angle, degrees (0 = east, 90 = south).</summary>
    public float Angle { get; set; }
    /// <summary>The gap [x, y, w, h] in px from the place's corner.</summary>
    public float[] Gap { get; set; } = { 0, 0, 0, 0 };
    /// <summary>Rock walls [x, y, w, h] px.</summary>
    public List<float[]> Walls { get; set; } = new();
    /// <summary>The high ground [x, y, w, h] px (zero size: none).</summary>
    public float[] Plateau { get; set; } = { 0, 0, 0, 0 };
    /// <summary>The high ground's stone step down [x, y, w, h] px (zero size: none).</summary>
    public float[] Descent { get; set; } = { 0, 0, 0, 0 };
    /// <summary>Where the way down lands [x, y] px.</summary>
    public float[] DescentTo { get; set; } = { 0, 0 };
    /// <summary>The Mestra's footprints [x, y] px.</summary>
    public List<float[]> Prints { get; set; } = new();
    /// <summary>The low supports [x, y] px.</summary>
    public List<float[]> Supports { get; set; } = new();
    /// <summary>What lies on the high ground ("fragment" or empty).</summary>
    public string Prize { get; set; } = "";
    /// <summary>Said on the first arrival.</summary>
    public string Hint { get; set; } = "";
    /// <summary>Said when the marks are examined.</summary>
    public string HintExamine { get; set; } = "";
    /// <summary>The map's clue.</summary>
    public string Clue { get; set; } = "";

    /// <summary>A rectangle from four numbers (missing → empty).</summary>
    public static Rect2 R(float[]? a) => a is { Length: 4 } ? new Rect2(a[0], a[1], a[2], a[3]) : new Rect2();
}
