using Godot;
namespace SpiritOfMurin.Elements;

public sealed class RochaPortaDoVentoArt : RochaTalhadaArt
{
    internal override PixelForma Forma { get; } = new(-23, -28,
            "...............aaaaa",
            "..............acccccaaaaaaaaa",
            "............aacfcccccccccccccaaaaa",
            "...........accfeeeeeeeeecccccccccca",
            "..........accfeeeeeeeeeeeeeeeeeeecca",
            ".........accfeeeeeeeeeeeeeeeeeeeeecca",
            ".......aaccfeeeeeeeeeeeeeeeeeeeeeeccca",
            "......acccfeeeeeeeeeeeeeeeeeeeeeeeebbca",
            ".....acccfeeeeeeeeeeeeeeeeeeeeffeeeecccaa",
            ".....accfeeeeeeeeeeeeeeebbeeeeeeeeeeccccca",
            "....accfeeeeeeeeeeeeeebbbbbeeeeeeeebeccccca",
            "....acfeeeeeeeeeeebbbb....bbbeeeeebbbbccccca",
            "....afeeeeeeeeeeebbb.......bbbeeecbbbbbbcccca",
            "...afeeeeeeeeeeeebb..........bbbcbbbbbbbbbbcca",
            "...feeeeeeeeeeeebbb...........bbcbbbbbbbbbbbba",
            "...acceeeeeeeeebbb............cbbbbbbbbbbbbbbca",
            "..accccccceeeeebb..............bbbbbbbbbbbbbbca",
            "..accccccccccebbb..............bbbbbbbbbbbbbbca",
            ".accccccccccccbb...............bbbbbbbbbbbbbbcca",
            ".accccccccccccbb................bbbbbbbbbbbbbbca",
            ".accccccccccccbb................bbbbbbbbbbbbbbca",
            "acccccccccccccbb.................bbbbbbbbbbbbbca",
            "acccccccccccbbbb.................bbbbbbbbbbbbbcca",
            ".aacccccccccccbb.................bbbbbbbbbbbbbcaa",
            "...accccccccccbb.................bbbbbbbbbbbcaa",
            "....aaccccccccbb.................bbbbbbbbccaa",
            "......acccccccbb.................bbbbbbccaa",
            ".......aacccccbb.................bbcbccaa",
            ".........aaaaabb.................bbaaaa");
    internal override Color[] Paleta { get; } = new Color[] { new("#322f2d"), new("#685d50"), new("#897e68"), new("#9b9279"), new("#b5ab90"), new("#d1c8a3"), new("#cda2db"), new("#8e633e"), new("#e4d6b0"), new("#faf1d6") };
}
