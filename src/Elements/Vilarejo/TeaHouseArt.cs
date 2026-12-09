using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class TeaHouseArt
{
    public static readonly Rect2[] Furniture =
    {
        new(128, 46, 72, 11),
        new(27, 61, 40, 15),
        new(33, 104, 40, 15),
        new(148, 96, 40, 15)
    };

    public static void Draw(CanvasItem canvas)
    {
        R(canvas, 0, 0, 220, 155, Contorno);
        R(canvas, 7, 19, 206, 129, Tabua);
        for (int y = 21; y < 146; y += 8)
        {
            R(canvas, 8, y, 204, 1, TabuaEscura);
            for (int x = 14 + (y % 3) * 8; x < 211; x += 28)
                R(canvas, x, y, 1, 7, Madeira);
        }
        R(canvas, 7, 6, 206, 17, Plaster);
        R(canvas, 7, 19, 206, 4, MadeiraEscura);
        R(canvas, 100, 141, 20, 13, Tabua);
        R(canvas, 95, 67, 32, 69, new Color("#724642"));
        R(canvas, 97, 69, 28, 65, new Color("#a76955"));
        R(canvas, 100, 71, 1, 61, Palha);
        R(canvas, 121, 71, 1, 61, Palha);
        for (int i = 0; i < 5; i++)
        {
            R(canvas, 24 + i * 14, 26, 12, 9, MadeiraEscura);
            R(canvas, 25 + i * 14, 27, 10, 3, Parede2);
        }
        for (int i = 0; i < Furniture.Length; i++)
        {
            var table = Furniture[i];
            float x = table.Position.X, y = table.Position.Y, w = table.Size.X, h = table.Size.Y;
            R(canvas, x, y + 4, w + 3, h, Sombra);
            R(canvas, x, y, w, h + 2, MadeiraEscura);
            R(canvas, x + 1, y + 1, w - 2, h - 4, Madeira);
            R(canvas, x + 2, y + 1, w - 4, 1, Palha);
            R(canvas, x + w * 0.5f - 4, y + 2, 8, 5, BlueTile);
            R(canvas, x + w * 0.5f - 3, y + 2, 6, 1, Parede2);
            R(canvas, x + 7, y + 4, 3, 3, Parede2);
            R(canvas, x + w - 9, y + 4, 3, 3, Parede2);
            if (i > 0)
            {
                R(canvas, x + 7, y + h + 5, 9, 5, TabuaEscura);
                R(canvas, x + w - 16, y + h + 5, 9, 5, TabuaEscura);
            }
        }
    }
}
