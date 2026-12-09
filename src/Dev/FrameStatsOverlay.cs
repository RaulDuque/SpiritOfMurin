using System;
using System.Linq;
using System.Text;
using Godot;

namespace SpiritOfMurin.Dev;

/// <summary>
/// Contador de desempenho só para depuração. DESLIGADO por padrão: só existe em build de debug (editor ou template de
/// debug) ou com <c>--fps</c> na linha de comando (depois de <c>--</c>), e só aparece depois de F3 (ou já visível com
/// <c>--fps</c>). F3 liga e desliga. Mostra no canto superior esquerdo: FPS, frame time médio e pior quadro do último
/// segundo (ms), tempo de física e de processo do último quadro, nós, objetos, bichos (grupo "creatures") e chamadas de
/// desenho.
/// <para>
/// Custo: desligado, não processa nada (<c>SetProcess(false)</c>). Ligado, o quadro não aloca: os tempos vão para um
/// anel de <c>float</c> pré-alocado (<c>Time.GetTicksUsec</c>) e o texto é remontado no máximo 4×/s num único
/// <see cref="StringBuilder"/> reutilizado; a única alocação é a string entregue ao <see cref="Label"/>, até 4×/s.
/// </para>
/// </summary>
public partial class FrameStatsOverlay : CanvasLayer
{
    /// <summary>A tecla que liga e desliga o contador.</summary>
    public const Key ToggleKey = Key.F3;

    private const int RingSize = 1024;          // mais de 1 s mesmo a 600 fps
    private const ulong RefreshUsec = 250_000;  // texto 4x por segundo
    private const double WindowMs = 1000.0;

    private readonly float[] _ring = new float[RingSize];
    private readonly StringBuilder _sb = new(200);
    private int _head, _count;
    private ulong _lastUsec, _lastRefresh;
    private Label _label = null!;

    /// <summary>Cria o contador em <paramref name="host"/> se for build de debug ou se <c>--fps</c> foi passado; senão não faz nada.</summary>
    public static FrameStatsOverlay? Attach(Node host)
    {
        if (!OS.IsDebugBuild() && !HasFpsArg()) return null;
        var o = new FrameStatsOverlay();
        host.AddChild(o);
        return o;
    }

    private static bool HasFpsArg() => OS.GetCmdlineUserArgs().Concat(OS.GetCmdlineArgs()).Any(a => a == "--fps");

    /// <inheritdoc />
    public override void _Ready()
    {
        Layer = 127;
        ProcessMode = ProcessModeEnum.Always;
        _label = new Label
        {
            Position = new Vector2(6, 4),
            MouseFilter = Control.MouseFilterEnum.Ignore,
            LabelSettings = new LabelSettings { FontSize = 12, FontColor = new Color(0.85f, 1f, 0.85f), OutlineSize = 4, OutlineColor = new Color(0, 0, 0, 0.9f) },
            Visible = HasFpsArg(),
        };
        AddChild(_label);
        SetProcess(_label.Visible);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent e)
    {
        if (e is not InputEventKey { Pressed: true, Echo: false, Keycode: ToggleKey }) return;
        _label.Visible = !_label.Visible;
        _lastUsec = 0; _count = 0; _head = 0; // a janela de 1 s recomeça: o tempo desligado não conta como quadro lento
        SetProcess(_label.Visible);
        GetViewport().SetInputAsHandled();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        ulong now = Time.GetTicksUsec();
        if (_lastUsec != 0)
        {
            _ring[_head] = (now - _lastUsec) / 1000f;
            _head = (_head + 1) % RingSize;
            if (_count < RingSize) _count++;
        }
        _lastUsec = now;
        if (now - _lastRefresh < RefreshUsec) return;
        _lastRefresh = now;
        Refresh();
    }

    private void Refresh()
    {
        double sum = 0, worst = 0; int n = 0;
        for (int i = 0, idx = _head; i < _count && sum < WindowMs; i++)
        {
            idx = (idx - 1 + RingSize) % RingSize;
            float v = _ring[idx];
            sum += v; n++;
            if (v > worst) worst = v;
        }
        if (n == 0) return;
        double avg = sum / n;
        _sb.Clear();
        _sb.Append("FPS ").Append((int)Math.Round(1000.0 / avg)).Append("  ");
        F1(_sb, avg); _sb.Append(" ms (pior "); F1(_sb, worst); _sb.Append(")\n");
        _sb.Append("fis "); F1(_sb, Performance.GetMonitor(Performance.Monitor.TimePhysicsProcess) * 1000.0);
        _sb.Append(" ms  proc "); F1(_sb, Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000.0); _sb.Append(" ms\n");
        _sb.Append("nos ").Append((int)Performance.GetMonitor(Performance.Monitor.ObjectNodeCount))
           .Append("  obj ").Append((int)Performance.GetMonitor(Performance.Monitor.ObjectCount))
           .Append("  bichos ").Append(GetTree().GetNodeCountInGroup("creatures"))
           .Append("  draws ").Append((int)Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame));
        _label.Text = _sb.ToString();
    }

    /// <summary>Um decimal, sem alocar e sem depender da cultura.</summary>
    private static void F1(StringBuilder sb, double v)
    {
        if (v < 0 || double.IsNaN(v)) v = 0;
        int t = (int)Math.Round(v * 10.0);
        sb.Append(t / 10).Append('.').Append(t % 10);
    }
}
