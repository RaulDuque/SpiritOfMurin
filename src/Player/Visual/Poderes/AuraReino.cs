using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The realm's aura behind the swordsman (plano do Pacote C, seção 3.1), one step per stage, quiet enough to fight under it:
/// <list type="bullet">
/// <item>E0: nothing.</item>
/// <item>E1: a faint jade glow and 3 rising motes.</item>
/// <item>E2: a gold double halo and 5 motes.</item>
/// <item>E3: the body's own light rim (its silhouette, 1 px out, pulsing) over a softer halo, and 6 motes.</item>
/// <item>E4: the rim, a slow ring of gold motes around the waist and a halo on the ground.</item>
/// </list>
/// Soft low-alpha rectangles and the cached silhouette only; the motes are formulas of the clock and ask the global budget.
/// </summary>
public static class AuraReino
{
    /// <summary>Draws the aura of stage <paramref name="estagio"/> (0..4) behind a figure standing at (0, 0), at time <paramref name="t"/>.</summary>
    public static void Desenhar(CanvasItem item, in DollAnchors a, int estagio, float t)
    {
        if (estagio <= 0) return;
        var fam = PaletaPoderes.DoEstagio(estagio);
        float pulso = 0.8f + 0.2f * Mathf.Sin(t * 3f);
        float alfa = (estagio >= 2 ? 0.16f : 0.10f) * pulso;
        if (estagio >= 3) alfa *= 0.6f; // the rim carries the light from E3: the halo steps back

        item.DrawRect(new Rect2(-8, -34, 16, 31), PaletaPoderes.A(fam.Meio, alfa));
        item.DrawRect(new Rect2(-6, -40, 12, 38), PaletaPoderes.A(fam.Meio, alfa));
        if (estagio >= 2)
        {
            item.DrawRect(new Rect2(-10, -30, 20, 24), PaletaPoderes.A(fam.Meio, alfa * 0.7f));
            item.DrawRect(new Rect2(-4, -46, 8, 6), PaletaPoderes.A(fam.Meio, alfa * 0.7f));
        }
        if (estagio >= 3)
        {
            // the light rim: the body's silhouette 1 px out on four sides, so only the edge shows around the figure drawn over it
            var rim = PaletaPoderes.A(fam.Luz, 0.30f + 0.15f * Mathf.Sin(t * 2.2f));
            DollTexture.DrawSilhouette(item, a.Spec, rim, new Vector2(-1, 0));
            DollTexture.DrawSilhouette(item, a.Spec, rim, new Vector2(1, 0));
            DollTexture.DrawSilhouette(item, a.Spec, rim, new Vector2(0, -1));
            DollTexture.DrawSilhouette(item, a.Spec, PaletaPoderes.A(fam.Sombra, rim.A), new Vector2(0, 1));
        }
        if (estagio >= 4)
        {
            // a halo on the ground: a flat ellipse of gold under the feet
            for (int i = 0; i < 3; i++)
                item.DrawRect(new Rect2(-12 + i * 2, -1 - i, 24 - i * 4, 2), PaletaPoderes.A(fam.Meio, 0.10f * pulso));
        }

        // the rising motes
        int quer = estagio switch { 1 => 3, 2 => 5, _ => 6 };
        int n = OrcamentoFagulhas.Pedir(quer);
        float vel = estagio >= 2 ? 0.7f : 0.5f, giro = estagio >= 2 ? 1.6f : 0.8f, raio = estagio >= 2 ? 9f : 7f;
        for (int i = 0; i < n; i++)
        {
            float k = Mathf.PosMod(t * vel + i / (float)quer, 1f);
            float ang = i * 2.4f + t * giro;
            float x = Mathf.Round(Mathf.Sin(ang) * raio), y = Mathf.Round(-4 - k * 36);
            item.DrawRect(new Rect2(x, y, 1, 1), PaletaPoderes.A(fam.Luz, (1 - k) * 0.9f));
        }

        // E4: a slow ring of gold motes around the waist (behind the body, which hides its middle); the near half lighter
        if (estagio >= 4)
        {
            int m = OrcamentoFagulhas.Pedir(8);
            for (int i = 0; i < m; i++)
            {
                float ang = t * 0.9f + i * Mathf.Tau / 8f;
                float x = Mathf.Round(Mathf.Cos(ang) * 13f), y = Mathf.Round(a.Body.WaistY + Mathf.Sin(ang) * 4f);
                item.DrawRect(new Rect2(x, y, 1, 1), PaletaPoderes.A(Mathf.Sin(ang) < 0 ? fam.Meio : fam.Luz, 0.8f));
            }
        }
    }
}
