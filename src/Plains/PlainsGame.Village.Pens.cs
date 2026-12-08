using System;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildVillagePens(VillageGround ground, Node2D pieces,
        float height, float eastFence, bool compact, VillagePenDef[] pens, VillageSquareDef? square, Action<Rect2> wall)
    {
        float left = square?.PenLeft ?? (compact ? 349f : 552f);
        float width = eastFence - left - 4f;
        float penHeight = compact ? 61f : 68f;
        float laneX = square?.PenLane ?? (compact ? 320f : 544f);
        float firstTop = height - 170f;
        int count = Math.Min(pens.Length, 2);
        if (count == 0 || width < 42f) return;
        float lastGate = firstTop + (count - 1) * 78f + 30f;
        float laneStart = square?.PenAccessY ?? (compact ? Mathf.Min(506f, height - 33f) : 430f);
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
