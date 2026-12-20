using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Ground projections follow the journey clock outdoors and the live campfires after dark. Atelier 02: the light itself is
/// in <see cref="SceneLight"/> (refreshed here every frame), so the rocks and the crossings shade the same side; the rain
/// softens the projections (the contact shadow at each foot stays); a rock's projection starts at the whole width of its
/// base. This layer sits at z −6, under the tracks (−5), the crossings and dig spots (−4) and everything that stands, so a
/// shadow never covers a clue, a mining crack or an attack's warning.
/// </summary>
public partial class PlainsShadows : Node2D
{
    public PlainsGame Game { get; set; } = null!;
    private readonly List<Vector2> _fires = new();
    // Uma máscara de penumbra por cena. Alfa vazado, sem gerar geometria por folha.
    private ImageTexture? _foliage;
    private ImageTexture Foliage()
    {
        if (_foliage != null) return _foliage;
        using var mask = Image.CreateEmpty(32, 24, false, Image.Format.Rgba8);
        for (int y=0; y<24; y++)
            for (int x=0; x<32; x++)
            {
                uint h = PlainsGenerator.Hash(81,x/2,y/2,1813);
                float dx = (x-15.5f)/15, dy = (y-11.5f)/11;
                float d = dx*dx + dy*dy + (h%10)*.033f;
                float a = d>.98f || h%13==0 ? 0 : d>.74f ? .18f : h%5==0 ? .36f : .62f;
                mask.SetPixel(x,y,new Color(1,1,1,a));
            }
        return _foliage = ImageTexture.CreateFromImage(mask);
    }

    private readonly Vector2[] _outline = new Vector2[6];
    private float _elapsed;

    /// <summary>Desempenho (P2): quanto além da vista (px do mundo) o elemento ainda fica acordado; bem acima das margens da <see cref="ScreenCull"/>.</summary>
    private const float KeepAwake = 400;

    public override void _Process(double delta)
    {
        var tree = GetTree();
        var visible = GetViewportRect() * GetCanvasTransform();
        // os elementos longe da câmera dormem (sem _Process), os que voltam acordam: um sexto da lista por quadro
        WorldElement.Sweep(tree.Cached("elements"), visible.Grow(KeepAwake), Engine.GetProcessFrames());
        if (Game.InCave || Game.Sky == null) SceneLight.Neutral();
        else
        {
            _fires.Clear();
            var near = visible.Grow(220);
            foreach (var node in tree.Cached("shadow_campfires"))
            {
                // a lista do GroupCache pode trazer, no mesmo passo, um nó já liberado ou fora da árvore: pula antes de pedir a posição
                if (node is not Campfire fire || !IsInstanceValid(fire) || !fire.IsInsideTree() || !fire.Lit) continue;
                Vector2 at = fire.GlobalPosition; // uma ida ao motor por fogueira, não duas
                if (near.HasPoint(at)) _fires.Add(at);
            }
            SceneLight.Update(Game.Sky.Hour, Game.WeatherNow.Rain, _fires);
        }
        _elapsed += (float)delta;
        if (_elapsed < 1f / 20) return;
        _elapsed = 0;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (Game.InCave || !IsInstanceValid(Game.Player) || Game.Sky == null) return;
        var visible = GetViewportRect() * GetCanvasTransform();
        visible = visible.Grow(112);

        void Cast(Node2D body, float height, float width, float baseWidth = 0)
        {
            // Correção (12/12): um bicho morto ou descartado pode seguir na lista em cache do grupo até ela ser podada; o
            // invólucro C# ainda passa no teste de tipo, mas GlobalPosition lança ObjectDisposedException e derruba o resto
            // do desenho. Nó liberado ou fora da árvore não projeta sombra.
            if (!IsInstanceValid(body) || !body.IsInsideTree()) return;
            Vector2 foot = body.GlobalPosition;
            if (!visible.HasPoint(foot) || !body.IsVisibleInTree()) return;
            bool treeShadow = body is WorldElement treeBody && treeBody.Def.Family == "arvore";
            float size = treeShadow ? ((WorldElement)body).EscalaArvore : 1;
            float breadth = Mathf.Sqrt(size);
            if (treeShadow)
            {
                height *= size;
                foot.Y -= 3;
                if (!Characters.Visual.EstiloNatureza.Codigo || body is WorldElement { Silhueta: >= 0 }
                    || body is WorldElement other && other.Def.Id is not ("pinheiro" or "salgueiro"))
                    DrawRect(new Rect2(foot.X - 7*breadth, foot.Y - 1, 14*breadth, 4), new Color(.07f,.13f,.12f,.22f));
            }
            var (unit, strength) = SceneLight.Shadow(foot);
            if (strength < .04f) return;
            Vector2 offset = unit * height;
            if (offset.LengthSquared() <= 1) return;
            Vector2 across = offset.Normalized().Orthogonal(); // calculado uma vez (antes, duas vezes por rocha)
            Vector2 tip = foot + offset, side = across * width;
            if (treeShadow)
            {
                var ink = SceneLight.ShadowColor;
                float alpha = ink.A * strength;
                DrawLine(foot, foot + offset * .72f, new Color(ink, alpha * .82f), 4*breadth);
                // Massas interrompidas ao longo do eixo solar, sem polígono contínuo até a raiz.
                var stamp = Foliage();
                for (int i = 0; i < 3; i++)
                {
                    Vector2 center = (foot + offset * (.54f + i * .23f)
                        + across * (i == 0 ? -5 : i == 1 ? 6 : 0)).Round();
                    var half = (new Vector2(16,12)*breadth).Round();
                    DrawTextureRect(stamp, new Rect2(center-half,half*2), false, new Color(ink, alpha));
                }
                return;
            }
            Vector2 foot2 = baseWidth > 0 ? across * baseWidth : side * .5f;
            _outline[0] = foot - foot2;
            _outline[1] = foot + foot2;
            _outline[2] = tip + side;
            _outline[3] = tip + offset * .16f + side * .45f;
            _outline[4] = tip + offset * .16f - side * .45f;
            _outline[5] = tip - side;
            var col = SceneLight.ShadowColor;
            DrawColoredPolygon(_outline, new Color(col.R, col.G, col.B, col.A * strength));
        }
        Cast(Game.Player, 18, 6);
        var tree = GetTree();
        var coarse = visible.Grow(80); // o pé guardado do elemento (sem pedir nada ao motor) já descarta quem está longe
        foreach (var node in tree.Cached("elements"))
            if (node is WorldElement { State: ElementState.Standing } e && coarse.HasPoint(e.Foot))
            {
                float hw = Mathf.Max(3, e.Def.BaseHalfWidth);
                if (e.Def.Family == "rocha") Cast(e, 13, hw * .8f, hw); // a rock: the projection leaves the whole base
                else Cast(e, e.Def.Family switch { "arvore" => 38, "bambu" => 23, _ => 7 }, hw);
            }
        foreach (var node in tree.Cached("creatures"))
            if (node is CharacterBody2D animal && animal != Game.Player) Cast(animal, 10, 4);
    }
}
