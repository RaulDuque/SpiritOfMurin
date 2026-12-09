# Prompt 07 · Poço, bancos e praça

Use a ilustração de referência fornecida pelo criador como alvo de composição e acabamento para o Cais da Lanterna, um RPG Godot 4.7.2/.NET em C#. Antes de editar, leia `design/art/art-bible.md` (§§ 2–4), `docs/elementos/PADRAO.md` e `docs/elementos/APARENCIA-APROVADA.md`. Trabalhe com a planta de 28 × 27 ladrilhos e preserve o carregamento de `previous_layout` e `legacy_layout`. As caixas de referência são `[x0,y0,x1,y1)`, aproximadas, em pixels da imagem de 2688 × 1512. Os valores hexadecimais são amostras pontuais da referência, úteis para comparação e sujeitos à luz da cena. Compare a posição dos pés e a geometria com a planta em jogo antes de converter qualquer medida de tela em dimensão nativa. A distância entre as duas paliçadas corresponde aproximadamente ao dobro da largura nativa da vila nesta imagem.

## Referência de trabalho

| Recorte | Elemento |
| --- | --- |
| `[1236,675,1400,850)` | Poço, telhado de madeira, boca circular, balde e vigas |
| `[1067,708,1568,975)` | Praça de lajes orgânicas com quatro bancos e espaço de circulação |
| `[1100,586,1234,724)` | Murais e barril na entrada norte da praça |
| `[929,603,1689,1104)` | Relação entre quarteirão pavimentado, ramais e núcleo de pedra irregular |

A praça tem dois ritmos. Por fora, ruas de blocos regulares formam um quarteirão. Por dentro, lajes irregulares de tamanhos distintos se agrupam perto do poço e deixam terra e grama à vista nos limites. Distribua a pedra em manchas e ligações, com quatro rotas claras entre bancos, poço e quarteirão. Evite o aspecto de círculos concêntricos rígidos. Modele o poço como alvenaria arredondada, boca escura com borda plana, telhado com tábuas oblíquas, travessa, roldana, corda contínua e balde ao lado. Os bancos têm madeira quente, espessura legível e pés apoiados, com ângulos e distâncias discretamente variados. Amostras: madeira do telhado `(1328,710) #895f37`, boca `(1317,799) #060807`, alvenaria `(1302,829) #817f73` e `(1327,818) #959289`, laje `(1401,850) #787a6d`.

## Implementação

1. Leia `src/Elements/Vilarejo/PocoArt.cs`, `CalcamentoCaisArt.cs`, `PedrasDaPracaArt.cs` e `EspacoPublicoArt.cs`. Levante as lajes e bancos das plantas antigas antes de reutilizar a classe no layout novo.
2. Modele poço, balde, bancos e mural em sprites ou camadas de desenho separados. Entregue pelo menos quatro silhuetas/tamanhos de laje e três valores de pedra, com variação visível em dois zooms. Conserve estilos diferentes para pedra irregular e rua regular.
3. Ligue a posição do poço e o desenho do núcleo em `src/Plains/Village.cs`, os quatro ramais em `src/Plains/PlainsGame.Village.SquarePaths.cs`, e a decoração/bancos em `src/Plains/PlainsGame.Village.LargerCais.cs`. Prefira reposicionar bancos pelo seu apoio físico. Preserve a colisão do poço e deixe um corredor que passe a leste e a oeste sem roçar pés de banco. Use o pivô do poço para permitir atravessar visualmente atrás dele.
4. Percorra a volta inteira a pé e passe do lado de cada banco. Compare uma captura F8 com a referência e uma aproximação mostrando a leitura do poço e das lajes. Registre os pontos bloqueados e a posição dos quatro acessos.

## Aceitação

- O poço é o centro visual da praça, com boca, viga e balde claros no zoom normal.
- As quatro conexões ligam de fato ao quarteirão. Completa-se uma volta ao redor do poço sem atravessar o balde, banco ou mural.
- A curva visual é dada pela posição e pelo tamanho das lajes, com intervalos naturais entre elas. Os blocos utilitários da rua continuam distinguíveis.

## Encerramento

Entregue os arquivos-fonte editáveis, os recortes ou a arte montada com transparência quando aplicável, e um índice de pivôs, camadas e dimensões nativas. Rode `dotnet build`. Capture a mesma zona antes e depois, com a mesma semente `20261126`, enquadramento e hora diurna. Repita uma captura noturna para revisar luz e legibilidade. Registre o que foi medido, o que foi comparado visualmente e as exceções que exigiram ajuste de posição. Na prévia use **F8** para a composição da vila e o zoom do personagem para inspecionar contornos e oclusão.
