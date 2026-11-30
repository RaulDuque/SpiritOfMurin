using Godot;
namespace SpiritOfMurin.Elements;

public abstract partial class LoboDoAtlas : Node2D
{
    public enum PoseLobo { Repouso, Andando, Correndo, Alerta, Uivando }
    [Export] public PoseLobo Pose { get; set; } = PoseLobo.Repouso;
    [Export] public bool OlhaParaEsquerda { get; set; }
    internal abstract ModeloAnimal Modelo { get; }
    private float tempo;
    public override void _Process(double delta) { tempo += (float)delta; QueueRedraw(); }

    public override void _Draw()
    {
        int lado = OlhaParaEsquerda ? -1 : 1;
        bool anda = Pose is PoseLobo.Andando or PoseLobo.Correndo;
        float onda = Mathf.Sin(tempo * (Pose == PoseLobo.Correndo ? 17 : 9));
        float passo = anda ? Mathf.Round(onda * (Pose == PoseLobo.Correndo ? 3 : 1)) : 0;
        float altura = anda ? -Mathf.Abs(passo)*.5f : 0;
        var m = Modelo;
        DrawRect(new Rect2(-13,-1,27,3),ElementArt.Shadow);
        m.Terceira.Pintar(this,m.Pal,lado,passo:passo);
        m.Corpo.Pintar(this,m.Pal,lado,dy:altura);
        float cabeca = Pose == PoseLobo.Uivando ? -3 : Pose == PoseLobo.Alerta ? -1 : 0;
        if (Pose == PoseLobo.Uivando)
        {
            // Rotação em torno da nuca, mantendo o ponto de contato com o corpo.
            Vector2 nuca = new(11*lado,-17);
            float angulo = -lado*(.34f+.04f*Mathf.Sin(tempo*4));
            DrawSetTransform(nuca-nuca.Rotated(angulo),angulo);
        }
        m.Detalhe.Pintar(this,m.Pal,lado,dy:altura+cabeca);
        if (Pose == PoseLobo.Uivando) DrawSetTransform(Vector2.Zero);
    }
}
