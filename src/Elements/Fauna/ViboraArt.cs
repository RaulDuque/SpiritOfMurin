using System;
using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>What the Víbora da Grama is doing, for its drawing (T08b).</summary>
public enum ViboraFase
{
    /// <summary>Lying on the hot stone, a loose curve, still.</summary>
    Aquecendo,
    /// <summary>Slithering (out to the grass or back home).</summary>
    Rastejando,
    /// <summary>The grass stirs around it: it has felt you and starts to gather.</summary>
    Alerta,
    /// <summary>Coiled in S with the head raised: the tell — the strike comes next.</summary>
    Enrolada,
    /// <summary>The strike: the head shoots forward and the body straightens (<see cref="ViboraPose.Bote"/> 0–1).</summary>
    Bote,
    /// <summary>Going back to the stone after the strike: stretched and slow — the opening.</summary>
    Voltando,
    /// <summary>Dead (the carcass).</summary>
    Morta,
}

/// <summary>Everything the viper's drawing needs at one moment (local pixels, origin at the middle of its body on the ground).</summary>
public struct ViboraPose
{
    /// <summary>What it is doing.</summary>
    public ViboraFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (the slither's wave, the tongue, the grass).</summary>
    public float T;
    /// <summary>0–1 how far the strike has gone (0 coiled, 1 fully out).</summary>
    public float Bote;
    /// <summary>Distance in world pixels, independent of frame rate and idle time.</summary>
    public float Travel;
    public float? Settle;
    public int RestShape;
    public float QuietClock;
    internal bool HideShadow;
    internal float? CoilBlend;
    /// <summary>True for the rare Víbora Jade.</summary>
    public bool Jade;
    /// <summary>0–1: a white flash right after a hit.</summary>
    public float Flash;
    /// <summary>The curve (editable, <c>plains_vibora.json</c> → <c>curve</c>; 0 = the defaults).</summary>
    public ViboraCurva Curva;
}

/// <summary>
/// The viper's curve, in data (<c>assets/data/plains/plains_vibora.json</c> → <c>curve</c>): the creator edits it there or
/// in the Inspeção (keys), and the drawing follows.
/// </summary>
public struct ViboraCurva
{
    /// <summary>Body length, px (stretched).</summary>
    public float Comprimento;
    /// <summary>Height of the slither's wave, px.</summary>
    public float Onda;
    /// <summary>How many waves along the body when slithering.</summary>
    public float Ondas;
    /// <summary>Height of the S when coiled, px.</summary>
    public float AlturaS;
    /// <summary>How far the head rises when coiled, px.</summary>
    public float Cabeca;
    /// <summary>How far the head reaches in the strike, px.</summary>
    public float Alcance;
    /// <summary>Body thickness at the middle, px.</summary>
    public float Grossura;

    /// <summary>The values the board was approved with.</summary>
    public static ViboraCurva Padrao => new() { Comprimento = 22, Onda = 2, Ondas = 1.5f, AlturaS = 5, Cabeca = 6, Alcance = 16, Grossura = 3 };

    /// <summary>This curve, with any 0 value replaced by the default.</summary>
    public readonly ViboraCurva OuPadrao()
    {
        var d = Padrao;
        return new ViboraCurva
        {
            Comprimento = Comprimento > 0 ? Comprimento : d.Comprimento, Onda = Onda > 0 ? Onda : d.Onda, Ondas = Ondas > 0 ? Ondas : d.Ondas,
            AlturaS = AlturaS > 0 ? AlturaS : d.AlturaS, Cabeca = Cabeca > 0 ? Cabeca : d.Cabeca, Alcance = Alcance > 0 ? Alcance : d.Alcance,
            Grossura = Grossura > 0 ? Grossura : d.Grossura,
        };
    }
}

/// <summary>
/// The Víbora da Grama's drawing (T08b, element standard): a thin olive body with dark diamonds along the back, drawn as a
/// chain of points along a curve. Basking on the hot stone it lies in a loose wave; when it feels you the <b>grass stirs</b>
/// around it (<see cref="Capim"/>), then it <b>coils in S</b> with the head raised (the tell), <b>strikes</b> straight
/// forward and slithers <b>back to the stone</b> (the opening). The rare <b>Víbora Jade</b> has bright green scales.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the <b>curve</b> (length, wave, the S, the head's rise, the strike's reach, thickness): <c>plains_vibora.json</c> →
/// <c>curve</c>, or the Inspeção (F, keys); the shape of each pose: <see cref="Espinha"/>;</item>
/// <item>the head and the tongue: <see cref="Cabeca"/>; the back's diamonds: in <see cref="Draw"/>;</item>
/// <item>the stirring grass: <see cref="Capim"/>; the hot stone: <see cref="PedraQuente"/>;</item>
/// <item>the colours: the constants (the Jade's in <see cref="JadeCorpo"/>, <see cref="JadeLosango"/>);</item>
/// <item>the strike's and the recovery's times: <c>plains_vibora.json</c>; the behaviour: <c>src/Creatures/ViperBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class ViboraArt
{
    /// <summary>Colours: outline, olive body, its light, the back's diamonds, belly, head, eye, tongue.</summary>
    public static readonly Color Contorno = new("#16140f"), Corpo = new("#6e7438"), CorpoLuz = new("#98985a"), Losango = new("#3a3e1c"),
        Ventre = new("#c8bc80"), CabecaCor = new("#5e6430"), Olho = new("#e8d860"), Lingua = new("#c86a7a");

    /// <summary>The Víbora Jade (rare): bright jade scales with pale diamonds.</summary>
    public static readonly Color JadeCorpo = new("#2fa878"), JadeLuz = new("#7ce0b0"), JadeLosango = new("#14583e"), JadeCabeca = new("#24906a");

    /// <summary>The hot stone: dark grey with a warm light on top and the heat shimmer.</summary>
    public static readonly Color Pedra = new("#6a645a"), PedraLuz = new("#9a8c74"), PedraSombra = new("#4a463e"), Calor = new(1f, 0.92f, 0.75f, 0.45f);

    /// <summary>The grass tufts around it (the same greens as the Planície's grass).</summary>
    public static readonly Color CapimCor = new("#6e8a48"), CapimLuz = new("#94ac5c");

    /// <summary>The ground shadow (the same as the other animals).</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f);

    private const int Pontos = 81;
    [System.ThreadStatic] private static PixelPainter? _paint;

    /// <summary>Draws the viper on <paramref name="c"/> in <paramref name="p"/>.</summary>
    public static void Draw(CanvasItem c, in ViboraPose p)
    {
        var pp = _paint ??= new PixelPainter();
        var k = p.Curva.OuPadrao();
        int s = p.Lado < 0 ? -1 : 1;
        Span<Vector2> pts = stackalloc Vector2[Pontos];
        Espinha(p, k, pts);
        // the shadow: a thin band under the body
        for (int i = 0; !p.HideShadow && i < Pontos; i += 3)
        {
            var q = pts[i];
            c.DrawRect(new Rect2(s * q.X - 1, q.Y + 2 + (i>63 && p.Fase is ViboraFase.Enrolada or ViboraFase.Alerta ? 3 : 0), 2, 1), SombraCor);
        }
        Color[] colors = p.Jade ? Jade : Grass;
        // Paint tail to neck. Later sections cover earlier ones at intersections.
        for (int i = 0; i < Pontos; i++)
        {
            float u = i/(float)(Pontos-1);
            int radius = Mathf.RoundToInt((p.Jade ? 3.6f : 2.35f) *
                (k.Grossura/3f)*Mathf.SmoothStep(0,.28f,u)*(1-.38f*Mathf.SmoothStep(.81f,1,u)));
            var q = pts[i];
            float x = s*q.X, y = q.Y;
            pp.Rect(x-radius,y-radius,2*radius+1,2*radius+1,colors[1]);
            if (radius == 0) continue;
            int mark = i % 11;
            pp.Rect(x-radius,y-radius,2*radius+1,radius*2,colors[mark<3?3:5]);
            pp.Rect(x,y-radius,1,1,colors[mark<3?4:6]);
            if (mark==4 || mark==10) pp.Rect(x,y,1,radius,colors[2]);
            pp.Rect(x,y+radius-1,1,1,colors[4]);
            if (p.Jade && i%9==0) pp.Rect(x,y-radius-1,1,2,Jade[8]);
        }
        Cabeca(pp, s, pts[Pontos - 1], pts[Pontos - 2], p);
        pp.Flush(c, colors[0]);
        if (p.Flash > 0)
            for (int i = 0; i < Pontos; i += 2) c.DrawRect(new Rect2(s * pts[i].X - 1, pts[i].Y - 1, 3, 3), new Color(1, 1, 1, Mathf.Min(1, p.Flash * 3)));
    }

    /// <summary>
    /// The body's points from the tail (0) to the head (last), facing right, in local pixels: the shape of each pose.
    /// Stretched for basking, slithering and the way back; bunched in an S with the head raised when coiled; the strike
    /// blends the S into a straight line reaching <see cref="ViboraCurva.Alcance"/> ahead.
    /// </summary>
    public static void Espinha(in ViboraPose p, in ViboraCurva k, Span<Vector2> pts)
    {
        int n = pts.Length;
        // Resample the spine by arc distance. Anchor the neck at the old visual strike point.
        Span<Vector2> curve = stackalloc Vector2[129];
        Span<float> arc = stackalloc float[129];
        arc[0] = 0;
        float strike = p.Fase == ViboraFase.Bote ? Mathf.Clamp(p.Bote,0,1) : 0;
        float coil = p.Fase switch { ViboraFase.Enrolada => 1, ViboraFase.Alerta => .54f,
            ViboraFase.Bote => 1-strike, _ => 0 };
        coil = p.CoilBlend ?? coil;
        float settle = p.Settle ?? (p.Fase == ViboraFase.Aquecendo ? 1 : 0);
        float length = p.Jade ? 116 : 70;
        float clock = p.QuietClock;
        float adjust = settle * (Pulse(clock,2.3f,1.2f) - Pulse(clock,8.7f,1.55f));
        float breath = settle * Pulse(clock,5.2f,1.9f);
        Span<Vector2> resting = stackalloc Vector2[7];
        if (settle > 0) RestCurve(resting,p.RestShape,adjust);
        float phase = p.Travel*Mathf.Tau/32;
        bool dead = p.Fase == ViboraFase.Morta;
        for (int i=0;i<=128;i++)
        {
            float u=i/128f;
            float a=u*k.Ondas*1.56f*Mathf.Pi-phase;
            Vector2 open = new(length*u*(p.Jade ? .65f : .96f), Mathf.Sin(a)*(dead ? 6 : length*.047f*k.Onda));
            Vector2 folded = new(length*(.19f*u+.14f*Mathf.Sin(u*Mathf.Tau*1.7f)),length*.0232f*k.AlturaS*Mathf.Cos(u*Mathf.Tau*1.7f)-k.Cabeca*Mathf.SmoothStep(.68f,1,u));
            if (settle > 0)
            {
                float t = u*6;
                int j0 = Math.Min(5,(int)t);
                Vector2 rest = resting[j0].CubicInterpolate(resting[j0+1],resting[Math.Max(0,j0-1)],
                    resting[Math.Min(6,j0+2)],t-j0)*length;
                rest.Y -= breath*.75f*Mathf.Sin(u*Mathf.Pi);
                open = open.Lerp(rest,Mathf.SmoothStep(0,1,settle));
            }
            curve[i]=open.Lerp(folded,coil);
            if (i>0) arc[i]=arc[i-1]+curve[i].DistanceTo(curve[i-1]);
        }
        float scale = length/Mathf.Max(arc[128],.01f);
        float reach = Mathf.Lerp(k.Comprimento*.5f,k.Comprimento*.26f-3,coil);
        if (p.Fase==ViboraFase.Bote) reach=Mathf.Lerp(k.Comprimento*.26f-3,k.Comprimento*.26f+k.Alcance,strike);
        Vector2 anchor = new(reach-2,-2-k.Cabeca*coil);
        anchor.Y -= (p.RestShape==4 ? 4 : 1)*settle + adjust;
        if (dead) anchor.X = length*.42f;
        int j=1;
        for(int i=0;i<n;i++)
        {
            float target=arc[128]*i/(n-1);
            while(j<128 && arc[j]<target) j++;
            float f=(target-arc[j-1])/Mathf.Max(.001f,arc[j]-arc[j-1]);
            pts[i]=(anchor+(curve[j-1].Lerp(curve[j],f)-curve[128])*scale).Round();
        }
    }

    // Quiet intervals are truly still. No travel phase enters the resting spline.
    private static float Pulse(float time,float start,float duration)
    {
        float u=(Mathf.PosMod(time,13.7f)-start)/duration;
        return u<=0 || u>=1 ? 0 : Mathf.Sin(u*Mathf.Pi);
    }

    private static void RestCurve(Span<Vector2> q,int shape,float adjust)
    {
        bool loose = shape is 1 or 2;
        q[0] = new(loose ? -.76f : -.43f,.06f);
        q[1] = new(loose ? -.58f : -.54f,-.055f);
        q[2] = new(-.31f,shape==2 ? -.015f : -.095f);
        q[3] = new(loose ? -.24f : -.19f,.045f+adjust*.012f);
        q[4] = new(loose ? -.15f : -.41f,shape==3 ? .035f : .105f);
        q[5] = new(-.155f,shape==4 ? .12f : -.015f);
        q[6] = new(0,0);
    }

    private static readonly Color[] Grass = { new("#14191a"),new("#24291e"),new("#404529"),new("#626735"),new("#858347"),new("#afa459"),new("#d7c479"),new("#f5e7ac"),new("#b74634") };
    private static readonly Color[] Jade = { new("#0b1923"),new("#0d3038"),new("#11494a"),new("#15655a"),new("#218e70"),new("#49bd8a"),new("#99e7b0"),new("#d9fff0"),new("#66ffe7") };
    private static readonly string[] Wedge = "..000000../.04565320./0365544320/02431016420/01320a03310/.0122111100/..03456650/...000000".Split('/');
    private static readonly string[] Crown = "...0000000../.0035786530/025676554320/0134210184320/0122080134210/.011111111110/..0356776650/...00000000".Split('/');

    /// <summary>The head: a wedge wider than the neck, the yellow eye, and the tongue flicking when it is alert or coiled.</summary>
    private static void Cabeca(PixelPainter pp, int s, Vector2 head, Vector2 neck, in ViboraPose p)
    {
        var colors = p.Jade ? Jade : Grass;
        var rows = p.Jade ? Crown : Wedge;
        float hx = s*head.X, hy = head.Y;
        int gape = p.Fase==ViboraFase.Bote ? Mathf.RoundToInt(3*p.Bote) : 0;
        for (int y=0;y<rows.Length;y++)
            for (int x=0;x<rows[y].Length;x++)
            {
                char code=rows[y][x];
                if (code=='.') continue;
                Color tone=code=='a' ? (p.Fase==ViboraFase.Morta ? colors[1] : p.Jade ? Jade[8] : Olho)
                    : code=='9' ? Lingua : colors[code-'0'];
                int drop=y>=rows.Length-2 ? gape : 0;
                pp.Rect(hx+s*(x-3),hy+y-4+drop,1,1,tone);
            }
        if (gape>0) pp.Rect(hx+s*4,hy+2,1,gape,colors[7]);
        bool lingua = p.Fase is ViboraFase.Alerta or ViboraFase.Enrolada && Mathf.Sin(p.T * 14f) > 0;
        lingua |= p.Fase==ViboraFase.Aquecendo && Pulse(p.QuietClock,10.8f,.23f)>.2f;
        if (lingua) pp.Rect(s > 0 ? hx + 8 : hx - 10, hy, 2, 1, Lingua);
    }

    /// <summary>
    /// The grass tufts around the viper: still while it basks, <b>stirring</b> (<paramref name="mexendo"/>) the instant it
    /// feels you — the first thing you see. <paramref name="t"/> runs the sway.
    /// </summary>
    public static void Capim(CanvasItem c, float t, bool mexendo)
    {
        var pp = _paint ??= new PixelPainter();
        ReadOnlySpan<Vector2> tufos = stackalloc Vector2[] { new(-13, 3), new(-6, 5), new(4, 4), new(11, 2), new(15, 5) };
        for (int i = 0; i < tufos.Length; i++)
        {
            float sway = mexendo ? Mathf.Round(2 * Mathf.Sin(t * 16f + i * 1.7f)) : 0;
            var b = tufos[i];
            pp.Line(b.X, b.Y, b.X - 1 + sway, b.Y - 6, CapimCor, 1);
            pp.Line(b.X + 1, b.Y, b.X + 2 + sway, b.Y - 5, CapimLuz, 1);
            pp.Line(b.X + 2, b.Y, b.X + 4 + sway * 0.5f, b.Y - 4, CapimCor, 1);
        }
        pp.Flush(c, new Color(CapimCor.Darkened(0.55f), 0.9f));
    }

    /// <summary>The hot stone (Pedras do Riacho): a flat warm slab, with a heat shimmer rising from it at midday.</summary>
    public static void PedraQuente(CanvasItem c, float t, bool calor)
    {
        var pp = _paint ??= new PixelPainter();
        c.DrawRect(new Rect2(-12, 2, 24, 3), SombraCor);
        pp.Rect(-11, -3, 22, 6, Pedra);
        pp.Rect(-9, -5, 17, 3, Pedra);
        pp.Rect(-8, -5, 13, 2, PedraLuz);
        pp.Rect(-10, -2, 6, 1, PedraLuz);
        pp.Rect(-11, 2, 22, 1, PedraSombra);
        pp.Flush(c, Contorno);
        if (!calor) return;
        for (int i = 0; i < 3; i++)
        {
            float x = -6 + i * 6, y = -9 - ((t * 6 + i * 3) % 6);
            float w = Mathf.Round(Mathf.Sin(t * 5 + i));
            c.DrawRect(new Rect2(x + w, y, 1, 2), Calor);
            c.DrawRect(new Rect2(x + 1 - w, y - 2, 1, 1), Calor);
        }
    }
}
