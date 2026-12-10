using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>What the swordsman is doing, for the effects linked to a pose.</summary>
public enum DollAcao { Parado, Andando, Corte, Estocada, Aparo, Ki, Passo, Salto, Reforco }

/// <summary>What a power layer reads each frame: the realm (0..2), the action and how far along it is, the clock, the height of a leap and the Ki's reinforcement.</summary>
/// <param name="Realm">Cultivation realm index (0 = first).</param>
/// <param name="Acao">What the body is doing now.</param>
/// <param name="Progresso">0..1 through the action when known (a strike's swing), else 0.</param>
/// <param name="Tempo">Seconds running (for pulses and orbits).</param>
/// <param name="Altura">Height above the ground in a leap (px), else 0.</param>
/// <param name="Reforco">0..1: the Ki's reinforcement glow (a strike, the gesture, the tool).</param>
/// <param name="Facing">The facing as a unit vector.</param>
/// <param name="Corte">The number of the cut in the combo (1..3) while <see cref="DollAcao.Corte"/>, else 0.</param>
public readonly record struct DollPowerState(int Realm, DollAcao Acao, float Progresso, float Tempo, float Altura, float Reforco, Vector2 Facing, int Corte = 0);

/// <summary>
/// A visual of the swordsman's powers in the "Código" style: the aura and the marks of each cultivation realm, and the effects tied to a pose
/// (the Ki shot's gesture, the light leap, the parry, techniques). Found by <see cref="CamadasPoder"/> without any wiring (a class implementing
/// this with a parameterless constructor is registered by its <see cref="Id"/>). The base ships one simple layer (<see cref="PoderBasico"/>: a faint
/// aura, the sash's seal, the realm's colours, the Ki gesture); a layer whose <see cref="Substitui"/> is <c>"_poder_basico"</c> replaces it.
/// <para>Three places to draw: <see cref="AjustarLook"/> (colours by realm, before the body is painted), <see cref="MarcasNoCorpo"/> (marks baked into the cached body: only
/// the realm may change them, because the picture is cached by look) and the live <see cref="Atras"/> / <see cref="Frente"/> (behind / over the whole figure, every frame: keep them cheap).</para>
/// </summary>
public interface ICamadaPoder
{
    /// <summary>The layer's id.</summary>
    string Id { get; }

    /// <summary>The id of another layer this one replaces (for the base layer: <c>"_poder_basico"</c>); null = adds to the others.</summary>
    string? Substitui => null;

    /// <summary>Draw order among the power layers (lower first).</summary>
    int Ordem => 0;

    /// <summary>Changes the figure's colours for <paramref name="realm"/> (the ribbon, the trim…). Default: nothing changes.</summary>
    DollLook AjustarLook(in DollLook look, int realm) => look;

    /// <summary>Paints marks of the realm onto the cached body (the sash's seal, shoulder studs, a mark on the brow). Coordinates as in <see cref="ICamadaRoupa.Pintar"/> (unmirrored; the engine flips).</summary>
    void MarcasNoCorpo(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a) { }

    /// <summary>Draws behind the body (an aura, a ground ring, the gesture's glow). <paramref name="p"/> is flushed with the figure's outline after the call.</summary>
    void Atras(CanvasItem item, PixelPainter p, in DollAnchors a, in DollPowerState s) { }

    /// <summary>Draws over the whole figure (sparks, a shot leaving the hand, a leap's trail). <paramref name="p"/> is flushed with the figure's outline after the call.</summary>
    void Frente(CanvasItem item, PixelPainter p, in DollAnchors a, in DollPowerState s) { }
}
