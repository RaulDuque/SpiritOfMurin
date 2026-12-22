using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

// Composição local às âncoras do Cais, inclusive nas versões reposicionadas.
internal static class CaisGarden
{
    private static readonly Color Moss = new("#75934e"), Jade = new("#559575"),
        Clay = new("#ad6347"), Rim = new("#e7ad6d"), Shade = new("#473337"),
        Pale = new("#c4bc9c"), Violet = new("#be94c1"), Leaf = new("#a7b96b");
    private static readonly string[] Plum =
    {
        "............aaaab.............",
        ".........aaccccccba....aa.....",
        "....aaa.acccffccccba.aaccba...",
        "..aaccbaacccccbbbba.accccbb...",
        ".aacccccbbbbaaaaw..accffccba..",
        "acffccccaa..w..wr...abbbcbaa..",
        ".acccbbba..rwawwr..rw...aa....",
        "..abbba.ww..rwwr.rww..aaa.....",
        ".....rw..ww.wwr.www.aacccba...",
        "......rwwwwwwrrwwr.accfffccba.",
        "..aaaa..rrwwwrwr..acccccbbbaa.",
        ".accccb....rwwr.rrwwabbba.....",
        "accffccba..rwwwwwwr...........",
        ".acccccbbawwrrr...............",
        "..abbbawwwwwr.................",
        ".......rrwwwr.................",
        ".........rwwwr................",
        ".........rrwwwr...............",
        "..........rrwwr...............",
        "..........rwwwr...............",
        ".........rrwwrr...............",
        ".......rrwwrwwrrr.............",
        ".....rrrwr....rrwwr...........",
    };
    private static readonly Color[] Blossom = { new("#623d48"),new("#ac5664"),new("#eb9090"),new("#ffe4bc"),new("#473337"),new("#895742") };
    private static readonly Color[] Spring = { new("#375940"),new("#628047"),new("#92a353"),new("#f7d593"),new("#473337"),new("#895742") };

    private static void Tree(CanvasItem c, float x, float y, bool pink)
    {
        var ramp = pink ? Blossom : Spring;
        for (int i=0; i<Plum.Length; i++)
        {
            string row = Plum[i];
            for (int j=0; j<row.Length;)
            {
                int end = j+1;
                while (end<row.Length && row[end]==row[j]) end++;
                int pigment = "abcfrw".IndexOf(row[j]);
                if (pigment>=0) c.DrawRect(new Rect2(x+j-13,y+i-22,end-j,1),ramp[pigment]);
                j=end;
            }
        }
    }

    private static void Pot(CanvasItem c, float x, float y, bool violet)
    {
        c.DrawRect(new Rect2(x-4,y-5,9,6),Shade);
        c.DrawRect(new Rect2(x-3,y-5,6,5),Clay);
        c.DrawRect(new Rect2(x-5,y-6,10,2),Rim);
        c.DrawRect(new Rect2(x-2,y-4,1,3),Rim);
        ValeFlora.Sprig(c,x,y-5,9,Colors.White);
        c.DrawRect(new Rect2(x+2,y-10,3,2),violet ? Violet : Pale);
    }

    internal static void Facade(VillagePiece c)
    {
        float x=c.Art.X, y=c.Art.Y;
        switch (c.Kind)
        {
            case VillagePiece.PieceKind.House when c.Size.X >= 44:
                float edge=x+c.Size.X-7, bottom=y+c.Size.Y;
                for(int i=0;i<7;i++)
                {
                    c.DrawRect(new Rect2(edge+i%3,bottom-3*i,1,4),Jade);
                    c.DrawRect(new Rect2(edge+(i%2==0?-2:2),bottom-3*i,3,2),i%2==0?Moss:Leaf);
                }
                ValeFlora.Sprig(c,edge-3,bottom,8,Colors.White);
                // Legacy yards may have no district planters. Keep the garden inside the facade.
                if (c.Size.X >= 72 && c.Facing != 2)
                {
                    bool pink = ((int)c.Position.X / 17 & 1) == 0;
                    Tree(c,x+16,bottom-4,pink);
                    ValeFlora.Sprig(c,x+22,bottom,3,Colors.White);
                    ValeFlora.Sprig(c,x+15,bottom,9,Colors.White);
                }
                if (c.Facing!=2) Pot(c,x+7,bottom,c.Tiled);
                break;
            case VillagePiece.PieceKind.Well:
                ValeFlora.Sprig(c,x-16,y+7,1,Colors.White);
                ValeFlora.Sprig(c,x+14,y+8,8,Colors.White);
                break;
            case VillagePiece.PieceKind.Stall: Pot(c,x+3,y+23,c.FishStall); break;
            case VillagePiece.PieceKind.Workshop:
                for(int i=0;i<9;i++) c.DrawRect(new Rect2(x+6+i*3,y+59+i%3,2,1),i%2==0?Shade:Pale);
                ValeFlora.Sprig(c,x+73,y+60,7,Colors.White);
                break;
            case VillagePiece.PieceKind.FenceH:
                for(int i=10;i<c.Size.X-8;i+=31) ValeFlora.Sprig(c,x+i,y,6,Colors.White);
                break;
        }
    }

    internal static void District(VillageDistrictProp c)
    {
        switch(c.Kind)
        {
            case DetalheCais.Jardineira:
                if (c.Variant != 1) Tree(c,0,-4,c.Variant==0);
                ValeFlora.Sprig(c,-6,-3,9,Colors.White);
                ValeFlora.Sprig(c,5,-3,c.Variant==1?3:2,Colors.White);
                break;
            case DetalheCais.Horta:
                for(int i=-2;i<=2;i++)
                    ValeFlora.Sprig(c,i*9,-3-(i&1)*3,c.Variant==1?6:0,c.Variant==1?Colors.White:Leaf);
                break;
            case DetalheCais.Lenha: ValeFlora.Sprig(c,-8,0,7,Colors.White); break;
            case DetalheCais.Canicos:
                ValeFlora.Sprig(c,-4,0,4,Colors.White);
                ValeFlora.Sprig(c,5,0,1,Colors.White);
                break;
            case DetalheCais.CasaDeCha: Pot(c,-31,0,true); break;
        }
    }

    internal static void Shrine(CanvasItem c)
    {
        for(int i=0;i<6;i++)
        {
            float x = (i%2==0?-1:1)*(10+i);
            c.DrawRect(new Rect2(x,-2+i%3,5,3),Shade);
            c.DrawRect(new Rect2(x,-2+i%3,4,1),Pale);
        }
        ValeFlora.Sprig(c,-12,-2,8,Colors.White);
        ValeFlora.Sprig(c,14,-2,3,Colors.White);
    }
}
