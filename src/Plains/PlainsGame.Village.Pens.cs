using System;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static void BuildVillagePens(VillageGround ground, Node2D pieces,
        Vector2 pathEnd, float height, VillagePenDef[] pens, Action<Rect2> wall)
    {
        const float left = 349, width = 142, penHeight = 61;
        for (int i = 0; i < pens.Length && i < 2; i++)
        {
            float top = height - 170 + i * 75;
            float bottom = top + penHeight;
            ground.Paths.Add(new Rect2(pathEnd.X - 5, top + 23, 10, pathEnd.Y - top - 23));
            ground.Paths.Add(new Rect2(pathEnd.X, top + 23, left - pathEnd.X + 4, 10));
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
