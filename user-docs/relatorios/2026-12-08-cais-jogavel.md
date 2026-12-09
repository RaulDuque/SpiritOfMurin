# Cais da Lanterna na campanha

A planta ampliada usa os sprites de casas, cercas, bancas, píer e mobiliário por padrão. Quintais têm acessos individuais, os varais ficam nos lotes e o recinto da horta e dos currais ocupa o canto sudeste. O armazém usa um ponto seco perto do píer quando há espaço. A semente 20261126 foi usada para observar a composição em panorama.

## Verificação

- `dotnet build --no-restore` concluído com zero erros.
- O panorama foi renderizado no Godot em rodadas anteriores. A janela jogável foi aberta para o criador nesta entrega.
- Implementado. Testes aguardam solicitação do criador. A entrada nas casas, os vãos de cerca e as variações de margem ainda precisam de um percurso de teste.

## Estado atual e pendências

1. [05 · Casa de Chá](../../promp-codex/06-cais-fidelidade-visual/05-casa-de-cha/PROMPT.md) foi entregue no jogo, com porta interativa, salão e saída para o caminho exterior. O prompt permanece como histórico da tarefa.
2. [11 · Vegetação](../../promp-codex/06-cais-fidelidade-visual/11-vegetacao-terreno/PROMPT.md). Arbustos e canteiros em jardins, com revisão dos vãos e da licença antes de publicar os arquivos de arte.
3. [13 · Curral e fauna](../../promp-codex/06-cais-fidelidade-visual/13-curral-fauna/PROMPT.md) e [16 · NPCs e rotinas](../../promp-codex/06-cais-fidelidade-visual/16-npcs-rotinas/PROMPT.md) têm implementação no jogo: animais descansam/se alimentam e moradores têm rotas. Confirmar o comportamento real no checklist manual.
4. **“Marcas no curral” está implementada**, com etapas e falas de Nilo, Mei, Brasa e Tomé; ver `src/Plains/PlainsGame.Village.CurralQuest.cs`. A entrada/saída da Casa de Chá está em `src/Plains/PlainsGame.VillageMap.cs`. Falta a validação manual completa, inclusive salvar e retomar entre etapas, percorrer as duas entradas do curral e conferir interiores, píer, margens, cercas e canteiros.

[Pedido original](prompts/34-publicacao-cais-jogavel.md)
