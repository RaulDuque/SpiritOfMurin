using System.Collections.Generic;
using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

public static class CaminhoArt
{
    /// <summary>
    /// Desenha uma rede inteira de caminhos sem costuras nas junções:
    /// 1) Primeiro as bordas externas (grama pisoteada e terra) de todos os trechos;
    /// 2) Depois o miolo (terra batida ou blocos de pedra) por cima, fundindo cruzamentos e curvas.
    /// </summary>
    public static void RedeCaminhos(CanvasItem c, IReadOnlyList<Rect2> trilhas, Rect2? curvaPrincipal = null)
    {
        // Passo 1: bordas externas de todos os trechos (evita linha verde cortando cruzamentos)
        foreach (var r in trilhas)
            DesenharBaseCaminho(c, r, apenasBorda: true);
        if (curvaPrincipal is { Size.X: > 0, Size.Y: > 0 } curvaBorda)
            CurvaBlocosNorteLeste(c, curvaBorda, apenasBorda: true);

        // Passo 2: miolo de terra batida das trilhas secundárias (< 22 px)
        foreach (var r in trilhas)
        {
            float esp = Mathf.Min(r.Size.X, r.Size.Y);
            if (esp < 22f)
                DesenharBaseCaminho(c, r, apenasBorda: false);
        }

        // Passo 3: calçamento de blocos de pedra dos eixos principais (>= 22 px) e do cotovelo
        foreach (var r in trilhas)
        {
            float esp = Mathf.Min(r.Size.X, r.Size.Y);
            if (esp >= 22f)
                EstradaBlocos(c, r, r.Size.X >= r.Size.Y);
        }
        if (curvaPrincipal is { Size.X: > 0, Size.Y: > 0 } curvaMiolo)
            CurvaBlocosNorteLeste(c, curvaMiolo, apenasBorda: false);
    }

    public static void RamaisDaVila(CanvasItem canvas, IReadOnlyList<Rect2> caminhos)
    {
        const int passo = 2;
        var piso = new HashSet<Vector2I>();
        foreach (var caminho in caminhos)
        {
            var bounds = caminho.Grow(2);
            for (int y = Mathf.FloorToInt(bounds.Position.Y / passo); y * passo < bounds.End.Y; y++)
            for (int x = Mathf.FloorToInt(bounds.Position.X / passo); x * passo < bounds.End.X; x++)
            {
                var ponto = new Vector2(x * passo + 1, y * passo + 1);
                var excesso = (ponto - caminho.GetCenter()).Abs() - caminho.Size / 2;
                float distancia = Mathf.Max(excesso.X, excesso.Y);
                uint margem = PlainsGenerator.Hash(43, x / 3, y / 3, 15);
                if (distancia <= (int)(margem % 5) - 2)
                    piso.Add(new(x, y));
            }
        }

        Color terra = new("#9a8054"), transicao = new("#8b7b4b"), gramaPisada = new("#7d7848");
        foreach (var ponto in piso)
        {
            int x = ponto.X, y = ponto.Y;
            uint ruido = PlainsGenerator.Hash(43, x, y, 12);
            int vizinhos = 0;
            if (piso.Contains(ponto + Vector2I.Up)) vizinhos++;
            if (piso.Contains(ponto + Vector2I.Down)) vizinhos++;
            if (piso.Contains(ponto + Vector2I.Left)) vizinhos++;
            if (piso.Contains(ponto + Vector2I.Right)) vizinhos++;
            if (vizinhos <= 1 && ruido % 3 == 0) continue;

            uint mancha = PlainsGenerator.Hash(43, x / 3, y / 3, 30);
            Color cor = vizinhos == 4 ? terra : vizinhos == 3 ? transicao : gramaPisada;
            cor = cor.Lightened((mancha % 6) * 0.012f).Darkened((ruido % 5) * 0.010f);
            R(canvas, x * passo, y * passo, passo, passo, cor);
            if (vizinhos == 4 && ruido % 47 == 0)
                R(canvas, x * passo, y * passo + 1, 2, 1, new Color("#b29b75"));
        }
    }

    public static void Caminho(CanvasItem c, Rect2 r, bool passarelaMadeira = false)
    {
        bool horizontal = r.Size.X >= r.Size.Y;
        float espessura = horizontal ? r.Size.Y : r.Size.X;

        if (passarelaMadeira)
        {
            PassarelaMadeira(c, r, horizontal);
            return;
        }

        if (espessura >= 22f)
        {
            DesenharBaseCaminho(c, r, apenasBorda: true);
            EstradaBlocos(c, r, horizontal);
            return;
        }

        DesenharBaseCaminho(c, r, apenasBorda: true);
        DesenharBaseCaminho(c, r, apenasBorda: false);
    }

    /// <summary>
    /// Desenha o cotovelo Norte -> Leste da estrada de blocos com canto externo chanfrado
    /// e canto interno arredondado, alinhado à grade global para não criar degrau com os trechos retos.
    /// </summary>
    public static void CurvaBlocosNorteLeste(CanvasItem c, Rect2 r, bool apenasBorda = false)
    {
        Color bordaGrama = new("#495932");
        Color terraRejunte = new("#5c4e38");
        Color terraBorda = new("#756347");
        Color pedraContorno = new("#3c4047");
        Color pedraEscura = new("#5a606b");
        Color pedraMedia = new("#7a828f");
        Color pedraClara = new("#a4acb8");
        Color pedraQuente = new("#948a78");
        Color musgo = new("#556b38");

        float x0 = r.Position.X;
        float y0 = r.Position.Y;
        float w = r.Size.X;
        float h = r.Size.Y;

        for (float py = 0; py < h; py += 2f)
        {
            // Chanfro suave no canto externo (inferior-esquerdo da curva)
            float cutLeft = py > h - 8f ? (py - (h - 8f)) * 0.9f : 0f;
            float left = x0 + cutLeft;
            float rowW = w - cutLeft;

            if (apenasBorda)
            {
                R(c, left - 2f, y0 + py - 1f, rowW + 4f, 4f, bordaGrama);
                R(c, left - 1f, y0 + py, rowW + 2f, 2f, terraBorda);
            }
            else
            {
                R(c, left, y0 + py, rowW, 2f, terraBorda);
                if (py >= 1f && py <= h - 2f)
                    R(c, left + 1f, y0 + py, Mathf.Max(2f, rowW - 2f), 2f, terraRejunte);
            }
        }

        if (apenasBorda) return;

        // Grade alinhada por coordenadas globais (y / blockH) para encaixar sem degrau nos trechos adjacentes
        const float blockH = 7f;
        const float baseBlockW = 11f;
        int firstRow = Mathf.FloorToInt((y0 + 1f) / blockH);
        int lastRow = Mathf.FloorToInt((y0 + h - blockH) / blockH);

        for (int row = firstRow; row <= lastRow; row++)
        {
            float y = row * blockH;
            if (y < y0 + 1f || y + blockH > y0 + h - 1f) continue;

            float cutLeft = (y + blockH > y0 + h - 7f) ? 6f : 0f;
            float offset = (Mathf.PosMod(row, 2)) * 5.5f;
            float startX = x0 + 2f + cutLeft + offset;
            float endX = x0 + w - 1f;

            for (float x = startX; x < endX - 4f;)
            {
                uint hash = PlainsGenerator.Hash(51, (int)x, row, 15);
                float bw = baseBlockW + (hash % 5) - 2f; // 9..13 px
                if (x + bw > endX) bw = endX - x;
                if (bw < 5f) break;

                DesenharBloco(c, x, y, bw, blockH, hash, pedraContorno, pedraEscura, pedraMedia, pedraClara, pedraQuente, musgo);
                x += bw + 1f;
            }
        }
    }

    private static void DesenharBaseCaminho(CanvasItem c, Rect2 r, bool apenasBorda)
    {
        bool horizontal = r.Size.X >= r.Size.Y;
        float espessura = horizontal ? r.Size.Y : r.Size.X;
        bool estrada = espessura >= 22f;

        Color bordaGrama = new("#495932");
        Color bordaSuave = estrada ? new("#756347") : new("#69583d");
        Color mioloBase = estrada ? new("#5c4e38") : new("#86704f");
        Color mioloLuz = new("#9c845e");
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
                float amp = estrada ? 1.8f : 3.2f;
                float wave = estrada ? 0f : Mathf.Sin(x * 0.085f) * 1.5f;
                float nTop = ((PlainsGenerator.Hash(31, (int)(x / 6), (int)cy, 71) & 1023) / 1023f - 0.5f) * amp + wave;
                float nBot = ((PlainsGenerator.Hash(31, (int)(x / 6), (int)cy, 72) & 1023) / 1023f - 0.5f) * amp + wave;

                float top = r.Position.Y + nTop;
                float bot = r.End.Y + nBot;
                float h = Mathf.Max(6f, bot - top);

                if (apenasBorda)
                {
                    R(c, x - 1f, top - 2f, w + 2f, h + 4f, bordaGrama);
                    R(c, x, top - 1f, w, h + 2f, bordaSuave);
                }
                else
                {
                    R(c, x, top, w, h, mioloBase);
                    if (!estrada && h > 8f)
                        R(c, x, top + 2f, w, h - 4f, mioloLuz);

                    if (!estrada)
                    {
                        uint mark = PlainsGenerator.Hash(31, (int)x, (int)cy, 7);
                        if (mark % 3 == 0)
                            R(c, x + 1f, top + 2f + (mark % Mathf.Max(2, (int)(h - 4))), 2f, 1f, poeira);

                        if (mark % 4 == 0 && w >= 2f)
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
            }
        }
        else
        {
            float cx = r.GetCenter().X;
            for (float y = r.Position.Y; y < r.End.Y; y += step)
            {
                float h = Mathf.Min(step, r.End.Y - y);
                float amp = estrada ? 1.8f : 3.2f;
                float wave = estrada ? 0f : Mathf.Sin(y * 0.085f) * 1.5f;
                float nLeft = ((PlainsGenerator.Hash(31, (int)cx, (int)(y / 6), 73) & 1023) / 1023f - 0.5f) * amp + wave;
                float nRight = ((PlainsGenerator.Hash(31, (int)cx, (int)(y / 6), 74) & 1023) / 1023f - 0.5f) * amp + wave;

                float left = r.Position.X + nLeft;
                float right = r.End.X + nRight;
                float w = Mathf.Max(6f, right - left);

                if (apenasBorda)
                {
                    R(c, left - 2f, y - 1f, w + 4f, h + 2f, bordaGrama);
                    R(c, left - 1f, y, w + 2f, h, bordaSuave);
                }
                else
                {
                    R(c, left, y, w, h, mioloBase);
                    if (!estrada && w > 8f)
                        R(c, left + 2f, y, w - 4f, h, mioloLuz);

                    if (!estrada)
                    {
                        uint mark = PlainsGenerator.Hash(31, (int)cx, (int)y, 7);
                        if (mark % 3 == 0)
                            R(c, left + 2f + (mark % Mathf.Max(2, (int)(w - 4))), y + 1f, 1f, 2f, poeira);

                        if (mark % 4 == 0 && h >= 2f)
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
    }

    private static void EstradaBlocos(CanvasItem c, Rect2 r, bool horizontal)
    {
        Color terraRejunte = new("#5c4e38");
        Color terraBorda = new("#756347");
        Color pedraContorno = new("#3c4047");
        Color pedraEscura = new("#5a606b");
        Color pedraMedia = new("#7a828f");
        Color pedraClara = new("#a4acb8");
        Color pedraQuente = new("#948a78");
        Color musgo = new("#556b38");

        // Leito interno de terra rejuntando os blocos
        R(c, r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, terraBorda);
        R(c, r.Position.X + 1f, r.Position.Y + 1f, Mathf.Max(2f, r.Size.X - 2f), Mathf.Max(2f, r.Size.Y - 2f), terraRejunte);

        // Grade global de fileiras (blockH = 7 px) para encaixe contínuo entre trechos
        const float blockH = 7f;
        float baseBlockW = horizontal ? 11f : 10f;
        int firstRow = Mathf.FloorToInt((r.Position.Y + 1f) / blockH);
        int lastRow = Mathf.FloorToInt((r.End.Y - blockH) / blockH);

        for (int row = firstRow; row <= lastRow; row++)
        {
            float y = row * blockH;
            if (y < r.Position.Y + 1f || y + blockH > r.End.Y - 1f) continue;

            float offset = (Mathf.PosMod(row, 2)) * (baseBlockW * 0.5f);
            float startX = r.Position.X + 2f + offset;
            float endX = r.End.X - 2f;

            for (float x = startX; x < endX - 4f;)
            {
                uint h = PlainsGenerator.Hash(51, (int)x, row, 9);
                float bw = baseBlockW + (h % 5) - 2f; // 8..13 px
                if (x + bw > endX) bw = endX - x;
                if (bw < 5f) break;

                bool borda = (y <= r.Position.Y + 3f) || (y + blockH >= r.End.Y - 3f)
                             || (x <= r.Position.X + 4f) || (x + bw >= r.End.X - 4f);
                if (!(borda && (h % 9 == 0)))
                    DesenharBloco(c, x, y, bw, blockH, h, pedraContorno, pedraEscura, pedraMedia, pedraClara, pedraQuente, musgo);

                x += bw + 1f;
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
        if (h >= 6f)
            R(c, x + 1f, y + h - 2f, w - 2f, 1f, escura);

        if (hash % 10 == 0)
            R(c, x, y + h - 1f, 3f, 1f, musgo);
        else if (hash % 8 == 0 && w >= 7f)
            R(c, x + 2f, y + 3f, 2f, 1f, escura);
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
}