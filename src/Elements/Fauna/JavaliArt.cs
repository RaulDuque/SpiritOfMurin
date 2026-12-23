using Godot;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The Javali da Mata's drawing (T07, element standard): a heavy wedge of a body, the head that drops when it warns,
/// the scraping hoof and its <b>dust</b>, the red eye, the dazed dots of the recovery, and the signs of each contact —
/// the <b>blade glancing off</b> the hide (a white streak and a spark on the tusk), the body <b>flinching</b> back when a
/// hit lands, and the <b>charge strip</b> on the ground along the fixed direction.
/// <b>Where to change it:</b> coat colours in FaunaPixel; the body in <see cref="Body"/>; the dust in <see cref="Dust"/>;
/// the strip in <see cref="Strip"/> (on/short/off in Esc → Modo de assistência); the glance in <see cref="Glance"/>.
/// Times and sizes of the flinch are in <c>assets/data/plains/plains_fauna.json</c>; the behaviour is
/// <c>src/Creatures/BoarBrain.cs</c> and its numbers <c>assets/data/plains/BoarTuning.tres</c>.
/// T08i, the <b>Javali Casca-de-Ferro</b>: the colours <c>Ferro*</c> below, the plates and bristles in <see cref="Placa"/>
/// (anchors relative to the shoulder and brow), the longer tusk in the head; its size, armoured front and charge in
/// <c>assets/data/plains/plains_javali.json</c>.
/// </summary>
public static class JavaliArt
{
    internal const float ApprovedMass = .35f;

    internal static void Contact(CanvasItem c,float mass)
    {
        for(int y=-2;y<=2;y++)
        {
            float w=Mathf.Round(16+8*mass-y*y);
            R(c,-w,y,w*2,1,Shadow);
        }
    }
    [System.ThreadStatic] private static Vector2[]? _strip;
    /// <summary>Colours: fur, light fur, dark, snout, tusk, eye, eye when angry, dust, ground marks, the outline, the shadow, dazed dots, the strip.</summary>
    public static readonly Color Fur = new("#4a3a2c"), FurHi = new("#6b5640"), Dark = new("#2c2219"), Snout = new("#8a6a58"), Tusk = new("#e6dcc0"),
        Eye = new("#c9a14a"), EyeAngry = new("#d05030"), DustC = new("#8f7a58"), Mark = new("#33271b"), Outline = new("#16140f"),
        Shadow = new(8 / 255f, 10 / 255f, 8 / 255f, 0.38f), Daze = new("#e6dcc0"), StripEdge = new(0.82f, 0.59f, 0.31f, 0.9f), StripFill = new(0.69f, 0.44f, 0.23f, 0.14f);

    /// <summary>T08i, the Javali Casca-de-Ferro: near-black fur, its grey-metal light, the dark, the plates on the back, their shine, the needle bristles, the long tusk.</summary>
    public static readonly Color FerroFur = new("#2b2826"), FerroFurHi = new("#545860"), FerroDark = new("#151316"), FerroPlaca = new("#7e848c"),
        FerroBrilho = new("#c4cad2"), FerroCerda = new("#0e0d0f"), FerroPresa = new("#f2ead4");

    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);

    /// <summary>Draws the boar <paramref name="b"/> on itself (local pixels, origin at its feet).</summary>
    public static void Draw(Boar b, int stripMode)
    {
        var st = b.Brain.State;
        if (st == BoarState.Dead) return;
        if (st is BoarState.Warn or BoarState.Charge) Strip(b, stripMode);
        // fixed direction: scuffed marks on the ground along the line it is about to run
        if (b.Brain.DirectionLocked)
            for (int i = 1; i <= 4; i++) { Vector2 m = b.Brain.Facing * (14 + i * 12); R(b, m.X - 1, m.Y - 1, 3, 2, new Color(Mark, 0.8f - i * 0.15f)); }
        if (!b.IronHide) { Body(b, st); return; }
        b.DrawSetTransform(Vector2.Zero, 0, Vector2.One * IronBoarSettings.Current.Scale);
        try { Body(b, st); }
        finally { b.DrawSetTransform(Vector2.Zero, 0, Vector2.One); }
    }

    /// <summary>
    /// The charge strip (T07, decision A): two dashed earth-coloured edges and a faint fill, as long as the charge
    /// really runs (what is left of it while charging) and as wide as it hits. <paramref name="mode"/>: 0 full, 1 short (the first 60 px), 2 off.
    /// </summary>
    public static void Strip(Boar b, int mode)
    {
        float len = StripLength(b, mode);
        if (len < 4) return;
        Vector2 f = b.Brain.Facing, n = new(-f.Y, f.X) , start = f * 6;
        float half = b.Tuning.ChargeHitRadius;
        var fill = _strip ??= new Vector2[4];
        fill[0] = start + n * half;
        fill[1] = start + f * len + n * half;
        fill[2] = start + f * len - n * half;
        fill[3] = start - n * half;
        b.DrawColoredPolygon(fill, StripFill);
        b.DrawDashedLine(start + n * half, start + f * len + n * half, StripEdge, 1, 4);
        b.DrawDashedLine(start - n * half, start + f * len - n * half, StripEdge, 1, 4);
    }

    /// <summary>How long the strip is drawn now (px from the boar's feet): what is left of the charge; 0 when off or not locked.</summary>
    public static float StripLength(Boar b, int mode)
    {
        if (mode >= 2 || !b.Brain.DirectionLocked && b.Brain.State != BoarState.Charge) return 0;
        if (b.Brain.State is not (BoarState.Warn or BoarState.Charge)) return 0;
        float len = b.Tuning.ChargeDistance - (b.Brain.State == BoarState.Charge ? b.Brain.Travel : 0);
        return mode == 1 ? Mathf.Min(len, 60) : Mathf.Max(0, len);
    }

    // 11B. The Atlas models still paint their own three original layers.
    private static void Body(Boar b, BoarState st)
    {
        if(b is IModeloDaFauna){Atlas(b,st);return;}
        var brain=b.Brain;
        bool sleep=st==BoarState.Sleep, asleep=sleep && SonoArt.Dormindo(brain.StateTime);
        bool charge=st==BoarState.Charge, warn=st==BoarState.Warn;
        int s=b.ArtSide;
        float time=b.AnimTime;
        float weight=warn?Mathf.Clamp(brain.StateTime/Mathf.Max(.01f,b.Tuning.WarnTime*b.Tuning.TrackFraction),0,1):0;
        float recovery=st==BoarState.Recover?1-brain.RecoveryFraction:0;
        float flinch=b.FlinchLeft/Mathf.Max(.01f,FaunaSettings.Current.BoarFlinchSeconds);
        float fx=-s*Mathf.Round(FaunaSettings.Current.BoarFlinchPx*flinch), fy=Mathf.Round(flinch);
        bool moving=b.Velocity.LengthSquared()>1;
        float elapsed = charge ? brain.Travel / Mathf.Max(1, b.Tuning.ChargeSpeed) : time;
        float phase = Mathf.PosMod(elapsed * (charge ? 3.2f : moving ? 1.3f : .48f), 1);
        float stride = charge ? Mathf.Clamp(Mathf.Min(elapsed / .08f,
            (1 - brain.Travel / Mathf.Max(1, b.Tuning.ChargeDistance)) * 8), 0, 1) : 1;
        float breath=sleep?-SonoArt.Inspira(time,brain.SleepRule,b.Variation*.17f):Mathf.Sin(Mathf.Tau*phase)*.65f;
        Contact(b,ApprovedMass);
        var head=Desenhar(b,st,b.IronHide,s,brain.Facing.Y*2,phase,moving,weight,recovery*recovery,breath,asleep,b.HitFlash,fx,fy,stride);
        if((charge || warn && !brain.DirectionLocked) && FaunaAmbiente.Dry(b.ArtTerrain,b.GlobalPosition)) Dust(b,st,s,time);
        if(asleep) SonoArt.Zzz(b,head+new Vector2(0,-6),time,brain.SleepRule,s,b.Variation*.31f);
        if(st==BoarState.Recover)
            for(int i=0;i<3;i++)
            {
                float a=time*6+i*Mathf.Tau/3, x=head.X+Mathf.Cos(a)*7, y=head.Y-9+Mathf.Sin(a)*2;
                R(b,x-1,y-1,4,4,Outline); R(b,x,y,2,2,Daze);
            }
    }

    internal static void Carcaca(CanvasItem c,bool iron)
    {
        if(iron) c.DrawSetTransform(Vector2.Zero,0,Vector2.One*IronBoarSettings.Current.Scale);
        try
        {
            Contact(c,ApprovedMass);
            Desenhar(c,BoarState.Dead,iron,1,0,0,false,0,0,0,true,0,0,0);
        }
        finally { if(iron) c.DrawSetTransform(Vector2.Zero,0,Vector2.One); }
    }

    internal static Vector2 Desenhar(CanvasItem canvas,BoarState state,bool iron,int side,float dep,float phase,
        bool moving,float weight,float brake,float breath,bool closed,float flash,float fx,float fy,float stride=1,float mass=ApprovedMass,bool guides=false)
    {
        var g=FaunaPixel.Begin(iron?6:5,1,side);
        bool dead=state==BoarState.Dead, rest=dead||state==BoarState.Sleep;
        bool warn=state==BoarState.Warn, charge=state==BoarState.Charge, root=state==BoarState.Rooting;
        bool walk=moving && !charge && !rest && !warn && state!=BoarState.Recover;
        if(rest) dep=0;
        float a=Mathf.Tau*phase, length=1-Mathf.Abs(dep)*.17f;
        float h=-9*length-weight, f=7*length+(charge?1:0)-weight;
        h-=mass*6*length;
        f+=mass*10*length;
        float bob=charge?-Mathf.Abs(Mathf.Sin(a)):walk?Mathf.Sin(a*2)*.7f:breath;
        float back=rest?-9+breath:-14+bob-dep;
        float front=rest?back-(iron?2:1):back-(iron?6:4)+dep*1.65f+weight+brake*3;
        float belly=rest?-1:back+8, chest=rest?-1:front+(iron?14:11);

        back-=mass*3;
        front-=mass*9;
        if(!rest){ belly+=mass*2; chest+=mass*3; }

        void Pata(bool fore,bool near,bool overlay=false)
        {
            float px=(fore?f:h)+(near?-1:2), py=(fore?front:back)+6;
            float u=(phase+(near?0:charge?.13f:.5f)+(fore?0:charge?.5f:.22f))%1;
            float step=walk?(u<.6f?1-u/.3f:-1+(u-.6f)*5)*2:charge?Mathf.Cos(Mathf.Tau*u)*4*stride:0;
            float foot=px+(fore?1:-1)+step+(fore?brake*3:0);
            float ground=-1-(walk && u>.6f?Mathf.Sin((u-.6f)*Mathf.Pi/.4f)*2:charge?Mathf.Max(0,Mathf.Sin(u*Mathf.Tau))*2*stride:0);
            if(warn && near && !fore && weight<1)
            {
                float scrape = 2 * Mathf.Min(1, (1 - weight) * 5);
                foot+=Mathf.Sin(weight*12)*scrape;
                ground-=Mathf.Max(0,Mathf.Cos(weight*12))*scrape;
            }
            float knee=px+(fore?-1:2)+step*.25f, ky=py+2, ankle=(knee+foot)*.5f+(fore?.7f:-2), ay=(ky+ground)/2;
            if(rest){foot=px+(dead?fore?6:-5:fore?3:4);ground=dead?1:-1;ky=-2;ay=-1;ankle=foot-1;}
            if(overlay)
            {
                g.Line(px,py,knee,ky,6);
                g.Line(knee,ky,ankle,ay,6);
                g.Line(ankle,ay,foot,ground,6);
                return;
            }
            g.Line(px-1,py,knee-1,ky-1,near?3:1,3+Mathf.RoundToInt(mass*6));
            g.Line(knee,ky,ankle,ay,near?2:0,2);
            g.Line(ankle,ay,foot,ground,near?4:1,2);
            g.Dot(foot,ground,0,3+Mathf.RoundToInt(mass*4));
            if(near) g.Dot(knee,ky,4);
        }

        Pata(false,false); Pata(true,false);
        g.Line(h-2,back+2,h-5,back,2);
        g.Line(h-5,back,h-6,back+3+breath,1);
        g.Dot(h-6,back+3+breath,0,2,2);
        g.Coat(h,f,back,front,belly,chest,true,FaunaAmbiente.Rim);
        Pata(false,true); Pata(true,true);
        g.Shoulder(f,front,chest);
        if (mass>0)
        {
            g.Oval(f-2,(front+chest)*.5f,5+Mathf.RoundToInt(8*mass),Mathf.Max(3,Mathf.RoundToInt((chest-front)*.48f)),3);
            g.Line(f-5,front+4,f+2,front+2,4,2);
            g.Line(f+1,front+5,f+6,front+8,2,4+Mathf.RoundToInt(mass*7));
        }
        float drop=root?3+Mathf.Sin(a*2):warn?2+weight:charge?3:brake*2;
        float x=f+4+(root?Mathf.Sin(a)*1.6f:brake*2), y=rest?-6:front+5+drop+dep;
        float n=x+(iron?9:10)*length, v=rest?-3:root?-4+Mathf.Sin(a*2):Mathf.Min(-4,y+4+dep);
        for(int j=0;j<10;j++)
        {
            float bx=h+j*(f-h)/10, by=back+(front-back)*j/10;
            g.Line(bx,by,bx-(j%3+1),by-1-j%3-weight*2-(iron?1:0),j%3!=0?1:2,2);
        }
        g.Poly(2,[f-3,front,f+2,front-1,x+3,y-1,n,v-2,n,v+2,x,v+3,f,chest]);
        g.Poly(3,[f-1,front+1,f+2,front,x+4,y,n-1,v-1,x,v+1,f,front+6]);
        g.Poly(1,[x-3,y,x-5,y-6,x-1,y-5,x,y]);
        g.Line(x-4,y-5,x-2,y-2,4);
        g.Line(x+1,y,n,v-2,4); g.Line(x,v+1,n,v+1,0);
        g.Dot(n-1,v-2,59,4,4); g.Dot(n+1,v-1,0,1,2);
        g.Line(x,y-1,x+3,y-1,1);
        float tusk=(iron?6:4)+mass*3;
        g.Line(n-5,v+2,n-3,v+2,5,2);
        g.Line(n-3,v+2,n,v,6); g.Line(n,v,n+1,v-tusk,6); g.Dot(n,v-tusk,6);
        if(iron)
        {
            g.Line(n-3,v+2,n-5,v-2,5);
            Placa(g,f-6,front+1,3,5); Placa(g,f-2,front,4,7);
            Placa(g,f+2,front+2,3,5); Placa(g,x,y+2,3,3); Placa(g,x+1,y-3,3,2);
        }
        g.Dot(x+2,y,closed?0:iron?66:warn||charge?60:61,closed?2:1);
        if(guides)
        {
            g.Line(h,back+6,f,front+6,6);
            g.Line(f,front+6,x,y,6);
            g.Line(x,y,n,v,6);
            Pata(false,true,true);
            Pata(true,true,true);
        }
        g.Paint(canvas,flash,fx,fy);
        if(canvas is Boar { Spark: >0 } b)
            Glance(b,side*(n+1)+fx-2,v-tusk+fy+2);
        return new Vector2(side*(x+2)+fx,y+fy);
    }

    private static void Placa(FaunaPixel g,float x,float y,float w,float height)
    {
        g.Poly(62,[x-w,y+2,x,y-2,x+w,y,x+w-1,y+height,x,y+height+2,x-w,y+height-1]);
        g.Poly(64,[x-w+1,y+1,x,y-1,x+w-1,y,x+1,y+height-1,x-w+1,y+height-2]);
        g.Line(x-w+1,y+1,x,y-1,65);
        g.Line(x,y+1,x+1,y+height-1,63);
        g.Dot(x-1,y+height-2,65);
    }

    private static void Atlas(Boar b, BoarState st)
    {
        if (st == BoarState.Sleep) { Dormindo(b); return; } // T13
        int s = b.Brain.Facing.X < 0 ? -1 : 1;
        bool warn = st == BoarState.Warn, charge = st == BoarState.Charge, dazed = st == BoarState.Recover;
        float t = b.AnimTime, headDrop = warn || charge ? 3 : 0;
        float bob = b.Velocity.LengthSquared() > 1 ? Mathf.Round(Mathf.Sin(t * (charge ? 30 : 8))) : 0;
        float shake = dazed ? Mathf.Round(Mathf.Sin(t * 18) * 1) : 0;
        // the flinch: the body pushed back (away from its facing) and a little lower when a hit lands
        float fk = b.FlinchLeft > 0 ? b.FlinchLeft / Mathf.Max(0.01f, FaunaSettings.Current.BoarFlinchSeconds) : 0;
        float fx = -s * Mathf.Round(FaunaSettings.Current.BoarFlinchPx * fk), fy = Mathf.Round(fk);
        R(b, -14, -2, 28, 5, Shadow);
        float scrape = warn ? Mathf.Round(Mathf.Sin(t * 22) * 3) : 0;
        float hx = fx + (s > 0 ? 11 : -19), hy = -14 + headDrop + bob + shake + fy;
        if (b is IModeloDaFauna desenho)
        {
            var m = desenho.Modelo;
            m.Terceira.Pintar(b,m.Pal,s,fx,passo:-scrape*s);
            m.Corpo.Pintar(b,m.Pal,s,fx,bob+fy);
            m.Detalhe.Pintar(b,m.Pal,s,fx,headDrop+bob+shake+fy,bravo:warn||charge);
        }
        Dust(b, st, s, t);
        if (dazed)
            for (int i = 0; i < 3; i++)
            {
                float a = t * 6 + i * Mathf.Tau / 3, dx = hx + 3 + Mathf.Cos(a) * 7, dy = hy - 7 + Mathf.Sin(a) * 2;
                R(b, dx - 1, dy - 1, 4, 4, Outline); R(b, dx, dy, 2, 2, Daze);
            }
        if (b.HitFlash > 0) R(b, fx - 12, -18, 24, 13, new Color(1, 1, 1, b.HitFlash * 3));
        if (b.Spark > 0) Glance(b, hx, hy);
    }

    private static void Dormindo(Boar b)
    {
        int s = b.Brain.Facing.X < 0 ? -1 : 1;
        var rule = b.Brain.SleepRule;
        float t = b.AnimTime, breath = SonoArt.Inspira(t, rule, b.Variation * 0.17f);
        bool asleep = SonoArt.Dormindo(b.Brain.StateTime);
        R(b, -14, -2, 28, 5, Shadow);
        float hx = s > 0 ? 10 : -18, hy = -7;
        if (b is IModeloDaFauna desenho)
        {
            var m = desenho.Modelo;
            m.Corpo.Pintar(b, m.Pal, s, 0, 4 - breath, sy: 0.6f + breath * 0.05f, flash: b.HitFlash * 3);
            m.Detalhe.Pintar(b, m.Pal, s, 0, 7, sy: 0.8f);
        }
        if (b.HitFlash > 0) R(b, -12, -10, 24, 9, new Color(1, 1, 1, b.HitFlash * 3));
        if (asleep) SonoArt.Zzz(b, new Vector2(hx + 2, hy - 6), t, rule, s, b.Variation * 0.31f);
    }

    /// <summary>The dust of the scraping hoof (warning) and behind the charge.</summary>
    public static void Dust(Boar b, BoarState st, int s, float t)
    {
        if (st == BoarState.Warn)
            for (int i = 0; i < 3; i++) { float k = Mathf.PosMod(t * 3 + i * 0.33f, 1f); R(b, (b is IModeloDaFauna ? -12 : -14) * s - s * k * 10, -3 - k * 6, 2, 2, new Color(DustC, 1 - k)); }
        if (st == BoarState.Charge)
            for (int i = 0; i < 4; i++) { Vector2 d = -b.Brain.Facing * (14 + i * 6); R(b, d.X, d.Y - 3 - i, 3, 2, new Color(DustC, 0.7f - i * 0.15f)); }
    }

    /// <summary>The blade glancing off the hide: a spark on the tusk and a white streak along the side that was struck.</summary>
    public static void Glance(Boar b, float hx, float hy)
    {
        float k = Mathf.Clamp(b.Spark / 0.2f, 0, 1);
        R(b, hx + 2, hy - 4, 1, 4, Tusk); R(b, hx, hy - 2, 5, 1, Tusk);
        Vector2 from = b.GlanceFrom.LengthSquared() > 0.01f ? b.GlanceFrom.Normalized() : Vector2.Up;
        Vector2 at = from * 10 + new Vector2(0, -10), along = new(-from.Y, from.X);
        b.DrawLine(at - along * 6, at + along * 6, new Color(1, 1, 1, k), 1);
        b.DrawLine(at - along * 3 + from, at + along * 4 + from, new Color(1, 0.95f, 0.7f, k * 0.8f), 1);
    }
}
