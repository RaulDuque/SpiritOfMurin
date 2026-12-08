using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildVillagePaths(VillageGround ground, VillageLayoutDef layout, Vector2 gate,
        float dockEntrance, float southFence, float dockY, Vector2 well, Vector2 workshopDoor, Vector2 stall)
    {
        const float boardwalkWidth = 38.5f;
        const float branchWidth = 12f;
        const float southPathWidth = 18f;
        float axis = layout.PathX;
        float junctionY = dockY + 10f;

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

        // Smaller branches under the boardwalk let its planks remain continuous at junctions.
        float southY = junctionY;
        foreach (var house in layout.Houses)
        {
            if (house.Length < 4) continue;
            float doorX = house[0] + house[2] / 2f, doorY = house[1] + house[3] + 2f;
            if (doorY < junctionY && doorX >= Mathf.Min(axis, dockEntrance) && doorX <= Mathf.Max(axis, dockEntrance))
            {
                Vertical(doorX, doorY, junctionY, branchWidth);
                continue;
            }

            // Join the doors themselves, beginning below the front wall instead of slicing across the facade.
            float branchY = Mathf.Min(doorY + 10f, southFence - branchWidth);
            Vertical(doorX, doorY, branchY, branchWidth);
            Horizontal(doorX, axis, branchY, branchWidth);
            southY = Mathf.Max(southY, branchY);
        }

        Vertical(axis, junctionY, Mathf.Min(southFence - 12f, southY + 7f), southPathWidth);
        Horizontal(axis, well.X - 23f, well.Y + 8f, 14f);
        float workshopLane = workshopDoor.Y + 12f;
        Vertical(workshopDoor.X, workshopDoor.Y, workshopLane, branchWidth);
        Horizontal(workshopDoor.X - branchWidth / 2f, axis, workshopLane, branchWidth);
        Vertical(stall.X + 22f, stall.Y + 24f, junctionY, branchWidth);
        // Keep the path beside the fish stall's counter so the quay stays reachable.
        Vertical(dockEntrance - 14f, junctionY, dockY + 92f, branchWidth);

        // The block road and its corner share edges. The pier draws its own wooden deck.
        float halfRoad = boardwalkWidth / 2f;
        Horizontal(gate.X, axis, gate.Y + halfRoad, boardwalkWidth);
        ground.RoadCorner = new Rect2(axis - halfRoad, junctionY - halfRoad, boardwalkWidth, boardwalkWidth);
        Vertical(axis, gate.Y, ground.RoadCorner.Position.Y, boardwalkWidth);
        Horizontal(ground.RoadCorner.End.X, dockEntrance, junctionY, boardwalkWidth);
    }

}
