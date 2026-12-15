using System.Collections.Generic;
using SpiritOfMurin.Save;
using System.Linq;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;
using SpiritOfMurin.World;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private System.Collections.Generic.List<int[]>? _suspendedTrail;
    private const string JucaClue = "juca-dos-covos";
    private JucaViajante? _juca;
    private CreekTrailSettings? _trailSettings;
    private readonly HashSet<Node2D> _trailAnimals = new();
    private readonly Queue<Vector2I> _jucaDetour = new();
    private readonly HashSet<Vector2I> _trailObstacles = new();
    private Vector2[] _jucaVillageRoute = System.Array.Empty<Vector2>();
    private int _yieldSide;
    private int _routeKey, _shiftDay = -1, _jucaRejoin;
    private float _progress, _dangerHold, _retry, _greeting, _yield, _gateProgress;
    private bool _onShift, _returning, _arrived, _heard, _working, _retreat;
    private SaveData.TrailShift? _resume;
    private Vector2I? _probe;
    private string _probeId = "";
    private float _turnPause, _returnStart;
    private bool _approachGate;
    private bool _trailNoticed;

    private sealed class CreekTrailSettings
    {
        public float Depart { get; set; }
        public float Arrive { get; set; }
        public float Leave { get; set; }
        public float Return { get; set; }
        public float ArrivalGoal { get; set; }
        public string WorkingLine { get; set; } = "";
        public string ReturnLine { get; set; } = "";
        public float WhistleTiles { get; set; }
        public float DangerTiles { get; set; }
        public string FirstLine { get; set; } = "";
        public string NextLine { get; set; } = "";
        public string Note { get; set; } = "";
    }

    private Vector2 TrailCenter(Vector2I tile)
    {
        int size = Gen.Settings.TileSize;
        return new Vector2((tile.X + 0.5f) * size, (tile.Y + 0.5f) * size);
    }

    private void BuildCreekTrail(SaveData.TrailShift? saved)
    {
        var route = World.State.CreekTrail;
        if (route.Count < 2) return;
        const string path = "res://assets/data/plains/plains_trilha.json";
        _trailSettings = JsonSerializer.Deserialize<CreekTrailSettings>(
            Godot.FileAccess.GetFileAsString(path), PlainsGenSettings.Json);
        _routeKey = Gen.Seed;
        foreach (var tile in route)
            _routeKey = unchecked((_routeKey * 397 ^ tile.X) * 397 ^ tile.Y);
        if (saved != null && saved.Route == _routeKey && saved.Day == VillageDawns
            && float.IsFinite(saved.Progress) && saved.Progress >= 0 && saved.Progress <= route.Count - 1
            && saved.Direction is -1 or 1 && saved.Phase is "up" or "work" or "back" or "home" or "closed")
            _resume = saved;

        var post = route[0];
        foreach (var d in PlainsGenerator.TrailDirections)
        {
            var t = post + d;
            if (Gen.IsCreekTrail(t) || Gen.TileAt(t.X,t.Y) is TileKind.Ford or TileKind.Water
                || !Gen.TrailClear(t) || World.State.DigOf(DigRules.SpotId(t)) != null) continue;
            post = t;
            break;
        }
        World.Objects.AddChild(new CreekTrailPost { Name = "PosteDoVau",
            Position = TrailCenter(post) + (post == route[0] ? new Vector2(-11, -6) : Vector2.Zero) });
        _juca = new JucaViajante { Name = "JucaDosCovos", Visible = false };
        World.Objects.AddChild(_juca);
    }

    private void SetupTestCreekTrail()
    {
        if (!Gallery || World.State.CreekTrail.Count == 0) return;
        var at = TestAreaPixel(TestArea.Position.X + 18, TestArea.Position.Y + 7);
        World.Objects.AddChild(new CreekTrailSign { Name = "Mapa_trilha_do_riacho", Position = at });
        Title("TRILHA DO RIACHO · interaja com a placa para ir ao caminho do Cais", at + new Vector2(-220, 18));
    }

    private bool UseCreekTrailSign()
    {
        if (World.State.CreekTrail.Count == 0) return false;
        Player.GlobalPosition = TrailCenter(World.State.CreekTrail[0]);
        World.UpdateAround(Player.GlobalPosition);
        Player.GetNode<Camera2D>("Camera").ResetSmoothing();
        Hud.Toast("Início da Trilha do Riacho.");
        return true;
    }

    private bool TalkToJuca(JucaViajante juca)
    {
        if (_trailSettings is not { } data) return false;
        bool first = !Clues.Any(clue => clue.Id == JucaClue);
        _greeting = 1.6f;
        string context = _working ? data.WorkingLine : _returning ? data.ReturnLine : data.NextLine;
        Hud.Toast(first ? data.FirstLine + " " + context : context);
        if (first) AddClue(JucaClue, data.Note, juca.GlobalPosition);
        return true;
    }

    private SaveData.TrailShift? SnapshotShift()
    {
        if (_juca == null || _shiftDay < 0) return null;
        return new SaveData.TrailShift
        {
            Route = _routeKey, Day = _shiftDay, Progress = _progress, Direction = _returning ? 1 : -1,
            Phase = !_onShift ? "closed" : _arrived ? "home" : _returning ? "back" : _working ? "work" : "up",
            Heard = _heard, TurnAt = _returnStart, EarlyReturn = _retreat
        };
    }

    // Consecutive route cells are cardinal neighbours. One unit always equals one tile.
    private Vector2 RoutePoint(float progress)
    {
        var path = World.State.CreekTrail;
        int i = Mathf.FloorToInt(progress);
        return TrailCenter(path[i]).Lerp(TrailCenter(path[Mathf.Min(i + 1, path.Count - 1)]), progress - i);
    }

    private bool DangerAt(Vector2 point, float radius)
    {
        foreach (var n in _trailAnimals)
        {
            if (!IsInstanceValid(n) || !n.IsInsideTree() || n.IsQueuedForDeletion() || !World.Objects.IsAncestorOf(n)
                || n.GlobalPosition.DistanceSquaredTo(point) > radius * radius) continue;
            if (n is Boar { CanBeHit: true } or Wolf { Pup: false, CanBeHit: true } or Viper { CanBeHit: true }) return true;
        }
        return false;
    }

    private bool Obstructed(Vector2I tile)
    {
        if (_probe != tile) { _probe = tile; _probeId = DigRules.SpotId(tile); }
        if (World.State.DigOf(_probeId) is { Stage: not DigStage.Intact } r &&
            (r.Stage != DigStage.Exhausted || !DigRules.Closed(DigSettings.Current, r.Stage, r.FindNow.IsVein,
                r.EmptiedAt, WeatherTime, Ambient.DaySeconds))) return true;
        foreach (var fire in _fires)
            if (fire.Place == "" && Gen.TileOfPixel(new Vector2(fire.X, fire.Y)) == tile) return true;
        return false;
    }

    private bool Detour(int start, int direction, Vector2I obstacle)
    {
        var path = World.State.CreekTrail;
        _trailObstacles.Clear();
        for (int x = -3; x <= 3; x++)
        for (int y = -3; y <= 3; y++)
        {
            var t = obstacle + new Vector2I(x, y);
            if (Mathf.Abs(x) + Mathf.Abs(y) <= 3 && Obstructed(t)) _trailObstacles.Add(t);
        }
        _trailObstacles.Add(obstacle);
        for (int step = 2; step <= 4; step++)
        {
            int end = start + direction * step;
            if (end < 0 || end >= path.Count) break;
            if (_trailObstacles.Contains(path[end])) continue;
            var bypass = Gen.FindTrailDetour(path[start], path[end], obstacle, _trailObstacles);
            if (bypass.Count == 0) continue;
            _jucaRejoin = end;
            foreach (var t in bypass) _jucaDetour.Enqueue(t);
            return true;
        }
        return false;
    }

    private Vector2 WalkTrail(Vector2 at, float goal, float step, float dt)
    {
        var path = World.State.CreekTrail;
        if (_jucaDetour.TryPeek(out var waypoint))
        {
            if (Obstructed(waypoint))
            {
                // Do not cut diagonally back to the route when a new hole interrupts the bypass.
                if (_retry > 0) { _retry -= dt; return at; }
                _retry = 1;
                var here = Gen.TileOfPixel(at);
                _trailObstacles.Clear();
                for (int x = -3; x <= 3; x++)
                for (int y = -3; y <= 3; y++)
                {
                    var t = waypoint + new Vector2I(x, y);
                    if (Obstructed(t)) _trailObstacles.Add(t);
                }
                var reroute = Gen.FindTrailDetour(here, path[_jucaRejoin], waypoint, _trailObstacles);
                if (reroute.Count > 0)
                {
                    _jucaDetour.Clear();
                    _jucaDetour.Enqueue(here);
                    foreach (var t in reroute) _jucaDetour.Enqueue(t);
                }
                return at;
            }
            var target = TrailCenter(waypoint);
            at = at.MoveToward(target, step * Gen.Settings.TileSize);
            if (at == target)
            {
                _jucaDetour.Dequeue();
                if (_jucaDetour.Count == 0) _progress = _jucaRejoin;
            }
            return at;
        }
        if (_retry > 0) { _retry -= dt; return at; }
        int dir = Mathf.Sign(goal - _progress);
        if (dir == 0) return at;
        int from = dir > 0 ? Mathf.FloorToInt(_progress) : Mathf.CeilToInt(_progress);
        int next = from + dir;
        var tile = path[next];
        if (Obstructed(tile))
        {
            _progress = Mathf.MoveToward(_progress, from, step);
            if (_progress == from && !Detour(from, dir, tile))
            {
                if (!_returning) { _returning = true; _retreat = true; }
                else if (from > 0 && !Obstructed(path[from - 1]))
                {
                    _jucaDetour.Enqueue(path[from - 1]);
                    _jucaRejoin = from - 1;
                }
                _retry = 2;
            }
        }
        else _progress = Mathf.MoveToward(_progress, goal, Mathf.Min(step, Mathf.Abs(next - _progress)));
        return RoutePoint(_progress);
    }

    private void UpdateCreekTrail(float dt)
    {
        if (_juca is not { } juca || _trailSettings is not { } data) return;
        dt = Mathf.Min(dt, .1f);
        int last = World.State.CreekTrail.Count - 1, size = Gen.Settings.TileSize;
        float hour = Sky.Hour;
        bool surface = !InCave && !InVillageRoom;
        bool duty = hour >= data.Depart && hour < data.Return;
        if (!_trailNoticed && surface && dt > 0 && Gen.IsCreekTrail(Gen.TileOfPixel(Player.GlobalPosition)))
        {
            _trailNoticed = true;
            Hud.Toast("Trilha do Riacho");
        }
        float up = Mathf.Clamp((data.Arrive - hour) / (data.Arrive - data.Depart), 0, 1);
        float back = Mathf.Clamp((hour - data.Leave) / (data.ArrivalGoal - data.Leave), 0, 1);
        if (_resume is { } saved)
        {
            _resume = null;
            _shiftDay = saved.Day;
            _onShift = saved.Phase != "closed";
            _returning = saved.Direction > 0;
            _retreat = _returning && hour < data.Leave;
            _arrived = saved.Phase == "home";
            _returnStart = Mathf.Clamp(saved.TurnAt, 0, last);
            _retreat |= saved.EarlyReturn;
            _progress = saved.Progress;
            _heard = saved.Heard;
            // A saved progress value refers to the last main-road anchor during a detour.
            if (Obstructed(World.State.CreekTrail[Mathf.RoundToInt(_progress)]))
            {
                int anchor = _returning ? Mathf.FloorToInt(_progress) : Mathf.CeilToInt(_progress);
                if (!Obstructed(World.State.CreekTrail[anchor])) _progress = anchor;
            }
            juca.Position = RoutePoint(_progress);
        }
        if (_arrived && duty && _shiftDay != VillageDawns && _onShift)
        {
            _approachGate = true;
            _arrived = _returning = _retreat = false;
            _shiftDay = VillageDawns;
            _progress = last;
            _gateProgress = 0;
            juca.ResetPrints();
        }
        if (!_onShift && duty && _shiftDay != VillageDawns)
        {
            _shiftDay = VillageDawns;
            _onShift = true;
            _returning = hour >= data.Leave;
            _progress = last * (_returning ? back : up);
            _arrived = _retreat = _heard = false;
            _gateProgress = _yield = _retry = _dangerHold = _returnStart = 0;
            _jucaDetour.Clear();
            // Legacy saves have no traveller cursor. Never place him inside a new excavation.
            int near = Mathf.RoundToInt(_progress);
            if (Obstructed(World.State.CreekTrail[near]))
            {
                int safe = near;
                while (safe < last && Obstructed(World.State.CreekTrail[safe])) safe++;
                if (!Obstructed(World.State.CreekTrail[safe])) _progress = safe;
            }
            juca.Position = RoutePoint(_progress);
            juca.ResetPrints();
        }
        if (!_onShift) return;
        if (!_returning && (hour >= data.Leave || !duty || VillageDawns != _shiftDay))
        {
            _returning = true;
            _returnStart = _progress;
            _turnPause = .32f;
            if (_jucaDetour.Count > 0)
            {
                // Rejoin on the Cais side, never jump straight from a bend to the main road.
                var here = Gen.TileOfPixel(juca.Position);
                int anchor = Mathf.RoundToInt(_progress);
                var reverse = Gen.FindTrailDetour(here, World.State.CreekTrail[anchor], here, _trailObstacles);
                if (here == World.State.CreekTrail[anchor] || reverse.Count > 0)
                {
                    _jucaDetour.Clear();
                    _jucaDetour.Enqueue(here);
                    foreach (var point in reverse) _jucaDetour.Enqueue(point);
                    _jucaRejoin = anchor;
                }
            }
        }
        float radius = data.DangerTiles * size;
        var at = juca.Position;
        float distance = at.DistanceTo(Player.GlobalPosition);
        if (DangerAt(at, radius)) _dangerHold = .55f;
        else _dangerHold = Mathf.Max(0, _dangerHold - dt);
        _greeting = Mathf.Max(0, _greeting - dt);
        _turnPause = Mathf.Max(0, _turnPause - dt);
        bool waiting = _dangerHold > 0 || _turnPause > 0;
        bool nearby = surface && distance < 26;
        if (!_arrived && _jucaDetour.Count == 0 && _yield == 0 && !_approachGate
            && _progress == 0 && hour < data.Leave && hour >= data.Arrive)
            nearby = false;
        float goal = _returning ? (_retreat || !duty || VillageDawns != _shiftDay ? last :
            Mathf.Lerp(_returnStart, last, back)) : last * up;
        if (_returning) goal = Mathf.Max(goal, _progress);
        float hours = _returning ? data.ArrivalGoal - data.Leave : data.Arrive - data.Depart;
        float speed = Mathf.Clamp(last * size * 24f / (Ambient.DaySeconds * hours) * 1.12f, 36, 88);
        if (!waiting && !_arrived)
        {
            if (_approachGate)
            {
                var target = _gateProgress == 0 && _jucaVillageRoute.Length > 0 ? _jucaVillageRoute[0] : RoutePoint(last);
                at = at.MoveToward(target, dt * 42);
                if (at == target)
                {
                    if (_gateProgress > 0) _approachGate = false;
                    _gateProgress = 1;
                }
            }
            else if (nearby && _jucaDetour.Count == 0)
            {
                var side = Player.GlobalPosition.X < at.X ? 1 : -1;
                if (Mathf.Abs(_yield) < .01f) _yieldSide = side;
                var desired = RoutePoint(_progress) + new Vector2(9 * _yieldSide, 0);
                var cell = Gen.TileOfPixel(desired);
                if (!Obstructed(cell) && Gen.TrailClear(cell) && !DangerAt(desired, radius))
                    _yield = Mathf.MoveToward(_yield, 9 * _yieldSide, dt * 32);
                at = RoutePoint(_progress) + new Vector2(_yield, 0);
            }
            else if (_yield != 0)
            {
                _yield = Mathf.MoveToward(_yield, 0, dt * 32);
                at = RoutePoint(_progress) + new Vector2(_yield, 0);
            }
            else at = WalkTrail(at, goal, dt * speed / size, dt);
            _arrived = !_approachGate && _returning && _progress == last && _jucaDetour.Count == 0;
            if (_arrived) _gateProgress = 0;
        }
        if (_arrived && !waiting && _jucaVillageRoute.Length > 1)
        {
            var end = _jucaVillageRoute[1];
            var entry = _jucaVillageRoute[0];
            var target = _gateProgress == 0 ? entry : end;
            at = at.MoveToward(target, 42 * dt);
            if (at == target) _gateProgress = 1;
        }
        if (_arrived && dt > 0 && (!duty || VillageDawns != _shiftDay) &&
            (!surface || !GetViewportRect().Grow(48).HasPoint(juca.GetGlobalTransformWithCanvas().Origin)))
        {
            _onShift = false;
            juca.Silence();
            juca.Visible = false;
            juca.ResetPrints();
            return;
        }
        _working = !_returning && !waiting && !nearby && _progress == 0 && _jucaDetour.Count == 0 && hour >= data.Arrive;
        juca.Visible = surface;
        juca.ShowPrints = Skills.Grade("rastreamento") > 0;
        juca.Place(at, _working, !at.IsEqualApprox(juca.Position), dt, waiting || nearby, _greeting > 0);
        float range = data.WhistleTiles * size;
        if (!surface) { juca.Silence(); return; }
        if (distance > range + 16) _heard = false;
        if (dt > 0 && distance <= range && !_heard && !_arrived && _greeting <= 0)
        {
            _heard = true;
            juca.Whistle(range);
            Hud.Toast("♪ Um assobio vem da trilha.");
        }
    }

    private void DrawCreekTrailMap(MapView view)
    {
        int size = Gen.Settings.TileSize;
        var color = new Color("#ac976e");
        if (World.State.CreekTrail.Count > 0 && !view.Compact)
        {
            var ford = World.State.CreekTrail[0];
            if (Explored.Contains(Gen.ChunkOfTile(ford.X, ford.Y)))
                view.WorldLabel(TrailCenter(ford) + new Vector2(0, -20), "Trilha do Riacho", MapView.Ink);
        }
        foreach (var branch in Gen.TrailBranches)
            if (Explored.Contains(Gen.ChunkOfTile(branch.X, branch.Y)))
                view.WorldRect(TrailCenter(branch) - Vector2.One * (size / 3f), Vector2.One * (size * .66f), color);
        foreach (var tile in World.State.CreekTrail)
        {
            if (!Explored.Contains(Gen.ChunkOfTile(tile.X, tile.Y))) continue;
            view.WorldRect(TrailCenter(tile) - Vector2.One * (size / 2f), Vector2.One * size, color);
        }
    }
}
