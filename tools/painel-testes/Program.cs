using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PainelTestes;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Painel());
    }
}

/// <summary>O resultado de uma execução: o que o teste imprimiu, as verificações e o tempo.</summary>
public sealed class Result
{
    public Suite Suite = null!;
    public int Passed, Total, Exit;
    public bool Skipped;
    public TimeSpan Time;
    public List<(bool Ok, string Text)> Checks = new();
    public List<string> Measures = new();
    public string LogFile = "";
    /// <summary>The run hit <see cref="Painel.RunLimit"/> and the process was killed.</summary>
    public bool TimedOut;
    public bool Ok => Skipped || (Exit == 0 && Total > 0 && Passed == Total);
    /// <summary>Why a run that is not Ok failed beyond its checks: the time limit, the exit code (also with every check passed, e.g. 8/8 with a non-zero exit) or no checks at all. Empty when Ok.</summary>
    public string Why => Ok ? "" : TimedOut ? $"limite de {Painel.RunLimit.TotalSeconds:0} s esgotado, processo encerrado (saída {Exit})" : Exit != 0 ? $"saída {Exit}" : Total == 0 ? "nenhuma verificação impressa" : "";
}

/// <summary>
/// A janela do Painel de Testes: Jogar, rodar os testes (com janela, para assistir o jogo se jogar sozinho, ou sem
/// janela, mais rápido), parar, e abrir o relatório. No fim de cada rodada escreve um relatório HTML (e um .md)
/// em production/qa/execucoes/&lt;data&gt;/ e o abre no navegador.
/// </summary>
public sealed class Painel : Form
{
    /// <summary>The time limit of each run (one Godot process); past it the process is killed and the run fails, with the limit named in the log and the report.</summary>
    public static readonly TimeSpan RunLimit = TimeSpan.FromMinutes(10);

    private readonly ComboBox _monitor = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly ComboBox _group = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 290 };
    private readonly ComboBox _seeds = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly CheckBox _slow = new() { Text = "Lento (para acompanhar)", AutoSize = true };
    private readonly TextBox _log = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Dock = DockStyle.Fill, Font = new Font("Consolas", 9.5f), BackColor = Color.FromArgb(22, 22, 18), ForeColor = Color.FromArgb(236, 229, 208) };
    private readonly Label _status = new() { AutoSize = true, Text = "Pronto." };
    private readonly ProgressBar _bar = new() { Width = 300, Height = 18 };
    private readonly Button _play = new() { Text = "▶  Jogar", Width = 150, Height = 40 };
    private readonly Button _all = new() { Text = "Rodar testes (com janela)", Width = 190, Height = 40 };
    private readonly Button _quick = new() { Text = "Prólogo + recuperação (com janela)", Width = 240, Height = 40 };
    private readonly Button _headless = new() { Text = "Rodar testes sem janela (rápido)", Width = 220, Height = 40 };
    private readonly Button _stop = new() { Text = "Parar", Width = 90, Height = 40, Enabled = false };
    private readonly Button _report = new() { Text = "Abrir último relatório", Width = 170, Height = 30 };
    private readonly Button _godotBtn = new() { Text = "Escolher o Godot…", Width = 140, Height = 30 };
    private readonly Button _showcase = new() { Text = "Vitrine", Width = 120, Height = 40 };
    private readonly Button _inspect = new() { Text = "Inspeção", Width = 120, Height = 40 };
    private readonly Button _gallery = new() { Text = "Galeria de elementos", Width = 170, Height = 40 };
    private readonly Button _testMap = new() { Text = "Laboratório de testes", Width = 170, Height = 40 };
    private FileSystemWatcher? _watchData;
    private readonly CheckBox _live = new() { Text = "Modo ao vivo: recompilar e reabrir ao salvar o código", AutoSize = true, Checked = true };
    private FileSystemWatcher? _watch;
    private System.Windows.Forms.Timer _debounce = new() { Interval = 900 };
    private Process? _game;
    private string _gameScene = "";
    private bool _building;
    private CancellationTokenSource? _cts;
    private Process? _running;
    private readonly string _root;
    private string _godot;
    private string _lastReport = "";

    private static readonly string SettingsFile = Path.Combine(AppContext.BaseDirectory, "PainelDeTestes.json");

    public Painel()
    {
        Text = "SpiritOfMurin — Painel de Testes";
        Width = 1240; Height = 760; StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(34, 32, 26); ForeColor = Color.FromArgb(236, 229, 208);
        _root = FindProject() ?? "";
        _godot = LoadGodot();

        for (int i = 0; i < Math.Max(1, Screen.AllScreens.Length); i++) _monitor.Items.Add($"Monitor {i + 1}");
        _monitor.SelectedIndex = Math.Min(1, _monitor.Items.Count - 1);
        _seeds.Items.AddRange(new object[] { "Semente 20261126", "Semente 777", "As duas sementes" }); _seeds.SelectedIndex = 2;
        // Protocolo Exclusivo pela janela: um grupo da lista (mais a unidade); "Todos" é o Protocolo Total
        _group.Items.Add(AllGroups);
        foreach (var g in Suites.Build(new[] { 20261126, 777 }, quick: false).Select(s => s.Group).Where(g => g != "Unidade").Distinct()) _group.Items.Add(g);
        _group.SelectedIndex = 0;
        foreach (var b in new[] { _play, _showcase, _inspect, _gallery, _testMap, _all, _quick, _headless, _stop, _report, _godotBtn }) { b.FlatStyle = FlatStyle.Flat; b.BackColor = Color.FromArgb(78, 56, 36); b.ForeColor = ForeColor; }
        foreach (var b in new[] { _play, _showcase, _inspect, _gallery, _testMap }) b.BackColor = Color.FromArgb(29, 94, 87);

        Label Caption(string t) => new() { Text = t, AutoSize = true, Padding = new Padding(0, 12, 4, 0) };
        var open = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(8), WrapContents = false };
        open.Controls.AddRange(new Control[] { Caption("Abrir:"), _play, _showcase, _inspect, _gallery, _testMap });
        var tests = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(8), WrapContents = false };
        tests.Controls.AddRange(new Control[] { Caption("Testes:"), _all, _quick, _headless, new Label { Text = "Grupo:", AutoSize = true, Padding = new Padding(4, 12, 0, 0) }, _group, _stop });
        var liveRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 30, Padding = new Padding(8, 2, 8, 2) };
        liveRow.Controls.Add(_live);
        var opts = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(8, 4, 8, 4), WrapContents = false };
        opts.Controls.AddRange(new Control[] { new Label { Text = "Janela no:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, _monitor, _seeds, _slow, _report, _godotBtn });
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(8, 6, 8, 4) };
        bottom.Controls.AddRange(new Control[] { _bar, _status });
        Controls.Add(_log); Controls.Add(bottom); Controls.Add(liveRow); Controls.Add(opts); Controls.Add(tests); Controls.Add(open);

        _play.Click += async (_, _) => await Launch("");
        _showcase.Click += async (_, _) => await Launch(ShowcaseScene);
        _inspect.Click += async (_, _) => await Launch(InspectScene);
        _gallery.Click += async (_, _) => await Launch(TestMapScene, "--galeria"); // everything side by side (its own journey file)
        _testMap.Click += async (_, _) => await Launch(TestMapScene, "--mapa-testes"); // the empty laboratory with its "Cenário de teste" menu
        _debounce.Tick += async (_, _) => { _debounce.Stop(); await Rebuild(); };
        StartWatch();
        _all.Click += async (_, _) => await RunAll(window: true, quick: false);
        _quick.Click += async (_, _) => await RunAll(window: true, quick: true);
        _headless.Click += async (_, _) => await RunAll(window: false, quick: false);
        _stop.Click += (_, _) => { _cts?.Cancel(); try { _running?.Kill(true); } catch { } };
        _report.Click += (_, _) => OpenLastReport();
        _godotBtn.Click += (_, _) => ChooseGodot();

        Log("SpiritOfMurin — Painel de Testes");
        Log(_root.Length > 0 ? $"Projeto: {_root}" : "Projeto não encontrado: deixe o PainelDeTestes.exe dentro da pasta do projeto (onde fica o project.godot).");
        Log(File.Exists(_godot) ? $"Godot: {_godot}" : "Godot não encontrado: clique em \"Escolher o Godot…\" e aponte o Godot_v4.7.2-stable_mono_win64_console.exe.");
        Log("");
        Log("ABRIR (cada botão compila o código antes):");
        Log("  ▶ Jogar: o jogo com a sua jornada normal (a tela inicial também tem o Laboratório e a Galeria).");
        Log("  Vitrine: todos os personagens, bichos e itens, por seção (PgDn/PgUp troca a seção): protagonista e um boneco que você controla; discípulo, Sênior e estátua do prólogo; moradores do Cais da Lanterna; guardiões das masmorras; coelhos, javalis e variantes, lobos do Atlas, raposa, pato, faisão, víbora, tartaruga, gafanhoto e louva-a-deus; cervos, lobos e falcões; bichos das cavernas; o ícone de cada item por aba da bolsa.");
        Log("  Inspeção: cada elemento do mundo no tamanho do jogo e em todos os estados (← → elemento, ↑ ↓ estado, J golpe, G rajada, A corpo passando); o personagem peça por peça (Tab arma, R roupa, C chapéu, Z pose, Q/E gira, Espaço anima); F abre a fauna com os números editáveis (1–9 e 0 trocam a página).");
        Log("  Galeria de elementos: a Planície com tudo lado a lado e o nome (itens, elementos em 3 estados, animais, encontros ao vivo, lago, portas da Gruta do Eco e da Masmorra do Sulco, placa do Cais da Lanterna, escavação) e tudo na bolsa.");
        Log("  Laboratório de testes: a Planície vazia com o menu \"Cenário de teste\" (pinheiro, rocha, javali, manada, alcateia, falcão, travessias, peças raras).");
        Log("  Galeria e Laboratório usam o arquivo próprio user://teste_mapa.json: a sua jornada não muda.");
        Log("TESTES: \"Grupo\" escolhe um grupo só (Protocolo Exclusivo, mais a unidade) ou todos (Protocolo Total). Com janela, você assiste o jogo se jogar sozinho no monitor escolhido; no fim o relatório abre no navegador.");
        Log("  Os testes usam saves e preferências próprios (user://teste_*.json): a sua jornada e as suas teclas não são tocadas.");
        Log("Modo ao vivo: com uma tela aberta pelo painel, salvar um .cs/.tscn em src/ ou um .json em assets/data/ recompila e reabre sozinho (uns segundos).");
        // linha de comando: PainelDeTestes.exe --auto [--sem-janela] [--rapido] roda sozinho e fecha (o relatório fica na pasta)
        var args = Environment.GetCommandLineArgs();
        // Protocolo Exclusivo (pedido do criador, 2026-11-29): --so=T08c,Faisões roda só os grupos cujo nome contém um desses
        // textos, mais os testes de unidade. Sem --so é o Protocolo Total (o jogo inteiro).
        _only = args.FirstOrDefault(a => a.StartsWith("--so="))?["--so=".Length..].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? Array.Empty<string>();
        if (args.Contains("--auto"))
            Shown += async (_, _) => { _noOpen = true; await RunAll(window: !args.Contains("--sem-janela"), quick: args.Contains("--rapido")); Close(); };
    }

    private bool _noOpen;
    private string[] _only = Array.Empty<string>();

    // ------------------------------------------------------------------ setup
    private static string? FindProject()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 6 && d != null; i++, d = d.Parent)
            if (File.Exists(Path.Combine(d.FullName, "project.godot"))) return d.FullName;
        return File.Exists(@"D:\Progr\SpiritOfMurin\project.godot") ? @"D:\Progr\SpiritOfMurin" : null;
    }

    private static string LoadGodot()
    {
        try { if (File.Exists(SettingsFile)) { var s = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(SettingsFile)); if (s != null && s.TryGetValue("godot", out var g) && File.Exists(g)) return g; } } catch { }
        string user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string guess = Path.Combine(user, @"Tools\Godot\4.7.2-stable-mono\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64_console.exe");
        if (File.Exists(guess)) return guess;
        try
        {
            var tools = Path.Combine(user, @"Tools\Godot");
            if (Directory.Exists(tools)) { var f = Directory.GetFiles(tools, "Godot_v4.7*_mono_win64_console.exe", SearchOption.AllDirectories).FirstOrDefault(); if (f != null) return f; }
        }
        catch { }
        return guess;
    }

    private void ChooseGodot()
    {
        using var dlg = new OpenFileDialog { Filter = "Godot .NET (console)|Godot*mono*console.exe|Executáveis|*.exe", Title = "Escolha o Godot_v4.7.2-stable_mono_win64_console.exe" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _godot = dlg.FileName;
        File.WriteAllText(SettingsFile, JsonSerializer.Serialize(new Dictionary<string, string> { ["godot"] = _godot }));
        Log($"Godot: {_godot}");
    }

    private void Log(string s)
    {
        if (InvokeRequired) { BeginInvoke(() => Log(s)); return; }
        _log.AppendText(s + Environment.NewLine);
    }

    private void SetBusy(bool busy)
    {
        foreach (var b in new[] { _play, _showcase, _inspect, _gallery, _testMap, _all, _quick, _headless, _godotBtn }) b.Enabled = !busy;
        _group.Enabled = !busy;
        _stop.Enabled = busy;
    }

    private bool Ready()
    {
        if (_root.Length == 0) { MessageBox.Show(this, "Não achei o project.godot. Deixe o PainelDeTestes.exe na pasta do projeto.", "Painel de Testes"); return false; }
        if (!File.Exists(_godot)) { MessageBox.Show(this, "Não achei o Godot. Clique em \"Escolher o Godot…\".", "Painel de Testes"); return false; }
        return true;
    }

    // ------------------------------------------------------------------ play
    /// <summary>
    /// Compiles the game's C# (dotnet build). The game only shows a code change after this: the editor's F5
    /// compiles by itself, a plain run of Godot does not. Errors go to the log (file, line, message).
    /// </summary>
    private async Task<bool> Build()
    {
        Log("Compilando o código…");
        var psi = new ProcessStartInfo("dotnet") { WorkingDirectory = _root, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true, StandardOutputEncoding = Encoding.UTF8 };
        foreach (var a in new[] { "build", Path.Combine(_root, "SpiritOfMurin.csproj"), "-nologo", "-v", "q", "-clp:NoSummary" }) psi.ArgumentList.Add(a);
        var sw = Stopwatch.StartNew();
        string text;
        try
        {
            using var p = Process.Start(psi)!;
            var o = p.StandardOutput.ReadToEndAsync(); var e = p.StandardError.ReadToEndAsync();
            await p.WaitForExitAsync();
            text = await o + await e;
            if (p.ExitCode == 0) { Log($"Compilado ({sw.Elapsed.TotalSeconds:0.0} s)."); return true; }
        }
        catch (Exception ex) { Log("Não consegui rodar o dotnet: " + ex.Message); return false; }
        Log("ERRO DE COMPILAÇÃO — o jogo continua com a versão anterior até corrigir:");
        foreach (var line in text.Split('\n').Select(l => l.Trim()).Where(l => l.Contains(": error ")).Distinct().Take(15))
        {
            var m = Regex.Match(line, @"([^\\/]+\.cs)\((\d+),(\d+)\): error (\w+): (.*?)( \[.*)?$");
            Log(m.Success ? $"   {m.Groups[1].Value} linha {m.Groups[2].Value}: {m.Groups[5].Value}" : "   " + line);
        }
        return false;
    }

    /// <summary>The Planície scene, opened as the Galeria de elementos (--galeria) or the empty laboratory (--mapa-testes); journey in user://teste_mapa.json.</summary>
    private const string TestMapScene = "res://src/Plains/Plains.tscn";
    private const string ShowcaseScene = "res://src/Dev/Vitrine.tscn", InspectScene = "res://src/Dev/Inspecao.tscn";
    private const string AllGroups = "Todos os grupos (Protocolo Total)";
    private string _gameArg = "";

    /// <summary>Compiles and opens the game ("" = the normal start) or a scene, with an optional game argument.</summary>
    private async Task Launch(string scene, string arg = "")
    {
        if (!Ready() || _building) return;
        _building = true; SetBusy(true);
        try
        {
            if (!await Build()) { MessageBox.Show(this, "O código tem erro de compilação. Veja as linhas no painel.", "Painel de Testes"); return; }
            Start(scene, arg);
        }
        finally { _building = false; SetBusy(false); }
    }

    private void Start(string scene, string arg = "")
    {
        try { if (_game != null && !_game.HasExited) _game.Kill(true); } catch { }
        string gui = _godot.Replace("_console.exe", ".exe");
        if (!File.Exists(gui)) gui = _godot;
        var psi = new ProcessStartInfo(gui) { WorkingDirectory = _root, UseShellExecute = false };
        psi.ArgumentList.Add("--path"); psi.ArgumentList.Add(_root);
        if (scene.Length > 0) { psi.ArgumentList.Add("--resolution"); psi.ArgumentList.Add(scene == InspectScene ? "1280x960" : "1280x720"); psi.ArgumentList.Add(scene); }
        if (arg.Length > 0) { psi.ArgumentList.Add("--"); psi.ArgumentList.Add(arg); }
        _game = Process.Start(psi); _gameScene = scene; _gameArg = arg;
        Log(scene == InspectScene ? "Inspeção aberta."
            : scene == ShowcaseScene ? "Vitrine aberta: PgDn/PgUp troca a seção, Home volta ao topo."
            : arg == "--galeria" ? "Galeria de elementos aberta: tudo lado a lado com o nome a oeste da clareira, e tudo na bolsa. Usa user://teste_mapa.json; a sua jornada não muda."
            : arg == "--mapa-testes" ? "Laboratório de testes aberto: escolha o cenário no menu do alto. Usa user://teste_mapa.json; a sua jornada não muda."
            : "Jogo aberto (a sua jornada normal).");
    }

    // modo ao vivo: a saved .cs (or game data) rebuilds and reopens what the panel opened
    private void StartWatch()
    {
        if (_root.Length == 0) return;
        _watch = new FileSystemWatcher(Path.Combine(_root, "src")) { IncludeSubdirectories = true, Filter = "*.*", NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName };
        FileSystemEventHandler h = (_, e) =>
        {
            if (!_live.Checked || !(e.FullPath.EndsWith(".cs") || e.FullPath.EndsWith(".tscn"))) return;
            BeginInvoke(() => { _debounce.Stop(); _debounce.Start(); });
        };
        _watch.Changed += h; _watch.Created += h; _watch.Renamed += (o, e) => h(o, e);
        _watch.EnableRaisingEvents = true;
        // the game's data too (assets/data/**.json: elements, items, tuning): saving one reopens what is open
        string data = Path.Combine(_root, "assets", "data");
        if (Directory.Exists(data))
        {
            _watchData = new FileSystemWatcher(data) { IncludeSubdirectories = true, Filter = "*.json", NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName };
            FileSystemEventHandler hd = (_, _) => { if (_live.Checked) BeginInvoke(() => { _debounce.Stop(); _debounce.Start(); }); };
            _watchData.Changed += hd; _watchData.Created += hd;
            _watchData.EnableRaisingEvents = true;
        }
    }

    private async Task Rebuild()
    {
        if (_building || _cts != null && !_cts.IsCancellationRequested && _stop.Enabled) return;
        bool open = _game != null && !_game.HasExited;
        Log("");
        Log($"{DateTime.Now:HH:mm:ss} código salvo.");
        _building = true;
        try
        {
            if (!await Build()) return;
            if (open) { Start(_gameScene, _gameArg); Log("Reaberto com o código novo."); }
            else Log("Pronto. Abra o jogo, a vitrine, a inspeção, a galeria ou o laboratório para ver.");
        }
        finally { _building = false; }
    }

    // ------------------------------------------------------------------ tests
    private async Task RunAll(bool window, bool quick)
    {
        if (!Ready()) return;
        if (!await Build()) { Log("Os testes não rodaram: corrija o erro de compilação."); return; }
        int[] seeds = _seeds.SelectedIndex switch { 0 => new[] { 20261126 }, 1 => new[] { 777 }, _ => new[] { 20261126, 777 } };
        var suites = Suites.Build(seeds, quick);
        var only = _only;
        if (only.Length == 0 && _group.SelectedItem is string g && g != AllGroups) only = new[] { g };
        if (only.Length > 0) suites = suites.Where(s => s.Group == "Unidade" || only.Any(o => s.Group.Contains(o, StringComparison.OrdinalIgnoreCase))).ToList();
        Log(only.Length > 0 ? $"Protocolo Exclusivo: só {string.Join(", ", only)} (e os testes de unidade)." : "Protocolo Total: o jogo inteiro.");
        int screen = _monitor.SelectedIndex; // Godot numbers screens from 0
        bool slow = _slow.Checked;
        string stamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string dir = Path.Combine(_root, "production", "qa", "execucoes", stamp);
        Directory.CreateDirectory(dir);
        _cts = new CancellationTokenSource();
        SetBusy(true);
        _bar.Maximum = suites.Count; _bar.Value = 0;
        var results = new List<Result>();
        var started = DateTime.Now;
        Log(""); Log($"=== {(window ? $"Com janela no monitor {screen + 1}" : "Sem janela")} · {suites.Count} execuções · {DateTime.Now:dd/MM/yyyy HH:mm} ===");
        for (int i = 0; i < suites.Count; i++)
        {
            if (_cts.IsCancellationRequested) break;
            var s = suites[i];
            _status.Text = $"{i + 1}/{suites.Count}: {s.Group} · {s.Name}";
            if (!window && s.WindowOnly)
            {
                results.Add(new Result { Suite = s, Skipped = true });
                Log($"[--]  {s.Group} · {s.Name}: só com janela (pulado)");
                _bar.Value = i + 1; continue;
            }
            var r = await RunOne(s, window, screen, slow, dir, _cts.Token);
            results.Add(r);
            Log($"[{(r.Ok ? "OK" : "FALHA")}]  {s.Group} · {s.Name}: {r.Passed}/{r.Total} ({r.Time.TotalSeconds:0} s){(r.Why.Length > 0 ? " — " + r.Why : "")}");
            foreach (var c in r.Checks.Where(c => !c.Ok)) Log($"        FALHOU: {c.Text}");
            _bar.Value = i + 1;
        }
        bool stopped = _cts.IsCancellationRequested;
        _lastReport = Report.Write(dir, results, window, screen, seeds, DateTime.Now - started, stopped, _godot);
        int fails = results.Count(r => !r.Ok);
        int skips = results.Count(r => r.Skipped);
        string summary = stopped ? "Parado antes do fim."
            : fails == 0 && skips == 0 ? "Todos os testes passaram."
            : fails == 0 ? $"Sem falhas, mas {skips} execução(ões) puladas (só com janela): aprovação incompleta."
            : $"{fails} execução(ões) com falha{(skips > 0 ? $" e {skips} puladas (só com janela)" : "")}.";
        _status.Text = summary; Log(summary); Log($"Relatório: {_lastReport}");
        SetBusy(false);
        if (!_noOpen) OpenLastReport();
    }

    private async Task<Result> RunOne(Suite s, bool window, int screen, bool slow, string dir, CancellationToken ct)
    {
        var r = new Result { Suite = s };
        var psi = new ProcessStartInfo(_godot) { WorkingDirectory = _root, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true, StandardOutputEncoding = Encoding.UTF8 };
        psi.ArgumentList.Add("--path"); psi.ArgumentList.Add(_root);
        if (window) { foreach (var a in new[] { "--windowed", "--resolution", "1280x720", "--screen", screen.ToString() }) psi.ArgumentList.Add(a); }
        else psi.ArgumentList.Add("--headless");
        psi.ArgumentList.Add(s.Scene);
        psi.ArgumentList.Add("--");
        foreach (var a in s.Args) psi.ArgumentList.Add(a);
        if (slow && window) psi.ArgumentList.Add("--lento");
        var sw = Stopwatch.StartNew();
        var output = new StringBuilder();
        using var p = new Process { StartInfo = psi };
        p.OutputDataReceived += (_, e) => { if (e.Data != null) lock (output) output.AppendLine(e.Data); };
        p.ErrorDataReceived += (_, e) => { if (e.Data != null) lock (output) output.AppendLine(e.Data); };
        p.Start(); _running = p;
        p.BeginOutputReadLine(); p.BeginErrorReadLine();
        try { await p.WaitForExitAsync(ct).WaitAsync(RunLimit, ct); }
        catch (TimeoutException) { r.TimedOut = true; try { p.Kill(true); } catch { } }
        catch { try { p.Kill(true); } catch { } }
        _running = null;
        r.Time = sw.Elapsed;
        r.Exit = p.HasExited ? p.ExitCode : -1;
        string text; lock (output) text = output.ToString();
        string safe = Regex.Replace($"{s.Group}-{s.Name}", @"[^\w\-]+", "_");
        r.LogFile = Path.Combine(dir, safe + ".log");
        File.WriteAllText(r.LogFile, text);
        foreach (var line in text.Split('\n'))
        {
            string l = line.TrimEnd('\r');
            if (l.StartsWith("OK  ") || l.StartsWith("OK ")) r.Checks.Add((true, l[3..].Trim()));
            else if (l.StartsWith("FAIL")) r.Checks.Add((false, l[4..].Trim()));
            else if (l.StartsWith("MEDIDA")) r.Measures.Add(l[6..].Trim());
            var m = Regex.Match(l, @"(\d+)/(\d+) OK");
            if (m.Success) { r.Passed = int.Parse(m.Groups[1].Value); r.Total = int.Parse(m.Groups[2].Value); }
        }
        if (r.Total == 0 && r.Checks.Count > 0) { r.Total = r.Checks.Count; r.Passed = r.Checks.Count(c => c.Ok); }
        return r;
    }

    private void OpenLastReport()
    {
        if (_lastReport.Length == 0)
        {
            var dir = Path.Combine(_root, "production", "qa", "execucoes");
            if (Directory.Exists(dir)) _lastReport = Directory.GetDirectories(dir).OrderBy(d => d).Select(d => Path.Combine(d, "relatorio.html")).LastOrDefault(File.Exists) ?? "";
        }
        if (_lastReport.Length > 0 && File.Exists(_lastReport)) Process.Start(new ProcessStartInfo(_lastReport) { UseShellExecute = true });
        else Log("Nenhum relatório ainda.");
    }
}
