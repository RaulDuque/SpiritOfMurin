using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class CasaArt
{
    public static Vector2 Casa(CanvasItem c, float x, float y, float w, float h, bool telha, bool janelaAcesa, int facing = 0)
    {
        return facing switch
        {
            1 => CasaCostas(c, x, y, w, h, telha),
            2 => CasaLateralOeste(c, x, y, w, h, telha, janelaAcesa),
            _ => CasaFrente(c, x, y, w, h, telha, janelaAcesa)
        };
    }

    private static Vector2 CasaFrente(CanvasItem c, float x, float y, float w, float h, bool telha, bool janelaAcesa)
    {
        float eaves = Mathf.Round(h * 0.52f), doorHeight = Mathf.Round(h * 0.31f);
        float door = x + w / 2f;
        R(c, x + 7, y + h - 4, w + 9, 11, SombraForte);
        R(c, x, y + eaves - 4, w, h - eaves + 4, Contorno);
        R(c, x + 4, y + eaves, w - 8, h - eaves - 4, Plaster);
        R(c, x + 4, y + eaves, w - 8, 7, Parede2);
        R(c, x + 1, y + h - 7, w - 2, 7, Pedra);
        R(c, x + 3, y + eaves + 5, w - 6, 3, TabuaEscura);
        float sill = y + h - 16;
        R(c, x + 5, sill, w - 10, 9, TabuaEscura);
        for (float plank = x + 6; plank < x + w - 7; plank += 5)
        {
            R(c, plank, sill + 1, 4, 7, Madeira.Lightened(0.10f));
            R(c, plank, sill + 1, 1, 6, Tabua);
        }
        for (float post = x + 4; post < x + w; post += w / 3f)
        {
            R(c, post, y + eaves, 4, h - eaves - 4, MadeiraEscura);
            R(c, post + 1, y + eaves + 4, 1, h - eaves - 8, Madeira);
        }

        // Porta de entrada dupla com moldura e degraus
        R(c, door - 10, y + h - doorHeight, 20, doorHeight, MadeiraEscura);
        R(c, door - 8, y + h - doorHeight + 3, 16, doorHeight - 3, Contorno);
        R(c, door - 7, y + h - doorHeight + 4, 14, doorHeight - 7, Madeira);
        R(c, door, y + h - doorHeight + 4, 1, doorHeight - 7, Contorno);
        for (int slat = -5; slat <= 5; slat += 3)
            R(c, door + slat, y + h - doorHeight + 6, 1, doorHeight - 10, TabuaEscura);
        R(c, door - 8, y + h - doorHeight + 10, 16, 2, TabuaEscura);
        R(c, door - 2, y + h - 12, 1, 2, Palha);
        R(c, door + 2, y + h - 12, 1, 2, Palha);
        R(c, door - 15, y + h - 1, 30, 3, MadeiraEscura);
        R(c, door - 11, y + h + 2, 22, 3, Pedra);
        R(c, door - 12, y + h + 5, 24, 1, Parede2);

        // Janelas quadriculadas
        var window = new Vector2(x + w * 0.14f, y + eaves + 13);
        var glow = janelaAcesa ? new Color("#edb76c") : InkRoof;
        foreach (float windowX in new[] { window.X, x + w * 0.73f })
        {
            R(c, windowX - 2, window.Y - 2, 16, 17, MadeiraEscura);
            R(c, windowX, window.Y, 12, 13, glow);
            for (int i = 3; i <= 9; i += 3) R(c, windowX + i, window.Y, 1, 13, Madeira);
            R(c, windowX, window.Y + 6, 12, 1, Madeira);
            R(c, windowX - 3, window.Y + 13, 18, 2, Tabua);
            R(c, windowX - 2, window.Y - 2, 16, 1, Tabua);
        }

        // Par de lanternas nas laterais da fachada (como na referência)
        Color lanternaCor = janelaAcesa ? LanternaClara : Lanterna;
        R(c, x + 5, y + eaves + 7, 5, 9, Contorno);
        R(c, x + 6, y + eaves + 8, 3, 7, lanternaCor);
        R(c, x + w - 10, y + eaves + 7, 5, 9, Contorno);
        R(c, x + w - 9, y + eaves + 8, 3, 7, lanternaCor);

        for (float detail = x + 7; detail < x + w - 5; detail += 11)
        {
            R(c, detail, y + h - 5, 1, 3, FerroClaro);
            R(c, detail + 2, y + h - 7, 5, 1, Parede2);
        }
        R(c, door - 3, y + h - 2, 6, 1, Tabua);
        TelhadoMurimArt.TelhadoMurim(c, x - 8, y, w + 16, eaves + 5, telha);
        return window;
    }

    /// <summary>
    /// Casa de costas para o jogador (facing = 1): porta voltada para a avenida norte,
    /// mostrando telhado completo, parede traseira fechada sem porta e detalhes de quintal no sul.
    /// </summary>
    private static Vector2 CasaCostas(CanvasItem c, float x, float y, float w, float h, bool telha)
    {
        float eaves = Mathf.Round(h * 0.56f);
        R(c, x + 7, y + h - 4, w + 9, 11, SombraForte);
        R(c, x, y + eaves - 4, w, h - eaves + 4, Contorno);
        R(c, x + 4, y + eaves, w - 8, h - eaves - 4, Plaster);
        R(c, x + 4, y + eaves, w - 8, 8, Parede2);
        R(c, x + 1, y + h - 7, w - 2, 7, Pedra);

        // Travessas e pilares traseiros de madeira (parede fechada)
        R(c, x + 4, y + eaves + Mathf.Round((h - eaves) * 0.48f), w - 8, 3, MadeiraEscura);
        for (float post = x + 4; post < x + w; post += w / 3f)
        {
            R(c, post, y + eaves, 4, h - eaves - 4, MadeiraEscura);
            R(c, post + 1, y + eaves + 3, 1, h - eaves - 7, Madeira);
        }

        // Duas pequenas janelas altas de ventilação (sem brilho frontal)
        float ventY = y + eaves + 9f;
        foreach (float vx in new[] { x + w * 0.24f - 6f, x + w * 0.76f - 6f })
        {
            R(c, vx - 1, ventY - 1, 14, 9, MadeiraEscura);
            R(c, vx, ventY, 12, 7, InkRoof);
            R(c, vx + 5, ventY, 2, 7, Madeira);
        }

        // Props traseiros encostados na parede sul (barril e lenha)
        BarrilArt.Barril(c, x + 10, y + h - 14, open: false);
        for (int i = 0; i < 4; i++)
        {
            R(c, x + w - 26 + i * 4, y + h - 6, 4, 4, MadeiraEscura);
            R(c, x + w - 25 + i * 4, y + h - 5, 2, 2, Tabua);
        }
        for (int i = 0; i < 3; i++)
        {
            R(c, x + w - 24 + i * 4, y + h - 9, 4, 3, MadeiraEscura);
            R(c, x + w - 23 + i * 4, y + h - 8, 2, 1, Tabua);
        }

        TelhadoMurimArt.TelhadoMurim(c, x - 8, y, w + 16, eaves + 6, telha);
        return new Vector2(x + w * 0.5f, ventY);
    }

    /// <summary>
    /// Casa lateral (facing = 2): parede traseira fechada encostada nos cercados a leste
    /// e varanda de madeira com degraus, porta e lanternas abrindo para a rua a oeste.
    /// </summary>
    private static Vector2 CasaLateralOeste(CanvasItem c, float x, float y, float w, float h, bool telha, bool janelaAcesa)
    {
        float eaves = Mathf.Round(h * 0.52f);
        float porchW = 14f;
        float bodyX = x + porchW;
        float bodyW = w - porchW;

        R(c, x + 5, y + h - 4, w + 8, 10, SombraForte);

        // Deck/varanda oeste com degraus voltados para a rua
        R(c, x + 2, y + eaves + 4, porchW + 2, h - eaves - 2, Contorno);
        R(c, x + 3, y + eaves + 5, porchW, h - eaves - 5, TabuaEscura);
        for (float py = y + eaves + 7; py < y + h - 2; py += 5)
            R(c, x + 3, py, porchW - 1, 3, Tabua);

        // Degraus de acesso na borda oeste
        float doorY = y + h * 0.60f;
        R(c, x - 4, doorY - 8, 7, 18, Contorno);
        R(c, x - 3, doorY - 7, 3, 16, Pedra);
        R(c, x, doorY - 7, 3, 16, Tabua);

        // Corpo da casa (parede lateral sul visível + parede traseira leste fechada)
        R(c, bodyX, y + eaves - 4, bodyW, h - eaves + 4, Contorno);
        R(c, bodyX + 4, y + eaves, bodyW - 8, h - eaves - 4, Plaster);
        R(c, bodyX + 4, y + eaves, bodyW - 8, 7, Parede2);
        R(c, bodyX + 1, y + h - 7, bodyW - 2, 7, Pedra);

        // Pilares de madeira
        R(c, bodyX + 3, y + eaves, 4, h - eaves - 4, MadeiraEscura);
        R(c, bodyX + bodyW * 0.5f, y + eaves, 4, h - eaves - 4, MadeiraEscura);
        R(c, bodyX + bodyW - 7, y + eaves, 4, h - eaves - 4, MadeiraEscura);

        // Porta na parede oeste abrindo sobre a varanda
        R(c, bodyX - 2, doorY - 10, 6, 20, MadeiraEscura);
        R(c, bodyX - 1, doorY - 8, 4, 16, Contorno);

        // Janela lateral na face sul
        var window = new Vector2(bodyX + bodyW * 0.24f, y + eaves + 12);
        var glow = janelaAcesa ? new Color("#edb76c") : InkRoof;
        R(c, window.X - 2, window.Y - 2, 16, 16, MadeiraEscura);
        R(c, window.X, window.Y, 12, 12, glow);
        R(c, window.X + 4, window.Y, 1, 12, Madeira);
        R(c, window.X + 8, window.Y, 1, 12, Madeira);
        R(c, window.X, window.Y + 6, 12, 1, Madeira);

        // Lanternas na beirada da varanda oeste
        R(c, x + 5, y + eaves + 6, 5, 9, Contorno);
        R(c, x + 6, y + eaves + 7, 3, 7, janelaAcesa ? LanternaClara : Lanterna);
        R(c, x + 5, y + h - 18, 5, 9, Contorno);
        R(c, x + 6, y + h - 17, 3, 7, janelaAcesa ? LanternaClara : Lanterna);

        TelhadoMurimArt.TelhadoMurimLateral(c, bodyX - 8, y, bodyW + 14, eaves + 6, telha);
        return window;
    }
}