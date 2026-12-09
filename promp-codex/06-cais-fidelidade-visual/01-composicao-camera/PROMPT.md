# Prompt 01 — Composição, proporção e câmera

## Copie e cole com a referência e a captura

Você é responsável pelo layout do Cais da Lanterna no SpiritOfMurin, Godot .NET em C#. Use o PNG do criador de 2688 × 1512 e a captura F8 do commit 2ec2509, semente 20261126. Queremos que a próxima captura jogável se aproxime da composição, da escala e da densidade da imagem. O exterior continua na Planície e as portas mantêm o retorno ao mesmo ponto.

### Início

1. Leia `design/gdd/vilarejo.md`, `design/art/art-bible.md` e `docs/elementos/APARENCIA-APROVADA.md`. Leia [MEDICAO.md](../MEDICAO.md) para obter caixas, cores e marcos. Use `layout`, `previous_layout` e `legacy_layout` em `assets/data/plains/plains_vilarejo.json` para entender o impacto em jornadas antigas.
2. Marque no PNG os quatro cantos da cerca pela linha do piso, as duas saídas, os pés do poço e do portão, as portas frontais das casas, os extremos do píer e o centro do rio em pelo menos oito linhas. A cerca desenhada tem proporção aproximada de 1,58. A projeção atual mede 1,04. F8 deve enquadrar o layout; o zoom uniforme sozinho conserva a proporção.
3. Faça um croqui do layout usando coordenadas do mundo. Represente fachadas e beirais como caixas distintas e marque as portas pelos pés. Na referência, o pátio da forja ocupa o noroeste, a casa de chá fica a leste da via de entrada, a praça do poço é deslocada para leste, a rua principal atravessa para o píer, três casas fecham o sul e a faixa de trabalho da margem recebe armazém, horta e cercados.

### Meio

4. Monte uma cena temporária com blocos sem textura e ajuste a proporção do recinto e o espaço da margem. Como primeiro teste, use uma área de apresentação próxima de 1,55:1 para o recinto. Meça se sobram margem norte, vegetação a oeste e um trecho do rio à direita. Para o gameplay, simule os mesmos trechos em passos de 32 px antes de decidir se a planta muda.
5. Defina separadamente o que muda na planta, na arte e na câmera. Se o enquadramento exigir um eixo horizontal maior, use uma variante de layout com âncoras e migração explícitas. Se o mundo trouxer alturas que só precisam aparecer no desenho, reserve a projeção ortográfica para os assets. Preserve uma escala uniforme na câmera do jogador e nas animações.
6. Coloque o layout em `PlainsGame.Village.Layout.cs`, o traçado em `PlainsGame.Village.SquarePaths.cs`, o posicionamento em `PlainsGenerator.Village.cs` e o enquadramento em `tools/godot/previa-cais.gd`. Valide escala sem relocalizar uma vila gravada ou estreitar o píer. Mantenha margem para os beirais, rio, barco e cerca sul no F8.

### Fim

7. Entregue a captura F8 sem HUD e duas aproximações, praça e margem, todas alinhadas pelos mesmos marcos. Compare os pontos do portão, poço, píer, entrada sul e barracas em porcentagem da cerca. Meta preliminar: erro absoluto de no máximo quatro pontos percentuais por eixo nos marcos que a variante se propõe a ajustar e razão visual da cerca dentro de 10% do valor de referência. Registre a diferença por marco e o motivo das exceções.
8. Mostre portão e saída sul livres, píer contínuo, retorno da casa à porta e comportamento de uma jornada antiga. Documente a largura da circulação e a base do protagonista na nova escala. Entregue um roteiro de comparação no jogo e indique os arquivos e dados que precisam de aprovação para virar o padrão.
