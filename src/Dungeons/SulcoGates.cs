using System;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Dungeons;

/// <summary>
/// T12b — gate 1 of the Masmorra do Sulco: the free-standing directional slab in the deep chamber of the generated cave the
/// seed chose (in place of its grate). E reads it (the riddle goes to the notebook); [ki] on it is a try, and the stone answers
/// with where the light goes (<see cref="Answer"/>); open, it sinks into the floor and E on its steps goes down. Its near face
/// is the one toward the cave (+Y); the far face shows when the swordsman stands behind it. Blocks the way while closed.
/// </summary>
public partial class DirectionalSlab : StaticBody2D, IPlaceUse
{
    /// <summary>True once open (saved in the dungeon's memory: <c>ids.laje</c>).</summary>
    public bool Opened { get; set; }
    /// <summary>True once read.</summary>
    public bool Read { get; set; }
    /// <summary>The swordsman (to tell which face he sees).</summary>
    public Node2D? Viewer { get; set; }
    private float _t, _answer = -1, _open;
    private int _kind;
    private CollisionShape2D? _shape;

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 1; CollisionMask = 0;
        _shape = new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(30, 8) }, Position = new Vector2(0, -3) };
        AddChild(_shape);
        if (Opened) { _open = 1; _shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true); }
    }

    /// <summary>True when a world point is behind the slab (the far face's side) by more than <paramref name="margin"/> px.</summary>
    public bool Behind(Vector2 world, float margin) => world.Y < GlobalPosition.Y - margin;

    /// <summary>Plays an answer: 0 round the rim, 1 over the top, 2 down to the floor (the opening).</summary>
    public void Answer(int kind) { _kind = kind; _answer = 0; }

    /// <summary>Sinks (after the light reached the floor).</summary>
    public void OpenUp() { Opened = true; _shape?.SetDeferred(CollisionShape2D.PropertyName.Disabled, true); }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _t += dt;
        if (_answer >= 0) { _answer += dt / 1.1f; if (_answer > 1.2f) _answer = -1; }
        if (Opened && _open < 1) _open = Mathf.Min(1, _open + dt / 1.6f);
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        bool behind = Viewer != null && IsInstanceValid(Viewer) && Viewer.GlobalPosition.Y < GlobalPosition.Y - 4;
        LajeDirecionalArt.Draw(this, new LajeDirecionalEstado { Verso = behind, Resposta = _answer, Tipo = _kind, Aberta = _open, T = _t });
    }

    /// <inheritdoc />
    public string UseName => Opened ? "degraus da laje" : "laje de pé";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Opened ? Bindings.F("[use] · descer") : Bindings.F("[use] · ler a laje · [ki] dar Ki");
    /// <inheritdoc />
    public float UseReach => 22;
    /// <inheritdoc />
    public bool Usable => true;
}

/// <summary>
/// T12b — gate 2's dial under the light shaft: the disc of light, the five marks and the pillar's shadow at the game's hour
/// (<see cref="Hour"/>). E on the disc is a try: <see cref="Flash"/> plays the stone's answer. The pillar is a separate
/// <see cref="ShadowPillar"/> in the y-sorted layer.
/// </summary>
public partial class ShadowDial : Node2D, IPlaceUse
{
    /// <summary>The numbers.</summary>
    public ShadowGateDef Def { get; set; } = new();
    /// <summary>The game's hour now.</summary>
    public Func<float> Hour { get; set; } = () => 12;
    /// <summary>True once the door opened (the dial stays, quiet).</summary>
    public bool Done { get; set; }
    private float _glow;
    private int _mark = -1;
    private bool _tip;

    /// <summary>The shadow now (angle, length, sun).</summary>
    public (float Angle, float Length, float Day) Shadow() => DungeonLayout.Shadow(Hour(), Def);

    /// <summary>The shadow's tip (world px).</summary>
    public Vector2 TipWorld()
    {
        var s = Shadow();
        return GlobalPosition + DungeonLayout.DialPoint(s.Angle, s.Length);
    }

    /// <summary>The mark the shadow covers now (−1 none, or no sun).</summary>
    public int CoveredMark()
    {
        float h = Hour();
        if (Shadow().Day <= 0.05f) return -1;
        for (int i = 0; i < Def.Marks.Length; i++) if (Mathf.Abs(h - Def.Marks[i]) <= Def.Window) return i;
        return -1;
    }

    /// <summary>Plays a try's answer: the mark lit (−1 none) and whether the shadow's tip shines.</summary>
    public void Flash(int mark, bool tip) { _mark = mark; _tip = tip; _glow = 1; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _glow = Mathf.Max(0, _glow - (float)delta / 1.6f);
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        var s = Shadow();
        var marks = new float[Def.Marks.Length];
        for (int i = 0; i < marks.Length; i++) marks[i] = DungeonLayout.Shadow(Def.Marks[i], Def).Angle;
        RelogioSombraArt.Disco(this, new RelogioSombraEstado
        {
            Angulo = s.Angle, Comprimento = s.Length, Sol = s.Day, Marcas = marks, Raio = Def.DialRadius, RaioMarcas = Def.MarkRadius,
            MarcaAcesa = _glow > 0 ? _mark : -1, Brilho = _glow, Ponta = _tip && _glow > 0,
        });
    }

    /// <inheritdoc />
    public string UseName => "disco de luz";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Done ? "" : Bindings.F("[use] · bater no chão do disco");
    /// <inheritdoc />
    public float UseReach => Def.DialRadius - 8;
    /// <inheritdoc />
    public bool Usable => !Done;
}

/// <summary>T12b: the shadow clock's pillar (it blocks a little and is drawn in the y-sorted layer).</summary>
public partial class ShadowPillar : StaticBody2D
{
    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 1; CollisionMask = 0;
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 5 } });
    }

    /// <inheritdoc />
    public override void _Draw() => RelogioSombraArt.Pilar(this);
}

/// <summary>
/// T12b — gate 2's smooth door across the way out of the light shaft, with one of the five marks carved on it. E reads it (the
/// riddle). It answers each try on the dial (the mark lights, or it trembles) and, opened, slides up into the wall for good.
/// </summary>
public partial class ShadowDoor : StaticBody2D, IPlaceUse
{
    /// <summary>The door's size (px).</summary>
    public Vector2 Size { get; set; } = new(52, 14);
    /// <summary>The mark carved on it (0–4).</summary>
    public int Mark { get; set; } = 2;
    /// <summary>True once open (<c>ids.sombra</c>).</summary>
    public bool Open { get; set; }
    private float _open, _glow, _t;
    private bool _tremble;
    private CollisionShape2D? _shape;

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 1; CollisionMask = 0;
        _shape = new CollisionShape2D { Shape = new RectangleShape2D { Size = Size } };
        AddChild(_shape);
        _open = Open ? 1 : 0;
        if (Open) _shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
    }

    /// <summary>A try's answer on the door: its mark lights (<paramref name="tremble"/> false) or it trembles.</summary>
    public void Flash(bool tremble) { _tremble = tremble; _glow = 1; }

    /// <summary>Opens for good (it slides up into the wall).</summary>
    public void Lift() { Open = true; _glow = 1; _tremble = false; _shape?.SetDeferred(CollisionShape2D.PropertyName.Disabled, true); }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _t += dt; _glow = Mathf.Max(0, _glow - dt / 1.6f);
        if (Open && _open < 1) _open = Mathf.Min(1, _open + dt / 1.4f);
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public override void _Draw() => RelogioSombraArt.Porta(this, Size, Mark, _glow, _tremble, _open, _t);

    /// <inheritdoc />
    public string UseName => "porta lisa";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Open ? "" : Bindings.F("[use] · ler a porta");
    /// <inheritdoc />
    public float UseReach => 16;
    /// <inheritdoc />
    public bool Usable => !Open;
}

/// <summary>
/// T12b — gate 3's groove in the floor (mouth at (0, 0), going up to the round door): it shows how far a Ki shot that came in
/// by the mouth got (<see cref="Light"/>), or a faint flicker when it passed over elsewhere.
/// </summary>
public partial class GrooveFloor : Node2D
{
    /// <summary>The groove's length (px).</summary>
    public float Length { get; set; } = 172;
    /// <summary>True once open (the groove stays faintly lit).</summary>
    public bool Done { get; set; }
    private float _lit, _from, _alpha, _hold;
    private bool _mouth;

    /// <summary>The light as far as <paramref name="lit"/> px (from <paramref name="from"/> px up), held a moment then fading.</summary>
    public void Light(float lit, float from, bool mouth, float alpha = 1)
    {
        _lit = Mathf.Max(_alpha > 0.05f && _from == from ? _lit : 0, lit); _from = from; _mouth = mouth; _alpha = alpha; _hold = 0.6f;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (_hold > 0) _hold -= dt; else _alpha = Mathf.Max(Done ? 0.25f : 0, _alpha - dt / 0.8f);
        if (Done && _alpha <= 0.26f) { _lit = Length; _from = 0; _mouth = true; }
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public override void _Draw() => SulcoKiArt.Draw(this, Length, _from, _lit, _alpha, _mouth, 0);
}

/// <summary>
/// T12b — gate 3's round door at the groove's end. E reads it (the riddle); [ki] with the hand on it lights a palm. When the
/// light runs the whole groove its ring lights and it sinks into the wall for good.
/// </summary>
public partial class GrooveDoor : StaticBody2D, IPlaceUse
{
    /// <summary>The door's size (px).</summary>
    public Vector2 Size { get; set; } = new(52, 14);
    /// <summary>True once open (<c>ids.sulco</c>).</summary>
    public bool Open { get; set; }
    private float _open, _ring;
    private CollisionShape2D? _shape;

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 1; CollisionMask = 0;
        _shape = new CollisionShape2D { Shape = new RectangleShape2D { Size = Size } };
        AddChild(_shape);
        _open = Open ? 1 : 0;
        if (Open) _shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
    }

    /// <summary>Opens for good (its ring lights, it sinks).</summary>
    public void Sink() { Open = true; _ring = 1; _shape?.SetDeferred(CollisionShape2D.PropertyName.Disabled, true); }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (Open && _open < 1) { _open = Mathf.Min(1, _open + dt / 1.2f); }
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public override void _Draw() => SulcoKiArt.Porta(this, Size, _ring, _open);

    /// <inheritdoc />
    public string UseName => "porta redonda";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Open ? "" : Bindings.F("[use] · ler a porta · [ki] mão no sulco");
    /// <inheritdoc />
    public float UseReach => 18;
    /// <inheritdoc />
    public bool Usable => !Open;
}

/// <summary>T12b: the Masmorra do Sulco's floor details drawn once over the rooms: the mosaic landing and the whole flags.</summary>
public partial class SulcoDecor : Node2D
{
    /// <summary>The plan.</summary>
    public DungeonLayout Plan { get; set; } = null!;
    /// <summary>The trap kind of the flags (for their half side).</summary>
    public float FlagHalf { get; set; } = 15;

    /// <inheritdoc />
    public override void _Draw()
    {
        MasmorraArt.Patamar(this, Plan.LandingRect);
        var a = Plan.FlagArea; float f = Plan.FlagSize;
        for (float y = a.Position.Y + f / 2; y < a.End.Y; y += f)
            for (float x = a.Position.X + f / 2; x < a.End.X; x += f)
                DesabaArt.Inteira(this, new Vector2(x, y), FlagHalf);
    }
}
