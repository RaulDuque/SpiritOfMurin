using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// desempenho (P1, 2026-12-09): the ground of a chunk is ~18-20 thousand small rects. Drawn straight on the chunk, the
/// renderer walks all of them again every frame, even though the ground never changes. So the same drawing
/// (<see cref="PaintGround"/>, untouched) runs once into a picture of its own (a SubViewport, drawn once), and the chunk
/// then shows that picture: one texture instead of ~20k rects.
/// <para>Until the picture is ready (the first one or two frames of the chunk), the chunk draws the ground straight, as
/// before, so nothing flickers and the check counters (<see cref="FringePixels"/>, <see cref="CornerPixels"/>) are filled
/// the same way. <see cref="Rebake"/> paints it again when the ground ever changes.</para>
/// <para>The picture has its own canvas: the night tint (CanvasModulate) and the lights fall on the chunk's picture in
/// the world, exactly as they fell on the rects.</para>
/// </summary>
public partial class ChunkGround
{
    /// <summary>Room around the chunk in the picture: hoof prints and cairns near the edge draw up to ~35 px past it.</summary>
    private const int BakePad = 40;

    private bool _painter;              // the copy inside the picture: it only paints
    private bool _baked;                // the picture is ready and shown
    private SubViewport? _bakeView;
    private ChunkGround? _bakePainter;
    private int _bakeFrames;
    private Callable _bakeTick;
    private bool _bakeListening;
    private static CanvasItemMaterial? _premult;

    /// <summary>True once the chunk shows its baked picture (checks).</summary>
    public bool Baked => _baked;

    /// <inheritdoc />
    public override void _Ready()
    {
        if (_painter) return;
        Rebake();
    }

    /// <inheritdoc />
    public override void _ExitTree() => StopListening();

    /// <inheritdoc />
    public override void _Draw()
    {
        if (_baked && _bakeView != null)
        {
            DrawTexture(_bakeView.GetTexture(), new Vector2(-BakePad, -BakePad));
            return;
        }
        PaintGround();
    }

    /// <summary>Paints the picture again (call when the ground of this chunk changes). Until it is ready, the ground is drawn straight.</summary>
    public void Rebake()
    {
        if (_painter || Data == null || Gen == null) return;
        int size = Data.Size * Gen.Settings.TileSize + 2 * BakePad;
        if (_bakeView == null)
        {
            _bakeView = new SubViewport
            {
                Name = "Bake",
                Size = new Vector2I(size, size),
                TransparentBg = true,
                Disable3D = true,
                RenderTargetClearMode = SubViewport.ClearMode.Always,
                CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
            };
            AddChild(_bakeView);
        }
        _bakePainter?.QueueFree();
        _bakePainter = new ChunkGround { Data = Data, Gen = Gen, _painter = true, Position = new Vector2(BakePad, BakePad), Name = "Painter" };
        _bakeView.AddChild(_bakePainter);
        _bakeView.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;

        // straight drawing until the picture is ready
        _baked = false;
        Material = null;
        QueueRedraw();

        _bakeFrames = 0;
        if (!_bakeListening)
        {
            _bakeTick = Callable.From(OnFrameDrawn);
            RenderingServer.Singleton.Connect(RenderingServer.SignalName.FramePostDraw, _bakeTick);
            _bakeListening = true;
        }
    }

    // after the picture's frame was drawn (two frames, to be safe), the chunk switches to it
    private void OnFrameDrawn()
    {
        if (!IsInstanceValid(this) || _bakeView == null) { StopListening(); return; }
        if (++_bakeFrames < 2) return;
        StopListening();
        _baked = true;
        // the picture is drawn on a clear background, so its colours come out premultiplied by their alpha; this draws it
        // back the same as the rects were (inside the chunk every pixel is opaque, so this only matters at the edges)
        Material = _premult ??= new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.PremultAlpha };
        QueueRedraw();
        // the copy is no longer needed: the picture stays (the SubViewport does not draw again until Rebake)
        _bakePainter?.QueueFree();
        _bakePainter = null;
    }

    private void StopListening()
    {
        if (!_bakeListening) return;
        _bakeListening = false;
        if (RenderingServer.Singleton.IsConnected(RenderingServer.SignalName.FramePostDraw, _bakeTick))
            RenderingServer.Singleton.Disconnect(RenderingServer.SignalName.FramePostDraw, _bakeTick);
    }
}
