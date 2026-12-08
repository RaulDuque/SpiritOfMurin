using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Plains;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

/// <summary>O mesmo padrão de lajes atravessa esquinas e cruzamentos. A praça usa lajes irregulares.</summary>
public static class CalcamentoCaisArt
{
    public static void Draw(CanvasItem c, IReadOnlyList<Rect2> avenues, Vector2? well)
    {
        foreach (var r in avenues) c.DrawRect(r.Grow(2), new Color("#64583e"));
        foreach (var r in avenues) c.DrawRect(r, new Color("#605d4f"));
        foreach (var r in avenues) DrawCourse(c, r);
        if (well is { } center) DrawWellCourt(c, center);
    }

    private static void DrawCourse(CanvasItem c, Rect2 area)
    {
        const int length = 14, height = 7;
        int firstRow = Mathf.FloorToInt(area.Position.Y / height);
        for (int row = firstRow; row * height < area.End.Y; row++)
        {
            int stagger = (row & 1) * (length / 2);
            int first = Mathf.FloorToInt((area.Position.X - stagger) / length);
            for (int col = first; col * length + stagger < area.End.X; col++)
            {
                var block = new Rect2(col * length + stagger, row * height, length - 1, height - 1);
                var visible = block.Intersection(area);
                if (!visible.HasArea()) continue;
                uint grain = PlainsGenerator.Hash(39, col, row, 11);
                var stone = new Color("#929183").Lightened((grain % 6) * 0.024f);
                c.DrawRect(visible, stone);
                var lip = new Rect2(block.Position + new Vector2(1, 0), new Vector2(length - 3, 1)).Intersection(area);
                if (lip.HasArea()) c.DrawRect(lip, stone.Lightened(0.15f));
                var underside = new Rect2(block.Position + new Vector2(0, height - 2), new Vector2(length - 1, 1)).Intersection(area);
                if (underside.HasArea()) c.DrawRect(underside, stone.Darkened(0.17f));
            }
        }
    }

    private static void DrawWellCourt(CanvasItem c, Vector2 center)
    {
        var radius = new Vector2(75, 59);
        for (int y = -60; y < 60; y += 3)
        for (int x = -75; x < 75; x += 3)
        {
            uint grain = PlainsGenerator.Hash(61, x, y, 9);
            float distance = (new Vector2(x, y) / radius).LengthSquared();
            if (distance > 1.01f + (grain % 16) * 0.009f) continue;
            Vector2 p = center + new Vector2(x, y);
            R(c, p.X, p.Y, 3f, 3f, new Color("#9a8154").Darkened((grain % 5) * 0.027f));
        }

        // Two staggered lanes of larger cobbles make the walk around the well legible.
        for (int ring = 0; ring < 2; ring++)
        {
            int count = ring == 0 ? 26 : 33;
            float rx = ring == 0 ? 48f : 63f, ry = ring == 0 ? 33f : 48f;
            for (int i = 0; i < count; i++)
            {
                uint salt = PlainsGenerator.Hash(61, i, ring, 88);
                float t = Mathf.Tau * (i + ring * 0.5f) / count;
                var p = center + new Vector2(Mathf.Cos(t) * rx, Mathf.Sin(t) * ry);
                float w = 9f + salt % 4, h = 6f + salt % 3;
                Color stone = new Color("#918a75").Lightened((salt % 6) * 0.035f);
                R(c, p.X - w / 2, p.Y - h / 2 + 1, w, h, new Color("#66583e"));
                Polygon(c, stone, new(p.X - w / 2, p.Y), new(p.X - w / 3, p.Y - h / 2),
                    new(p.X + w / 3, p.Y - h / 2), new(p.X + w / 2, p.Y + 1), new(p.X + w / 5, p.Y + h / 2),
                    new(p.X - w / 3, p.Y + h / 2));
                R(c, p.X - w / 4, p.Y - h / 2 + 1, w / 2, 1, stone.Lightened(0.19f));
            }
        }
    }
}
