using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class CasaArt
{
    public static Vector2 Casa(CanvasItem c, float x, float y, float w, float h, bool telha, bool janelaAcesa)
    {
        float eaves = Mathf.Round(h * 0.52f), doorHeight = Mathf.Round(h * 0.31f);
        float door = x + w / 2f;
        R(c, x + 7, y + h - 4, w + 9, 11, SombraForte);
        R(c, x, y + eaves - 4, w, h - eaves + 4, Contorno);
        R(c, x + 4, y + eaves, w - 8, h - eaves - 4, Plaster);
        R(c, x + 4, y + eaves, w - 8, 7, Parede2);
        R(c, x + 1, y + h - 7, w - 2, 7, Pedra);
        for (float post = x + 4; post < x + w; post += w / 3f)
        {
            R(c, post, y + eaves, 4, h - eaves - 4, MadeiraEscura);
            R(c, post + 1, y + eaves + 4, 1, h - eaves - 8, Madeira);
        }
        R(c, door - 10, y + h - doorHeight, 20, doorHeight, MadeiraEscura);
        R(c, door - 8, y + h - doorHeight + 3, 16, doorHeight - 3, Contorno);
        R(c, door - 10, y + h, 20, 3, Pedra);
        R(c, door - 13, y + h + 3, 26, 2, Parede2);

        var window = new Vector2(x + w * 0.14f, y + eaves + 13);
        var glow = janelaAcesa ? new Color("#edb76c") : InkRoof;
        foreach (float windowX in new[] { window.X, x + w * 0.73f })
        {
            R(c, windowX - 2, window.Y - 2, 16, 17, MadeiraEscura);
            R(c, windowX, window.Y, 12, 13, glow);
            for (int i = 3; i <= 9; i += 3) R(c, windowX + i, window.Y, 1, 13, Madeira);
            R(c, windowX, window.Y + 6, 12, 1, Madeira);
        }
        R(c, door + 16, y + eaves + 6, 6, 10, Contorno);
        R(c, door + 17, y + eaves + 7, 4, 8, janelaAcesa ? LanternaClara : Lanterna);
        for (float detail = x + 7; detail < x + w - 5; detail += 11)
        {
            R(c, detail, y + h - 5, 1, 3, FerroClaro);
            R(c, detail + 2, y + h - 7, 5, 1, Parede2);
        }
        R(c, door - 3, y + h - 2, 6, 1, Tabua);
        TelhadoMurimArt.TelhadoMurim(c, x - 8, y, w + 16, eaves + 5, telha);
        return window;
    }
}
