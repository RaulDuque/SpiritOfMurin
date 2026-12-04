// Atelier 05: o mínimo do Godot que os desenhos da fauna usam, para compilá-los fora do motor e gravar o que desenham.
// Mathf.Round arredonda como o Godot (MathF.Round: metade para o par), o que mantém o espelhamento exato.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Godot;

public struct Color
{
    public float R, G, B, A;
    public Color(float r, float g, float b, float a = 1) { R = r; G = g; B = b; A = a; }
    public Color(Color c, float a) { R = c.R; G = c.G; B = c.B; A = a; }
    public Color(string hex)
    {
        string h = hex.TrimStart('#');
        float P(int i) => int.Parse(h.Substring(i, 2), NumberStyles.HexNumber) / 255f;
        R = P(0); G = P(2); B = P(4); A = h.Length >= 8 ? P(6) : 1;
    }
    public readonly Color Lerp(Color to, float w) => new(R + (to.R - R) * w, G + (to.G - G) * w, B + (to.B - B) * w, A + (to.A - A) * w);
    public readonly string Css() => string.Create(CultureInfo.InvariantCulture, $"rgba({Math.Round(R * 255)},{Math.Round(G * 255)},{Math.Round(B * 255)},{Math.Round(A, 3)})");
}

public static class Colors { public static readonly Color White = new(1, 1, 1, 1); }

public struct Vector2
{
    public float X, Y;
    public Vector2(float x, float y) { X = x; Y = y; }
    public static readonly Vector2 Zero = new(0, 0), Right = new(1, 0), Left = new(-1, 0), Down = new(0, 1), Up = new(0, -1);
    public readonly float LengthSquared() => X * X + Y * Y;
    public readonly float Length() => MathF.Sqrt(LengthSquared());
    public readonly Vector2 Normalized() { float l = Length(); return l > 0 ? new(X / l, Y / l) : this; }
    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector2 operator -(Vector2 a) => new(-a.X, -a.Y);
    public static Vector2 operator *(Vector2 a, float k) => new(a.X * k, a.Y * k);
}

public struct Rect2
{
    public Vector2 Position, Size;
    public Rect2(float x, float y, float w, float h) { Position = new(x, y); Size = new(w, h); }
    public Rect2(Vector2 p, Vector2 s) { Position = p; Size = s; }
    public readonly Vector2 End => Position + Size;
    public readonly Rect2 Grow(float by) => new(Position.X - by, Position.Y - by, Size.X + 2 * by, Size.Y + 2 * by);
    public readonly Rect2 Merge(Rect2 b)
    {
        float x0 = MathF.Min(Position.X, b.Position.X), y0 = MathF.Min(Position.Y, b.Position.Y);
        float x1 = MathF.Max(End.X, b.End.X), y1 = MathF.Max(End.Y, b.End.Y);
        return new(x0, y0, x1 - x0, y1 - y0);
    }
}

public static class Mathf
{
    public const float Pi = MathF.PI;
    public static float Round(float s) => MathF.Round(s);
    public static float Floor(float s) => MathF.Floor(s);
    public static float Ceil(float s) => MathF.Ceiling(s);
    public static int RoundToInt(float s) => (int)MathF.Round(s);
    public static float Abs(float s) => MathF.Abs(s);
    public static float Sin(float s) => MathF.Sin(s);
    public static float Max(float a, float b) => MathF.Max(a, b);
    public static int Max(int a, int b) => Math.Max(a, b);
    public static float Min(float a, float b) => MathF.Min(a, b);
    public static int Min(int a, int b) => Math.Min(a, b);
    public static float Clamp(float v, float lo, float hi) => v < lo ? lo : v > hi ? hi : v;
    public static int Clamp(int v, int lo, int hi) => v < lo ? lo : v > hi ? hi : v;
    public static float Lerp(float a, float b, float w) => a + (b - a) * w;
    public static float PosMod(float a, float b) { float c = a % b; if ((c < 0 && b > 0) || (c > 0 && b < 0)) c += b; return c; }
    public static float SmoothStep(float from, float to, float s)
    {
        if (MathF.Abs(from - to) < 1e-6f) return from;
        float x = Clamp((s - from) / (to - from), 0, 1);
        return x * x * (3 - 2 * x);
    }
}

/// <summary>Grava o que é desenhado: retângulos e círculos, já com a cor em CSS.</summary>
public class CanvasItem
{
    public readonly List<object[]> Cmds = new();
    public void DrawRect(Rect2 r, Color c) => Cmds.Add(new object[] { "r", r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, c.Css() });
    public void DrawCircle(Vector2 p, float radius, Color c) => Cmds.Add(new object[] { "c", p.X, p.Y, radius, 0f, c.Css() });
}
