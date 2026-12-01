namespace SpiritOfMurin.Elements;

/// <summary>
/// T11 — the Morcego: hanging still from the ceiling (<see cref="Pendurado"/>) until a noise, then flapping round its roost
/// (<see cref="Asa1"/> and <see cref="Asa2"/>, alternating). Harmless: a scare and a noise that tells which way the life is.
/// <b>Where to change it:</b> the maps below (letters = <see cref="Paleta"/>: a outline, b body, c wing, d wing's edge, e eyes);
/// its numbers: <c>caverna.json</c> → <c>species.morcego</c>.
/// </summary>
public sealed class MorcegoArt : CaveFaunaArt
{
    /// <inheritdoc />
    public override string[] Paleta { get; } = { "#16140f", "#2a2228", "#4a3a44", "#6e5a66", "#f0e0a0" };

    /// <inheritdoc />
    public override int Olho => 4;

    /// <summary>How high it hangs or flies (px above its shadow).</summary>
    public const float Teto = 26;

    internal static readonly PixelForma Pendurado = new(-3, -6,
        "..aa..",
        ".abba.",
        "acbbca",
        "acbbca",
        ".abea.",
        "..aa..");

    internal static readonly PixelForma Asa1 = new(-6, -6,
        "a..........a",
        "ca........ac",
        "dca.aaaa.acd",
        ".dcabbbbacd.",
        "..aabebbaa..",
        "....aaaa....");

    internal static readonly PixelForma Asa2 = new(-6, -6,
        "....aaaa....",
        "..aabebbaa..",
        ".acabbbbaca.",
        "acd.aaaa.dca",
        "cd........dc",
        "a..........a");

    /// <inheritdoc />
    public override float Sombra => 4;

    internal override PixelForma Forma(in CaveFaunaPose p) => p.Fase is CaveFase.Repouso or CaveFase.Percepcao ? Pendurado
        : (int)(p.T * 14) % 2 == 0 ? Asa1 : Asa2;
}
