namespace SpiritOfMurin.Elements;

/// <summary>
/// Os 5 pinheiros do pacote do criador (user-docs/assets/protagonista/player/gpt/flora/Arvores-Murim), como variante
/// nova: o <see cref="PinheiroArt"/> de sempre não muda (nem no Vale). Em <c>look</c>, <c>"variante"</c> de 1 a 5
/// (1 Primeira Neve, 2 Agulha Azul, 3 Vento Leste, 4 Serra Alta, 5 Dois Cumes); <c>lean</c> e <c>trunk_extra</c> inclinam e alongam.
/// <c>"parte"</c> (1 ou 2) desenha só uma das árvores de um desenho com dois troncos: o Dois Cumes virou o
/// <c>pinheiro_cume_baixo</c> (parte 1) e o <c>pinheiro_cume_alto</c> (parte 2), cada um centrado no próprio pé.
/// <b>Onde mexer:</b> os desenhos em <c>BosqueModelos.cs</c>; paletas, raios e alturas em <c>ArvoreDoBosqueArt.cs</c>.
/// </summary>
public sealed class PinheiroBosqueArt : ArvoreDoBosqueArt
{
    /// <inheritdoc />
    protected override int PrimeiraVariante => 5;
}
