using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The base of the creator's Dez-Árvores pack (user-docs/.../Arvores-Murim/Dez-Arvores): each tree brings its own layers and
/// palette (<see cref="Camadas"/>, <see cref="Cores"/>), sharing the sway and the axe's work. Renamed from the pack's
/// <c>ArvoreDoBosqueArt</c> so it lives beside the first pack's base of the same name; the drawings are unchanged.
/// </summary>
public abstract class ArvoreDoBosqueDezArt : ElementArt
{
    internal abstract BosqueCamada[] Camadas { get; }
    internal abstract Color[] Cores { get; }
    protected abstract int Raio { get; }
    protected abstract int Altura { get; }
    protected abstract bool Salgueiro { get; }

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int hv = Hv(p.Variation) & int.MaxValue;
        bool salgueiro = Salgueiro;
        int pe = -3;
        int raio = p.State == ElementState.Depleted ? 8 : Raio * 2 / 3;
        Fill(c, -raio, pe - 2, raio * 2, 4, Shadow);
        if (p.State == ElementState.Depleted || p.State == ElementState.Falling)
        {
            Toco(c, pe);
            if (p.State == ElementState.Depleted) return;
        }
        bool caindo = p.State == ElementState.Falling;
        if (caindo)
        {
            c.DrawSetTransform(new Vector2(0, pe), p.FallSide * Mathf.Min(1, p.FallT * p.FallT) * 1.5f);
            pe = 0;
        }

        var pal = Cores;
        Color mid = pal[6], claro = pal[7], escuro = pal[5];
        if (salgueiro && def != null)
        {
            mid = def.LookC("crown", mid.ToHtml(false).Insert(0, "#"));
            claro = def.LookC("crown_light", claro.ToHtml(false).Insert(0, "#"));
            escuro = def.LookC("crown_dark", escuro.ToHtml(false).Insert(0, "#"));
        }
        int extra = salgueiro ? 0 : Mathf.Clamp((int)((hv % 5) * (def?.LookF("trunk_extra", 0) ?? 0) / 4), 0, 8);
        float inclinacao = salgueiro ? 0 : (hv / 7 % 3 - 1) * (def?.LookF("lean", 0) ?? 0);
        float comprimento = salgueiro ? Mathf.Clamp((def?.LookF("strand_length", 18) ?? 18) / 18f, 0.5f, 1.6f) : 1;
        BosqueDesenho.Desenhar(c, Camadas, pal, escuro, mid, claro, extra, comprimento, Altura, inclinacao, pe, hv, p.Time, p.Wind,
            def?.LookF("sway", BosqueDesenho.BalancoPadrao) ?? BosqueDesenho.BalancoPadrao, def?.LookF("flutter", BosqueDesenho.TremorPadrao) ?? BosqueDesenho.TremorPadrao);
        if (caindo) { c.DrawSetTransform(Vector2.Zero); return; }
        int cortes = Mathf.Clamp(Mathf.CeilToInt(p.Progress * 4), 0, 4);
        for (int i = 0; i < cortes; i++)
        {
            Fill(c, -2, pe - 3 - 2 * i, 3, 2, pal[4]);
            Fill(c, -2, pe - 3 - 2 * i, 2, 1, pal[3]);
        }
        if (p.Flash > 0) Fill(c, -3, pe - 10, 6, 10, new Color(1, 1, 1, 0.5f * p.Flash));
    }


    private void Toco(CanvasItem c, int pe)
    {
        var pal = Cores;
        int r = 3 + Altura / 24;
        Fill(c, -r, pe - 5, 2 * r, 6, pal[0]);
        Fill(c, 1-r, pe - 4, 2 * r-2, 4, pal[1]);
        Fill(c, 1-r, pe - 5, 2 * r-2, 2, pal[3]);
        Fill(c, -2, pe - 5, 3, 1, pal[2]);
    }
}
