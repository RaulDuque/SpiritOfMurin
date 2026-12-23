using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The "Código" nature style (F4 + Shift: <c>EstiloNatureza.Codigo</c>): the trees and the bush as they were drawn in code, before
/// the PNG sprites took over (commit 4019162; restored from <c>git show 4019162^:src/Elements/Flora/*.cs</c>). The art classes
/// (<see cref="PinheiroArt"/>, <see cref="SalgueiroArt"/>, <see cref="ArvoreDoBosqueArt"/>, <see cref="ArvoreDoBosqueDezArt"/>,
/// <see cref="ArbustoArt"/>) call these from the top of their <c>Draw</c> when that style is on; the PNG stays the default.
/// Not <see cref="ElementArt"/> classes on purpose: the registry would take them for new elements.
/// The painted ground shadow is not drawn here (it is <c>PlainsShadows</c>', as with the sprites), so it does not double.
/// </summary>
internal static class FloraCodigo
{
    private static readonly Color Outline = ElementArt.Outline;
    private static void Fill(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);
    private static int Hv(int variation) => ElementArt.Hv(variation);

    // ---------------------------------------------------------------- pinheiro

    private static (Color, Color, Color, Color) Verdes(int hv) => (hv / 3 % 3) switch
    {
        0 => (new Color("#2f5a3a"), new Color("#23462d"), new Color("#4c7c4a"), new Color("#1d3a25")),
        1 => (new Color("#365f34"), new Color("#284a28"), new Color("#5a8a48"), new Color("#1f3a20")),
        _ => (new Color("#2a5440"), new Color("#1f4232"), new Color("#447a5a"), new Color("#18342a")),
    };

    public static void Pinheiro(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int hv = Hv(p.Variation);
        float by = -3;
        if (p.State == ElementState.Depleted) { TocoPinheiro(c, by); return; }
        int extra = def == null ? 0 : (int)(hv % 5 * def.LookF("trunk_extra", 0) / 4);
        float lean = def == null ? 0 : (hv / 7 % 3 - 1) * def.LookF("lean", 0);
        if (p.State == ElementState.Falling)
        {
            TocoPinheiro(c, by);
            // the tree turns around its foot, faster and faster, and the canopy hits the ground
            c.DrawSetTransform(new Vector2(0, by), p.FallSide * Mathf.Min(1, p.FallT * p.FallT) * 1.5f);
            ArvorePinheiro(c, p, hv, 0, extra, lean, false);
            c.DrawSetTransform(Vector2.Zero);
            return;
        }
        ArvorePinheiro(c, p, hv, by, extra, lean, true);
        if (p.Flash > 0) Fill(c, -3, by - 12 - extra, 6, 12 + extra, new Color(1, 1, 1, 0.5f * p.Flash));
    }

    private static void ArvorePinheiro(CanvasItem c, in ElementPose p, int hv, float by, int extra, float lean, bool entalhes)
    {
        int tiers = 3 + hv % 3;
        var (g0, g1, g2, g3) = Verdes(hv);
        if (hv % 7 == 0) PinheiroEm(c, p, -14, by + 2, 3, 0.7f, g0, g1, g2, g3, hv + 3, 0, 0);
        PinheiroEm(c, p, 0, by, tiers, 1f, g0, g1, g2, g3, hv, extra, lean);
        if (entalhes && p.Progress > 0)
        {
            int n = Mathf.CeilToInt(p.Progress * 4);
            for (int i = 0; i < n; i++)
            {
                float y = by - 4 - i * 2;
                Fill(c, -3, y, 3, 2, PinheiroArt.BarkShade); Fill(c, -2, y, 2, 1, PinheiroArt.CutWood);
            }
            if (p.Progress > 0.6f) Fill(c, -1, by - 10, 1, 7, PinheiroArt.BarkShade);
        }
    }

    private static void PinheiroEm(CanvasItem c, in ElementPose p, float ox, float by, int tiers, float scale, Color g0, Color g1, Color g2, Color g3, int hv, int extra, float lean)
    {
        float windPush = Mathf.Clamp(p.Wind, -1.5f, 2.5f);
        Fill(c, ox - 3, by - 12 - extra, 6, 13 + extra, Outline); Fill(c, ox - 2, by - 12 - extra, 4, 12 + extra, PinheiroArt.Bark); Fill(c, ox + 1, by - 12 - extra, 1, 12 + extra, PinheiroArt.BarkShade);
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < tiers; i++)
            {
                int sway = Mathf.RoundToInt(Mathf.Sin(p.Time * 1.2f + hv) * 0.6f + windPush * (i + 1) / tiers + lean * i);
                float w = (17 - i * 3 + hv % 3) * scale, top = Mathf.Round(by - extra - (24 + i * 11) * scale); int rows = (int)(15 * scale);
                for (int r = 0; r < rows; r++)
                {
                    float rw = Mathf.Max(1, Mathf.Round(w * (r + 1) / rows)), xx = ox - rw + (i > 0 ? sway : 0), yy = top + r;
                    if (pass == 0) { Fill(c, xx - 1, yy - 1, rw * 2 + 2, 3, Outline); continue; }
                    Fill(c, xx, yy, rw * 2, 1, g0); Fill(c, xx + rw, yy, rw, 1, g1);
                    Fill(c, xx + 1, yy, Mathf.Max(1, Mathf.Floor(rw / 3)), 1, g2);
                    if (rw > 5 && (r + hv + i * 3) % 4 == 0)
                    {
                        Fill(c, xx + Mathf.Floor(rw * 0.58f), yy, 2 + hv % 3, 1, g2);
                        Fill(c, xx + rw + Mathf.Floor(rw * 0.35f), yy, 2, 1, g3);
                    }
                    if (r == rows - 1) Fill(c, xx, yy, rw * 2, 1, g3);
                }
            }
    }

    private static void TocoPinheiro(CanvasItem c, float by)
    {
        Fill(c, -4, by - 6, 8, 7, Outline); Fill(c, -3, by - 5, 6, 5, PinheiroArt.Bark); Fill(c, 1, by - 5, 2, 5, PinheiroArt.BarkShade);
        Fill(c, -3, by - 6, 6, 1, PinheiroArt.CutWood); Fill(c, -1, by - 6, 2, 1, PinheiroArt.CutRing);
    }

    // ---------------------------------------------------------------- salgueiro

    public static void Salgueiro(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int hv = Hv(p.Variation);
        float by = -3;
        if (p.State == ElementState.Depleted) { TocoSalgueiro(c, by); return; }
        if (p.State == ElementState.Falling)
        {
            TocoSalgueiro(c, by);
            c.DrawSetTransform(new Vector2(0, by), p.FallSide * Mathf.Min(1, p.FallT * p.FallT) * 1.5f);
            ArvoreSalgueiro(c, def, p, hv, 0);
            c.DrawSetTransform(Vector2.Zero);
            return;
        }
        ArvoreSalgueiro(c, def, p, hv, by);
        if (p.Progress > 0)
        {
            int n = Mathf.CeilToInt(p.Progress * 4);
            for (int i = 0; i < n; i++) { Fill(c, -4, by - 4 - i * 2, 3, 2, SalgueiroArt.BarkShade); Fill(c, -3, by - 4 - i * 2, 2, 1, SalgueiroArt.CutWood); }
        }
        if (p.Flash > 0) Fill(c, -4, by - 14, 8, 14, new Color(1, 1, 1, 0.5f * p.Flash));
    }

    private static void ArvoreSalgueiro(CanvasItem c, ElementDef? def, in ElementPose p, int hv, float by)
    {
        float lean = (hv % 3 - 1) * 2;
        for (int y = 0; y < 16; y++)
        {
            float x = Mathf.Round(lean * y / 16f);
            Fill(c, x - 4, by - y - 1, 8, 1, Outline);
            Fill(c, x - 3, by - y - 1, 6, 1, SalgueiroArt.Bark); Fill(c, x + 1, by - y - 1, 2, 1, SalgueiroArt.BarkShade);
        }
        Color mid = def?.LookC("crown", "#5f8a44") ?? new Color("#5f8a44"), hi = def?.LookC("crown_light", "#8fbf5a") ?? new Color("#8fbf5a"), dark = def?.LookC("crown_dark", "#3f6a34") ?? new Color("#3f6a34");
        CopaSalgueiro(c, by - 16, lean, mid, hi, dark, hv);
        FiosSalgueiro(c, def, p, by - 16, lean, mid, hi, dark, hv);
    }

    private static void CopaSalgueiro(CanvasItem c, float top, float lean, Color mid, Color hi, Color dark, int hv)
    {
        float r = 13 + hv % 3, cx = lean, cy = top - 6;
        for (int pass = 0; pass < 2; pass++)
            for (int yy = (int)-r; yy <= r * 0.6f; yy++)
            {
                float w = Mathf.Round(Mathf.Sqrt(Mathf.Max(0, r * r - yy * yy)) * 1.25f);
                if (pass == 0) { Fill(c, cx - w - 1, cy + yy - 1, w * 2 + 2, 3, Outline); continue; }
                Fill(c, cx - w, cy + yy, w * 2, 1, yy < -r / 2 ? hi : yy < r / 4 ? mid : dark);
                if (w > 5 && (yy + hv) % 3 == 0)
                {
                    float branch = cx - w / 2 + (hv % 5 - 2);
                    Fill(c, branch, cy + yy, 3, 1, yy < 0 ? hi : mid);
                    Fill(c, cx + w / 2, cy + yy, 2, 1, dark);
                }
            }
    }

    private static void FiosSalgueiro(CanvasItem c, ElementDef? def, in ElementPose p, float top, float lean, Color mid, Color hi, Color dark, int hv)
    {
        int n = (int)(def?.LookF("strands", 7) ?? 7);
        float len = def?.LookF("strand_length", 18) ?? 18, r = 13 + hv % 3;
        float wind = Mathf.Clamp(p.Wind, -1.5f, 2.5f);
        for (int i = 0; i < n; i++)
        {
            float x0 = lean - r * 1.15f + i * (r * 2.3f / Mathf.Max(1, n - 1)), y0 = top - 4 + Mathf.Abs(i - (n - 1) / 2f) * 1.2f;
            float sway = Mathf.Sin(p.Time * 1.4f + i * 0.9f + hv) * 1.2f + wind * 1.6f;
            float l = len - (i % 3) * 3;
            for (int pass = 0; pass < 2; pass++)
                for (int s = 0; s < l; s++)
                {
                    float k = s / l, x = Mathf.Round(x0 + sway * k * k), w = s < l * 0.6f ? 2 : 1;
                    if (pass == 0) { Fill(c, x - 1, y0 + s, w + 2, 1, Outline); continue; }
                    Fill(c, x, y0 + s, w, 1, s % 4 == 0 ? hi : i % 2 == 0 ? mid : dark);
                }
        }
    }

    private static void TocoSalgueiro(CanvasItem c, float by)
    {
        Fill(c, -5, by - 6, 10, 7, Outline); Fill(c, -4, by - 5, 8, 5, SalgueiroArt.Bark); Fill(c, 1, by - 5, 3, 5, SalgueiroArt.BarkShade);
        Fill(c, -4, by - 6, 8, 1, SalgueiroArt.CutWood);
    }

    // ---------------------------------------------------------------- bosque (the two packs)

    /// <summary>The first pack: model <paramref name="id"/> (0 to 4 willows, 5 to 9 pines), optionally one tree (<c>look.parte</c>) of a drawing with several.</summary>
    public static void Bosque(CanvasItem c, ElementDef? def, in ElementPose p, int primeiraVariante)
    {
        int hv = Hv(p.Variation) & int.MaxValue;
        int escolha = (int)(def?.LookF("variante", 0) ?? 0);
        int id = primeiraVariante + (escolha >= 1 && escolha <= 5 ? escolha - 1 : hv % 5);
        var camadas = BosqueModelos.Todas[id];
        int alturaModelo = ArvoreDoBosqueArt.Alturas[id];
        int parte = (int)(def?.LookF("parte", 0) ?? 0);
        if (parte > 0 && ArvoreDoBosqueArt.Parte(id, parte) is { } pt) { camadas = pt.Camadas; alturaModelo = pt.Altura; }
        BosqueComum(c, def, p, hv, camadas, ArvoreDoBosqueArt.Paletas[id], alturaModelo, id < 5);
    }

    /// <summary>The Dez-Árvores pack: each tree brings its own layers and palette.</summary>
    public static void BosqueDez(CanvasItem c, ElementDef? def, in ElementPose p, BosqueCamada[] camadas, Color[] cores, int altura, bool salgueiro, bool toco = true)
        => BosqueComum(c, def, p, Hv(p.Variation) & int.MaxValue, camadas, cores, altura, salgueiro, toco);

    internal static void DoisCumes(CanvasItem c, ElementDef def, in ElementPose p, int hv)
        => BosqueComum(c, def, p, hv, BosqueModelos.Todas[9], ArvoreDoBosqueArt.Paletas[9],
            ArvoreDoBosqueArt.Alturas[9], false, false);

    // Original matrices remain available in the gallery. Transform once per source layer set.
    private static readonly System.Collections.Generic.Dictionary<BosqueCamada[],BosqueCamada[]> Agulhas = new();
    private static BosqueCamada[] Refine(BosqueCamada[] source)
    {
        if (Agulhas.TryGetValue(source,out var ready)) return ready;
        var output = (BosqueCamada[])source.Clone();
        const string ink = "obwcrdmhlfeg";
        for (int layer=0; layer<source.Length; layer++)
        {
            var part = source[layer];
            if (part.Movimento != 2 || part.Faixas.Length == 0) continue;
            int left=999, right=-999;
            foreach (var f in part.Faixas) { left=System.Math.Min(left,f.X); right=System.Math.Max(right,f.X+f.Largura); }
            int width=right-left;
            if (width<9) continue;
            var rows = new char[part.Altura+6][];
            for (int i=0;i<rows.Length;i++) rows[i]=new string('.',width+6).ToCharArray();
            foreach (var f in part.Faixas)
                for (int x=f.X;x<f.X+f.Largura;x++)
                {
                    int u=x-left, side=u*2<width?-1:1;
                    int shaft = (int)(VolumeKit.H(u/3,layer,width)%3)-1;
                    int y=f.Y-part.Topo+2+shaft;
                    int xx=u+3;
                    uint n=VolumeKit.H(x,f.Y,layer+11);
                    if (f.Cor < 0) continue;
                    if (f.Cor>=5 && n%4==0)
                    {
                        rows[y+1][xx+side]='d';
                        rows[y+2][xx+2*side]=n%8==0?'m':'d';
                        if (n%12==0) rows[y+3][xx+2*side]='m';
                    }
                    rows[y][xx]=f.Cor>=5 && n%7==0 ? 'h' : ink[f.Cor];
                    if (y>0 && n%6==0) rows[y-1][xx]='m';
                }
            output[layer]=new BosqueCamada(left-3,part.Topo-2,2,System.Array.ConvertAll(rows,row=>new string(row)));
        }
        return Agulhas[source]=output;
    }

    private static void BosqueComum(CanvasItem c, ElementDef? def, in ElementPose p, int hv, BosqueCamada[] camadas, Color[] pal, int altura, bool salgueiro, bool toco = true)
    {
        int pe = -3;
        if (p.State == ElementState.Depleted || p.State == ElementState.Falling)
        {
            if (toco) TocoBosque(c, pe, pal, altura);
            if (p.State == ElementState.Depleted) return;
        }
        bool caindo = p.State == ElementState.Falling;
        var escala = !toco && c is WorldElement exemplar ? new Vector2(exemplar.LarguraTronco,exemplar.EscalaArvore) : Vector2.One;
        if (caindo || escala != Vector2.One)
        {
            c.DrawSetTransform(new Vector2(0, pe), caindo ? p.FallSide * Mathf.Min(1, p.FallT * p.FallT) * 1.5f : 0, escala);
            pe = 0;
        }
        Color mid = pal[6], claro = pal[7], escuro = pal[5];
        if (toco && salgueiro && def != null)
        {
            mid = def.LookC("crown", mid.ToHtml(false).Insert(0, "#"));
            claro = def.LookC("crown_light", claro.ToHtml(false).Insert(0, "#"));
            escuro = def.LookC("crown_dark", escuro.ToHtml(false).Insert(0, "#"));
        }
        int extra = salgueiro ? 0 : Mathf.Clamp((int)((hv % 5) * (def?.LookF("trunk_extra", 0) ?? 0) / 4), 0, 8);
        float inclinacao = salgueiro ? 0 : (hv / 7 % 3 - 1) * (def?.LookF("lean", 0) ?? 0);
        float comprimento = salgueiro ? Mathf.Clamp((def?.LookF("strand_length", 18) ?? 18) / 18f, 0.5f, 1.6f) : 1;
        if (!salgueiro && c is WorldElement tree && (tree.Silhueta == 1 || camadas == BosqueModelos.Todas[8] || camadas == BosqueModelos.Todas[9])) camadas = Refine(camadas);
        BosqueDesenho.Desenhar(c, camadas, pal, escuro, mid, claro, extra, comprimento, altura, inclinacao, pe, hv, p.Time, p.Wind,
            def?.LookF("sway", BosqueDesenho.BalancoPadrao) ?? BosqueDesenho.BalancoPadrao, def?.LookF("flutter", BosqueDesenho.TremorPadrao) ?? BosqueDesenho.TremorPadrao);
        if (caindo || escala != Vector2.One) { c.DrawSetTransform(Vector2.Zero); return; }
        if (!toco) return; // O desenho comum já aplica os cortes do machado.
        int cortes = Mathf.Clamp(Mathf.CeilToInt(p.Progress * 4), 0, 4);
        for (int i = 0; i < cortes; i++)
        {
            Fill(c, -2, pe - 3 - 2 * i, 3, 2, pal[4]);
            Fill(c, -2, pe - 3 - 2 * i, 2, 1, pal[3]);
        }
        if (p.Flash > 0) Fill(c, -3, pe - 10, 6, 10, new Color(1, 1, 1, 0.5f * p.Flash));
    }

    private static void TocoBosque(CanvasItem c, int pe, Color[] pal, int altura)
    {
        int r = 3 + altura / 24;
        Fill(c, -r, pe - 5, 2 * r, 6, pal[0]);
        Fill(c, 1 - r, pe - 4, 2 * r - 2, 4, pal[1]);
        Fill(c, 1 - r, pe - 5, 2 * r - 2, 2, pal[3]);
        Fill(c, -2, pe - 5, 3, 1, pal[2]);
    }

    // ---------------------------------------------------------------- arbusto

    public static void Arbusto(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        var Leaf = ArbustoArt.Leaf;
        int hv = Hv(p.Variation);
        int sway = Mathf.RoundToInt(Mathf.Sin(p.Time * 1.1f + hv) * 0.6f + Mathf.Clamp(p.Wind, -1, 1.5f));
        // a passing body: every lobe leans along its way, the side lobes part around it
        float lean = Mathf.Clamp(p.Bend.X, -6, 6), dip = Mathf.Clamp(Mathf.Abs(p.Bend.Length()) * 0.4f, 0, 3), part = Mathf.Clamp(p.Bend.Length() * ArbustoArt.PartScale, 0, 4);
        var lobos = new (float X, float Y, float R)[3];
        (float X, float Y, float R)[] base_ = { (-6, -9, 7), (6, -9, 7), (0, -14, 8) };
        for (int i = 0; i < 3; i++)
        {
            var (lx, ly, r) = base_[i];
            float push = i == 0 ? -part : i == 1 ? part : 0;
            lobos[i] = (lx + push + Mathf.Round(lean * (i == 2 ? 1f : 0.6f)) + (i == 2 ? sway : 0), ly + (i == 2 ? dip : dip * 0.5f), r);
        }
        for (int pass = 0; pass < 2; pass++)
            foreach (var (lx, ly, r) in lobos)
                for (int yy = (int)-r; yy <= r; yy++)
                {
                    float w = Mathf.Round(Mathf.Sqrt(Mathf.Max(0, r * r - yy * yy)));
                    if (pass == 0) { Fill(c, lx - w - 1, ly + yy - 1, w * 2 + 2, 3, Outline); continue; }
                    Fill(c, lx - w, ly + yy, w * 2, 1, yy < -r / 3 ? Leaf[2] : yy < r / 3 ? Leaf[1] : Leaf[0]);
                    if (w > 3 && (yy + hv) % 3 == 0)
                        Fill(c, lx - w / 2, ly + yy, 2, 1, yy <= 0 ? Leaf[2] : Leaf[1]);
                }
        // The roots stay at the interaction pivot; only the outer twigs bend.
        float bx = Mathf.Round(lean * 0.6f);
        Ramos(c,hv,lean,dip,part);
        if (hv % 3 == 0) { Fill(c, -3 + bx, -10, 2, 2, Leaf[3]); Fill(c, 4 + bx, -13, 2, 2, Leaf[3]); }
        else if (hv % 4 == 1) { Fill(c, -5 + bx, -12, 1, 1, Leaf[4]); Fill(c, 2 + bx, -16, 1, 1, Leaf[4]); Fill(c, 6 + bx, -8, 1, 1, Leaf[4]); }
    }

    // Both the volume and fallback drawings share the same rooted, pixel-snapped fork.
    internal static void Ramos(CanvasItem c,int hv,float lean,float dip,float part)
    {
        Vector2 fork=new(Mathf.Round(lean*.24f),-3);
        Fill(c,-2,-1,5,2,Outline);
        c.DrawLine(Vector2.Zero,fork,PinheiroArt.BarkShade,3);
        c.DrawLine(Vector2.Zero,fork,PinheiroArt.Bark);
        for(int side=-1;side<=1;side+=2)
        {
            int length=4+((hv>>(side+2))&1);
            Vector2 end=new(Mathf.Round(lean*.6f+side*(length+part)),-3-length+Mathf.Round(dip*.45f));
            var twig=fork.Lerp(end,.6f).Round();
            c.DrawLine(fork,end,PinheiroArt.BarkShade,2);
            c.DrawLine(twig,twig+Vector2.Up*2,PinheiroArt.BarkShade);
            c.DrawLine(fork,end,PinheiroArt.Bark);
        }
    }
}
