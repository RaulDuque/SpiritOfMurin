namespace SpiritOfMurin.Elements;

/// <summary>
/// T11 — the Lobo das Sombras: a slate-blue wolf of the caves with pale, shining eyes. The warning: it <b>crouches low with
/// its hackles up</b> (<see cref="Aviso"/>); then the leap (<see cref="Ataque"/>); then it lands and turns its head away
/// (<see cref="Recuperacao"/>), a short opening.
/// <b>Where to change it:</b> each phase's map below (letters = <see cref="Paleta"/>: a outline, b dark fur, c fur, d light,
/// e legs, f muzzle, g eye, h teeth); its numbers: <c>caverna.json</c> → <c>species.lobo_caverna</c>.
/// </summary>
public sealed class LoboCavernaArt : CaveFaunaArt
{
    /// <inheritdoc />
    public override string[] Paleta { get; } = { "#16140f", "#2e3036", "#4a4e58", "#8a90a0", "#1c1d22", "#c8ccd6", "#a6f2e2", "#e8e4d8" };

    /// <inheritdoc />
    public override string OlhoAceso => "#e8fffb";

    internal static readonly PixelForma Repouso = new(-13, -7,
        "..........................",
        "..aa......aaaaaaaaa.......",
        ".abba...aabbbbbbbbbaa.aa..",
        "..abbaaabbcccccccbbbbacca.",
        "...abbbbbccccccccbbbbcgfda",
        "....aeeeaaaaaaaaaaaeeaffa.",
        ".....aaa..........aaaaaa..");

    internal static readonly PixelForma Percepcao = new(-13, -10,
        "...................aa.....",
        "..................acca....",
        "..........aaaaaaaacgfaa...",
        "aa......aabbbbbbbbccffda..",
        "abaa..aabbcccccccbbbaaa...",
        ".abbaabbccccccccccbba.....",
        "..abbbbbbbbbbbbbbbbba.....",
        "...aeea.aeea..aeea.aeea...",
        "...aeea.aeea..aeea.aeea...",
        "...aaa..aaa....aaa..aaa...");

    internal static readonly PixelForma Aviso = new(-13, -7,
        "..........a.a.a...........",
        "........aabababaaa........",
        "aa....aabbcccccccbbaaaa...",
        "abaaaabbccccccccccbbcgfaa.",
        ".abbbbbbbbbbbbbbbbbccffdha",
        "..aeeaaeea....aeeaaaaaaa..",
        "..aaa..aaa....aaa.........");

    internal static readonly PixelForma Ataque = new(-14, -6,
        "...........aaaaaaaaaaa.......",
        "aa.......aabbbbbbbbbbbaaaa...",
        "abaaaaaabbcccccccccccbbcgfaa.",
        ".abbbbbbbbbbbbbbbbbbbbbbffdha",
        "..aaeea...............aeeaa..",
        "...aaa.................aaa...");

    internal static readonly PixelForma Recuperacao = new(-12, -8,
        ".......................",
        ".aa......aaaaaaaa......",
        "acca...aabbbbbbbbaa....",
        "afgca.abbcccccccbbaa...",
        "adffaabbccccccccbbbaa..",
        ".aaabbbbbbbbbbbbbbbba..",
        "...aeea.aeea..aeea.aeea",
        "...aaa..aaa....aaa..aaa");

    /// <inheritdoc />
    public override float Sombra => 11;

    internal override PixelForma Forma(in CaveFaunaPose p) => p.Fase switch
    {
        CaveFase.Percepcao => Percepcao, CaveFase.Aviso => Aviso, CaveFase.Ataque => Ataque, CaveFase.Recuperacao => Recuperacao, _ => Repouso,
    };
}
