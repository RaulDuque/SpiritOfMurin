using Godot;

namespace SpiritOfMurin.Elements;

public sealed class PinheiroArt : ArvoreDoBosqueArt
{
    public static readonly Color Bark = new("#5a3e28"), BarkShade = new("#3e2a1a"), CutWood = new("#c9a26a"), CutRing = new("#8a6a3e");
    protected override int PrimeiraVariante => 5;
}
