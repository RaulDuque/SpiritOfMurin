using Godot;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildVillageSquarePaths(VillageGround ground, VillageLayoutDef layout, VillageSquareDef square,
        Vector2 gate, float southFence, Vector2 well, Vector2 workshopDoor, Vector2 stall, Vector2 fishStall, bool warehouseOnBank)
    {
        const float avenue = 38.5f, branch = 18f;
        float quay = ground.Dock.GetCenter().Y;
        float west = square.WestStreet, east = square.EastStreet, south = square.SouthAvenue;

        void NorthSouth(float x, float from, float to, bool paved = false)
        {
            float width = paved ? avenue : branch;
            if (Mathf.Abs(to - from) < 1f) return;
            (paved ? ground.Avenues : ground.Paths).Add(new Rect2(x - width / 2f, Mathf.Min(from, to), width, Mathf.Abs(to - from)));
        }

        void EastWest(float from, float to, float y, bool paved = false)
        {
            float width = paved ? avenue : branch;
            if (Mathf.Abs(to - from) < 1f) return;
            (paved ? ground.Avenues : ground.Paths).Add(new Rect2(Mathf.Min(from, to), y - width / 2f, Mathf.Abs(to - from), width));
        }

        // Main street turns once at the quay. Three more sides enclose the square.
        NorthSouth(gate.X, gate.Y - 15f, quay + avenue / 2, paved: true);
        EastWest(gate.X - avenue / 2, ground.Dock.Position.X, quay, paved: true);
        NorthSouth(west, quay, south, paved: true);
        NorthSouth(east, quay, south, paved: true);
        EastWest(94f, east + avenue / 2, south, paved: true);
        NorthSouth(square.SouthExit, south, southFence + 24, paved: true);

        foreach (var house in layout.Houses)
        {
            if (house.Length < 4) continue;
            float x = house[0], y = house[1], width = house[2], height = house[3];
            int facing = house.Length > 5 ? (int)house[5] : 0;
            if (facing == 2)
            {
                float doorY = y + height * 0.62f;
                EastWest(east, x + 2f, doorY);
            }
            else
            {
                bool northDoor = facing == 1;
                float doorY = northDoor ? y - 4f : y + height + 2f;
                NorthSouth(x + width / 2f, doorY + (northDoor ? 13f : -5f), doorY < quay || (northDoor && y < south) ? quay : south);
            }
        }

        float smithY = workshopDoor.Y + 29f;
        NorthSouth(workshopDoor.X, workshopDoor.Y, smithY);
        EastWest(workshopDoor.X - branch / 2, gate.X, smithY);
        NorthSouth(387f, 205f, quay);
        NorthSouth(529f, 139f, quay);
        NorthSouth(stall.X + 22, stall.Y + 24, south);
        NorthSouth(fishStall.X + 22, fishStall.Y + 24, south);
        if (!warehouseOnBank)
        {
            NorthSouth(829, 161, 182);
            EastWest(829 - branch / 2f, 864 + branch / 2f, 182);
            NorthSouth(864, 182 - branch / 2f, quay);
        }
        float farmJunctionY = AnimalYardBottom + 14;
        NorthSouth(east - 10, south, farmJunctionY + branch / 2);
        EastWest(east - 10, square.PenLane + branch / 2, farmJunctionY);

        ground.WellCourt = well;
        EastWest(west, well.X - 58f, well.Y);
        EastWest(well.X + 58f, east, well.Y);
        NorthSouth(well.X, quay, well.Y - 52f);
        NorthSouth(well.X, well.Y + 52f, south);
    }
}
