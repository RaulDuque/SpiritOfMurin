using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// desempenho (P1, 2026-12-09): the ground of a chunk is ~18-20 thousand small rects. Drawn straight on the chunk, the
/// renderer walks all of them again every frame, even though the ground never changes. So the same drawing
/// (<see cref="PaintGround"/>, untouched) runs a few frames in a picture of its own (a SubViewport), the picture is copied
/// into a plain texture of the chunk (an ImageTexture), the SubViewport is freed, and the chunk then shows that texture:
/// one texture instead of ~20k rects.
/// <para>Until the texture is ready, and whenever a bake comes out empty, the chunk draws the ground straight, as before:
/// the ground is never missing, and the check counters (<see cref="FringePixels"/>, <see cref="CornerPixels"/>) are filled
/// the same way. <see cref="Rebake"/> paints it again when the ground ever changes.</para>
/// <para>The picture has its own canvas: the day/night tint (CanvasModulate) and the lights fall on the chunk's texture in
/// the world, exactly as they fell on the rects.</para>
/// <para>Fix (2026-12-09): the first version showed the SubViewport's own texture after an update-once render; in the game
/// it came out empty (the ground looked black: the clear colour behind it). Now the bake renders for a few frames,
/// is read back and checked (the chunk's middle must be opaque ground) before the chunk switches to it.</para>
/// </summary>
public partial class ChunkGround
{
    /// <summary>Room around the chunk in the picture: hoof prints and cairns near the edge draw up to ~35 px past it.</summary>
    private const int BakePad = 40;
    /// <summary>Frames the SubViewport renders before it is read back.</summary>
    private const int BakeFrames = 3;
    /// <summary>Tries before the chunk gives up and keeps drawing straight.</summary>
    private const int BakeTries = 3;

    private bool _painter;              // a copy inside the picture: it only paints its part
    private ChunkGround? _owner;        // a painter's chunk (its tiles, its counters)
    private int _part;                  // the part a painter paints (see PartCount)
    private bool _counted;              // a painter added its fringe counts to the chunk
    private int _partsAdded;            // painters in the picture so far
    private int _bakeFringe, _bakeCorner; // the painters' counts, shown once the picture is ready
    private const int MaxPartsPerFrame = 2;
    private static long _partsFrame = -1;
    private static int _partsThisFrame;
    private static long _nearPaintFrame = -10; // last frame a chunk on screen still had parts to paint
    private ImageTexture? _bakedTex;    // the ground, ready to show (null: draw straight)
    private SubViewport? _bakeView;
    private int _bakeFrames, _bakeTry;
    private Callable _bakeTick;
    private bool _bakeListening;
    private const int MaxReadsPerFrame = 3;
    private static long _readsFrame = -1;
    private static int _readsThisFrame;

    /// <summary>Chunks whose bake came out empty every try and draw straight (checks; should stay 0).</summary>
    public static int BakeFailures { get; private set; }

    /// <summary>True once the chunk shows its baked texture (checks).</summary>
    public bool Baked => _bakedTex != null;

    private bool _bakeGaveUp;

    /// <summary>
    /// P3: a chunk built ahead of the player (streamed, off screen) draws nothing until its picture is ready, so its ground
    /// is painted once (in the bake), not twice. <see cref="ShowNow"/> (the player came close first) or a failed bake
    /// make it draw straight.
    /// </summary>
    public bool Deferred { get; set; }

    /// <summary>Draws the ground straight now if the picture is not ready (the chunk is about to be seen).</summary>
    public void ShowNow()
    {
        if (!Deferred) return;
        Deferred = false;
        if (_bakedTex == null) QueueRedraw();
    }

    /// <inheritdoc />
    public override void _EnterTree()
    {
        // first entry, or back in the tree with a bake cut short: (re)bake. Deferred: no children are added while entering.
        if (_painter || _bakedTex != null || _bakeListening || _bakeGaveUp) return;
        Callable.From(() => { if (IsInstanceValid(this) && IsInsideTree() && _bakedTex == null && !_bakeListening) Rebake(); }).CallDeferred();
    }

    /// <inheritdoc />
    public override void _ExitTree() { StopListening(); FreeBakeView(); }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (_bakedTex != null)
        {
            DrawTexture(_bakedTex, new Vector2(-BakePad, -BakePad));
            return;
        }
        if (_painter)
        {
            _fringeCount = _cornerCount = 0;
            PaintPart(_part);
            if (!_counted && _owner != null) { _counted = true; _owner._bakeFringe += _fringeCount; _owner._bakeCorner += _cornerCount; }
            return;
        }
        if (Deferred) return; // streamed, off screen: the picture comes first
        PaintGround();
    }

    /// <summary>Paints the texture again (call when the ground of this chunk changes). Until it is ready, the ground is drawn straight.</summary>
    public void Rebake()
    {
        if (_painter || Data == null || Gen == null) return;
        _bakedTex = null;   // straight drawing until the new texture is ready
        _near = null;       // P3: the tiles may have changed: read them again
        FringePixels = 0;   // the straight drawing counts them again
        CornerPixels = 0;
        QueueRedraw();
        _bakeTry = 0;
        _bakeGaveUp = false;
        StartBakeView();
        if (!_bakeListening)
        {
            _bakeTick = Callable.From(OnFrameDrawn);
            RenderingServer.Singleton.Connect(RenderingServer.SignalName.FramePostDraw, _bakeTick);
            _bakeListening = true;
        }
    }

    // a fresh SubViewport; the painters (one per part, in order) are added a few per frame by OnFrameDrawn, and it renders
    // every frame until it is read back
    private void StartBakeView()
    {
        FreeBakeView();
        int size = Data.Size * Gen.Settings.TileSize + 2 * BakePad;
        _bakeView = new SubViewport
        {
            Name = "Bake",
            Size = new Vector2I(size, size),
            TransparentBg = true,
            RenderTargetClearMode = SubViewport.ClearMode.Always,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
            CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
        };
        AddChild(_bakeView);
        _bakeFrames = 0;
        _partsAdded = 0;
        _bakeFringe = _bakeCorner = 0;
    }

    // after the picture rendered a few frames, read it back, check it and switch the chunk to it
    private void OnFrameDrawn()
    {
        if (!IsInstanceValid(this) || _bakeView == null) { StopListening(); return; }
        long frame = Engine.GetFramesDrawn();
        int parts = PartCount;
        if (_partsAdded < parts)
        {
            // P3: painting a part costs a few ms (noise and ~2k rects): at most a couple per frame over all chunks, so a
            // new row of chunks is spread over frames instead of one long frame. Each painter draws on its next frame.
            if (frame != _partsFrame) { _partsFrame = frame; _partsThisFrame = 0; }
            // the chunks on screen (not Deferred) take the budget first: a streamed one waits while any of them still paints
            if (!Deferred) _nearPaintFrame = frame;
            else if (frame - _nearPaintFrame <= 1) return;
            while (_partsAdded < parts && _partsThisFrame < MaxPartsPerFrame)
            {
                _partsThisFrame++;
                int p = _partsAdded++;
                _bakeView.AddChild(new ChunkGround { Data = Data, Gen = Gen, _painter = true, _owner = this, _part = p, Position = new Vector2(BakePad, BakePad), Name = $"Painter{p}" });
            }
            _bakeFrames = 0;
            return;
        }
        if (++_bakeFrames < BakeFrames) return;
        // a read-back waits for the GPU: at most a few per frame, so a row of new chunks does not hitch in one frame
        if (frame != _readsFrame) { _readsFrame = frame; _readsThisFrame = 0; }
        if (_readsThisFrame >= MaxReadsPerFrame) return;
        _readsThisFrame++;

        Image? img = _bakeView.GetTexture()?.GetImage();
        if (img != null && !img.IsEmpty() && HasGround(img))
        {
            _bakedTex = ImageTexture.CreateFromImage(img);
            img.Dispose(); // P2: the 592×592 read-back is no longer needed (the texture has its copy)
            FringePixels = _bakeFringe; // the painters' counts: the same drawing, counted once
            CornerPixels = _bakeCorner;
            _near = null; // the tiles were for the painting only
            StopListening();
            FreeBakeView();
            QueueRedraw();
            return;
        }

        img?.Dispose(); // P2: nor on the failure path
        // empty: try again a couple of times, then keep drawing straight (slower, never missing)
        if (++_bakeTry < BakeTries) { _bakeFrames = 0; return; }
        StopListening();
        FreeBakeView();
        _bakeGaveUp = true;
        BakeFailures++;
        if (Deferred) { Deferred = false; QueueRedraw(); } // never missing: draw it straight
        if (BakeFailures == 1) GD.PushWarning($"ChunkGround: bake came out empty for {Name}; drawing the ground straight.");
    }

    // the chunk's own area is always fully covered by ground: an empty or clear sample there means the bake did not render
    private static bool HasGround(Image img)
    {
        int w = img.GetWidth(), h = img.GetHeight();
        if (w <= 2 * BakePad || h <= 2 * BakePad) return false;
        int inner = w - 2 * BakePad;
        for (int i = 1; i <= 3; i++)
            for (int j = 1; j <= 3; j++)
            {
                Color c = img.GetPixel(BakePad + inner * i / 4, BakePad + inner * j / 4);
                if (c.A < 0.99f || c.R + c.G + c.B < 0.05f) return false; // the ground has no black or clear pixel
            }
        return true;
    }

    private void FreeBakeView()
    {
        if (_bakeView == null) return;
        if (IsInstanceValid(_bakeView)) _bakeView.QueueFree();
        _bakeView = null;
    }

    private void StopListening()
    {
        if (!_bakeListening) return;
        _bakeListening = false;
        if (RenderingServer.Singleton.IsConnected(RenderingServer.SignalName.FramePostDraw, _bakeTick))
            RenderingServer.Singleton.Disconnect(RenderingServer.SignalName.FramePostDraw, _bakeTick);
    }
}
