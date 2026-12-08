using Godot;
using SpiritOfMurin.Plains;
using static SpiritOfMurin.Elements.VilarejoArt;
using static SpiritOfMurin.Elements.VilarejoPessoasArt;

namespace SpiritOfMurin.Elements;

public static class EspacoPublicoArt
{
    public static void WorkshopYard(CanvasItem c, Rect2 area)
    {
        var center = area.GetCenter();
        var radius = area.Size * 0.5f;
        for (int y = 0; y < area.Size.Y - 3; y += 3)
        for (int x = 0; x < area.Size.X - 3; x += 3)
        {
            var p = area.Position + new Vector2(x, y);
            var offset = (p - center) / radius;
            uint grain = PlainsGenerator.Hash(53, x, y, 97);
            float boundary = 0.89f + (grain % 18) * 0.012f;
            if (offset.LengthSquared() > boundary) continue;
            Color soil = new Color("#8e784b", 0.66f);
            R(c, p.X, p.Y, 3, 3, soil.Darkened((grain % 6) * 0.032f));
            if (grain % 47 == 0)
            {
                R(c, p.X, p.Y, 3, 2, TabuaEscura);
                R(c, p.X, p.Y, 2, 1, Tabua);
            }
        }
    }

    public static void Terrace(CanvasItem c, Rect2 r)
    {
        float x = r.Position.X, top = r.Position.Y, y = r.End.Y, w = r.Size.X;

        // Sombra e mureta de contenção de pedra
        R(c, x + 3, y, w + 4, 11, SombraForte);
        R(c, x - 1, top - 1, w + 2, r.Size.Y + 2, Contorno);
        R(c, x, top, w, r.Size.Y, MadeiraEscura);
        R(c, x + 4, top + 4, w - 8, r.Size.Y - 10, new("#8b7f5a"));

        // Lajes do terraço com variação de tom
        for (int j = 0; j < 12; j++)
        for (int i = 0; i < 11; i++)
        {
            uint salt = PlainsGenerator.Hash(44, i, j, 71);
            float px = x + 6 + i * 9, py = top + 6 + j * 8;
            Color slab = new Color("#989278").Darkened((salt % 6) * 0.028f);
            R(c, px, py, 8, 7, slab);
            R(c, px + 1, py, 6, 1, slab.Lightened(0.14f));
        }

        // Borda frontal elevada e pilaretes da escadaria
        R(c, x, y - 6, w, 7, Pedra);
        R(c, x, y, w, 4, Contorno);
        for (int i = 5; i < w; i += 11)
            R(c, x + i, y - 4, 8, 1, Parede2);

        // Pilaretes laterais da escada
        foreach (float px in new[] { x + 40, x + 71 })
        {
            R(c, px, y - 9, 5, 11, Contorno);
            R(c, px + 1, y - 8, 3, 9, Pedra);
            R(c, px + 1, y - 8, 3, 2, Parede2);
        }

        // Degraus de pedra
        for (int step = 0; step < 3; step++)
        {
            R(c, x + 45 - step, y - 6 + step * 3, 25 + 2 * step, 4, Pedra);
            R(c, x + 45 - step, y - 6 + step * 3, 25 + 2 * step, 1, Parede2);
        }
    }

    public static void Prop(CanvasItem c, VillagePublicProp.PropKind kind)
    {
        switch (kind)
        {
            case VillagePublicProp.PropKind.Shrine:
                R(c, -23, -8, 46, 16, SombraForte);
                R(c, -20, -10, 40, 13, Contorno);
                R(c, -19, -9, 38, 11, Pedra);
                R(c, -18, -9, 36, 2, Parede2);
                R(c, -8, 0, 16, 6, Contorno);
                R(c, -7, 0, 14, 2, Parede2);
                R(c, -7, 3, 14, 2, Pedra);
                R(c, -17, -5, 34, 7, Contorno);
                R(c, -16, -4, 32, 5, Pedra);
                R(c, -15, -4, 30, 1, Parede2);
                R(c, -13, -10, 26, 6, Contorno);
                R(c, -12, -9, 24, 5, Pedra);
                R(c, -10, -27, 20, 18, MadeiraEscura);
                R(c, -7, -24, 14, 13, Madeira);
                R(c, -4, -22, 8, 8, Contorno);
                R(c, -3, -21, 6, 6, LanternaClara);
                R(c, -2, -20, 4, 3, FogoClaro);
                TelhadoMurimArt.TelhadoMurim(c, -18, -41, 36, 15, false);
                break;
            case VillagePublicProp.PropKind.Notice:
                R(c, -12, -1, 26, 4, SombraForte);
                R(c, -11, -25, 3, 26, MadeiraEscura);
                R(c, 8, -25, 3, 26, MadeiraEscura);
                R(c, -12, -25, 24, 17, Contorno);
                R(c, -11, -24, 22, 15, Madeira);
                for (int i = 0; i < 3; i++)
                {
                    R(c, -9 + i * 7, -22 + i % 2 * 3, 5, 8, Parede2);
                    R(c, -8 + i * 7, -20 + i % 2 * 3, 3, 1, TabuaEscura);
                }
                TelhadoMurimArt.TelhadoMurim(c, -15, -32, 30, 9, true);
                break;
            case VillagePublicProp.PropKind.Bench:
                R(c, -11, -2, 26, 5, SombraForte);
                R(c, -9, -6, 3, 8, MadeiraEscura);
                R(c, 6, -6, 3, 8, MadeiraEscura);
                R(c, -13, -8, 26, 6, Contorno);
                R(c, -12, -7, 24, 4, Tabua);
                R(c, -12, -7, 24, 1, Palha);
                R(c, -11, -5, 22, 1, Madeira);
                break;
            case VillagePublicProp.PropKind.Supplies:
                BarrilArt.Barril(c, -8, -12, open: false);
                R(c, 1, -10, 13, 11, Contorno);
                R(c, 2, -9, 11, 9, Tabua);
                c.DrawLine(new Vector2(2, -9), new Vector2(12, -1), MadeiraEscura, 2);
                break;
        }
    }

    private static readonly Roupa Indigo = new() { Manto = new("#445f73"), Sombra = new("#34495c"), Faixa = new("#c69257") };
    private static readonly Roupa Vinho = new() { Manto = new("#795067"), Sombra = new("#563a4f"), Faixa = new("#c5a174") };

    public static void Walker(CanvasItem c, bool alternate, bool stepping)
        => Pessoa(c, 0, stepping ? -1 : 0, alternate ? Vinho : Indigo);
}