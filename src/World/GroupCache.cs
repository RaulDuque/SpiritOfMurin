using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin;

/// <summary>
/// Desempenho (2026-12-01): a lista de um grupo da árvore de cenas lida uma vez por passo, em vez de uma vez por quem
/// pergunta. <c>GetNodesInGroup</c> monta um Array do Godot e o converte para C# a cada chamada; com centenas de
/// arbustos, falcões, raposas e cervos perguntando pelos "creatures" e "elements" a cada quadro, essa conversão era o
/// grosso do lag nas áreas cheias. P2: a lista é refeita por inteiro uma vez por quadro de processo. O Godot também libera
/// os nós de <c>QueueFree</c> ao fim de cada passo de física, então a cada passo novo a lista só descarta os nós que já não
/// são válidos (sem refazer a conversão); um nó criado no meio do quadro aparece no quadro seguinte.
/// </summary>
public static class GroupCache
{
    private sealed class Entry
    {
        public ulong Process = ulong.MaxValue, Physics = ulong.MaxValue;
        public bool InPhysics;
        public SceneTree? Tree;
        public readonly List<Node> Nodes = new();
    }

    private static readonly Dictionary<string, Entry> _entries = new();

    // Desvincula imediatamente os grupos da região que está saindo, sem alterar listas em uso.
    internal static void Clear() => _entries.Clear();

    /// <summary>Os nós do grupo <paramref name="group"/> neste passo (a mesma lista para todos que perguntarem nele).</summary>
    public static IReadOnlyList<Node> Cached(this SceneTree tree, string group)
    {
        if (!_entries.TryGetValue(group, out var e)) _entries[group] = e = new Entry();
        ulong proc = Engine.GetProcessFrames(), phys = Engine.GetPhysicsFrames();
        bool inPhysics = Engine.IsInPhysicsFrame();
        if (e.Process != proc || e.Tree != tree)
        {
            e.Process = proc; e.Physics = phys; e.Tree = tree;
            e.Nodes.Clear();
            foreach (var n in tree.GetNodesInGroup(group)) e.Nodes.Add(n);
        }
        else if (e.Physics != phys || e.InPhysics != inPhysics)
        {
            // A saída da física também pode liberar nós antes da próxima leitura no mesmo quadro.
            e.Physics = phys;
            e.Nodes.RemoveAll(static n => !GodotObject.IsInstanceValid(n) || !n.IsInsideTree());
        }
        e.InPhysics = inPhysics;
        return e.Nodes;
    }
}
