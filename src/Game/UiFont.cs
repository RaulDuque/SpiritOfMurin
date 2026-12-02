using System.Globalization;
using Godot;

namespace SpiritOfMurin.Game;

/// <summary>
/// T06b: the game's lettering, from the <c>font</c> block of <c>res://assets/data/plains/plains_hud.json</c>. An empty
/// <c>file</c> keeps Godot's default font and the sizes each screen asks for (the game before T06b).
/// </summary>
public sealed class FontSettings
{
    /// <summary>The font file (res://…; empty = Godot's default font, the sizes left as each screen asks).</summary>
    public string File { get; set; } = "";
    /// <summary>Plain text (lists, descriptions, messages, the bars' numbers).</summary>
    public int SizeBody { get; set; } = 8;
    /// <summary>The panels' titles (Bolsa, Ficha, Livro, Mapa, Controles).</summary>
    public int SizeTitle { get; set; } = 16;
    /// <summary>A screen that asks for this size or more gets the title size (the rest gets the body size).</summary>
    public int TitleFrom { get; set; } = 13;
    /// <summary>The damage number of a common hit.</summary>
    public int SizeNumbers { get; set; } = 8;
    /// <summary>The critical hit and the damage taken.</summary>
    public int SizeNumbersBig { get; set; } = 16;
    /// <summary>The size of the engine's own controls (pause menu buttons, labels without a size).</summary>
    public int SizeControls { get; set; } = 16;
    /// <summary>The decimal separator of every number shown (1,1 or 1.1).</summary>
    public string DecimalSeparator { get; set; } = ",";
}

/// <summary>
/// T06b: the one place where the game's font is chosen. <see cref="Apply"/> (called by the Display autoload at start)
/// loads the font of <see cref="FontSettings.File"/> with no smoothing and makes it the fallback font every screen
/// draws with, and sets the decimal separator. Every text call passes its size through <see cref="Px"/>, which turns
/// the size a screen asks for into one of the font's crisp sizes.
/// </summary>
public static class UiFont
{
    private static FontSettings? _settings;
    private static CultureInfo? _culture;

    /// <summary>The font settings in use (from the HUD data, read once).</summary>
    public static FontSettings Settings => _settings ??= HudSettings.Current.Font ?? new FontSettings();

    /// <summary>True when a pixel font is in use (the sizes are snapped to it).</summary>
    public static bool PixelFont => Settings.File.Length > 0;

    /// <summary>Title size (the panels' headers).</summary>
    public static int Title => PixelFont ? Settings.SizeTitle : 12;
    /// <summary>Body size.</summary>
    public static int Body => PixelFont ? Settings.SizeBody : 9;
    /// <summary>A common hit's number.</summary>
    public static int Numbers => PixelFont ? Settings.SizeNumbers : CombatText.Size;
    /// <summary>The critical hit's number and the damage taken.</summary>
    public static int NumbersBig => PixelFont ? Settings.SizeNumbersBig : CombatText.CritSize;

    /// <summary>
    /// The size to draw at when a screen asks for <paramref name="asked"/>: with a pixel font, the title size from
    /// <see cref="FontSettings.TitleFrom"/> up and the body size below it; with the default font, the size asked.
    /// </summary>
    public static int Px(int asked) => !PixelFont ? asked : asked >= Settings.TitleFrom ? Settings.SizeTitle : Settings.SizeBody;

    /// <summary>The culture every number is written with: Brazilian Portuguese with the chosen decimal separator.</summary>
    public static CultureInfo Culture
    {
        get
        {
            if (_culture != null) return _culture;
            var c = (CultureInfo)CultureInfo.GetCultureInfo("pt-BR").Clone();
            string sep = Settings.DecimalSeparator.Length > 0 ? Settings.DecimalSeparator : ",";
            c.NumberFormat.NumberDecimalSeparator = sep;
            c.NumberFormat.PercentDecimalSeparator = sep;
            c.NumberFormat.NumberGroupSeparator = sep == "." ? "," : ".";
            return _culture = c;
        }
    }

    /// <summary>
    /// Sets the font and the decimal separator for the whole game. Called once at start by <see cref="DisplayManager"/>.
    /// A missing font file leaves Godot's default font (and says so in the output).
    /// </summary>
    public static void Apply()
    {
        CultureInfo.DefaultThreadCurrentCulture = Culture;
        CultureInfo.CurrentCulture = Culture;
        if (!PixelFont) return;
        var font = Load(Settings.File);
        if (font == null) { GD.PushWarning($"UiFont: a fonte {Settings.File} não foi encontrada; fica a fonte padrão."); _settings = new FontSettings(); return; }
        // the symbols the pixel font lacks (→ ↓ − ⋮ ▸ ✓ ✗) come from the old font, then from the system's
        var old = ThemeDB.FallbackFont;
        if (old != null && old != font) font.Fallbacks = new Godot.Collections.Array<Font> { old };
        font.AllowSystemFallback = true;
        ThemeDB.FallbackFont = font;
        ThemeDB.FallbackFontSize = Settings.SizeControls;
    }

    /// <summary>Loads a font file with the pixel settings: no smoothing, no hinting, whole-pixel positions.</summary>
    public static FontFile? Load(string path)
    {
        FontFile? f = null;
        if (ResourceLoader.Exists(path)) f = ResourceLoader.Load<FontFile>(path);
        if (f == null && FileAccess.FileExists(path)) { f = new FontFile(); if (f.LoadDynamicFont(path) != Error.Ok) f = null; }
        if (f == null) return null;
        f.Antialiasing = TextServer.FontAntialiasing.None;
        f.Hinting = TextServer.Hinting.None;
        f.SubpixelPositioning = TextServer.SubpixelPositioning.Disabled;
        f.GenerateMipmaps = false;
        return f;
    }
}
