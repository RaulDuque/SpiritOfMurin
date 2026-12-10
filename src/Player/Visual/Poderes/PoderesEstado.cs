using System.Runtime.CompilerServices;
using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>What the power layer remembers of ONE figure between frames: the realm stage, the jade's conduction and the leap's moments.</summary>
public sealed class MemoriaPoder
{
    /// <summary>The realm stage (0..4) of the last frame drawn.</summary>
    public int Estagio;
    /// <summary>True when the thing in hand is of a Ki-conducting material (the jade).</summary>
    public bool Conduz;
    /// <summary>The action of the last frame (to see the leap start and end).</summary>
    public DollAcao Anterior = DollAcao.Parado;
    /// <summary>The clock at the take-off and at the landing of the last leap.</summary>
    public float Decolagem = -99f, Pouso = -99f;
}

/// <summary>
/// What the power layer saw of each figure drawn in the "Código" style, kept PER FIGURE (the swordsman, a mannequin in the test map or the showcase):
/// one figure's leap or stage never leaks into another's. The effects that live outside the figure (the Ki shot in flight) take the stage and the
/// conduction of the figure that fired them, once, when they appear (<see cref="DoAtirador"/>). The current style ignores all of it.
/// </summary>
public static class PoderesEstado
{
    private static readonly ConditionalWeakTable<CanvasItem, MemoriaPoder> Memorias = new();

    /// <summary>The memory of <paramref name="figura"/> (made on the first frame it is drawn).</summary>
    public static MemoriaPoder De(CanvasItem figura) => Memorias.GetOrCreateValue(figura);

    /// <summary>
    /// The stage and the conduction of the figure that fired a shot from <paramref name="origem"/> (global px): the nearest figure drawn in the "Código" style
    /// within 48 px (a shot leaves 14 px from its shooter). (0, false) in the current style or when no figure is near.
    /// </summary>
    public static (int Estagio, bool Conduz) DoAtirador(Vector2 origem)
    {
        if (!EstiloPersonagens.Codigo) return (0, false);
        MemoriaPoder? melhor = null;
        float perto = 48f * 48f;
        foreach (var (fig, mem) in Memorias)
        {
            if (!GodotObject.IsInstanceValid(fig) || fig is not Node2D n || !n.IsInsideTree()) continue;
            float d = n.GlobalPosition.DistanceSquaredTo(origem);
            if (d < perto) { perto = d; melhor = mem; }
        }
        return melhor == null ? (0, false) : (melhor.Estagio, melhor.Conduz);
    }
}
