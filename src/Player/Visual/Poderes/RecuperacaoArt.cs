using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The recovery at rest (plano do Pacote C, seção 3.6): while the life comes back, small rose motes rise from the chest and fade; while the Ki comes back,
/// jade motes spiral in toward the dantian (the sash). The cadence follows the realm's recovery multiplier, so a higher realm visibly breathes faster.
/// Formulas of the clock only, asking the global budget.
/// </summary>
public static class RecuperacaoArt
{
    /// <summary>Draws the motes over the figure.</summary>
    public static void Desenhar(CanvasItem item, in DollAnchors a, bool vida, bool ki, float mult, float t)
    {
        if (!vida && !ki) return;
        float ritmo = Mathf.Clamp(mult, 0.5f, 3f);
        float peito = a.Body.ShoulderY + 4, cintura = a.Body.WaistY + 1, lx = a.Pose.LeanX;
        if (vida)
        {
            int n = OrcamentoFagulhas.Pedir(4);
            for (int i = 0; i < n; i++)
            {
                float k = Mathf.PosMod(t * 0.6f * ritmo + i * 0.25f, 1f);
                float x = Mathf.Round(lx + Mathf.Sin(i * 2.1f + t * 1.3f) * (3 + i)), y = Mathf.Round(peito - k * 18);
                var c = k < 0.35f ? PaletaPoderes.Vida.Luz : PaletaPoderes.Vida.Meio;
                item.DrawRect(new Rect2(x, y, 1, 1), PaletaPoderes.A(c, (1 - k) * 0.85f));
                if (k < 0.2f) item.DrawRect(new Rect2(x, y + 1, 1, 1), PaletaPoderes.A(PaletaPoderes.Vida.Sombra, 0.5f));
            }
        }
        if (ki)
        {
            int n = OrcamentoFagulhas.Pedir(4);
            for (int i = 0; i < n; i++)
            {
                float k = Mathf.PosMod(t * 0.5f * ritmo + i * 0.25f, 1f); // 0 far, 1 arrived
                float ang = i * Mathf.Tau / 4f + k * 2.5f;
                float r = 16 * (1 - k) + 2;
                float x = Mathf.Round(lx + Mathf.Cos(ang) * r), y = Mathf.Round(cintura + Mathf.Sin(ang) * r * 0.5f);
                var c = k > 0.7f ? PaletaPoderes.Ki.Luz : PaletaPoderes.Ki.Meio;
                item.DrawRect(new Rect2(x, y, 1, 1), PaletaPoderes.A(c, 0.3f + 0.6f * k));
            }
            // the dantian glows when a mote arrives
            float chegada = Mathf.PosMod(t * 0.5f * ritmo * 4f, 1f);
            if (chegada > 0.85f) item.DrawRect(new Rect2(lx - 1, cintura - 1, 2, 2), PaletaPoderes.A(PaletaPoderes.Ki.Luz, 0.5f));
        }
    }
}
