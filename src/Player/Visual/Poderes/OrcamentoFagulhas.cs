using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The global budget of power motes (plano do Pacote C, seção 5): at most <see cref="Teto"/> live motes per frame across the swordsman and his
/// shots. Every mote is a formula of the clock (no list, no allocation); an effect asks how many it may draw this frame and draws only those.
/// The count restarts on each new process frame.
/// </summary>
public static class OrcamentoFagulhas
{
    /// <summary>The most motes drawn in one frame.</summary>
    public const int Teto = 64;

    private static ulong _quadro = ulong.MaxValue;
    private static int _usadas;

    /// <summary>How many of <paramref name="quer"/> motes may be drawn now (0 when the frame's budget is spent); the granted ones are counted.</summary>
    public static int Pedir(int quer)
    {
        ulong q = Engine.GetProcessFrames();
        if (q != _quadro) { _quadro = q; _usadas = 0; }
        int n = Mathf.Clamp(quer, 0, Teto - _usadas);
        _usadas += n;
        return n;
    }
}
