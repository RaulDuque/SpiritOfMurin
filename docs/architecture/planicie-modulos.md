# Módulos da Planície Verdejante

`PlainsGame` é a classe parcial ligada à cena `src/Plains/Plains.tscn`. Os arquivos parciais compartilham o mesmo nó, o mesmo jogador e o mesmo estado da jornada.

## Onde editar

| Responsabilidade | Arquivo |
| --- | --- |
| Entrada da cena, carregamento da Planície, ciclo de jogo e encaminhamento de controles | [PlainsGame.cs](../../src/Plains/PlainsGame.cs) |
| Mapa, minimapa, marcadores, caderno de pistas e cache de blocos para leitura do terreno | [PlainsGame.Map.cs](../../src/Plains/PlainsGame.Map.cs) |
| Golpes, Disparo de Ki, alvos e eventos de combate das criaturas | [PlainsGame.Combat.cs](../../src/Plains/PlainsGame.Combat.cs) |
| Ação de interação, seleção de alvo, trabalho com ferramenta, coleta, carcaças e rastros | [PlainsGame.Interaction.cs](../../src/Plains/PlainsGame.Interaction.cs) |
| Bolsa, ficha, Livro, atalhos e fabricação | [PlainsGame.Inventory.cs](../../src/Plains/PlainsGame.Inventory.cs) |
| Meditação, moedas e fotografia do estado gravado na jornada | [PlainsGame.Journey.cs](../../src/Plains/PlainsGame.Journey.cs) |
| Água, escavação, acampamento, equipamentos e progressão | Arquivos parciais já existentes pelo nome do sistema em `src/Plains/`. |

## Cais da Lanterna

| Responsabilidade | Arquivo |
| --- | --- |
| Colocação na Planície, estado do Cais gravado na jornada e ícone no mapa | [PlainsGame.Village.cs](../../src/Plains/PlainsGame.Village.cs) |
| Montagem exterior, posição e colisão das peças, iluminação, píer, barco, portas da vila e entrada pela Galeria | [PlainsGame.Village.Layout.cs](../../src/Plains/PlainsGame.Village.Layout.cs) |
| Traçado das passarelas e ramais, conexão com praça e portas | [PlainsGame.Village.Paths.cs](../../src/Plains/PlainsGame.Village.Paths.cs) |
| Relógio, amanhecer, horários, presença e iluminação dos moradores | [PlainsGame.Village.Routine.cs](../../src/Plains/PlainsGame.Village.Routine.cs) |
| Conversas, pistas e navegação nas opções de diálogo | [PlainsGame.Village.Dialogue.cs](../../src/Plains/PlainsGame.Village.Dialogue.cs) |
| Barraca, compra e venda e despacho das ações comerciais | [PlainsGame.Village.Trade.cs](../../src/Plains/PlainsGame.Village.Trade.cs) |
| Reparo e encomendas da oficina | [PlainsGame.Village.Smith.cs](../../src/Plains/PlainsGame.Village.Smith.cs) |
| Entrada, saída e mapa dos interiores | [PlainsGame.VillageMap.cs](../../src/Plains/PlainsGame.VillageMap.cs) |
| Dados da planta, horários e comércio | [plains_vilarejo.json](../../assets/data/plains/plains_vilarejo.json) |
| Colocação pela semente e verificação do espaço físico | [PlainsGenerator.Village.cs](../../src/Plains/PlainsGenerator.Village.cs) |

Para alterar a silhueta de uma peça, use a classe `*Art.cs` correspondente. Para alterar sua posição, procure o campo de planta no JSON e a montagem exterior. Para alterar os percursos, comece por `BuildVillagePaths`. O [catálogo de referências](../../promp-codex/cais-arquivos-para-gemini.md) lista os arquivos visuais.

## Verificação da extração

- `PlainsGame.cs` passou de 2.260 para 737 linhas.
- `PlainsGame.Village.cs` passou de 832 para 123 linhas.
- Compilação passou com 0 erros e 4 avisos em outros arquivos. A divisão moveu os membros existentes e manteve os mesmos pontos de entrada.

