# Cais da Lanterna — arquivos para revisão visual

O Cais fica na Planície Verdejante. O jogador passa pelo portão a pé. As residências e a oficina têm interiores separados e devolvem o jogador à mesma porta. A imagem de referência do Gemini orienta o acabamento das peças e a composição.

## Do detalhe da referência ao arquivo do projeto

| Elemento | Onde editar |
| --- | --- |
| Grama, terra, tufos e flores | `src/Plains/ChunkGround.Relva.cs` · `assets/data/plains/plains_worldgen.json` — aparência aprovada pelo usuário |
| Bordas e cantos do chão | `src/Plains/ChunkGround.Bordas.cs` · `src/Plains/ChunkGround.cs` (chamada do desenho das bordas) — aparência aprovada pelo usuário |
| Marcas de toca, terra revirada e casco | `src/Plains/ChunkGround.Marcas.cs` — aparência aprovada pelo usuário |
| Rio, vau, areia úmida e reflexos | `src/Plains/ChunkGround.Riacho.cs` · `src/Plains/WaterFx.cs` · `src/Plains/PlainsGenerator.Lakes.cs` — aparência aprovada pelo usuário |
| Largura variável, profundidade e vaus | `src/Plains/PlainsGenerator.cs` — `CreekReachAt`, `InCreekChannel` e `TileAt`. Ajustes em `src/Plains/PlainsGenSettings.cs` e `assets/data/plains/plains_worldgen.json` (`creek_width_multiplier`, `creek_width_variation`, `creek_reach_length`, `creek_shallow_shelf`) — aparência aprovada pelo usuário |
| Corredeiras, pedras e espuma | `src/Plains/PlainsGenerator.cs` — `HasCreekRock`, `CreekFlowDirection`. `src/Plains/ChunkGround.Riacho.cs` — pedras e tonalidade. `src/Plains/WaterFx.cs` — animação e espuma. `src/Plains/PlainsGame.Water.cs` — arrasto do personagem, ajustável no JSON com `creek_rapid_speed` — aparência aprovada pelo usuário |
| Barrancos do rio | `src/Plains/PlainsGenerator.cs` — `OnSteepCreekBank`. `src/Plains/ChunkGround.Bordas.cs` — face do barranco. `src/Plains/PlainsGame.Water.cs` — bloqueio de subida a partir da água — aparência aprovada pelo usuário |
| Trilha do Riacho, terra batida e pedras do vau | `src/Elements/Vilarejo/TrilhaArt.cs` — aparência aprovada pelo usuário |
| Caminhos da vila e lajes da praça | `src/Elements/Vilarejo/CaminhoArt.cs` · `src/Elements/Vilarejo/PedrasDaPracaArt.cs` |
| Píer e barco | `src/Elements/Vilarejo/CaisArt.cs` · `src/Elements/Vilarejo/BarcoArt.cs` — desenho. `src/Plains/PlainsGenerator.Village.cs` — encaixe do píer na margem. `src/Plains/PlainsGame.Village.Layout.cs` — tablado, barco e posição de Tomé. `src/Plains/PlainsGame.Water.cs` — piso seco sobre o tablado. |
| Casa Murim e beirais | `src/Elements/Vilarejo/CasaArt.cs` · `src/Elements/Vilarejo/TelhadoMurimArt.cs` |
| Forja, oficina, bigorna e barril | `src/Elements/Vilarejo/ForjaArt.cs` · `src/Elements/Vilarejo/OficinaArt.cs` · `src/Elements/Vilarejo/BigornaArt.cs` · `src/Elements/Vilarejo/BarrilArt.cs` |
| Interior das casas e da oficina | `src/Elements/Vilarejo/InteriorVilarejoArt.cs` · `src/Plains/PlainsGame.VillageMap.cs` |
| Barraca e poço | `src/Elements/Vilarejo/BarracaArt.cs` · `src/Elements/Vilarejo/PocoArt.cs` |
| Paliçada, portão e lanterna | `src/Elements/Vilarejo/CercaArt.cs` · `src/Elements/Vilarejo/PortaoArt.cs` · `src/Elements/Vilarejo/PosteLanternaArt.cs` |
| Tomé, Lumi, Brasa e Juca | `src/Elements/Vilarejo/TomeArt.cs` · `src/Elements/Vilarejo/LumiArt.cs` · `src/Elements/Vilarejo/BrasaArt.cs` · `src/Elements/Vilarejo/JucaArt.cs` |
| Pinheiro, salgueiro, bambu e moitas | `src/Elements/Flora/PinheiroArt.cs` · `src/Elements/Flora/SalgueiroArt.cs` · `src/Elements/Flora/BambuArt.cs` · `src/Elements/Flora/ArbustoArt.cs` |
| Rochas musgosas e estelas | `src/Elements/Rocks/RochaArt.cs` · `assets/data/elements/rochas/` — estelas e santuários novos permanecem ideias da referência |

**Para revisar com o Gemini:** preserve os elementos marcados como **aparência aprovada pelo usuário**. A aprovação é visual, inclusive nas linhas que também apontam para código de física e geração. Os caminhos internos do Cais e as pedras da praça continuam abertos à revisão.

## Arquivos que unem tudo

- `src/Plains/PlainsGame.Village.Layout.cs` monta peças, portas, luz, colisões, cais, barco e moradores. `src/Plains/PlainsGame.Village.Paths.cs` traça as passarelas e ramais.
- `src/Plains/PlainsGenerator.Village.cs` escolhe o lugar na margem e reusa a posição gravada da vila.
- `assets/data/plains/plains_vilarejo.json` define planta, dimensões, coordenadas dos moradores, horários e luz.
- `src/Plains/Village.cs` liga dados e estado às classes de desenho.
- `src/Plains/PlainsGame.VillageMap.cs` e `src/Plains/VillageMapPieces.cs` cuidam das portas e áreas internas.

[Plano de expansão do Cais](plano-expansao-cais.md) · [Mapa dos módulos da Planície](../docs/architecture/planicie-modulos.md)

## Expansão do Cais

| O que editar | Arquivos |
| --- | --- |
| Traçado do portão ao píer, largura de 38,5 px, ramais até o poço, as quatro portas, a barraca da Lumi e a oficina | `src/Plains/PlainsGame.Village.Paths.cs` · `assets/data/plains/plains_vilarejo.json` |
| Desenho da estrada de blocos, da curva e das trilhas de terra | `src/Elements/Vilarejo/CaminhoArt.cs` · `src/Plains/Village.cs` (`VillageGround._Draw` chama `CurvaBlocosNorteLeste`) |
| Cercados e deslocamento dos animais | `src/Plains/PlainsGame.Village.Pens.cs` · `src/Elements/Fauna/*CurralArt.cs` · `src/Elements/Fauna/FaisaoArt.cs` |
| Banca da Mei, catálogo, preços e estoque | `src/Plains/PlainsGame.Village.Layout.cs` · `src/Plains/PlainsGame.Village.Trade.cs` · `assets/data/plains/plains_vilarejo.json` (`fish_shop`) · `src/Elements/Vilarejo/MeiArt.cs` |
| Horários, moradores nas casas e portas de saída | `src/Plains/PlainsGame.Village.Routine.cs` · `src/Plains/PlainsGame.VillageMap.cs` · `assets/data/plains/plains_vilarejo.json` (`hours`, `house_residents`) |

A estrada principal é de blocos. O píer é de madeira. A curva ocupa uma peça própria entre os dois segmentos de blocos. As duas casas do sul têm 58 px entre as paredes. Jornadas novas usam 16 × 21 ladrilhos de vila. Saves antigos com o Cais gravado mantêm suas coordenadas e a altura original de 17 ladrilhos.

## Prévia

Na janela de teste do Cais, use **Esc → Recompilar prévia** para pedir uma recompilação e voltar à praça. O monitor também observa os arquivos de arte e os dados da Planície. Em caso de erro de compilação, a última versão válida fica aberta.

[Aparência aprovada](../docs/elementos/APARENCIA-APROVADA.md)

## Texto para copiar junto com os arquivos

> Analise os arquivos do Cais da Lanterna do Spirit of Murin, um RPG Godot 2D em C# com câmera top-down 3/4. Compare a captura atual com a referência que enviei. Para cada discrepância de arte, indique o método já existente que pode ser ajustado, os detalhes que trariam maior ganho à escala do jogador e quais medidas precisam ser coordenadas com planta, colisão ou luz. O exterior continua na Planície e só o interior das construções é uma área separada. Use a grama aprovada como referência de variação localizada de tom, contraste na escala do jogador e bordas orgânicas. Priorize telhados, piso, margem do rio, poço, escala dos objetos e legibilidade de passagem. Sugira arte procedural original usando o padrão de desenho atual.
