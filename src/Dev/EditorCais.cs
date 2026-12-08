using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private const string CaisPositions = "res://assets/data/plains/cais-posicoes.json";
    private sealed record CaisPlacement(string Kind, float X, float Y);
    private sealed record CaisHandle(string Kind, Node2D Node, Rect2 Hit, Vector2 Base, Vector2 NodeOffset);
    private Dictionary<string, CaisPlacement>? _caisPositions;
    private readonly Dictionary<string, CaisHandle> _caisHandles = new();
    private readonly Stack<Dictionary<string, CaisPlacement>> _caisUndo = new();
    private Node2D? _caisEditRoot;
    private Rect2 _caisEditBounds;
    private Vector2 _caisDragOffset;
    private bool _caisEditorOpen;
    private bool _caisPreviousInputLock;
    private static bool CaisEditorAllowed => OS.GetEnvironment("MURIN_EDITOR_CAIS") == "1";

    private Dictionary<string, CaisPlacement> CaisEdits
    {
        get
        {
            if (_caisPositions != null) return _caisPositions;
            if (FileAccess.FileExists(CaisPositions))
            {
                try
                {
                    _caisPositions = JsonSerializer.Deserialize<Dictionary<string, CaisPlacement>>(
                        FileAccess.GetFileAsString(CaisPositions));
                }
                catch (JsonException e) { GD.PushWarning($"Posições do Cais inválidas: {e.Message}"); }
            }
            return _caisPositions ??= new();
        }
    }

    private Vector2 CaisPosition(string id, Vector2 original)
        => CaisEdits.TryGetValue(id, out var p) && float.IsFinite(p.X) && float.IsFinite(p.Y)
            ? new Vector2(p.X, p.Y) : original;

    private void CaisHandleAdd(string id, string kind, Node2D node, Rect2 hit, Vector2 anchor)
    {
        if (CaisEditorAllowed) _caisHandles[id] = new(kind, node, hit, anchor, node.Position - anchor);
    }

    private void MountCaisDecoration(Node2D pieces, VillageLook look, string id, string kind, Vector2 at,
        bool useRaster, Action<Rect2> wall, Action<Node2D> light)
    {
        Node2D node;
        Rect2 hit;
        switch (kind)
        {
            case "poste":
                node = new VillagePiece { Kind = VillagePiece.PieceKind.Pole, Look = look };
                hit = new Rect2(-5, -36, 18, 42);
                wall(new Rect2(at.X - 2, at.Y - 3, 5, 4));
                break;
            case "banco":
                node = new VillagePublicProp
                {
                    Kind = VillagePublicProp.PropKind.Bench,
                    Artwork = useRaster ? CaisRasterPreviewArt.LoadFile("banco.png") : null,
                    ArtworkExtent = new(31, 22)
                };
                hit = new Rect2(-17, -23, 34, 27);
                wall(new Rect2(at.X - 11, at.Y - 4, 22, 6));
                break;
            case "varal":
            case "canteiro":
                bool line = kind == "varal";
                node = new VillageDistrictProp
                {
                    Kind = line ? DetalheCais.Varal : DetalheCais.Jardineira,
                    RasterArtwork = useRaster ? CaisRasterPreviewArt.LoadFile(line ? "varal.png" : "canteiro-flores.png") : null,
                    ArtworkExtent = line ? new(55, 46) : new(30, 15)
                };
                hit = line ? new(-29, -41, 58, 46) : new(-17, -16, 34, 20);
                if (line)
                {
                    wall(new Rect2(at.X - 27, at.Y - 3, 5, 5));
                    wall(new Rect2(at.X + 22, at.Y - 3, 5, 5));
                }
                else wall(new Rect2(at.X - 12, at.Y - 5, 24, 7));
                break;
            default: return;
        }
        node.Position = at;
        pieces.AddChild(node);
        if (kind == "poste") light(node);
        CaisHandleAdd(id, kind, node, hit, at);
    }

    public bool CaisEditorToggle(bool active)
    {
        if (!CaisEditorAllowed || (active && (_caisEditRoot == null || InCave || InVillageRoom))) return false;
        if (active && !_caisEditorOpen) _caisPreviousInputLock = Player.InputLocked;
        if (!active && _caisEditorOpen) Player.InputLocked = _caisPreviousInputLock;
        if (active)
        {
            Player.InputLocked = true;
            Player.Velocity = Vector2.Zero;
        }
        _caisEditorOpen = active;
        return true;
    }

    public string CaisEditorPick()
    {
        if (!_caisEditorOpen || _caisEditRoot == null) return "";
        var point = _caisEditRoot.GetLocalMousePosition();
        var picked = _caisHandles.OrderByDescending(pair => pair.Value.Node.Position.Y)
            .FirstOrDefault(pair => pair.Value.Hit.HasPoint(point - pair.Value.Base));
        if (picked.Key == null) return "";
        _caisDragOffset = picked.Value.Base - point;
        return picked.Key;
    }

    public void CaisEditorPreview(string id)
    {
        if (_caisEditorOpen && _caisEditRoot != null && _caisHandles.TryGetValue(id, out var handle))
            handle.Node.Position = CaisEditorMouse(_caisDragOffset) + handle.NodeOffset;
    }

    public void CaisEditorCancel(string id)
    {
        if (_caisHandles.TryGetValue(id, out var handle)) handle.Node.Position = handle.Base + handle.NodeOffset;
    }

    public bool CaisEditorDrop(string id, string kind)
    {
        if (!_caisEditorOpen || _caisEditRoot == null) return false;
        return CaisEditorPlace(id, kind, CaisEditorMouse(id.Length == 0 ? Vector2.Zero : _caisDragOffset));
    }

    public bool CaisEditorPlace(string id, string kind, Vector2 at)
    {
        if (!_caisEditorOpen || _caisEditRoot == null) return false;
        if (!_caisEditBounds.HasPoint(at))
        {
            CaisEditorCancel(id);
            return false;
        }
        if (id.Length > 0)
        {
            if (!_caisHandles.TryGetValue(id, out var handle)) return false;
            kind = handle.Kind;
            if (at == handle.Base) return true;
        }
        else
        {
            if (kind is not ("poste" or "banco" or "varal" or "canteiro")) return false;
            id = "novo-" + Guid.NewGuid().ToString("N");
        }

        _caisUndo.Push(new(CaisEdits));
        CaisEdits[id] = new(kind, at.X, at.Y);
        BuildVillage();
        return true;
    }

    public bool CaisEditorUndo()
    {
        if (!_caisEditorOpen || _caisUndo.Count == 0) return false;
        _caisPositions = _caisUndo.Pop();
        BuildVillage();
        return true;
    }

    public string CaisEditorSave()
    {
        if (!_caisEditorOpen) return "Abra o editor primeiro.";
        string path = ProjectSettings.GlobalizePath(CaisPositions);
        string pending = path + ".tmp";
        try
        {
            string json = JsonSerializer.Serialize(CaisEdits, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(pending, json + "\n");
            System.IO.File.Move(pending, path, overwrite: true);
            return "Posições salvas. A prévia pode recarregar.";
        }
        catch (System.IO.IOException e) { return $"Falha ao salvar: {e.Message}"; }
        catch (UnauthorizedAccessException e) { return $"Falha ao salvar: {e.Message}"; }
    }

    private Vector2 CaisEditorMouse(Vector2 offset) => ((_caisEditRoot!.GetLocalMousePosition() + offset) / 2).Round() * 2;
}
