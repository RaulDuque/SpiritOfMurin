using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// Desempenho (P3, 2026-12-09): every loaded animal ran its whole brain, its steering probes (TestMove) and MoveAndSlide on
/// every physics step, even two screens away. Far from the view the animals now sleep: their physics step is turned off
/// and turned back on before they can come into view (the awake area is the view plus a wide margin, checked every few
/// steps). A pack or a herd sleeps and wakes as one, by its centre (its members are moved by it). The flocks (ducks,
/// pheasants) are left alone: their step is light.
/// <para>Only what this class put to sleep is woken by it; nothing else is touched.</para>
/// </summary>
public static class FaunaSleep
{
    /// <summary>Room around the view where animals stay awake (px): an animal walking in wakes long before it is seen.</summary>
    public const float Margin = 512f;

    /// <summary>Steps between two sweeps.</summary>
    private const int Every = 6;

    private static readonly HashSet<Node> _asleep = new();
    private static readonly List<Node> _drop = new();

    /// <summary>Animals asleep now (F3 / checks).</summary>
    public static int Sleeping => _asleep.Count;

    /// <summary>
    /// Puts the animals outside <paramref name="view"/> (grown by <see cref="Margin"/>) to sleep and wakes the ones inside.
    /// Call once per physics step; it works every few steps, or now when <paramref name="now"/> (the view jumped).
    /// </summary>
    public static void Sweep(SceneTree tree, Rect2 view, ulong physicsFrame, bool now = false)
    {
        if (!now && physicsFrame % Every != 0) return;
        var awake = view.Grow(Margin);
        Visit(tree.Cached("packs"), awake);
        Visit(tree.Cached("herds"), awake);
        Visit(tree.Cached("creatures"), awake);
        // forget the freed ones
        _drop.Clear();
        foreach (var n in _asleep) if (!GodotObject.IsInstanceValid(n)) _drop.Add(n);
        foreach (var n in _drop) _asleep.Remove(n);
    }

    /// <summary>Wakes every animal this class put to sleep (going below ground, a new game or a load; the sweep wakes the rest).</summary>
    public static void WakeAll()
    {
        foreach (var n in _asleep) if (GodotObject.IsInstanceValid(n)) n.SetPhysicsProcess(true);
        _asleep.Clear();
        _drop.Clear();
    }

    private static void Visit(IReadOnlyList<Node> nodes, Rect2 awake)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            var n = nodes[i];
            if (n is not Node2D body || !GodotObject.IsInstanceValid(body) || body.IsQueuedForDeletion()) continue;
            if (n is CaveCreature) continue; // below ground: the cave keeps its own rules
            Vector2 at = n is IRoamingGroup g ? g.Center : body.GlobalPosition;
            bool near = awake.HasPoint(at);
            if (near)
            {
                if (_asleep.Remove(n)) n.SetPhysicsProcess(true);
            }
            else if (!_asleep.Contains(n) && n.IsPhysicsProcessing())
            {
                n.SetPhysicsProcess(false);
                _asleep.Add(n);
            }
        }
    }
}
