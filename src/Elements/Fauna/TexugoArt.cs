namespace SpiritOfMurin.Elements;

/// <summary>
/// T11 — the Texugo de Pedra: low and wide, stone-grey back, a white stripe from the nose over the head, black mask and legs.
/// The warning is the body: it <b>plants its four paws wide and drops low</b>, head forward (<see cref="Aviso"/>); then the
/// straight dash (<see cref="Ataque"/>, stretched long); then it skids and stands turned away (<see cref="Recuperacao"/>),
/// the moment to strike.
/// <b>Where to change it:</b> each phase's map below (letters = <see cref="Paleta"/>: a outline, b back, c flank, d stripe,
/// e mask and legs, f belly, g eye, h claws); its numbers (reach, warning, opening): <c>caverna.json</c> → <c>species.texugo</c>.
/// </summary>
public sealed class TexugoArt : CaveFaunaArt
{
    /// <inheritdoc />
    public override string[] Paleta { get; } = { "#16140f", "#5d5a54", "#8a867c", "#e8e4d8", "#26231f", "#3e3b36", "#e6c86a", "#b9b2a0" };

    internal static readonly PixelForma Repouso = new(-9, -6,
        "......aaaaaaa.....",
        "....aabbbbbbbaaa..",
        "...abbcbcbcbbbdda.",
        "..abbbbbbbbbbaedda",
        "..afffffffffaeegda",
        "...aaaaaaaaaaaaaa.");

    internal static readonly PixelForma Percepcao = new(-10, -8,
        "...............aa...",
        "..............adda..",
        ".....aaaaaaaaaaddea.",
        "...aabbcbcbcbbadegea",
        "..abbbbbbbbbbbbeeeea",
        "..abfffffffffbaaaa..",
        "...aeea....aeea.....",
        "...aaa.....aaa......");

    internal static readonly PixelForma Aviso = new(-10, -7,
        "....aaa.............",
        "...abbbaaaaaaa......",
        "..abbcbcbcbcbbaaaa..",
        "..abbbbbbbbbbbbdddaa",
        "..abfffffffffbadegea",
        ".aeeha......aeeaaaa.",
        "aaaa.........aaaa...");

    internal static readonly PixelForma Ataque = new(-12, -6,
        ".......aaaaaaaaaaa......",
        ".....aabbcbcbcbcbbaaaa..",
        "...aabbbbbbbbbbbbbdddaa.",
        "aaabfffffffffffbaadegeea",
        "aeea.............aaeeaa.",
        "aa..................aa..");

    internal static readonly PixelForma Recuperacao = new(-10, -7,
        "....................",
        "......aaaaaaaa......",
        "....aabbcbcbcbbaa...",
        "..aaebbbbbbbbbbbba..",
        ".adddabfffffffffba..",
        "..aeeaa.aeea..aeea..",
        "...aa....aa....aa...");

    /// <inheritdoc />
    public override float Sombra => 9;

    internal override PixelForma Forma(in CaveFaunaPose p) => p.Fase switch
    {
        CaveFase.Percepcao => Percepcao, CaveFase.Aviso => Aviso, CaveFase.Ataque => Ataque, CaveFase.Recuperacao => Recuperacao, _ => Repouso,
    };
}
