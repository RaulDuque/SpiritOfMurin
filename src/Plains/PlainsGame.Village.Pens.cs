using System;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildVillagePens(VillageGround ground, Node2D pieces,
        float height, float eastFence, bool compact, VillagePenDef[] pens, VillageSquareDef? square, Action<Rect2> wall)
    {
        if (square is { } plan)
        {
            BuildSquareFarm(ground, pieces, eastFence, pens, plan, wall);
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

    private static void BuildSquareFarm(VillageGround ground, Node2D pieces, float eastFence,
        VillagePenDef[] pens, VillageSquareDef plan, Action<Rect2> wall)
    {
        float left = plan.PenLeft;
        float side = eastFence - left - 5f;
        if (side < 72f) return;
        float top = plan.PenAccessY - side / 2f;
        float bottom = top + side;
        float right = left + side;
        const float aisleWidth = 21f, gateHalf = 10f;
        float partitionX = left + aisleWidth;
        float bay = side / 3f;
        float gate = plan.PenAccessY;

        FenceAcross(left, right, top);
        FenceAcross(left, right, bottom);
        FenceDown(right, top, bottom);
        FenceDown(left, top, gate - gateHalf);
        FenceDown(left, gate + gateHalf, bottom);

        ground.Paths.Add(new Rect2(plan.PenLane, gate - 6, partitionX - plan.PenLane + 3, 12));
        ground.Paths.Add(new Rect2(left + 5, top + 13, 11, side - 24));

        for (int row = 0; row < 3; row++)
        {
            float y = top + row * bay;
            float middle = y + bay / 2;
            if (row > 0) FenceAcross(partitionX, right, y);
            FenceDown(partitionX, y, middle - 8);
            FenceDown(partitionX, middle + 8, y + bay);

            if (row == 0)
            {
                var garden = new Vector2((partitionX + right) / 2 + 6, y + bay - 5);
                if (!Prop("horta", garden, new Vector2(side - aisleWidth - 19, bay - 9)))
                    pieces.AddChild(new VillageDistrictProp { Kind = DetalheCais.Horta, Position = garden, Scale = new Vector2(0.72f, 0.52f) });
                wall(new Rect2(garden + new Vector2(-32, -19), 64, 17));
                continue;
            }

            ground.PenYards.Add(new Rect2(partitionX + 3, y + 3, right - partitionX - 6, bay - 5));
            if (row <= pens.Length)
            {
                var animals = pens[row - 1].Animals;
                for (int i = 0; i < animals.Length; i++)
                {
                    float x = Mathf.Lerp(partitionX + 17, right - 29, (i + 0.5f) / animals.Length);
                    var at = new Vector2(x, y + bay * (i % 2 == 0 ? 0.52f : 0.72f));
                    pieces.AddChild(new VillagePenAnimal { Species = animals[i], Anchor = at, Position = at, Phase = i * 1.53f });
                }
            }
            bool decor = Prop(row == 1 ? "bebedouro" : "abrigo-curral", new Vector2(right - 15, y + bay * 0.62f), new(24, 24));
            if (decor) wall(new Rect2(right - 24, y + bay * 0.62f - 8, 19, 9));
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

        bool Prop(string file, Vector2 at, Vector2 extent)
        {
            if (!ground.RasterFences || CaisRasterPreviewArt.LoadFile(file + ".png") is not { } texture) return false;
            pieces.AddChild(new VillagePublicProp
            {
                Position = at, Artwork = texture, ArtworkExtent = extent
            });
            return true;
        }
    }
}

public partial class VillagePenAnimal : Node2D
{
    public string Species { get; init; } = "";
    public Vector2 Anchor { get; init; }
    public float Phase { get; init; }
    private float _time;

    public override void _Process(double delta)
    {
        _time += (float)delta;
        float step = Mathf.SmoothStep(0.15f, 0.85f, 0.5f + 0.5f * Mathf.Sin(_time * 0.38f + Phase));
        Position = (Anchor + new Vector2((step - 0.5f) * 14f, Mathf.Sin(_time * 0.49f + Phase) * 4f)).Round();
        QueueRedraw();
    }

    public override void _Draw()
    {
        bool resting = Mathf.Sin(_time * 0.38f + Phase) > 0.55f;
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
