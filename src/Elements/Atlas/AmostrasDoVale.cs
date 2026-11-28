using Godot;
namespace SpiritOfMurin.Elements;

public partial class AmostrasDoVale : Node2D
{
    private readonly ElementCatalog catalogo = new();
    private static readonly string[] Rochas =
    {
        "rocha_seixos_do_remanso",
        "rocha_dente_da_serra",
        "rocha_geodo_da_lua",
        "rocha_porta_do_vento",
        "rocha_colmeia_de_basalto",
        "rocha_laje_das_mares",
        "rocha_coracao_de_ferrugem",
        "rocha_altar_de_musgo",
        "rocha_espiral_do_tempo",
        "rocha_gemeas_do_trovao"
    };

    public override void _Ready()
    {
        foreach (string id in Rochas)
        {
            var texto = FileAccess.GetFileAsString($"res://assets/data/elements/rochas/{id}.json");
            catalogo.Add(texto,id);
        }
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(0,0,640,360),new Color("#aab69f"));
        var pose = new ElementPose { State = ElementState.Standing };
        for (int i=0;i<Rochas.Length;i++)
        {
            DrawSetTransform(new Vector2(64+i%5*128,43+i/5*65));
            ElementArts.Get(Rochas[i]).Draw(this,catalogo.Get(Rochas[i]),pose);
        }
        DrawSetTransform(Vector2.Zero);
    }
}
