namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// What the swordsman's power layer saw in the last frame of the "Código" style, for the effects that live outside the figure (the Ki shot in
/// flight): the realm stage and whether the thing in hand conducts Ki. Only read while the "Código" style is on; the current style ignores it.
/// </summary>
public static class PoderesEstado
{
    /// <summary>The realm stage (0..4) of the last frame drawn.</summary>
    public static int Estagio { get; internal set; }

    /// <summary>True when the thing in hand is of a Ki-conducting material (the jade).</summary>
    public static bool Conduz { get; internal set; }

    /// <summary>The stage the effects outside the figure use now: the last one seen in the "Código" style, 0 in the current style.</summary>
    public static int EstagioAtivo => EstiloPersonagens.Codigo ? Estagio : 0;

    /// <summary>True when the conduction mark should show (the "Código" style only).</summary>
    public static bool ConducaoAtiva => EstiloPersonagens.Codigo && Conduz;
}
