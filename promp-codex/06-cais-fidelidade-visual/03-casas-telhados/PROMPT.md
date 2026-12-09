# Prompt 03 · Casas, telhados e quintais residenciais

Use a ilustração de referência fornecida pelo criador como alvo de composição e acabamento para o Cais da Lanterna, um RPG Godot 4.7.2/.NET em C#. Antes de editar, leia `design/art/art-bible.md` (§§ 2–4), `docs/elementos/PADRAO.md` e `docs/elementos/APARENCIA-APROVADA.md`. Trabalhe com a planta de 28 × 27 ladrilhos e preserve o carregamento de `previous_layout` e `legacy_layout`. As caixas de referência são `[x0,y0,x1,y1)`, aproximadas, em pixels da imagem de 2688 × 1512. Os valores hexadecimais são amostras pontuais da referência, úteis para comparação e sujeitos à luz da cena. Compare a posição dos pés e a geometria com a planta em jogo antes de converter qualquer medida de tela em dimensão nativa. A distância entre as duas paliçadas corresponde aproximadamente ao dobro da largura nativa da vila nesta imagem.

## Referência de trabalho

| Recorte | Elemento |
| --- | --- |
| `[1581,191,1904,449)` | Casa nordeste em ardósia, janelas âmbar, fundação, degraus e barril |
| `[226,748,577,1030)` e `[640,748,965,1023)` | Casas frontais do oeste, varandas, vigas, escalonamento e lanternas |
| `[271,1123,534,1393)`, `[667,1126,930,1376)` e `[969,1120,1253,1354)` | Três fachadas sul vistas de costas, painéis claros sobre tábuas |
| `[1556,1007,1847,1326)` | Casa vista de lado, escada e varanda oeste |

Faça três gramáticas de fachada com peças comuns. Na frente, o centro é o vão da porta; duas janelas gradeadas e lanternas laterais equilibram a fachada, enquanto a escada sai até o caminho. De costas, mostre painéis fechados, barro acima do lambri e rodapé de pedra; deixe a porta na fachada oposta registrada no mapa para a interação. Na casa lateral, desenhe a cumeeira no sentido norte–sul e mostre a varanda de tábuas saindo para oeste. Trabalhe com uma textura de telha côncava repetida por fiada, com alternância perceptível dentro de cada fiada, beiral oclusivo em camada própria e pontas curvas realçadas. Amostras do recorte nordeste: ardósia escura `(1698,238) #1a1b1d`, ardósia luz `(1764,287) #515254`, madeira escura `(1753,337) #211101` e madeira quente `(1787,330) #583112`. Preserve um contraste de valor que separe a madeira dos vãos e do reboco; varie barris, varais e jardineiras nos lotes.

## Implementação

1. Mapeie as sete casas de `layout.houses` em `assets/data/plains/plains_vilarejo.json` pelo índice, orientação `0/1/2` e `house_residents`. Capture os mesmos pontos de contato em todas as vistas. Registre quais casas compartilham o mesmo atlas.
2. Prototipe três pares telhado/fachada com fundação, rodapé, vigas, tábuas e janelas gradeadas recortadas. Use textura de detalhe somente nos planos que ela descreve. Permita versão apagada e acesa das janelas, ardósia cinza-azulada e terracota controlada. Entregue sombra, base transitável, corpo, beiral em sobreposição e emissivos em camadas distintas.
3. Ligue o atlas ou melhore o desenho de `src/Elements/Vilarejo/CasaArt.cs` e `TelhadoMurimArt.cs`. Ajuste montagem, pivô e orientação em `src/Plains/PlainsGame.Village.Layout.cs`. Use `src/Plains/PlainsGame.Village.SquarePaths.cs` para ligar cada soleira sem sobrepor o patamar ao calçamento. Preserve a entrada, saída e o retorno à posição de cada porta em `src/Plains/PlainsGame.VillageMap.cs`.
4. Compare os telhados nas sete posições no F8 e aproxime em jogo para conferir a profundidade, a ordem do beiral e a leitura das janelas ao anoitecer.

## Aceitação

- As três orientações são distinguíveis pela silhueta sem precisar da cor. A composição preserva tanto as duas casas oeste quanto as três casas sul.
- Juntas e degraus seguem a projeção da construção; a colisão vem da base e a personagem passa pela varanda ou escada pela abertura certa.
- As sete portas entram e saem no lado certo. Janelas e lanternas mantêm leitura diurna e noturna, e o identificador de morador não muda.

## Encerramento

Entregue os arquivos-fonte editáveis, os recortes ou a arte montada com transparência quando aplicável, e um índice de pivôs, camadas e dimensões nativas. Rode `dotnet build`. Capture a mesma zona antes e depois, com a mesma semente `20261126`, enquadramento e hora diurna. Repita uma captura noturna para revisar luz e legibilidade. Registre o que foi medido, o que foi comparado visualmente e as exceções que exigiram ajuste de posição. Na prévia use **F8** para a composição da vila e o zoom do personagem para inspecionar contornos e oclusão.
