using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Combat;

/// <summary>
/// A ki shot in flight (the Disparo de Ki, or the Silent Blade Step's wave). It travels straight from
/// the palm until its range runs out or the scene stops it; the scene tests what it touches every
/// frame. Drawn as the prototype's crescent of ki; the lamina version is brighter and leaves sparks.
/// In the "Código" style the crescent is the Powers Artist's cached picture (<see cref="CrescenteKiArt"/>), with the shooter's realm stage on it.
/// </summary>
public partial class KiWave : Node2D
{
    /// <summary>The shot it carries.</summary>
    public Player.KiShot Shot { get; set; }
    /// <summary>Pixels travelled.</summary>
    public float Went { get; private set; }
    /// <summary>Ids already hit (one hit per target).</summary>
    public HashSet<string> HitSet { get; } = new();
    /// <summary>True when it should be removed.</summary>
    public bool Done => Went >= Shot.Range;
    /// <summary>Stops the wave where it is (it hit a wall or a guard).</summary>
    public void Stop() => Went = float.MaxValue;
    /// <summary>The point that touches targets (the wave flies at chest height; this is its foot on the ground).</summary>
    public Vector2 Foot => GlobalPosition + new Vector2(0, 12);

    private readonly List<(Vector2 P, float Life)> _sparks = new();
    private static readonly Color Ki = new("#3fae9e"), KiHi = new("#a6f2e2"), Learn = new("#d4fbf6");

    // the "Código" style: the stage and the jade's conduction of the figure that fired, taken once on the first frame drawn
    private bool _shooterRead;
    private int _stage;
    private bool _conducts;

    /// <summary>Moves the wave one step.</summary>
    public void Advance(float dt)
    {
        Vector2 v = Shot.Dir * Shot.Speed * dt;
        GlobalPosition += v; Went += v.Length();
        if (Shot.Lamina) _sparks.Add((GlobalPosition, 0.3f));
        for (int i = _sparks.Count - 1; i >= 0; i--) { var s = _sparks[i]; s.Life -= dt; if (s.Life <= 0) _sparks.RemoveAt(i); else _sparks[i] = s; }
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float k = 1 - Mathf.Clamp(Went / Mathf.Max(1, Shot.Range), 0, 1) * 0.6f;
        if (EstiloPersonagens.Codigo) { DrawCodigo(k); return; }
        foreach (var (p, life) in _sparks) DrawRect(new Rect2((p - GlobalPosition).Round(), Vector2.One), new Color(KiHi, life / 0.3f));
        float ang = Shot.Dir.Angle();
        int half = Shot.Lamina ? 9 : 7;
        for (int i = -half; i <= half; i++)
        {
            float u = i / (float)half, a = ang + Mathf.Pi / 2;
            float bend = (1 - u * u) * (Shot.Lamina ? 6 : 4);
            Vector2 p = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.7f) * i + Shot.Dir * bend;
            DrawRect(new Rect2(p.Round() - Vector2.One, new Vector2(3, 3)), new Color(Ki, k));
            DrawRect(new Rect2(p.Round(), new Vector2(2, 2)), new Color(Mathf.Abs(u) < 0.5f ? (Shot.Lamina ? Learn : KiHi) : Ki, k));
        }
    }

    // the "Código" style: the lamina's sparks in the palette (only the live ones ask the global budget; a partial grant is spread along the trail),
    // then the cached crescent with the shooter's stage
    private void DrawCodigo(float k)
    {
        if (!_shooterRead) { (_stage, _conducts) = PoderesEstado.DoAtirador(Shot.Origin); _shooterRead = true; }
        int live = _sparks.Count;
        int n = live > 0 ? OrcamentoFagulhas.Pedir(live) : 0;
        for (int j = 0; j < n; j++)
        {
            var (p, life) = _sparks[j * live / n];
            float f = life / 0.3f;
            DrawRect(new Rect2((p - GlobalPosition).Round(), Vector2.One), PaletaPoderes.A(f > 0.5f ? PaletaPoderes.Ki.Luz : PaletaPoderes.Ki.Meio, f));
        }
        CrescenteKiArt.Desenhar(this, Shot.Dir, CrescenteKiArt.Variante(Shot.Lamina, Shot.Charge), _stage, _conducts, Shot.Breaks, k, Went);
    }
}
