using Godot;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildVillagePaths(VillageGround ground, VillageLayoutDef layout, Vector2 gate,
        float dockEntrance, float southFence, float dockY, Vector2 well, Vector2 workshopDoor, Vector2 stall, bool compact)
    {
        const float mainRoadWidth = 38.5f;
        const float branchWidth = 12f;
        float axis = layout.PathX;
        float junctionY = dockY + 10f;
        float southAvenueY = Mathf.Min(506f, southFence - 29f); // avenida residencial sul (onde abrem as 3 casas de costas)
        float eastLaneX = 414f;
        float westLaneX = compact ? axis : 321f;    // rua leste que desce até a casa ao lado do curral

        void Vertical(float x, float from, float to, float width)
        {
            if (Mathf.IsEqualApprox(from, to)) return;
            ground.Paths.Add(new Rect2(x - width / 2f, Mathf.Min(from, to), width, Mathf.Abs(to - from)));
        }

        void Horizontal(float from, float to, float y, float width)
        {
            if (Mathf.IsEqualApprox(from, to)) return;
            ground.Paths.Add(new Rect2(Mathf.Min(from, to), y - width / 2f, Mathf.Abs(to - from), width));
        }

        // 1. Ramais individuais de cada casa conforme sua orientação (0 = sul, 1 = norte/costas, 2 = oeste/lado)
        foreach (var house in layout.Houses)
        {
            if (house.Length < 4) continue;
            int facing = house.Length > 5 ? (int)house[5] : 0;
            float doorX = house[0] + house[2] / 2f;
            float doorY = house[1] + house[3] + 2f;

            if (facing == 1)
            {
                // Casa de costas para o jogador: porta norte sobe direto para a avenida residencial sul
                float northDoorY = house[1] - 4f;
                Vertical(doorX, southAvenueY, northDoorY, branchWidth);
                continue;
            }

            if (facing == 2)
            {
                // Casa ao lado do curral: porta oeste sai direto para a rua leste
                float westDoorX = house[0] - 4f;
                float westDoorY = house[1] + house[3] * 0.62f;
                Horizontal(eastLaneX, westDoorX, westDoorY, branchWidth);
                continue;
            }

            // Casas frontais (sul): ligam na rua principal ou na avenida residencial
            if (doorY < junctionY)
                Vertical(doorX, doorY, junctionY, branchWidth);
            else
                Vertical(doorX, doorY, southAvenueY, branchWidth);
        }

        // 2. Malha viária principal de blocos de pedra (lógica urbana em quarteirões)
        float halfRoad = mainRoadWidth / 2f;
        if (!Mathf.IsEqualApprox(gate.X, axis))
            Horizontal(gate.X, axis, gate.Y + halfRoad, mainRoadWidth);

        // Cotovelo norte -> leste (eixo principal até o píer)
        ground.RoadCorner = new Rect2(axis - halfRoad, junctionY - halfRoad, mainRoadWidth, mainRoadWidth);
        Vertical(axis, gate.Y, ground.RoadCorner.Position.Y, mainRoadWidth);
        Horizontal(ground.RoadCorner.End.X, dockEntrance, junctionY, mainRoadWidth);

        // Descida oeste da praça e avenida residencial sul (atende as 2 casas centrais e as 3 de costas)
        Vertical(westLaneX, compact ? ground.RoadCorner.End.Y : junctionY + halfRoad, southAvenueY + halfRoad, mainRoadWidth);
        Horizontal(76f, eastLaneX + halfRoad, southAvenueY, mainRoadWidth);

        // Descida leste da praça até a casa ao lado do curral
        Vertical(eastLaneX, junctionY + halfRoad, southAvenueY + halfRoad, mainRoadWidth);

        // 3. Acessos secundários (oficina, praça, bancas e saída sul)
        float workshopLane = workshopDoor.Y + 12f;
        Vertical(workshopDoor.X, workshopDoor.Y, workshopLane, branchWidth);
        Horizontal(workshopDoor.X - branchWidth / 2f, axis, workshopLane, branchWidth);

        Horizontal(compact ? axis + halfRoad : westLaneX, well.X - 24f, well.Y + 6f, 14f);
        Vertical(stall.X + 22f, stall.Y + 24f, junctionY - halfRoad, branchWidth);
        Vertical(dockEntrance - 118f, junctionY + halfRoad, dockY + 92f, branchWidth);
        if (!compact)
        {
            Horizontal(eastLaneX, 544f, 430f, branchWidth);
            Vertical(380f, 170f, junctionY, 14f);
            Vertical(335f, southAvenueY + halfRoad, southFence + 10f, 14f);
        }
    }
}