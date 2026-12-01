using Godot;

namespace SpiritOfMurin;

/// <summary>
/// Desempenho (2026-12-01): o que está fora da vista não precisa se redesenhar. Os blocos carregados vão bem além da tela
/// (o raio de carga é de 2 blocos), e cada animal, árvore e tufo de capim pedia um desenho novo a cada quadro mesmo longe
/// dela. O desenho antigo fica guardado; ele volta a ser pedido assim que o pé entra na vista mais as margens.
/// </summary>
public static class ScreenCull
{
    /// <summary>Margens (px da vista) além da borda: dos lados, em cima (o pé acima da tela) e embaixo (copas e corpos altos acima do pé).</summary>
    public const float MarginSide = 96, MarginTop = 48, MarginBottom = 140;

    /// <summary>True when the node's origin is within the view plus the margins (anything drawn above it may show).</summary>
    public static bool OnScreen(this CanvasItem n)
    {
        if (!n.IsInsideTree()) return false;
        Rect2 view = n.GetViewportRect();
        Vector2 at = n.GetGlobalTransformWithCanvas().Origin;
        return at.X > view.Position.X - MarginSide && at.X < view.End.X + MarginSide
            && at.Y > view.Position.Y - MarginTop && at.Y < view.End.Y + MarginBottom;
    }

    /// <summary>True when the rectangle (local coordinates of <paramref name="n"/>) touches the view grown by <paramref name="pad"/>.</summary>
    public static bool RectOnScreen(this CanvasItem n, Rect2 local, float pad)
    {
        if (!n.IsInsideTree()) return false;
        Rect2 view = n.GetViewportRect().Grow(pad);
        Rect2 onScreen = n.GetGlobalTransformWithCanvas() * local;
        return view.Intersects(onScreen);
    }

    /// <summary>Asks for a new drawing only when the node is on screen (or near it).</summary>
    public static void RedrawIfOnScreen(this CanvasItem n)
    {
        if (n.OnScreen()) n.QueueRedraw();
    }
}
