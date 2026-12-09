namespace SpiritOfMurin.Elements;

/// <summary>
/// O que uma pessoa do vilarejo esta fazendo agora. O Lead Dev escreve (rotina por hora);
/// a arte em Elements/Vilarejo so le e escolhe a pose. Fica aqui para Elements nao depender de Plains.
/// </summary>
public enum GenteAtividade
{
    Idle,
    Forge,
    ServeTea,
    Patrol,
    Rest,
    Talk,
}
