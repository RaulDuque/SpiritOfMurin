using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>A group of animals driven by one node (a deer herd, a wolf pack): it moves to the block where its animals are.</summary>
public interface IRoamingGroup
{
    /// <summary>Where its living animals are now.</summary>
    Vector2 Center { get; }
}

/// <summary>
/// A pack of Lobos da Planície at the Encosta Cinzenta (T08f). It lays its wolves round its den (5–9, the alpha and the
/// coats fixed by the seed and the place), drives them with the <see cref="WolfPackBrain"/> (rest and patrol → the alert and
/// the alpha's howl → the ring, feints and bites → the retreat with the alpha last), hunts a deer herd in range at dusk and
/// night (T08e link: the herd sees the wolves as a threat and its stags defend), and keeps what it owns (wolves, carcasses)
/// so leaving and coming back rebuilds it the same: same members, same Alfa Carmesim, the dead ones as carcasses.
/// The drawing is <c>src/Elements/Fauna/LoboArt.cs</c>; the numbers <c>assets/data/plains/plains_lobo.json</c>.
/// </summary>
public partial class WolfPack : Node2D, IRoamingGroup
{
    /// <summary>The pack's place id (<c>wolfpack@x,y</c>): the unit of the rare draw.</summary>
    public string PackId { get; set; } = "";
    /// <summary>The world.</summary>
    public PlainsWorld World { get; set; } = null!;
    /// <summary>The player.</summary>
    public Player? Target { get; set; }
    /// <summary>The numbers.</summary>
    public WolfSettings Settings { get; set; } = WolfSettings.Current;
    /// <summary>The test map's pack: the alpha is always the Alfa Carmesim.</summary>
    public bool ForceRare { get; set; }

    /// <summary>The behaviour.</summary>
    public WolfPackBrain Brain { get; private set; } = null!;
    /// <summary>The bodies by member index (null when dead).</summary>
    public Wolf?[] Bodies { get; private set; } = Array.Empty<Wolf?>();

    private readonly List<Node> _owned = new();
    private readonly List<WolfPrey> _prey = new();

    /// <summary>A member's id (<c>wolf@x,y#2</c>; #0 is the alpha).</summary>
    public string MemberId(int i) => PackId.Replace("wolfpack@", "wolf@") + "#" + i;
    /// <summary>A carcass of one of its wolves: it goes with the pack when the block unloads.</summary>
    public void Own(Node n) => _owned.Add(n);
    /// <summary>The kind of a member ("wolf" or "wolf_alpha": levels, XP, parts).</summary>
    public static string KindOf(bool alpha) => alpha ? "wolf_alpha" : "wolf";
    /// <summary>The kind of a member, pups included ("wolf_pup", pedido 2026-12-02).</summary>
    public static string KindOf(WolfMember m) => m.Pup ? "wolf_pup" : KindOf(m.Alpha);

    /// <inheritdoc />
    public override void _Ready()
    {
        AddToGroup("packs");
        var prog = World.Progression;
        Brain = new WolfPackBrain(Settings, World.Gen.Seed, PackId, GlobalPosition, m =>
        {
            if (m.Pup) return Settings.PupHealth; // the pups: few hits, no levels
            float hp = m.Alpha ? Settings.HealthAlpha : Settings.HealthWolf;
            string kind = KindOf(m.Alpha);
            if (prog != null && prog.Creatures.TryGetValue(kind, out var def)) hp += def.HealthPerLevel * Mathf.Max(0, World.LevelOf(kind, MemberId(m.Index)) - def.MinLevel);
            return hp * (m.Alpha && (ForceRare || WolfPackBrain.IsRarePack(Settings, World.Gen.Seed, PackId)) ? Settings.RareHealthMult : 1);
        }, ForceRare);
        Bodies = new Wolf?[Brain.Members.Count];
        foreach (var m in Brain.Members)
        {
            string id = MemberId(m.Index), kind = KindOf(m);
            bool rare = m.Alpha && Brain.Crimson;
            if (World.State.CarcassAt(id) is { } dead)
            {
                Brain.SetDead(m.Index);
                var parts = PlainsWorld.PartsOf(kind, rare).FindAll(p => !World.State.IsPartTaken(id, p));
                if (parts.Count > 0) { var c = new Carcass { CreatureId = id, Kind = kind, Rare = rare, Parts = parts, Position = dead, Variant = (int)m.Coat, Name = $"{Safe(id)}_carcass" }; Own(c); World.Objects.CallDeferred(Node.MethodName.AddChild, c); }
                continue;
            }
            var w = new Wolf { CreatureId = id, Pack = this, Index = m.Index, Alpha = m.Alpha, Pup = m.Pup, Coat = m.Coat, Rare = rare, Level = World.LevelOf(kind, id), Position = m.Spot, Name = Safe(id) };
            w.Died += World.Fell;
            Bodies[m.Index] = w; Own(w);
            World.Announce(w);
            World.Objects.CallDeferred(Node.MethodName.AddChild, w);
        }
    }

    private static string Safe(string id) => id.Replace('@', '_').Replace(',', '_').Replace('#', '_');

    /// <inheritdoc />
    public override void _ExitTree()
    {
        foreach (var wolf in Bodies)
            if (wolf != null && IsInstanceValid(wolf)) wolf.Died -= World.Fell;
        foreach (var n in _owned) if (IsInstanceValid(n) && !n.IsQueuedForDeletion()) n.QueueFree();
        _owned.Clear();
    }

    /// <inheritdoc />
    public Vector2 Center => Brain?.Center() ?? GlobalPosition;

    /// <summary>True while the pack hunts (the player or its prey): the herd treats its wolves as a threat.</summary>
    public bool Hunting => Brain.Phase is PackPhase.HuntDeer or PackPhase.Hunt or PackPhase.Feed;

    /// <summary>A wolf was hit: the whole pack comes for you (or runs, once beaten).</summary>
    public void Provoke() { if (Target != null) Brain.Provoke(Target.GlobalPosition, ChooseAway); }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        foreach (var m in Brain.Members)
        {
            var b = Bodies[m.Index];
            if (b == null || !IsInstanceValid(b) || b.IsQueuedForDeletion()) { Bodies[m.Index] = null; continue; }
            if (!b.IsInsideTree()) continue;
            m.Pos = b.GlobalPosition;
        }
        Vector2 player = Target?.GlobalPosition ?? new Vector2(1e6f, 1e6f);
        var d = Target?.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        float hour = World.Hour?.Invoke() ?? -1;
        bool canHit = Target != null && Target.Health > 0 && !Target.Invulnerable;
        GatherPrey();
        var steps = Brain.Update(dt, player, d, hour, canHit, _prey, ChooseAway);
        foreach (var m in Brain.Members)
        {
            var w = Bodies[m.Index];
            if (w == null || !w.IsInsideTree()) continue;
            w.Drive(dt, steps[m.Index], m);
            if (steps[m.Index].Bit is { } id) BitePrey(w, m, id);
        }
        UpdateMeal(dt);
    }

    // the prey (pedido 2026-12-02): any animal of prey_kinds inside the hunt territory (while hunting, as far as the leash),
    // at any hour; and the deer of a herd within deer_hunt_range of the den (T08e link: dusk and night, the brain decides)
    private void GatherPrey()
    {
        _prey.Clear();
        float territory = Brain.Phase == PackPhase.HuntDeer ? Settings.LeashRadius : Settings.HuntTerritoryRadius;
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is not IHittable h || n is Wolf || !IsInstanceValid(n) || n is not Node2D body || !h.CanBeHit || !Settings.PreyKinds.Contains(h.Kind)) continue;
            float dist = body.GlobalPosition.DistanceTo(Brain.Home);
            bool inside = dist <= territory;
            bool herd = Settings.DeerHunt && n is Deer && dist <= Settings.DeerHuntRange;
            if (inside || herd) _prey.Add(new WolfPrey(h.CreatureId, body.GlobalPosition, n is Deer { Role: DeerRole.Stag }, inside));
        }
    }

    // a bite on an animal: it is hurt (a kill by the pack gives the player no hunting XP); a kill feeds the pack on its carcass
    private void BitePrey(Wolf w, WolfMember m, string id)
    {
        IHittable? h = null;
        foreach (var node in GetTree().Cached("creatures"))
            if (IsInstanceValid(node) && node is IHittable candidate && node is not Wolf && candidate.CreatureId == id)
            {
                h = candidate;
                break;
            }
        if (h == null || !h.CanBeHit) return;
        var at = ((Node2D)h).GlobalPosition;
        float dmg = (h is Deer ? Settings.DeerBiteDamage : Settings.PreyBiteDamage) * (m.Alpha ? 1.5f : 1);
        World.MarkPredatorKill(id); // in case it dies: no XP for the player, its carcass stays for whoever comes
        var r = h switch
        {
            Deer dr => dr.BittenBy(dmg, w.GlobalPosition),
            IGuarded g => g.ReceiveHitThrough(dmg), // the boar's hide does not turn a bite from the side, and it does not turn on the player
            IDirectionalHit dh => dh.ReceiveHitFrom(dmg, w.GlobalPosition),
            _ => h.ReceiveHit(dmg),
        };
        if (r == HitResult.Killed) Brain.PreyKilled(at, id);
        else World.ClearPredatorKill(id);
    }

    private Carcass? _meal;
    private string? _mealId;
    private float _mealWait;

    // the meal (pedido 2026-12-02): while the pack eats, the carcass loses its parts in proportion; at the end it is consumed
    // (every part marked taken, so it never comes back). If the pack is driven off, what is left stays for the player.
    private void UpdateMeal(float dt)
    {
        string? id = Brain.FeedingOn;
        if (id == null)
        {
            if (_mealId != null && Brain.MealEaten == _mealId) Consume(1); // eaten to the end
            _meal = null; _mealId = null;
            return;
        }
        if (id != _mealId) { _mealId = id; _meal = null; _mealWait = 0; }
        if (_meal == null)
        {
            // the carcass is added deferred: look for it a little; not there at all = gone (taken, or its block unloaded)
            _meal = World.Objects.GetChildren().OfType<Carcass>().FirstOrDefault(c => c.CreatureId == id && !c.IsQueuedForDeletion());
            if (_meal == null) { _mealWait += dt; if (_mealWait > 2) Brain.MealGone(); return; }
        }
        if (!IsInstanceValid(_meal) || _meal.IsQueuedForDeletion() || _meal.Parts.Count == 0) { _meal = null; Brain.MealGone(); return; }
        Consume(Brain.FeedProgress);
    }

    private void Consume(float progress)
    {
        var c = _meal;
        if (c == null || !IsInstanceValid(c) || _mealId == null) return;
        int total = PlainsWorld.PartsOf(c.Kind, c.Rare).Count;
        int keep = progress >= 1 ? 0 : Mathf.CeilToInt(total * (1 - progress));
        while (c.Parts.Count > keep)
        {
            string part = c.Parts[^1];
            World.State.MarkPartTaken(_mealId, part);
            c.Parts.RemoveAt(c.Parts.Count - 1);
        }
        if (c.Parts.Count == 0) { World.Remove(c); _meal = null; }
        else c.QueueRedraw();
    }

    /// <summary>Where to retreat: away from the player on walkable ground (backs off from water).</summary>
    public Vector2 ChooseAway(Vector2 c, Vector2 away)
    {
        Vector2 at = c + away * Settings.RetreatDistance;
        for (int i = 0; i < 16 && !Walkable(at); i++) at -= away * 16;
        return at;
    }

    /// <summary>True on ground a wolf can stand on (everything but deep water), read from the generator.</summary>
    public bool Walkable(Vector2 p) { var t = World.Gen.TileOfPixel(p); return World.Gen.TileAt(t.X, t.Y) != TileKind.Water; }
}

/// <summary>
/// One Lobo da Planície (T08f): a common wolf (black or grey) or the pack's alpha (the Alfa Carmesim when rare), driven by its
/// pack. Focus shows name, level and temper; a bite that reaches you can be parried (U) from the front; it goes round trunks
/// and rocks, through bushes, never into deep water.
/// </summary>
public partial class Wolf : CharacterBody2D, IHittable, IDirectionalHit, IGuarded
{
    /// <summary>The pack.</summary>
    public WolfPack Pack { get; set; } = null!;
    /// <summary>Its index (0 is the alpha).</summary>
    public int Index { get; set; }
    /// <summary>True for the alpha.</summary>
    public bool Alpha { get; set; }
    /// <summary>Its coat.</summary>
    public WolfCoat Coat { get; set; }
    /// <summary>True for the Alfa Carmesim.</summary>
    public bool Rare { get; set; }
    /// <summary>True for a pup (pedido 2026-12-02): by the den, never fights, small.</summary>
    public bool Pup { get; set; }
    /// <summary>Raised when its bite reaches the player (not parried).</summary>
    public event Action<Wolf>? BitPlayer;
    /// <summary>Raised when its bite was parried.</summary>
    public event Action<Wolf>? WasParried;

    private float _t, _flash;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => Pup ? Pack.Settings.BodyRadiusPup : Alpha ? Pack.Settings.BodyRadiusAlpha : Pack.Settings.BodyRadiusWolf;
    /// <inheritdoc />
    public bool CanBeHit => Member.Alive;
    /// <inheritdoc />
    public string Kind => Pup ? "wolf_pup" : WolfPack.KindOf(Alpha);
    /// <inheritdoc />
    public int Level { get; set; } = 5;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Member.Health) - 0.001f);
    /// <inheritdoc />
    public int HealthMax => Mathf.CeilToInt(Member.HealthMax);
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Member.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    /// <summary>Its member in the pack's brain.</summary>
    public WolfMember Member => Pack.Brain.Members[Index];
    /// <summary>The name in the focus line.</summary>
    public string DisplayName => Pup ? "Filhote de Lobo" : Rare ? "Alfa Carmesim" : Alpha ? "Lobo Alfa" : Coat == WolfCoat.Negro ? "Lobo Negro" : "Lobo Cinzento";
    /// <summary>The temper in the focus line (a pack with pups: "Protegendo filhotes").</summary>
    public string Temper => Pup ? "Filhote" : Pack.Brain.HasPups ? "Protegendo filhotes" : Alpha ? "Líder" : "Caçador";
    /// <inheritdoc />
    public bool Guarding => false;
    /// <inheritdoc />
    public bool Threatening => Member.State is WolfState.Tell or WolfState.Lunge or WolfState.Recover;
    /// <inheritdoc />
    public bool BreakGuard(float seconds) => false;
    /// <inheritdoc />
    public HitResult ReceiveHitThrough(float damage) => ReceiveHit(damage);
    /// <summary>True while it is in the ring round its target (its prints cross the ring's arc).</summary>
    public bool Circling => Member.State is WolfState.Circle or WolfState.Feint or WolfState.Tell;

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 4; CollisionMask = 1 | PlainsWorld.WaterLayer;
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Pup ? 3 : Alpha ? 5 : 4 } });
        AddToGroup("creatures"); AddToGroup("wolves");
        _t = Index * 0.41f;
        _passada = Mathf.PosMod(Index * .382f, 1);
    }

    /// <summary>Moves it for its pack's step this frame; a bite that reaches the player hurts unless parried.</summary>
    public void Drive(float dt, WolfPackBrain.Step step, WolfMember m)
    {
        // Só apresentação. A passada acompanha o deslocamento efetivo após Steer.
        if (_estadoVisual == WolfState.Rest && m.State != WolfState.Rest) _levantou = _t;
        _estadoVisual = m.State;
        var inicioVisual = GlobalPosition;
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        if (!m.Alive) return;
        if (m.State == WolfState.Lunge)
        {
            Velocity = step.Velocity;
            var col = MoveAndCollide(Velocity * dt);
            if (col != null) Pack.Brain.Parried(Index); // a trunk stops the lunge: it is off balance
        }
        else
        {
            Velocity = Steer(step.Velocity);
            MoveAndSlide();
        }
        if (step.HitPlayer && Pack.Target is { } target)
        {
            if (target.TryParry(GlobalPosition))
            {
                Pack.Brain.Parried(Index);
                MoveAndCollide(-m.Facing * Pack.Settings.ParryPush);
                WasParried?.Invoke(this);
            }
            else
            {
                var def = Pack.World.Progression != null && Pack.World.Progression.Creatures.TryGetValue(Kind, out var d) ? d : null;
                float dmg = Pack.Brain.BiteDamage(m) + (def == null ? 0 : Mathf.Floor(def.DamagePerLevel * Mathf.Max(0, Level - def.MinLevel)));
                if (target.TakeDamage(dmg, GlobalPosition - m.Facing * 10)) BitPlayer?.Invoke(this);
            }
        }
        var deltaVisual = GlobalPosition - inicioVisual;
        float percurso = deltaVisual.Length();
        float velocidade = percurso / Mathf.Max(.001f,dt);
        _avancou = velocidade > 2;
        if (m.State is WolfState.Lunge or WolfState.Recover or WolfState.Tell or WolfState.Feint)
        {
            // Attack travel and parry push are not running strides.
            _freio = _ritmo = 0;
        }
        else
        {
            _freio = Mathf.Max(_freio-dt*5, Mathf.Clamp((_ritmo-velocidade)/85,0,1));
            _ritmo = Mathf.MoveToward(_ritmo,velocidade,dt*540);
        }
        bool livre = m.State is WolfState.Patrol or WolfState.Chase or WolfState.Return or WolfState.Feed or WolfState.Sniff;
        Vector2 alvo = livre && _avancou ? deltaVisual.Normalized() : m.Facing;
        if (_curso == Vector2.Zero || !livre) _curso = alvo;
        float giro = _curso.AngleTo(alvo);
        _curva = Mathf.Lerp(_curva,Mathf.Clamp(giro*2,-1,1),Mathf.Min(1,dt*7));
        _curso = _curso.Rotated(Mathf.Clamp(giro,-10*dt,10*dt));
        if (_avancou && (livre || m.State is WolfState.Circle or WolfState.Retreat))
        {
            var forma = Pack.Settings.Shape.ToForma().OuPadrao();
            float escala = Alpha ? forma.Alfa : Pup ? forma.Filhote : 1;
            _passada = Mathf.PosMod(_passada + percurso / Mathf.Max(1, LoboArt.Ciclo(_ritmo)*escala),1);
        }
        this.RedrawIfOnScreen();
    }

    private Vector2 Steer(Vector2 v)
    {
        if (v.LengthSquared() < 1) return v;
        if (Free(v.Normalized() * 12)) return v;
        int side = (Index & 1) == 0 ? 1 : -1;
        for (int deg = 30; deg <= 120; deg += 30)
            for (int turn = 0; turn < 2; turn++)
            {
                var w = v.Rotated(Mathf.DegToRad(deg * (turn == 0 ? side : -side)));
                if (Free(w.Normalized() * 12)) return w;
            }
        return Vector2.Zero;
    }

    private bool Free(Vector2 probe) => !TestMove(GlobalTransform, probe) && Pack.Walkable(GlobalPosition + probe);

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage) => ReceiveHitFrom(damage, GlobalPosition - Member.Facing * 10);

    /// <inheritdoc />
    public HitResult ReceiveHitFrom(float damage, Vector2 from)
    {
        var r = Pack.Brain.TakeHit(Index, damage, from);
        if (r == HitResult.Killed) { Pack.Provoke(); Died?.Invoke(this, GlobalPosition); }
        else if (r == HitResult.Damaged) { _flash = 0.25f; Pack.Provoke(); }
        return r;
    }

    private Vector2 _curso;
    private float _ritmo, _curva, _freio;
    private bool _avancou;
    private int _ladoVisual = 1;
    private WolfState? _estadoVisual;
    private float _levantou = -1, _passada;

    public LoboPose Pose()
    {
        var m = Member;
        var vista = _curso == Vector2.Zero ? m.Facing : _curso;
        if (Mathf.Abs(vista.X) > .14f) _ladoVisual = vista.X < 0 ? -1 : 1;
        var pose = PoseOf(Alpha, Coat, Rare, m.State, vista, _t, _avancou,
            _flash, m.StateTime, Pack.Settings, Pup, m.Travel, m.ExtraRecover);
        pose.Lado = _ladoVisual;
        pose.Passada = _passada;
        pose.Ritmo = _ritmo;
        pose.Curva = _curva;
        pose.Freio = _freio;
        if (!_avancou && pose.Fase is LoboFase.Correndo or LoboFase.Andando) pose.Fase = LoboFase.Alerta;
        if (m.State is WolfState.Patrol or WolfState.Sniff or WolfState.Alert or WolfState.Return)
            pose.Despertar = Mathf.Clamp(1 - (_t - _levantou) / .22f, 0, 1);
        pose.Recorte = SceneLight.Live && (SceneLight.Daylight < .6f || SceneLight.Rain > .45f);
        return pose;
    }

    /// <summary>
    /// The drawing's pose for a wolf and a state (also the Inspeção's and the test map's). A pup's play runs are drawn running.
    /// Atelier 05: the pose follows the brain's instants — the weight sinks onto the hocks until the aim locks
    /// (<c>tell_track_fraction</c>), the leap's progress is the distance run (<paramref name="travel"/>, or the seconds when
    /// it is not known), and the recovery's lasts <c>recover_seconds</c> plus the extra a parry or a hit added (<paramref name="extra"/>).
    /// </summary>
    public static LoboPose PoseOf(bool alpha, WolfCoat coat, bool rare, WolfState st, Vector2 facing, float t, bool moving, float flash, float stateTime, WolfSettings s, bool pup = false, float travel = -1, float extra = 0) => new()
    {
        Papel = pup ? LoboPapel.Filhote : alpha ? LoboPapel.Alfa : LoboPapel.Comum,
        Pelagem = coat == WolfCoat.Cinza ? LoboPelagem.Cinza : LoboPelagem.Negro,
        Fase = st switch
        {
            WolfState.Rest => LoboFase.Deitado,
            WolfState.Patrol when pup => LoboFase.Correndo,
            WolfState.Patrol or WolfState.Return => LoboFase.Andando,
            WolfState.Sniff => moving ? LoboFase.Andando : LoboFase.Farejando,
            WolfState.Alert => LoboFase.Alerta,
            WolfState.Howl => LoboFase.Uivando,
            WolfState.Chase => LoboFase.Correndo,
            WolfState.Circle => moving ? LoboFase.Cercando : LoboFase.Alerta,
            WolfState.Feint => LoboFase.Cercando,
            WolfState.Tell => LoboFase.Agachado,
            WolfState.Lunge => LoboFase.Bote,
            WolfState.Recover => LoboFase.Recuperando,
            WolfState.Retreat => moving ? LoboFase.Recuando : LoboFase.Alerta,
            WolfState.Cover => LoboFase.Alerta,
            WolfState.Feed => moving ? LoboFase.Correndo : LoboFase.Comendo,
            WolfState.Dead => LoboFase.Morto,
            _ => LoboFase.Alerta,
        },
        Lado = facing.X < 0 ? -1 : 1, T = t, Carmesim = rare, Flash = flash, Marca = FaunaSettings.Current.ThreatMark,
        Aviso = st == WolfState.Tell ? Mathf.Clamp(stateTime / Mathf.Max(0.05f, s.TellSeconds), 0, 1) : 0,
        Vista = Mathf.Abs(facing.Y) < .38f ? 0 : (facing.Y < 0 ? -1 : 1) * (Mathf.Abs(facing.X) < .38f ? 2 : 1),
        Finta = st == WolfState.Feint,
        Cobertura = st == WolfState.Cover,
        Farejo = st == WolfState.Sniff && moving,
        Trava = s.TellTrackFraction,
        Progresso = st switch
        {
            WolfState.Feint => Mathf.Clamp(stateTime / Mathf.Max(.05f, s.FeintSeconds), 0, 1),
            WolfState.Howl => Mathf.Clamp(stateTime / Mathf.Max(.05f, s.HowlSeconds), 0, 1),
            WolfState.Lunge => travel >= 0 ? Mathf.Clamp(travel / Mathf.Max(1, s.LungeDistance), 0, 1) : LoboArt.ProgressoBote(stateTime, s.LungeDistance, s.LungeSpeed),
            WolfState.Recover => Mathf.Clamp(stateTime / Mathf.Max(0.05f, s.RecoverSeconds + extra), 0, 1),
            _ => 0,
        },
        Forma = s.Shape.ToForma(),
    };

    /// <inheritdoc />
    public override void _Draw()
    {
        var m = Member;
        if (SpiritOfMurin.Game.Assist.Areas) DrawAssist(m);
        LoboArt.Draw(this, Pose());
    }

    // the assist mode: the bite's line (dashed in the warning, solid in the lunge), the open arc in the recovery
    private void DrawAssist(WolfMember m)
    {
        var s = Pack.Settings;
        if (m.State == WolfState.Tell)
        {
            var pts = SpiritOfMurin.Game.Assist.Corridor(Vector2.Zero, m.Facing, s.LungeDistance, s.BiteRadius);
            for (int i = 0; i < 4; i++) SpiritOfMurin.Game.Assist.Line(this, pts[i], pts[(i + 1) % 4], new Color(SpiritOfMurin.Game.Assist.ThreatC, 0.9f), 1, 4);
        }
        else if (m.State == WolfState.Lunge)
            DrawColoredPolygon(SpiritOfMurin.Game.Assist.Corridor(Vector2.Zero, m.Facing, Mathf.Max(6, s.LungeDistance - m.Travel), s.BiteRadius), new Color(SpiritOfMurin.Game.Assist.ThreatC, 0.45f));
        else if (m.State == WolfState.Recover)
            SpiritOfMurin.Game.Assist.Arc(this, Vector2.Zero, 0, Mathf.Pi, 14 + 3 * Mathf.Sin(m.StateTime * 8), new Color(SpiritOfMurin.Game.Assist.OpenC, 0.9f), 2, 4);
    }
}
