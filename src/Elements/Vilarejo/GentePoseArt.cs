using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Pecas compartilhadas da animacao das pessoas do vilarejo: respiracao, contato com o chao,
/// fases da marretada e indicadores de atividade (balao de fala, zzz, vapor, faiscas).
/// Tudo e funcao pura do tempo recebido; nao guarda estado nem aloca.
/// </summary>
public static class GentePoseArt
{
    /// <summary>Periodo de um ciclo de marretada do ferreiro, em segundos.</summary>
    public const float PeriodoMarreta = 1.2f;

    private static readonly Color Papel = new("#f4efe0");
    private static readonly Color Sono = new("#dfe8f5");
    private static readonly Color Vapor = new("#f1efe6");

    /// <summary>Fase estavel por pessoa (para nao respirarem todos juntos), derivada da cor.</summary>
    public static float Fase(Color cor) => (cor.R * 7.3f + cor.G * 3.1f + cor.B * 5.7f) * Mathf.Tau;

    /// <summary>Respiracao: 0 ou -1 px (o peito sobe em parte do ciclo). Sem tempo (0) fica na pose parada antiga.</summary>
    public static int Respira(float tempo, float fase = 0f, float ritmo = 1.9f)
        => tempo <= 0f ? 0 : Mathf.Sin(tempo * ritmo + fase) > 0.25f ? -1 : 0;

    /// <summary>0 martelo no alto, 1 antecipacao (puxa para tras), 2 golpe, 3 recuo.</summary>
    public static int FaseMarreta(float tempo)
    {
        float p = Mathf.PosMod(tempo, PeriodoMarreta);
        return p < 0.45f ? 0 : p < 0.6f ? 1 : p < 0.75f ? 2 : 3;
    }

    /// <summary>Progresso 0..1 do golpe (fase 2, 0,6 a 0,75 s); alimenta as faiscas.</summary>
    public static float ProgressoGolpe(float tempo)
        => Mathf.Clamp((Mathf.PosMod(tempo, PeriodoMarreta) - 0.6f) / 0.15f, 0f, 1f);

    /// <summary>Contato minimo de 1 px sob os pes (o PlainsShadows nao projeta NPCs).</summary>
    public static void Contato(CanvasItem c, float x, float y, float meiaLargura = 4f)
        => R(c, Mathf.Round(x - meiaLargura), Mathf.Round(y), meiaLargura * 2f, 1f, SombraForte);

    /// <summary>Indicador acima da cabeca: balao de fala (Talk) ou zzz (Rest). x,y = base do indicador.</summary>
    public static void Balao(CanvasItem c, float x, float y, GenteAtividade atividade, float tempo)
    {
        int ix = Mathf.RoundToInt(x), iy = Mathf.RoundToInt(y);
        if (atividade == GenteAtividade.Talk) Fala(c, ix, iy, tempo);
        else if (atividade == GenteAtividade.Rest) Zzz(c, ix, iy, tempo);
    }

    private static void Fala(CanvasItem c, int x, int y, float tempo)
    {
        if (Mathf.PosMod(tempo, 3f) >= 2.2f) return;
        R(c, x - 6, y - 11, 12, 8, Contorno);
        R(c, x - 5, y - 10, 10, 6, Papel);
        R(c, x - 1, y - 3, 3, 1, Contorno);
        R(c, x, y - 2, 1, 1, Contorno);
        int ativo = (int)(tempo * 2.5f) % 3;
        for (int i = 0; i < 3; i++)
            R(c, x - 4 + i * 3, y - 8, 1, 1, new Color(Contorno, i == ativo ? 1f : 0.35f));
    }

    private static void Zzz(CanvasItem c, int x, int y, float tempo)
    {
        for (int k = 0; k < 2; k++)
        {
            float age = Mathf.PosMod(tempo * 0.45f + k * 0.5f, 1f);
            int s = k == 0 ? 3 : 4;
            int zx = x + 2 + Mathf.RoundToInt(age * 4f), zy = y - 3 - Mathf.RoundToInt(age * 10f);
            float a = age > 0.7f ? (1f - age) / 0.3f : 1f;
            Z(c, zx + 1, zy + 1, s, new Color(Contorno, 0.6f * a));
            Z(c, zx, zy, s, new Color(Sono, a));
        }
    }

    private static void Z(CanvasItem c, int x, int y, int s, Color cor)
    {
        R(c, x, y, s, 1, cor);
        for (int i = 1; i < s - 1; i++) R(c, x + s - 1 - i, y + i, 1, 1, cor);
        R(c, x, y + s - 1, s, 1, cor);
    }

    /// <summary>Fio de vapor subindo de uma xicara. x,y = boca da xicara.</summary>
    public static void Vaporzinho(CanvasItem c, float x, float y, float tempo)
    {
        for (int i = 0; i < 3; i++)
        {
            float age = Mathf.PosMod(tempo * 0.7f + i / 3f, 1f);
            int vx = Mathf.RoundToInt(x - 1 + i + Mathf.Sin(age * 6f + i * 2f));
            int vy = Mathf.RoundToInt(y - 1 - age * 8f);
            R(c, vx, vy, 1, 1, new Color(Vapor, 0.7f * (1f - age)));
        }
    }

    /// <summary>Faiscas da bigorna durante o golpe (progresso 0..1).</summary>
    public static void Faiscas(CanvasItem c, float x, float y, float progresso)
    {
        if (progresso <= 0f || progresso >= 1f) return;
        for (int i = 0; i < 3; i++)
        {
            float dx = (i - 1) * 4f * progresso + 2f * progresso;
            float dy = -Mathf.Sin(progresso * Mathf.Pi) * (4f + i * 2f);
            R(c, Mathf.Round(x + dx), Mathf.Round(y + dy), 1, 1, i == 1 ? FogoClaro : Fogo);
        }
    }
}
