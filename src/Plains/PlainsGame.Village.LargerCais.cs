using System;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildLargerCais(Node2D pieces, VillageGround ground, VillageSquareDef plan,
        Vector2 well, float dockY, bool useRaster, Rect2? shoreWarehouse, Action<Rect2> wall)
    {
        float quay = dockY + 10f;
        ground.WorkshopYard = new Rect2(30, 108, 223, 135);
        PublicProp(VillagePublicProp.PropKind.Shrine, new(529, 139), new Rect2(-14, -13, 28, 11));
        PublicProp(VillagePublicProp.PropKind.Notice, new(459, quay + 34), new Rect2(-12, -4, 24, 5), Art("mural"), new(43, 49));
        PublicProp(VillagePublicProp.PropKind.Supplies, new(178, 194), new Rect2(-10, -5, 24, 6));
        PublicProp(VillagePublicProp.PropKind.Supplies, new(850, 398), new Rect2(-14, -8, 28, 9),
            Art("carga-v2"), new(42, 32));
        if (Art("armazem-v2") is { } warehouse)
        {
            Rect2 site = shoreWarehouse ?? new Rect2(790, 97, 78, 64);
            var baseAt = new Vector2(site.GetCenter().X, site.End.Y);
            float bodyWidth = site.Size.X * 0.64f;
            PublicProp(VillagePublicProp.PropKind.Supplies, baseAt, new Rect2(-bodyWidth / 2, -22, bodyWidth, 17),
                warehouse, site.Size);
        }
        PublicProp(VillagePublicProp.PropKind.Supplies, new(165, 789), new Rect2(-10, -5, 24, 6));

        // Plot fences frame the yards and preserve gates to each building.
        YardFence(172, 246, 139);
        YardFence(22, 75, 307);
        YardFence(145, 248, 307);
        YardFence(287, 367, 307);
        // Adjoining lots share one divider. Each opening faces its own door and dirt path.
        ResidentialRow(326, 522, new[] { 24f, 196f, 367f }, new[] { 115f, 280f }, opensNorth: false);
        ResidentialRow(630, 838, new[] { 24f, 202f, 380f, 552f }, new[] { 114f, 290f, 467f }, opensNorth: true);
        ResidentialRow(36, 198, new[] { 612f, 776f }, new[] { 698f }, opensNorth: false);

        const float sideDoorY = 680f + 111f * 0.62f;
        YardFence(624, 747, 658, low: true);
        YardFence(624, 747, 829, low: true);
        YardSide(747, 658, 829);
        YardSide(624, 658, sideDoorY - 14);
        YardSide(624, sideDoorY + 14, 829);

        District(DetalheCais.EstanteDaOficina, new(60, 229), 0, new Rect2(-25, -4, 51, 6));
        District(DetalheCais.Lenha, new(61, 192), 0, new Rect2(-18, -8, 44, 10));
        District(DetalheCais.Lenha, new(207, 246), 1, new Rect2(-24, -7, 49, 14));
        District(DetalheCais.Lenha, new(227, 202), 3, new Rect2(-15, -6, 29, 9));
        District(DetalheCais.ToraDeTrabalho, new(153, 219), 0, new Rect2(-9, -5, 18, 6));

        District(DetalheCais.CasaDeCha, new(387, 181), 0, new Rect2(-45, -26, 90, 18));
        District(DetalheCais.Jardineira, new(609, 187), 0, new Rect2(-12, -5, 24, 7));
        Clothesline(new(740, 191), 2);
        Clothesline(new(66, 507), 0);
        Clothesline(new(233, 507), 1);
        District(DetalheCais.Jardineira, new(158, 477), 0, new Rect2(-12, -5, 24, 7));
        District(DetalheCais.Jardineira, new(337, 479), 1, new Rect2(-12, -5, 24, 7));
        Clothesline(new(85, 815), 0);
        Clothesline(new(261, 815), 1);
        Clothesline(new(503, 815), 2);
        Clothesline(new(702, 820), 1);
        District(DetalheCais.Jardineira, new(341, 784), 1, new Rect2(-12, -5, 24, 7));
        District(DetalheCais.Jardineira, new(475, 783), 2, new Rect2(-12, -5, 24, 7));

        District(DetalheCais.TinasDePeixe, new(820, 436), 0, new Rect2(-17, -7, 35, 8));
        District(DetalheCais.RedesDePesca, new(845, 486), 1, new Rect2(-25, -3, 5, 4), new Rect2(21, -3, 5, 4));
        if (Art("balde-peixes") is { } fishBucket)
            PublicProp(VillagePublicProp.PropKind.Supplies, new(854, 450), new(-6, -5, 12, 6), fishBucket, new(19, 17));
        if (Art("corda") is { } rope)
            PublicProp(VillagePublicProp.PropKind.Supplies, new(868, 404), default, rope, new(16, 11));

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

        void PublicProp(VillagePublicProp.PropKind kind, Vector2 at, Rect2 footprint, Texture2D? artwork = null, Vector2 extent = default)
        {
            pieces.AddChild(new VillagePublicProp { Kind = kind, Position = at, Artwork = artwork, ArtworkExtent = extent });
            wall(new Rect2(at + footprint.Position, footprint.Size));
        }

        void District(DetalheCais kind, Vector2 at, int variant, params Rect2[] footprints)
        {
            pieces.AddChild(new VillageDistrictProp
            {
                Kind = kind, Position = at, Variant = variant,
                RasterArtwork = kind switch
                {
                    DetalheCais.CasaDeCha => Art("casa-cha"),
                    DetalheCais.Jardineira => Art("canteiro-flores"),
                    DetalheCais.Varal => Art("varal"),
                    DetalheCais.RedesDePesca => Art("rede"),
                    DetalheCais.Lenha => Art("lenha"),
                    DetalheCais.EstanteDaOficina => Art("estante"),
                    _ => null
                },
                ArtworkExtent = kind switch
                {
                    DetalheCais.Jardineira => new(30, 15),
                    DetalheCais.Varal or DetalheCais.RedesDePesca or DetalheCais.EstanteDaOficina => new(55, 46),
                    _ => new(38, 23)
                }
            });
            foreach (Rect2 footprint in footprints) wall(new Rect2(at + footprint.Position, footprint.Size));
        }

        void ResidentialRow(float north, float south, float[] edges, float[] doors, bool opensNorth)
        {
            float entry = opensNorth ? north : south;
            YardFence(edges[0], edges[^1], opensNorth ? south : north, low: true);
            for (int i = 0; i < doors.Length; i++)
            {
                YardFence(edges[i], doors[i] - 14, entry, low: true);
                YardFence(doors[i] + 14, edges[i + 1], entry, low: true);
                YardSide(edges[i], north, south);
            }
            YardSide(edges[^1], north, south);
        }

        void YardSide(float x, float from, float to)
        {
            ground.SideFences.Add(new(x, from, to));
            wall(new Rect2(x - 2, from, 4, to - from));
        }

        void Clothesline(Vector2 at, int variant) => District(DetalheCais.Varal, at, variant,
            new Rect2(-27, -3, 5, 5), new Rect2(22, -3, 5, 5));

        void YardFence(float start, float end, float y, bool low = false)
        {
            pieces.AddChild(new VillagePiece { Kind = VillagePiece.PieceKind.FenceH, Position = new Vector2(start, y), Size = new Vector2(end - start, 0),
                FenceHeightScale = low ? 0.55f : 1f,
                RasterArtwork = useRaster ? CaisRasterPreviewArt.Load(VillagePiece.PieceKind.FenceH) : null });
            wall(new Rect2(start, y - 3, end - start, 5));
        }

        Texture2D? Art(string file) => useRaster ? CaisRasterPreviewArt.LoadFile(file + ".png") : null;

        void Bench(Vector2 at) => PublicProp(VillagePublicProp.PropKind.Bench, at,
            new Rect2(-11, -4, 22, 6), Art("banco"), new(31, 22));

        void Walker(int variant, float phase, bool loop, params Vector2[] route)
            => pieces.AddChild(new VillageWalker { Route = route, Variant = variant, Phase = phase, Loop = loop, PauseSeconds = 1.4f });
    }
}
