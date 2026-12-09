using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Maestria e travessias (atelier 04): one crossing in the world — the gap (a body on <see cref="Player.LedgeLayer"/>, which
/// walking and the Salto Leve do not pass and the side step and the long step glide over, and on the water layer so the
/// animals keep off it), the rock walls that close the high ground, and the drawing (<see cref="TravessiaArt"/>). The rules
/// (falls, practice, the way down, the prize) are the game's: <c>PlainsGame.Mastery.cs</c>. Placed at the crossing's corner.
/// </summary>
public partial class Crossing : Node2D
{
    /// <summary>The data.</summary>
    public CrossingDef Def { get; set; } = new();
    /// <summary>True while the prize is still on the high ground (the glow shows).</summary>
    public bool PrizeThere { get; set; }
    /// <summary>True once the Mestra's footprints were read (they shine a little).</summary>
    public bool PrintsRead { get; set; }

    private float _t;

    /// <summary>The gap in world pixels.</summary>
    public Rect2 GapWorld => Offset(CrossingDef.R(Def.Gap));
    /// <summary>The high ground in world pixels (zero size: none).</summary>
    public Rect2 PlateauWorld => Offset(CrossingDef.R(Def.Plateau));
    /// <summary>The way down in world pixels (zero size: none).</summary>
    public Rect2 DescentWorld => Offset(CrossingDef.R(Def.Descent));
    /// <summary>Where the way down lands, world pixels.</summary>
    public Vector2 DescentToWorld => GlobalPosition + (Def.DescentTo is { Length: 2 } d ? new Vector2(d[0], d[1]) : Vector2.Zero);
    /// <summary>The Mestra's footprints, world pixels.</summary>
    public IEnumerable<Vector2> PrintsWorld => Def.Prints.Where(p => p.Length == 2).Select(p => GlobalPosition + new Vector2(p[0], p[1]));
    /// <summary>The prize's spot (the high ground's centre), world pixels.</summary>
    public Vector2 PrizeWorld => PlateauWorld.GetCenter();

    private Rect2 Offset(Rect2 r) => new(r.Position + GlobalPosition, r.Size);

    /// <inheritdoc />
    public override void _Ready()
    {
        ZIndex = -4;
        var gap = CrossingDef.R(Def.Gap);
        if (gap.Size.X > 0)
        {
            var body = new StaticBody2D { Name = "Vao", CollisionLayer = Player.LedgeLayer | PlainsWorld.WaterLayer, CollisionMask = 0 };
            body.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = gap.Size }, Position = gap.GetCenter() });
            AddChild(body);
        }
        int i = 0;
        foreach (var w in Def.Walls)
        {
            var r = CrossingDef.R(w);
            if (r.Size.X <= 0) continue;
            var body = new StaticBody2D { Name = $"Parede{i++}", CollisionLayer = 1, CollisionMask = 0 };
            body.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = r.Size }, Position = r.GetCenter() });
            AddChild(body);
        }
    }

    // the whole drawing (local px): the corner alone is not enough, the gap and the high ground reach ~300 px from it
    private Rect2 DrawBounds()
    {
        var b = new Rect2(Vector2.Zero, Vector2.Zero);
        void Add(Rect2 r) { if (r.Size.X > 0 || r.Size.Y > 0) b = b.Merge(r); }
        var gap = CrossingDef.R(Def.Gap);
        Add(gap);
        if (gap.Size.X > 0) Add(new Rect2(gap.Position.X - 64, gap.Position.Y + gap.Size.Y * 0.5f - 40, 64, 80)); // the steps and the takeoff ledge
        Add(CrossingDef.R(Def.Plateau));
        Add(CrossingDef.R(Def.Descent));
        foreach (var w in Def.Walls) Add(CrossingDef.R(w));
        foreach (var p in Def.Prints.Concat(Def.Supports).Where(p => p.Length == 2)) b = b.Expand(new Vector2(p[0], p[1]));
        return b.Grow(24); // the shadows, the lips and the Fragmento's glow
    }

    private Rect2? _bounds;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _t += (float)delta;
        _bounds ??= DrawBounds();
        if (this.RectOnScreen(_bounds.Value, 32)) QueueRedraw(); // atelier 02: the shadows follow the light
    }

    /// <summary>Atelier 02: the light at the crossing (the game's sun and fires; neutral in a preview).</summary>
    private TravessiaArt.Luz Light()
    {
        if (!SceneLight.Live) return TravessiaArt.Luz.Neutra;
        var at = GlobalPosition + CrossingDef.R(Def.Gap).GetCenter();
        var (unit, strength) = SceneLight.Shadow(at);
        var (side, _) = SceneLight.LitSide(at);
        return new TravessiaArt.Luz(unit, strength, side);
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        var light = Light();
        var plateau = CrossingDef.R(Def.Plateau);
        if (plateau.Size.X > 0) TravessiaArt.Plato(this, plateau);
        var gap = CrossingDef.R(Def.Gap);
        bool chasm = plateau.Size.X > 0; // the escarpment's gap is a real fall; the ditch has a floor
        if (gap.Size.X > 0)
        {
            if (chasm)
            {
                // this side: stone steps up to the edge, the takeoff ledge where the footprint is
                var up = new Rect2(gap.Position.X - 64, gap.Position.Y + gap.Size.Y * 0.5f - 40, 40, 80);
                TravessiaArt.Degraus(this, up, 4, alongX: true);
                TravessiaArt.Bordo(this, new Rect2(gap.Position.X - 24, gap.Position.Y + gap.Size.Y * 0.5f - 40, 24, 80));
            }
            TravessiaArt.Vao(this, gap, _t, chasm, light);
            if (chasm)
            {
                bool right = plateau.Position.X >= gap.End.X - 1;
                TravessiaArt.SombraNoVao(this, gap, 32, light, altoADireita: right);
                TravessiaArt.BordaAlta(this, right ? new Rect2(gap.End.X, plateau.Position.Y, 6, plateau.Size.Y) : new Rect2(gap.Position.X - 6, plateau.Position.Y, 6, plateau.Size.Y));
            }
        }
        foreach (var w in Def.Walls)
        {
            var r = CrossingDef.R(w);
            if (r.Size.X <= 0) continue;
            if (chasm && r.Position.Y >= plateau.End.Y - 1) TravessiaArt.FaceSul(this, r, light); // the face below the high ground: its height
            else TravessiaArt.Parede(this, r);
        }
        var down = CrossingDef.R(Def.Descent);
        if (down.Size.X > 0) TravessiaArt.Degraus(this, down, 3, alongX: true);
        foreach (var s in Def.Supports.Where(s => s.Length == 2)) TravessiaArt.Apoio(this, new Vector2(s[0], s[1]), light);
        var prints = Def.Prints.Where(p => p.Length == 2).Select(p => new Vector2(p[0], p[1])).ToList();
        if (chasm && prints.Count >= 2 && plateau.HasPoint(prints[^1])) TravessiaArt.Pouso(this, prints[^1], gap.End.X); // where a full step lands
        for (int k = 0; k < prints.Count; k++)
        {
            Vector2 dir = k + 1 < prints.Count ? prints[k + 1] - prints[k] : k > 0 ? prints[k] - prints[k - 1] : Vector2.Right;
            TravessiaArt.PegadaMestra(this, prints[k], dir, PrintsRead);
        }
        if (gap.Size.X > 0) TravessiaArt.Labios(this, gap); // last: the real edges stay readable over any shadow
        if (PrizeThere && plateau.Size.X > 0) TravessiaArt.Fragmento(this, plateau.GetCenter(), _t);
    }
}
