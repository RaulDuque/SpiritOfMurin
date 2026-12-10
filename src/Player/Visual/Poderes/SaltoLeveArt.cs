using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The light leap (plano do Pacote C, seção 3.5): a jade ring opens on the ground at the take-off, thin wind lines trail under the feet while in the air,
/// and a puff of dust spreads at the landing. Inside the power layer the figure is already lifted, so the ground is at y = +<c>altura</c>.
/// </summary>
public static class SaltoLeveArt
{
    /// <summary>How long the take-off ring lasts (s).</summary>
    public const float AnelDuracao = 0.35f;
    /// <summary>How long the landing dust lasts (s).</summary>
    public const float PoeiraDuracao = 0.30f;

    /// <summary>The ring on the ground, <paramref name="desde"/> seconds after the take-off (drawn behind the figure).</summary>
    public static void Anel(CanvasItem item, float desde, float chao, int estagio)
    {
        if (desde < 0 || desde > AnelDuracao) return;
        float k = desde / AnelDuracao;
        float rx = 4 + 16 * k, ry = rx * 0.35f;
        var fam = estagio >= 2 ? PaletaPoderes.Ouro : PaletaPoderes.Ki;
        var c = PaletaPoderes.A(k < 0.4f ? fam.Luz : fam.Meio, 1 - k);
        int n = OrcamentoFagulhas.Pedir(16);
        for (int i = 0; i < n; i++)
        {
            float ang = i * Mathf.Tau / n; // a partial grant still closes the ring (fewer, wider-spaced dots)
            item.DrawRect(new Rect2(Mathf.Round(Mathf.Cos(ang) * rx), Mathf.Round(chao + Mathf.Sin(ang) * ry), 1, 1), c);
        }
    }

    /// <summary>The wind lines under the feet while in the air (drawn over the figure).</summary>
    public static void Vento(CanvasItem item, float altura, float t)
    {
        if (altura < 2) return;
        float len = Mathf.Min(altura * 0.6f, 9f);
        for (int i = 0; i < 3; i++)
        {
            float x = -4 + i * 4, cintila = Mathf.PosMod(t * 9f + i * 0.37f, 1f);
            if (cintila > 0.75f) continue; // a line flickers off now and then: wind, not a rod
            float y0 = 2 + i % 2 * 2;
            item.DrawRect(new Rect2(x, y0, 1, Mathf.Round(len - i % 2 * 2)), PaletaPoderes.A(PaletaPoderes.Ki.Luz, 0.45f));
        }
    }

    /// <summary>The landing dust, <paramref name="desde"/> seconds after touching down (ground at y = 0; drawn over the feet).</summary>
    public static void Poeira(CanvasItem item, float desde)
    {
        if (desde < 0 || desde > PoeiraDuracao) return;
        float k = desde / PoeiraDuracao;
        int n = OrcamentoFagulhas.Pedir(6);
        for (int i = 0; i < n; i++)
        {
            float lado = i % 2 == 0 ? -1 : 1, ordem = i / 2;
            float x = lado * (5 + ordem * 3 + k * (8 + ordem * 3)), y = -1 - ordem - k * (2 + ordem);
            var c = PaletaPoderes.A(ordem == 0 ? PaletaPoderes.Aparo.Meio : PaletaPoderes.Aparo.Sombra, (1 - k) * 0.8f);
            int s = k < 0.5f ? 2 : 1;
            item.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), s, s), c);
        }
    }
}
