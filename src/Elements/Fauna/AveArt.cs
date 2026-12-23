using Godot;

namespace SpiritOfMurin.Elements;

// Render-only steering. Keep the flock's velocity and landing target untouched.
internal struct FlightProjection
{
    internal Vector2 Direction;
    internal float Bank;
    internal readonly int Side(int fallback) => Mathf.Abs(Direction.X)<.01f ? fallback : Direction.X<0 ? -1 : 1;

    internal void Update(bool flying,Vector2 velocity,float dt)
    {
        if(!flying || velocity.IsZeroApprox()) { this=default; return; }
        Vector2 goal=velocity.Normalized();
        if(Direction==Vector2.Zero) Direction=goal;
        float turn=Direction.AngleTo(goal);
        Direction=Direction.Rotated(Mathf.Clamp(turn,-10*dt,10*dt)).Normalized();
        Bank=Mathf.MoveToward(Bank,Mathf.Clamp(turn,-.65f,.65f),dt*5);
    }
}

// Local coordinates run forward (+x) and down (+y). Project joints before rounding.
// Leave 32 rows below the origin for the near wing. Altitude never enters the buffer.
internal readonly struct AveArt
{
    private readonly FaunaPixel g;
    private readonly float vertical, lateral, forwardX;
    private readonly bool rare, rim, guides;
    private const int Lift = 24;

    internal AveArt(int species, bool special, int side, Vector2 direction, bool skeleton=false)
    {
        guides = skeleton;
        rare = special;
        rim = FaunaAmbiente.Rim;
        g = FaunaPixel.Bird(species, special, side);
        vertical = Mathf.Clamp(direction.Y, -1, 1);
        forwardX = Mathf.Sqrt(Mathf.Max(0,1-vertical*vertical));
        lateral = species==0 && direction!=Vector2.Zero ? .16f+.84f*Mathf.Abs(direction.X) : 1 - .66f * Mathf.Abs(vertical);
    }

    internal void Paint(CanvasItem c, float flash, float height, bool water = false) =>
        g.Paint(c, flash, 0, Lift - Mathf.Round(height), water ? 0 : 80);

    internal Rect2 Bounds(float height) => new Rect2(g.Bounds.Position + Vector2.Down * (Lift - Mathf.Round(height)), g.Bounds.Size);

    private void D(float x, float y, int tone, float width = 1, float height = 1) =>
        g.Dot(x, y-Lift, tone, width, height);
    private void L(float x, float y, float a, float b, int tone, int width = 1) =>
        g.Line(x, y-Lift, a, b-Lift, tone, width);
    private void O(float x, float y, int w, int h, int tone) => g.Oval(x, y-Lift, w, h, tone);
    private void Stroke(Vector2 a, Vector2 b, int color, int size) => L(a.X,a.Y,b.X,b.Y,color,size);

    private void Feather(Vector2 root, Vector2 end, int tone, int width)
    {
        Stroke(root,end,1,width+1);
        Stroke(root,end,tone,width);
        Stroke(root,end,tone+1,1);
    }

    // Fixed samples of the primary feather fan. The curve depends on the index only.
    private static readonly float[] Primary = BuildFan();
    private static float[] BuildFan()
    {
        var values = new float[7];
        for (int i=0;i<values.Length;i++)
            values[i]=.69f+.34f*Mathf.Sin(i/6f*2.7f+1.1f)-.035f*(i%2);
        return values;
    }

    private void Wing(int side, float y, float span, float beat, float bank, float fold, bool landing = false, float? lag = null, float perched = 0)
    {
        float reach = Mathf.Min(28,span * (1 + side * bank * .22f));
        float depth = Mathf.Abs(vertical);
        // Keep both wing tips in the shared 112 × 80 scratch even at maximum editor span.
        float dx = landing ? side * .64f : -vertical * side;
        float dy = landing ? -.79f : side*(1-depth)*.76f + beat*(.48f+.25f*depth);
        dx = Mathf.Lerp(dx,side*.64f,perched);
        dy = Mathf.Lerp(dy,-.79f,perched);
        float across = forwardX, forward = vertical;
        float roll = side*bank*depth;
        dy += roll*.25f;
        float flex = (lag ?? beat)-beat;
        Vector2 shoulder = new(across-side*vertical*2,y+side*2*across);
        Vector2 Joint(float v, float back) => shoulder + new Vector2(
            reach*v*dx - (back+2*v*v)*across,
            reach*v*(dy + .32f*flex*v*v) - back*forward*.7f - 4*Mathf.Sin(v*Mathf.Pi)*Mathf.Lerp(side<0?1:-.5f,.9f,depth));
        var elbow = Joint(.34f,2+(lag.HasValue ? beat*1.8f : 0));
        var wrist = Joint(.66f,-1+flex*2);
        int plane = depth>.85f ? 3 : side<0 ? 2 : 4;
        for (int i=0; i<7; i++)
        {
            float t = i/6f;
            float length = Primary[i];
            Feather(wrist,Joint(length,-2+t*10+fold*7+bank*t),plane-1+i%2,2);
        }
        for (int i=0; i<7; i++)
        {
            float v = .14f+i*.077f;
            Feather(Joint(v,0),Joint(v+.07f,7+2*Mathf.Sin(v*4)),plane,2);
        }
        Stroke(shoulder,elbow,plane,4);
        Stroke(elbow,wrist,plane+1,3);
        Stroke(elbow,wrist,rim ? 67 : plane+2,1);
        for (int i=0; i<5; i++)
        {
            var pt=Joint(.22f+i*.09f,2);
            D(pt.X,pt.Y,plane+1,2);
        }
        if (rare) Stroke(wrist,Joint(1,4),6,1);
        if (guides)
        {
            Stroke(shoulder,elbow,6,1);
            Stroke(elbow,wrist,6,1);
            Stroke(wrist,Joint(1,0),6,1);
            D(elbow.X,elbow.Y,6,2,2);
            D(wrist.X,wrist.Y,6,2,2);
        }
    }

    private void Breast(float y, int rx, int ry, bool duck=false)
    {
        O(0,y,rx,ry,2);
        O(forwardX,y,rx-1,ry-1,3);
        if (Mathf.Abs(vertical)>.7f)
        {
            O(0,y+vertical,rx-2,ry-2,vertical<0?2:duck&&!rare?158:4);
            L(-rx+1,y-2,0,y-ry,rim?67:5);
            L(0,y-ry,rx-1,y-2,rim?67:5);
            if(vertical<0) L(0,y-ry+1,0,y+ry-2,4);
            else L(-2,y+3,2,y+3,6);
            return;
        }
        O(rx*.45f,y+1,Mathf.Max(1,rx/2),ry-1,duck&&!rare?158:4);
        L(-rx+2,y-2,1,y-ry,rim?67:5);
        L(-3,y+ry-1,rx-2,y+ry-2,6);
        for(int i=0;i<5;i++) D(i*2-4,y+1+i%2,2);
    }

    private void Folded(float y,int rx,bool duck)
    {
        O(-2,y-1,rx-2,3,2);
        for(int j=0;j<3;j++)
        for(int i=0;i<4-j;i++)
        {
            float x=-rx+2+i*3+j, z=y-3+j*2;
            L(x,z,x+2,z+1,3+j%2,2);
            D(x,z,j==0?5:4,2);
        }
        L(-rx,y+1,-2,y+1,duck?(rare?154:155):2,2);
        D(-rx,y,6,5);
    }

    private void Tail(float y,int rx,float length,float bank,float tilt,bool barred=false,bool orange=false)
    {
        for(int j=-2;j<=2;j++)
        {
            float spread = 1-.12f*Mathf.Abs(j);
            float root = (-rx+2)*forwardX;
            float tx=-(rx+length*spread)*forwardX+j*vertical*2+bank*3;
            float ty=y-vertical*(rx*.64f+length*.75f*spread)+(j*(barred?.62f:1.25f)+tilt)*forwardX;
            float mx=(root+tx)*.5f, my=(y+ty)*.5f+(barred?1:0);
            L(root,y,mx,my,barred&&rare?(orange?161:164):2,2);
            L(mx,my,tx,ty,j==0?5:barred&&rare?(orange?160:163):j<0?4:2,2);
            D(tx,ty,rare?6:3,2);
            if(!barred) continue;
            for(int i=1;i<=4;i++)
            {
                float v=i/5f;
                D(Mathf.Lerp(mx,tx,v),Mathf.Lerp(my,ty,v),i%2==1?1:rare?162:3,1,2);
            }
        }
    }

    private void Feet(float y,float phase,bool walk,bool web,float tuck,float grip=0,float claw=2)
    {
        for(int j=-1;j<=1;j+=2)
        {
            float step=walk?Mathf.Sin(phase)*j:0;
            float x=j*2+step*3+tuck*(grip*7-(1-grip)*4);
            x=Mathf.Lerp(x,j*2,Mathf.Abs(vertical)*tuck);
            float toe=Mathf.Lerp(-1-(walk?Mathf.Max(0,j*Mathf.Cos(phase))*2:0),y+3+grip*4,tuck);
            L(j,y+2,x-2,toe-2,2,2);
            L(x-2,toe-2,x,toe,156);
            L(x,toe,x+(web?3:claw),toe,156,web?2:1);
            if(web) D(x+1,toe-1,157,2);
            if(grip>.4f) { D(x+claw,toe+1,0,1,2); D(x,toe+1,0); }
        }
    }

    private void Head(float x,float y,float chest,int rx,int cap,float bill,bool shut,
        bool hawk=false,bool duck=false,float gape=0)
    {
        if (!shut && Mathf.Abs(vertical)>.01f)
        {
            float depth=Mathf.Abs(vertical);
            x=(hawk?8:duck?11:9)*forwardX;
            float baseX=rx*.42f*forwardX;
            L(baseX,chest,x,y,3,4);
            L(baseX-1,chest,x-1,y,vertical<0?2:5,2);
            float endX=x+(bill+2)*forwardX,endY=y+1+vertical*(bill+2);
            if(vertical<0) L(x,y,endX,endY,156,duck?3:2);
            O(x,y,hawk?3:4,3,cap);
            if(vertical>=0 || depth<.92f)
            {
                L(x+forwardX,y+1,endX,endY+gape,hawk?5:157,2);
                L(x+forwardX,y,endX,endY,156,duck?3:2);
                if(hawk) D(endX,endY,0,1,2);
            }
            if(vertical>-.91f)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    if(side<0 && depth<.79f) continue;
                    float eye=x+side*2;
                    if(!hawk&&!duck) D(eye,y,150,2,2);
                    D(eye,y-1,0,2);
                    D(eye,y-1,rare?58:57);
                }
            }
            if(!hawk&&!duck) L(x,y-2,x-4*forwardX,y-4-vertical,cap,2);
            L(x-2,y-2,x+1,y-3,rare?6:hawk?4:159);
            if(vertical<-.65f) L(x-2,y+2,x+2,y+2,duck&&rare?153:3,2);
            return;
        }
        float nx=x-1, ny=(y+chest)*.5f;
        L(rx*.55f,chest,nx,ny,3,4);
        L(nx,ny,x-1,y,cap,3);
        if(!hawk&&!shut) L(nx,ny,nx+2,ny+1,6);
        O(x,y,hawk?3:4,3,cap);
        L(x-2,y-2,x+1,y-3,rare?6:hawk?4:159);
        if(!hawk&&!duck)
        {
            O(x+2,y,2,1,150);
            L(x-2,y-2,x-5,y-4,cap);
        }
        float tip=x+bill+2;
        {
            L(x+3,y,tip,y+1,156,2);
            L(x+3,y+2,tip-1,y+2+gape,hawk?5:157);
            if(hawk) D(tip,y+2,0,1,2);
        }
        if(hawk)
        {
            L(x-3,y,x-1,y+3,1,2);
            D(x-1,y+2,6,2);
            L(x,y-2,x+3,y-1,5);
        }
        D(x+1,y-1,0,3);
        if(!shut) D(x+2,y-1,rare?58:57);
        if(duck&&rare) L(x-3,y-1,x,y-2,153);
    }

    internal void Hawk(in FalcaoPose p, in FalcaoForma k)
    {
        bool dead=p.Fase==FalcaoFase.Morto, land=p.Fase==FalcaoFase.Pousado;
        bool tell=p.Fase==FalcaoFase.Guinchando, dive=p.Fase==FalcaoFase.Mergulho;
        bool climb=p.Fase==FalcaoFase.Subindo;
        float t=Mathf.Clamp(p.Progresso,0,1);
        float open=Mathf.Clamp((p.NaFase-FalcaoArt.PousoContato)/FalcaoArt.PousoAbrir,0,1);
        float fold=dive?.35f+.57f*Mathf.SmoothStep(0,.82f,t):tell?.35f*p.Aviso:0;
        float entry=Mathf.SmoothStep(0,.16f,t);
        float span=dive?Mathf.Lerp((k.Asa*2+1)*.6f,k.AsaMergulho,t):land?k.Asa*1.44f*open:
            dead?k.Asa*1.25f:(k.Asa*2+1)*FalcaoArt.Envergadura(p);
        float bank=land||dead?0:p.Inclinacao;
        float cycle=climb?p.NaFase*14:p.T*11;
        float burst=climb?1:Mathf.SmoothStep(.22f,.84f,Mathf.Sin(p.T*1.74f));
        float beat=dead||land?0:dive?-.4f*(1-entry):tell?-.4f*p.Aviso:-.84f*burst*Mathf.Cos(cycle);
        float lag=dead||land||dive||tell?beat:-.84f*burst*Mathf.Cos(cycle-.82f);
        float lift = climb ? Mathf.SmoothStep(0,FalcaoArt.PousoContato,p.NaFase) : 1;
        if (climb)
        {
            span = Mathf.Lerp(k.Asa*1.44f,span,lift);
            beat *= lift;
            lag *= lift;
        }
        span *= 1-.13f*Mathf.Abs(beat);
        float y=dead?-3:land?-7-open*2:-7-2*(1-lift);
        int rx=Mathf.Max(3,Mathf.RoundToInt(k.Corpo*lateral));
        Tail(y,rx,k.Cauda*2,bank,bank*2+beat);
        bool wings=!land||open>0;
        if(wings) Wing(-1,y,span,beat,bank,fold,land||dead,lag,1-lift);
        if(!dead) Feet(y,0,false,false,land?0:1,dive?Mathf.SmoothStep(FalcaoArt.GarrasDesde,1,t):land?1:climb?1-t:0,k.Garra);
        if(wings && Mathf.Abs(vertical)>.44f) Wing(1,y,span,beat,bank,fold,land||dead,lag,1-lift);
        Breast(y,Mathf.Max(rx,5),4+Mathf.RoundToInt(2*Mathf.Abs(vertical)));
        if(wings && Mathf.Abs(vertical)<=.44f) Wing(1,y,span,beat,bank,fold,land||dead,lag,1-lift);
        Head((rx+1)*.87f,y+(land?-2:-1)+vertical*8+bank*1.3f,y,rx,2,k.Bico+1,dead,true,false,tell?2:0);
    }

    internal void Pheasant(in FaisaoPose p,bool dead)
    {
        bool air=!dead && (p.Fase is FaisaoFase.Decolando or FaisaoFase.Voando);
        bool run=p.Fase==FaisaoFase.Correndo, walk=p.Fase==FaisaoFase.Andando||run;
        float a=p.T*5, phase=p.Passo??p.T*(run?22:9);
        float lift=p.Impulso??Mathf.Clamp(p.Altura/24,0,1);
        float bob=walk?Mathf.Round(Mathf.Abs(Mathf.Sin(phase))):0;
        float y=dead?-4:air?-7+2*(1-lift):-10+bob+(run?1+2*p.Carga:0);
        int rx=Mathf.Max(3,Mathf.RoundToInt(8*lateral));
        Tail(y,rx,18,0,dead?0:-5+Mathf.Sin(a*.6f)*(run?2:1)+p.Carga*2,true,p.FogoLaranja);
        float span=14*(.28f+.72f*lift), beat=Mathf.Sin(p.T*26);
        if(air) Wing(-1,y,span,beat,p.Bank,0);
        if(!dead) Feet(y,phase,walk,false,air?lift:0);
        if(air && Mathf.Abs(vertical)>.44f) Wing(1,y,span,beat,p.Bank,0);
        Breast(y,Mathf.Max(rx,5),4+Mathf.RoundToInt(2*Mathf.Abs(vertical)));
        if(!air) Folded(y,rx,false);
        else if(Mathf.Abs(vertical)<=.44f) Wing(1,y,span,beat,p.Bank,0);
        float hy=dead?-4:air?y-1+8*vertical:p.Fase switch
        {
            FaisaoFase.Bicando => -6+2*Mathf.Pow(Mathf.Max(0,Mathf.Sin(a)),3),
            FaisaoFase.Sentinela => y-10,
            FaisaoFase.Correndo => y-3,
            _ => y-7-bob
        };
        Head((rx+1)*.87f+(run||p.Fase==FaisaoFase.Bicando?2:0),hy,y,rx,149,3,dead);
    }

    internal void Duck(in PatoPose p,bool dead)
    {
        bool air=p.Fase==PatoFase.Voando, walk=p.Fase==PatoFase.Andando;
        bool sleep=p.Fase==PatoFase.Dormindo, swim=p.Afunda>0;
        float dive=p.Fase==PatoFase.Mergulho?p.Imersao??Mathf.PosMod(p.T*1.6f,1):0;
        float phase=p.Passo??p.T*12;
        float bob=sleep?-SonoArt.Inspira(p.T,p.Sono,p.Fase0):walk?Mathf.Abs(Mathf.Sin(phase)):
            swim?.65f*Mathf.Sin(p.T*2.4f):0;
        float surface=p.Fase==PatoFase.Nadando ? p.Retorno : 0;
        float y=dead?-5:air?-7:-8+Mathf.Round(bob+p.Afunda+14*dive*dive+13*surface);
        int rx=Mathf.Max(3,Mathf.RoundToInt(9*lateral));
        Tail(y,rx,5,0,dead?0:-2-13*Mathf.Sin(Mathf.Pi*.75f*dive));
        float beat=Mathf.Sin(p.T*17);
        if(air) Wing(-1,y,17,beat,p.Bank,0);
        if(!dead&&!sleep&&p.Afunda<5) Feet(y,phase,walk,true,air?1:0);
        if(air && Mathf.Abs(vertical)>.44f) Wing(1,y,17,beat,p.Bank,0);
        Breast(y,Mathf.Max(rx,6),5+Mathf.RoundToInt(2*Mathf.Abs(vertical)),true);
        if(!air) Folded(y,rx,true);
        else if(Mathf.Abs(vertical)<=.44f) Wing(1,y,17,beat,p.Bank,0);
        float hx=sleep?-3:(rx+1)*.87f+(air||swim?2:0)+(walk?Mathf.Sin(phase):0);
        float hy=dead?-4:air?y-1+8*vertical:sleep?y-4:p.Fase switch
        {
            PatoFase.Comendo => -6+2*Mathf.Max(0,Mathf.Sin(p.T*5)),
            PatoFase.Alerta => y-10,
            PatoFase.Repouso => y-4,
            _ => y-7+10*dive
        };
        Head(hx,hy,y,rx,rare?152:151,6,sleep||dead,false,true);
    }
}
