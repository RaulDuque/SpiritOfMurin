using Godot;
namespace SpiritOfMurin.Elements;

public sealed class RochaAltarDeMusgoArt : RochaTalhadaArt
{
    internal override PixelForma Forma { get; } = new(-20, -20,
            "................d",
            ".............addddddddddddddd",
            "...........adfffffffffffdddddd",
            "..........dffdddddddddddffdddddd",
            ".........dfdddddddddddddddddddddd",
            ".......affddddddddddddddddddddddddd",
            "......afddddddddddddddddddddddddda",
            ".....acddddddddddddddddddddddddcccaa",
            "....afdddddddddddddddddddddddddecccca",
            "....fdddddddddddddddddddddddddbbbbbccaa",
            "...fddddddddddddddeeeeeeeeddddbbbbbbbbba",
            "...acddddeeeedddeeeeeeeecccddbbbbbbbbbba",
            "..acccdceeeeeedeeeeeeeccccccdbbbbbbbbbbba",
            "..accbbcccceccccccbbcccccccbbbbbbbbbbbbba",
            ".accccccccccccccccccccccccbbbbbbbbbbbbbba",
            ".accccccccccccccccccccccccbbbbbbbbbbbbbba",
            "aacbbccccccccccccccccccccbbbbbbbbbbbbbbbba",
            "..aacccccbbccccccccbbccccbbbbbbbbbbbbbbbba",
            "....aacddcccccccccccccccbbbbbbbbbbbbcaaa",
            "......aacccccccccccccccccccccccbccaaa",
            "........aaaaaaaaaaaaaaaaaaaaaaaaaa");
    internal override Color[] Paleta { get; } = new Color[] { new("#242e28"), new("#4e5747"), new("#72785d"), new("#788856"), new("#96a35e"), new("#bbc580"), new("#cda2db"), new("#8e633e"), new("#e4d6b0"), new("#faf1d6") };
}
