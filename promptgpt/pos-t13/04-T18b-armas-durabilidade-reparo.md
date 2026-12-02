# T18b — Armas, desgaste e conserto

Execute somente esta entrega. Leia primeiro a [ficha do projeto](../../user-docs/tasks/T18b-armas-durabilidade-reparo.md) e as decisões registradas desde a T13. Se a main já tiver parte do pedido, implemente apenas o que falta. Antes de publicar, incorpore com segurança os commits que o criador tiver enviado.

## Percurso que quero jogar

Quero colocar duas picaretas do mesmo material na bolsa, reparar a mais gasta e sair com a outra no atalho. Dê identidade persistente a cada unidade; trocar de área, desequipar, dormir ou continuar conserva a peça selecionada. Uma recusa por falta de ingrediente conserva o material e o desgaste. Use um contato válido como unidade de desgaste e trate explicitamente aparo, armadura e golpes que alcançam vários alvos.

Para as duas famílias aprovadas, descreva a diferença de distância e ritmo que o jogador percebe no primeiro duelo. Faça lâmina ou ponta desenhada e alcance de contato concordarem nas oito direções. Registre a descoberta da técnica no Livro e separe o gesto secreto no relatório de solução. Ao migrar o save, preserve também o estado de ruptura e da masmorra.

## Pedido de implementação

Quero armas que mudam o jeito de lutar (alcance, ritmo, técnica) e quero saber quanto cada peça aguenta: duas picaretas
iguais podem estar em estados diferentes. Quero aviso antes de quebrar e um jeito de consertar sem precisar da vila.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T18-equipamento-visual.md, user-docs/tasks/T18b-armas-durabilidade-reparo.md,
assets/data/equipamento/LEIA-ME.md e design/gdd/inventory-sheet-hud.md. Use uma worktree separada e preserve as minhas
edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a compilação final
(dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- Unidades para ferramentas, armas, roupas e capacetes, cada uma com o seu desgaste; materiais e comida continuam em
  pilhas.
- Desgaste só no uso que conta (golpe com trabalho de verdade, golpe que acerta, golpe recebido que a roupa segurou),
  conforme a tabela da ficha. Golpe no ar, ferramenta errada e toco esgotado não gastam.
- "Durabilidade atual/máximo" na bolsa, barrinha no ícone, aviso a 25% e a 10%, e o que acontece no zero.
- Conserto sem vila, do jeito que eu decidir, mostrando antes o que gasta e quanto volta.
- Duas famílias novas de arma, com prancha HTML antes do código, arte nas 8 direções e uma técnica que se descobre com o
  uso.
- Migração: jornada antiga com cada peça cheia, a mesma peça na mão, as mesmas roupas e os atalhos funcionando (formato
  do save sobe de 2 para 3).
- Todos os números em dados (durability em cada peça, regras em assets/data/equipamento/_regras.json).

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) No zero: A) some e devolve material; B) fica "Quebrada" até consertar; C) funciona pior.
2) Conserto sem vila: A) na fogueira com o material da peça; B) Pedra de Amolar pela bolsa; C) só no ferreiro (T15).
3) Cada conserto baixa o máximo? A) não; B) sim, um pouco; C) só o de campo.
4) A túnica verde e a espada do prólogo se desgastam?
5) Atalho com duas unidades iguais: A) a da mão, senão a mais gasta; B) a menos gasta; C) uma fixa.
6) Quais famílias de arma entram primeiro (haste, bastão, adagas, pesada)?

4. Fechamento
Atualize design/gdd/inventory-sheet-hud.md (ou um GDD novo de durabilidade), assets/data/equipamento/LEIA-ME.md, o
índice dos elementos e as pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto →
arquivo → campo". Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e
compilado. Testes aguardam solicitação do criador." (só se a compilação passou).

A regra de tempo desta rodada inclui o Painel, protocolos, capturas e vídeos: deixe-os para quando eu pedir. Compile uma vez no fechamento, repetindo somente para corrigir falha de compilação. Diferencie no relatório comportamento implementado, decisão pendente e observação real em jogo. Inclua um roteiro curto para eu experimentar depois.
