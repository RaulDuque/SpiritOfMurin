using System;
using Godot;

namespace SpiritOfMurin.Elements;

// One scratch surface per drawing thread. Only the occupied region is scanned.
// Store palette indices so adjacent pixels can share one canvas command.
internal sealed class FaunaPixel
{
    private const int W = 112, H = 80, X = 56, Y = 68;
    [ThreadStatic] private static FaunaPixel? _scratch;
    private readonly byte[] _ink = new byte[W * H];
    // Rows 0–6: doe, fawn, stag, crystal stag, crystal doe, forest boar, iron boar.
    // Local tones 0–6: hoof, deep shade, shade, coat, light, belly, glint.
    // Absolute indices from 49: outline, antlers and facets (50–56), eyes
    // and snout (57–61), iron layers (62–65), amber, rim and grass.
    private static readonly Color[] Palette =
    {
        new("#211813"), new("#4c3026"), new("#88452a"), new("#b96838"), new("#d99753"), new("#f8d69a"), new("#fff1ce"),
        new("#281917"), new("#663420"), new("#a95b31"), new("#dd8549"), new("#f6b570"), new("#fce0a1"), new("#fff3cc"),
        new("#20171b"), new("#492c26"), new("#713e27"), new("#9e5934"), new("#d08a4b"), new("#eec282"), new("#fff1cb"),
        new("#161c29"), new("#2e384b"), new("#465771"), new("#607c90"), new("#84abae"), new("#bfe9ee"), new("#eaffef"),
        new("#242037"), new("#41394a"), new("#625266"), new("#896d78"), new("#b6a4a3"), new("#bfe9ee"), new("#eaffef"),
        new("#201815"), new("#362327"), new("#54372b"), new("#795139"), new("#9e7049"), new("#d1a677"), new("#f2dfba"),
        new("#100f16"), new("#231c22"), new("#372d2b"), new("#51413b"), new("#796253"), new("#ab8971"), new("#f4ead3"),
        new("#171316"), new("#67969e"), new("#916443"), new("#e4c596"), new("#dcfff9"),
        new("#f2ffff"), new("#6da6ba"), new("#cdfdfa"), new("#ffd18a"), new("#acfff4"),
        new("#ad7661"), new("#ff653b"), new("#ffd375"), new("#21222c"), new("#434450"),
        new("#777f87"), new("#c6cbd1"), new("#ffca83"), new("#abc3c9"), new("#7a9a4a"),
        // 11C · field, lunar, red, silver. Eight tones per coat.
        new("#302329"), new("#563834"), new("#875541"), new("#b37c55"), new("#d39e6e"), new("#f5dab1"), new("#fff2d0"), new("#dd957f"),
        new("#192538"), new("#364960"), new("#607593"), new("#91abc3"), new("#c9d2dc"), new("#eef3f8"), new("#ffffff"), new("#c5a7de"),
        new("#221724"), new("#4c2325"), new("#883624"), new("#bd4f25"), new("#e67432"), new("#f4ab56"), new("#ffe7bc"), new("#49222b"),
        new("#171725"), new("#303043"), new("#525269"), new("#78798a"), new("#a6a7b0"), new("#dcd7d2"), new("#fffff8"), new("#2c2637"),
        // 11D · Vento, Nuvem, Campina, Fogo, Pato, Jade, detalhes.
        new("#201820"), new("#382936"), new("#533b39"), new("#845436"), new("#b27c48"), new("#deb776"), new("#f2dfb2"), new("#fff5d8"),
        new("#201a32"), new("#354866"), new("#587798"), new("#809fc0"), new("#a4c8dd"), new("#c5e4f6"), new("#e6f8ff"), new("#ffffff"),
        new("#211625"), new("#462837"), new("#69332b"), new("#974c2b"), new("#c77138"), new("#e3a650"), new("#f1d184"), new("#fff2d9"),
        new("#301528"), new("#531932"), new("#80253d"), new("#af3740"), new("#d8642a"), new("#f18b37"), new("#f5c768"), new("#fff3ba"),
        new("#191a23"), new("#393337"), new("#58483d"), new("#856551"), new("#948a77"), new("#b5af96"), new("#ddd6b8"), new("#fff3d9"),
        new("#10252e"), new("#183d47"), new("#255956"), new("#337668"), new("#5ba88b"), new("#82c9a8"), new("#b5e6ce"), new("#efffe4"),
        new("#2f5a44"), new("#c74235"), new("#285944"), new("#2f9a82"), new("#8ae6cc"), new("#5fe0c4"), new("#3a5a9a"), new("#e7ac43"),
        new("#ae6630"), new("#87422b"), new("#519076"), new("#d8642a"), new("#9a3a1e"), new("#f0c890"), new("#b03a5a"), new("#7a2e48"),
    };
    private int _base, _side, _left, _right, _top, _bottom;
    private float _scale;
    internal static FaunaPixel Begin(int role, float scale, int side)
    {
        var p = _scratch ??= new FaunaPixel();
        Array.Clear(p._ink);
        p._scale = scale; p._side = side < 0 ? -1 : 1; p._base = role * 7;
        p._left = p._top = W; p._right = p._bottom = 0;
        return p;
    }

    internal static FaunaPixel Small(bool fox, bool rare, int side)
    {
        var p = Begin(0, 1, side);
        p._base = 69 + (fox ? 16 : 0) + (rare ? 8 : 0);
        return p;
    }

    internal static FaunaPixel Bird(int species, bool rare, int side)
    {
        var p = Begin(0, 1, side);
        p._base = 101 + 16 * species + (rare ? 8 : 0);
        return p;
    }

    internal void Oval(float x, float y, int rx, int ry, int tone)
    {
        for (int j = -ry; j <= ry; j++)
        {
            float u = j / (ry + .28f);
            int half = Mathf.RoundToInt(rx * Mathf.Sqrt(1 - u * u));
            Row(S(x) - half, S(y) + j, half * 2 + 1, tone);
        }
    }

    private int S(float n) => Mathf.RoundToInt(n * _scale);
    private void Row(int x, int y, int width, int color)
    {
        y += Y; x += X;
        int end = Math.Min(W - 2, x + width);
        x = Math.Max(2, x);
        if (y < 2 || y >= H - 2 || end <= x) return;
        _left = Math.Min(_left,x); _right = Math.Max(_right,end);
        _top = Math.Min(_top,y); _bottom = Math.Max(_bottom,y);
        _ink.AsSpan(y * W + x, end - x).Fill((byte)(1 + (color < 7 || (color == 7 && _base >= 69) ? _base + color : color)));
    }

    internal void Dot(float x,float y,int color,float w=1,float h=1)
    {
        int n = Math.Max(1,S(h));
        for(int i=0;i<n;i++) Row(S(x),S(y)+i,Math.Max(1,S(w)),color);
    }

    internal void Line(float x,float y,float a,float b,int color,float width=1)
    {
        int u=S(x), v=S(y), dx=S(a)-u, dy=S(b)-v, size=Math.Max(1,S(width));
        int n=Math.Max(1,Math.Max(Math.Abs(dx),Math.Abs(dy)));
        for(int i=0;i<=n;i++)
        {
            float t=(float)i/n;
            int px=u+Mathf.RoundToInt(dx*t), py=v+Mathf.RoundToInt(dy*t);
            for(int j=0;j<size;j++) Row(px,py+j,size,color);
        }
    }

    internal void Poly(int color, ReadOnlySpan<float> points)
    {
        Span<int> v=stackalloc int[24];
        Span<int> xs=stackalloc int[12];
        int low=H, high=-H;
        for(int i=0;i<points.Length;i+=2)
        {
            v[i]=S(points[i]); int y=v[i+1]=S(points[i+1]);
            low=Math.Min(low,y); high=Math.Max(high,y);
        }
        for(int y=low;y<high;y++)
        {
            int count=0;
            for(int i=0,j=points.Length-2;i<points.Length;j=i,i+=2)
            {
                if((v[j+1]<=y)==(v[i+1]<=y)) continue;
                int x=v[j]+Mathf.RoundToInt((v[i]-v[j])*(float)(y-v[j+1])/(v[i+1]-v[j+1]));
                int k=count++;
                while(k>0 && xs[k-1]>x){xs[k]=xs[k-1];k--;}
                xs[k]=x;
            }
            for(int i=1;i<count;i+=2) Row(xs[i-1],y,xs[i]-xs[i-1]+1,color);
        }
    }

    private int Ink(int i) => _ink[i]!=0 ? _ink[i]-1 :
        (_ink[i-1]|_ink[i+1]|_ink[i-W]|_ink[i+W]|_ink[i-W-1]|_ink[i-W+1]|_ink[i+W-1]|_ink[i+W+1])!=0 ? 49 : -1;

    internal Rect2 Bounds => new(_side<0 ? X-_right-1 : _left-X-1,_top-Y-1,_right-_left+2,_bottom-_top+3);
    internal void Paint(CanvasItem canvas,float flash,float dx=0,float dy=0,int lip=H)
    {
        float white=Mathf.Clamp(flash*3,0,.85f);
        for(int y=_top-1;y<=_bottom+1 && y-Y+dy<=lip;y++)
        {
            int start=_left-1, last=-1;
            for(int x=start;x<=_right+1;x++)
            {
                int k=x>_right ? -1 : Ink(y*W+x);
                if(k==last) continue;
                if(last>=0)
                {
                    Color color=Palette[last];
                    if(white>0 && last!=49) color=color.Lerp(Colors.White,white);
                    canvas.DrawRect(new Rect2(dx+(_side<0?X-x:start-X),dy+y-Y,x-start,1),color);
                }
                start=x; last=k;
            }
        }
    }

    // Only the coat layers are shared. Each species places its own joints.
    internal void Coat(float h,float f,float back,float front,float belly,float chest,bool boar,bool rim)
    {
        Poly(2,[h-3,back+2,h,back-1,0,back,f,front-1,f+4,front+3,f+3,chest-1,f,chest,0,belly+1,h+2,belly+2,h-2,belly+1]);
        Poly(3,[h-3,back+2,h,back-1,0,back,f,front-1,f+2,front+3,f-2,chest-2,0,belly,h+1,belly,h-2,belly+1]);
        Poly(4,[h-2,back+1,h,back-1,0,back,f,front-1,1,back+2,h+1,back+3]);
        Line(h,back-1,h+3,back,5);
        Line(h+1,belly,0,belly,boar?2:5);
        Line(0,belly,f,chest-1,boar?1:5);
        if(rim) Line(h+3,back,0,back,67);
    }

    internal void Shoulder(float f,float front,float chest)
    {
        Poly(3,[f-3,front+2,f,front,f+3,front+2,f+1,chest-1,f-2,chest-3]);
        Line(f-2,front+2,f-3,chest-4,2);
        Line(f-1,front+1,f+1,front+2,4);
    }
}
