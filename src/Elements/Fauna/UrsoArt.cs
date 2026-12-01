namespace SpiritOfMurin.Elements;

/// <summary>
/// T11 — the Urso das Grutas: big, dark brown, pale muzzle. The warning is unmistakable: it <b>rears up on its hind legs,
/// claws open</b> (<see cref="Aviso"/>, the tallest picture); then the heavy charge (<see cref="Ataque"/>); then it lands on
/// all fours, head down, with dust (<see cref="Recuperacao"/>), a long opening.
/// <b>Where to change it:</b> each phase's map below (letters = <see cref="Paleta"/>: a outline, b dark fur, c fur, d light
/// fur, e paws and shade, f muzzle, g eye, h claws); its numbers: <c>caverna.json</c> → <c>species.urso</c>.
/// </summary>
public sealed class UrsoArt : CaveFaunaArt
{
    /// <inheritdoc />
    public override string[] Paleta { get; } = { "#16140f", "#4a3a2e", "#6e5642", "#8f7458", "#2a2019", "#c8b8a0", "#e6c86a", "#e8e0d0" };

    internal static readonly PixelForma Repouso = new(-13, -13,
        "........aaaaaaaaa.........",
        "......aabbbbbbbbbaa.......",
        ".....abbcccccccbbbbaa.....",
        "....abccdddddcccbbbbbaaa..",
        "...abcccccccccccbbbbbbbba.",
        "...abcccccccccccbbbaafffa.",
        "...abbbbbbbbbbbbbbaffgffa.",
        "...abeebbbbbbbbbbaffffeaa.",
        "...aeeeaaaaaaaaaaaaaaaa...",
        "...aeea......aeea..aeea...",
        "...aeea......aeea..aeea...",
        "...ahha......ahha..ahha...",
        "...aaaa......aaaa..aaaa...");

    internal static readonly PixelForma Percepcao = new(-13, -14,
        "......................aaa.",
        ".....................affa.",
        "........aaaaaaaaa...affgfa",
        "......aabbbbbbbbbaa.affffa",
        ".....abbcccccccbbbbaaffa..",
        "....abccdddddcccbbbbbcba..",
        "...abcccccccccccbbbbbbba..",
        "...abcccccccccccbbbbbbba..",
        "...abbbbbbbbbbbbbbbbbbba..",
        "...abeebbbbbbbbbbbbbbbaa..",
        "...aeeeaaaaaaaaaaaaaaa....",
        "...aeea......aeea..aeea...",
        "...ahha......ahha..ahha...",
        "...aaaa......aaaa..aaaa...");

    internal static readonly PixelForma Aviso = new(-12, -18,
        "...........aaaa..........",
        "..........affffa.........",
        "..........afgfga.........",
        "........aaaaffaaaa.......",
        ".......abbbcccccbba......",
        ".....ahabcccccccbaha.....",
        "....ahhebcdddddcbehha....",
        ".....aaebcdddddcbeaa.....",
        ".......abcdddddcba.......",
        ".......abcccccccba.......",
        ".......abcccccccba.......",
        ".......abbbbbbbbba.......",
        "........abbbbbbba........",
        "........abea.aeba........",
        "........aeea.aeea........",
        "........aeea.aeea........",
        ".......ahhaa.aahha.......",
        ".......aaaa...aaaa.......");

    internal static readonly PixelForma Ataque = new(-15, -12,
        ".........aaaaaaaaaaa..........",
        ".......aabbbbbbbbbbbaa........",
        ".....aabbcccccccccbbbbaaaa....",
        "...aabbcccddddcccccbbbbbbbaa..",
        "..abbcccccccccccccccbbbbaffa..",
        "..abbbbbbbbbbbbbbbbbbbbaffgfa.",
        "..aeeebbbbbbbbbbbbbbbaaffffea.",
        "..aeeaaaaaaaaaaaaaaaaaaaaaaa..",
        "aaeea.............aaeea.......",
        "ahha...............ahhaa......",
        "aaa.................aaaa......");

    internal static readonly PixelForma Recuperacao = new(-13, -11,
        "..........................",
        "........aaaaaaaaa.........",
        "......aabbbbbbbbbaa.......",
        ".....abbcccccccbbbbaa.....",
        "....abccdddddcccbbbbbaa...",
        "...abcccccccccccbbbbbbba..",
        "...abbbbbbbbbbbbbbbbbbbbaa",
        "...abeebbbbbbbbbbbbbbaffga",
        "...aeeeaaaaaaaaaaaaaaaffea",
        "...ahha.......ahha..ahhaa.",
        "...aaaa.......aaaa..aaaa..");

    /// <inheritdoc />
    public override float Sombra => 13;

    internal override PixelForma Forma(in CaveFaunaPose p) => p.Fase switch
    {
        CaveFase.Percepcao => Percepcao, CaveFase.Aviso => Aviso, CaveFase.Ataque => Ataque, CaveFase.Recuperacao => Recuperacao, _ => Repouso,
    };
}
