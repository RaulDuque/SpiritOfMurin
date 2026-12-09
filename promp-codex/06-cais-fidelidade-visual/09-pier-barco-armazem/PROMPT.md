# Prompt 09 — Píer, barco e armazém de margem

Você trabalha no Spirit of Murin, RPG 2D em C# no Godot. Construa um kit de margem inspirado na referência do Cais. O resultado deve formar um pequeno conjunto de pesca com conexão visual e física entre rua, tablado, armazém, barco e água.

## Recortes e dimensões aparentes

Coordenadas `(x0,y0,x1,y1)` estimadas visualmente no PNG **2688 × 1512**. O extremo direito/inferior é exclusivo.

| Região | Caixa aproximada | Leitura e volumes |
| --- | --- | --- |
| Píer | `(1984,601,2645,742)` | Tablado horizontal com pranchas verticais no quadro, variação de madeira, borda frontal mais escura e estacas chegando à água. |
| Armazém | `(2078,319,2326,550)` | Cobertura de duas águas em madeira, empena frontal, porta aberta escura, umbral, janelas laterais e sacos sob a cobertura. |
| Carga de margem | `(2023,435,2354,598)` | Sacos empilhados, caixas angulares, barris curtos e passagem livre atrás da estaca inicial. |
| Barco e amarração | `(2340,733,2580,922)` | Casco oval afilado em diagonal, bordo grosso, bancos transversais, interior escuro. Corda e nós visíveis no chão. |
| Extremidade do pescador | `(2516,540,2688,737)` | Cais aberto para lançar a linha, personagem alinhado com os pés no tablado e vara projetada para o lado molhado. |

A caixa de amostragem `(2372,652,2401,669)` tem média `#815C35` na referência e funciona como âncora para a madeira iluminada. A água e o solo devem continuar discerníveis sob o tablado.

## Execução

1. Reúna capturas pares da entrada, da margem e do pescador, uma em F8 e outra no zoom do personagem. Meça o comprimento e a espessura úteis do tablado no jogo. Monte primeiro uma sobreposição de formas com a base das estacas sobre o piso certo.
2. Faça um kit em camadas. Separe entrada, módulos do meio, fim, estaca, reforço, corda e sombras. Varie ritmicamente largura, emenda, grão e nó das tábuas. Use uma sombra separada na água e uma linha de reflexo descontínua junto aos apoios. Quebre a repetição por variante determinística.
3. Modele o barco com proa e popa afiladas e perspectiva consistente. Separe casco, interior, bancos e sombra. O armazém deve ter porta profunda e carga arrumada em dois grupos. Use a sombra e os pontos de contato para indicar onde a carga encosta na areia.
4. Se a arquitetura procedural atingir o limite de detalhes, produza PNG com transparência em câmera ortográfica 3/4, com origem no chão. Blender pode servir para render de casco, armazém e estacas reutilizáveis. Use as correções de oclusão como desenho manual. Entregue uma prancha com escala, pontos de base, eixo de água e máscaras de colisão.
5. Conecte ao desenho em `src/Elements/Vilarejo/CaisArt.cs`, `src/Elements/Vilarejo/BarcoArt.cs` e aos apoios de `src/Elements/Vilarejo/DetalhesCaisArt.cs`. Confira `VillageGround` em `src/Plains/Village.cs`, montagem e espelhamento do píer em `src/Plains/PlainsGame.Village.Layout.cs` e o cálculo de água em `src/Plains/PlainsGame.Water.cs`. Caso proponha um armazém novo, defina o ponto de apoio pelo terreno, uma parede com colisão precisa e depósito em camadas; preserve o acesso ao tablado e os limites do save.

## Aceitação

Na vista geral, píer e barco devem formar uma silhueta distinta. Ao andar da rua ao fim do tablado, o personagem permanece sobre as pranchas e ganha profundidade por oclusão onde houver peças altas. A linha do pescador termina do lado de água válido e o armazém tem espaço livre em frente à porta. Entregue comparação de perto em variantes de margem leste e oeste que estiverem disponíveis no projeto, ficha de dimensões e registros dos testes executados.
