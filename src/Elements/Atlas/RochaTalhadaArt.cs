using Godot;
namespace SpiritOfMurin.Elements;

public abstract class RochaTalhadaArt : ElementArt
{
    internal abstract PixelForma Forma { get; }
    internal abstract Color[] Paleta { get; }

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int seed = Hv(p.Variation);
        if (p.State != ElementState.Standing)
        {
            float k = p.State == ElementState.Depleted ? 1 : Mathf.Clamp(p.FallT, 0, 1);
            for (int i = 0; i < 6; i++)
            {
                int x = Mathf.RoundToInt((i - 2.5f) * (2 + k * Forma.Largura / 7f));
                int y = (seed + i * 3) % 5 - 2, w = 3 + (i + seed) % 4;
                Fill(c,x,y-2,w,3,Paleta[1]);
                Fill(c,x+1,y-3,w-2,2,Paleta[4]);
            }
            if (k < 1) Forma.Pintar(c,Paleta,sy:1-k);
            return;
        }

        Fill(c,-Forma.Largura/2,-2,Forma.Largura,4,Shadow);
        Forma.Pintar(c,Paleta);
        void Ponto(int x,int y,Color cor)
        {
            if (Forma.Contem(x,y)) Fill(c,x,y,1,1,cor);
        }
        int raio = Forma.Largura/2;
        if (def != null && def.Look.ContainsKey("rust"))
        {
            Color rust = def.LookC("rust","#915637");
            for (int j=0;j<5;j++)
            {
                int x=(seed+j*11)%Forma.Largura-raio, y=Forma.Topo/2+(j*3)%7;
                Ponto(x,y,rust); Ponto(x+1,y,rust); Ponto(x,y+1,rust);
            }
        }
        if (def is { Veined: true })
        {
            Color veio=def.LookC("vein","#e6efe8");
            for (int x=-raio;x<=raio;x++)
            {
                int y=Forma.Topo/2+Mathf.RoundToInt(x*.19f+2*Mathf.Sin(x*.47f+seed));
                bool brilho=(x+raio)%9==0 && Mathf.Sin(p.Time*2.2f+x)>.55f;
                Ponto(x,y,brilho?Colors.White:veio);
            }
        }
        float progresso=Mathf.Clamp(p.Progress,0,1);
        if (progresso>0)
            for (int i=0;i<Mathf.CeilToInt(progresso*4);i++)
                for (int j=0;j<3+progresso*(-Forma.Topo*.72f);j++)
                {
                    int x=-raio/2+i*raio/3+(seed+i)%3+(j/3+i)%3;
                    Ponto(x,Forma.Topo+3+j,RochaArt.Crack);
                }
        if (p.Flash>0)
        {
            // A luz atinge apenas a pedra, inclusive nos desenhos vazados.
            var luz=new Color(1,1,1,.35f*p.Flash);
            for (int y=Forma.Topo;y<=1;y++)
                for (int x=-Forma.Largura;x<=Forma.Largura;x++) Ponto(x,y,luz);
        }
    }
}
