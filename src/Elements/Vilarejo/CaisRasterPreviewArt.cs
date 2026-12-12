using System.Linq;
using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

/// <summary>Alternative raster assets for the sample pieces in the Cais preview.</summary>
internal static class CaisRasterPreviewArt
{
    private static readonly System.Lazy<Texture2D?> FenceRail = new(() => LoadFile("cerca-estaca.png"));
    private static readonly System.Lazy<Texture2D?> FenceSide = new(() => LoadFile("cerca-lateral.png"));

    public static bool Requested =>
        !OS.GetCmdlineUserArgs().Contains("--cais-arte-classica") &&
        OS.GetEnvironment("MURIN_CAIS_ARTE_RASTER") != "0";

    public static Texture2D? Load(VillagePiece.PieceKind kind, bool fishStall = false)
    {
        if (kind == VillagePiece.PieceKind.Gate)
            return LoadFile("portao-gemini-aberto.png") ?? LoadFile("portao.png");

        if (kind == VillagePiece.PieceKind.FenceH) return FenceRail.Value;

        string filename = kind switch
        {
            VillagePiece.PieceKind.Well => "poco.png",
            VillagePiece.PieceKind.Workshop => "oficina.png",
            VillagePiece.PieceKind.Stall => fishStall ? "barraca-mei.png" : "barraca-lumi.png",
            _ => ""
        };
        return filename.Length == 0 ? null : LoadFile(filename);
    }

    public static Texture2D? LoadHouse(int facing, bool tiled, int lot)
    {
        string file = facing switch
        {
            1 => lot == 1 ? "casa-costas-b.png" : lot == 5 ? "casa-costas-a.png" : "casa-costas-c.png",
            2 => "casa-lateral.png",
            _ => tiled ? "casa-frente-terracota.png" : "casa-frente-cinza.png"
        };
        return (facing == 0 && lot == 2 ? LoadFile("casa-varanda.png") : null) ?? LoadFile(file);
    }

    internal static void DrawProp(CanvasItem canvas, Texture2D texture, Vector2 extent)
        => DrawFitted(canvas, texture, Fit(texture, Vector2.Zero, extent));

    // 2B: assets/art/vilarejo first (clean edges), the old cais-prova folder as a fallback; see VilarejoRaster.
    internal static Texture2D? LoadFile(string filename) => VilarejoRaster.Carregar(filename);

    // The sprite is drawn 1:1 on the 640x360 screen: reduced once with a filter, whole-pixel corner and size.
    private static void DrawFitted(CanvasItem canvas, Texture2D texture, Rect2 area)
    {
        var (drawn, rect) = VilarejoRaster.Ajustar(texture, area);
        canvas.DrawTextureRect(drawn, rect, tile: false);
    }

    public static void Draw(VillagePiece piece, Texture2D texture)
        => DrawFitted(piece, texture, DrawingBounds(piece, texture));

    public static void DrawFence(VillagePiece piece, Texture2D picket)
    {
        float length = piece.Size.X;
        if (length <= 0f) return;
        var at = piece.Art;
        foreach (float y in new[] { -20f, -9f })
        {
            piece.DrawRect(new Rect2(at.X, at.Y + y, length, 3f), new Color("#483623"));
            piece.DrawRect(new Rect2(at.X, at.Y + y, length, 1f), new Color("#8a7046"));
        }

        int count = Mathf.Max(1, Mathf.CeilToInt(length / 8f));
        float step = length / count;
        float width = Mathf.Min(step, 6.5f);
        for (int i = 0; i < count; i++)
        {
            float height = 28f + i % 3;
            float x = at.X + (i + 0.5f) * step - width / 2f;
            piece.DrawTextureRect(picket, new Rect2(x, at.Y - height + 1f, width, height), false);
        }
    }

    public static bool DrawSideFence(VillageGround ground, float x, float start, float end)
    {
        if (FenceSide.Value is not { } picket || end <= start) return false;
        float length = end - start;
        ground.DrawRect(new Rect2(x - 3f, start, 7f, length), new Color("#493821"));
        ground.DrawRect(new Rect2(x - 2f, start, 2f, length), new Color("#806641"));
        int count = Mathf.Max(1, Mathf.CeilToInt(length / 8f));
        float step = length / count;
        for (int i = 0; i < count; i++)
            ground.DrawTextureRect(picket, new Rect2(x - 3f, start + i * step, 6f, step), false);
        return true;
    }

    public static void DrawTeaHouse(CanvasItem canvas, Texture2D texture)
        => DrawFitted(canvas, texture, Fit(texture, new Vector2(0f, 2f), new Vector2(130f, 80f)));

    // Keep the interaction on the ground while moving the drawn face under the awning.
    public static Vector2? MerchantOffset(VillagePiece stall, Vector2 merchantPosition)
    {
        if (stall.RasterArtwork is not { } texture) return null;
        var bounds = DrawingBounds(stall, texture);
        using var image = texture.GetImage();
        if (image == null || image.IsEmpty() || (image.IsCompressed() && image.Decompress() != Error.Ok)) return null;

        float pixelsPerUnit = image.GetHeight() / bounds.Size.Y;
        int center = image.GetWidth() / 2;
        int halfFace = Mathf.CeilToInt(pixelsPerUnit * 5f);
        if (halfFace >= center) return null;
        int top = Mathf.FloorToInt(image.GetHeight() * 0.27f);
        int bottom = Mathf.CeilToInt(image.GetHeight() * 0.74f);
        int run = 0, bestLength = 0, bestStart = top;
        for (int y = top; y < bottom; y++)
        {
            bool clear = image.GetPixel(center, y).A < 0.35f
                && image.GetPixel(center - halfFace, y).A < 0.35f
                && image.GetPixel(center + halfFace, y).A < 0.35f;
            run = clear ? run + 1 : 0;
            if (run <= bestLength) continue;
            bestLength = run;
            bestStart = y - run + 1;
        }

        float height = bestLength / pixelsPerUnit;
        if (height < 9f) return null;
        float headTop = stall.Position.Y + bounds.Position.Y + bestStart / pixelsPerUnit + 1f;
        float offsetY = headTop + 39f - merchantPosition.Y;
        return new Vector2(stall.Position.X + bounds.GetCenter().X - merchantPosition.X, offsetY);
    }

    private static Rect2 DrawingBounds(VillagePiece piece, Texture2D texture)
    {
        var art = piece.Art;
        var (pivot, extent) = piece.Kind switch
        {
            // Crop the PNG around its alpha. Pivot follows the front step of the house,
            // the foot of the gate and the front edge of the stone well respectively.
            VillagePiece.PieceKind.House =>
                (art + new Vector2(piece.Size.X / 2f, piece.Size.Y + 5f), piece.Size + new Vector2(16f, 8f)),
            VillagePiece.PieceKind.Gate =>
                (art + new Vector2(piece.Size.X / 2f, 7f), new Vector2(piece.Size.X + 54f, 80f)),
            VillagePiece.PieceKind.Well =>
                (art + new Vector2(0f, 12f), new Vector2(53f, 62f)),
            VillagePiece.PieceKind.Workshop =>
                (art + new Vector2(42f, 62f), new Vector2(116f, 82f)),
            VillagePiece.PieceKind.Stall =>
                (art + new Vector2(22f, 24f), new Vector2(64f, 67f)),
            _ => (art, piece.Size)
        };

        return Fit(texture, pivot, extent);
    }

    private static Rect2 Fit(Texture2D texture, Vector2 pivot, Vector2 extent)
    {
        var source = texture.GetSize();
        float scale = Mathf.Min(extent.X / source.X, extent.Y / source.Y);
        var size = source * scale;
        var topLeft = pivot - new Vector2(size.X / 2f, size.Y);
        return new Rect2(topLeft, size);
    }
}
