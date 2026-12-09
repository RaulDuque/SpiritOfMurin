using Godot;

namespace SpiritOfMurin.Plains;

public partial class ChunkGround
{
    private void DrawBurrow(Vector2 p)
    {
        R(p.X - 9, p.Y - 5, 18, 7, Mound); R(p.X - 7, p.Y - 7, 14, 3, Mound);
        R(p.X - 5, p.Y - 4, 10, 5, Hole); R(p.X - 3, p.Y - 5, 6, 1, Hole);
        R(p.X + 9, p.Y + 4, 2, 1, RootedDark); R(p.X + 13, p.Y + 6, 2, 1, RootedDark); R(p.X + 17, p.Y + 4, 2, 1, RootedDark);
    }

    private void DrawRooted(Vector2 p, int v)
    {
        R(p.X - 11, p.Y - 6, 22, 11, Rooted);
        for (int i = 0; i < 6; i++)
        {
            uint g = PlainsGenerator.Hash(v, i, 0, 904);
            R(p.X - 10 + g % 18, p.Y - 5 + (g >> 8) % 9, 3 + (g >> 4) % 3, 2, (g & 1) == 0 ? RootedDark : MudWet);
        }
    }

    private void DrawHoofPrints(Vector2 p, int v)
    {
        for (int i = 0; i < 5; i++)
        {
            uint g = PlainsGenerator.Hash(v, i, 1, 905);
            float x = p.X - 24 + i * 11 + g % 4, y = p.Y + 6 + (g >> 6) % 8 - (i % 2) * 5;
            R(x, y, 2, 2, RootedDark); R(x + 3, y, 2, 2, RootedDark);
        }
    }
}
