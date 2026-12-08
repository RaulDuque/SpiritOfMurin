# Prompt 11 — Vegetação, grama, terra e relevo

Você trabalha no Spirit of Murin, RPG 2D em C# no Godot. Faça o terreno do Cais se aproximar da textura, densidade e distribuição da imagem de referência. A prioridade é uma composição de massas e claros locais em torno de vias e construções. Preserve o chão da Planície que já foi aprovado e apresente a releitura em variante local.

## Recortes e paleta

Coordenadas `(x0,y0,x1,y1)` estimadas visualmente no PNG **2688 × 1512**, com extremo direito/inferior exclusivo.

- Bosque oeste `(0,0,189,1512)`. Duas ou três formas de copa com planos escuros, galhos pesados aparentes e raízes em leque tornam a borda sinuosa. Pedras grandes, bambu em grupos finos e arbustos menores quebram o ritmo.
- Clareira ao norte `(185,0,1080,230)`. Terra pisada larga e irregular, dedos de vegetação avançando sobre a areia e sombras contaminando a grama ao redor das copas.
- Gramado interno e entre construções `(320,333,1913,1367)`. Verde-oliva amarelado, microtufos e pequenas manchas de terra concentradas junto a escadas, lenha e passagens. Trate a densidade por grupos, com pequenos respiros.
- Talude e pedras da margem `(2353,83,2665,369)`. Rochas com topo claro, faces escuras e dimensão visível ao lado das ervas altas. Os contatos com o solo são escuros e estreitos.

Médias de referência `#717736` em `(1492,962,1512,985)` para o gramado interno, `#737F31` em `(1349,516,1380,546)` para outro gramado iluminado e `#314923` em `(38,173,64,192)` para a encosta sombreada. Use as cores como amostras de luz de cena.

## Execução

1. Faça um mapa de massas em quatro marcadores fixos: margem oeste, trilha da entrada, pátio em grama e talude. Marque o pé das árvores e a direção de sombra. Compare os recortes em F8 com a mesma rotação dos lados da vila e anote onde a escala do jogo diverge da referência.
2. Produza um kit em níveis de tamanho: relva baixa em 32 px do mundo, tufos médios, plantas altas, rochas com faces e duas ou três copas reutilizáveis. Para o kit raster, exporte alfa limpo, pé e massa de sombra separados. Para o procedural, use sementes estáveis e grupos de baixa frequência para evitar textura uniforme.
3. Preserve a relva original em `src/Plains/ChunkGround.Relva.cs`, as beiras em `src/Plains/ChunkGround.Bordas.cs` e as marcas aprovadas em `src/Plains/ChunkGround.Marcas.cs`. Consulte `assets/data/plains/plains_worldgen.json` para escala global, `src/Elements/Flora/ArbustoArt.cs`, `src/Elements/Flora/BambuArt.cs`, `src/Elements/Flora/ArvoreDoBosqueArt.cs` e `src/Elements/Rocks/RochaArt.cs` para pontos de integração. Use `src/Plains/PlainsGame.Village.LargerCais.cs` e `src/Plains/VillageDistrictProp.cs` para ornamentos locais.
4. Posicione as massas grandes em volta do Cais, mantendo folga de circulação no interior. Use colisão em base de tronco e rocha, com copa atrás e na frente do jogador segundo o ponto de pé. Verifique as sombras no dia e na noite. Cristas de talude devem indicar altura por camadas e casar com a colisão existente da margem.
5. Entregue a prancha com mancha de solo, silhuetas principais, sombra e acabamentos, os caminhos dos arquivos usados e exemplos de repetição lado a lado. Registre a diferença da variante com a base aprovada em `docs/elementos/APARENCIA-APROVADA.md`.

## Aceitação

A composição precisa manter um miolo iluminado com a periferia emoldurada por volumes e sombra. Cada superfície conserva escala e textura reconhecíveis na câmera próxima. A sobreposição de arbustos ou copas não esconde as passagens e o posicionamento volta a ser reproduzido ao carregar a mesma semente.
