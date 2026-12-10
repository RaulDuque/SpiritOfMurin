using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Combat;

/// <summary>
/// A ki shot in flight (the Disparo de Ki, or the Silent Blade Step's wave). It travels straight from
/// the palm until its range runs out or the scene stops it; the scene tests what it touches every
/// frame. Drawn as the prototype's crescent of ki; the lamina version is brighter and leaves sparks.
/// In the "Código" style the crescent is the Powers Artist's cached picture (<see cref="CrescenteKiArt"/>), with the realm's stage on it.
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

    // the lamina's sparks: a fixed ring (no list growing and shrinking each frame)
    private const int SparkCap = 20;
    private const float SparkLife = 0.3f;
    private readonly Vector2[] _sparkAt = new Vector2[SparkCap];
    private readonly float[] _sparkLife = new float[SparkCap];
    private int _sparkNext;

    private static readonly Color Ki = new("#3fae9e"), KiHi = new("#a6f2e2"), Learn = new("#d4fbf6");

    /// <summary>Moves the wave one step.</summary>
    public void Advance(float dt)
    {
        Vector2 v = Shot.Dir * Shot.Speed * dt;
        GlobalPosition += v; Went += v.Length();
        for (int i = 0; i < SparkCap; i++) if (_sparkLife[i] > 0) _sparkLife[i] -= dt;
        if (Shot.Lamina) { _sparkAt[_sparkNext] = GlobalPosition; _sparkLife[_sparkNext] = SparkLife; _sparkNext = (_sparkNext + 1) % SparkCap; }
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float k = 1 - Mathf.Clamp(Went / Mathf.Max(1, Shot.Range), 0, 1) * 0.6f;
        if (EstiloPersonagens.Codigo) { DrawCodigo(k); return; }
        for (int i = 0; i < SparkCap; i++)
            if (_sparkLife[i] > 0) DrawRect(new Rect2((_sparkAt[i] - GlobalPosition).Round(), Vector2.One), new Color(KiHi, _sparkLife[i] / SparkLife));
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

    // the "Código" style: the lamina's sparks in the palette (within the global budget), then the cached crescent with the realm's stage
    private void DrawCodigo(float k)
    {
        if (Shot.Lamina)
        {
            int n = OrcamentoFagulhas.Pedir(SparkCap);
            for (int i = 0, drawn = 0; i < SparkCap && drawn < n; i++)
            {
                if (_sparkLife[i] <= 0) continue;
                float life = _sparkLife[i] / SparkLife;
                DrawRect(new Rect2((_sparkAt[i] - GlobalPosition).Round(), Vector2.One), PaletaPoderes.A(life > 0.5f ? PaletaPoderes.Ki.Luz : PaletaPoderes.Ki.Meio, life));
                drawn++;
            }
        }
        CrescenteKiArt.Desenhar(this, Shot.Dir, CrescenteKiArt.Variante(Shot.Lamina, Shot.Charge), PoderesEstado.EstagioAtivo, PoderesEstado.ConducaoAtiva, Shot.Breaks, k, Went);
    }
}
