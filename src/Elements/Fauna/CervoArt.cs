using System;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>Who the deer is, for its drawing (T08e).</summary>
public enum CervoPapel
{
    /// <summary>A doe: slender, no antlers, white rump.</summary>
    Femea,
    /// <summary>A fawn: small, rufous, white spots on the back, big ears.</summary>
    Filhote,
    /// <summary>An antlered stag: bigger, darker, a thick neck with a mane and the antlers.</summary>
    Macho,
}

/// <summary>What a deer is doing, for its drawing.</summary>
public enum CervoFase
{
    /// <summary>Head down to the grass.</summary>
    Pastando,
    /// <summary>Head up, looking about.</summary>
    Olhando,
    /// <summary>Walking a few steps.</summary>
    Andando,
    /// <summary>A light trot (a fawn catching up; a stag going to its post).</summary>
    Trotando,
    /// <summary>The alert: head high, ears forward, the white tail raised.</summary>
    Alerta,
    /// <summary>Running in bounds, the white tail up.</summary>
    Correndo,
    /// <summary>A stag at its post: hooves planted wide, antlers half lowered toward the player.</summary>
    Firme,
    /// <summary>A stag announcing the charge: a front hoof pawing, the head right down, the antlers pointed forward.</summary>
    Aviso,
    /// <summary>The charge: low and stretched, antlers forward.</summary>
    Investida,
    /// <summary>After the charge: head up, mouth open, a breath of steam (the opening).</summary>
    Recuperando,
    /// <summary>Lying down at night, legs folded.</summary>
    Deitado,
    /// <summary>Dead (the carcass): on its side.</summary>
    Morto,
}

/// <summary>Everything a deer's drawing needs at one moment (local pixels, origin at its feet on the ground).</summary>
public struct CervoPose
{
    /// <summary>Who it is.</summary>
    public CervoPapel Papel;
    /// <summary>What it is doing.</summary>
    public CervoFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (the gait, breathing, the tail).</summary>
    public float T;
    /// <summary>True for the Cervo de Cristal (antlers of bone with crystal growing from them, Ki inside).</summary>
    public bool Cristal;
    /// <summary>0 … 1: the Ki inside the crystal antlers.</summary>
    public float Brilho;
    /// <summary>True at dusk: the Ki rises from the crystal in threads (the hint for whoever stops to watch).</summary>
    public bool Entardecer;
    /// <summary>0 … 1: how far into the warning (the pawing hoof).</summary>
    public float Aviso;
    /// <summary>0–1: a white flash right after a hit.</summary>
    public float Flash;
    /// <summary>0–0.3: a spark on the antlers (a blow turned aside).</summary>
    public float Faisca;
    /// <summary>The shape (editable, <c>plains_cervo.json</c> → <c>shape</c>; 0 = the defaults).</summary>
    public CervoForma Forma;
    /// <summary>Atelier 05: 0 … 1 through the moment — the charge travelled in the <see cref="CervoFase.Investida"/>, the
    /// recovery spent in <see cref="CervoFase.Recuperando"/>.</summary>
    public float Progresso;
    /// <summary>Atelier 05: the fraction of the warning at which the stag's aim locks (<c>warn_track_fraction</c>; 0 = 0.6):
    /// from then the hooves are planted and the antlers point where the charge will go.</summary>
    public float Trava;
    /// <summary>Atelier 05: the up/down part of where it faces (−1 up the screen … +1 down): the lowered antlers tilt with
    /// it, so they point along the real charge and not only left or right.</summary>
    public float Mira;
    public float? AlertTime, ChargeTime;
    public bool MotherBehind;
    public bool Rim, Dry;
}

/// <summary>The deer's shape, in data (<c>assets/data/plains/plains_cervo.json</c> → <c>shape</c>).</summary>
public struct CervoForma
{
    /// <summary>Adult body length, px.</summary>
    public float Corpo;
    /// <summary>Adult leg length, px.</summary>
    public float Perna;
    /// <summary>Neck length, px.</summary>
    public float Pescoco;
    /// <summary>Head length, px.</summary>
    public float Cabeca;
    /// <summary>Height of the stag's antlers, px.</summary>
    public float Galhada;
    /// <summary>Tines on each antler beam.</summary>
    public float Pontas;
    /// <summary>The fawn's size as a fraction of an adult.</summary>
    public float Filhote;

    /// <summary>The values the board was drawn with.</summary>
    public static CervoForma Padrao => new() { Corpo = 16, Perna = 9, Pescoco = 7, Cabeca = 5, Galhada = 9, Pontas = 3, Filhote = 0.62f };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly CervoForma OuPadrao()
    {
        var d = Padrao;
        return new CervoForma
        {
            Corpo = Corpo > 0 ? Corpo : d.Corpo, Perna = Perna > 0 ? Perna : d.Perna, Pescoco = Pescoco > 0 ? Pescoco : d.Pescoco, Cabeca = Cabeca > 0 ? Cabeca : d.Cabeca,
            Galhada = Galhada > 0 ? Galhada : d.Galhada, Pontas = Pontas > 0 ? Pontas : d.Pontas, Filhote = Filhote > 0 ? Filhote : d.Filhote,
        };
    }
}

/// <summary>
/// 11B · Orvalho. Shape controls proportions, PoseOf supplies the gameplay clock.
/// </summary>
public static class CervoArt
{
    /// <summary>Colours of the doe: outline, coat, its dark (back), belly, white rump and tail flag, muzzle and hooves, eye.</summary>
    public static readonly Color Contorno = new("#16140f"), Pelo = new("#9a6a3e"), PeloEscuro = new("#6e4a2a"), Barriga = new("#d8c09a"),
        Garupa = new("#efe6d2"), Focinho = new("#3a2a1e"), Olho = new("#16140f"), Cascos = new("#2a1e16");

    /// <summary>Colours of the stag: coat, its dark, the mane, the antlers and their shade.</summary>
    public static readonly Color PeloMacho = new("#7e5634"), PeloMachoEscuro = new("#54381f"), Juba = new("#4a321e"),
        GalhadaCor = new("#d9c9a3"), GalhadaSombra = new("#9c8862");

    /// <summary>Colours of the fawn: coat, its dark, the white spots.</summary>
    public static readonly Color PeloFilhote = new("#b47a44"), PeloFilhoteEscuro = new("#8a5a30"), Mancha = new("#f2e8d2");

    /// <summary>The Cervo de Cristal: the translucent antler, its edge, the Ki inside and the Ki's bright core.</summary>
    public static readonly Color Cristal = new(0.78f, 0.95f, 0.97f, 0.55f), CristalBorda = new("#7fd3da"), Ki = new("#8ff7e4"), KiNucleo = new("#ffffff");

    /// <summary>Atelier 05: the blades of grass at a grazing muzzle.</summary>
    public static readonly Color Capim = new("#7a9a4a");

    /// <summary>The ground shadow, the dust of the pawing and the breath of the recovery.</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f), Poeira = new(0.78f, 0.72f, 0.56f, 0.8f), Vapor = new(0.95f, 0.95f, 0.92f, 0.6f);

    /// <summary>The stag's size against a doe's (body length, legs).</summary>
    public const float MachoEscala = 1.12f;

    /// <summary>Where the fawn's spots sit along its back (fractions of the body length from the rump, and px below the back line).</summary>
    public static readonly (float X, float Y)[] Manchas = { (.15f,1), (.36f,2), (.6f,1), (.76f,3), (.23f,4), (.53f,4) };

    // ---- the painter: outlines first, then the fills, mirrored by the side the deer faces ----

    [ThreadStatic] private static int _side;
    /// <summary>Atelier 05: the stride of a bound (<see cref="CervoFase.Correndo"/>, <see cref="CervoFase.Investida"/>):
    /// gathered under the body, pushing off (the weight passes from the haunch to the hooves), in the air (the ground
    /// shows under the belly).</summary>
    public enum Passada { Recolhida, Impulso, Suspensa }

    /// <summary>The stride at time <paramref name="t"/>: a bound lasts 1 / <see cref="SaltosPorSegundo"/> s, gathered for the
    /// first third, pushing off to 55 %, then in the air.</summary>
    public static Passada PassadaEm(float t)
    {
        float u = Mathf.PosMod(t * SaltosPorSegundo, 1);
        return u < 0.33f ? Passada.Recolhida : u < 0.55f ? Passada.Impulso : Passada.Suspensa;
    }

    /// <summary>Bounds per second in the flight and the charge.</summary>
    public const float SaltosPorSegundo = 2.2f;

    /// <summary>Atelier 05: true once the stag's aim has locked in the warning (<see cref="CervoPose.Trava"/>).</summary>
    public static bool Travado(in CervoPose p) => p.Fase == CervoFase.Aviso && p.Aviso >= (p.Trava > 0 ? p.Trava : 0.6f);

    private static FaunaPixel Montar(CervoPose p, out float top, out float width)
    {
        var k = p.Forma.OuPadrao();
        bool young = p.Papel == CervoPapel.Filhote, stag = p.Papel == CervoPapel.Macho;
        bool dead = p.Fase == CervoFase.Morto, rest = dead || p.Fase == CervoFase.Deitado;
        bool charge = p.Fase == CervoFase.Investida, warn = p.Fase == CervoFase.Aviso;
        bool run = charge || p.Fase == CervoFase.Correndo, trot = p.Fase == CervoFase.Trotando;
        bool walk = trot || p.Fase == CervoFase.Andando, alert = p.Fase == CervoFase.Alerta;
        float scale = young ? k.Filhote : stag ? MachoEscala : 1;
        var g = FaunaPixel.Begin(young ? 1 : stag ? p.Cristal ? 3 : 2 : p.Cristal ? 4 : 0,scale,p.Lado);
        _kiHas = false;
        _side = p.Lado < 0 ? -1 : 1;
        float speed = run ? SaltosPorSegundo : trot ? 2 : walk ? 1.15f : .46f;
        float clock = p.ChargeTime ?? p.T;
        float t = Mathf.PosMod(clock * speed * (young && (walk || run) ? 1.32f : 1),1);
        float a = MathF.Tau*t, breath = dead ? 0 : Mathf.Sin(a)*.65f;
        float dep = rest ? 0 : 2*p.Mira, length = (1-Mathf.Abs(dep)*.17f)*k.Corpo/16;
        float stride = charge ? Mathf.Clamp(Mathf.Min(clock / .08f, (1 - p.Progresso) * 8), 0, 1) : 1;
        float lift = run && t>.55f ? Mathf.Sin((t-.55f)*Mathf.Pi/.45f)*3*stride : 0;
        float weight = warn ? Mathf.Min(1,p.Aviso/(p.Trava>0?p.Trava:.6f)) : 0;
        float brake = p.Fase == CervoFase.Recuperando ? (1-p.Progresso)*(1-p.Progresso) : 0;
        float bob = run ? -Mathf.Abs(Mathf.Sin(a))*1.7f : walk ? Mathf.Sin(2*a)*.7f : breath;
        float h = -7*length-weight, f = 6*length+(charge?1:0)-weight;
        float back = rest ? -7+breath : -8-k.Perna+bob-lift-dep;
        float front = rest ? back-(stag?2:1) : back-(stag?2:0)+dep*1.65f+weight+brake*3;
        float belly = rest ? -1 : back+(young?6:5), chest = rest ? -1 : front+(stag?10:8);
        top = front*scale;
        width = (f-h+6)*scale;

        void Pernas(bool fore,bool near)
        {
            float x=(fore?f:h)+(near?-1:2), y=(fore?front:back)+3;
            float u=(t+(near?0:run?.13f:.5f)+(fore?0:run?.5f:.22f))%1;
            float step=walk?(u<.6f?1-u/.3f:-1+(u-.6f)*5)*3:run?Mathf.Cos(MathF.Tau*u)*7*stride:0;
            float foot=x+(fore?1:-1)+step+(fore?brake*3:0);
            float ground=-1-lift-(walk && u>.6f?Mathf.Sin((u-.6f)*Mathf.Pi/.4f)*2:run?Mathf.Max(0,Mathf.Sin(u*MathF.Tau))*4*stride:0);
            if(warn && near && fore && !Travado(p))
            {
                float scrape = 2 * Mathf.Min(1, (1 - weight) * 5);
                foot+=Mathf.Sin(p.Aviso*24)*scrape;
                ground-=Mathf.Max(0,Mathf.Cos(p.Aviso*24))*scrape;
            }
            float knee=x+(fore?-1:2)+step*.25f, ky=y+4, ankle=(knee+foot)*.5f+(fore?.7f:-2), ay=(ky+ground)/2;
            if(rest){foot=x+(dead?fore?6:-5:fore?3:4); ground=dead?1:-1; ky=-2; ay=-1; ankle=foot-1;}
            g.Line(x-1,y,knee-1,ky-1,near?3:1,fore?2:3);
            g.Line(knee,ky,ankle,ay,near?2:0);
            g.Line(ankle,ay,foot,ground,near?4:1);
            g.Dot(foot,ground,0,young?1:2);
            if(near) g.Dot(knee,ky,4);
        }

        Pernas(false,false); Pernas(true,false);
        float tail=back+(alert||run?-3:3)+breath;
        g.Line(h-2,back+1,h-5,tail,4,2);
        g.Line(h-3,back+2,h-5,tail+1,6);
        g.Coat(h,f,back,front,belly,chest,false,p.Rim);
        Pernas(false,true); Pernas(true,true);
        g.Shoulder(f,front,chest);
        g.Line(h-3,back+2,h-2,belly,5,2);
        if(young)
            foreach(var spot in Manchas) g.Dot(h+spot.X*(f-h),back+spot.Y,6,2);

        bool grazing=p.Fase==CervoFase.Pastando;
        float up=alert?Mathf.Clamp(((p.AlertTime??1)-.096f)*2.875f,0,1):1;
        float tilt=grazing?1:alert?1-up:warn?.28f+.58f*weight:charge?.8f:p.Fase==CervoFase.Firme?.32f:brake>0?.65f*brake:run?.38f:0;
        float neck=(young?8:stag?10:12)*k.Pescoco/7, nx=f+3+(4+tilt*5)*length;
        float ny=front-neck+(neck+8)*tilt+dep*2+breath;
        if(grazing) ny=-6+Mathf.Sin(2*a)*.5f;
        if(alert) ny=Mathf.Lerp(-6,ny,up);
        if(rest){nx=f+5;ny=dead?-3:young?front+2:front-5;}
        float w=stag?4:young?2:2.7f;
        g.Poly(2,[f-w,front+2,nx-2,ny-1,nx+1,ny+2,f+3,chest,f-2,front+4]);
        g.Line(f-1,front,nx-1,ny,3,w);
        g.Line(f+2,front+4,nx+1,ny+2,5,2);
        g.Line(f-1,front-1,nx-1,ny-1,4);
        float angle=grazing?.64f:alert?Mathf.Lerp(.64f,dep*.09f,up):tilt*.31f+dep*.09f, span=(young?5:7-Mathf.Abs(dep)*.7f)*k.Cabeca/5;
        float xx=nx+span*Mathf.Cos(angle), yy=ny+span*Mathf.Sin(angle)+1;
        float ear=alert?Mathf.Min(1,6.25f*(p.AlertTime??1)):warn||run?0:rest?.2f:young&&trot?1:.7f+.25f*Mathf.Sin(a);
        float sweep=young && p.MotherBehind && !run && !rest ? 2 : 0;
        g.Poly(3,[nx-1,ny,nx-6-sweep,ny-1-4*ear,nx-3-sweep,ny-1-4*ear,nx+1,ny-1]);
        g.Line(nx-4,ny-2*ear-1,nx-2,ny-1,5);
        g.Line(nx+1,ny-2,nx+3,ny-3-2*ear,2,2);
        g.Poly(3,[nx-2,ny,nx,ny-3,nx+3,ny-2,xx,yy-1,xx,yy+1,nx+1,ny+3]);
        g.Line(nx+1,ny+2,xx-1,yy+1,5);
        g.Line(nx+2,ny-2,xx,yy-1,4);
        g.Dot(xx,yy-1,0,2,2);
        g.Dot(nx+2,ny-1,0,2);
        if(!rest) g.Dot(nx+3,ny-1,p.Cristal?58:57);
        if(grazing) g.Line(xx+1,yy,xx+3,yy-2,68);
        if(stag||p.Cristal)
        {
            float ang=grazing?1.15f:alert?1.15f*(1-up):warn||charge?.93f+(charge?1:weight)*.34f+dep*.33f:dead?1.26f:p.Fase==CervoFase.Firme?.46f:tilt*.8f;
            Galhada(g,k,nx,ny,ang,stag,p.Cristal,scale);
        }
        if(p.Cristal && !dead)
        {
            Facet(g,h+1,back); Facet(g,f-1,front); Facet(g,f+1,front+3);
        }
        return g;
    }

    private static void Facet(FaunaPixel g,float x,float y)
    {
        g.Poly(55,[x-2,y+1,x,y-2,x+2,y,x,y+3]);
        g.Line(x,y-2,x+1,y,56);
    }

    private static void Galhada(FaunaPixel g,CervoForma k,float nx,float ny,float angle,bool stag,bool ice,float scale)
    {
        float sin=Mathf.Sin(angle), cos=Mathf.Cos(angle);
        for(int i=1;i>=0;i--)
        {
            bool far=i==1;
            float length=(stag?14*k.Galhada/9:5)*(far?.82f:1), ox=nx+1-i*2, oy=ny-2;
            Vector2 Fork(float q,float offset)
            {
                float x=(far?-1:1)*offset+q*(far?-3:1);
                return new(ox+x*cos+q*length*sin,oy+x*sin-q*length*cos);
            }
            Vector2 prev=new(ox,oy);
            int segments=stag?Mathf.Clamp(Mathf.RoundToInt(k.Pontas)+1,2,8):4;
            for(int j=1;j<=segments;j++)
            {
                float q=(float)j/segments;
                Vector2 point=Fork(q,j==3?3:2);
                bool crystal=ice && q>=(stag?CristalDesde:.25f);
                int tone=crystal?far?50:5:far?51:52;
                g.Line(prev.X,prev.Y,point.X,point.Y,tone,j<3&&stag?2:1);
                if(j<segments && (stag||j==2))
                {
                    var v=Fork(q+.22f,j==1?-2:j==2?5:0);
                    g.Line(point.X,point.Y,v.X,v.Y,tone);
                    if(crystal) g.Dot(v.X,v.Y,53);
                }
                if(crystal&&!far) g.Dot(point.X,point.Y,54);
                prev=point;
            }
            if(ice&&!far){_kiTip=new Vector2(Mathf.Round(prev.X*scale),Mathf.Round(prev.Y*scale));_kiHas=true;}
        }
    }

    public static void Draw(CanvasItem c,CervoPose p)
    {
        var g=Montar(p,out float top,out float width);
        c.DrawRect(new Rect2(-width/2-2,-1,width+4,3),SombraCor);
        g.Paint(c,p.Flash);
        if(p.Fase==CervoFase.Morto) _kiHas=false;
        Ki_(c,p);
        if(p.Fase is not (CervoFase.Morto or CervoFase.Deitado)) Extras(c,p,width,top);
    }

    public static Rect2 Caixa(CervoPose p)
    {
        var g=Montar(p,out _,out float width);
        _kiHas=false;
        return g.Bounds.Merge(new Rect2(-width/2-2,-1,width+4,3));
    }

    public const float CristalDesde = 0.45f;

    /// <summary>Atelier 05: the crystal's opaque body (with <see cref="CristalBorda"/> on the far beam) — opaque so the outline
    /// keeps the antlers' shape at dusk; it warms toward <see cref="Ki"/> as the glow rises.</summary>
    public static readonly Color CristalSolido = new("#bfe9ee");

    [ThreadStatic] private static Vector2 _kiTip;
    [ThreadStatic] private static bool _kiHas;

    // the Cervo de Cristal's Ki: a soft halo at the antlers' tips; at dusk, threads rising (drawn over the outline)
    private static void Ki_(CanvasItem c, in CervoPose p)
    {
        if (!_kiHas || !p.Cristal) { _kiHas = false; return; }
        _kiHas = false;
        float x = _side < 0 ? -_kiTip.X - 1 : _kiTip.X, y = _kiTip.Y;
        float a = Mathf.Clamp(p.Brilho, 0, 1);
        c.DrawCircle(new Vector2(x, y + 2), 3 + 2 * a, new Color(Ki, 0.08f + 0.18f * a));
        c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), 1, 1), new Color(KiNucleo, 0.4f + 0.6f * a));
        if (p.Entardecer) FiosDeKi(c, new Vector2(x, y), p.T, a);
    }

    /// <summary>The dusk hint: three threads of Ki rising from the crystal antlers and fading, stronger the longer you stand still.</summary>
    public static void FiosDeKi(CanvasItem c, Vector2 tip, float t, float glow)
    {
        for (int i = 0; i < 3; i++)
        {
            float u = Mathf.PosMod(t * 0.45f + i / 3f, 1);
            float x = tip.X - 2 + i * 2 + Mathf.Sin(t * 2 + i) * 1.5f, y = tip.Y - 2 - u * 14;
            c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), 1, 2), new Color(Ki, (1 - u) * glow * 0.9f));
        }
    }

    // the pawing dust, the recovery's breath, the spark of a turned blow
    private static void Extras(CanvasItem c, in CervoPose p, float L, float top)
    {
        float s = _side;
        if (p.Fase == CervoFase.Aviso && !Travado(p) && p.Dry)
        {
            float k = Mathf.PosMod(p.T * 3, 1);
            for (int i = 0; i < 3; i++) c.DrawRect(new Rect2(s * (L / 2 + 1 + i * 2 + k * 3) - (s < 0 ? 1 : 0), -2 - i - k * 2, 1, 1), new Color(Poeira, 1 - k));
        }
        if (p.Fase == CervoFase.Recuperando && p.Progresso < 0.75f)
        {
            float k = Mathf.PosMod(p.T * 1.5f, 1);
            c.DrawRect(new Rect2(s * (L / 2 + 6 + k * 4) - (s < 0 ? 2 : 0), top - 9 - k * 3, 2, 1), new Color(Vapor, 1 - k));
        }
        if (p.Faisca > 0)
        {
            float x = s * (L / 2 + 8), y = top - 2;
            c.DrawRect(new Rect2(x - 2, y, 5, 1), new Color(1, 1, 0.85f, p.Faisca * 3)); c.DrawRect(new Rect2(x, y - 2, 1, 5), new Color(1, 1, 0.85f, p.Faisca * 3));
        }
    }
}
