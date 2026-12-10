using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>Finds every class that implements <typeparamref name="T"/> and has a parameterless constructor (once), so a new layer needs no wiring.</summary>
internal static class CamadaScan
{
    public static List<T> Instances<T>() where T : class
    {
        var list = new List<T>();
        // in a fixed order (GetTypes() gives none), so two layers with the same id always resolve the same way
        foreach (var t in typeof(T).Assembly.GetTypes().OrderBy(x => x.FullName, StringComparer.Ordinal))
        {
            if (t.IsAbstract || t.IsInterface || !typeof(T).IsAssignableFrom(t) || typeof(GodotObject).IsAssignableFrom(t) || t.GetConstructor(Type.EmptyTypes) == null) continue;
            try { list.Add((T)Activator.CreateInstance(t)!); }
            catch (Exception e) { GD.PushWarning($"layer {t.Name} skipped: {e.Message}"); }
        }
        return list;
    }

    /// <summary>A layer's id, or null when its getter throws (that layer is then skipped, not the whole registry).</summary>
    public static string? IdOf<T>(T layer, Func<T, string> id)
    {
        try { return id(layer); }
        catch (Exception e) { GD.PushWarning($"layer {layer?.GetType().Name} skipped (its Id failed): {e.Message}"); return null; }
    }

    /// <summary>Registers <paramref name="layer"/> under <paramref name="id"/>; a repeated id warns, and the later class (by name) wins.</summary>
    public static void Add<T>(Dictionary<string, T> into, string id, T layer)
    {
        if (into.TryGetValue(id, out var other)) GD.PushWarning($"layers {other?.GetType().Name} and {layer?.GetType().Name} share the id '{id}'; the last one wins");
        into[id] = layer;
    }
}

/// <summary>The clothing layers by item id (the item's <c>wear.art</c>), found by scanning (see <see cref="ICamadaRoupa"/>). An id with none keeps the base's generic drawing in the item's colour.</summary>
public static class CamadasRoupa
{
    private static readonly Dictionary<string, ICamadaRoupa> All = Build();

    private static Dictionary<string, ICamadaRoupa> Build()
    {
        var d = new Dictionary<string, ICamadaRoupa>();
        foreach (var l in CamadaScan.Instances<ICamadaRoupa>())
        {
            string? id = CamadaScan.IdOf(l, x => x.Id);
            if (id != null) CamadaScan.Add(d, id, l);
        }
        return d;
    }

    /// <summary>The layer for <paramref name="id"/> in <paramref name="slot"/>, or null (then the generic drawing).</summary>
    public static ICamadaRoupa? Get(string? id, DollSlot slot) => id != null && All.TryGetValue(id, out var l) && l.Slot == slot ? l : null;

    /// <summary>The registered ids.</summary>
    public static IEnumerable<string> Ids => All.Keys;
}

/// <summary>The hand-held layers by item id (see <see cref="ICamadaArma"/>): a registered layer, else the current drawing of that id (<see cref="ArmaArts"/>), else a generic blade in the item's colour.</summary>
public static class CamadasArma
{
    private static readonly Dictionary<string, ICamadaArma> All = Build();
    private static readonly ArmaGenerica Generic = new();
    private static readonly Dictionary<string, ICamadaArma> Wrapped = new(); // the old drawings wrapped once, not once per call

    private static Dictionary<string, ICamadaArma> Build()
    {
        var d = new Dictionary<string, ICamadaArma>();
        foreach (var l in CamadaScan.Instances<ICamadaArma>())
        {
            string? id = CamadaScan.IdOf(l, x => x.Id);
            if (id != null && !id.StartsWith('_')) CamadaScan.Add(d, id, l);
        }
        return d;
    }

    /// <summary>The layer to draw for <paramref name="id"/> (null with empty hands): never null for an id, so a new item always has something in the hand.</summary>
    public static ICamadaArma? Resolve(string? id)
    {
        if (id == null) return null;
        if (All.TryGetValue(id, out var l)) return l;
        if (Wrapped.TryGetValue(id, out var w)) return w;
        if (ArmaArts.Get(id) is not { } art) return Generic;
        return Wrapped[id] = new ArmaArtCamada(art);
    }

    /// <summary>The registered ids.</summary>
    public static IEnumerable<string> Ids => All.Keys;
}

/// <summary>The power layers (see <see cref="ICamadaPoder"/>), in order; the base layer is dropped when another replaces it.</summary>
public static class CamadasPoder
{
    private static readonly ICamadaPoder[] All = Build();

    private static ICamadaPoder[] Build()
    {
        var list = CamadaScan.Instances<ICamadaPoder>();
        var gone = new HashSet<string>(list.Select(l => l.Substitui).Where(s => s != null)!);
        return list.Where(l => !gone.Contains(l.Id)).OrderBy(l => l.Ordem).ThenBy(l => l.Id, StringComparer.Ordinal).ToArray();
    }

    /// <summary>The look after every layer's colours for its realm.</summary>
    public static DollLook AjustarLook(in DollLook look, int realm)
    {
        var l = look;
        foreach (var c in All) l = c.AjustarLook(l, realm);
        return l;
    }

    /// <summary>Paints the realm's marks onto the cached body.</summary>
    public static void MarcasNoCorpo(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a)
    {
        if (spec.Look.Realm <= 0) return;
        foreach (var c in All) c.MarcasNoCorpo(b, spec, a);
    }

    /// <summary>Draws what goes behind the figure.</summary>
    public static void Atras(CanvasItem item, PixelPainter p, in DollAnchors a, in DollPowerState s) { foreach (var c in All) c.Atras(item, p, a, s); }

    /// <summary>Draws what goes over the figure.</summary>
    public static void Frente(CanvasItem item, PixelPainter p, in DollAnchors a, in DollPowerState s) { foreach (var c in All) c.Frente(item, p, a, s); }
}

/// <summary>The current drawing of an id (the weapons and tools of <see cref="ArmaArts"/>) as a hand-held layer: the game keeps its look until a layer of the new kind replaces it.</summary>
internal sealed class ArmaArtCamada : ICamadaArma
{
    private readonly ArmaArt _art;
    public ArmaArtCamada(ArmaArt art) { _art = art; }
    public string Id => "_art";
    public float Comprimento => _art.Length;
    public bool Curva => _art.Curved;
    public void NoCorpo(PixelPainter p, in DollAnchors a, in ItemPalette pal) => _art.OnBody(p, a.Pose);
    public void NaMao(PixelPainter p, in DollAnchors a, in ItemPalette pal) => _art.InHand(p, a.Pose);
    public Vector2 Espinha(in DollAnchors a, float t) => _art.Spine(a.Pose, t);
}

/// <summary>A thing in the hand with no drawing at all: a plain blade with a guard and a grip, in the item's colour, so a new item never breaks the figure.</summary>
internal sealed class ArmaGenerica : ICamadaArma
{
    public string Id => "_generica";
    public void NaMao(PixelPainter p, in DollAnchors a, in ItemPalette pal) => DollFigure.GenericBlade(p, a.Pose, pal.Tint);
}
