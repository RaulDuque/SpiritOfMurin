using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>What the Tartaruga de Riacho is doing, for its drawing (T08b).</summary>
public enum TartarugaFase
{
    /// <summary>Walking slowly along the wet bank, head and legs out.</summary>
    Andando,
    /// <summary>Stopped, head out (grazing, resting).</summary>
    Parada,
    /// <summary>Withdrawn into the shell: no head, no legs, the shell down on the ground — the front is closed.</summary>
    Recolhida,
    /// <summary>Peeking: the head comes out a little after the wait (<see cref="TartarugaPose.Pescoco"/>) — the opening.</summary>
    Espiando,
    /// <summary>Dead (the carcass), on its back.</summary>
    Morta,
}

/// <summary>Everything the turtle's drawing needs at one moment (local pixels, origin under the middle of the shell).</summary>
public struct TartarugaPose
{
    /// <summary>What it is doing.</summary>
    public TartarugaFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (the legs, the head's bob).</summary>
    public float T;
    /// <summary>0–1 how far the neck is out when peeking (1 = all the way, as when walking).</summary>
    public float Pescoco;
    /// <summary>True for the rare Tartaruga Musgo-Antigo (moss and spirit herbs on the shell).</summary>
    public bool MusgoAntigo;
    /// <summary>True once its herb was picked (Musgo-Antigo only): the moss stays, the herb is gone.</summary>
    public bool ErvaColhida;
    /// <summary>0–1: a white flash right after a hit; <see cref="Faisca"/> 0–1: the spark of a hit on the closed shell.</summary>
    public float Flash, Faisca;
    /// <summary>The shell's shape (editable, <c>plains_tartaruga.json</c> → <c>shell</c>; 0 = the defaults).</summary>
    public TartarugaCasco Casco;
}

/// <summary>The shell's shape, in data (<c>assets/data/plains/plains_tartaruga.json</c> → <c>shell</c>).</summary>
public struct TartarugaCasco
{
    /// <summary>Width of the shell, px.</summary>
    public float Largura;
    /// <summary>Height of the dome (top-down 3/4: how tall it looks), px.</summary>
    public float Altura;
    /// <summary>How many scutes across the top row (2–4).</summary>
    public int Placas;

    /// <summary>The values the board was approved with.</summary>
    public static TartarugaCasco Padrao => new() { Largura = 14, Altura = 8, Placas = 3 };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly TartarugaCasco OuPadrao()
    {
        var d = Padrao;
        return new TartarugaCasco { Largura = Largura > 0 ? Largura : d.Largura, Altura = Altura > 0 ? Altura : d.Altura, Placas = Placas > 0 ? Mathf.Clamp(Placas, 2, 4) : d.Placas };
    }
}

/// <summary>
/// The Tartaruga de Riacho's drawing (T08b, element standard): a low brown-olive dome with scutes, four stubby legs and a
/// small head on a neck. Walking it bobs slowly; threatened it <b>withdraws</b> (head and legs vanish, the shell settles on
/// the ground: the closed front); after the wait it <b>peeks</b>, the neck coming out bit by bit (the opening). The rare
/// <b>Musgo-Antigo</b> carries moss and a glowing spirit herb on the shell (the herb can be picked with a calm approach).
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the <b>shell</b>: its shape (width, dome, scutes) in <c>plains_tartaruga.json</c> → <c>shell</c> or the Inspeção
/// (F, keys); the drawing itself in <see cref="Casco"/>;</item>
/// <item>the head and neck: <see cref="Cabeca"/>; the legs: <see cref="Pernas"/>; the moss and the herb: <see cref="Musgo"/>;</item>
/// <item>the colours: the constants (the Musgo-Antigo's in <see cref="MusgoCor"/>, <see cref="Erva"/>);</item>
/// <item>how long it stays withdrawn, how it peeks, the frontal damage cut: <c>plains_tartaruga.json</c>; the behaviour:
/// <c>src/Creatures/TurtleBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class TartarugaArt
{
    /// <summary>Colours: outline, shell, its light, the scutes' seams, the rim, skin, skin light, eye, belly (plastron).</summary>
    public static readonly Color Contorno = new("#16140f"), CascoCor = new("#5e5a34"), CascoLuz = new("#86804a"), Placa = new("#3c3a22"),
        Borda = new("#7a6a40"), Pele = new("#7a7a52"), PeleLuz = new("#a09a6a"), Olho = new("#1a1a14"), Ventre = new("#c8b880");

    /// <summary>The Musgo-Antigo (rare): moss on the shell and the spirit herb (a pale jade glow).</summary>
    public static readonly Color MusgoCor = new("#4e7a3a"), MusgoLuz = new("#78a84e"), Erva = new("#bff0d8"), ErvaCaule = new("#5a9a6a");

    /// <summary>The spark of a blade on the closed shell (the same as the boar's glance).</summary>
    public static readonly Color FaiscaCor = new("#fff4c8");

    /// <summary>The ground shadow (the same as the other animals).</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f);

    [System.ThreadStatic] private static PixelPainter? _paint;

    /// <summary>Draws the turtle on <paramref name="c"/> in <paramref name="p"/>.</summary>
    public static void Draw(CanvasItem c, in TartarugaPose p)
    {
        var pp = _paint ??= new PixelPainter();
        var k = p.Casco.OuPadrao();
        int s = p.Lado < 0 ? -1 : 1;
        float w = Mathf.Max(22,k.Largura+(p.MusgoAntigo ? 28 : 22)), h = Mathf.Max(10,k.Altura+(p.MusgoAntigo ? 8 : 4));
        bool dentro = p.Fase == TartarugaFase.Recolhida;
        float lift = dentro || p.Fase == TartarugaFase.Morta ? 0 : 5; // on its legs the shell sits a pixel higher
        float bob = p.Fase == TartarugaFase.Andando && Mathf.Sin(p.T * 4f) > 0 ? 1 : 0;
        c.DrawRect(new Rect2(-w / 2 - 1, -1, w + 2, 3), SombraCor);
        if (p.Fase == TartarugaFase.Morta) { Virada(pp, c, w, h); return; }
        float top = -h - lift - bob;
        if (!dentro) Pernas(pp, s, w, p);
        float neck = p.Fase switch { TartarugaFase.Recolhida => 0, TartarugaFase.Espiando => Mathf.Clamp(p.Pescoco, 0, 1), _ => 1 };
        if (neck > 0) Cabeca(pp, s, w, top + h * 0.55f, neck, p);
        Casco(pp, w, h, top, Mathf.Max(3,k.Placas+2));
        if (p.MusgoAntigo) Musgo(pp, c, w, top, p);
        pp.Flush(c, Contorno);
        if (p.MusgoAntigo && !p.ErvaColhida)
        {
            // the herb's glow, drawn after the outline so it reads as light
            float pulse = 0.35f + 0.2f * Mathf.Sin(p.T * 3f);
            c.DrawRect(new Rect2(-2, top - 5, 4, 3), new Color(Erva, pulse));
        }
        if (p.Flash > 0) c.DrawRect(new Rect2(-w / 2, top, w, h), new Color(1, 1, 1, Mathf.Min(1, p.Flash * 3)));
        if (p.Faisca > 0)
        {
            float fx = s * (w / 2 - 1), fy = top + 2;
            c.DrawRect(new Rect2(fx - 1, fy - 3, 2, 6), new Color(FaiscaCor, p.Faisca));
            c.DrawRect(new Rect2(fx - 3, fy - 1, 6, 2), new Color(FaiscaCor, p.Faisca));
        }
    }

    // x of a shape for the side the turtle faces; w = the shape's width
    private static float X(int s, float x, float w = 0) => s > 0 ? x : -x - w;

    /// <summary>The shell: a dome (wider at the rim), the light on top, the scutes' seams and the rim's band.</summary>
    private static void Casco(PixelPainter pp, float w, float h, float top, int placas)
    {
        int mid = (int)w/2;
        for (int j=0;j<h;j++)
        {
            float f=(j+1)/h;
            int radius=Mathf.RoundToInt(mid*Mathf.Sqrt(f*(2-f)));
            if(j>=h-2) radius--;
            pp.Rect(-radius,top+j,2*radius,1,j>=h-2?Borda:Ventre.Lerp(CascoCor,Mathf.Sqrt(f)));
            if(j>=h-2) continue;
            float row = j<h*.48f ? 0 : .5f;
            for(int i=0;i<placas;i++)
            {
                int x=Mathf.RoundToInt((i+row-placas*.5f)*w/placas + 1.4f*Mathf.Sin(j*.9f));
                if(Mathf.Abs(x)>radius-3) continue;
                pp.Rect(x,top+j,1,1,Placa);
                pp.Rect(x+1,top+j,1,1,j%3==0?CascoLuz:Ventre);
            }
            if(j==(int)(h*.48f)) pp.Rect(-radius+1,top+j,2*radius-2,1,Placa);
        }
        pp.Rect(-mid+3,top+h-2,w-6,1,Ventre);
        pp.Rect(-5,top,10,1,Ventre);
        for (int j=-mid+4;j<mid-2;j+=5) pp.Rect(j,top+h-2,1,1,Placa);
    }

    /// <summary>The four legs, stubby, stepping in turn when walking.</summary>
    private static void Pernas(PixelPainter pp, int s, float w, in TartarugaPose p)
    {
        float wave = p.Fase == TartarugaFase.Andando ? Mathf.Sin(p.T*4f) : 0;
        for(int i=0;i<4;i++)
        {
            int side=i%2==0?1:-1;
            float stride=(i<2?1:-1)*side*wave;
            float hip=side*(w*.31f)+(i<2?-3:0), foot=hip+stride*3;
            float y=i<2?-3:-1-Mathf.Max(0,stride)*2;
            pp.Line(s*hip,-7,s*foot,y,Pele,3);
            pp.Rect(X(s,foot-1,4),y,4,1,PeleLuz);
            pp.Rect(X(s,foot+2,1),y,1,1,Ventre);
        }
    }

    /// <summary>The head on its neck: out in front when walking; only part of the way when peeking.</summary>
    private static void Cabeca(PixelPainter pp, int s, float w, float y, float neck, in TartarugaPose p)
    {
        float baseX = w / 2 - 1, len = Mathf.Round(9 * neck);
        float bob = p.Fase == TartarugaFase.Parada && Mathf.Sin(p.T * 1.5f) > 0.6f ? 1 : 0;
        float hy = Mathf.Round(y + bob);
        if (len >= 1)
        {
            pp.Rect(X(s, baseX, len), hy-1, len, 4, Pele);
            pp.Rect(X(s, baseX, len), hy, len, 1, Ventre);
        }
        float hx = baseX + len;
        pp.Rect(X(s, hx - 3, 7), hy - 2, 7, 5, Pele);
        pp.Rect(X(s,hx-2,5),hy-3,5,1,PeleLuz);
        pp.Rect(X(s,hx,4),hy+1,4,1,Placa);
        pp.Rect(X(s, hx, 1), hy - 1, 1, 1, PeleLuz);
        pp.Rect(X(s, hx, 2), hy-1, 2, 2, Olho);
        pp.Rect(X(s, hx, 1), hy-1, 1, 1, Ventre);
    }

    /// <summary>The Musgo-Antigo's moss along the shell and the spirit herb on top (gone once picked).</summary>
    private static void Musgo(PixelPainter pp, CanvasItem c, float w, float top, in TartarugaPose p)
    {
        float x0 = Mathf.Round(-w / 2), y0 = Mathf.Round(top);
        pp.Rect(x0 + 8, y0 + 3, 5, 3, MusgoCor);
        pp.Rect(x0 + w - 11, y0 + 3, 4, 2, MusgoCor);
        pp.Rect(x0 + 11, y0 + 2, 3, 1, MusgoLuz);
        pp.Rect(x0 + 9, y0 + 4, 1, 1, MusgoLuz);
        pp.Rect(-6,y0-1,5,2,MusgoLuz);
        pp.Rect(3,y0-2,6,3,MusgoCor);
        if (p.ErvaColhida) return;
        pp.Rect(-4,y0-7,3,2,ErvaCaule);
        pp.Rect(-3,y0-6,3,1,Erva);
        pp.Rect(0, y0 - 4, 1, 4, ErvaCaule);
        pp.Rect(-2, y0 - 4, 2, 1, Erva);
        pp.Rect(1, y0 - 5, 2, 1, Erva);
        pp.Rect(0, y0 - 6, 1, 1, Erva);
    }

    /// <summary>The carcass: on its back, the pale plastron up, legs limp.</summary>
    private static void Virada(PixelPainter pp, CanvasItem c, float w, float h)
    {
        float x0 = Mathf.Round(-w / 2), y0 = -h + 2;
        pp.Rect(x0 + 1, y0, w - 2, h - 3, Ventre);
        pp.Rect(x0, y0 + 1, w, h - 5, Ventre);
        pp.Rect(x0 + 2, y0 + h - 4, w - 4, 1, Borda);
        pp.Rect(0, y0 + 1, 1, h - 5, Placa);
        for(int j=3;j<h-4;j+=4) pp.Rect(x0+3,y0+j,w-6,1,Borda);
        pp.Rect(x0 + 1, y0 - 1, 2, 1, Pele); pp.Rect(x0 + w - 3, y0 - 1, 2, 1, Pele);
        pp.Flush(c, Contorno);
    }
}
