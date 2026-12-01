namespace SpiritOfMurin.Elements;

/// <summary>
/// T11 — the Aranha de Caverna: a dark purple body with an ochre-marked abdomen, eight thin legs, red eyes. The warning:
/// it <b>raises its two forelegs high</b> (<see cref="Aviso"/>); then the short pounce (<see cref="Ataque"/>); then it
/// gathers its legs and backs off to the wall (<see cref="Recuperacao"/>), the moment to step in.
/// <b>Where to change it:</b> each phase's map below (letters = <see cref="Paleta"/>: a outline, b body, c head, d markings,
/// e legs, f joints, g eyes, h fangs); its numbers: <c>caverna.json</c> → <c>species.aranha</c>.
/// </summary>
public sealed class AranhaArt : CaveFaunaArt
{
    /// <inheritdoc />
    public override string[] Paleta { get; } = { "#16140f", "#3a2f38", "#5e4c58", "#b08a5a", "#2a2228", "#6e5a66", "#e04a3a", "#e8dcc0" };

    /// <inheritdoc />
    public override string OlhoAceso => "#ff9a7a";

    internal static readonly PixelForma Repouso = new(-9, -6,
        "......aaaaa.......",
        ".....abbbbba.aaa..",
        "..e.abdbdbdbaccga.",
        ".efeabbbbbbbaccha.",
        "ef.e.aaaaaaa.aaaf.",
        "e..e..e..e..e..e.e");

    internal static readonly PixelForma Percepcao = new(-9, -7,
        "......aaaaa.......",
        ".....abbbbba.aaa..",
        "..e.abdbdbdbaccgae",
        ".efeabbbbbbbacchae",
        "ef.e.aaaaaaa.aaaf.",
        "e..e..e..e..e..e.e",
        "e.....e.....e....e");

    internal static readonly PixelForma Aviso = new(-9, -9,
        "..............e...",
        ".............ef.e.",
        "......aaaaa..e.ef.",
        ".....abbbbba.aaae.",
        "..e.abdbdbdbaccga.",
        ".efeabbbbbbbaccha.",
        "ef.e.aaaaaaa.aaa..",
        "e..e..e..e..e.....",
        "e.....e.....e.....");

    internal static readonly PixelForma Ataque = new(-10, -5,
        "........aaaaa.......",
        "..e....abbbbba.aaaee",
        ".efe..abdbdbdbaccgaf",
        "ef.eeeabbbbbbbacchae",
        "e....e.aaaaaaa.aaa.e");

    internal static readonly PixelForma Recuperacao = new(-9, -5,
        ".......aaaaa......",
        "...e..abbbbba.aaa.",
        "..efeabdbdbdbaccg.",
        "..e.eabbbbbbbacca.",
        "..e..eaaaaaaa.aae.");

    internal override PixelForma Forma(in CaveFaunaPose p) => p.Fase switch
    {
        CaveFase.Percepcao => Percepcao, CaveFase.Aviso => Aviso, CaveFase.Ataque => Ataque, CaveFase.Recuperacao => Recuperacao, _ => Repouso,
    };
}
