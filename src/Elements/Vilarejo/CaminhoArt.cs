using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

public static class CaminhoArt
{
    /// <summary>
    /// Desenha os caminhos internos da vila:
    /// - Trechos principais (>= 20 px) usam estrada de blocos de pedra assentados em terra batida;
    /// - Ramificações estreitas (< 20 px) usam trilha de terra batida com pedras soltas;
    /// - Trechos marcados com passarelaMadeira = true usam tablado de madeira.
    /// </summary>
    public static void Caminho(CanvasItem c, Rect2 r, bool passarelaMadeira = false)
    {
        bool horizontal = r.Size.X >= r.Size.Y;
        float espessura = horizontal ? r.Size.Y : r.Size.X;

        if (passarelaMadeira)
        {
            PassarelaMadeira(c, r, horizontal);
            return;
        }

        if (espessura >= 20f)
        {
            EstradaBlocos(c, r, horizontal);
            return;
        }

        TrilhaTerraEPedras(c, r, horizontal);
    }

    /// <summary>
    /// Desenha a curva em "L" (Norte -> Leste) da estrada de blocos como uma peça única,
    /// com canto externo chanfrado e canto interno suavizado, sem sobrepor fileiras.
    /// </summary>
    public static void CurvaBlocosNorteLeste(CanvasItem c, Rect2 r)
    {
        Color bordaGrama = new("#495932");
        Color terraRejunte = new("#5c4e38");
        Color terraBorda = new("#756347");
        Color pedraContorno = new("#3f434a");
        Color pedraEscura = new("#5e646e");
        Color pedraMedia = new("#7d848f");
        Color pedraClara = new("#a3abb8");
        Color pedraQuente = new("#948c7d");
        Color musgo = new("#586e3b");

        float x0 = r.Position.X;
        float y0 = r.Position.Y;
        float w = r.Size.X;
        float h = r.Size.Y;

        // 1. Leito de terra chanfrado no canto inferior-esquerdo (externo da curva)
        // Linha superior (continua a largura vertical) e vai alargando suave até a largura total
        for (float py = 0; py < h; py += 2f)
        {
            float t = py / h;
            // Chanfro suave nos primeiros 6 px do canto externo (inferior-esquerdo)
            float cutLeft = py > h - 6f ? (py - (h - 6f)) * 0.8f : 0f;
            float left = x0 + cutLeft;
            float rowW = w - cutLeft;

            R(c, left - 1f, y0 + py, rowW + 2f, 2f, bordaGrama);
            R(c, left, y0 + py, rowW, 2f, terraBorda);
            if (py >= 1f && py <= h - 2f)
                R(c, left + 1f, y0 + py, Mathf.Max(2f, rowW - 2f), 2f, terraRejunte);
        }

        // 2. Fileiras contínuas de blocos acompanhando toda a largura do cotovelo sem emenda
        const float blockH = 5f;
        const float baseBlockW = 8f;
        int row = 0;
        for (float y = y0 + 1f; y <= y0 + h - blockH; y += blockH, row++)
        {
            float cutLeft = (y + blockH > y0 + h - 5f) ? 4f : 0f;
            float offset = (row % 2) * 4f;
            float startX = x0 + 2f + cutLeft + offset;
            float endX = x0 + w - 1f;

            for (float x = startX; x < endX - 3f; )
            {
                uint hash = PlainsGenerator.Hash(51, (int)x, row + 100, 15);
                float bw = baseBlockW + (hash % 4) - 1f;
                if (x + bw > endX) bw = endX - x;
                if (bw < 4f) break;

                DesenharBloco(c, x, y, bw, blockH, hash, pedraContorno, pedraEscura, pedraMedia, pedraClara, pedraQuente, musgo);
                x += bw + 1f;
            }
        }
    }

    private static void EstradaBlocos(CanvasItem c, Rect2 r, bool horizontal)
    {
        Color bordaGrama = new("#495932");
        Color terraRejunte = new("#5c4e38");
        Color terraBorda = new("#756347");
        Color pedraContorno = new("#3f434a");
        Color pedraEscura = new("#5e646e");
        Color pedraMedia = new("#7d848f");
        Color pedraClara = new("#a3abb8");
        Color pedraQuente = new("#948c7d");
        Color musgo = new("#586e3b");

        const int step = 4;
        if (horizontal)
        {
            float cy = r.GetCenter().Y;
            for (float x = r.Position.X; x < r.End.X; x += step)
            {
                float w = Mathf.Min(step, r.End.X - x);
                float nTop = ((PlainsGenerator.Hash(51, (int)(x / 8), (int)cy, 1) & 1023) / 1023f - 0.5f) * 2.5f;
                float nBot = ((PlainsGenerator.Hash(51, (int)(x / 8), (int)cy, 2) & 1023) / 1023f - 0.5f) * 2.5f;
                float top = r.Position.Y + nTop;
                float h = Mathf.Max(8f, (r.End.Y + nBot) - top);

                R(c, x, top - 1f, w, h + 2f, bordaGrama);
                R(c, x, top, w, h, terraBorda);
                R(c, x, top + 1f, w, h - 2f, terraRejunte);
            }

            const float blockH = 5f;
            const float baseBlockW = 8f;
            int row = 0;
            for (float y = r.Position.Y + 1f; y <= r.End.Y - blockH; y += blockH, row++)
            {
                float offset = (row % 2) * 4f;
                for (float x = r.Position.X + offset; x < r.End.X - 2f; )
                {
                    uint h = PlainsGenerator.Hash(51, (int)x, row, 9);
                    float bw = baseBlockW + (h % 4) - 1f;
                    if (x + bw > r.End.X) bw = r.End.X - x;
                    if (bw < 4f) break;

                    bool borda = (y <= r.Position.Y + 2f) || (y >= r.End.Y - blockH - 2f);
                    if (!(borda && (h % 8 == 0)))
                        DesenharBloco(c, x, y, bw, blockH, h, pedraContorno, pedraEscura, pedraMedia, pedraClara, pedraQuente, musgo);

                    x += bw + 1f;
                }
            }
        }
        else
        {
            float cx = r.GetCenter().X;
            for (float y = r.Position.Y; y < r.End.Y; y += step)
            {
                float h = Mathf.Min(step, r.End.Y - y);
                float nLeft = ((PlainsGenerator.Hash(51, (int)cx, (int)(y / 8), 3) & 1023) / 1023f - 0.5f) * 2.5f;
                float nRight = ((PlainsGenerator.Hash(51, (int)cx, (int)(y / 8), 4) & 1023) / 1023f - 0.5f) * 2.5f;
                float left = r.Position.X + nLeft;
                float w = Mathf.Max(8f, (r.End.X + nRight) - left);

                R(c, left - 1f, y, w + 2f, h, bordaGrama);
                R(c, left, y, w, h, terraBorda);
                R(c, left + 1f, y, w - 2f, h, terraRejunte);
            }

            const float blockH = 5f;
            const float baseBlockW = 7f;
            int row = 0;
            for (float y = r.Position.Y + 1f; y <= r.End.Y - blockH; y += blockH, row++)
            {
                float offset = (row % 2) * 3.5f;
                for (float x = r.Position.X + 2f + offset; x < r.End.X - 3f; )
                {
                    uint h = PlainsGenerator.Hash(51, (int)x, row, 10);
                    float bw = baseBlockW + (h % 4) - 1f;
                    if (x + bw > r.End.X - 1f) bw = (r.End.X - 1f) - x;
                    if (bw < 4f) break;

                    bool borda = (x <= r.Position.X + 5f) || (x + bw >= r.End.X - 4f);
                    if (!(borda && (h % 8 == 0)))
                        DesenharBloco(c, x, y, bw, blockH, h, pedraContorno, pedraEscura, pedraMedia, pedraClara, pedraQuente, musgo);

                    x += bw + 1f;
                }
            }
        }
    }

    private static void DesenharBloco(
        CanvasItem c, float x, float y, float w, float h, uint hash,
        Color contorno, Color escura, Color media, Color clara, Color quente, Color musgo)
    {
        Color corpo = (hash % 6) switch
        {
            0 => quente,
            1 => escura,
            2 => media.Lerp(quente, 0.45f),
            _ => media
        };

        R(c, x, y + 1f, w, h - 1f, contorno);
        R(c, x + 1f, y, w - 2f, h, contorno);
        R(c, x + 1f, y + 1f, w - 2f, h - 2f, corpo);
        R(c, x + 1f, y + 1f, Mathf.Max(2f, w - 3f), 1f, clara);
        if (h >= 5f)
            R(c, x + 1f, y + h - 2f, w - 2f, 1f, escura);

        if (hash % 11 == 0)
            R(c, x, y + h - 1f, 2f, 1f, musgo);
        else if (hash % 9 == 0 && w >= 6f)
            R(c, x + 2f, y + 2f, 2f, 1f, escura);
    }

    private static void PassarelaMadeira(CanvasItem c, Rect2 r, bool horizontal)
    {
        Color sombraChao = new("#3b4426");
        Color madeiraEscura = new("#5c4128");
        Color madeiraBase = new("#7d5938");
        Color madeiraMedia = new("#946c46");
        Color madeiraLuz = new("#ab8056");
        Color junta = new("#3d2918");
        Color prego = new("#2b1d12");

        if (horizontal)
        {
            float y0 = r.Position.Y + 1f;
            float h = Mathf.Max(10f, r.Size.Y - 2f);

            R(c, r.Position.X, y0 + h, r.Size.X, 2f, sombraChao);
            R(c, r.Position.X, y0, r.Size.X, 2f, madeiraEscura);
            R(c, r.Position.X, y0 + h - 2f, r.Size.X, 2f, madeiraEscura);

            const float plankW = 5f;
            int idx = 0;
            for (float x = r.Position.X; x < r.End.X; x += plankW, idx++)
            {
                float w = Mathf.Min(plankW - 1f, r.End.X - x);
                if (w <= 0f) break;

                uint hash = PlainsGenerator.Hash(41, idx, (int)y0, 11);
                Color body = (hash % 4) switch
                {
                    0 => madeiraMedia,
                    1 => madeiraEscura.Lerp(madeiraBase, 0.65f),
                    _ => madeiraBase
                };

                R(c, x + w, y0 + 1f, 1f, h - 2f, junta);
                R(c, x, y0 + 2f, w, h - 4f, body);
                R(c, x, y0 + 2f, 1f, h - 4f, madeiraLuz);
                R(c, x, y0 + h - 3f, w, 1f, madeiraEscura);

                if (w >= 3f && (hash % 2 == 0))
                {
                    R(c, x + 1f, y0 + 3f, 1f, 1f, prego);
                    R(c, x + 1f, y0 + h - 4f, 1f, 1f, prego);
                }
            }
        }
        else
        {
            float x0 = r.Position.X + 1f;
            float w = Mathf.Max(10f, r.Size.X - 2f);

            R(c, x0 - 1f, r.Position.Y, 1f, r.Size.Y, sombraChao);
            R(c, x0 + w, r.Position.Y, 2f, r.Size.Y, sombraChao);
            R(c, x0, r.Position.Y, 2f, r.Size.Y, madeiraEscura);
            R(c, x0 + w - 2f, r.Position.Y, 2f, r.Size.Y, madeiraEscura);

            const float plankH = 5f;
            int idx = 0;
            for (float y = r.Position.Y; y < r.End.Y; y += plankH, idx++)
            {
                float h = Mathf.Min(plankH - 1f, r.End.Y - y);
                if (h <= 0f) break;

                uint hash = PlainsGenerator.Hash(41, (int)x0, idx, 12);
                Color body = (hash % 4) switch
                {
                    0 => madeiraMedia,
                    1 => madeiraEscura.Lerp(madeiraBase, 0.65f),
                    _ => madeiraBase
                };

                R(c, x0 + 1f, y + h, w - 2f, 1f, junta);
                R(c, x0 + 2f, y, w - 4f, h, body);
                R(c, x0 + 2f, y, w - 4f, 1f, madeiraLuz);
                R(c, x0 + w - 3f, y, 1f, h, madeiraEscura);

                if (h >= 3f && (hash % 2 == 0))
                {
                    R(c, x0 + 3f, y + 1f, 1f, 1f, prego);
                    R(c, x0 + w - 4f, y + 1f, 1f, 1f, prego);
                }
            }
        }
    }

    private static void TrilhaTerraEPedras(CanvasItem c, Rect2 r, bool horizontal)
    {
        Color bordaGrama = new("#495932");
        Color bordaSuave = new("#69583d");
        Color terraBase = new("#86704f");
        Color terraQuente = new("#9c845e");
        Color poeira = new("#b39b72");
        Color pedraContorno = new("#4d4a42");
        Color pedraCorpo = new("#858278");
        Color pedraLuz = new("#aba79b");

        const int step = 3;

        if (horizontal)
        {
            float cy = r.GetCenter().Y;
            for (float x = r.Position.X; x < r.End.X; x += step)
            {
                float w = Mathf.Min(step, r.End.X - x);
                float wave = Mathf.Sin(x * 0.085f) * 1.8f;
                float nTop = ((PlainsGenerator.Hash(31, (int)(x / 6), (int)cy, 71) & 1023) / 1023f - 0.5f) * 3.5f + wave;
                float nBot = ((PlainsGenerator.Hash(31, (int)(x / 6), (int)cy, 72) & 1023) / 1023f - 0.5f) * 3.5f + wave;

                float top = r.Position.Y + nTop;
                float bot = r.End.Y + nBot;
                float h = Mathf.Max(6f, bot - top);

                R(c, x, top - 2f, w, h + 4f, bordaGrama);
                R(c, x, top - 1f, w, h + 2f, bordaSuave);
                R(c, x, top, w, h, terraBase);
                if (h > 8f)
                    R(c, x, top + 2f, w, h - 4f, terraQuente);

                uint mark = PlainsGenerator.Hash(31, (int)x, (int)cy, 7);
                if (mark % 3 == 0)
                    R(c, x + 1f, top + 2f + (mark % Mathf.Max(2, (int)(h - 4))), 2f, 1f, poeira);

                if (mark % 5 == 0 && w >= 2f)
                {
                    float pw = 3f + (mark % 3);
                    float ph = 2f + ((mark >> 2) % 2);
                    float py = top + 2f + ((mark >> 4) % Mathf.Max(2, (int)(h - ph - 3f)));
                    R(c, x, py, pw, ph, pedraContorno);
                    R(c, x, py, pw - 1f, ph - 1f, pedraCorpo);
                    R(c, x, py, Mathf.Max(1f, pw - 2f), 1f, pedraLuz);
                }
            }
        }
        else
        {
            float cx = r.GetCenter().X;
            for (float y = r.Position.Y; y < r.End.Y; y += step)
            {
                float h = Mathf.Min(step, r.End.Y - y);
                float wave = Mathf.Sin(y * 0.085f) * 1.8f;
                float nLeft = ((PlainsGenerator.Hash(31, (int)cx, (int)(y / 6), 73) & 1023) / 1023f - 0.5f) * 3.5f + wave;
                float nRight = ((PlainsGenerator.Hash(31, (int)cx, (int)(y / 6), 74) & 1023) / 1023f - 0.5f) * 3.5f + wave;

                float left = r.Position.X + nLeft;
                float right = r.End.X + nRight;
                float w = Mathf.Max(6f, right - left);

                R(c, left - 2f, y, w + 4f, h, bordaGrama);
                R(c, left - 1f, y, w + 2f, h, bordaSuave);
                R(c, left, y, w, h, terraBase);
                if (w > 8f)
                    R(c, left + 2f, y, w - 4f, h, terraQuente);

                uint mark = PlainsGenerator.Hash(31, (int)cx, (int)y, 7);
                if (mark % 3 == 0)
                    R(c, left + 2f + (mark % Mathf.Max(2, (int)(w - 4))), y + 1f, 1f, 2f, poeira);

                if (mark % 5 == 0 && h >= 2f)
                {
                    float pw = 3f + (mark % 3);
                    float ph = 2f + ((mark >> 2) % 2);
                    float px = left + 2f + ((mark >> 4) % Mathf.Max(2, (int)(w - pw - 3f)));
                    R(c, px, y, pw, ph, pedraContorno);
                    R(c, px, y, pw - 1f, ph - 1f, pedraCorpo);
                    R(c, px, y, Mathf.Max(1f, pw - 2f), 1f, pedraLuz);
                }
            }
        }
    }
}