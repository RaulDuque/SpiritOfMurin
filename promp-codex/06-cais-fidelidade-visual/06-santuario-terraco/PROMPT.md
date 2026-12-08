# Prompt 06 · Santuário, plinto e degraus

Use a ilustração de referência fornecida pelo criador como alvo de composição e acabamento para o Cais da Lanterna, um RPG Godot 4.7.2/.NET em C#. Antes de editar, leia `design/art/art-bible.md` (§§ 2–4), `docs/elementos/PADRAO.md` e `docs/elementos/APARENCIA-APROVADA.md`. Trabalhe com a planta de 28 × 27 ladrilhos e preserve o carregamento de `previous_layout` e `legacy_layout`. As caixas de referência são `[x0,y0,x1,y1)`, aproximadas, em pixels da imagem de 2688 × 1512. Os valores hexadecimais são amostras pontuais da referência, úteis para comparação e sujeitos à luz da cena. Compare a posição dos pés e a geometria com a planta em jogo antes de converter qualquer medida de tela em dimensão nativa. A distância entre as duas paliçadas corresponde aproximadamente ao dobro da largura nativa da vila nesta imagem.

## Referência de trabalho

| Recorte | Elemento |
| --- | --- |
| `[1294,305,1404,445)` | Santuário, beirais, porta e pedestal |
| `[1254,422,1448,504)` | Caminho de pedras que liga o monumento à circulação |
| `[1256,261,1578,511)` | Respiro em torno do santuário, vegetação e escala em relação ao NPC |

O volume é pequeno e escuro, com telhado de cantos arrebitados, corpo estreito e porta em madeira escura com acento vermelho interno. Embaixo, mostre três fiadas ou degraus no sentido da câmera e um ramo frontal de lajes. A referência tem um plinto compacto. Compare o terraço amplo da implementação e ajuste a leitura da frente e a área pintada de pedra para aproximar a massa do recorte. Preserve a lógica de elevação e o acesso jogável na planta em uso. Amostras: cobertura `(1355,325) #242621`, corpo `(1364,380) #4a2314`, pedra `(1350,415) #726e63`, vão do degrau `(1368,431) #130b00` e terra próxima `(1319,455) #9a7b42`.

## Implementação

1. Leia `src/Elements/Vilarejo/EspacoPublicoArt.cs` (`Terrace` e `PropKind.Shrine`), `TelhadoMurimArt.cs` e a montagem de `src/Plains/PlainsGame.Village.LargerCais.cs`. Registre as laterais com colisão e o vão da escadaria.
2. Entregue santuário e plinto em peças separadas, visto no mesmo ângulo das casas. Distinga cobertura, porta, pé do plinto, escada e faixa de sombra. Faça o desgaste mudar entre as faces visíveis da pedra. Use uma sombra de contato concentrada no pé e pouca decoração nos degraus.
3. Adeque a arte à montagem existente, deixando o plano de caminhada, a face frontal do muro, os degraus e o volume superior legíveis. Apoie o monumento no chão elevado sem forçar escala global. Se a escada mudar de largura ou posição, atualize a colisão, o caminho e os alinhamentos juntos.
4. Use a ligação em `src/Plains/PlainsGame.Village.SquarePaths.cs` para conectar degraus ao trajeto e confira o conjunto ao lado da casa de chá e da residência nordeste.
5. Faça um teste de entrada pela escada e de contato com os muros pelos dois lados, comparando as oclusões.

## Aceitação

- O santuário se reconhece na vista geral como marco pequeno em relação às casas. A base mostra níveis e contato com o solo.
- Os degraus apontam para o caminho. O personagem sobe pelo vão visível e as bordas bloqueantes coincidem com as faces de pedra.
- Alternar câmera e mudar a hora mantém porta, cobertura e plinto legíveis. Nenhum caminho atravessa o corpo do santuário.

## Encerramento

Entregue os arquivos-fonte editáveis, os recortes ou a arte montada com transparência quando aplicável, e um índice de pivôs, camadas e dimensões nativas. Rode `dotnet build`. Capture a mesma zona antes e depois, com a mesma semente `20261126`, enquadramento e hora diurna. Repita uma captura noturna para revisar luz e legibilidade. Registre o que foi medido, o que foi comparado visualmente e as exceções que exigiram ajuste de posição. Na prévia use **F8** para a composição da vila e o zoom do personagem para inspecionar contornos e oclusão.
