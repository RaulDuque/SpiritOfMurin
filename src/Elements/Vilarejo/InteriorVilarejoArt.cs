using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class InteriorVilarejoArt
{
    public static void Interior(CanvasItem c, bool forge)
    {
        R(c, 0, 0, 220, 155, Contorno);
        R(c, 7, 20, 206, 128, forge ? Pedra : Madeira);
        for (int i = 23; i < 148; i += 9) R(c, 8, i, 204, 1, forge ? FerroClaro : TabuaEscura);
        R(c, 7, 6, 206, 20, Plaster);
        R(c, 7, 19, 206, 5, MadeiraEscura);
        R(c, 10, 8, 5, 18, MadeiraEscura);
        R(c, 205, 8, 5, 18, MadeiraEscura);
        R(c, 99, 140, 22, 14, Tabua);

        if (forge)
        {
            R(c, 20, 29, 48, 32, Terra2);
            for (int y = 32; y < 60; y += 6)
                for (int x = 23; x < 67; x += 8)
                    R(c, x + y % 4, y, 7, 4, Pedra);
            ForjaArt.Forja(c, 28, 37, 2);
            BarrilArt.Barril(c, 72, 37, open: true);
            BarrilArt.Barril(c, 89, 35, open: false);
            BigornaArt.Bigorna(c, 76, 82, false);
            R(c, 140, 31, 44, 14, MadeiraEscura);
            R(c, 140, 31, 44, 3, Tabua);
            for (int k = 0; k < 4; k++) R(c, 145 + k * 9, 33, 2, 11, FerroClaro);
        }
        else
        {
            R(c, 27, 35, 31, 45, MadeiraEscura);
            R(c, 29, 37, 27, 15, Plaster);
            R(c, 29, 52, 27, 25, BlueTile);
            R(c, 147, 49, 43, 25, MadeiraEscura);
            R(c, 149, 50, 39, 18, Tabua);
            R(c, 151, 50, 35, 1, Parede2);
            R(c, 151, 64, 35, 1, TabuaEscura);
            R(c, 153, 70, 3, 8, MadeiraEscura);
            R(c, 181, 70, 3, 8, MadeiraEscura);
            R(c, 156, 54, 8, 6, Parede);
            R(c, 169, 57, 4, 5, Lanterna);
            R(c, 86, 77, 49, 34, new Color("#674744"));
            R(c, 89, 80, 43, 28, new Color("#8f624f"));
            for (int i = 0; i < 6; i++)
            {
                R(c, 89 + 7 * i, 82, 4, 2, Parede2);
                R(c, 89 + 7 * i, 104, 4, 2, Parede2);
            }
            R(c, 108, 90, 7, 1, Palha);
            R(c, 107, 91, 9, 3, Palha);
            R(c, 108, 94, 7, 1, Palha);
            BarrilArt.Barril(c, 190, 31, open: false);
        }
    }
}
