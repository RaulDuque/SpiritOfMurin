using System;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildLargerCais(Node2D pieces, VillageGround ground, VillageSquareDef plan,
        Vector2 well, float dockY, Action<Rect2> wall)
    {
        float quay = dockY + 10f;
        ground.WorkshopYard = new Rect2(30, 108, 223, 135);
        ground.Terrace = new Rect2(474, 64, 104, 110);
        Rect2 terrace = ground.Terrace;
        wall(new Rect2(terrace.Position, new Vector2(terrace.Size.X, 5)));
        wall(new Rect2(terrace.Position, new Vector2(5, terrace.Size.Y)));
        wall(new Rect2(terrace.End.X - 5, terrace.Position.Y, 5, terrace.Size.Y));
        wall(new Rect2(terrace.Position.X, terrace.End.Y - 6, 44, 6));
        wall(new Rect2(terrace.Position.X + 71, terrace.End.Y - 6, terrace.Size.X - 71, 6));

        PublicProp(VillagePublicProp.PropKind.Shrine, new(526, 118), new Rect2(-14, -10, 28, 12));
        PublicProp(VillagePublicProp.PropKind.Notice, new(459, quay + 34), new Rect2(-12, -4, 24, 5));
        PublicProp(VillagePublicProp.PropKind.Supplies, new(178, 194), new Rect2(-10, -5, 24, 6));
        PublicProp(VillagePublicProp.PropKind.Supplies, new(850, 398), new Rect2(-10, -5, 24, 6));
        PublicProp(VillagePublicProp.PropKind.Supplies, new(192, 785), new Rect2(-10, -5, 24, 6));

        // Plot fences frame the yards and preserve gates to each building.
        YardFence(172, 246, 139);
        YardFence(22, 75, 307);
        YardFence(145, 248, 307);
        YardFence(287, 367, 307);
        YardFence(24, 65, 494);
        YardFence(143, 226, 494);
        YardFence(306, 362, 494);
        YardFence(29, 79, 641);
        YardFence(151, 250, 641);
        YardFence(326, 424, 641);
        YardFence(507, 551, 641);
        YardFence(779, 885, 508);
        YardFence(779, 885, 606);

        District(DetalheCais.EstanteDaOficina, new(60, 229), 0, new Rect2(-25, -4, 51, 6));
        District(DetalheCais.Lenha, new(61, 192), 0, new Rect2(-18, -8, 44, 10));
        District(DetalheCais.Lenha, new(207, 246), 1, new Rect2(-24, -7, 49, 14));
        District(DetalheCais.Lenha, new(227, 202), 3, new Rect2(-15, -6, 29, 9));
        District(DetalheCais.ToraDeTrabalho, new(153, 219), 0, new Rect2(-9, -5, 18, 6));

        District(DetalheCais.CasaDeCha, new(387, 181), 0, new Rect2(-45, -26, 90, 18));
        District(DetalheCais.Jardineira, new(609, 187), 0, new Rect2(-12, -5, 24, 7));
        District(DetalheCais.Varal, new(595, 65), 2);

        District(DetalheCais.Varal, new(48, 548), 0, new Rect2(-27, -3, 5, 5), new Rect2(24, -3, 5, 5));
        District(DetalheCais.Varal, new(203, 534), 1, new Rect2(-27, -3, 5, 5), new Rect2(24, -3, 5, 5));
        District(DetalheCais.Jardineira, new(158, 477), 0, new Rect2(-12, -5, 24, 7));
        District(DetalheCais.Jardineira, new(337, 479), 1, new Rect2(-12, -5, 24, 7));
        District(DetalheCais.Varal, new(195, 824), 2);
        District(DetalheCais.Jardineira, new(362, 785), 1, new Rect2(-12, -5, 24, 7));
        District(DetalheCais.Jardineira, new(475, 783), 2, new Rect2(-12, -5, 24, 7));

        District(DetalheCais.TinasDePeixe, new(820, 436), 0, new Rect2(-17, -7, 35, 8));
        District(DetalheCais.RedesDePesca, new(845, 486), 1, new Rect2(-25, -3, 5, 4), new Rect2(21, -3, 5, 4));
        District(DetalheCais.Horta, new(826, 588), 1,
            new Rect2(-41, -56, 16, 51), new Rect2(-8, -56, 16, 51), new Rect2(25, -56, 16, 51));
        District(DetalheCais.Canicos, new(860, 660), 1);
        District(DetalheCais.Canicos, new(42, 819), 6);
        District(DetalheCais.Canicos, new(539, 520), 3);

        // Benches sit outside the ring and leave four clear spokes into the court.
        Bench(well + new Vector2(-62, -65));
        Bench(well + new Vector2(61, -65));
        Bench(well + new Vector2(-62, 66));
        Bench(well + new Vector2(61, 66));

        Walker(0, 0.4f, true, new(plan.WestStreet, quay), new(plan.EastStreet, quay),
            new(plan.EastStreet, plan.SouthAvenue), new(plan.WestStreet, plan.SouthAvenue));
        Walker(1, 9f, false, new(125, plan.SouthAvenue), new(278, plan.SouthAvenue), new(plan.WestStreet, plan.SouthAvenue));
        Walker(2, 4.3f, false, new(plan.EastStreet + 13, quay), new(727, quay), new(731, quay + 111), new(764, quay + 111));
        Walker(3, 6.2f, false, new(386, 215), new(386, quay), new(331, quay), new(331, 210));

        void PublicProp(VillagePublicProp.PropKind kind, Vector2 at, Rect2 footprint)
        {
            pieces.AddChild(new VillagePublicProp { Kind = kind, Position = at });
            wall(new Rect2(at + footprint.Position, footprint.Size));
        }

        void District(DetalheCais kind, Vector2 at, int variant, params Rect2[] footprints)
        {
            pieces.AddChild(new VillageDistrictProp { Kind = kind, Position = at, Variant = variant });
            foreach (Rect2 footprint in footprints) wall(new Rect2(at + footprint.Position, footprint.Size));
        }

        void YardFence(float start, float end, float y)
        {
            pieces.AddChild(new VillagePiece { Kind = VillagePiece.PieceKind.FenceH, Position = new Vector2(start, y), Size = new Vector2(end - start, 0) });
            wall(new Rect2(start, y - 3, end - start, 5));
        }

        void Bench(Vector2 at) => PublicProp(VillagePublicProp.PropKind.Bench, at, new Rect2(-11, -4, 22, 6));

        void Walker(int variant, float phase, bool loop, params Vector2[] route)
            => pieces.AddChild(new VillageWalker { Route = route, Variant = variant, Phase = phase, Loop = loop, PauseSeconds = 1.4f });
    }
}
