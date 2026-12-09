using Godot;
using SpiritOfMurin.Game;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private static readonly Vector2 VillageRoomOrigin = new(0, 454096);
    private Node2D? _villageRoom;
    private Vector2 _roomReturn;
    private Vector2 _roomExitDirection;
    private VillageNpc? _roomResident;
    private VillageNpc? _teaHouseResident;

    private bool InVillageRoom => _villageRoom != null && Player.GetParent() == _villageRoom;

    private VillageDoor AddVillageDoor(Node2D parent, string title, Vector2 at, System.Func<bool> action, System.Func<bool>? available = null)
    {
        var door = new VillageDoor { Position = at, DisplayName = title, Use = action, Available = available };
        parent.AddChild(door);
        return door;
    }
    private void MoveToVillageArea(Node2D area, Vector2 at, Vector2 facing)
    {
        foreach (var wave in _waves) if (IsInstanceValid(wave)) wave.QueueFree();
        _waves.Clear();
        Player.Reparent(area);
        Player.GlobalPosition = at;
        Player.Velocity = Vector2.Zero;
        Player.Face(facing);
        Player.TerrainSpeed = 1;
        Player.OnWater = WaterState.None;
        Focused = null;
        var camera = Player.GetNode<Camera2D>("Camera");
        // Reparenting can let the preview camera become current again.
        camera.MakeCurrent();
        camera.ResetSmoothing();
        camera.ForceUpdateScroll();
        _useLatch = true;
    }

    private bool EnterVillageRoom(Vector2 door, bool forge, string? resident = null, Vector2? exitDirection = null, bool teaHouse = false)
    {
        if (InCave || InVillageRoom || Player.GetParent() != World.Objects) return false;
        CancelPlacing("A fogueira ficou guardada na bolsa.");
        _roomExitDirection = exitDirection ?? Vector2.Down;
        _roomReturn = door + _roomExitDirection * 17f;
        var room = new VillageRoom { Position = VillageRoomOrigin, IsForge = forge, IsTeaHouse = teaHouse, YSortEnabled = true };
        GetNode<Node2D>("World").AddChild(room);
        _villageRoom = room;
        var bounds = new Rect2(0, 0, 220, 155);
        AddVillageWalls(room, bounds);
        if (teaHouse)
        {
            foreach (var rect in TeaHouseArt.Furniture) AddVillageWall(room, rect);
            var teaKeeper = new VillageNpc { Who = "dona-cha", PersonName = "Dona Hana", Position = new(156, 43),
                Look = _villageLook, Present = true };
            _teaHouseResident = teaKeeper;
            room.AddChild(teaKeeper);
        }
        else if (forge)
        {
            AddVillageWall(room, new Rect2(28, 37, 22, 16));
            AddVillageWall(room, new Rect2(68, 74, 18, 10));
            AddVillageWall(room, new Rect2(72, 37, 32, 14));
            AddVillageWall(room, new Rect2(140, 31, 44, 14));
        }
        else
        {
            AddVillageWall(room, new Rect2(27, 35, 31, 45));
            AddVillageWall(room, new Rect2(147, 49, 43, 25));
            AddVillageWall(room, new Rect2(190, 31, 15, 15));
        }
        if (resident != null && _villageNpcs.Find(n => n.Who == resident) is { } outside)
        {
            _roomResident = new VillageNpc
            {
                Who = outside.Who, PersonName = outside.PersonName, AtHome = true,
                Look = _villageLook, Present = !WorksNow(outside.Who), Position = new Vector2(122, 69)
            };
            room.AddChild(_roomResident);
        }
        AddVillageDoor(room, teaHouse ? "Sair da Casa de Chá" : forge ? "Voltar ao pátio da forja" : "Sair da residência", new Vector2(110, 145), LeaveVillageRoom);
        MoveToVillageArea(room, room.GlobalPosition + new Vector2(110, 119), Vector2.Up);
        HideSurface(true);
        Hud.Banner(teaHouse ? "Casa de Chá do Cais" : forge ? "Oficina de Mestre Brasa" : "Casa do Cais", 1.7f);
        return true;
    }

    private bool LeaveVillageRoom() => LeaveVillageRoom(fainted: false);

    private bool LeaveVillageRoom(bool fainted)
    {
        if (_villageRoom is not { } room || !InVillageRoom) return false;
        var destination = fainted ? Spot : _roomReturn;
        MoveToVillageArea(World.Objects, destination, fainted ? Vector2.Down : _roomExitDirection);
        room.QueueFree();
        _villageRoom = null;
        _roomResident = null;
        _teaHouseResident = null;
        HideSurface(false);
        _lastChunk = new Vector2I(int.MinValue, int.MinValue);
        World.UpdateAround(destination);
        return true;
    }
    private static void AddVillageWalls(Node2D owner, Rect2 bounds)
    {
        float x = bounds.Position.X, y = bounds.Position.Y, w = bounds.Size.X, h = bounds.Size.Y;
        AddVillageWall(owner, new Rect2(x - 12, y - 12, w + 24, 12));
        AddVillageWall(owner, new Rect2(x - 12, bounds.End.Y, w + 24, 12));
        AddVillageWall(owner, new Rect2(x - 12, y, 12, h));
        AddVillageWall(owner, new Rect2(bounds.End.X, y, 12, h));
    }

    private static void AddVillageWall(Node2D owner, Rect2 rect)
    {
        var wall = new StaticBody2D { CollisionLayer = 1, CollisionMask = 0, Position = rect.GetCenter() };
        wall.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = rect.Size } });
        owner.AddChild(wall);
    }

    private void DrawVillageRoomMap(MapView view)
    {
        if (_villageRoom is { } room)
            view.WorldRect(room.GlobalPosition, new Vector2(220, 155), new Color("#746252"));
    }
}