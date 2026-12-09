using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class BarracaArt
{
    public static void Barraca(CanvasItem c, float x, float y, bool aberta, bool peixaria = false)
    {
        Color toldo1 = peixaria ? new("#2d6f9e") : ToldoAmarelo;
        Color toldo2 = peixaria ? new("#68a8d4") : ToldoBranco;

        R(c, x, y + 10, 44, 14, Contorno); R(c, x + 1, y + 11, 42, 12, Madeira); R(c, x + 1, y + 11, 42, 2, Tabua);
        R(c, x + 1, y - 22, 2, 34, MadeiraEscura); R(c, x + 41, y - 22, 2, 34, MadeiraEscura);
        R(c, x - 7, y + 20, 52, 5, SombraForte);
        R(c, x + 2, y + 21, 39, 1, MadeiraEscura);
        R(c, x + 9, y + 13, 1, 8, TabuaEscura);
        R(c, x + 24, y + 13, 1, 8, TabuaEscura);

        if (aberta)
        {
            R(c, x - 4, y - 26, 52, 10, Contorno);
            for (float i = 0; i < 50; i += 6)
            {
                R(c, x - 3 + i, y - 25, 3, 8, toldo1);
                R(c, x + i, y - 25, 3, 8, toldo2);
            }
            for (int i = 0; i < 52; i += 4)
                R(c, x - 4 + i, y - 16, 2, 2, i % 8 != 0 ? toldo1 : toldo2);

            if (peixaria)
            {
                // Bandejas com gelo e peixes frescos no balcão da Mei
                R(c, x + 4, y + 6, 15, 5, Contorno);
                R(c, x + 5, y + 7, 13, 3, new("#b7d9eb"));
                R(c, x + 6, y + 8, 5, 1, new("#4b7899"));
                R(c, x + 12, y + 8, 5, 1, new("#6b99b8"));

                R(c, x + 23, y + 6, 16, 5, Contorno);
                R(c, x + 24, y + 7, 14, 3, new("#9fc7de"));
                R(c, x + 26, y + 8, 5, 1, new("#3b6482"));
                R(c, x + 32, y + 8, 5, 1, new("#79a9c7"));
            }
            else
            {
                // Ervas penduradas e a balança da Tia Lumi
                Color herbLight = new("#95a06b");
                for (int i = 0; i < 3; i++)
                {
                    float px = x + 4 + 6 * i;
                    R(c, px, y - 16, 1, 5, Tabua);
                    R(c, px - 1, y - 11, 3, 4, BambuEscuro);
                    R(c, px, y - 11, 1, 3, herbLight);
                }
                R(c, x + 33, y - 15, 1, 5, Ferro); R(c, x + 26, y - 10, 15, 1, FerroClaro); R(c, x + 26, y - 9, 1, 5, Ferro); R(c, x + 40, y - 9, 1, 5, Ferro);
                R(c, x + 23, y - 4, 7, 2, new Color("#c9a040")); R(c, x + 37, y - 4, 7, 2, new Color("#c9a040"));
                R(c, x + 4, y + 7, 5, 4, new Color("#5f8a3a")); R(c, x + 11, y + 7, 6, 4, new Color("#a0603a")); R(c, x + 19, y + 8, 4, 3, new Color("#d08a3a"));
            }
        }
        else
        {
            R(c, x - 2, y - 24, 48, 5, Contorno); R(c, x - 1, y - 23, 46, 3, toldo1);
            for (float i = 0; i < 46; i += 6) R(c, x - 1 + i, y - 23, 3, 3, toldo2);
            R(c, x + 1, y + 11, 42, 12, new Color("#3a2c20"));
        }
    }
}