using System.Linq;
using Godot;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Dev;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    // Only the developer scene sets this before entering the tree.
    internal int WaterExample { get; set; }
    private bool InspectingWater => WaterExample is >=1 and <=10;
    private const int InspectionSeed = 20261223;
    private static readonly string[] WaterClasses =
        { "lagoa","referencia","grande","vasto","colossal","ancestral","grande","colossal","vasto","grande" };

    private void PrepareInspectionBank()
    {
        Tech.Set("ki_wave",TechniqueState.Full);
        Ki=Stats.MaxKi;
        var overlay=new HydroPanel { Game=this, Layer=85, ProcessMode=ProcessModeEnum.Always };
        // Run after all world reservations. Only inspect cell descriptors and a few
        // bank tiles. World.UpdateAround will stream the chosen shore as usual.
        string id=WaterClasses[WaterExample-1];
        var definition=Gen.Settings.Lakes.Hydrography.Basins.Find(b=>b.Id==id);
        if(Gen.HasBasins && Gen.Settings.Lakes.Enabled && definition is { Weight: >0, Cells: 1 or 2 or 4 })
        {
            for(int i=0;i<1024;i++)
            {
                var cell=new Vector2I(8+WaterExample*4+i%32, i/32-16)*definition.Cells;
                var lake=Gen.LakeOfCell(cell);
                if(lake==null || lake.Generation!=PlainsGenerator.BasinGeneration || lake.SizeClass!=id) continue;
                if(WaterExample==7 && lake.Islands.Length!=1 || WaterExample==8 && lake.Islands.Length<3) continue;
                if(!FindInspectionBank(lake,out var point)) continue;
                Spot=point;
                overlay.Destination=lake;
                break;
            }
        }
        AddChild(overlay);
    }

    private bool FindInspectionBank(Lake lake,out Vector2 point)
    {
        point=default;
        float size=Gen.Settings.TileSize;
        for(int i=0;i<96;i++)
        {
            // Look out toward the centre island, or start on an actual inlet / outcrop.
            float a=WaterExample switch
            {
                7 => new Vector2(lake.Islands[0].X,lake.Islands[0].Y).Angle()+.012f*(i%2==0?i:-i),
                9 when lake.Inlets.Length>0 => lake.Inlets[i%lake.Inlets.Length]+.003f*(i%2==0?i:-i),
                _ => lake.View+i*Mathf.Tau/96
            };
            var ray=Vector2.FromAngle(a);
            var tile=(Vector2I)(lake.Centre+ray*(lake.EdgeAt(a)+.65f)).Floor();
            if(Gen.DepthAt(tile.X,tile.Y)!=WaterDepth.Bank) continue;
            if(WaterExample==9 && lake.ShallowAt(a)<=lake.Shallow+.5f) continue;
            if(WaterExample==10 && !lake.RockyShore(tile.X,tile.Y)) continue;
            var at=((Vector2)tile+Vector2.One*.5f)*size;
            bool clear=true, shallow=false;
            for(int y=-1;y<=1 && clear;y++)
                for(int x=-1;x<=1 && clear;x++)
                {
                    int tx=tile.X+x,ty=tile.Y+y;
                    shallow |= Gen.DepthAt(tx,ty)==WaterDepth.Shallow;
                    foreach(var feature in Gen.FeaturesAt(tx,ty))
                        if(feature.Position.DistanceSquaredTo(at)<size*size)
                        {
                            clear=false;
                            break;
                        }
                }
            if(!clear || !shallow) continue;
            point=at;
            return true;
        }
        return false;
    }

    // All diagnostics and shortcuts have the same lifetime as this disposable scene.
    internal sealed partial class HydroPanel : CanvasLayer
    {
        internal PlainsGame Game=null!;
        internal Lake? Destination;
        private Label _info=null!;
        private HydroGrid _grid=null!;
        private double _refresh;
        private bool _leaving;
        private string _heading="";

        public override void _Ready()
        {
            _grid=new HydroGrid { Game=Game, Visible=false };
            AddChild(_grid);
            var box=new PanelContainer { Position=new Vector2(6,62), MouseFilter=Control.MouseFilterEnum.Ignore };
            AddChild(box);
            _info=new Label { MouseFilter=Control.MouseFilterEnum.Ignore };
            _info.AddThemeFontSizeOverride("font_size",10);
            box.AddChild(_info);
            _heading=$"HIDROGRAFIA  {Game.WaterExample:00} · {Inspecao.Waters[Game.WaterExample-1]} · sem gravação";
            if(Destination is { } lake)
            {
                // Sample only the outer contour. Never enumerate the lake's surface.
                Vector2 low=Vector2.Zero, high=Vector2.Zero;
                for(int i=0;i<360;i++)
                {
                    float angle=i*Mathf.Tau/360;
                    Vector2 edge=Vector2.FromAngle(angle)*lake.EdgeAt(angle);
                    low=new(Mathf.Min(low.X,edge.X),Mathf.Min(low.Y,edge.Y));
                    high=new(Mathf.Max(high.X,edge.X),Mathf.Max(high.Y,edge.Y));
                }
                var span=(high-low).Round();
                _heading+=$"\n{lake.Id} · {lake.SizeClass} · ilhas {lake.Islands.Length} · ≈ {span.X} × {span.Y} ladrilhos";
                _heading+=$"\nCentro {(Vector2I)lake.Centre.Floor()}";
                if(lake.Islands.Length>0)
                {
                    var island=lake.Islands[0];
                    _heading+=$" · ilha {(Vector2I)(lake.Centre+new Vector2(island.X,island.Y)).Floor()}";
                }
            }
            else
                _heading+="\nNenhuma margem segura no limite de busca. Clareira inicial.";
            UpdateReadout();
        }

        public override void _Input(InputEvent e)
        {
            if(e is not InputEventKey { Pressed:true, Echo:false } key || _leaving) return;
            switch(key.Keycode)
            {
                case Key.F6: _info.GetParent<Control>().Visible=!_info.GetParent<Control>().Visible; _refresh=0; break;
                case Key.F7: _grid.Visible=!_grid.Visible; break;
                case Key.Home: SwitchScene(true); break;
                case Key.F9: SwitchScene(false); break;
                default:return;
            }
            GetViewport().SetInputAsHandled();
        }

        private void SwitchScene(bool reset)
        {
            _leaving=true;
            Callable.From(() =>
            {
                if(!IsInsideTree()) return;
                Node next;
                if(reset)
                {
                    var fresh=GD.Load<PackedScene>("res://src/Plains/Plains.tscn").Instantiate<PlainsGame>();
                    fresh.WaterExample=Game.WaterExample;
                    next=fresh;
                }
                else
                {
                    var menu=GD.Load<PackedScene>("res://src/Dev/Inspecao.tscn").Instantiate<Inspecao>();
                    menu.OpenWaterMenu=true;
                    next=menu;
                }
                var tree=GetTree();
                bool paused=tree.Paused;
                tree.Paused=false;
                if(tree.ChangeSceneToNode(next)==Error.Ok) return;
                tree.Paused=paused;
                next.Free();
                _leaving=false;
                Game.Hud.Toast("Falha ao trocar de cenário.");
            }).CallDeferred();
        }

        public override void _Process(double delta)
        {
            if(_leaving || !_info.IsVisibleInTree() || (_refresh-=delta)>0) return;
            UpdateReadout();
        }

        private void UpdateReadout()
        {
            _refresh=.5;
            var gen=Game.Gen;
            var p=Game.Player.GlobalPosition;
            var tile=gen.TileOfPixel(p);
            string place=Game.InCave || Game.InVillageRoom ? "Interior" :
                $"Ladrilho {tile} · bloco {gen.ChunkOfPixel(p)} · {Game.DepthUnder(p)}";
            string here=Game.InCave || Game.InVillageRoom ? "—" : gen.LakeAt(tile.X,tile.Y)?.Id ?? "terra";
            using var mem=OS.GetMemoryInfo();
            string available=mem.TryGetValue("available",out var bytes) && bytes.AsInt64()>0
                ? $"{bytes.AsInt64()/1048576} MiB" : "n/d";
            _info.Text=$"{_heading}\nSemente {Game.SeedInUse} · local {here}\n{place}\n"+
                $"Blocos {Game.World.LoadedChunks.Count()} · fila {Game.World.PendingChunks} · cache {gen.CachedLakeCells}/{Mathf.Max(64,gen.Settings.Lakes.Hydrography.CacheCells)} células\n"+
                $"{Engine.GetFramesPerSecond():0} FPS · memória disponível {available}\nF6 dados · F7 grade · Home reiniciar · F9 catálogo";
        }
    }

    internal sealed partial class HydroGrid : Node2D
    {
        internal PlainsGame Game=null!;
        public override void _Process(double delta)
        {
            if(Visible) QueueRedraw();
        }

        public override void _Draw()
        {
            if(Game.InCave || Game.InVillageRoom) return;
            var camera=GetViewport().CanvasTransform;
            var size=GetViewportRect().Size;
            float block=Game.Gen.Settings.TileSize*Game.Gen.Settings.ChunkTiles;
            var color=new Color(1,.89f,.54f,.65f);
            foreach(var key in Game.World.LoadedChunks)
            {
                Vector2 origin=camera*((Vector2)key*block);
                Vector2 end=camera*(((Vector2)key+Vector2.One)*block);
                var rect=new Rect2(origin,end-origin);
                if(rect.Intersects(new Rect2(Vector2.Zero,size))) DrawRect(rect,color,false,1);
            }
        }
    }
}
