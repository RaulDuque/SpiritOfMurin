using Godot;

namespace SpiritOfMurin.Elements;

public sealed class SalgueiroArt : ArvoreDoBosqueArt
{
    public static readonly Color Bark = new("#6a5a44"), BarkShade = new("#4a3e2e"), CutWood = new("#d8c08a");
    protected override int PrimeiraVariante => 0;
}
