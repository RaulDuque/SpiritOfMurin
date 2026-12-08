using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

public static class PedrasDaPracaArt
{
    public static void PedrasDaPraca(CanvasItem c, Rect2 plaza)
    {
        Color bordaGrama = new("#495932");
        Color argamassaEscura = new("#594c36");
        Color argamassaBase = new("#736247");
        Color pedraSombra = new("#474b52");
        Color pedraEscura = new("#636870");
        Color pedraMedia = new("#828891");
        Color pedraClara = new("#a8afb8");
        Color pedraQuente = new("#9c9382");

        Vector2 center = plaza.GetCenter();
        float rx = Mathf.Max(1f, plaza.Size.X * 0.5f);
        float ry = Mathf.Max(1f, plaza.Size.Y * 0.5f);

        // 1. Leito orgânico de terra batida/argamassa sob toda a praça (com bordas dissolvidas)
        for (float y = plaza.Position.Y; y < plaza.End.Y; y += 3f)
            for (float x = plaza.Position.X; x < plaza.End.X; x += 3f)
            {
                float dx = (x + 1.5f - center.X) / rx;
                float dy = (y + 1.5f - center.Y) / ry;
                float angle = Mathf.Atan2(dy, dx);
                float lobe = Mathf.Sin(angle * 3f) * 0.08f + Mathf.Cos(angle * 5f) * 0.05f;
                uint n = PlainsGenerator.Hash(12, (int)(x / 3), (int)(y / 3), 2);
                float noise = ((n & 31) / 31f - 0.5f) * 0.22f;
                float distSq = dx * dx + dy * dy + lobe + noise;

                if (distSq <= 1.02f)
                    R(c, x, y, 3f, 3f, bordaGrama);
                if (distSq <= 0.92f)
                    R(c, x, y, 3f, 3f, (n & 1) == 0 ? argamassaBase : argamassaEscura);
            }

        // 2. Calçamento denso de lajes irregulares + pedras soltas na borda
        const float cellW = 7f;
        const float cellH = 6f;

        int row = 0;
        for (float baseY = plaza.Position.Y + 2f; baseY < plaza.End.Y - 4f; baseY += cellH, row++)
        {
            for (float baseX = plaza.Position.X + 2f; baseX < plaza.End.X - 5f; baseX += cellW)
            {
                uint mark = PlainsGenerator.Hash(12, (int)baseX, (int)baseY, 3);
                float stagger = (row % 2) * (cellW * 0.45f);
                float jitterX = ((int)(mark % 3) - 1) + stagger;
                float jitterY = ((int)((mark >> 2) % 3) - 1);

                float x = baseX + jitterX;
                float y = baseY + jitterY;

                float dx = (x + 3f - center.X) / rx;
                float dy = (y + 2.5f - center.Y) / ry;
                float angle = Mathf.Atan2(dy, dx);
                float lobe = Mathf.Sin(angle * 3f) * 0.08f + Mathf.Cos(angle * 5f) * 0.05f;
                float distSq = dx * dx + dy * dy + lobe;

                if (distSq > 1.08f) continue;
                if (distSq > 0.88f && (mark % 3) != 0) continue;
                if (distSq > 0.76f && (mark % 4) == 0) continue;
                if (distSq <= 0.76f && (mark % 19) == 0) continue;

                bool bordaExterna = distSq > 0.82f;
                float w = bordaExterna ? 4f + (mark % 3) : 5f + (mark % 4);
                float h = bordaExterna ? 3f + ((mark >> 2) % 2) : 4f + ((mark >> 2) % 3);

                Color body = (mark % 6) switch
                {
                    0 => pedraQuente,
                    1 => pedraEscura,
                    2 => pedraMedia.Lerp(pedraQuente, 0.45f),
                    _ => pedraMedia
                };

                R(c, x, y + 1f, w, h - 1f, pedraSombra);
                R(c, x + 1f, y, w - 2f, h, pedraSombra);
                R(c, x + 1f, y + 1f, w - 2f, h - 2f, body);
                R(c, x + 1f, y + 1f, Mathf.Max(2f, w - 3f), 1f, pedraClara);
                if (h >= 5f)
                    R(c, x + 1f, y + h - 2f, w - 2f, 1f, pedraEscura);
            }
        }

        // 3. Bancos rústicos de madeira ao redor do poço central
        BancoPraca(c, center.X - 44f, center.Y - 12f, horizontal: false);
        BancoPraca(c, center.X + 36f, center.Y - 12f, horizontal: false);
        BancoPraca(c, center.X - 34f, center.Y + 24f, horizontal: true);
        BancoPraca(c, center.X + 14f, center.Y + 24f, horizontal: true);
    }

    private static void BancoPraca(CanvasItem c, float x, float y, bool horizontal)
    {
        if (horizontal)
        {
            R(c, x + 1f, y + 5f, 20f, 3f, SombraForte);
            R(c, x, y, 20f, 6f, Contorno);
            R(c, x + 1f, y + 1f, 18f, 3f, Tabua);
            R(c, x + 1f, y + 1f, 18f, 1f, Tabua.Lightened(0.18f));
            R(c, x + 3f, y + 4f, 2f, 3f, MadeiraEscura);
            R(c, x + 15f, y + 4f, 2f, 3f, MadeiraEscura);
        }
        else
        {
            R(c, x + 1f, y + 18f, 7f, 3f, SombraForte);
            R(c, x, y, 7f, 20f, Contorno);
            R(c, x + 1f, y + 1f, 5f, 18f, Tabua);
            R(c, x + 1f, y + 1f, 1f, 18f, Tabua.Lightened(0.18f));
            R(c, x + 2f, y + 19f, 3f, 2f, MadeiraEscura);
        }
    }
}