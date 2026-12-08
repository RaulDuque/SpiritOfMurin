using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class BigornaArt
{
    public static void Bigorna(CanvasItem c, float x, float y, bool silhueta)
    {
        var col = silhueta ? Silhueta : Ferro;
        R(c, x - 8, y - 8, 16, 3, col); R(c, x - 10, y - 8, 3, 2, col); R(c, x - 4, y - 5, 8, 4, col); R(c, x - 6, y - 1, 12, 3, col);
        if (!silhueta) R(c, x - 8, y - 8, 16, 1, FerroClaro);
        if (!silhueta)
        {
            R(c, x - 4, y - 4, 2, 3, FerroClaro);
            R(c, x - 6, y, 12, 1, SombraForte);
        }
    }
}
