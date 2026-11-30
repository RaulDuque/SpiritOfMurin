using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>Uma letra representa um pixel. Cada trecho horizontal da mesma cor gera um retângulo.</summary>
public abstract class JazidaArt : ElementArt
{
    private readonly string[] forma;
    private readonly Color[] cores;
    private readonly int largura;
    private readonly (int X, int Y, int W, int Cor)[] trechos;
    protected JazidaArt(string[] paleta, params string[] linhas)
    {
        forma = linhas;
        cores = System.Array.ConvertAll(paleta, cor => new Color(cor));
        largura = linhas[0].Length;
        var lista = new List<(int,int,int,int)>();
        for (int y=0; y<linhas.Length; y++)
        {
            string linha = linhas[y];
            for (int x=0; x<linha.Length;)
            {
                int fim = x+1;
                while (fim<linha.Length && linha[fim]==linha[x]) fim++;
                if (linha[x]!='.') lista.Add((x,y,fim-x,linha[x]-'a'));
                x=fim;
            }
        }
        trechos = lista.ToArray();
    }

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int seed=Hv(p.Variation), altura=forma.Length;
        bool inteira=p.State==ElementState.Standing;
        float quebra=inteira ? 0 : p.State==ElementState.Depleted ? 1 : Mathf.Clamp(p.FallT,0,1);
        int raio=Mathf.Max(4,largura/2);
        Fill(c,-raio,-2,raio*2,3,Shadow);
        if (!inteira)
        {
            for (int i=0; i<3+largura/12; i++)
            {
                int total=3+largura/12;
                int x=Mathf.RoundToInt((i/(float)(total-1)-.5f)*largura*(.35f+.65f*quebra));
                int y=(seed+3*i)%4-1, w=3+(i+seed)%4;
                Fill(c,x-w/2,y-2,w,3,Outline);
                Fill(c,x-w/2+1,y-3,w-2,2,cores[3]);
            }
            if (quebra>=1) return;
        }
        Color veio=def?.LookC("vein","#"+cores[6].ToHtml(false)) ?? cores[6];
        Color ferrugem=def?.LookC("rust","#"+cores[5].ToHtml(false)) ?? cores[5];
        foreach (var (x,y,w,cor) in trechos)
        {
            int topo=Mathf.RoundToInt((y-altura)*(1-quebra));
            int baseY=Mathf.RoundToInt((y+1-altura)*(1-quebra));
            if (baseY==topo) continue;
            Color tinta=cor switch { 5=>ferrugem, 6=>veio, _=>cores[cor] };
            if (inteira && p.Flash>0) tinta=tinta.Lerp(Colors.White,.35f*Mathf.Clamp(p.Flash,0,1));
            Fill(c,x-largura/2,topo,w,baseY-topo,tinta);
            if (inteira && cor==7 && (x+y+seed)%7==0 && Mathf.Sin(p.Time*2.2f+x)>.72f)
                Fill(c,x-largura/2,topo,1,1,Colors.White);
        }
        if (!inteira || p.Progress<=0) return;
        float feito=Mathf.Clamp(p.Progress,0,1);
        for (int ramo=0; ramo<Mathf.CeilToInt(feito*4); ramo++)
            for (int j=0; j<2+feito*altura*.72f; j++)
            {
                int x=largura*(ramo+1)/5+((j/3+ramo+seed)%3)-1;
                int y=altura/5+j;
                if (x>=0 && x<largura && y<altura && forma[y][x]!='.')
                    Fill(c,x-largura/2,y-altura,1,1,RochaArt.Crack);
            }
    }
}
