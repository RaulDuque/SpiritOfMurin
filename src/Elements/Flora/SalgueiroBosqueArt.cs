namespace SpiritOfMurin.Elements;

/// <summary>
/// Os 5 salgueiros do pacote do criador (user-docs/assets/protagonista/player/gpt/flora/Arvores-Murim), como variante
/// nova: o <see cref="SalgueiroArt"/> de sempre não muda. Em <c>look</c>, <c>"variante"</c> de 1 a 5 escolhe o modelo
/// (1 Nascente, 2 Remanso, 3 Lua Rosa, 4 Arco Verde, 5 Anciãos); sem ela, a variação do lugar escolhe.
/// <b>Onde mexer:</b> os desenhos em <c>BosqueModelos.cs</c>; paletas, raios e alturas em <c>ArvoreDoBosqueArt.cs</c>.
/// </summary>
public sealed class SalgueiroBosqueArt : ArvoreDoBosqueArt
{
    /// <inheritdoc />
    protected override int PrimeiraVariante => 0;
}
