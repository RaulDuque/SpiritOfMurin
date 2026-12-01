using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin;

/// <summary>
/// Desempenho (2026-12-01): a lista de um grupo da árvore de cenas lida uma vez por passo, em vez de uma vez por quem
/// pergunta. <c>GetNodesInGroup</c> monta um Array do Godot e o converte para C# a cada chamada; com centenas de
/// arbustos, falcões, raposas e cervos perguntando pelos "creatures" e "elements" a cada quadro, essa conversão era o
/// grosso do lag nas áreas cheias. A lista vale até o próximo passo de processo ou de física (os nós liberados com
/// <c>QueueFree</c> só somem entre os passos, como antes); um nó criado no meio do passo aparece no seguinte.
/// </summary>
public static class GroupCache
{
    private sealed class Entry
    {
        public ulong Process = ulong.MaxValue, Physics = ulong.MaxValue;
        public SceneTree? Tree;
        public readonly List<Node> Nodes = new();
    }

    private static readonly Dictionary<string, Entry> _entries = new();

    /// <summary>Os nós do grupo <paramref name="group"/> neste passo (a mesma lista para todos que perguntarem nele).</summary>
    public static IReadOnlyList<Node> Cached(this SceneTree tree, string group)
    {
        if (!_entries.TryGetValue(group, out var e)) _entries[group] = e = new Entry();
        ulong proc = Engine.GetProcessFrames(), phys = Engine.GetPhysicsFrames();
        if (e.Process != proc || e.Physics != phys || e.Tree != tree)
        {
            e.Process = proc; e.Physics = phys; e.Tree = tree;
            e.Nodes.Clear();
            foreach (var n in tree.GetNodesInGroup(group)) e.Nodes.Add(n);
        }
        return e.Nodes;
    }
}
