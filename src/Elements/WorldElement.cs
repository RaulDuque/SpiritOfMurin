using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// An element standing in the Planície (pedido 14, campaign delivery 5): a tree, a rock, a bamboo clump or a bush,
/// with its data (<see cref="Def"/>), its place id (stable for the seed, the key of its saved state) and its
/// drawing (<see cref="ElementArts"/>). The origin is the foot, so the y-sorted layer draws whoever stands lower in
/// front and the swordsman can pass behind a canopy; only the base collides, and the base changes with the state
/// (standing → the stump or the rubble → nothing), at the same moment as the picture.
/// <list type="bullet">
/// <item>Workable elements take strikes (<see cref="Strike"/>): notches, cracks or cut stalks show the work; the last
/// strike makes it fall or break and raises <see cref="UsedUp"/> once (the region gives the materials).</item>
/// <item>Bushes bend away from the bodies that cross them (<see cref="Movers"/>) and spring back.</item>
/// </list>
/// </summary>
public partial class WorldElement : StaticBody2D
{
    /// <summary>The element's data.</summary>
    public ElementDef Def { get; set; } = new();
    /// <summary>Stable id of this place (the world feature id), the key of its state in the journey.</summary>
    public string PlaceId { get; set; } = "";
    /// <summary>Seeded number for the small visual differences.</summary>
    public int Variation { get; set; }
    /// <summary>Work done so far (strikes of power 1).</summary>
    public float Work { get => _work; set { _work = value; _dirty = true; } }
    private float _work;
    /// <summary>Now: standing, falling (or breaking), used up.</summary>
    public ElementState State { get; private set; }
    /// <summary>The bodies that bend a bush when they pass (the region sets it: the swordsman and the animals).</summary>
    public Func<IEnumerable<CharacterBody2D>>? Movers { get; set; }
    /// <summary>Raised once, by the strike that uses the element up.</summary>
    public event Action<WorldElement>? UsedUp;

    /// <summary>How long the fall or the break lasts (s).</summary>
    public float FallSeconds => Def.Family switch { "arvore" => 0.9f, "bambu" => BambuArt.FallSeconds, _ => 0.45f };

    /// <summary>The bend a passing body gives a bush now (px), for checks and the drawing.</summary>
    public Vector2 Bend => _bend;
    /// <summary>The largest bend this bush has had (checks).</summary>
    public float MaxBend { get; private set; }

    private float _time, _fallT, _flash, _sinceHit = 99, _fallSide = 1;
    // desempenho (P2): o que a vista já viu, quando se redesenhou pela última vez e se há desenho por fazer
    private bool _seen, _seenKnown, _dirty = true, _barShown, _wasMoving, _animated, _asleep;
    internal int Densidade;
    internal int Porte = 100, PerfilCopa;
    internal float EscalaArvore => Characters.Visual.EstiloNatureza.Codigo ? Porte * .01f : 1f;
    internal float LarguraTronco => 1 + (EscalaArvore - 1) * .55f;
    internal int PerfilPedra = -1;
    private float _proximaLuz;
    private int _ultimaLuz;
    internal VisibilidadeCopa? Copa;
    internal int Silhueta = -1;

    private float _sinceDraw;
    private Vector2 _bend, _bendVel, _rustleDir = Vector2.Right;
    private float _rustle;
    private CollisionShape2D? _shape;

    /// <summary>T08d: seconds left of the rustle a passing body gives a bush (the quiver and the leaves; 0 = none).</summary>
    public float Rustle => _rustle;

    /// <summary>T08d: how long a bush keeps rustling after a body crosses it, and how fast and wide its leaves quiver.</summary>
    public const float RustleSeconds = 0.45f, QuiverSpeed = 45f, QuiverPx = 1.5f;

    /// <summary>Spring of the bush leaves: stiffness and damping.</summary>
    public const float BendStiffness = 60f, BendDamping = 9f;

    /// <summary>Desempenho (P2): onde o pé está no mundo, lido uma vez (o elemento não anda); os filtros de vista e de sono usam isto em vez de pedir ao motor.</summary>
    public Vector2 Foot { get; private set; }

    /// <summary>A cada quantos quadros a vista é conferida (cada elemento no seu quadro, pela <see cref="Variation"/>).</summary>
    public const int SeenEvery = 4;
    /// <summary>O intervalo mínimo (s) entre dois desenhos de um elemento que só balança (cerca de 20 Hz).</summary>
    public const float RedrawEvery = 0.045f;

    // Shift+F4: the standing ones are not redrawn on their own, so each redraws once when the nature style changes
    private void OnStyleChanged() { if (IsInsideTree()) QueueRedraw(); }

    /// <inheritdoc />
    public override void _EnterTree() => SpiritOfMurin.Characters.Visual.EstiloNatureza.Mudou += OnStyleChanged;

    /// <inheritdoc />
    public override void _ExitTree() => SpiritOfMurin.Characters.Visual.EstiloNatureza.Mudou -= OnStyleChanged;

    /// <inheritdoc />
    public override void _Ready()
    {
        AddToGroup("elements");
        if (Def.Family == "arvore") Copa ??= new VisibilidadeCopa(GetParent()?.GetNodeOrNull<Node2D>("Player"));
        State = Def.Workable && Work >= Def.Toughness ? ElementState.Depleted : ElementState.Standing;
        _time = Variation * 0.37f;
        Foot = GlobalPosition;
        // a pedra comum não balança nem brilha: parada, o desenho feito basta (só muda quando é golpeada)
        _animated = Def.Family != "rocha" || Def.Veined;
        _sinceDraw = (uint)Variation % 5 * 0.01f; // os desenhos parados não caem todos no mesmo quadro
        UpdateShape();
    }

    /// <summary>The base that collides for the current state.</summary>
    private void UpdateShape()
    {
        float hw = State == ElementState.Standing ? Def.BaseHalfWidth : Def.DepletedHalfWidth;
        float h = State == ElementState.Standing ? Def.BaseHeight : Def.DepletedHeight;
        if (hw <= 0 || h <= 0) { _shape?.QueueFree(); _shape = null; return; }
        if (_shape == null) { _shape = new CollisionShape2D(); AddChild(_shape); }
        _shape.Shape = new RectangleShape2D { Size = new Vector2(hw * 2, h) };
        _shape.Position = new Vector2(0, -h / 2);
    }

    /// <summary>The colliding base now: half width and height (0 when nothing collides).</summary>
    public (float HalfWidth, float Height) BaseNow => _shape?.Shape is RectangleShape2D r ? (r.Size.X / 2, r.Size.Y) : (0, 0);

    /// <summary>
    /// A strike of a tool of <paramref name="toolKind"/> and <paramref name="power"/>, from <paramref name="from"/>
    /// (the striker's position: the tree falls away from it). Returns what happened.
    /// </summary>
    public WorkResult Strike(string toolKind, float power, Vector2 from)
    {
        if (State != ElementState.Standing) return WorkResult.AlreadyDepleted;
        var (result, work) = ResourceRules.Strike(Def, Work, toolKind, power);
        if (result is WorkResult.Worked or WorkResult.Depleted)
        {
            Work = work; _flash = 1; _sinceHit = 0;
            _fallSide = from.X <= GlobalPosition.X ? 1 : -1;
            if (result == WorkResult.Depleted)
            {
                State = ElementState.Falling; _fallT = 0;
                UpdateShape(); // the stump's base from now on: the canopy no longer blocks
                UsedUp?.Invoke(this);
            }
        }
        Wake();
        QueueRedraw();
        return result;
    }

    /// <summary>Desempenho (P2): nada em andamento (queda, clarão, folhas, mola, barra) — só então o elemento longe da vista pode dormir.</summary>
    public bool Settled => State != ElementState.Falling && _flash <= 0 && _rustle <= 0 && _sinceHit >= BarSeconds
        && _bend.LengthSquared() < 0.0004f && _bendVel.LengthSquared() < 0.0004f;

    /// <summary>Desempenho (P2): longe da câmera o elemento para de processar; <see cref="Sweep"/> o acorda ao se aproximar.</summary>
    public void Wake()
    {
        if (!_asleep) return;
        _asleep = false; _seenKnown = false;
        SetProcess(true);
    }

    private void Sleep()
    {
        if (_asleep) return;
        _asleep = true;
        SetProcess(false);
    }

    /// <summary>
    /// Desempenho (P2): põe para dormir o elemento parado fora de <paramref name="keep"/> (coordenadas do mundo) e acorda o que
    /// voltou a ele. Cada chamada olha um sexto da lista (<paramref name="frame"/> escolhe qual), então cada elemento é conferido
    /// umas 10 vezes por segundo, só com contas (sem pedir nada ao motor).
    /// </summary>
    public static void Sweep(IReadOnlyList<Node> elements, Rect2 keep, ulong frame)
    {
        const int slots = 6;
        for (int i = (int)(frame % slots); i < elements.Count; i += slots)
        {
            if (elements[i] is not WorldElement e || !GodotObject.IsInstanceValid(e)) continue;
            if (keep.HasPoint(e.Foot)) e.Wake();
            else if (e.Settled) e.Sleep();
        }
    }

    // desempenho (2026-12-01, P2): longe da tela o elemento não se redesenha nem lê quem passa; volta ao entrar na vista
    private void Redraw() { QueueRedraw(); _sinceDraw = 0; _dirty = false; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _time += dt; _sinceHit += dt; _sinceDraw += dt;
        _flash = Mathf.Max(0, _flash - dt * 6);
        if (State == ElementState.Falling)
        {
            _fallT += dt / FallSeconds;
            if (_fallT >= 1) { State = ElementState.Depleted; UpdateShape(); _dirty = true; } // one last drawing: the stump
        }
        // a vista é conferida de 4 em 4 quadros (cada elemento no seu, pela Variation): as margens de 96 a 140 px cobrem o passo
        if (!_seenKnown || (Engine.GetProcessFrames() + (uint)Variation) % SeenEvery == 0)
        {
            bool now = Copa != null
                ? this.RectOnScreen(new Rect2(-185,-190,370,230), 32)
                : this.OnScreen();
            if (now && !_seen) _dirty = true; // entrou na vista: um desenho novo
            _seen = now; _seenKnown = true;
        }
        if (!_seen)
        {
            // fora da vista a mola não anda: ao voltar o arbusto está em repouso (e o elemento pode dormir longe)
            _bend = _bendVel = Vector2.Zero; _rustle = 0; _wasMoving = false;
            return;
        }
        Copa?.Atualizar(dt);
        if (!_animated && SpiritOfMurin.Characters.Visual.EstiloNatureza.Codigo && State == ElementState.Standing && (_proximaLuz -= dt) <= 0)
        {
            _proximaLuz = .24f;
            var (lado, calor) = VolumeKit.Luz(this);
            int luz = lado * 100 + Mathf.RoundToInt(calor * 8) * 10 + Mathf.RoundToInt(Afloramento.Chuva * 6);
            if (_ultimaLuz != luz) { _ultimaLuz = luz; _dirty = true; }
        }
        if (Def.ContactRadius > 0) UpdateBend(dt);

        // o que se move de verdade (queda, clarão, mola, folhas) é desenhado todo quadro; o balanço parado, a uns 20 Hz;
        // a pedra comum parada não é desenhada de novo; a barra de trabalho tem o seu último desenho quando some
        bool moving = State == ElementState.Falling || _flash > 0 || _rustle > 0
            || _bend.LengthSquared() >= 0.0004f || _bendVel.LengthSquared() >= 0.0004f;
        bool bar = State == ElementState.Standing && Def.Workable && Work > 0 && _sinceHit < BarSeconds;
        bool barEnded = _barShown && !bar;
        _barShown = bar;
        bool wasMoving = _wasMoving;
        _wasMoving = moving;
        bool swaying = State == ElementState.Standing ? _animated : Def.Family == "arbusto";
        if (moving || wasMoving || barEnded || _dirty) Redraw();
        else if ((swaying || bar) && _sinceDraw >= RedrawEvery) Redraw();
    }

    // desempenho (H1, 2026-12-12): quem passa é lido UMA vez por quadro para todos os arbustos da mesma fonte (a mesma
    // função de uma mesma região), em vez de cada arbusto percorrer o jogador e todas as criaturas e pedir ao motor posição
    // e velocidade de cada uma. A amostra guarda só valores (posição e velocidade), nunca os nós: um bicho que some não
    // fica preso aqui. Só entram os corpos em movimento (parados nunca dobravam folhas). Fonte que não é um objeto do
    // Godot (um lambda) não é compartilhada: é lida na hora, como antes.
    private static readonly List<(Vector2 P, Vector2 V)> MoverSample = new(), MoverScratch = new();
    private static ulong _sampleFrame = ulong.MaxValue, _sampleOwner;
    private static System.Reflection.MethodInfo? _sampleMethod;

    /// <summary>Quantas vezes a amostra de quem passa foi lida do motor (conferência estática da economia: 1 por quadro e região).</summary>
    public static ulong MoverSamples { get; private set; }

    private static List<(Vector2 P, Vector2 V)> SampleMovers(Func<IEnumerable<CharacterBody2D>> movers)
    {
        ulong frame = Engine.GetProcessFrames();
        bool shared = movers.Target is GodotObject g && IsInstanceValid(g);
        ulong owner = shared ? ((GodotObject)movers.Target!).GetInstanceId() : 0;
        if (shared && frame == _sampleFrame && owner == _sampleOwner && movers.Method == _sampleMethod) return MoverSample;
        var list = shared ? MoverSample : MoverScratch;
        list.Clear();
        foreach (var b in movers())
            if (IsInstanceValid(b) && b.Velocity.LengthSquared() >= 4) list.Add((b.GlobalPosition, b.Velocity));
        MoverSamples++;
        if (shared) { _sampleFrame = frame; _sampleOwner = owner; _sampleMethod = movers.Method; }
        return list;
    }

    // a bush: the bodies within the radius push the leaves along their way; a spring brings them back
    private void UpdateBend(float dt)
    {
        Vector2 target = Vector2.Zero, at = GlobalPosition; // a posição do arbusto lida uma vez (antes: uma por corpo e por tiro)
        if (Movers != null)
        {
            float r = Def.ContactRadius, r2 = r * r;
            foreach (var (bp, bv) in SampleMovers(Movers))
            {
                Vector2 d = bp - at;
                float d2 = d.LengthSquared();
                if (d2 > r2) continue; // fora do raio: descartado sem raiz quadrada
                float dist = Mathf.Sqrt(d2);
                float k = 1 - dist / r;
                // along the way the body goes, a little away from it
                Vector2 way = bv.Normalized();
                target += (way * 5f + (d2 > 0.01f ? -d.Normalized() * 2f : Vector2.Zero)) * k;
                // T08d: a quick quiver across its way (the wind only sways slowly) and a few leaves thrown its way
                target += new Vector2(-way.Y, way.X) * Mathf.Sin(_time * QuiverSpeed) * QuiverPx * k;
                _rustle = RustleSeconds; _rustleDir = way;
            }
        }
        // T09: the Ki shot passing by pushes the leaves along its way too
        foreach (var p in SpiritOfMurin.Plains.VegetationTouch.Pushes)
        {
            float dist = p.P.DistanceTo(at);
            if (dist > Def.ContactRadius + p.Radius * 0.5f) continue;
            float k = 1 - dist / (Def.ContactRadius + p.Radius * 0.5f);
            target += p.Dir * 5f * p.Strength * k;
            _rustle = RustleSeconds; _rustleDir = p.Dir;
        }
        _rustle = Mathf.Max(0, _rustle - dt);
        target = target.LimitLength(6);
        Vector2 acc = (target - _bend) * BendStiffness - _bendVel * BendDamping;
        _bendVel += acc * dt; _bend += _bendVel * dt;
        MaxBend = Mathf.Max(MaxBend, _bend.Length());
    }

    // T08d: three leaves thrown out along the way the body went, fading — the bush says who went through and where to
    private void DrawRustle()
    {
        float k = 1 - _rustle / RustleSeconds; // 0 → 1
        var leaf = ArbustoArt.Leaf[2];
        for (int i = 0; i < 3; i++)
        {
            Vector2 at = new Vector2((i - 1) * 4, -14 + i * 3) + _rustleDir * (6 + k * 10 + i * 2) + new Vector2(0, k * 5);
            DrawRect(new Rect2(Mathf.Round(at.X), Mathf.Round(at.Y), 1, 1), new Color(leaf, 1 - k));
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Copa != null) Copa.Cobertura = 0;
        var pose = new ElementPose
        {
            Variation = Variation, Time = _time, Wind = Plains.Wind.At(GlobalPosition) * Plains.Wind.Dir.X, Progress = ResourceRules.Progress(Def, Work),
            State = State, FallT = Mathf.Clamp(_fallT, 0, 1), FallSide = _fallSide, Bend = _bend, Flash = _flash, SinceHit = _sinceHit,
        };
        ElementArts.Get(Def.Art).Draw(this, Def, pose);
        if (Def.Family == "rocha" && _flash > 0)
        {
            float q = 1 - _flash;
            for (int i = 0; i < 5; i++)
                VolumeKit.Pixel(this, (i - 2) * (1 + 6 * q), -9 - q * (15 + i % 3 * 4) + 29 * q * q,
                    i % 2 == 0 ? 0xffdacba6u : 0xff70655cu, _flash, 1 + i % 2);
        }
        if (_rustle > 0) DrawRustle();
        if (State == ElementState.Standing && Def.Workable && Work > 0 && _sinceHit < BarSeconds) DrawProgress(pose.Progress);
    }

    /// <summary>How long (s) the work bar stays after a strike.</summary>
    public const float BarSeconds = 3f;
    /// <summary>Colours of the work bar: frame, empty, done.</summary>
    public static readonly Color BarFrame = new("#16140f"), BarEmpty = new("#3a3428"), BarDone = new("#e6c86a");

    /// <summary>Height (px above the foot) of the work bar: data <c>look.bar_y</c>, else by family.</summary>
    public float BarY => Def.LookF("bar_y", Def.Family switch { "arvore" => 78, "bambu" => 54, _ => 36 });

    // a small bar above the element while it is being worked: how much is done
    private void DrawProgress(float progress)
    {
        float w = 24, y = -BarY, a = Mathf.Clamp((BarSeconds - _sinceHit) / 0.5f, 0, 1);
        DrawRect(new Rect2(-w / 2 - 1, y - 1, w + 2, 5), new Color(BarFrame, a));
        DrawRect(new Rect2(-w / 2, y, w, 3), new Color(BarEmpty, a));
        DrawRect(new Rect2(-w / 2, y, Mathf.Round(w * progress), 3), new Color(BarDone, a));
        // Three dark notches make progress readable by shape as well as by the gold fill.
        for (int i = 1; i < 4; i++)
        {
            float x = -w / 2 + w * i / 4;
            DrawRect(new Rect2(Mathf.Round(x), y - 1, 1, 5), new Color(BarFrame, a));
        }
    }
}
