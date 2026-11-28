using Godot;
namespace SpiritOfMurin.Elements;

public sealed class RochaGemeasDoTrovaoArt : RochaTalhadaArt
{
    internal override PixelForma Forma { get; } = new(-20, -29,
            ".......aaa",
            ".......accaaaa",
            "......afccccccaaa",
            "......afeeeecccca",
            ".....afeeeeeeeeeca",
            ".....afeddefeeeeca",
            "....afeeeeefeeeeeca",
            "....afeeeefffeeeeca",
            "...acfeeeeeefeeeecca.......aa",
            "...afeeeeeeeefeeeeca......afcaaaa",
            "...afeeeeeeeefeeeecca.....afeeeccaa",
            "..acfeeeeeeefeeebccca....afeeeeeeeca",
            "..afeeeeeeefeddebbbcca..acfeeeeeeeca",
            "..afeeeeeeefeeecbbbbca..afeeeeeeeeeca",
            "..feeeeeeefeeeebbbbbbb.acfeeeeeeddeca",
            "..feeeeeeeefeecbbbbbbb.acfeeeeeeeeeeca",
            ".aceeeeeddefeccbbbbbbbaafeeeeeeeeebcca",
            ".accceeeeeeefccbbbbbbbacfeeeeeeeeebbbca",
            ".accccecccccfccbbbbbbbafeeeeeeeeecbbbbb",
            ".accccccccccccbbbbbbbbafeeeeeffecbbbbbb",
            ".accccccccccccbbbbbbbbacceeeeeeccbbbbbb",
            "acccccccccccccbbbbbbbbaccceccccccbbbbbba",
            "acccccccccccccbbbbbbbbaccccccccccbbbbbba",
            "acbbccccccccccbbbbbbbaccccccbbcccbbbbbba",
            ".acccddccccccbbbbbbbbacccccccccccbbbbbba",
            "..accccccccccbbbbbbbbaccbbccccccbbbbbbba",
            "..accccccccccbbbbbbbcaacccccccccbbbbbba",
            "...acccccccccccbbbbca..accccccccbbbbba",
            "....accccccccccccbca....acbbcccccccba",
            ".....aaaaaaaaaaaaaa......aaaaaaaaaaa");
    internal override Color[] Paleta { get; } = new Color[] { new("#22282e"), new("#424e59"), new("#687780"), new("#84939a"), new("#a8b5b1"), new("#d3d6c9"), new("#cda2db"), new("#8e633e"), new("#e4d6b0"), new("#faf1d6") };
}
