# Prompt 13 — Curral, galinheiro e fauna doméstica

Você trabalha no Spirit of Murin, RPG 2D em C# no Godot. Aproxime a leitura dos dois cercados da referência, usando poucos animais com silhuetas expressivas, solo de uso diferente em cada recinto e detalhes que expliquem a rotina do lugar.

## Recortes e materiais

Coordenadas `(x0,y0,x1,y1)` aproximadas no PNG **2688 × 1512**, com extremo direito/inferior exclusivo.

- Curral superior `(1983,1034,2359,1246)`, em torno de 370 × 200 px na imagem. Porcos claros e um animal escuro piscam em contraste com a mancha irregular de lama central. O feno alto encosta na área seca a leste. Preserve espaço vazio onde os animais circulam.
- Galinheiro `(1983,1203,2359,1397)`. Galinhas claras e uma marrom no chão amarelado, feno e marcas menores de uso. Aves e porcos diferem em escala, patas e altura de cabeça.
- Divisória, acesso e bebedouro `(1873,1027,2359,1430)`. Linha compartilhada de cerca separa os ambientes, os acessos ficam pelo lado de circulação e o cocho baixo deve parecer ligado ao terreno.

Amostras médias `#6E5334` em `(2155,1100,2175,1124)` e `#6E5834` em `(2220,1180,2240,1197)` para terra e lama no recinto superior, e `#9B7A45` em `(2081,1317,2105,1336)` no chão inferior. Use como guias de luminosidade e peso visual.

## Execução

1. Compare o curral e o galinheiro atuais no F8 e no zoom do personagem. Marque o contorno, os vãos, a distância do cocho até a cerca e a área disponível para cada espécie. Repita a leitura na configuração de save ativo que o projeto já suporta.
2. Desenhe piso e relevo em camadas: grama periférica, solo seco pisado, manchas de barro com bordas suaves, pegadas e palha. Use palha em volumes baixos e um feixe volumoso por recinto. Faça o bebedouro com borda de espessura visível, superfície de água e sombra de base.
3. Para animais, prepare formas principais e variações de frente/perfil/costas que compartilham o ponto de pés. Mantenha escalas relativas. Produza parado, passo, focinho baixo ou bicada e descanso; mantenha os frames alinhados e dê pesos diferentes a cabeça, dorso e patas.
4. Integre solo/cocho em `src/Elements/Vilarejo/CurralChaoArt.cs`, cercas em `src/Elements/Vilarejo/CercaArt.cs` e distribuição em `src/Plains/PlainsGame.Village.Pens.cs` e `assets/data/plains/plains_vilarejo.json`. Use `src/Elements/Fauna/PorcoCurralArt.cs`, `GalinhaCurralArt.cs`, `VacaCurralArt.cs` e `CoelhoCurralArt.cs` como pontos de partida. A referência mostra um subconjunto; conserve as espécies configuradas no jogo e documente quais aparecem na comparação.
5. Entregue atlas ou cenas isoladas, pontos de contato, máscara de área percorrível e recortes de comparação. Reaproveite colisões e estados atuais dos animais e mantenha o fallback aprovado. Novos props devem manter as rotas existentes livres.

## Aceitação

Os dois recintos devem ser diferenciáveis pela superfície, pelo feno e pela fauna. As formas dos animais mantêm pés estáveis durante a animação, interagem visualmente com chão e sombras e ficam dentro de seus limites. O personagem atravessa o acesso sem atingir as peças de decoração e o save carregado conserva cercados e espécies.
