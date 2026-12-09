using System;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildVillagePens(VillageGround ground, Node2D pieces,
        float height, float southFence, float eastFence, bool compact, VillagePenDef[] pens, VillageSquareDef? square, float animalRight, VillageLook look, Action<Rect2> wall)
    {
        if (square is { } plan)
        {
            BuildSquareFarm(ground, pieces, southFence, eastFence, animalRight, pens, plan, look, wall);
            return;
        }

        float left = compact ? 349f : 552f;
        float width = eastFence - left - 4f;
        float penHeight = compact ? 61f : 68f;
        float laneX = compact ? 320f : 544f;
        float firstTop = height - 170f;
        int count = Math.Min(pens.Length, 2);
        if (count == 0 || width < 42f) return;
        float lastGate = firstTop + (count - 1) * 78f + 30f;
        float laneStart = compact ? Mathf.Min(506f, height - 33f) : 430f;
        ground.Paths.Add(new Rect2(laneX - 5f, Mathf.Min(laneStart, firstTop + 30f), 10f,
            Mathf.Max(lastGate, laneStart) - Mathf.Min(laneStart, firstTop + 30f)));
        for (int i = 0; i < count; i++)
        {
            float top = firstTop + i * 78f;
            float bottom = top + penHeight;
            ground.Paths.Add(new Rect2(laneX - 5f, top + 25f, left - laneX + 9f, 10f));
            ground.PenYards.Add(new Rect2(left + 4f, top + 5f, width - 8f, penHeight - 9f));
            AddFence(new Rect2(left, top, width, 3));
            AddFence(new Rect2(left, bottom, width, 3));
            AddFence(new Rect2(left + width, top, 3, penHeight));
            AddFence(new Rect2(left, top, 3, 21));
            AddFence(new Rect2(left, top + 36, 3, penHeight - 36));

            var ids = pens[i].Animals;
            for (int j = 0; j < ids.Length; j++)
            {
                var anchor = new Vector2(left + 19 + (width - 38) * (j + 0.5f) / ids.Length, top + 29 + j % 2 * 12);
                pieces.AddChild(new VillagePenAnimal { Species = ids[j], Anchor = anchor, Position = anchor, Phase = j * 1.53f });
            }
        }

        void AddFence(Rect2 r)
        {
            bool horizontal = r.Size.X >= r.Size.Y;
            if (horizontal)
                pieces.AddChild(new VillagePiece { Kind = VillagePiece.PieceKind.FenceH, Position = r.Position, Size = new Vector2(r.Size.X, 0) });
            else
                ground.SideFences.Add(new Vector3(r.Position.X, r.Position.Y, r.End.Y));
            wall(r);
        }
    }

    private const float AnimalYardTop = 459f;
    private const float AnimalYardBottom = 623f;
    private const float GardenTop = 651f;

    private static void BuildSquareFarm(VillageGround ground, Node2D pieces, float southFence, float eastFence,
        float animalRight, VillagePenDef[] pens, VillageSquareDef plan, VillageLook look, Action<Rect2> wall)
    {
        float left = plan.PenLeft;
        float gardenRight = eastFence;
        const float gardenLeft = 624f;
        float entry = plan.PenLane;
        const float halfGate = 14f;
        float northEntry = AnimalYardTop + 38;
        float southEntry = AnimalYardBottom - 38;
        float split = AnimalYardTop + (AnimalYardBottom - AnimalYardTop) * 0.49f;

        FenceAcross(left, animalRight, AnimalYardTop);
        FenceAcross(left, animalRight, AnimalYardBottom);
        FenceDown(left, AnimalYardTop, northEntry - halfGate);
        FenceDown(left, northEntry + halfGate, southEntry - halfGate);
        FenceDown(left, southEntry + halfGate, AnimalYardBottom);
        if (animalRight > eastFence) FenceDown(animalRight, AnimalYardTop, AnimalYardBottom);
        FenceAcross(left, animalRight, split);

        for (int row = 0; row < 2; row++)
        {
            float top = row == 0 ? AnimalYardTop : split;
            float bottom = row == 0 ? split : AnimalYardBottom;
            float height = bottom - top;
            ground.PenYards.Add(new Rect2(left + 4, top + 5, animalRight - left - 8, height - 10));
            if (row < pens.Length)
            {
                var animals = pens[row].Animals;
                for (int i = 0; i < animals.Length; i++)
                {
                    float x = Mathf.Lerp(left + 20, animalRight - 33, (i + 0.5f) / animals.Length);
                    var at = new Vector2(x, top + height * (i % 2 == 0 ? 0.45f : 0.73f));
                    pieces.AddChild(new VillagePenAnimal { Species = animals[i], Anchor = at, Position = at, Phase = i * 1.53f, Look = look,
                        FeedAt = new Vector2(animalRight - 38 + 5 * (i % 5), bottom - 24 - 7 * (i % 2)) });
                }
            }
        }

        ground.Paths.Add(new Rect2(entry - 8f, northEntry - 8f, 16, GardenTop + 24 - northEntry));
        foreach (float penDoor in new[] { northEntry, southEntry })
            ground.Paths.Add(new Rect2(entry - 8f, penDoor - 8f, left - entry + 20f, 16));

        FenceAcross(gardenLeft, entry - halfGate, GardenTop);
        FenceAcross(entry + halfGate, gardenRight, GardenTop);
        FenceDown(gardenLeft, GardenTop, southFence);

        float bedWidth = (gardenRight - gardenLeft - 60) / 2;
        for (int i = 0; i < 4; i++)
        {
            var bed = new Vector2(gardenLeft + 16 + bedWidth / 2 + (i % 2) * (bedWidth + 25),
                GardenTop + 69 + (i / 2) * 79);
            float widthScale = bedWidth / 92f;
            pieces.AddChild(new VillageDistrictProp
            {
                Kind = DetalheCais.Horta, Position = bed, Variant = 1, Scale = new(widthScale, 0.84f)
            });
            for (int plot = 0; plot < 3; plot++)
                wall(new Rect2(bed.X + (-44 + plot * 33) * widthScale, bed.Y - 43, 22 * widthScale, 37));
        }

        void FenceAcross(float from, float to, float y)
        {
            pieces.AddChild(new VillagePiece
            {
                Kind = VillagePiece.PieceKind.FenceH, Position = new(from, y), Size = new(to - from, 0),
                FenceHeightScale = 0.38f,
                RasterArtwork = ground.RasterFences ? CaisRasterPreviewArt.Load(VillagePiece.PieceKind.FenceH) : null
            });
            wall(new Rect2(from, y - 2, to - from, 4));
        }

        void FenceDown(float x, float from, float to)
        {
            ground.SideFences.Add(new Vector3(x, from, to));
            wall(new Rect2(x - 2, from, 4, to - from));
        }

    }
}

public partial class VillagePenAnimal : Node2D
{
    public string Species { get; init; } = "";
    public Vector2 Anchor { get; init; }
    public float Phase { get; init; }
    public VillageLook? Look { get; init; }
    public Vector2 FeedAt { get; init; }
    private float _time;
    private bool _resting;
    private Vector2 _at;

    public override void _Ready() => _at = Anchor;

    public override void _Process(double delta)
    {
        _time += (float)delta;
        float hour = Look?.Hour ?? 12;
        bool night = hour < 6 || hour >= 19;
        bool feeding = Look != null && (hour < 8 && hour >= 6 || hour >= 16 && hour < 18);
        float phase = _time * 0.42f + Phase;
        var target = feeding ? FeedAt : night ? Anchor : Anchor + new Vector2(Mathf.Sin(phase) * 8, Mathf.Cos(phase * 0.8f) * 4);
        _at = _at.MoveToward(target, (night ? 10f : 17f) * (float)delta);
        Position = _at.Round();
        _resting = night || (feeding ? _at.DistanceSquaredTo(FeedAt) < 4 : Mathf.Sin(phase) > 0.6f);
        this.RedrawIfOnScreen();
    }

    public override void _Draw()
    {
        bool resting = _resting;
        switch (Species)
        {
            case "vaca": VacaCurralArt.Draw(this, resting); break;
            case "porco": PorcoCurralArt.Draw(this, resting); break;
            case "javali": PorcoCurralArt.Draw(this, resting, wild: true); break;
            case "galinha": GalinhaCurralArt.Draw(this, resting); break;
            case "coelho": CoelhoCurralArt.Draw(this, resting); break;
            case "faisao": FaisaoArt.Draw(this, new FaisaoPose { Fase = resting ? FaisaoFase.Bicando : FaisaoFase.Andando, Lado = 1, T = _time }); break;
        }
    }
}
