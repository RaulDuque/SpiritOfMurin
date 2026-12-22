# 08R · Leitura cromática da sessão

Sete WEBPs inspecionados. Referências privadas em Atelie08R-capturas, sem redistribuição. Índice pela parte entre parênteses do nome.

|Nº|Imagem|Leitura e decisão sugerida|
|---|---|---|
|1|10|Embarcadouro. A água fria destaca o píer, mas o corte entre madeira e grama é duro. Reservar a curva de aproximação e pôr juncos só de um lado.|
|2|20261219-124430|Oficina, chá e praça. Solo e paredes quentes disputam atenção. Sombra fria nos rodapés e terra batida localizada.|
|3|20261219-124444|Poço, tendas, moradias, curral e hortas. A mesma base oliva une usos diferentes. Separar palha, hortaliças e pedra por valor.|
|4|20261219-124458|Bosque com herói encoberto. A mediana cai para 76. Recuperar recorte da copa e manchas claras descontínuas antes de aumentar densidade.|
|5|20261219-124531|Travessia. A faixa retangular se destaca na água de amplitude estreita. Suavizar a máscara, sem esconder o vau.|
|6|8|Lama, sombras em cunha, pinheiros e sinais rubros. Graduar umidade, ancorar contato e manter a ponta da erva visível.|
|7|9|Trilha com toras e margem. Preservar a continuidade do eixo, acrescentar capim tombado e seixos nos ombros.|

## Medidas da imagem composta

Janela central de x 4–96% e y 23–92%, com possível presença de interface. Amostras locais em x,y,largura,altura na imagem 6 para grama (404,144,115,95), lama (1220,382,142,116) e pinho (710,320,55,55). Água na 5 (858,160,176,250). HSV calculado sobre RGB médio. Luma aproximada por pesos Rec.709 no sinal de 8 bits, sem linearização. Δ é p90 menos p10 arredondado separadamente. Cinco classes predominantes por centros de intervalos de 16 por canal com subamostragem a cada 7. São cores da composição iluminada.

|Fonte|RGB médio|HSV|Luma p10/50/90|Δ|Classes dominantes|
|---|---|---|---|---|---|
|1|#62684c|72° / 27% / 40%|65 / 106 / 132|68|#284858 #788848 #687838 #888848 #285868|
|2|#757042|53° / 43% / 45%|63 / 117 / 133|70|#788848 #687838 #888848 #787848 #687848|
|3|#736b42|50° / 42% / 45%|68 / 113 / 132|65|#788848 #687838 #788838 #888848 #584828|
|4|#4c5d3a|88° / 37% / 36%|68 / 76 / 119|51|#384828 #586838 #486838 #485828 #485838|
|5|#5f6846|76° / 32% / 40%|67 / 101 / 129|62|#586838 #687838 #584828 #486838 #a88858|
|água|#284f5a|192° / 55% / 35%|62 / 73 / 77|15|#284858 #285858 #285868 #284848 #183848|
|6|#545733|64° / 41% / 34%|65 / 76 / 110|45|#584828 #586838 #687838 #584838 #684838|
|grama|#5d743b|83° / 49% / 45%|98 / 104 / 123|25|#586838 #687838 #587838 #688848 #588848|
|lama|#5c4933|31° / 44% / 36%|63 / 75 / 85|22|#684838 #584828 #584838 #685838 #583828|
|pinho|#33853c|126° / 61% / 52%|83 / 112 / 141|58|#388848 #286838 #389838 #48a838 #287838|
|7|#526545|95° / 31% / 39%|58 / 99 / 122|65|#687838 #284848 #586838 #486838 #183848|

A distância de 43° entre grama e pinho, com apenas oito níveis entre medianas, dá separação pelo verde saturado e pouca hierarquia em escala de cinza. Na água, apenas 15 níveis centrais tornam degraus extensos especialmente legíveis. O bosque mistura meios-tons escuros. Aumentar saturação global intensificaria o problema na copa e nos itens. Reservar o maior contraste local para contorno do protagonista, coleta e perigo.

## Dois vídeos completos

Decodificação integral a 30 quadros/s. Média RGB e diferença absoluta média entre quadros consecutivos em janela x 20–310 e y 26–193 após redução por área a 384 × 212. Inspeção visual por sequências de amostras a 1 e 0,5 s. Todos os quadros entraram no processamento, sem revisão ocular individual de cada quadro.

- **1241-30.5171214**, 1912 × 1054, 828 quadros, 27,60 s. De 0 a 4 s, campo, pinheiro, bambu e forma angular escura na região da toca. De 4 a 10 s, combate com lobos, necessidade de espaço de leitura. De 10 a 14 s, margens e retângulos. De 14 a 21 s, arbustos densos e sobreposição com o herói. Até o fim, lama e campo aberto. Média (83,2 / 106 / 54,6), diferenças p50 5,85, p95 8,40 e máximo 10,66 no quadro 584.
- **1247-43.4283645**, 1890 × 1026, 235 quadros, 7,83 s. Até 3 s, faixas escuras no lago ao entardecer, juncos e areia. De 3 a 6 s, raposas e luz do protagonista. De 6 s ao fim, oclusão por árvore. Média (63,8 / 60,6 / 34), diferenças p50 2,94, p95 5,05 e máximo 5,73 no quadro 200.

Movimento de câmera e ação também alteram essas diferenças. Não indicam FPS do motor, falha de streaming ou tremulação comprovada.

## Do pigmento ao ambiente

ChunkGround.cs usa verdes #364726 #3e5835 #4d6a3c #5e733c #738443 #8a934a e desgaste #7f6a49. Lama #483725 #594631 #6d573e. Água #356678 #4b8294 #a6cfd4. Nos pinheiros PNG aparecem #246544 #277345 #368c47. NaturezaViva já traz uma ponte fria para luz amarela no pinho (#163b38 #245844 #427a50 #82ac61) e no rio (#28493c #497344 #769843 #b4bf62). Recuperar isso primeiro.

|Estudo|Sombra → médio → luz|Água|Benefício e limite|
|---|---|---|---|
|A Primavera de Jade|#304f42 #83a45e #d6de8a|#398284|Frescor na margem, pode clarear demais a praça.|
|B Vale de Esmeralda|#173938 #47794d #a4b861|#23596a|Boa umidade, perde detalhe à noite.|
|C Planície Dourada|#483e2e #8c9145 #d7c16a|#3d7073|Campos secos, risco de confundir palha e via.|
|D Bosque Ancestral|#162e31 #49633e #a09d55|#244858|Profundidade, exige aberturas na copa.|
|E Harmonia dos Cinco Elementos|#283740 #647f42 #ceb965|#29586c|Separa materiais, vermelho compete com coleta e lanterna.|
|F Vale do Riacho|#203b37 #628047 #c7bc69|#295e6c|Recomendada. Intermediários #375940 e #92a353, reflexo #67a69a, terra #bc955f e acento #f7d593.|

Comparar em horário e escala fixos. Em F, puxar sombra para azul-esverdeado, manter meios oliva e aquecer a borda exposta. Afastar planos por perda discreta de contraste, sem névoa sobre o herói. Usar cor refletida só na base, agrupar pixels em pequenas massas e reservar dithering esparso para transições. Limitar reflexos de água e chuva para não imitar brilho de coleta.

[Prancha](2026-12-19-atelier08r.html) · [Auditoria](2026-12-19-atelier08r-flora.md) · [Decisões](2026-12-19-atelier08r-decisoes.md)
