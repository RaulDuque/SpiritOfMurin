# Medição da referência e da prévia

A referência é o PNG fornecido pelo criador, com a vila, o rio e os personagens. A captura do Godot usa a semente 20261126, cerca de 13h, câmera F8, janela 1536 × 864 com quadro nativo de 768 × 432, HUD oculto e commit `2ec2509`. As imagens permanecem fora do Git. As caixas usam origem superior esquerda e limite final exclusivo. Os limites da cerca na referência foram marcados manualmente pelo piso. A câmera do Godot projetou os marcos da cerca no quadro nativo.

- Referência: 2688 × 1512 (4,064,256 pixels), SHA-256 `fbfe102abcfe067e6295ddc60549fa23158533c4a2fa3eea4e23b9eae1312249`. Proporção da cerca no quadro: 1.583.
  Grupos dominantes no quadro inteiro: #708030 (4.7%), #607030 (4.3%), #808030 (3.9%), #407080 (2.8%).
- Captura: 768 × 432 (331,776 pixels), SHA-256 `a496e7a437ed49eee15646f14684aa6e6550d8eb30dd6c791a9569a138fa8579`. Proporção da cerca no quadro: 1.040.
  Grupos dominantes no quadro inteiro: #708040 (15.4%), #304020 (10.3%), #607030 (10.2%), #506030 (4.0%).

| Material | Recorte referência | Média sRGB | Recorte jogo | Média sRGB | Grupos dominantes referência → jogo |
| --- | --- | --- | --- | --- | --- |
| ardósia do portão | `(781, 197, 844, 215)` | `#404445` | `(245, 15, 265, 21)` | `#4B5055` | `#202020, #303030, #203030` → `#405050, #607070, #404050` |
| telha da forja | `(349, 296, 502, 352)` | `#7C3F26` | `(152, 73, 184, 83)` | `#7C4936` | `#502010, #602010, #B06040` → `#804030, #402010, #906040` |
| pátio da forja | `(343, 546, 365, 572)` | `#977A4C` | `(158, 116, 170, 131)` | `#73673F` | `#806030, #A08050, #A09060` → `#707040, #706030, #403020` |
| palha da casa de chá | `(982, 379, 1146, 420)` | `#B5914F` | `(279, 88, 301, 93)` | `#8D7444` | `#B09050, #C09050, #B09040` → `#705030, #B09050, #907040` |
| rua principal | `(884, 642, 918, 665)` | `#7A7467` | `(379, 148, 397, 161)` | `#838071` | `#807060, #707060, #807070` → `#909080, #808070, #505040` |
| água do canal | `(2428, 531, 2450, 551)` | `#4F8284` | `(620, 190, 646, 215)` | `#36616F` | `#407080, #407070, #408080` → `#306070, #305060, #205060` |
| areia da margem | `(2357, 799, 2375, 815)` | `#B99760` | `(569, 198, 578, 219)` | `#80754C` | `#B09060, #B09050, #A08050` → `#305030, #B09060, #B08060` |
| grama da praça | `(1492, 962, 1512, 985)` | `#717736` | `(373, 254, 388, 265)` | `#7F8B46` | `#607030, #707030, #607020` → `#708040, #809040, #709040` |
| toldo da peixaria | `(1779, 747, 1850, 773)` | `#527A93` | `(452, 177, 470, 182)` | `#508AAB` | `#507090, #407090, #306070` → `#60A0C0, #206090, #809040` |
| copa sombreada | `(38, 173, 64, 192)` | `#314923` | `(62, 119, 72, 135)` | `#3D4D2A` | `#304020, #204020, #203010` → `#304020, #304030, #101000` |

A média sRGB foi calculada sobre todos os pixels de cada recorte. As três cores dominantes são grupos RGB quantizados em passos de 16, sem separar fundo e objeto. São dados das imagens, não uma paleta oficial. Os recortes de jogo e referência foram escolhidos por material. A amostra do pátio pode incluir elementos vizinhos. As proporções da cerca são medidas de composição final, não de perspectiva física do mundo. Um erro bruto RGB entre as duas cenas inteiras misturaria câmera, densidade e posição.

## Marcos de composição

| Marco de contato aproximado na referência (x, y) | Posição relativa no recinto, em % | Leitura no jogo atual |
| --- | --- | --- |
| Entrada do portão (818, 328) | 35, 2 | O eixo de entrada já se aproxima dessa coluna. A cobertura e os pilares ocupam menos da cena. |
| Forja e Brasa (450, 502) | 15, 18 | O pátio existe, mas a cobertura, as colunas e a fornalha ainda leem menores no panorama. |
| Varanda da casa de chá (1061, 531) | 48, 20 | A massa do telhado e a área de pessoas e mesas precisam ganhar presença. |
| Santuário (1348, 428) | 64, 11 | O terraço do jogo lê como uma placa de pedra grande para o tamanho do altar. |
| Balcão da Lumi (1860, 598) | 92, 26 | A barraca fica isolada no gramado. Falta a massa visual de cestos e caixas na base. |
| Centro do poço (1325, 809) | 63, 44 | O jogo tem um anel regular. A referência tem lajes de vários tamanhos misturadas à terra, bancos e pessoas. |
| Peixaria junto ao cercado leste (1824, 907) | 91, 53 | O toldo azul já distingue a banca. A referência acumula tabuleiro, cerâmica e tinas junto ao balcão. |
| Tabuleiro do píer (2013, 659) | 101, 31 | A ligação é legível. Faltam a massa das estacas, cabos, margem habitada e depósito. |
| Horta (2112, 975) | 106, 59 | Os canteiros jogáveis estão dentro da cerca. A referência os coloca na faixa de trabalho junto à margem. |
| Curral (2185, 1164) | 110, 75 | A referência mostra os cercados para além da linha leste principal. A planta atual concentra os dois dentro do recinto. |
| Saída sul (1410, 1425) | 68, 98 | O alinhamento horizontal é próximo. O acabamento da transição para a trilha ainda é mais rígido no jogo. |

As coordenadas são úteis como guia de composição, com tolerância para diferenças de posição das figuras e das sombras. As passagens de margem, portas do save, profundidade do canal e pegadas de colisão precisam ser conferidas no motor antes de deslocar limites.

## Reproduzir as amostras

```powershell
python -X utf8 promp-codex/06-cais-fidelidade-visual/medir_imagens.py caminho-da-referencia.png caminho-da-captura.png
```

Use a captura de 768 × 432 da mesma câmera e faça uma segunda captura na aproximação normal. Compare recortes em escala equivalente antes de medir contraste e silhueta. Primeiro alinhe os marcos no chão. Em seguida compare áreas e contornos com máscaras. Valores medidos devem permanecer separados de posições inferidas por inspeção.
