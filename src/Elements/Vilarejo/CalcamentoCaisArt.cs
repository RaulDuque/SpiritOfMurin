using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Plains;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

/// <summary>O mesmo padrão de lajes atravessa esquinas e cruzamentos. A praça usa lajes irregulares.</summary>
public static class CalcamentoCaisArt
{
    public static void Draw(CanvasItem c, IReadOnlyList<Rect2> avenues, Vector2? well, bool warmStone = false)
    {
        foreach (var r in avenues) c.DrawRect(r.Grow(2), new Color("#5d5139"));
        foreach (var r in avenues) c.DrawRect(r, new Color("#5a5648"));
        foreach (var r in avenues) DrawCourse(c, r, warmStone);
        if (well is { } center) DrawWellCourt(c, center);
    }

    private static void DrawCourse(CanvasItem c, Rect2 area, bool warmStone)
    {
        const int length = 14, height = 7;
        int firstRow = Mathf.FloorToInt(area.Position.Y / height);
        for (int row = firstRow; row * height < area.End.Y; row++)
        {
            uint rowSalt = PlainsGenerator.Hash(17, row, 0, 5);
            int stagger = ((row & 1) * (length / 2)) + (int)(rowSalt % 3) - 1;
            int first = Mathf.FloorToInt((area.Position.X - stagger) / length);
            for (int col = first; col * length + stagger < area.End.X; col++)
            {
                uint grain = PlainsGenerator.Hash(39, col, row, 11);
                int wVar = (int)(grain % 3) - 1;
                var block = new Rect2(col * length + stagger, row * height, length - 1 + wVar, height - 1);
                var visible = block.Intersection(area);
                if (!visible.HasArea()) continue;

                var stone = new Color(warmStone ? "#7a7467" : "#8e8d7f").Lightened((grain % 7) * 0.024f).Darkened(((grain >> 4) % 4) * 0.018f);
                c.DrawRect(visible, stone);

                var lip = new Rect2(block.Position + new Vector2(1, 0), new Vector2(Mathf.Max(1, block.Size.X - 2), 1)).Intersection(area);
                if (lip.HasArea()) c.DrawRect(lip, stone.Lightened(0.15f));

                var underside = new Rect2(block.Position + new Vector2(0, height - 2), new Vector2(block.Size.X, 1)).Intersection(area);
                if (underside.HasArea()) c.DrawRect(underside, stone.Darkened(0.18f));

                if (grain % 5 == 0)
                {
                    var chip = new Rect2(block.Position + new Vector2(3 + (grain % 5), 2), new Vector2(2, 2)).Intersection(area);
                    if (chip.HasArea()) c.DrawRect(chip, stone.Darkened(0.12f));
                }
            }
        }
    }

    private static void DrawWellCourt(CanvasItem c, Vector2 center)
    {
        // Base orgânica de terra batida ao redor do poço
        var radius = new Vector2(78, 62);
        for (int y = -64; y < 64; y += 3)
        for (int x = -80; x < 80; x += 3)
        {
            uint grain = PlainsGenerator.Hash(61, x, y, 9);
            float distance = (new Vector2(x, y) / radius).LengthSquared();
            if (distance > 0.96f + (grain % 19) * 0.011f) continue;
            Vector2 p = center + new Vector2(x, y);
            R(c, p.X, p.Y, 3f, 3f, new Color("#967d50").Darkened((grain % 6) * 0.026f));
        }

        // Lajes irregulares em mosaico orgânico (substitui os dois anéis geométricos)
        for (int gy = -48; gy <= 46; gy += 11)
        for (int gx = -64; gx <= 62; gx += 13)
        {
            uint salt = PlainsGenerator.Hash(61, gx, gy, 88);
            float ox = gx + ((int)(salt % 7) - 3);
            float oy = gy + ((int)((salt >> 3) % 7) - 3);

            // Mantém a base imediata do poço limpa e limita a elipse da praça
            float innerNorm = (new Vector2(ox, oy) / new Vector2(26f, 22f)).LengthSquared();
            float outerNorm = (new Vector2(ox, oy) / new Vector2(68f, 52f)).LengthSquared();
            if (innerNorm < 0.92f || outerNorm > 0.95f + ((salt >> 6) % 10) * 0.015f) continue;
            if ((salt >> 9) % 7 == 0) continue; // folgas naturais entre algumas lajes

            Vector2 p = center + new Vector2(ox, oy);
            float w = 8f + (salt % 5);
            float h = 5f + ((salt >> 2) % 4);
            Color stone = new Color("#8f8873").Lightened(((salt >> 4) % 6) * 0.032f);

            // Sombra/argamassa
            R(c, p.X - w / 2f, p.Y - h / 2f + 1f, w, h, new Color("#5d5038"));

            // Laje facetada irregular
            Polygon(c, stone,
                new(p.X - w * 0.48f, p.Y - h * 0.12f),
                new(p.X - w * 0.30f, p.Y - h * 0.50f),
                new(p.X + w * 0.34f, p.Y - h * 0.48f),
                new(p.X + w * 0.50f, p.Y + h * 0.08f),
                new(p.X + w * 0.24f, p.Y + h * 0.50f),
                new(p.X - w * 0.36f, p.Y + h * 0.46f));

            // Luz na quina superior
            c.DrawLine(
                new Vector2(p.X - w * 0.28f, p.Y - h * 0.40f),
                new Vector2(p.X + w * 0.30f, p.Y - h * 0.38f),
                stone.Lightened(0.20f), 1f);
        }
    }
}