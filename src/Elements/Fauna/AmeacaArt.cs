using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The red <b>!</b> over an aggressive animal about to attack (decision of 2026-11-30, with the T08f): a short mark above
/// the head during the warning — the boar scraping its hoof, the stag lowering its antlers, the wolf crouching — on top of
/// the posture and of the assist mode's strip. It pops in and bobs a little. Switch it off in
/// <c>assets/data/plains/plains_fauna.json</c> → <c>threat_mark</c>. <b>Where to change it:</b> the colours and the shape below.
/// </summary>
public static class AmeacaArt
{
    /// <summary>The mark's red, its light and its outline.</summary>
    public static readonly Color Vermelho = new("#e0402e"), Luz = new("#ff8a6a"), Contorno = new("#16140f");

    /// <summary>Draws the ! with its foot at <paramref name="at"/> (local px). <paramref name="k"/>: 0 … 1 through the warning (it pops in at the start).</summary>
    public static void Draw(CanvasItem c, Vector2 at, float k)
    {
        float pop = k < 0.15f ? k / 0.15f : 1;
        float y = at.Y - 2 * pop - Mathf.Sin(k * Mathf.Pi * 3) * 0.6f;
        float x = Mathf.Round(at.X - 1);
        // outline, the bar and the dot
        c.DrawRect(new Rect2(x - 1, Mathf.Round(y - 9), 4, 7), Contorno);
        c.DrawRect(new Rect2(x - 1, Mathf.Round(y - 1), 4, 3), Contorno);
        c.DrawRect(new Rect2(x, Mathf.Round(y - 8), 2, 5), Vermelho);
        c.DrawRect(new Rect2(x, Mathf.Round(y - 8), 1, 2), Luz);
        c.DrawRect(new Rect2(x, Mathf.Round(y), 2, 1), Vermelho);
    }
}
