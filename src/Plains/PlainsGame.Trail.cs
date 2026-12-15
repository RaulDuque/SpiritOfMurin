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
    private float _jucaIndex;
    private bool _jucaOnRoute;
    private bool _jucaHeardWhistle;
    private readonly System.Collections.Generic.Queue<Vector2I> _jucaDetour = new();
    private int _jucaRejoin;
    private int _jucaTurnedBack = -1;
    private Vector2[] _jucaVillageRoute = System.Array.Empty<Vector2>();
    private bool _jucaInsideVillage;
    private int _jucaVillageStop;
    private int _jucaVillageDirection = 1;

    private sealed class CreekTrailSettings
    {
        public float Depart { get; set; }
        public float Arrive { get; set; }
        public float Leave { get; set; }
        public float Return { get; set; }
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

    private void BuildCreekTrail()
    {
        var route = World.State.CreekTrail;
        if (route.Count < 2) return;
        const string path = "res://assets/data/plains/plains_trilha.json";
        _trailSettings = JsonSerializer.Deserialize<CreekTrailSettings>(
            Godot.FileAccess.GetFileAsString(path), PlainsGenSettings.Json);
        World.Objects.AddChild(new CreekTrailPost
        {
            Name = "PosteDoVau",
            Position = TrailCenter(route[0]) + new Vector2(-10, -5)
        });
        _jucaInsideVillage = false;
        _jucaVillageStop = 0;
        _jucaVillageDirection = 1;
        _jucaOnRoute = false;
        _juca = new JucaViajante { Name = "JucaDosCovos", Visible = false };
        World.Objects.AddChild(_juca);
        UpdateCreekTrail(0);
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
        Hud.Toast(first ? data.FirstLine : data.NextLine);
        if (first) AddClue(JucaClue, data.Note, juca.GlobalPosition);
        return true;
    }

    private void UpdateCreekTrail(float dt)
    {
        if (_juca is not { } juca || _trailSettings is not { } data) return;
        var route = World.State.CreekTrail;
        float hour = Sky.Hour;
        bool onDuty = hour >= data.Depart && hour < data.Return;
        juca.Visible = onDuty;
        if (!onDuty)
        {
            _jucaOnRoute = false;
            _jucaHeardWhistle = false;
            juca.ResetPrints();
            _jucaDetour.Clear();
            _jucaTurnedBack = -1;
            _jucaInsideVillage = false;
            _jucaVillageStop = 0;
            _jucaVillageDirection = 1;
            return;
        }

        float last = route.Count - 1;
        float targetIndex = last * Mathf.Clamp((hour - data.Depart) / (data.Arrive - data.Depart), 0, 1);
        bool leaving = hour >= data.Leave;
        if (leaving)
            targetIndex = last * (1f - Mathf.Clamp((hour - data.Leave) / (data.Return - data.Leave), 0, 1));

        if (!_jucaOnRoute)
        {
            _jucaIndex = targetIndex;
            int i = Mathf.FloorToInt(_jucaIndex);
            juca.Position = TrailCenter(route[i]).Lerp(TrailCenter(route[Mathf.Min(i + 1, route.Count - 1)]), _jucaIndex - i);
            _jucaOnRoute = true;
        }
        float danger = data.DangerTiles * Gen.Settings.TileSize;
        bool waits = GetTree().Cached("creatures").OfType<Boar>().Any(boar =>
            boar.Threatening && boar.GlobalPosition.DistanceSquaredTo(juca.GlobalPosition) < danger * danger);
        if (_jucaTurnedBack >= 0)
            targetIndex = _jucaTurnedBack == 0 ? last : 0;

        bool atVillage = _jucaVillageRoute.Length > 1 && _jucaDetour.Count == 0 &&
            _jucaTurnedBack < 0 && _jucaVillageStop >= 0 &&
            (_jucaInsideVillage || (!leaving && _jucaIndex >= last - 0.001f));

        if (atVillage)
        {
            _jucaInsideVillage = true;
            if (leaving && _jucaVillageDirection > 0)
            {
                _jucaVillageDirection = -1;
                _jucaVillageStop = Mathf.Max(0, _jucaVillageStop - 1);
            }
            var stopInVillage = _jucaVillageRoute[_jucaVillageStop];
            var inTown = juca.Position.MoveToward(stopInVillage, dt * 42f);
            UpdateJucaPresence(juca, data, inTown, dt);
            if (inTown == stopInVillage)
            {
                if (_jucaVillageStop == _jucaVillageRoute.Length - 1) _jucaVillageDirection = -1;
                if (_jucaVillageStop == 0 && !leaving) _jucaVillageDirection = 1;
                _jucaVillageStop += _jucaVillageDirection;
            }
            return;
        }
        if (_jucaVillageStop < 0)
        {
            var trailEnd = TrailCenter(route[^1]);
            var exit = juca.Position.MoveToward(trailEnd, dt * 42f);
            UpdateJucaPresence(juca, data, exit, dt);
            if (exit == trailEnd)
            {
                _jucaInsideVillage = false;
                _jucaVillageStop = 0;
            }
            return;
        }

        float speed = Mathf.Max(1.6f, last / 16);
        float nextIndex = waits ? _jucaIndex : Mathf.MoveToward(_jucaIndex, targetIndex, dt * speed);
        int direction = Mathf.Sign(nextIndex - _jucaIndex);
        int nextTile = direction > 0 ? Mathf.CeilToInt(nextIndex) : Mathf.FloorToInt(nextIndex);
        if (_jucaDetour.Count == 0 && direction != 0)
        {
            var tile = route[nextTile];
            if (World.State.DigOf(DigRules.SpotId(tile)) != null)
            {
                int rejoin = nextTile + direction;
                var blocked = World.State.Digs.Select(dig => Gen.TileOfPixel(dig.At)).ToHashSet();
                int current = nextTile - direction;
                var detour = rejoin >= 0 && rejoin < route.Count
                    ? Gen.FindTrailDetour(route[current], route[rejoin], tile, blocked)
                    : new System.Collections.Generic.List<Vector2I>();
                if (detour.Count == 0)
                {
                    _jucaTurnedBack = direction < 0 ? 0 : 1;
                    nextIndex = current;
                }
                else
                {
                    foreach (var waypoint in detour) _jucaDetour.Enqueue(waypoint);
                    _jucaRejoin = rejoin;
                }
            }
        }

        Vector2 at;
        if (_jucaDetour.TryPeek(out var stop))
        {
            var waypoint = TrailCenter(stop);
            at = waits ? juca.Position : juca.Position.MoveToward(waypoint, dt * speed * Gen.Settings.TileSize);
            if (at == waypoint)
            {
                _jucaDetour.Dequeue();
                if (_jucaDetour.Count == 0) _jucaIndex = _jucaRejoin;
            }
        }
        else
        {
            _jucaIndex = nextIndex;
            int index = Mathf.FloorToInt(_jucaIndex);
            var center = TrailCenter(route[index]);
            at = center.Lerp(TrailCenter(route[Mathf.Min(index + 1, route.Count - 1)]), _jucaIndex - index);
        }

        UpdateJucaPresence(juca, data, at, dt);
    }

    private void UpdateJucaPresence(JucaViajante juca, CreekTrailSettings data, Vector2 at, float dt)
    {
        juca.ShowPrints = Skills.Grade("rastreamento") > 0;
        juca.Place(at, working: false, !at.IsEqualApprox(juca.Position), dt);

        float range = data.WhistleTiles * Gen.Settings.TileSize;
        bool inRange = !InCave && at.DistanceSquaredTo(Player.GlobalPosition) <= range * range;
        if (inRange && !_jucaHeardWhistle)
        {
            juca.Whistle(range);
            Hud.Toast("♪ Um assobio vem da trilha.");
        }
        _jucaHeardWhistle = inRange;
    }

    private void DrawCreekTrailMap(MapView view)
    {
        int size = Gen.Settings.TileSize;
        var color = new Color("#ac976e");
        foreach (var tile in World.State.CreekTrail)
        {
            if (!Explored.Contains(Gen.ChunkOfTile(tile.X, tile.Y))) continue;
            view.WorldRect(TrailCenter(tile) - Vector2.One * (size / 2f), Vector2.One * size, color);
        }
    }
}
