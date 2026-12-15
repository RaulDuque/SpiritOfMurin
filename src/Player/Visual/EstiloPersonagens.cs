using Godot;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The global style of the characters: "Atual" (the drawing the game had) or "Código" (the swordsman and the Cais people
/// as layered dolls drawn in code, <see cref="DollBody"/>). Saved in the preferences (<c>CharStyleCode</c>). Only the look
/// changes: hitbox, collision and logic are the same. F4 (or Esc → Estilo dos personagens) switches it.
/// </summary>
public static class EstiloPersonagens
{
    private static bool? _code;
    private static bool? _temp;
    private static System.Func<bool>? _tempVivo;

    /// <summary>True for the "Código" style. In the test laboratory (<see cref="EntrarTemporario"/>) it is a temporary style: reading and F4/menu changes touch only memory, never the preferences.</summary>
    public static bool Codigo
    {
        get
        {
            if (_temp is { } t)
            {
                if (_tempVivo != null && _tempVivo()) return t;
                _temp = null; _tempVivo = null; // the laboratory is gone (closed, scene changed): the saved style is back
            }
            return _code ??= Prefs.Load().CharStyleCode;
        }
        set
        {
            if (_temp != null && _tempVivo != null && _tempVivo()) { _temp = value; return; }
            _temp = null; _tempVivo = null;
            if (_code == value) return; _code = value; var p = Prefs.Load(); p.CharStyleCode = value; p.Save();
        }
    }

    /// <summary>
    /// The test laboratory opened: from now on the style is a temporary copy of the saved one (F4, the menu and picking a model change only that copy, nothing is written to the
    /// preferences). It lasts while <paramref name="vivo"/> says the laboratory is still on screen; the first read after that returns the saved style again, so the campaign, the
    /// prologue and the next scenes always start from the persisted style, however the laboratory was left.
    /// </summary>
    public static void EntrarTemporario(System.Func<bool> vivo)
    {
        bool atual = Codigo; // reads the saved style (or the previous laboratory's copy, which is dropped below if it is gone)
        _tempVivo = vivo;
        _temp = atual;
    }

    /// <summary>The style in words, for the menu.</summary>
    public static string Nome => Codigo ? "Código" : "Atual";
}

/// <summary>
/// The global style of the nature (trees, bushes, rocks and ore veins): "PNG" (the pictures) or "Código" (the drawing
/// made in code that the game had before the pictures). Saved in the preferences (<c>NatureStyleCode</c>).
/// Shift+F4 (or Esc → Estilo da natureza) switches it.
/// </summary>
public static class EstiloNatureza
{
    private static bool? _code;

    // Starting a journey sets the initial look without overwriting the player's saved comparison style.
    internal static void IniciarJornada(bool nova)
    {
        bool codigo = nova || Prefs.Load().NatureStyleCode;
        if (_code == codigo) return;
        _code = codigo;
        Mudou?.Invoke();
    }

    /// <summary>Raised when the style changes: still scenery (rocks, veins, boulders) is not redrawn every frame, so it listens and redraws once.</summary>
    public static event System.Action? Mudou;

    /// <summary>True for the "Código" style.</summary>
    public static bool Codigo
    {
        get => _code ??= Prefs.Load().NatureStyleCode;
        set { if (_code == value) return; _code = value; var p = Prefs.Load(); p.NatureStyleCode = value; p.Save(); Mudou?.Invoke(); }
    }

    /// <summary>The style in words, for the menu.</summary>
    public static string Nome => Codigo ? "Código" : "PNG";
}

/// <summary>The keys of the two styles: F4 switches the characters, Shift+F4 the nature. One instance, kept under the first node that asks.</summary>
public partial class EstiloTeclas : Node
{
    /// <summary>The key (F4); with Shift it is the nature.</summary>
    public const Key Tecla = Key.F4;

    private static EstiloTeclas? _instance;

    /// <summary>Adds the key listener under <paramref name="host"/> once (a second call does nothing).</summary>
    public static void Attach(Node host)
    {
        if (_instance != null && GodotObject.IsInstanceValid(_instance)) return;
        _instance = new EstiloTeclas { Name = "EstiloTeclas" };
        host.AddChild(_instance);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent e)
    {
        if (e is not InputEventKey { Pressed: true, Echo: false } k || k.Keycode != Tecla) return;
        if (k.ShiftPressed) EstiloNatureza.Codigo = !EstiloNatureza.Codigo;
        else EstiloPersonagens.Codigo = !EstiloPersonagens.Codigo;
        GetViewport().SetInputAsHandled();
    }
}
