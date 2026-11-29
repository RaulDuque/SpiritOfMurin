using Godot;
namespace SpiritOfMurin.Elements;

public sealed class RochaLajeDasMaresArt : RochaTalhadaArt
{
    internal override PixelForma Forma { get; } = new(-24, -23,
            "..............ffaaaaaa",
            "...........fffeeeeeeeeeeeeeeaaa",
            ".........ffeeeeeeeeeeeeeeeeeeeeaaaa",
            ".......ffeddeeeeeeeeeeeeeeeccbbbbbbbba",
            "......aaddcccceeeeeeeeeccccbbfffbbbbbca",
            ".....acccccffffffccccccccffffbbbbbbbbba",
            "....aaaacccccbbccffffffffbbbbbbbbbbbbbaaaa",
            "........aaaaaaaaaaaaaaaaaaaaaabaaaaabbbbbbaa",
            "......affeeeeeeeeeeeeeeeeebbccccbbbbbbbbbbbca",
            ".....accccccccceccccccccccccccbbbbfffbbbbbbca",
            "....aaacccccfffffffccccccccccfffffbbbbbbbbbbaa",
            ".....aaaaaaccccccccffffffffffbbbbbbbbbbbaaa",
            "....afffeeeaaaaaaaaaaaaaaaaaaaaaaaabaaabba",
            "..affeeeeeeeeeeeeeeeeeeccccccbbbbbbbbbbbbca",
            ".accccccccccecccccccccccccccbbbbfffbbbbbbbca",
            "aaacccccffffffffcccccccbbcffffffbbbbbbbbbbaaa",
            "...aaaacccccccccffffffffffbbbbbbbbbbbbaaaaaaa",
            "....affaaaaaaaaaaaaaaaaaaaaaaaaaabaaabbbbbbbbbba",
            "...ffeeeeeeeeeeeeeeeeeeeeecccccccbbbbbbbbbbbbbbba",
            ".aacccccbbccceccccccccccccccccccbbbbffffbbbbbbbbca",
            "aaaccccccfffffffffccccccccccccffffffbbbbbbbbbbbbbaa",
            "...aaaaaccccccccccffffffffffffbbbbbbbbbbbbbbaaaa",
            "........aaaaaaaaaaaaaaaaaaaaaaaaaaaaaabaaa");
    internal override Color[] Paleta { get; } = new Color[] { new("#342b30"), new("#67474a"), new("#936654"), new("#b98564"), new("#d8a878"), new("#f3ca94"), new("#cda2db"), new("#8e633e"), new("#e4d6b0"), new("#faf1d6") };
}
