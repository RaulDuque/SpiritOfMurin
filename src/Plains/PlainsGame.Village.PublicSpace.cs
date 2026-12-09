using System;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildVillagePublicSpace(Node2D pieces, VillageGround ground, float dockY, Action<Rect2> wall)
    {
        var terrace = new Rect2(323, 57, 115, 111);
        ground.Terrace = terrace;
        wall(new Rect2(terrace.Position, new Vector2(terrace.Size.X, 5)));
        wall(new Rect2(terrace.Position, new Vector2(5, terrace.Size.Y)));
        wall(new Rect2(terrace.End.X - 5, terrace.Position.Y, 5, terrace.Size.Y));
        wall(new Rect2(terrace.Position.X, terrace.End.Y - 6, 44, 6));
        wall(new Rect2(394, terrace.End.Y - 6, terrace.End.X - 394, 6));

        pieces.AddChild(new VillagePublicProp { Position = new Vector2(381, 107), Kind = VillagePublicProp.PropKind.Shrine });
        wall(new Rect2(367, 96, 28, 13));
        pieces.AddChild(new VillagePublicProp { Position = new Vector2(458, dockY + 61), Kind = VillagePublicProp.PropKind.Notice });
        wall(new Rect2(446, dockY + 57, 24, 5));
        foreach (var point in new[] { new Vector2(148, 146), new Vector2(593, dockY + 122), new Vector2(112, 654) })
        {
            pieces.AddChild(new VillagePublicProp { Position = point, Kind = VillagePublicProp.PropKind.Supplies });
            wall(new Rect2(point.X - 8, point.Y - 4, 22, 5));
        }

        ground.WorkshopYard = new Rect2(20, 77, 214, 157);
        BuildVillageDistricts(pieces, dockY, wall);

        pieces.AddChild(new VillageWalker { Start = new Vector2(299, dockY + 10), End = new Vector2(487, dockY + 10), Phase = 0.4f });
        pieces.AddChild(new VillageWalker { Start = new Vector2(119, 506), End = new Vector2(297, 506), Phase = 2.1f });
    }

    private static void BuildVillageDistricts(Node2D pieces, float dockY, Action<Rect2> wall)
    {
        void Place(DetalheCais kind, Vector2 feet, int variant = 0, params Rect2[] footprint)
        {
            var item = new VillageDistrictProp { Kind = kind, Position = feet, Variant = variant };
            pieces.AddChild(item, true);
            foreach (var box in footprint)
                wall(new Rect2(feet + box.Position, box.Size));
        }

        // Pátio de trabalho a oeste do eixo do portão. A trilha da oficina passa ao sul da estante.
        Place(DetalheCais.EstanteDaOficina, new(178, 92), 0, new Rect2(-23, -4, 46, 5));
        Place(DetalheCais.Lenha, new(39, 156), 0, new Rect2(-14, -7, 32, 8));
        Place(DetalheCais.Lenha, new(67, 194), 1, new Rect2(-14, -7, 32, 8));
        Place(DetalheCais.ToraDeTrabalho, new(181, 184), 0, new Rect2(-9, -5, 18, 6));
        Place(DetalheCais.Lenha, new(213, 203), 5, new Rect2(-14, -7, 32, 8));
        Place(DetalheCais.Canicos, new(35, 215), 1);
        Place(DetalheCais.Canicos, new(231, 82), 2);

        // Quintais à frente das casas centrais: deixe as duas linhas verticais de acesso livres.
        Place(DetalheCais.Jardineira, new(65, 369), 0, new Rect2(-12, -5, 24, 7));
        Place(DetalheCais.Jardineira, new(264, 370), 1, new Rect2(-12, -5, 24, 7));
        Place(DetalheCais.Varal, new(50, 435), 0, new Rect2(-27, -3, 5, 5), new Rect2(24, -3, 5, 5));
        Place(DetalheCais.Varal, new(174, 450), 1, new Rect2(-27, -3, 5, 5), new Rect2(24, -3, 5, 5));
        Place(DetalheCais.Varal, new(160, 689), 2, new Rect2(-27, -3, 5, 5), new Rect2(24, -3, 5, 5));
        Place(DetalheCais.Jardineira, new(270, 653), 2, new Rect2(-12, -5, 24, 7));
        Place(DetalheCais.Jardineira, new(420, 651), 3, new Rect2(-12, -5, 24, 7));
        Place(DetalheCais.Jardineira, new(486, 161), 4, new Rect2(-12, -5, 24, 7));

        // Pesca e horta mantêm as bancas e a entrada do píer livres. A pessoa caminha entre os canteiros.
        Place(DetalheCais.RedesDePesca, new(642, dockY + 142), 0,
            new Rect2(-25, -3, 5, 4), new Rect2(21, -3, 5, 4));
        Place(DetalheCais.TinasDePeixe, new(609, dockY + 158), 0, new Rect2(-17, -7, 35, 8));
        Place(DetalheCais.Horta, new(633, 485), 0,
            new Rect2(-29, -40, 15, 40), new Rect2(-9, -40, 15, 40), new Rect2(11, -40, 15, 40));
        Place(DetalheCais.Canicos, new(676, 368), 1);
        Place(DetalheCais.Canicos, new(669, 526), 6);
        Place(DetalheCais.Canicos, new(490, 695), 3);
    }
}
