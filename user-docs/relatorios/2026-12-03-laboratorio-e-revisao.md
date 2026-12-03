# Laboratório vazio e revisão do código do jogo

O Painel e o título abrem o laboratório pelo caminho normal do Mapa de testes. O personagem de nível 100 conserva a bolsa abastecida. O menu Cenário de teste recria a sessão com um pinheiro, uma rocha, um javali, uma manada, uma alcateia ou um falcão. Limpar recria o cenário inicial. A criação passa por PlainsGenerator e PlainsWorld e usa as criaturas de campanha. As bancadas, as poses e a boca da Gruta do Eco continuam no título em Galeria de elementos. Os roteiros antigos que mencionam objetos por coordenadas no Mapa de testes agora se referem à Galeria.

## Alcance da revisão

Varredura estática da árvore de execução em src: 302 arquivos C# e 8 cenas. As 45 referências literais distintas a arquivos res:// encontradas em strings completas nesse conjunto existem na árvore Git. Os 112 JSON em assets/data puderam ser lidos como JSON. A contagem exclui caminhos montados por código, recursos carregados pelo editor e o protótipo web. A leitura detalhada acompanhou os fluxos abaixo. A compilação inclui os fontes de testes. A validade de cada valor dos dados, o carregamento de recursos no Godot e o comportamento de cada sistema ainda dependem de verificações próprias.

| Fluxo revisado | Resultado |
| --- | --- |
| Título e argumento do Painel → PlainsGame.Begin → geração e montagem do chunk | O caminho antigo povoava a Planície e depois acrescentava a vitrine. Agora a geração vazia termina antes das regras de povoamento, inclusive ao caminhar para outro bloco. |
| Cenário → descarte e nova sessão | A seleção cria uma nova cena com arquivo de teste dedicado. Deve-se conferir por uso real a limpeza de carcaças, alvos, clima e ações em andamento. |
| Desenho das variantes do Atlas → PixelForma | Com origem vertical em meio pixel, o arredondamento de fileiras consecutivas podia sobrepô-las e deixar frestas. A origem agora é alinhada antes de pintar as fileiras. |
| Draw de CervoArt e FalcaoArt | Reaproveitado o buffer de desenho por thread. No cervo, peito, garupa e articulações substituem a barra uniforme do tronco e das pernas. No falcão, asas se afunilam no rasante e se abrem em diagonal no pouso. |
| SaveGame.Write → confirmação | Abre diretamente o arquivo final para escrita e só depois compara o conteúdo. Interrupção durante a escrita pode perder a última jornada. Tratamento especificado no prompt 06. |
| Técnicas do prólogo → ReturnTechniques → Livro | O retorno por nível muda as técnicas seladas para enfraquecidas. O laboratório já começa com as técnicas plenas. Avaliar a recuperação pela prática exige uma jornada da campanha. |
| Testes antigos → EquipCheck.Game.TestMapPhase | O roteiro que espera a exposição completa ao abrir TestMap deve passar a pedir Gallery para essas asserções. O laboratório precisa de expectativas próprias quando o criador liberar os testes. |

## Conferência pendente

1. No Painel, abrir Mapa de testes e atravessar dois limites de bloco. Conferir chão livre, menu utilizável e ausência de legendas e criaturas espontâneas.
2. Selecionar Manada, depois Falcão, depois Limpar. Conferir o comportamento de encontro único e a ausência de corpos, alvos e mensagens do anterior. No título, confirmar que Continuar ainda abre a jornada da campanha.
3. Na Galeria, observar o lobo do Atlas andando a 1×, a silhueta do cervo pastando e a abertura do falcão após o rasante. A composição final em jogo aguarda o criador.

Compilação final com .NET 10: 0 erros, 4 avisos (Inspecao, InventarioCheck, Player e TechCheck). Jogo, testes e Painel ficaram fechados. As imagens usadas para análise vieram do criador e são anteriores à entrega.
