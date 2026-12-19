using System.Collections.Generic;
using Godot;
using SpiritOfMurin.World;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T15 — how the Cais da Lanterna looks now, shared by its pieces: the lanterns lit (18h30–6h), Tia Lumi's stall open
/// (6h–19h), the forge (0 cold, 1 embers after 21h, 2 Brasa working), whether it is night (windows lit) and the darkness for
/// the lights. The game sets it (<c>PlainsGame.Village.cs</c>); the pieces redraw when it changes.
/// </summary>
public sealed class VillageLook
{
    /// <summary>The lanterns are lit.</summary>
    public bool Lanterns;
    /// <summary>Tia Lumi's awning is stretched.</summary>
    public bool ShopOpen;
    /// <summary>0 cold, 1 embers, 2 working.</summary>
    public int Forge = 2;
    /// <summary>After the stall closes: the homes' windows lit, Brasa a silhouette against the forge.</summary>
    public bool Evening;
    /// <summary>0 day … 1 night (the lights' strength).</summary>
    public float Darkness;
    /// <summary>Seconds, for the hammer and the flicker.</summary>
    public float Time;
    public float Hour;
}

/// <summary>
/// T15 — one tall piece of the village (sorted by its base with the swordsman): a stretch of north or south fence, the gate,
/// a lantern pole, a house, the well, Tia Lumi's stall, Brasa's shed, the forge, the anvil. Its <see cref="Node2D.Position"/>
/// is the piece's left edge at its sort line (local to the village's container); on the east bank the container mirrors it
/// (<see cref="Node2D.Scale"/> −1). The drawing is <see cref="VilarejoArt"/>; the collisions are the container's.
/// </summary>
public partial class VillagePiece : Node2D
{
    /// <summary>The kinds of pieces.</summary>
    public enum PieceKind { FenceH, Gate, Pole, House, Well, Stall, Workshop, Forge, Anvil }

    /// <summary>What it is.</summary>
    public PieceKind Kind { get; set; }
    /// <summary>The drawing's top-left relative to <see cref="Node2D.Position"/>.</summary>
    public Vector2 Art { get; set; }
    /// <summary>Width / height (houses, fences, the gate's opening).</summary>
    public Vector2 Size { get; set; }
    /// <summary>A house: tiled roof.</summary>
    public bool Tiled { get; set; }
    /// <summary>A house: orientation (0 = front/south, 1 = back/north, 2 = side/west).</summary>
    public int Facing { get; set; }
    /// <summary>A house: its window lights in the evening.</summary>
    public bool LitWindow { get; set; }
    public bool FishStall { get; set; }
    public float FenceHeightScale { get; init; } = 1f;
    /// <summary>Optional alternative drawn at this piece’s original ground anchor.</summary>
    public Texture2D? RasterArtwork { get; set; }
    /// <summary>The shared look.</summary>
    public VillageLook Look { get; set; } = new();
    /// <summary>A light this piece carries (a lantern, the forge, a window), set by the game.</summary>
    public PointLight2D? Light { get; set; }

    private (bool, bool, int, bool) _drawn = (false, false, -1, false);

    // generous local bounds of the drawing (the origin, the art from its top-left, the raster's overhang): a wide house or
    // the forge can show while its origin is still past the screen's margin (mirrored on the east bank by the container)
    private Rect2 DrawBounds => new Rect2(Art, new Vector2(Mathf.Max(Size.X, 128), Mathf.Max(Size.Y, 96))).Expand(Vector2.Zero).Grow(48);

    public override void _Ready()
    {
        if (RasterArtwork != null) TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        var now = (Look.Lanterns, Look.ShopOpen, Look.Forge, Look.Evening);
        if ((now != _drawn || Kind == PieceKind.Forge) && this.RectOnScreen(DrawBounds, 0))
        {
            _drawn = now;
            QueueRedraw();
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Kind == PieceKind.FenceH && FenceHeightScale != 1f)
            DrawSetTransform(Vector2.Zero, 0f, new Vector2(1f, FenceHeightScale));
        if (RasterArtwork is { } texture && (Kind != PieceKind.Stall || Look.ShopOpen))
        {
            if (Kind == PieceKind.FenceH) CaisRasterPreviewArt.DrawFence(this, texture);
            else CaisRasterPreviewArt.Draw(this, texture);
            CaisGarden.Facade(this);
            return;
        }

        float x = Art.X, y = Art.Y;
        switch (Kind)
        {
            case PieceKind.FenceH: CercaArt.CercaH(this, x, y, Size.X); break;
            case PieceKind.Gate: PortaoArt.Portao(this, x, y, Size.X); break;
            case PieceKind.Pole: PosteLanternaArt.PosteLanterna(this, x, y, Look.Lanterns); break;
            case PieceKind.House: CasaArt.Casa(this, x, y, Size.X, Size.Y, Tiled, LitWindow && Look.Evening, Facing); break;
            case PieceKind.Well: PocoArt.Poco(this, x, y); break;
            case PieceKind.Stall: BarracaArt.Barraca(this, x, y, Look.ShopOpen, FishStall); break;
            case PieceKind.Workshop: OficinaArt.Oficina(this, x, y); break;
            case PieceKind.Forge: ForjaArt.Forja(this, x, y, Look.Forge); break;
            case PieceKind.Anvil: BigornaArt.Bigorna(this, x, y, Look.Evening && Look.Forge >= 2); break;
        }
        CaisGarden.Facade(this);
    }
}

/// <summary>
/// T15 — the village's ground (under the swordsman): the trodden paths, the dock's planks over the bank and the water, the
/// boat beside it and the west and east fences (seen from above, thin). Local to the fence's corner; mirrored on the east bank.
/// </summary>
public partial class VillageGround : Node2D
{
    /// <summary>The paths (local px).</summary>
    public List<Rect2> Paths { get; } = new();
    public List<Rect2> Avenues { get; } = new();
    public Vector2? WellCourt { get; set; }
    public Rect2 RoadCorner { get; set; }

    public Rect2 Plaza { get; set; }
    public List<Rect2> PenYards { get; } = new();
    public Rect2 Terrace { get; set; }
    public Rect2 WorkshopYard { get; set; }
    /// <summary>The dock (local px): from the fence to past the water's edge.</summary>
    public Rect2 Dock { get; set; }
    public Texture2D? DockPlanks { get; set; }
    public Texture2D? BoatArtwork { get; set; }
    /// <summary>The boat's top-left (local px).</summary>
    public Vector2 Boat { get; set; }
    /// <summary>The side fences: (x, from y, to y) each.</summary>
    public List<Vector3> SideFences { get; } = new();
    public bool RasterFences { get; set; }
    public Texture2D? PlazaArtwork { get; set; }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (WorkshopYard.HasArea()) EspacoPublicoArt.WorkshopYard(this, WorkshopYard);
        foreach (var yard in PenYards)
        {
            CurralChaoArt.Draw(this, yard);
            for (int i=9; i<yard.Size.X-10; i+=19)
                ValeFlora.Sprig(this,yard.Position.X+i,yard.Position.Y+10,7,Colors.White);
        }
        if (Plaza.HasArea()) PedrasDaPracaArt.PedrasDaPraca(this, Plaza);
        if (Avenues.Count > 0) CaminhoArt.RamaisDaVila(this, Paths);
        else CaminhoArt.RedeCaminhos(this, Paths, RoadCorner.HasArea() ? RoadCorner : null);
        if (Terrace.HasArea()) EspacoPublicoArt.Terrace(this, Terrace);
        CalcamentoCaisArt.Draw(this, Avenues, PlazaArtwork == null ? WellCourt : null, RasterFences);
        if (WellCourt is { } center && PlazaArtwork is { } plaza)
            DrawTextureRect(plaza, new Rect2(center - new Vector2(83, 51), new Vector2(166, 108)), false);
        foreach (var f in SideFences)
            if (!RasterFences || !CaisRasterPreviewArt.DrawSideFence(this, f.X, f.Y, f.Z))
                CercaArt.CercaV(this, f.X, f.Y, f.Z - f.Y);
        if (Dock.Size.X > 0) ValeFlora.Sprig(this,Dock.Position.X,Dock.Position.Y-2,4,Colors.White);
        if (Dock.Size.X > 0) CaisArt.Cais(this, Dock.Position.X, Dock.Position.Y, Dock.Size.X, Dock.Size.Y);
        if (DockPlanks is { } planks && Dock.HasArea())
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(Dock.Size.X / 41f));
            float width = Dock.Size.X / count;
            for (int i = 0; i < count; i++)
                DrawTextureRect(planks, new Rect2(Dock.Position + new Vector2(i * width, 1), new Vector2(width, Dock.Size.Y - 3)), false);
        }
        if (BoatArtwork is { } boat && Dock.HasArea())
            DrawTextureRect(boat, new Rect2(Boat - new Vector2(0, 2), new Vector2(36, 36 * boat.GetHeight() / (float)boat.GetWidth())), false);
        else if (Dock.HasArea()) BarcoArt.Barco(this, Boat.X, Boat.Y);
    }
}

/// <summary>
/// T15 — one of the village's people, something E talks to (<see cref="SpiritOfMurin.Dungeons.IPlaceUse"/>): Tia Lumi behind
/// her counter (at night only the closed stall answers), Pescador Tomé seated at the dock's end with the rod over the water,
/// Mestre Brasa at the anvil (a silhouette against the forge in the evening; after hours only the embers answer). The lines
/// and what each offers are the game's (<c>PlainsGame.Village.cs</c>); the drawing is <see cref="VilarejoPessoasArt"/>.
/// </summary>
public partial class VillageNpc : Node2D, SpiritOfMurin.Dungeons.IPlaceUse
{
    /// <summary>"lumi", "tome" or "brasa".</summary>
    public string Who { get; set; } = "";
    /// <summary>The person's name.</summary>
    public string PersonName { get; set; } = "";
    /// <summary>The name when the person is away (the closed stall, the cold workshop).</summary>
    public string AwayName { get; set; } = "";
    /// <summary>True on the east bank (the drawing mirrored: the rod points west).</summary>
    public bool Mirrored { get; set; }
    /// <summary>The rod's tip, relative to the feet (Tomé).</summary>
    public Vector2? RodTip { get; set; }
    public Texture2D? FishingArtwork { get; set; }
    /// <summary>The shared look.</summary>
    public VillageLook Look { get; set; } = new();
    /// <summary>True while the person is there (Lumi until 19h, Brasa until 21h; Tomé always).</summary>
    public bool Present { get; set; } = true;
    public bool AtHome { get; set; }
    public Vector2[] DailyRoute { get; set; } = System.Array.Empty<Vector2>();
    private int _dailyStop = 1;
    private int _dailyDirection = 1;
    private float _dailyPause;
    private float _dailyStride;
    private Vector2 _dailyFacing = Vector2.Down;

    public void WalkDaily(float dt)
    {
        if (!Present || Activity != SpiritOfMurin.Elements.GenteAtividade.Patrol || DailyRoute.Length < 2) return;
        if (IsReturningHome && IsAtRouteStart) { _dailyStride = 0; return; }
        if (_dailyPause > 0) { _dailyPause -= dt; _dailyStride = 0; return; }
        var target = DailyRoute[_dailyStop];
        Vector2 step = target - GlobalPosition;
        if (step.LengthSquared() > 0.01f) _dailyFacing = step.Normalized();
        GlobalPosition = GlobalPosition.MoveToward(target, 22f * dt);
        _dailyStride = Mathf.Sin(Look.Time * 9f);
        if (GlobalPosition != target) return;
        if (IsReturningHome && _dailyStop == 0) { _dailyPause = 0; _dailyStride = 0; return; }
        if (_dailyStop == DailyRoute.Length - 1) _dailyDirection = -1;
        else if (_dailyStop == 0) _dailyDirection = 1;
        _dailyStop += _dailyDirection;
        _dailyPause = 2.2f;
    }
    /// <summary>Visual alignment inside a raster stall. Positions used by the dialogue remain on the ground.</summary>
    public Vector2 CounterArtworkOffset { get; set; }

    /// <inheritdoc />
    public override void _Ready() { if (Mirrored) Scale = new Vector2(-1, 1); }

    /// <inheritdoc />
    public override void _Process(double delta) => this.RedrawIfOnScreen();

    /// <inheritdoc />
    public override void _Draw()
    {
        if (!Present) return;
        // style "Código" (F4): the same person as a layered doll in code; hitbox and logic do not change (src/Player/Visual/DollNpc.cs)
        if (SpiritOfMurin.Characters.Visual.EstiloPersonagens.Codigo
            && SpiritOfMurin.Characters.Visual.DollNpc.TryDraw(this, Who, Activity, ActivityTime, Facing, Stride, AtHome, RodTip, Look.Evening && Look.Forge >= 2, CounterArtworkOffset))
        { if (CounterArtworkOffset != Vector2.Zero) DrawSetTransform(Vector2.Zero); return; }
        if (CounterArtworkOffset != Vector2.Zero)
            DrawSetTransform(CounterArtworkOffset);
        switch (Who)
        {
            case "lumi": LumiArt.Lumi(this, 0, 0, false, Activity, ActivityTime, Facing, Stride); break;
            case "tome":
                if (!AtHome && FishingArtwork is { } sprite)
                {
                    CaisRasterPreviewArt.DrawProp(this, sprite, new Vector2(28, 42));
                    if (RodTip is { } tip) TomeArt.FishingLine(this, new Vector2(7, -19), tip);
                }
                else TomeArt.Tome(this, 0, 0, !AtHome, RodTip, Activity, ActivityTime, Facing, Stride);
                break;
            case "mei":
            case "dona-cha": MeiArt.Draw(this, Activity, ActivityTime, Facing, Stride); break;
            case "tratador": PedestreCaisArt.Draw(this, 2, Facing, Stride, Activity, ActivityTime); break;
            case "brasa":
                bool dark = Look.Evening && Look.Forge >= 2;
                bool raised = Activity == SpiritOfMurin.Elements.GenteAtividade.Forge
                    && Mathf.PosMod(ActivityTime, 1.2f) < 0.6f;
                BrasaArt.Brasa(this, 0, 0, dark, raised, Activity, ActivityTime);
                break;
        }
    }

    /// <inheritdoc />
    public string UseName => Present ? PersonName : AwayName;
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Bindings.F(Present ? $"[use] · falar com {PersonName}" : $"[use] · {AwayName}");
    /// <inheritdoc />
    public float UseReach => Who == "lumi" ? 26 : 10;
    /// <inheritdoc />
    public bool Usable => Present || (!AtHome && AwayName.Length > 0);
}

/// <summary>
/// T15 — the Galeria de elementos' sign to the Cais da Lanterna: E takes the swordsman to the north gate of the Galeria seed's
/// village (the same village the campaign finds by following the creek on that seed).
/// </summary>
public partial class VillageSign : Node2D, SpiritOfMurin.Dungeons.IPlaceUse
{
    /// <summary>The sign's text.</summary>
    public string Text { get; set; } = "Placa: Cais da Lanterna";

    /// <inheritdoc />
    public override void _Draw()
    {
        var c = VilarejoArt.Contorno;
        DrawRect(new Rect2(-1, -22, 3, 22), VilarejoArt.MadeiraEscura);
        DrawRect(new Rect2(-13, -30, 26, 12), c); DrawRect(new Rect2(-12, -29, 24, 10), VilarejoArt.Tabua);
        DrawRect(new Rect2(-9, -26, 12, 1), VilarejoArt.TabuaEscura); DrawRect(new Rect2(-9, -23, 16, 1), VilarejoArt.TabuaEscura);
        DrawRect(new Rect2(7, -28, 4, 6), VilarejoArt.Lanterna);
    }

    /// <inheritdoc />
    public string UseName => Text;
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Bindings.F("[use] · ir ao portão norte do Cais da Lanterna");
    /// <inheritdoc />
    public float UseReach => 8;
    /// <inheritdoc />
    public bool Usable => true;
}
