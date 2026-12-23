using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Dev;

public partial class Inspecao
{
    internal static readonly string[] Waters =
    {
        "Pequena lagoa", "Lago 1×", "Lago 2×", "Lago 4×", "Lago 8×", "Lago 10×",
        "Ilha central", "Arquipélago", "Enseadas", "Margens rochosas"
    };

    internal bool OpenWaterMenu { get; set; }
    private ColorRect _waterMenu = null!;
    private bool _openingWater;

    private void SetupHydroMenu()
    {
        var ui = new CanvasLayer { Layer = 80 };
        AddChild(ui);
        var access = new Button { Text = "H · HIDROGRAFIA", Position = new(510, 2), FocusMode = Control.FocusModeEnum.None };
        access.AddThemeFontSizeOverride("font_size", 10);
        ui.AddChild(access);
        _waterMenu = new ColorRect { Size = new(640,360), Color = new Color("#11221efa"), Visible = OpenWaterMenu };
        ui.AddChild(_waterMenu);
        access.Pressed += () => _waterMenu.Show();
        void Title(string text,int y,int size)
        {
            var label = new Label { Text = text, Position = new(46,y) };
            label.AddThemeFontSizeOverride("font_size",size);
            label.AddThemeColorOverride("font_color", new Color("#eec88d"));
            _waterMenu.AddChild(label);
        }
        Title("HIDROGRAFIA   /   PLANÍCIE  V3",20,18);
        Title("Escolha a margem com o mouse ou com 1–9 e 0. Sessão sem gravação.",51,12);
        for(int i=0;i<Waters.Length;i++)
        {
            int number=i+1;
            var button = new Button
            {
                Text=$"{number:00}    {Waters[i]}", Position=new(46+i/5*278,86+i%5*38),
                Size=new(266,32), Alignment=HorizontalAlignment.Left, FocusMode=Control.FocusModeEnum.None
            };
            button.AddThemeFontSizeOverride("font_size",13);
            button.Pressed += () => EnterWater(number);
            _waterMenu.AddChild(button);
        }
        Title("WASD mover e nadar    Shift caminhar com Ki    Home recomeçar",292,12);
        Title("F6 dados    F7 blocos    F9 voltar ao catálogo    H ou Esc fechar catálogo",316,11);
    }

    private bool HydroMenuKey(InputEventKey e)
    {
        var k = e.PhysicalKeycode;
        if(k==Key.H || (_waterMenu.Visible && k==Key.Escape))
        {
            if(!e.Echo) _waterMenu.Visible = !_waterMenu.Visible;
            return true;
        }
        if(!_waterMenu.Visible) return false;
        int digit=(int)k-(int)Key.Key0;
        if(!e.Echo && digit is >=0 and <=9) EnterWater(digit==0?10:digit);
        return true;
    }

    private void EnterWater(int number)
    {
        if(_openingWater) return;
        _openingWater=true;
        Callable.From(() =>
        {
            if(!IsInsideTree()) return;
            var game=GD.Load<PackedScene>("res://src/Plains/Plains.tscn").Instantiate<PlainsGame>();
            game.WaterExample=number;
            if(GetTree().ChangeSceneToNode(game)==Error.Ok) return;
            game.Free();
            _openingWater=false;
            GD.PushError("Não foi possível abrir a Inspeção Hidrográfica.");
        }).CallDeferred();
    }
}
