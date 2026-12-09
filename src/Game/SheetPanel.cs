using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Game;

/// <summary>
/// The character sheet (C), in the bag's parchment (T06, option A of the board): the title with the free points, the
/// full numbers ("Vida 60% · 6/10 · Vigor … · Ki …"), the seven attributes each with a <b>"+" button at the end of the
/// line</b>, under them one compact line per proficiency (T20: name, grade, level, a drawn bar and current/needed), and
/// on the right the preview of the selected line (an attribute's next point, computed by the game from the real
/// formulas, or a proficiency's next benefit and last gain) with the realm under it. Hover selects a line, a click on
/// an attribute's "+" spends a point; W/S and E/Enter do the same. With no free point the "+" are faded and do nothing.
/// <b>Where to change it:</b> the lines in <see cref="_Draw"/>, the "+" in <see cref="PlusRect"/>, the columns of the
/// proficiencies in <see cref="DrawSkills"/>, the colours below. The rows and the preview text come from
/// <c>PlainsGame.RefreshSheet</c>; the numbers from <c>PlayerStats.Preview</c>.
/// </summary>
public partial class SheetPanel : Control
{
    /// <summary>One attribute line: short name, value, long name.</summary>
    public readonly record struct Line(string Short, int Value, string Long, int Bonus = 0);

    /// <summary>T20: one proficiency line: name, grade name, level, practice inside the level, practice it needs, top level, and the numbers as written ("12,5/45").</summary>
    public readonly record struct SkillLine(string Name, string Grade, int Level, float Have, int Need, bool Max, string Numbers);

    /// <summary>The title ("Ficha — Nível 4").</summary>
    public string Title { get => _title; set { if (_title != value) { _title = value; QueueRedraw(); } } }
    private string _title = "Ficha";
    /// <summary>The numbers line under the title.</summary>
    public string Header { get => _header; set { if (_header != value) { _header = value; QueueRedraw(); } } }
    private string _header = "";
    /// <summary>Free points.</summary>
    public int Points { get => _points; set { if (_points != value) { _points = value; QueueRedraw(); } } }
    private int _points;
    /// <summary>The attribute lines. Changing the list does not redraw by itself: the game fills it and then calls
    /// <c>PlainsHud.SetSheet</c>, which redraws.</summary>
    public List<Line> Lines { get; } = new();
    /// <summary>T20: the proficiency lines (selection index = attribute count + position); same rule as <see cref="Lines"/>.</summary>
    public List<SkillLine> Skills { get; } = new();
    /// <summary>The preview of the selected attribute (first lines) and the proficiencies.</summary>
    public string Detail { get => _detail; set { if (_detail != value) { _detail = value; QueueRedraw(); } } }
    private string _detail = "";

    // Desempenho (2026-12-09): the sheet draws again only when its data changes (the setters above, SetSheet), it is
    // resized or shown again, or the selection moves (compared once per frame), instead of every frame while open.
    private int _drawnSelected = int.MinValue;
    /// <summary>Reads the selected line.</summary>
    public Func<int> GetSelected { get; set; } = () => 0;
    /// <summary>A line was hovered (select it).</summary>
    public event Action<int>? Hovered;
    /// <summary>A line's "+" was clicked.</summary>
    public event Action<int>? PlusClicked;
    /// <summary>The "+" buttons' rectangles (panel coordinates), by line.</summary>
    public Dictionary<int, Rect2> PlusRects { get; } = new();
    /// <summary>The lines' rectangles (panel coordinates).</summary>
    public Dictionary<int, Rect2> LineRects { get; } = new();

    private static readonly Color Ink = MapView.Ink, Ink2 = MapView.Ink2, Jade = new("#1d5e57"), SelBack = new(0.114f, 0.369f, 0.341f, 0.18f), PreviewBack = new(0.79f, 0.71f, 0.55f, 0.45f);
    /// <summary>Height of an attribute line (px).</summary>
    public const int LineH = 17;
    /// <summary>T20: height of a proficiency line (px).</summary>
    public const int SkillH = 13;
    /// <summary>T20: width of the left column (attributes and proficiencies), px.</summary>
    public const int LeftW = 288;
    /// <summary>Height of the preview box on the right (px).</summary>
    public const int PreviewH = 156;

    /// <inheritdoc />
    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Stop;
        Resized += QueueRedraw;
        VisibilityChanged += () => { if (Visible) QueueRedraw(); };
    }

    /// <inheritdoc />
    public override void _Process(double delta) { if (Visible && GetSelected() != _drawnSelected) QueueRedraw(); }

    /// <summary>The "+" of line <paramref name="i"/>.</summary>
    public static Rect2 PlusRect(int i) => new(12 + LeftW - 22, 44 + i * LineH + 1, 15, 15);
    private float ColumnWidth => Size.X < 400 ? Mathf.Max(100, Size.X * 0.42f) : Mathf.Max(0, Mathf.Min(LeftW, Size.X - 24));
    private Rect2 ResponsivePlusRect(int i) => new(Mathf.Max(12, 12 + ColumnWidth - 22), 44 + i * LineH + 1, Mathf.Min(15, Mathf.Max(0, ColumnWidth - 2)), 15);

    /// <inheritdoc />
    public override void _GuiInput(InputEvent e)
    {
        if (e is InputEventMouseMotion mm)
        {
            foreach (var (i, r) in LineRects) if (r.HasPoint(mm.Position) && i != GetSelected()) { Hovered?.Invoke(i); break; }
        }
        else if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } mb)
        {
            foreach (var (i, r) in PlusRects) if (r.Grow(2).HasPoint(mb.Position)) { Hovered?.Invoke(i); PlusClicked?.Invoke(i); break; }
            AcceptEvent();
        }
        else if (e is InputEventMouseButton) AcceptEvent();
    }

    /// <summary>
    /// T20: the proficiency lines under the attributes. The columns are measured with the font in use, so the longest
    /// name ("Preparo de Caça", "Rastreamento"), grade ("Iniciante") and numbers fit and the bar takes what is left.
    /// </summary>
    private void DrawSkills(Font font, int sel)
    {
        if (Skills.Count == 0) return;
        float columnW = ColumnWidth;
        if (Size.X < 400)
        {
            float compactTop = 44 + Lines.Count * LineH + 3;
            DrawRect(new Rect2(12, compactTop - 2, columnW, 1), new Color(Ink2, 0.5f));
            for (int j = 0; j < Skills.Count; j++)
            {
                int idx = Lines.Count + j; float y = compactTop + j * SkillH;
                LineRects[idx] = new Rect2(12, y, columnW, SkillH - 1);
                if (idx == sel) DrawRect(LineRects[idx], SelBack);
                DrawString(font, new Vector2(18, y + 9), Skills[j].Name, HorizontalAlignment.Left, Mathf.Max(0, columnW - 38), UiFont.Px(7), idx == sel ? Jade : Ink);
                DrawString(font, new Vector2(12 + columnW - 30, y + 9), Skills[j].Level.ToString(), HorizontalAlignment.Right, 24, UiFont.Px(7), Ink2);
            }
            return;
        }
        int fs = UiFont.Px(8);
        float W(string t) => font.GetStringSize(t, HorizontalAlignment.Left, -1, fs).X;
        float top = 44 + Lines.Count * LineH + 3;
        DrawRect(new Rect2(12, top - 2, columnW, 1), new Color(Ink2, 0.5f));
        float nameW = 0, gradeW = 0, numW = W("999,9/999");
        foreach (var k in Skills) { nameW = Mathf.Max(nameW, W(k.Name)); gradeW = Mathf.Max(gradeW, W(k.Grade)); numW = Mathf.Max(numW, W(k.Numbers)); }
        float lvW = W("50");
        float x0 = 18, xGrade = x0 + nameW + 6, xLv = xGrade + gradeW + 6, xBar = xLv + lvW + 6, right = 12 + columnW - 4;
        float barW = Mathf.Max(24, right - numW - 6 - xBar);
        for (int j = 0; j < Skills.Count; j++)
        {
            var k = Skills[j];
            int idx = Lines.Count + j;
            float y = top + j * SkillH;
            LineRects[idx] = new Rect2(12, y, columnW, SkillH - 1);
            if (idx == sel) DrawRect(LineRects[idx], SelBack);
            float baseY = y + 9;
            DrawString(font, new Vector2(x0, baseY), k.Name, HorizontalAlignment.Left, -1, fs, Ink);
            DrawString(font, new Vector2(xGrade, baseY), k.Grade, HorizontalAlignment.Left, -1, fs, Jade);
            DrawString(font, new Vector2(xLv, baseY), k.Level.ToString(), HorizontalAlignment.Right, lvW, fs, Ink);
            var bar = new Rect2(xBar, y + 3, barW, 6);
            DrawRect(bar, new Color(Ink2, 0.25f));
            float f = k.Max ? 1 : k.Need > 0 ? Mathf.Clamp(k.Have / k.Need, 0, 1) : 0;
            if (f > 0) DrawRect(new Rect2(bar.Position, new Vector2(Mathf.Max(1, Mathf.Round(barW * f)), bar.Size.Y)), Jade);
            DrawRect(bar, Ink2, false, 1);
            DrawString(font, new Vector2(right - numW, baseY), k.Numbers, HorizontalAlignment.Right, numW, fs, Ink2);
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        var font = ThemeDB.FallbackFont;
        DrawRect(new Rect2(-6, -8, Size.X + 12, 8), MapView.Roller); DrawRect(new Rect2(-6, Size.Y, Size.X + 12, 8), MapView.Roller);
        DrawRect(new Rect2(-6, -7, Size.X + 12, 2), MapView.RollerHi); DrawRect(new Rect2(-6, Size.Y + 1, Size.X + 12, 2), MapView.RollerHi);
        DrawRect(new Rect2(Vector2.Zero, Size), MapView.Paper);
        DrawRect(new Rect2(0, 0, Size.X, 3), MapView.PaperEdge); DrawRect(new Rect2(0, Size.Y - 3, Size.X, 3), MapView.PaperEdge);
        DrawRect(new Rect2(0, 0, 3, Size.Y), MapView.PaperEdge); DrawRect(new Rect2(Size.X - 3, 0, 3, Size.Y), MapView.PaperEdge);
        DrawString(font, new Vector2(12, 17), Title, HorizontalAlignment.Left, -1, UiFont.Title, Ink);
        DrawString(font, new Vector2(12, 17), $"Pontos livres: {Points}", HorizontalAlignment.Right, Size.X - 24, UiFont.Px(11), Points > 0 ? Jade : Ink2);
        DrawString(font, new Vector2(12, 31), Header, HorizontalAlignment.Left, Size.X - 24, UiFont.Px(9), Ink2);
        DrawRect(new Rect2(12, 36, Size.X - 24, 1), Ink2);
        int sel = GetSelected();
        _drawnSelected = sel;
        PlusRects.Clear(); LineRects.Clear();
        for (int i = 0; i < Lines.Count; i++)
        {
            var l = Lines[i];
            float y = 44 + i * LineH;
            float columnW = ColumnWidth;
            LineRects[i] = new Rect2(12, y, columnW, LineH - 2);
            if (i == sel) DrawRect(LineRects[i], SelBack);
            DrawString(font, new Vector2(18, y + 12), l.Short, HorizontalAlignment.Left, -1, UiFont.Px(10), Ink);
            DrawString(font, new Vector2(48, y + 12), l.Value.ToString(), HorizontalAlignment.Left, -1, UiFont.Px(10), Ink);
            // T18c: the pieces' bonus beside the permanent value ("3 (+2)"), in jade; the long name moves right to make room
            float longX = 66;
            if (l.Bonus > 0) { DrawString(font, new Vector2(62, y + 12), $"(+{l.Bonus})", HorizontalAlignment.Left, -1, UiFont.Px(9), Jade); longX = 92; }
            DrawString(font, new Vector2(longX, y + 12), l.Long, HorizontalAlignment.Left, Mathf.Max(0, columnW - 18 - longX), UiFont.Px(9), Ink2);
            var p = ResponsivePlusRect(i); PlusRects[i] = p;
            DrawRect(p, Points > 0 ? (i == sel ? Jade : Ink2) : new Color(Ink2, 0.3f));
            DrawString(font, new Vector2(p.Position.X, p.Position.Y + 12), "+", HorizontalAlignment.Center, p.Size.X, UiFont.Px(12), Points > 0 ? MapView.Paper : new Color(MapView.Paper, 0.6f));
        }
        DrawSkills(font, sel);
        // the preview of the selected line (first block of the detail) and the realm (after the blank line), on the right
        float px = 12 + ColumnWidth + 12, pw = Size.X - px - 12, py = 44;
        if (pw < 40) return;
        string[] parts = Detail.Split("\n\n", 2);
        DrawRect(new Rect2(px, py, pw, PreviewH), PreviewBack);
        float ly = py + 4;
        foreach (var raw in parts[0].Split('\n'))
            foreach (var line in MapView.Wrap(raw.Trim(), pw - 12, 9))
            {
                if (ly > py + PreviewH - 10) break;
                bool head = ly == py + 4;
                DrawString(font, new Vector2(px + 6, ly + 10), line, HorizontalAlignment.Left, pw - 12, UiFont.Px(head ? 10 : 9), head ? Ink : raw.StartsWith("  ") ? Jade : Ink); ly += head ? 13 : 11;
            }
        if (parts.Length > 1)
        {
            ly = py + PreviewH + 6;
            foreach (var raw in parts[1].Split('\n'))
                foreach (var line in MapView.Wrap(raw, pw - 4, 8))
                {
                    if (ly > Size.Y - 22) break;
                    DrawString(font, new Vector2(px + 2, ly + 8), line, HorizontalAlignment.Left, pw - 4, UiFont.Px(8), Ink2); ly += 10;
                }
        }
        DrawString(font, new Vector2(12, Size.Y - 7), Bindings.F("[move_up]/[move_down] ou mouse: atributo ou ofício · [use], Enter ou clique no +: gastar 1 ponto · [sheet] fechar"), HorizontalAlignment.Left, Size.X - 24, UiFont.Px(8), Ink2);
    }
}
