using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

public static class TrilhaArt
{
    private static readonly Color
        Edge = new("#5c4e38"),
        EdgeSoft = new("#6d5e43"),
        Earth = new("#867252"),
        EarthWarm = new("#96805c"),
        Dust = new("#ab946b"),
        Shade = new("#453b2a"),
        Timber = new("#856347"),
        TimberDark = new("#543d2b"),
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

        float worldX = tile.X * size + size * 0.5f;
        float worldY = tile.Y * size + size * 0.5f;
        float wobble = (WorldNoise(seed, worldX, worldY, 24, 1410) - 0.5f) * 3.5f;
        float halfWidth = width * 0.5f + wobble;

        // 1. Camada externa suave (transição orgânica com a grama/terra ao redor)
        DrawOrganicNode(canvas, center, halfWidth + 1.5f, EdgeSoft);
        foreach (var direction in PlainsGenerator.TrailDirections)
        {
            if (!generator.IsCreekTrail(tile + direction)) continue;
            Vector2 dir = new(direction.X, direction.Y);
            Vector2 end = center + dir * (size * 0.5f);
            DrawOrganicSegment(canvas, center, end, halfWidth + 1.5f, EdgeSoft, seed, worldX, worldY);
        }

        // 2. Borda compactada + miolo de terra batida
        DrawOrganicNode(canvas, center, halfWidth, Edge);
        DrawOrganicNode(canvas, center, Mathf.Max(2f, halfWidth - 1.5f), Earth);

        foreach (var direction in PlainsGenerator.TrailDirections)
        {
            if (!generator.IsCreekTrail(tile + direction)) continue;
            Vector2 dir = new(direction.X, direction.Y);
            Vector2 end = center + dir * (size * 0.5f);
            DrawOrganicSegment(canvas, center, end, halfWidth, Edge, seed, worldX, worldY);
            DrawOrganicSegment(canvas, center, end, Mathf.Max(2f, halfWidth - 1.5f), Earth, seed, worldX, worldY);
            DrawOrganicSegment(canvas, center, end, Mathf.Max(1.5f, halfWidth * 0.42f), EarthWarm, seed, worldX, worldY);
        }

        // 3. Faixa central mais clara de pisoteio contínuo
        DrawOrganicNode(canvas, center, Mathf.Max(1.5f, halfWidth * 0.42f), EarthWarm);

        // 4. Micro-detalhes de poeira e pedrinhas incrustadas na borda
        for (int i = 0; i < 3; i++)
        {
            uint g = PlainsGenerator.Hash(seed, tile.X * 5 + i, tile.Y * 3, 1405);
            float ox = ((int)(g % 13) - 6) * (width / 24f);
            float oy = ((int)((g >> 5) % 13) - 6) * (width / 24f);
            Vector2 p = center + new Vector2(ox, oy);

            if ((g & 1) == 0)
                canvas.DrawRect(new Rect2(p, new Vector2(2 + (g % 2), 1)), Dust);
            else
            {
                canvas.DrawRect(new Rect2(p, new Vector2(2, 2)), Shade);
                canvas.DrawRect(new Rect2(p, new Vector2(2, 1)), Pebble);
            }
        }

        // 5. Passarela de tábuas sobre trechos de lama
        if (terrain == TileKind.Mud)
        {
            float plankSpan = width - 4f;
            float startX = center.X - plankSpan * 0.5f;
            for (float px = startX; px < startX + plankSpan - 2f; px += 4f)
            {
                canvas.DrawRect(new Rect2(px, center.Y - 4f, 4f, 6f), Shade);
                canvas.DrawRect(new Rect2(px, center.Y - 4f, 3f, 5f), Timber);
                canvas.DrawRect(new Rect2(px, center.Y - 4f, 3f, 1f), TimberLight);
                canvas.DrawRect(new Rect2(px + 1f, center.Y - 3f, 1f, 1f), TimberDark);
            }
        }
    }

    private static void DrawOrganicNode(Node2D canvas, Vector2 c, float r, Color col)
    {
        float d = r * 2f;
        canvas.DrawRect(new Rect2(Mathf.Round(c.X - r + 1f), Mathf.Round(c.Y - r), Mathf.Round(d - 2f), Mathf.Round(d)), col);
        canvas.DrawRect(new Rect2(Mathf.Round(c.X - r), Mathf.Round(c.Y - r + 1f), Mathf.Round(d), Mathf.Round(d - 2f)), col);
    }

    private static void DrawOrganicSegment(Node2D canvas, Vector2 a, Vector2 b, float r, Color col, int seed, float wx, float wy)
    {
        const int steps = 4;
        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector2 p = a.Lerp(b, t);
            float n = (WorldNoise(seed, wx + (p.X - a.X), wy + (p.Y - a.Y), 18, 1412) - 0.5f) * 2.2f;
            DrawOrganicNode(canvas, p, Mathf.Max(1f, r + n), col);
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