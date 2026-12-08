# Prompt 17 — Protagonista na cena do Cais

Desenvolva uma variante de visualização do protagonista do Spirit of Murin para avaliar a integração com o Cais da Lanterna. A referência mostra um personagem de túnica marfim, cabelo escuro e silhueta marcial de perfil 3/4. O protagonista aprovado no jogo é a base. Toda variação visual deve ser reversível e passar por avaliação antes de trocar a arte jogável. Leia `design/art/art-bible.md`, especialmente a escala nativa, o pé no chão, a mão na altura da faixa e as silhuetas de repouso, guarda e início de corte.

| Recorte na imagem de 2688 × 1512 | Caixa XYXY aproximada | Foco |
| --- | --- | --- |
| Personagem claro ao norte da praça | (1447, 494, 1511, 600) | Barra dividida, dobra em tom intermediário, cabelo escuro preso e pés em apoio |
| Figura clara à esquerda do poço | (1042, 802, 1102, 900) | Manga, perna à frente e separação entre túnica e caminho |
| Figura de azul ao lado para comparação | (1525, 500, 1584, 586) | Contraste com roupa escura e escala relativa no mapa |

As amostras em (1477, 509), (1470, 550) e (1480, 573) dão `#20221F`, `#EFEACC` e `#CCC79F`. Use-as para comparar valores da imagem. Na variante, use a paleta aprovada da bíblia e preserve a faixa jade, a cabeça, o cabelo, o corte da túnica e a silhueta característica em todos os estados coerentes.

**Início.** Capture o protagonista atual nas quatro direções e em confronto visual com o poço, o portão e dois NPCs, sob luz equivalente à referência. Compare à escala nativa, sem estimar tamanho de sprite diretamente a partir da altura do PNG de referência. Defina margem, pivô no pé, diagonal da lâmina e o espaço negativo entre vestimenta e braços. Faça prova em cinza para visualizar a postura e a legibilidade da arma.

**Meio.** Produza uma primeira variante em quadro de 64 × 64 conforme a bíblia, em camadas de pernas, túnica e braços, cabeça ou acessório e equipamento. Entregue repouso e caminhada nas direções existentes, com âncora constante e ritmo de passada compatível com a velocidade. Faça amostras de guarda, ataque e aproximação da água para confirmar que a variante mantém o mesmo comportamento e as máscaras atuais. Faça apenas alterações de desenho que possam ser isoladas. Preserve a máquina de combate, tempos, dano, alcance, forma de colisão, inventário, equipamentos, interação e coordenadas salvas.

A entrada de desenho está em `src/Player/Player.cs` nos métodos `_Draw` e `DrawFighter`. Confira montagens e âncoras no `src/Player/Player.tscn`; leia `src/Elements/Corpo/CabecaArt.cs` e `src/Elements/Roupas/TunicaVerdeArt.cs` para encaixe da cabeça e da roupa atual. Mantenha a arte aprovada em uso e apresente a variante pela `src/Dev/Vitrine.tscn` ou como opção de prévia sem dados persistidos e sem substituir a arte de cabeça ou túnica. Para combate, os efeitos de água em `DrawSwimWater` e os rastros em `_Draw` continuam por cima das camadas que já coordenam.

**Fim.** Entregue a folha com nomes de quadros, eixos e pivôs de equipamento, além de três recortes comparáveis em jogo. Repita a comparação sem arma, com arma e ao trocar de direção perto do poço. Confirme que as poses de repouso, guarda e início de ataque ainda se distinguem por postura e lâmina, e que nenhuma mudança de frame faz o pé deslizar. A aprovação da variante é por comparação, em combate e fora dele. Documente como voltar à apresentação original.
