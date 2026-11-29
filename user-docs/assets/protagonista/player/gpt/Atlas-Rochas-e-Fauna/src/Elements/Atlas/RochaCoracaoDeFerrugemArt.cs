using Godot;
namespace SpiritOfMurin.Elements;

public sealed class RochaCoracaoDeFerrugemArt : RochaTalhadaArt
{
    internal override PixelForma Forma { get; } = new(-20, -25,
            ".....................aaa",
            "....................acccaaaaaa",
            "...................acfccccccccaaaa",
            "..................acfeeeeeeccccccca",
            ".................accfeeeeeeeeeeeecca",
            ".......aa.......accfeeeeeeeeeeeeeecca",
            "......fccaaaa..accfeeeeeeeeeeeeeeeccca",
            ".....feeeeeccaaccfeeeeeeeeeeeeeeeeecca",
            ".....feeeeeeeeaccfeeeeeeeeeeeeeeeeeccca",
            "....feeeeeeeeaccfeeeeeeeeeeeeeeeeebeccca",
            "...afeeeeeeeeacfeeeeeeeffeeeeeeeeebbbccca",
            "..afeeeeeeeeeafeeeeeeeeeeeeeeeeeebbbbbbcca",
            "..feeeeeeeeeacfeeeeeeeeeeeeeeeeccbbbbbbbba",
            "..feeddeeeeeafeeeeeeeeeeeeeeeecccbbbbbbbba",
            ".feeeeeeeeeeacccddeeeeeeeeeeccccbbbbbbbbba",
            ".aeeeeeeeeaaaaccccceccccccccccccbbbbbbbbba",
            ".acceeeeaafcccaaaaccccccccccccccbbbbbbbbbca",
            ".acccecacfeeeeeeecacccccccbbcccbbbbbbbbbbba",
            "acccccacfeeeeeeeeecaaccccccccccbbbbbbbbbbba",
            "acccccafeeeeeeeeebeccaccccccccbbbbbbbbbbbba",
            "accccafeeeeeeeeecbbbbbccccccccbbbbbbbbbbbba",
            ".acccaccceeeeeccbbbbbbacccccccbbbbbbbbbbbba",
            "..acacccccccbbccbbbbbbaccccccbbbbbbbbbbbaa",
            "...aaaccccccddcbbbbbbbaccccccbbbbbbbbbca",
            "....aaaacccccccbbbbbaacccccccccbbccbcaa",
            "........aaaaaaaaaabaaaaaaaaaaaaaaaaaa");
    internal override Color[] Paleta { get; } = new Color[] { new("#30272b"), new("#594047"), new("#7b5550"), new("#a46f55"), new("#c58c5c"), new("#e1af77"), new("#cda2db"), new("#8e633e"), new("#e4d6b0"), new("#faf1d6") };
}
