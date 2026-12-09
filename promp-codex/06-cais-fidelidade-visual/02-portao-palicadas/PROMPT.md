# Prompt 02 · Portão norte e paliçadas

Use a ilustração de referência fornecida pelo criador como alvo de composição e acabamento para o Cais da Lanterna, um RPG Godot 4.7.2/.NET em C#. Antes de editar, leia `design/art/art-bible.md` (§§ 2–4), `docs/elementos/PADRAO.md` e `docs/elementos/APARENCIA-APROVADA.md`. Trabalhe com a planta de 28 × 27 ladrilhos e preserve o carregamento de `previous_layout` e `legacy_layout`. As caixas de referência são `[x0,y0,x1,y1)`, aproximadas, em pixels da imagem de 2688 × 1512. Os valores hexadecimais são amostras pontuais da referência, úteis para comparação e sujeitos à luz da cena. Compare a posição dos pés e a geometria com a planta em jogo antes de converter qualquer medida de tela em dimensão nativa. A distância entre as duas paliçadas corresponde aproximadamente ao dobro da largura nativa da vila nesta imagem.

## Referência de trabalho

| Recorte | Elemento |
| --- | --- |
| `[673,169,960,352)` | Portão, folhas de madeira, cobertura, pilares, pedras ao pé e par de lanternas |
| `[181,219,674,311)` | Paliçada ao norte e encontro no canto esquerdo |
| `[959,221,2003,309)` | Repetição irregular da paliçada e trechos ocultados pela residência |
| `[226,492,353,621)` | Limite visual entre suporte de lanças e a forja |
| `[803,707,970,815)` e `[180,1371,1354,1460)` | Cercas de quintal e paliçada sul à altura dos pés |

Faça um pórtico que se reconheça mesmo sem luz. A cobertura escura tem cumeeira quase horizontal, beirais que sobem nas pontas, estrias marcadas e fileira inferior espessa. Sustente o volume com duas ombreiras de cantaria, juntas horizontais e remendos; destaque o topo de cada fiada e escureça os lados. Separe a soleira e o par de pedras do pé. As folhas verticais de madeira usam travessas e ferrolhos. A referência mostra folhas fechadas, então prepare um quadro fechado para comparação e mantenha uma abertura coerente com a passagem da versão jogável. As lanternas ficam acessíveis nas duas ombreiras, com topo escuro e casca laranja. Amostras medidas no portão: `(823,206) #2c3033` na ardósia, `(826,282) #412611` na madeira, `(733,274) #9e9586` na pedra e `(700,264) #f1a037` no âmbar.

Modele uma família de estacas com madeira de coração, borda clara e face de topo. Dê altura e inclinação discretamente diferentes às peças e preserve vãos regulares. Separe dois trilhos escuros atrás das pontas, suportes mais grossos nos cantos e um cravo por travessa. Cercas internas e paliçada externa compartilham o material, com alturas distintas. Para a cerca lateral vista em profundidade, crie uma sequência com escala e sobreposição coerentes com a perspectiva, ancorando cada segmento no solo.

## Implementação

1. Leia `src/Elements/Vilarejo/PortaoArt.cs`, `CercaArt.cs`, `PosteLanternaArt.cs` e `TelhadoMurimArt.cs`. Compare o pé dos pilares e a largura da abertura com `gate` em `assets/data/plains/plains_vilarejo.json` antes de redimensionar.
2. Entregue o portão em camadas independentes: sombra/soleira, pilares e molduras, folhas abertas e fechadas, cobertura e lanternas. Entregue segmentos horizontal, lateral, de canto, terminais e cerca interna mais baixa. Use PNG RGBA quando o desenho manual em código limitar o detalhe; enumere pivôs e deixe a luminância da máscara das lanternas separada.
3. Ligue as peças à montagem em `src/Plains/PlainsGame.Village.Layout.cs` e ao despacho visual de `src/Plains/Village.cs`. Alinhe o chão à estrada em `src/Plains/PlainsGame.Village.SquarePaths.cs`. Se trocar estados de folhas, associe a colisão ao estado montado e use as luzes existentes.
4. Confira se a personagem atravessa o portão nos dois sentidos com as colisões ativas. Pare o personagem junto do canto e depois atravesse atrás do portão para conferir a ordem de desenho.

## Aceitação

- Centro do vão coincide com o eixo da avenida e aceita o personagem.
- Nos recortes, conte dois pilares, duas lanternas e duas travessas por trecho completo. Ao zoom normal os vãos continuam visíveis sem transformar a cerca numa sequência de traços pretos.
- A cobertura faz a oclusão esperada, a luz fica nas lanternas e a colisão acompanha as bases nas duas margens espelhadas. Os cantos e terminais fecham visualmente sem avançar sobre a rua.

## Encerramento

Entregue os arquivos-fonte editáveis, os recortes ou a arte montada com transparência quando aplicável, e um índice de pivôs, camadas e dimensões nativas. Rode `dotnet build`. Capture a mesma zona antes e depois, com a mesma semente `20261126`, enquadramento e hora diurna. Repita uma captura noturna para revisar luz e legibilidade. Registre o que foi medido, o que foi comparado visualmente e as exceções que exigiram ajuste de posição. Na prévia use **F8** para a composição da vila e o zoom do personagem para inspecionar contornos e oclusão.
