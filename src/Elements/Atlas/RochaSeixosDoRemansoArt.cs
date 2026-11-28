using Godot;
namespace SpiritOfMurin.Elements;

public sealed class RochaSeixosDoRemansoArt : RochaTalhadaArt
{
    internal override PixelForma Forma { get; } = new(-20, -19,
            ".......aaaa..........aaaaa",
            ".....afccccaaaaa....afccccaaaaaa",
            "...aafeeeeeeeeeca.aafeeeeeeeeeeca",
            "..acfeeeeeeeeeeecacfeeeeeeeeeeeeca",
            "..afeeeeeeeeeeebaffeeeeeeeeeeeeeddaa",
            ".afeeeeeeeeeeeebfeeeeeeeeeeeeeebeccca",
            ".feeeeeeeeeeecbfeeeeeeeeeeeeecbbbbbbba",
            ".accceeeeeecccfeeeeeeeeeeeccccbbbbbbba",
            ".abbcccccccccbaccccecccccccccbbbbbbbba",
            "accccccccccccbaccccccccccddccbbbbbbbbba",
            "aaccddccccaaaaccccccccccccccbbbbbbbbbba",
            "..aaccbbafeeeeeeeeacccccccccbbbbbbbbbba",
            "....aaaafeeeeeeeeeeaaccccccbbbbfaaaaa",
            ".....affeeeeeeeeeebecaaaaaaaaafeeeeeee",
            ".....feeeeeeeeeeebbbbbba.....feeeeeeeeea",
            "....feeeeeeeeecccbbbbbba....feeeddeddcbbba",
            "....acccecccccccbbbbbbbba...acceeeeccbbbba",
            "...aacccccccccccbbbbbbbba...acbbccccbbbbbba",
            ".....aaccccccccbbbbbbba....aaccccccbbbbbbba",
            ".......aaaaaaaaaaaaba........aaaaaaaaabaa");
    internal override Color[] Paleta { get; } = new Color[] { new("#252828"), new("#596363"), new("#778481"), new("#8d9691"), new("#afb6a7"), new("#d2d2b8"), new("#cda2db"), new("#8e633e"), new("#e4d6b0"), new("#faf1d6") };
}
