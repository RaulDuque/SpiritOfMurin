# Prompt 05 · Casa de chá e convivência

Use a ilustração de referência fornecida pelo criador como alvo de composição e acabamento para o Cais da Lanterna, um RPG Godot 4.7.2/.NET em C#. Antes de editar, leia `design/art/art-bible.md` (§§ 2–4), `docs/elementos/PADRAO.md` e `docs/elementos/APARENCIA-APROVADA.md`. Trabalhe com a planta de 28 × 27 ladrilhos e preserve o carregamento de `previous_layout` e `legacy_layout`. As caixas de referência são `[x0,y0,x1,y1)`, aproximadas, em pixels da imagem de 2688 × 1512. Os valores hexadecimais são amostras pontuais da referência, úteis para comparação e sujeitos à luz da cena. Compare a posição dos pés e a geometria com a planta em jogo antes de converter qualquer medida de tela em dimensão nativa. A distância entre as duas paliçadas corresponde aproximadamente ao dobro da largura nativa da vila nesta imagem.

## Referência de trabalho

| Recorte | Elemento |
| --- | --- |
| `[891,310,1251,574)` | Casa de chá, telhado de palha principal, extensão lateral, tecido azul e mesas |
| `[890,475,1203,576)` | Jarros, louça, caixotes e assentos sob o beiral |
| `[1210,443,1293,544)` | Mesa externa com pessoa em posição sentada |
| `[947,551,1083,613)` | Acesso público em terra com pedras que se afina junto à avenida |

Faça o volume de palha se diferenciar das residências de telha. A cumeeira tem peças de madeira amarradas, a massa da palha cai em faixas sobrepostas e as pontas projetadas criam um recorte irregular. A extensão direita é mais baixa e estreita, apoiada num poste. Deixe um corredor de entrada sob tecido azul, com prateleiras nos dois lados, tigelas e bules legíveis. Use potes, pequenos tamboretes, mesas redondas ou quadradas e espaço negativo na frente da porta. Amostras da imagem: base da cumeeira `(1057,340) #5e4421`, palha `(1015,400) #8e6b35` e `(1147,417) #ab8346`, tecido `(1043,452) #4a5872`, extensão `(1185,388) #ba965a`.

## Implementação

1. Compare a posição de `DetalheCais.CasaDeCha` em `src/Plains/PlainsGame.Village.LargerCais.cs` com o recorte. Mantenha o acesso à avenida e a vista do santuário sem sobreposição de volumes.
2. Separe cobertura, corpo aberto, cortina, mesas, louça, postes e sombra em camadas, com pivô no limite tocável da fachada. Entregue uma mesa e um assento reutilizáveis, uma travessa de louças e pelo menos duas variações de palha. Caso use render 3D, exporte com câmera ortográfica travada para reaproveitar os ângulos e preserve a mesma direção da iluminação nos sprites.
3. Ligue a arte em `src/Elements/Vilarejo/DetalhesCaisArt.cs` (`TeaHouse`) e ao pivô de `src/Plains/VillageDistrictProp.cs`. Mantenha um corredor de entrada sem colisão de enfeites. A mesa, os pilares e o corpo devem ter apoios próprios quando ocuparem espaço caminhável.
4. Para a ocupação visual, esboce um NPC sentado ou posicionado atrás da bancada, com espaço suficiente para a silhueta e sem travar a passagem. Use a montagem local e `src/Plains/VillagePublicProp.cs` para pedestres que contornam o pátio.
5. Verifique o acesso no zoom de jogo e leia a silhueta no F8. Nesta etapa a casa de chá funciona como cenário; a imagem pode indicar atividade sem exigir comércio novo.

## Aceitação

- A palha se distingue de madeira e telha a distância, a extensão tem poste e sombra próprios, e a porta continua visível.
- Louças e mesas são reconhecíveis numa aproximação. A montagem mostra espaço para sentar sem bloquear a entrada ou o ramal.
- Oclusão da pessoa sob beiral e mesa bate com os apoios no chão. A prévia permite reconhecer casa de chá, santuário e residência como três volumes distintos.

## Encerramento

Entregue os arquivos-fonte editáveis, os recortes ou a arte montada com transparência quando aplicável, e um índice de pivôs, camadas e dimensões nativas. Rode `dotnet build`. Capture a mesma zona antes e depois, com a mesma semente `20261126`, enquadramento e hora diurna. Repita uma captura noturna para revisar luz e legibilidade. Registre o que foi medido, o que foi comparado visualmente e as exceções que exigiram ajuste de posição. Na prévia use **F8** para a composição da vila e o zoom do personagem para inspecionar contornos e oclusão.
