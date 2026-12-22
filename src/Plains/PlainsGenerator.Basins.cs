using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

public sealed class HydrographySettings
{
    public int ProtectedRadius { get; set; } = 144;
    public int Corridor { get; set; } = 12;
    public int CreekReserve { get; set; } = 22;
    public int CacheCells { get; set; } = 512;
    public List<BasinClass> Basins { get; set; } = new();
}

public sealed class BasinClass
{
    public string Id { get; set; } = "";
    public string MapLabel { get; set; } = "lago";
    public float Weight { get; set; }
    public int Cells { get; set; }
    public float RadiusMin { get; set; }
    public float RadiusMax { get; set; }
    public float RadiusPower { get; set; } = 1;
    public int Islands { get; set; }
}

public sealed partial class PlainsGenerator
{
    // SaveData without a v3 marker always takes the existing T09/T13 path.
    public const int BasinGeneration = 3;
    public bool HasBasins { get; private set; }
    internal void SelectHydrography(bool enabled)
    {
        HasBasins = enabled && !Empty;
        InvalidateLakes();
    }

    private static int RegionStart(int n, int side) => n & -side;

    // One parent is either a basin or subdivided, never both. Weight is per
    // formation, so normalize by area, then condition on the parent being free.
    private Lake? BasinFor(Vector2I cell)
    {
        var h = Settings.Lakes.Hydrography;
        float area = 0;
        foreach (var b in h.Basins)
            if ((b.Cells is 1 or 2 or 4) && b.Weight > 0) area += b.Weight*b.Cells*b.Cells;
        if (area <= 0) return null;
        float remaining = area;
        for (int side = 4; side >= 1; side /= 2)
        {
            var owner = new Vector2I(RegionStart(cell.X,side),RegionStart(cell.Y,side));
            if (owner != cell && _lakes.TryGetValue(owner,out var cached) && cached?.RegionCells == side)
                return cached;
            float roll = Rand01(owner.X,owner.Y,8130+side)*remaining;
            foreach (var b in h.Basins)
            {
                if (b.Cells != side || b.Weight <= 0) continue;
                float mass = Mathf.Clamp(Settings.Lakes.Chance,0,1)*b.Weight*side*side;
                if (roll < mass)
                {
                    var lake = BuildBasin(owner,b);
                    // Even when rejected, keep the whole reservation dry.
                    if (owner != cell) _lakes[owner] = lake;
                    return lake;
                }
                remaining -= mass;
                roll -= mass;
            }
        }
        return null;
    }

    private Lake? BuildBasin(Vector2I cell, BasinClass b)
    {
        float R(int salt) => Rand01(cell.X,cell.Y,8200+salt);
        var s = Settings.Lakes;
        var h = s.Hydrography;
        float radius = Mathf.Lerp(b.RadiusMin,b.RadiusMax,Mathf.Pow(R(1),Math.Max(.1f,b.RadiusPower)));
        float size = b.Cells*LakeCellTiles;
        float bank = s.BankWidth;
        float pad = radius*1.31f + bank + s.InletExtra + 1 + Math.Max(8,h.Corridor)*.5f;
        if (radius < 3 || 2*pad > size) return null;
        var centre = new Vector2(cell.X*LakeCellTiles + pad + R(2)*(size-2*pad),
            cell.Y*LakeCellTiles + pad + R(3)*(size-2*pad));
        int islands = Math.Clamp(b.Islands,0,12);
        var rocks = new Vector3[islands];
        for (int i=0;i<islands;i++)
        {
            float angle = R(4)*Mathf.Tau + (i-1)*Mathf.Tau/Math.Max(1,islands-1);
            float offset = i==0 ? .11f : .41f+.10f*R(30+i);
            float r = i==0 ? radius*(.12f+.07f*R(6)) : radius*(.034f+.032f*R(50+i));
            r = Math.Max(r,bank+1.25f);
            rocks[i] = new Vector3(Mathf.Cos(angle)*offset*radius,Mathf.Sin(angle)*offset*radius,r);
        }
        var lake = new Lake
        {
            Id = $"lago@{cell.X},{cell.Y}", Generation = BasinGeneration, RegionCells = b.Cells,
            Owner = cell, SizeClass = b.Id, MapLabel = b.MapLabel, Centre = centre, Radius = radius,
            A1 = .07f+.05f*R(7), A2=.04f+.04f*R(8), A3=.025f+.025f*R(9),
            P1 = R(10)*Mathf.Tau, P2 = R(11)*Mathf.Tau, P3 = R(12)*Mathf.Tau,
            Bank = bank, Shallow = Math.Min(radius*.32f,s.ShallowBand+radius*.017f),
            InletExtra = s.InletExtra, DiveMargin = s.DiveMargin,
            Inlets = Angles(cell,8300,Math.Min(6,s.Inlets+b.Cells-1)),
            Reeds = Angles(cell,8320,Math.Min(8,s.ReedPatches+b.Cells-1)),
            View = R(13)*Mathf.Tau, Islands = rocks
        };
        if (centre.Length() < h.ProtectedRadius+lake.Reach || !LakeFits(lake)) return null;
        return lake;
    }

    // Reserve the entire envelope, including island interiors, for placement checks.
    internal bool BasinEnvelope(int tx,int ty)
    {
        if (!HasBasins || !Settings.Lakes.Enabled) return false;
        return LakeOfCell(LakeCellOfTile(tx,ty)) is { } lake &&
            lake.Centre.DistanceSquaredTo(new Vector2(tx+.5f,ty+.5f)) <= lake.Reach*lake.Reach;
    }

    // Leave a walkable axis through each island to the shallows; no procedural
    // tree, ore or animal roll can close the only landing of a small islet.
    private bool IslandLanding(int x,int y)
    {
        if (!HasBasins || !Settings.Lakes.Enabled || LakeOfCell(LakeCellOfTile(x,y)) is not { } lake) return false;
        foreach (var island in lake.Islands)
        {
            float dx = Math.Abs(x+.5f-lake.Centre.X-island.X);
            float dy = Math.Abs(y+.5f-lake.Centre.Y-island.Y);
            if (Math.Min(dx,dy)<1.5f && Math.Max(dx,dy)<island.Z*1.14f+1) return true;
        }
        return false;
    }

    private bool BasinClear(Lake lake)
    {
        float radius = lake.Reach + Settings.Lakes.PlaceGap;
        bool Touches(Vector2I t) => lake.Centre.DistanceSquaredTo(new Vector2(t.X+.5f,t.Y+.5f)) <= radius*radius;
        if (Village is { } village && DistanceToRect(village.Footprint,lake.Centre)<radius) return false;
        foreach (var rect in _crossings.Values)
            if (DistanceToRect(rect,lake.Centre)<radius) return false;
        foreach (var t in _forced.Keys) if (Touches(t)) return false;
        foreach (var t in _stampTiles.Keys) if (Touches(t)) return false;
        int n = Settings.ChunkTiles;
        foreach (var c in _lakeBlocked)
        {
            float x = Mathf.Clamp(lake.Centre.X,c.X*n,(c.X+1)*n);
            float y = Mathf.Clamp(lake.Centre.Y,c.Y*n,(c.Y+1)*n);
            if (lake.Centre.DistanceSquaredTo(new Vector2(x,y)) <= radius*radius) return false;
        }
        return true;
    }
}
