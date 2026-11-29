using Godot;
namespace SpiritOfMurin.Elements;

public sealed class RochaGeodoDaLuaArt : RochaTalhadaArt
{
    internal override PixelForma Forma { get; } = new(-22, -31,
            "...............aaaaa",
            "..............acccccaaaaaaaa",
            ".............afcccccccccccccaaaaa",
            "............afeeeeeeccccccccccccca",
            "...........afeeeeeeeeeeeeecccccccca",
            "..........acfeeeeeeeeeeeeeeeeeecccca",
            ".........acfeeeeeeeeeeeeeeeeeeeecccca",
            "........acfeeeeeeeeeeeeeeeeeeeeeccccca",
            ".......acfeeeeeeeeaaaaaaaeeeeeeeeccccca",
            "......accfeeeeeaaabbbbbbbaaaeeeeeecccca",
            "......acfeeeeeabbbaaaaaaabbbaeeeeecccbba",
            ".....acfeeeeeabbaaaaaaaaaaabbaeeebebbccca",
            ".....afeeeeeabaaaaaaaaaaaaaaabaeebbbccccca",
            ".....afeeeeabaaaaaaaaaaaaagaaababbbbbbcccca",
            "....afeeeeabbaaaagaaaaaaagigaabbabbbbbbbccca",
            "....feeeeeabaaaagigaaaaaggiggaababbbbbbbbbca",
            "...acceeeeabaaaggiggaaaaggiggaababbbbbbbbbca",
            "...acccceeabaagggiggaaaaggigggababbbbbbbbbcca",
            "...accccccabagiggiggagaaggiggigbabbbbbbbbbbca",
            "..acccccccabggiggigggigaagiggiggabbbbbbbbbbca",
            "..accccccccaggiggigggiggagiggiggbbbbbbbbbbbca",
            "..acccccccccagiggigggiggagiggggbbbbbbbbbbbbca",
            ".acccccccccccggggggagigaaggggggbbbbbbbbbbbbca",
            ".acccbbcddcccggggggagggaagggabbbbbbbbbbbbbbbca",
            "accccccccccccccaaabbgggbbaaabbbbbbbbbbbbbbbbca",
            "acccccccccccccccccaaaaaaaccbbbbbbbbbbbbbbbbbca",
            ".aaccccccccccccccccccccccccbbbbbbbbbbbbbbbcaa",
            "...accccccccccccccccccccccbbbbbbbbbbbbbccaa",
            "....aacccccccccccccccccbbcbbbbbbbbbbbccca",
            "......accccccccccccccccbbcccccccccbcccaa",
            ".......aacccccccccccccccccccccccccccaa",
            ".........aaaaaaaaaaaaaaaaaaaaaaaaaaa");
    internal override Color[] Paleta { get; } = new Color[] { new("#292432"), new("#4a4357"), new("#716574"), new("#99858c"), new("#b8abb0"), new("#d8c8cf"), new("#cda2db"), new("#8e633e"), new("#e4d6b0"), new("#faf1d6") };
}
