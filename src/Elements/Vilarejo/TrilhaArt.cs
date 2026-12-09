using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

public static class TrilhaArt
{
    private static readonly Color
        Edge = new("#5c4e38"),
        EdgeSoft = new("#847a4b"),
        Earth = new("#9a8056"),
        EarthWarm = new("#a78c60"),
        Dust = new("#b9a27a"),
        Shade = new("#453b2a"),
        Timber = new("#856347"),
        TimberLight = new("#b39568"),
        Pebble = new("#9c9584"),
        PebbleLight = new("#bdb59e");

    private static float WorldNoise(int seed, float wx, float wy, int cellSize, int salt)
    {
        int gx = Mathf.FloorToInt(wx / cellSize);
        int gy = Mathf.FloorToInt(wy / cellSize);
        float fx = (wx - gx * cellSize) / cellSize;
        float fy = (wy - gy * cellSize) / cellSize;

        float u = fx * fx * (3f - 2f * fx);
        float v = fy * fy * (3f - 2f * fy);

        float n00 = (PlainsGenerator.Hash(seed, gx, gy, salt) & 1023) / 1023f;
        float n10 = (PlainsGenerator.Hash(seed, gx + 1, gy, salt) & 1023) / 1023f;
        float n01 = (PlainsGenerator.Hash(seed, gx, gy + 1, salt) & 1023) / 1023f;
        float n11 = (PlainsGenerator.Hash(seed, gx + 1, gy + 1, salt) & 1023) / 1023f;

        return Mathf.Lerp(Mathf.Lerp(n00, n10, u), Mathf.Lerp(n01, n11, u), v);
    }

    public static void DrawGround(Node2D canvas, Vector2 center, Vector2I tile, int size,
        TileKind terrain, PlainsGenerator generator, int width)
    {
        if (terrain == TileKind.Water) return;

        int seed = generator.Seed;

        if (terrain == TileKind.Ford)
        {
            // Alpondras (pedras de travessia) com sombra na água e brilho no topo
            canvas.DrawRect(new Rect2(center - new Vector2(5, 2), new Vector2(11, 6)), Shade);
            canvas.DrawRect(new Rect2(center - new Vector2(4, 3), new Vector2(9, 4)), Pebble);
            canvas.DrawRect(new Rect2(center - new Vector2(3, 3), new Vector2(6, 1)), PebbleLight);
            return;
        }

        var arms = new System.Collections.Generic.List<Vector2>(4);
        foreach (var direction in PlainsGenerator.TrailDirections)
            if (generator.IsCreekTrail(tile + direction))
                arms.Add(new Vector2(direction.X, direction.Y));

        const int step = 2;
        float radius = width * 0.5f;
        var corner = center - Vector2.One * (size * 0.5f);
        for (int y = 0; y < size; y += step)
        for (int x = 0; x < size; x += step)
        {
            var relative = new Vector2(x + 1, y + 1) - Vector2.One * (size * 0.5f);
            float distance = relative.LengthSquared();
            foreach (var arm in arms)
            {
                float length = Mathf.Clamp(relative.Dot(arm), 0, size * 0.5f);
                distance = Mathf.Min(distance, (relative - arm * length).LengthSquared());
            }
            var world = tile * size + new Vector2I(x, y);
            float feather = (WorldNoise(seed, world.X, world.Y, 13, 1410) - 0.5f) * 5f;
            float edge = Mathf.Sqrt(distance) - radius - feather;
            if (edge > 1) continue;

            uint grain = PlainsGenerator.Hash(seed, world.X, world.Y, 1405);
            if (edge > -0.4f && grain % 4 == 0) continue;
            float worn = WorldNoise(seed, world.X, world.Y, 11, 1412);
            Color color = edge > -1.7f ? EdgeSoft : Earth.Lerp(EarthWarm, worn);
            var at = corner + new Vector2(x, y);
            canvas.DrawRect(new Rect2(at, new Vector2(Mathf.Min(step, size - x), Mathf.Min(step, size - y))), color);
            if (edge < -2f && grain % 41 == 0)
                canvas.DrawRect(new Rect2(at, new Vector2(2, 1)), Dust);
        }

        if (terrain != TileKind.Mud) return;
        var axis = arms.Count > 0 ? arms[0] : Vector2.Down;
        var board = axis.X != 0 ? new Vector2(3, width - 2) : new Vector2(width - 2, 3);
        for (int i = -1; i <= 1; i++)
        {
            var at = center + axis * (i * 4) - board / 2;
            canvas.DrawRect(new Rect2(at + Vector2.Down, board), Shade);
            canvas.DrawRect(new Rect2(at, board), Timber);
            canvas.DrawRect(new Rect2(at, new Vector2(board.X, 1)), TimberLight);
        }
    }

    public static void DrawCairn(Node2D canvas, Vector2 foot)
    {
        canvas.DrawRect(new Rect2(foot + new Vector2(-5, -1), new Vector2(11, 3)), Shade);
        for (int i = 0; i < 3; i++)
        {
            var corner = foot + new Vector2(i - 4, -3 * (i + 1));
            canvas.DrawRect(new Rect2(corner, new Vector2(9 - 2 * i, 3)), Edge);
            canvas.DrawRect(new Rect2(corner + Vector2.Right, new Vector2(7 - 2 * i, 1)), PebbleLight);
        }
    }

    public static void DrawPost(Node2D canvas)
    {
        canvas.DrawRect(new Rect2(-4, -2, 13, 4), Shade);
        canvas.DrawRect(new Rect2(-3, -24, 6, 25), Shade);
        canvas.DrawRect(new Rect2(-2, -23, 4, 22), Timber);
        canvas.DrawRect(new Rect2(-2, -23, 1, 20), TimberLight);
        canvas.DrawLine(new Vector2(-4, -17), new Vector2(4, -15), Pebble, 2);
    }
}