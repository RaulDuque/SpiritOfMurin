# Prompt 10 — Estradas, calçamento e ligações da praça

Você trabalha no Spirit of Murin, RPG 2D em C# no Godot. Use a referência para acertar a planta e o aspecto das vias da Vila do Cais. A rua contínua de blocos de pedra, os ramais de terra pisada e o tecido de lajes irregulares do poço são materiais com funções separadas.

## Recortes e medidas

Coordenadas `(x0,y0,x1,y1)` estimadas visualmente no PNG **2688 × 1512**, com extremo direito/inferior exclusivo.

- Eixo do portão e cotovelo `(775,320,862,695)`. A rua desce na vertical, vira para a direita perto de `y=620` e tem lances regulares com continuidade de juntas na virada.
- Eixo até o píer `(776,616,1993,701)`. A rua tem cerca de 70 a 80 px aparentes na parte central. O limitador de bordo é estreito e acompanha as casas.
- Percurso em volta da praça `(983,680,1666,1098)`. Duas laterais verticais e uma ligação sul contornam o espaço do poço. A rua de baixo se prolonga à esquerda em frente às residências e acaba em borda levemente irregular.
- Lajes livres da praça e trilha embaixo `(1050,735,1550,1120)`. Lajes arredondadas cinza-quentes, de escalas diferentes, sobre areia terrosa. Elas aproximam bancos, poço e as saídas sem apagar a grama.
- Faixa junto à forja `(359,477,779,582)`. Ramal curto com pedras grandes dispersas na terra, em contraste com o eixo da rua principal.

Amostras médias no pavimento da referência `#7A7467` em `(884,642,918,665)` e `#766F61` em `(1229,1042,1262,1060)`. Meça as juntas na imagem com a sobreposição de um eixo e calibre a largura em unidades do jogo pelo portão, pelo personagem e pelo píer.

## Execução

1. Marque centro do portão, topo do píer, centro do poço, quatro lados da praça, portas e vãos das cercas no PNG e em captura atual do jogo. Prepare mapa à escala do Cais e tabela rua → conexão → unidade de jogo. As posições visuais de referência podem mudar de escala conforme o corpo do protagonista.
2. Conserve as três plantas e verifique as dimensões oficiais em `assets/data/plains/plains_vilarejo.json`. A planta nova usa `layout.square`, e os arquivos `src/Plains/PlainsGame.Village.SquarePaths.cs` e `src/Plains/PlainsGame.Village.Paths.cs` conduzem os trajetos. Trabalhe na planta nova como primeira variante.
3. Crie uma máscara contínua de pavimento com coordenadas compartilhadas de fiadas para evitar cortes no cotovelo e nas interseções. As bordas externas devem terminar na relva ou na pedra irregular, com discretos recortes. Aplique variação de cinco tons próximos e contraste de junta menor que o dos contornos de paredes. Em caso de kit raster, exporte segmento, esquina, união em T e término usando a mesma fase de fiadas.
4. Faça os ramais com manchas de terra que se alargam perto da roda do poço, do umbral e da bancada. A arte do calçamento principal e do anel entra em `src/Elements/Vilarejo/CalcamentoCaisArt.cs`. Consulte também `src/Elements/Vilarejo/CaminhoArt.cs`, `src/Elements/Vilarejo/PedrasDaPracaArt.cs` e `src/Plains/Village.cs` para preservar as divisões entre piso, lajes, ornamentos e peões.
5. Entregue uma prancha com máscaras e as terminações do kit, capturas antes/depois e uma lista de alterações de dados. Reutilize a trilha aprovada conforme `docs/elementos/APARENCIA-APROVADA.md` nos trechos fora do recorte.

## Aceitação

As junções devem ler como partes da mesma rua em perspectiva, sem rachadura na virada ou dupla borda atravessando a via. O portão desemboca no centro da rua, as portas apontam para ramais livres, o poço tem passagem pelos quatro lados e a conexão ao píer aparece no chão. Rode uma inspeção das colisões no anel, nos vãos e nos fins das vias e compare a vista geral à referência antes de fechar.
