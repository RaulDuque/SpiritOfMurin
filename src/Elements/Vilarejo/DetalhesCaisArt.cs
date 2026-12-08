using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public enum DetalheCais
{
    EstanteDaOficina, Lenha, ToraDeTrabalho, Varal, Jardineira, RedesDePesca, TinasDePeixe, Horta, Canicos, CasaDeCha
}

/// <summary>Objetos do pátio, dos quintais e da margem. A origem de cada desenho é o contato com o chão.</summary>
public static class DetalhesCaisArt
{
    private static readonly Color WoodGrain = new("#ba9462");
    private static readonly Color WoodCut = new("#c89962");
    private static readonly Color Cord = new("#ae9869");
    private static readonly Color Moss = new("#4e602a");
    private static readonly Color Leaf = new("#708742");
    private static readonly Color LeafLight = new("#a0a950");
    private static readonly Color Weave = new("#8b8860");

    public static void Draw(CanvasItem c, DetalheCais kind, int variant)
    {
        switch (kind)
        {
            case DetalheCais.EstanteDaOficina: ToolRack(c); break;
            case DetalheCais.Lenha: LogStack(c, variant); break;
            case DetalheCais.ToraDeTrabalho: ChoppingBlock(c); break;
            case DetalheCais.Varal: Clothesline(c, variant); break;
            case DetalheCais.Jardineira: Planter(c, variant); break;
            case DetalheCais.RedesDePesca: FishingRack(c); break;
            case DetalheCais.TinasDePeixe: FishTubs(c); break;
            case DetalheCais.Horta: HerbBeds(c, variant); break;
            case DetalheCais.Canicos: ReedClump(c, variant); break;
            case DetalheCais.CasaDeCha: TeaHouse(c); break;
        }
    }

    private static void ToolRack(CanvasItem c)
    {
        R(c, -26, -1, 54, 5, SombraForte);
        Post(c, -24, 30);
        Post(c, 22, 30);
        foreach (int y in new[] { -22, -9 })
        {
            R(c, -22, y, 46, 4, Contorno);
            R(c, -21, y + 1, 44, 2, MadeiraEscura);
            R(c, -21, y + 1, 44, 1, WoodGrain);
        }

        for (int i = 0; i < 4; i++)
        {
            float x = -15 + i * 10;
            float tip = -43 + i % 2 * 2;
            R(c, x - 1, -28, 3, 28, Contorno);
            R(c, x, -27, 1, 26, WoodGrain);
            Polygon(c, Contorno, new(x, tip), new(x + 4, tip + 9),
                new(x + 2, -27), new(x - 2, -27), new(x - 4, tip + 9));
            Polygon(c, FerroClaro, new(x, tip + 2), new(x + 3, tip + 9),
                new(x, -28), new(x - 3, tip + 9));
            Polygon(c, Ferro, new(x, tip + 2), new(x + 3, tip + 9), new(x, -28));
            c.DrawLine(new(x, tip + 3), new(x, -29), FerroClaro.Lightened(0.45f), 1);
        }
    }

    private static void LogStack(CanvasItem c, int variant)
    {
        R(c, -25, -1, 51, 7, SombraForte);
        if (variant == 1)
        {
            DrawPlank(c, new(-22, 1), new(18, -5), 5, Madeira);
            DrawPlank(c, new(-16, -3), new(21, 2), 5, Tabua);
            DrawPlank(c, new(-20, 4), new(14, 0), 4, MadeiraEscura);
            DrawPlank(c, new(-8, -5), new(19, -8), 4, WoodCut);
            return;
        }

        if (variant >= 2)
        {
            DrawPlank(c, new(-12, 0), new(-7, -16), 5, MadeiraEscura);
            DrawPlank(c, new(-5, 0), new(3, -19), 6, Madeira);
            DrawPlank(c, new(2, 0), new(9, -16), 5, Tabua);
            DrawPlank(c, new(-13, 1), new(9, -5), 4, WoodCut);
            return;
        }

        for (int row = 0; row < 3; row++)
        for (int i = 0; i < 4 - row; i++)
        {
            var face = new Vector2(-14 + row * 4 + i * 9, -4 - row * 6);
            var end = face + new Vector2(13 + (i * 3 + row) % 5, -7);
            DrawPlank(c, face, end, 8, MadeiraEscura);
            c.DrawCircle(face, 4.3f, Contorno);
            c.DrawCircle(face, 3.3f, WoodCut);
            c.DrawArc(face + new Vector2(-0.2f, 0.4f), 2.1f, 0, Mathf.Tau, 12, TabuaEscura, 1);
            c.DrawCircle(face, 0.8f, TabuaEscura);
        }
    }

    private static void DrawPlank(CanvasItem c, Vector2 from, Vector2 to, float width, Color fill)
    {
        var axis = (to - from).Normalized();
        var half = new Vector2(-axis.Y, axis.X) * (width * 0.5f);
        var depth = new Vector2(0, 2);
        var a = from - half; var b = to - half;
        var d = from + half; var e = to + half;
        c.DrawPolyline(new[] { a, b, e, d, a }, Contorno, 2);
        Polygon(c, MadeiraEscura, d, e, e + depth, d + depth);
        Polygon(c, fill, a, b, e, d);
        c.DrawLine(from - half * 0.45f + axis * 2, to - half * 0.35f - axis, WoodGrain, 1);
    }

    private static void ChoppingBlock(CanvasItem c)
    {
        R(c, -9, 0, 25, 3, SombraForte);
        R(c, -8, -10, 17, 10, MadeiraEscura);
        R(c, -7, -13, 15, 6, WoodCut);
        R(c, -4, -12, 9, 1, TabuaEscura);
        R(c, -6, -8, 1, 7, Madeira);
        R(c, 2, -7, 1, 6, Madeira);
        c.DrawLine(new Vector2(-2, -11), new Vector2(5, -25), WoodGrain, 2);
        Polygon(c, Ferro, new(4, -24), new(12, -22), new(10, -16), new(2, -19));
        c.DrawLine(new Vector2(12, -22), new Vector2(10, -17), FerroClaro.Lightened(0.22f), 1);
    }

    private static void Clothesline(CanvasItem c, int variant)
    {
        Color[] fabric = variant % 2 == 0
            ? [new("#c7a977"), new("#889a86"), new("#b17159")]
            : [new("#d1bd96"), new("#68848e"), new("#906e73")];
        R(c, -27, 0, 58, 3, Sombra);
        Post(c, -26, 27);
        Post(c, 25, 27);
        c.DrawPolyline([new(-24, -23), new(-6, -20), new(8, -20), new(26, -23)], Cord, 1);
        for (int i = 0; i < fabric.Length; i++)
        {
            int x = -20 + i * 14;
            int y = -21 + (i == 1 ? 1 : 0);
            int h = 10 + (i + variant) % 3 * 3;
            Color cloth = fabric[i];
            Polygon(c, cloth.Darkened(0.42f), new(x - 1, y), new(x + 11, y), new(x + 12, y + h), new(x, y + h + 2));
            Polygon(c, cloth, new(x, y + 1), new(x + 10, y + 1), new(x + 10, y + h - 1), new(x + 1, y + h));
            R(c, x + 2, y + 2, 2, h - 3, cloth.Lightened(0.21f));
            R(c, x + 3, y - 1, 2, 3, WoodGrain);
            R(c, x + 8, y - 1, 2, 3, WoodGrain);
        }
    }

    private static void Planter(CanvasItem c, int variant)
    {
        R(c, -13, -1, 30, 5, Sombra);
        R(c, -12, -8, 24, 10, Contorno);
        R(c, -11, -6, 22, 6, Madeira);
        R(c, -10, -1, 20, 1, MadeiraEscura);
        R(c, -11, -8, 22, 1, WoodGrain);
        R(c, -9, -7, 18, 2, Terra2);
        for (int i = 0; i < 6; i++)
        {
            int x = -10 + i * 4;
            int y = -6 - (i * 7 + variant * 2) % 7;
            Sprout(c, x, y, (i + variant) % 2 == 0);
            if (i % 2 == 0) R(c, x, y - 3, 2, 2, variant % 2 == 0 ? new Color("#d8b47c") : new Color("#c87f76"));
        }
    }

    private static void FishingRack(CanvasItem c)
    {
        R(c, -25, 0, 52, 4, Sombra);
        Post(c, -24, 31);
        Post(c, 22, 27);
        var first = new Vector2(-22, -27);
        var middle = new Vector2(0, -22);
        var last = new Vector2(23, -23);
        c.DrawPolyline([first, middle, last], Cord, 2);
        for (int i = 0; i < 12; i++)
        {
            float t = i / 11f;
            var upper = t < 0.5f ? first.Lerp(middle, t * 2f) : middle.Lerp(last, (t - 0.5f) * 2f);
            var lower = new Vector2(-20f + t * 40f, -9f + Mathf.Sin(t * Mathf.Pi) * 8f);
            c.DrawLine(upper, lower, Weave, 1);
            if (i == 11) continue;
            c.DrawLine(upper, lower + new Vector2(3.5f, -1f), Cord, 1);
        }
        for (int j = 1; j <= 3; j++)
        {
            float offset = j * 5;
            c.DrawPolyline([first + new Vector2(1, offset), middle + new Vector2(0, offset + j), last + new Vector2(-1, offset)], Weave, 1);
        }
        c.DrawArc(new Vector2(16, -1), 4.5f, 0, Mathf.Tau, 16, Cord, 1);
    }

    private static void FishTubs(CanvasItem c)
    {
        R(c, -20, -1, 43, 4, Sombra);
        BarrilArt.Barril(c, 7, -18, open: true);
        R(c, -18, -13, 26, 13, Contorno);
        R(c, -17, -12, 24, 10, Madeira);
        R(c, -15, -12, 20, 5, RiverDeep);
        for (int i = 0; i < 4; i++)
            R(c, -14 + i * 5, -11 + i % 2, 4, 1, i % 2 == 0 ? Ripple : Parede);
        R(c, -14, -5, 19, 1, WoodGrain);
        R(c, -14, -3, 19, 1, MadeiraEscura);
    }

    private static void HerbBeds(CanvasItem c, int variant)
    {
        if (variant > 0)
        {
            IrrigatedBeds(c);
            return;
        }

        for (int i = 0; i < 3; i++)
        {
            int x = -29 + 20 * i;
            R(c, x, -40, 15, 40, Contorno);
            R(c, x + 1, -39, 13, 37, Terra2);
            R(c, x + 2, -38, 11, 1, WoodGrain);
            R(c, x + 1, -4, 13, 2, Madeira);
            for (int row = 0; row < 4; row++)
            {
                int y = -32 + row * 8;
                R(c, x + 2, y, 11, 2, Terra);
                Sprout(c, x + 5, y, row % 2 == 0);
                if ((row + i) % 3 == 0) R(c, x + 8, y - 1, 2, 2, new("#a26d43"));
            }
        }
    }

    private static void IrrigatedBeds(CanvasItem c)
    {
        var earth = new Color("#96744c");
        var clay = new Color("#5d4632");
        var seedling = new Color("#9fad53");
        var brass = new Color("#d2a966");
        Polygon(c, earth.Darkened(0.30f), new(-49, -7), new(-47, -56), new(-39, -64),
            new(39, -64), new(48, -57), new(50, -5), new(39, 4), new(-42, 3));
        Polygon(c, earth, new(-47, -8), new(-45, -56), new(-38, -62),
            new(38, -62), new(46, -56), new(48, -6), new(38, 1), new(-41, 1));

        R(c, -45, -62, 90, 6, clay);
        R(c, -44, -61, 88, 3, RiverEdge.Darkened(0.18f));
        R(c, -40, -61, 29, 1, Ripple);
        R(c, 9, -59, 27, 1, Ripple);
        foreach (int gap in new[] { -18, 15 })
        {
            R(c, gap, -56, 6, 40, clay);
            R(c, gap + 1, -56, 3, 39, RiverEdge.Darkened(0.18f));
            R(c, gap + 2, -52, 1, 14, Ripple);
            R(c, gap + 1, -32, 4, 5, TabuaEscura);
            R(c, gap + 1, -32, 4, 1, WoodGrain);
        }

        for (int bed = 0; bed < 3; bed++)
        {
            int x = -44 + bed * 33;
            R(c, x + 1, -54, 24, 49, Sombra);
            R(c, x, -56, 22, 52, MadeiraEscura);
            R(c, x + 1, -55, 20, 48, clay);
            R(c, x + 1, -55, 1, 47, WoodGrain);
            R(c, x + 1, -8, 20, 3, Madeira);
            R(c, x + 1, -8, 20, 1, WoodGrain);
            for (int row = 0; row < 5; row++)
            {
                int y = -48 + row * 9;
                R(c, x + 3, y + 2, 16, 2, earth.Darkened(0.22f));
                for (int plant = 0; plant < 2; plant++)
                {
                    int stem = x + 5 + 10 * plant + (row % 2);
                    if (bed == 0)
                    {
                        R(c, stem - 2, y - 1, 7, 4, Moss);
                        R(c, stem - 1, y - 2, 5, 4, Leaf);
                        R(c, stem, y - 2, 3, 2, seedling);
                        R(c, stem + 1, y - 1, 1, 1, seedling.Lightened(0.19f));
                    }
                    else if (bed == 1)
                    {
                        R(c, stem, y - 7, 1, 9, WoodGrain);
                        c.DrawLine(new(stem - 3, y + 1), new(stem + 1, y - 5), Moss, 2);
                        R(c, stem - 2, y - 4, 4, 2, Leaf);
                        R(c, stem + 1, y - 3, 2, 2, new("#b86a43"));
                    }
                    else
                    {
                        R(c, stem, y - 2, 3, 5, new("#ac7a4c"));
                        R(c, stem - 1, y - 4, 5, 2, Moss);
                        R(c, stem + 1, y - 6, 2, 3, Leaf);
                    }
                }
            }

            R(c, x + 8, -7, 2, 9, MadeiraEscura);
            R(c, x + 5, -10, 8, 6, Contorno);
            R(c, x + 6, -9, 6, 3, brass);
            R(c, x + 8, -8, 2, 1, Madeira);
        }
    }

    private static void TeaHouse(CanvasItem c)
    {
        var straw = new Color("#bf9e59");
        var strawDark = new Color("#76603d");
        var cream = new Color("#cfb88e");
        var curtain = new Color("#3c596e");
        var porcelain = new Color("#c9d0bc");

        Polygon(c, SombraForte, new(-53, -15), new(43, -15), new(57, 2), new(-46, 4));
        R(c, -48, -19, 96, 15, Contorno);
        R(c, -47, -18, 94, 11, Madeira);
        for (int x = -44; x < 46; x += 6)
            R(c, x, -16, 1, 9, MadeiraEscura);
        R(c, -27, -9, 54, 7, Pedra);
        R(c, -24, -5, 48, 3, cream);

        R(c, -42, -48, 84, 31, Contorno);
        R(c, -40, -46, 80, 28, MadeiraEscura);
        R(c, -37, -43, 74, 23, Madeira);
        R(c, -34, -41, 68, 16, cream.Darkened(0.37f));
        R(c, -33, -39, 15, 12, cream);
        R(c, 18, -39, 15, 12, cream);
        foreach (int x in new[] { -43, -17, 14, 38 })
        {
            R(c, x, -46, 5, 28, Contorno);
            R(c, x + 1, -44, 2, 25, WoodGrain);
        }
        for (int lead = -30; lead <= 29; lead += 5)
            if (lead < -16 || lead > 17) R(c, lead, -39, 1, 13, MadeiraEscura);
        R(c, -14, -41, 28, 22, Contorno);
        R(c, -13, -35, 13, 7, curtain);
        R(c, 1, -35, 12, 7, curtain.Lightened(0.12f));
        R(c, -10, -34, 7, 2, porcelain);
        R(c, 4, -34, 5, 2, porcelain);
        R(c, -25, -24, 51, 3, Tabua);
        for (int x = -21; x <= 23; x += 14)
        {
            R(c, x, -27, 4, 4, Contorno);
            R(c, x, -27, 4, 2, porcelain);
        }

        Polygon(c, Contorno, new(-37, -72), new(35, -72), new(48, -60),
            new(55, -42), new(45, -39), new(-46, -39), new(-55, -42), new(-50, -58));
        Polygon(c, strawDark, new(-37, -70), new(34, -70), new(47, -57),
            new(53, -43), new(-53, -43), new(-47, -57));
        for (int course = 0; course < 4; course++)
        {
            int y = -67 + 7 * course;
            int inset = 40 + course * 3;
            for (int x = -inset; x < inset; x += 3)
            {
                int sweep = (Mathf.Abs(x) + course * 3) % 5;
                R(c, x, y + sweep / 3, 2, 5 + sweep % 2, straw.Darkened(sweep * 0.07f));
                if (sweep == 0) R(c, x + 1, y + 2, 1, 4, cream.Darkened(0.13f));
            }
        }
        R(c, -36, -72, 70, 4, MadeiraEscura);
        R(c, -34, -72, 66, 1, WoodGrain);
        foreach (int x in new[] { -41, 38 })
        {
            R(c, x, -35, 1, 4, Tabua);
            R(c, x - 2, -31, 5, 7, Contorno);
            R(c, x - 1, -30, 3, 5, Lanterna);
            R(c, x, -30, 1, 4, LanternaClara);
        }

        TeaTable(c, -44, -3);
        TeaTable(c, 44, -2);
    }

    private static void TeaTable(CanvasItem c, int x, int y)
    {
        c.DrawCircle(new Vector2(x + 2, y), 12, Sombra);
        R(c, x - 5, y - 7, 3, 8, MadeiraEscura);
        R(c, x + 4, y - 7, 3, 8, MadeiraEscura);
        c.DrawCircle(new Vector2(x, y - 9), 10, Contorno);
        c.DrawCircle(new Vector2(x, y - 10), 8, Tabua);
        R(c, x - 6, y - 11, 12, 1, WoodGrain);
        R(c, x - 1, y - 16, 6, 5, RiverEdge);
        R(c, x, y - 17, 4, 2, Ripple);
        R(c, x - 5, y - 11, 4, 2, Parede);
    }

    private static void ReedClump(CanvasItem c, int variant)
    {
        R(c, -10, 0, 22, 3, Sombra);
        for (int i = 0; i < 8; i++)
        {
            int x = (i * 7 % 21) - 10;
            int height = 6 + (i * 5 + variant) % 14;
            int lean = i < 4 ? -3 : 4;
            c.DrawLine(new(x, 0), new(x + lean, -height), Moss, 2);
            if (height > 13) R(c, x + lean - 1, -height, 2, 4, Tabua);
            c.DrawLine(new(x, -2), new(x - lean, -height / 2), Leaf, 1);
            R(c, x + lean, -height + 4, 1, 4, LeafLight);
        }
    }

    private static void Post(CanvasItem c, int x, int height)
    {
        R(c, x - 1, -height, 5, height + 1, Contorno);
        R(c, x, -height + 1, 3, height - 1, Madeira);
        R(c, x, -height + 2, 1, height - 4, WoodGrain);
    }

    private static void Sprout(CanvasItem c, int x, int y, bool grown)
    {
        R(c, x + 1, y - 3, 1, 4, Moss);
        R(c, x - 1, y - 2, 3, 2, Leaf);
        R(c, x + 2, y - 4, 3, 2, Leaf);
        if (grown) R(c, x + 2, y - 4, 2, 1, LeafLight);
    }
}