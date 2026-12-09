# Prompt 19 — Converter artes em camadas jogáveis com Godot/C#

## Copie e cole com as referências de cada peça

Você é responsável pela integração de arte do Cais da Lanterna. Construa uma prova jogável no Godot .NET com três elementos: casa frontal de ardósia, portão/paliçada e poço. Use os recortes e as metas dos prompts 02, 03 e 07. O alvo é o aspecto do PNG do criador. O mesmo mapa continua com entidades, física, navegação, interiores e relógio em C#.

### Início

1. Confira o projeto em `design/art/art-bible.md` (§§ 2, 3, 4 e 8), `docs/elementos/PADRAO.md` e `docs/elementos/APARENCIA-APROVADA.md`. Leia [MEDICAO.md](../MEDICAO.md) e [FERRAMENTAS.md](../FERRAMENTAS.md).
2. Faça duas pequenas provas da mesma casa: recorte redesenhado em 2D e, se a silhueta justificar, render ortográfico da geometria modular em Blender. Compare no tamanho do personagem, à luz do dia e no zoom F8.
3. Para cada asset, liste o pivô dos pés, a base de colisão, entrada, área de oclusão, cor e variações. Trabalhe em PNG RGBA por peça ou atlas. Se a referência exigir reconstrução da parte oculta por outra peça, complete as formas antes de integrar. Use a imagem inteira como camada de calibração apenas na prévia.

### Meio

4. Exporte corpo, telhado/primeiro plano, sombra, máscara de oclusão e luz quando forem úteis e mantenha o mesmo pivô em todas as imagens da peça. Use PNG com transparência e pixel art com filtro nearest nas prévias comparadas. O tamanho aparente deve repetir o enquadramento, e a forma deve funcionar na câmera de jogo. Registre a grade do atlas, margens e âncoras.
5. Use `TileMapLayer` para piso repetível e `Sprite2D`/atlas para elementos altos. Alinhe os grupos de Y-sort pelos pés. Mapeie o dado estável do elemento para a textura no ponto em que `VillagePiece._Draw` ou a construção do nó distribui a arte. Use formas físicas independentes do alfa da imagem. Use o visual C# atual como opção de prévia durante a migração.
6. Integre a prova em `src/Plains/Village.cs`, `PlainsGame.Village.Layout.cs` e, quando necessário, em `VillageMapPieces.cs`. Mantenha a entrada pela porta, os horários e luzes, o abrigo e as colisões. Um exportador pode ler os dados e gerar recursos `.tres`/cenas `.tscn`. Se for necessário gerar código, gere C# que instancia sprites, usa retângulos de atlas e ajusta pivôs. Evite representar milhares de pixels de pintura por chamadas a retângulos.

### Fim

7. Entregue a cena de comparação, PNGs e arquivos-fonte de arte, ficha de pivôs/colisão e uma prévia andando atrás de uma construção, atravessando o portão e dando a volta no poço. Compare F8 e câmera normal. Para as máscaras alinhadas pelos pés, use como meta experimental IoU ≥ 0,85 para a silhueta da casa, com relocalização independente de elementos e sombras.
8. Compile com `dotnet build`. Confira a troca F8 e entrada/saída de interior, luz noturna, ausência de duplicação entre sprite novo e desenho atual e contagem de texturas na cena. Informe a memória aproximada de textura, o recorte comparado e o que ainda precisou de retoque manual. Só então replique a abordagem nos demais prompts.
