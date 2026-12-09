using Godot;
using SpiritOfMurin.Dungeons;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

public partial class JucaViajante : Node2D, IPlaceUse
{
    private float _time;
    private int _facing = 1;
    private bool _working;
    private bool _moving;
    private GenteAtividade _activity = GenteAtividade.Idle;
    private AudioStreamPlayer2D? _whistle;
    private readonly System.Collections.Generic.Queue<Vector2> _prints = new();
    private Vector2? _lastPrint;
    public bool ShowPrints { get; set; }
    /// <summary>The pose state supplied to the shared people drawing.</summary>
    public GenteAtividade Activity { get => _activity; set => _activity = value; }

    public void Whistle(float reach)
    {
        if (_whistle == null)
        {
            const int sampleRate = 22050;
            const float seconds = 0.42f;
            var samples = new byte[(int)(sampleRate * seconds) * 2];
            float phase = 0;
            for (int i = 0; i < samples.Length / 2; i++)
            {
                float elapsed = (float)i / sampleRate;
                float note = Mathf.PosMod(elapsed, 0.21f) / 0.21f;
                float frequency = elapsed < 0.21f ? 860 : 1050;
                phase += Mathf.Tau * (frequency + 90 * note) / sampleRate;
                float envelope = Mathf.Sin(Mathf.Pi * note);
                short value = (short)(Mathf.Sin(phase) * envelope * 4800);
                samples[i * 2] = unchecked((byte)value);
                samples[i * 2 + 1] = unchecked((byte)(value >> 8));
            }
            _whistle = new AudioStreamPlayer2D
            {
                MaxDistance = reach,
                Stream = new AudioStreamWav
                {
                    Format = AudioStreamWav.FormatEnum.Format16Bits,
                    MixRate = sampleRate,
                    Data = samples
                }
            };
            AddChild(_whistle);
        }
        _whistle.Play();
    }

    public void ResetPrints()
    {
        _prints.Clear();
        _lastPrint = null;
    }

    public string UseName => "Juca dos Covos";
    public float UseReach => 6;
    public bool Usable => Visible;
    public string UseHint(Vector2 at) => Bindings.F("[use] · falar com Juca");

    public void Place(Vector2 at, bool working, bool moving, float dt)
    {
        float dx = at.X - Position.X;
        if (Mathf.Abs(dx) > 0.1f) _facing = dx < 0 ? -1 : 1;
        Position = at;
        _working = working;
        _moving = moving;
        if (moving && (_lastPrint is not { } previous || previous.DistanceSquaredTo(at) >= 14 * 14))
        {
            _prints.Enqueue(at + new Vector2(_prints.Count % 2 == 0 ? -3 : 3, 0));
            if (_prints.Count > 12) _prints.Dequeue();
            _lastPrint = at;
        }
        _time += dt;
        QueueRedraw();
    }

    public override void _Draw()
    {
        int stride = _moving ? Mathf.RoundToInt(Mathf.Sin(_time * 15) * 2) : 0;
        if (ShowPrints)
            foreach (Vector2 mark in _prints)
            {
                var point = ToLocal(mark);
                DrawRect(new Rect2(point.X - 1, point.Y - 3, 3, 5), new Color("#b4a480"));
                DrawRect(new Rect2(point.X - 1, point.Y - 1, 3, 1), new Color("#62513c"));
            }
        JucaArt.Draw(this, _facing, stride, _working, Mathf.PosMod(_time, 2f) >= 1f, Activity, _time);
    }
}

public partial class CreekTrailSign : Node2D, IPlaceUse
{
    public string UseName => "Trilha do Riacho";
    public float UseReach => 8;
    public bool Usable => true;
    public string UseHint(Vector2 at) => Bindings.F("[use] · ir à trilha do Cais");
    public override void _Draw() => TrilhaArt.DrawPost(this);
}

public partial class CreekTrailPost : Node2D
{
    public override void _Draw() => TrilhaArt.DrawPost(this);
}
