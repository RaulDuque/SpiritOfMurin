using System.Text.Json;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Game;

/// <summary>
/// T13: the generic places that may get a picture on the map (M) and the minimap. Off by default (the creator's request of
/// 2026-12-02): the rabbit dens and the herbs stay in the scenery, the gathering, the tracks and the clues, only their map
/// pictures go. The clue pins and the quest log never read these flags.
/// </summary>
public sealed class MapIconSettings
{
    /// <summary>True: every rabbit den (toca) explored shows its picture.</summary>
    public bool Dens { get; set; }
    /// <summary>True: every herb not yet picked shows its picture.</summary>
    public bool Herbs { get; set; }
}

/// <summary>
/// T05b: the words of the Reforço da ferramenta. Placeholders in braces are filled by the game: {nome}, {golpes}, {ki},
/// {desgaste}, {mult}, {tem}, {custo}, {n}, {peca}, {alvo}.
/// </summary>
public sealed class ToolKiTexts
{
    /// <summary>The plain way in the forecast.</summary>
    public string Plain { get; set; } = "normal: {golpes} golpes, desgaste {desgaste}";
    /// <summary>The reinforced way in the forecast.</summary>
    public string Reinforced { get; set; } = "reforçado: {golpes} golpes, {ki} Ki, desgaste {desgaste}";
    /// <summary>Added when the piece reaches 0 on that way and still finishes.</summary>
    public string BreaksEnd { get; set; } = "a peça termina quebrada";
    /// <summary>Added when the piece breaks before the end.</summary>
    public string BreaksBefore { get; set; } = "não termina: a peça quebra no {n}º golpe";
    /// <summary>Added when the Ki in the bar does not cover every reinforced strike.</summary>
    public string KiShort { get; set; } = "o Ki de agora dá para {n} reforçado(s)";
    /// <summary>The gesture turned it on.</summary>
    public string On { get; set; } = "{nome}: até {golpes} golpes reforçados, {ki} de Ki cada, pagos só quando o golpe tira trabalho e poupa golpe (×{mult}).";
    /// <summary>Added for the knife.</summary>
    public string OnKnife { get; set; } = " Com a faca, só no bambu.";
    /// <summary>The gesture without Ki for one strike.</summary>
    public string NoKiStart { get; set; } = "{nome}: falta Ki ({tem}/{custo}).";
    /// <summary>The gesture with a broken tool.</summary>
    public string Broken { get; set; } = "{peca} está quebrada: o reforço não liga.";
    /// <summary>A strike with too little Ki goes plain (said once per gesture).</summary>
    public string NoKi { get; set; } = "Falta Ki para o reforço ({tem}/{custo}): o golpe sai normal.";
    /// <summary>The economic strike: reinforcing it would not save a strike.</summary>
    public string Economic { get; set; } = "Este golpe sai normal: reforçar não pouparia golpe.";
    /// <summary>The reinforcement refused for a fragile piece (only with break_on_reinforced false).</summary>
    public string Fragile { get; set; } = "{peca} não aguenta o reforço: o golpe sai normal.";
    /// <summary>The knife on something that is not bamboo, the reinforcement on a target it does not cover.</summary>
    public string NotHere { get; set; } = "O reforço não vale aqui: o golpe sai normal.";
    /// <summary>A strike that hit nothing.</summary>
    public string Air { get; set; } = "Golpe no ar: o reforço não gastou nada.";
    /// <summary>A strike on a stump (a tree already cut).</summary>
    public string Stump { get; set; } = "Este toco já foi cortado: o reforço não gastou nada.";
    /// <summary>A strike on a vein already mined out.</summary>
    public string Spent { get; set; } = "Este veio já se esgotou: o reforço não gastou nada.";
    /// <summary>Added to a refusal (wrong tool, rock without a vein) while it is on.</summary>
    public string NothingSpent { get; set; } = " O reforço não gastou nada.";
    /// <summary>The productive strikes ran out.</summary>
    public string Ended { get; set; } = "{nome}: acabou.";
    /// <summary>The tool left the hand.</summary>
    public string Left { get; set; } = "{nome}: a ferramenta saiu da mão.";

    /// <summary>Fills the placeholders.</summary>
    public static string Fill(string t, params (string Key, object Value)[] v)
    {
        foreach (var (k, val) in v) t = t.Replace("{" + k + "}", System.Convert.ToString(val, UiFont.Culture));
        return t;
    }
}

/// <summary>
/// The interface's times (T06), from <c>res://assets/data/plains/plains_hud.json</c>: how long a gain stays over the
/// head (and keeps adding up), how long a plain message and an important one stay on screen.
/// </summary>
public sealed class HudSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_hud.json";
    /// <summary>Seconds a gain shows over the head and keeps adding up.</summary>
    public float GainSeconds { get; set; } = 2.5f;
    /// <summary>Seconds a plain message stays.</summary>
    public float ToastSeconds { get; set; } = 3.2f;
    /// <summary>Seconds an important message stays (level up, a recipe that became possible).</summary>
    public float ImportantSeconds { get; set; } = 6f;
    /// <summary>T13: which generic places get a picture on the map (M) and the minimap (<c>map_icons</c>).</summary>
    public MapIconSettings MapIcons { get; set; } = new();
    /// <summary>T06b: the game's font, its sizes and the decimal separator (<c>font</c>; read by <see cref="UiFont"/>).</summary>
    public FontSettings? Font { get; set; }
    /// <summary>T05b: the words of the Reforço da ferramenta (<c>tool_ki</c>): the forecast and the reasons, editable without code.</summary>
    public ToolKiTexts ToolKi { get; set; } = new();

    private static HudSettings? _current;
    /// <summary>The settings in use (read once).</summary>
    public static HudSettings Current => _current ??= Load();

    /// <summary>Parses the settings.</summary>
    public static HudSettings Parse(string json) => JsonSerializer.Deserialize<HudSettings>(json, PlainsGenSettings.Json) ?? new HudSettings();

    /// <summary>Loads the settings (defaults when the file is missing).</summary>
    public static HudSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new HudSettings();
}
