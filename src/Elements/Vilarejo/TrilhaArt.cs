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
            if (width == 0) return;
            // Alpondras (pedras de travessia) com sombra na água e brilho no topo
            canvas.DrawRect(new Rect2(center - new Vector2(5, 2), new Vector2(11, 6)), Shade);
            canvas.DrawRect(new Rect2(center - new Vector2(4, 3), new Vector2(9, 4)), Pebble);
            canvas.DrawRect(new Rect2(center - new Vector2(3, 3), new Vector2(6, 1)), PebbleLight);
            return;
        }

        // Each tile samples the same world segments on either side of a chunk seam.
        System.Span<(Vector2 A, Vector2 D, float Inv, float R, float Delta)> segments =
            stackalloc (Vector2, Vector2, float, float, float)[36];
        int count = 0;
        Vector2 axis = Vector2.Down;
        for (int j = -1; j <= 1; j++)
        for (int i = -1; i <= 1; i++)
        {
            var here = tile + new Vector2I(i, j);
            int w = generator.TrailWidth(here);
            if (w == 0) continue;
            var a = new Vector2(i, j) * size;
            foreach (var dir in PlainsGenerator.TrailDirections)
            {
                int other = generator.TrailWidth(here + dir);
                if (other == 0) continue;
                if (i == 0 && j == 0) axis = dir;
                var d = (Vector2)dir * (size * .5f);
                segments[count++] = (a, d, 1f / d.LengthSquared(), w * .5f, (other - w) * .25f);
            }
        }
        if (count == 0) return;
        const int step = 2;
        var corner = center - Vector2.One * (size * .5f);
        for (int y = 0; y < size; y += step)
        for (int x = 0; x < size; x += step)
        {
            var world = tile * size + new Vector2I(x, y);
            var relative = new Vector2(x + 1, y + 1) - Vector2.One * (size * .5f);
            relative.X += (WorldNoise(seed, world.X, world.Y, 36, 1418) - .5f) * 7;
            relative.Y += (WorldNoise(seed, world.X, world.Y, 42, 1419) - .5f) * 6;
            float ratio = 2;
            for (int n = 0; n < count; n++)
            {
                var seg = segments[n];
                var q = relative - seg.A;
                float t = Mathf.Clamp(q.Dot(seg.D) * seg.Inv, 0, 1);
                float r = seg.R + t * seg.Delta;
                ratio = Mathf.Min(ratio, (q - seg.D * t).LengthSquared() / (r * r));
            }
            if (ratio > 1.35f) continue;
            float edge = Mathf.Sqrt(ratio) + (WorldNoise(seed, world.X, world.Y, 13, 1410) - .5f) * .24f;
            if (edge >= 1) continue;
            uint grain = PlainsGenerator.Hash(seed, world.X, world.Y, 1405);
            float fringe = Mathf.Clamp((edge - .60f) * 2.5f, 0, 1);
            if (grain % 100 < fringe * 85) continue;
            float worn = WorldNoise(seed, world.X, world.Y, 11, 1412);
            Color baseTone = terrain switch
            {
                TileKind.Mud => Edge.Lerp(Timber, worn),
                TileKind.Bank => EarthWarm.Lerp(Dust, worn),
                _ => Earth.Lerp(EarthWarm, worn)
            };
            var at = corner + new Vector2(x, y);
            canvas.DrawRect(new Rect2(at, new Vector2(step, step)), baseTone.Lerp(EdgeSoft, fringe));
            if (fringe > .25f && grain % 7 == 0)
                canvas.DrawRect(new Rect2(at, new Vector2(3, 1)), new Color("#a1a065"));
            else if (grain % 41 == 0)
                canvas.DrawRect(new Rect2(at, new Vector2(2, 1)), terrain == TileKind.Mud ? Shade : Dust);
        }

        if (terrain != TileKind.Mud || width == 0) return;
        width = Mathf.Min(width, size);
        var board = axis.X != 0 ? new Vector2(3, width - 2) : new Vector2(width - 2, 3);
        for (int i = -1; i <= 1; i++)
        {
            var at = center + axis * (i * 4) - board / 2;
            canvas.DrawRect(new Rect2(at + Vector2.Down, board), Shade);
            canvas.DrawRect(new Rect2(at, board), Timber);
            canvas.DrawRect(new Rect2(at, new Vector2(board.X, 1)), TimberLight);
            var grainAxis = new Vector2(axis.Y, axis.X);
            var split = at + board / 2 + grainAxis * (i * 3);
            canvas.DrawLine(split, split + grainAxis * 5, Shade);
        }
    }

    public static void DrawCairn(Node2D canvas, Vector2 foot)
    {
        canvas.DrawRect(new Rect2(foot + new Vector2(-5, -1), new Vector2(11, 3)), Shade);
        for (int i = 0; i < 3; i++)
        {
            var corner = foot + new Vector2(i - 4, -3 * (i + 1));
            canvas.DrawRect(new Rect2(corner, new Vector2(9 - 2 * i, 3)), Edge);
            canvas.DrawRect(new Rect2(corner + Vector2.Right, new Vector2(7 - 2 * i, 2)), PebbleLight);
            canvas.DrawRect(new Rect2(corner + Vector2.Right * 2, new Vector2(4 - i, 1)), new Color("#f0e6cc"));
        }
    }

    public static void DrawPost(Node2D canvas)
    {
        canvas.DrawRect(new Rect2(-4, -2, 13, 4), Shade);
        canvas.DrawRect(new Rect2(-3, -24, 6, 25), Shade);
        canvas.DrawRect(new Rect2(-2, -23, 4, 22), Timber);
        canvas.DrawRect(new Rect2(-2, -23, 1, 20), TimberLight);
        canvas.DrawRect(new Rect2(0, -21, 1, 7), Shade);
        canvas.DrawRect(new Rect2(-3, -25, 5, 2), TimberLight);
        for (int n = 0; n < 3; n++)
            canvas.DrawLine(new Vector2(-4, -17 + 2*n), new Vector2(4, -15 + 2*n), Dust, 1);
        canvas.DrawLine(new Vector2(3, -14), new Vector2(6, -8), EarthWarm, 2);
        canvas.DrawLine(new Vector2(6, -8), new Vector2(4, -6), Dust);
    }
}