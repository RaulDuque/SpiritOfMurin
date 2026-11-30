using Godot;
namespace SpiritOfMurin.Elements;

public sealed class RochaEspiralDoTempoArt : RochaTalhadaArt
{
    internal override PixelForma Forma { get; } = new(-20, -26,
            "..............aaaa",
            ".............accccaaaaaaaa",
            "............afccccccccccccaaaa",
            "...........afeeeffeeecccddcccca",
            ".........aafeeeeeeeeeeeeddeeecca",
            "........acfeeeeeeeeeeeeeeeeeeecca",
            ".......acfeeeeebbbbbbbbbbeeeeeccca",
            "......acfeeeeebbffffffffbbeeeeeddca",
            ".....accfeeeebbfbbbbbbbbfbbbeeecccca",
            ".....acfeeeebbfbbbbbbbbbbffbbeeecccca",
            "....acfeeeeebfbbbbfffffbbbbfeebcccccca",
            "....afeeeeeebfbebfbbbbffbebeecbbbccccca",
            "...afeeeeeeebfbebfbbfbbfbeeccbbbbbbbccca",
            "...feeeeeeeebfbebfbbfbbfbccccbbbbbbbbbca",
            "...acceeeeeebffbbbfffbbfbcccbbbbbbbbbbca",
            "..accccceeeeebfbbbbbbbfbbcddbbbbbbbbbbcca",
            "..accccccccecbbffbbbfffbcccbbbbbbbbbbbbca",
            "..acccccccccccbbbffffbbccccbbbbbbbbbbbbca",
            ".accccccccccccccbbbbbccccccbbbbbbbbbbbbca",
            ".accccccccccccccccccccccccbbbbbbbbbbbbbcca",
            "acccccccccccccccccccccccccbbbbbbbbbbbbbbca",
            "accccccbbccccccccccccccccbbbbbbbbbbbbbbbca",
            ".aacccccccccbbcbbccccccccbbbbbbbbbbbbbcaa",
            "...aacccccccccccccccccccbbbbbbbbbbbbcaa",
            ".....aacccccccccccccccccbbbbbbbbbbcaa",
            ".......aaccccccccccccccccccccccbcaa",
            ".........aaaaaaaaaaaaaaaaaaaaaaaa");
    internal override Color[] Paleta { get; } = new Color[] { new("#302b2c"), new("#625951"), new("#85796c"), new("#a3977e"), new("#b9aa89"), new("#e6d6ac"), new("#cda2db"), new("#8e633e"), new("#e4d6b0"), new("#faf1d6") };
}
