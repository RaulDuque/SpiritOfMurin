# Lista de pedidos do usuário

*Atualizada pelo Producer em 2026-12-10. `[x]` = feito e na versão principal (main). `[ ]` = ainda não terminado.*

## Desempenho (travadas)
- [x] P1: chão desenhado uma vez só (bake), sem chão preto.
- [x] P2: árvores, pedras e sombras sem redesenhar a cada quadro.
- [x] P3: trecho novo do mapa carrega aos poucos (fim da travada de 818 ms perto do rio), física mais leve.
- [x] Você confirmar no jogo, com o F3, que não trava mais ao andar até o rio. (confirmado pelo criador)

## Mapa e natureza
- [x] Planície verdejante no início, com menos árvores amontoadas.
- [x] Tirar as árvores de neve e os pinheiros de Natal.
- [x] Trocar pedras e árvores que não combinavam com o jogo.
- [x] Emendas e "escadinha" no chão (faixas de verde diferente) corrigidas no código (P3).
- [x] Nenhuma árvore na faixa de areia do rio (P4). Feito pelo Lead Dev, aprovado pelo dev - senior e pelo criador, e publicado na main.
- [ ] Chão e rio com acabamento mais fino (Pacote B). Na fila.

## Personagens
- [x] Versão gerada com IA: só como referência de estilo, em `exemple-visual/personagens-ia/`. Não serve para o jogo porque não muda com roupa, arma ou evolução.
- [x] Protagonista e NPCs desenhados em código, em camadas (mudam com roupa, arma e evolução), com F4 para trocar entre Atual e Código. Na main (pacote C2), falta só o seu teste à mão.
- [x] Manter as árvores e pedras feitas em código (não descartar). Recuperadas; Shift+F4 troca o estilo da natureza.
- [ ] Prancha (imagem) da natureza no estilo Código. Não feita.
- [ ] Cor da roupa vinda do item (wear.color) e evolução E3/E4 visível no jogo. Próximo acabamento.
- [x] Criar agentes para dividir a arte do personagem: Equipment Artist (roupas), Weapons Artist (armas) e Powers Artist (poderes).

## Biomas
- [x] Planejamento de Serra das Nuvens, Pântano, Costa e Subterrâneo (`docs/design/murim/mundo/01-biomas-e-exploracao.md`). Só no papel.
- [ ] Escolher nome e ordem do segundo bioma (decisão sua).
- [ ] Deserto ou bioma árido (ainda não existe nem no papel).
- [ ] Prompts para construir os biomas.

## Regras e organização
- [x] Regra: ninguém abre o jogo nem roda testes sem sua permissão naquele momento.
- [x] Análise do vídeo da travada.
- [x] Lista do que foi feito e onde fica a documentação.
- [ ] Decidir o modo de trabalho (equipe enxuta, trabalho em paralelo, ou outro).
- [ ] Salvar os prompts das tarefas em `user-docs/tasks/`.
- [ ] Responder às 13 decisões do documento 2D.
- [ ] Abrir o Godot uma vez para gerar os arquivos .import das imagens novas (só com sua permissão).
