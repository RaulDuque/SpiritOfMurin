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

A janela de teste abre em visão geral. **F8** alterna entre o enquadramento da vila inteira e a câmera do personagem. O enquadramento inclui o píer e se ajusta ao tamanho da janela. Use **Esc → Recompilar prévia** para pedir uma recompilação e voltar ao Cais. O monitor também observa os arquivos de arte e os dados da Planície. Em caso de erro de compilação, a última versão válida fica aberta.

[Aparência aprovada](../docs/elementos/APARENCIA-APROVADA.md)

## Texto para copiar junto com os arquivos

> Analise os arquivos do Cais da Lanterna do Spirit of Murin, um RPG Godot 2D em C# com câmera top-down 3/4. Compare a captura atual com a referência que enviei. Para cada discrepância de arte, indique o método já existente que pode ser ajustado, os detalhes que trariam maior ganho à escala do jogador e quais medidas precisam ser coordenadas com planta, colisão ou luz. O exterior continua na Planície e só o interior das construções é uma área separada. Use a grama aprovada como referência de variação localizada de tom, contraste na escala do jogador e bordas orgânicas. Priorize telhados, piso, margem do rio, poço, escala dos objetos e legibilidade de passagem. Sugira arte procedural original usando o padrão de desenho atual.


## Planta anterior de 22 × 23 ladrilhos

Essa versão da planta tem sete casas. A sexta posição de cada entrada em `layout.houses` indica a fachada (0 sul, 1 norte, 2 oeste). As portas e o ponto de retorno acompanham essa orientação. O mapa anterior de 16 ladrilhos de largura usa `legacy_layout` ao carregar. Os cercados ficam no sudeste, com piso de terra e bebedouro. A peixaria da Mei usa toldo azul e bandejas de peixe em `BarracaArt.cs`. A passagem sul entre as residências se conecta à avenida de blocos.


## Composição, relevo e circulação

| O que ajustar | Onde editar |
| --- | --- |
| Descida oeste da praça e folga entre a rua e as casas centrais | `src/Plains/PlainsGame.Village.Paths.cs` (eixos norte, oeste e leste) · `assets/data/plains/plains_vilarejo.json` (coordenadas reais das fachadas) |
| Curva local do rio | `src/Plains/PlainsGenerator.Village.cs` (`VillageCreekBend`, `PlanAt`) · `src/Plains/PlainsGenerator.cs` (`CreekX` e `CreekReachAt`). A curva desloca o canal para longe da vila depois do píer, com transição gradual. |
| Água, relevo da margem e física | `src/Plains/ChunkGround.Riacho.cs` · `src/Plains/ChunkGround.Bordas.cs` · `src/Plains/WaterFx.cs` · `src/Plains/PlainsGame.Water.cs`. Desenho, profundidade e corrente leem o mesmo traçado do gerador. |
| Terraço, escadaria, santuário, mural e suprimentos | `src/Plains/PlainsGame.Village.PublicSpace.cs` (posições e colisão) · `src/Elements/Vilarejo/EspacoPublicoArt.cs` (arte) |
| Pedestres em percursos curtos | `src/Plains/VillagePublicProp.cs` (movimento) · `src/Plains/PlainsGame.Village.PublicSpace.cs` (trajetos) · `src/Elements/Vilarejo/EspacoPublicoArt.cs` (roupa e desenho) |

O terraço representa altura no desenho e restringe a entrada pela escadaria com colisões nas laterais. A elevação física em vários níveis, a navegação de NPCs com desvio de obstáculos e os interiores próprios para novas construções ainda são trabalhos separados. Ao comparar capturas com a referência, confira se os pés dos NPCs, as entradas e o tablado coincidem com o piso desenhado.


## Vista geral e detalhes por área

| O que ajustar | Onde editar |
| --- | --- |
| Enquadramento do portão à cerca sul e do lado de terra ao píer | `tools/godot/previa-cais.gd` |
| Beirais curvos, fileiras de telhas, portas de madeira e variação de fachadas | `src/Elements/Vilarejo/TelhadoMurimArt.cs` · `src/Elements/Vilarejo/CasaArt.cs` · cores das telhas em `layout.houses` de `assets/data/plains/plains_vilarejo.json` |
| Fachada da ferraria, fornalha de arco e pátio de trabalho | `src/Elements/Vilarejo/OficinaArt.cs` · `src/Elements/Vilarejo/ForjaArt.cs` · `src/Elements/Vilarejo/EspacoPublicoArt.cs` |
| Lenha, estante, varais, jardineiras, horta, redes e tinas | `src/Elements/Vilarejo/DetalhesCaisArt.cs` · colocação e colisões em `src/Plains/PlainsGame.Village.PublicSpace.cs` |
| Areia úmida, juncos, espuma nas curvas e sombra do tablado na água | `src/Plains/ChunkGround.Riacho.cs` · `src/Plains/WaterFx.cs` |

A captura da semente 20261126 confirmou o enquadramento geral e a troca das câmeras por F8. A referência ainda tem mais variação de edifícios, moradores com atividades próprias e mais densidade de objetos em torno da praça e na margem. Use como comparação ao propor as próximas mudanças.


## Planta de 28 × 27 ladrilhos

| Ajuste | Arquivos |
| --- | --- |
| Tamanho da vila, sete residências, orientação das portas, acessos sul e ruas da praça | `assets/data/plains/plains_vilarejo.json` (`layout`, `layout.square`) · `src/Plains/PlainsGame.Village.SquarePaths.cs` |
| Calçamento de juntas contínuas e anel de lajes ao redor do poço | `src/Elements/Vilarejo/CalcamentoCaisArt.cs` · `src/Plains/Village.cs` |
| Portão de ardósia e paliçadas de madeira | `src/Elements/Vilarejo/PortaoArt.cs` · `src/Elements/Vilarejo/CercaArt.cs` |
| Limites dos quintais, bancos, casa de chá, horta irrigada e rotas de pedestres | `src/Plains/PlainsGame.Village.LargerCais.cs` · `src/Elements/Vilarejo/DetalhesCaisArt.cs` |
| Passada direcional, pausas e visuais dos pedestres | `src/Plains/VillagePublicProp.cs` · `src/Elements/Vilarejo/PedestreCaisArt.cs` |
| Compatibilidade das plantas antigas | `src/Plains/VillageSettings.cs` (`LayoutForHeight`) · `src/Plains/PlainsGenerator.Village.cs` · `legacy_layout` e `previous_layout` no JSON |

A nova vila ocupa 756 ladrilhos dentro da cerca, ante 506 da planta de 22 × 23. A rua do portão dobra para o píer. Três ruas completam o quarteirão da praça, e o caminho mais interno permite dar a volta no poço. A casa de chá é parte do cenário. Os moradores de serviço continuam com seus horários e os novos pedestres seguem rotas locais.


## Pacote de fidelidade visual

Use o [índice de 19 prompts](06-cais-fidelidade-visual/README.md) junto da imagem do criador. A [medição](06-cais-fidelidade-visual/MEDICAO.md) dá coordenadas e amostras RGB na referência e na captura local. O [comparativo de ferramentas](06-cais-fidelidade-visual/FERRAMENTAS.md) indica o que serve para recortar, renderizar ou importar assets e onde entra a integração em C#.
