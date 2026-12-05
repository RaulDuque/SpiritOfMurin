# T18b — Armas, desgaste e conserto

Execute somente esta entrega. Leia primeiro a [ficha do projeto](../../user-docs/tasks/T18b-armas-durabilidade-reparo.md) e as decisões registradas desde a T13. Se a main já tiver parte do pedido, implemente apenas o que falta. Antes de publicar, incorpore com segurança os commits que o criador tiver enviado.

## Percurso que quero jogar

Quero colocar duas picaretas do mesmo material na bolsa, reparar a mais gasta e sair com a outra no atalho. Dê identidade persistente a cada unidade; trocar de área, desequipar, dormir ou continuar conserva a peça selecionada. Uma recusa por falta de ingrediente conserva o material e o desgaste. Use um contato válido como unidade de desgaste e trate explicitamente aparo, armadura e golpes que alcançam vários alvos.

Para as duas famílias aprovadas, descreva a diferença de distância e ritmo que o jogador percebe no primeiro duelo. Faça lâmina ou ponta desenhada e alcance de contato concordarem nas oito direções. Registre a descoberta da técnica no Livro e separe o gesto secreto no relatório de solução. Ao migrar o save, preserve também o estado de ruptura e da masmorra.

## Integração com a T19 e os ofícios

Parta da main com `80bbc69` ou posterior e leia o [relatório do acampamento](../../user-docs/relatorios/2026-12-02-t19-acampamento.md). Inclua no desgaste o gorro e o colete de pele, com os desenhos A aprovados e os espaços cabeça e corpo. Ao continuar uma jornada antiga com o colete vestido e outro igual na bolsa, a migração deve conservar a quantidade e identificar qual exemplar está em uso. Repita o carregamento sem gerar unidades extras. A Agulha de Osso já é consumida na costura; preserve esse custo único.

Se eu escolher o reparo na fogueira, integre-o à lista que a interação já abre. Mostre a unidade selecionada, ingredientes, durabilidade antes/depois e eventual alteração do máximo. Confira o estado da fogueira no momento de confirmar e explicite se é preciso chama. Considere o combustível de 24 horas, o reacendimento com lenha e a chuva em local sem abrigo. Recolher continua devolvendo quatro pedras. Uma recusa mantém tanto a peça quanto os materiais. Preserve os preparos de cozinha e a espantada dos morcegos pela fumaça.

Apresente os benefícios de Fabricação nos marcos 10, 25 e 40 usando uma peça concreta e os números antes/depois. Mostre como ficaria um reparo da mesma picareta em cada grau e pergunte qual regra quero aprovar. Defina se consertar concede prática e como evitar ganhar repetidamente ao tentar reparar uma peça cheia. Traga à decisão os bônus provisórios de Lenhador e Minerador (+5% de chance no Iniciante, +1 material no Adepto, +1 material e +10% no Mestre). Registre separadamente a aprovação ainda pendente da XP e dos ofícios dos preparos da T19; ela não bloqueia a durabilidade.

Mantenha na lista de pendências a conferência da interação E na fogueira, que agora abre a lista de ações. Nesta rodada faça somente a compilação final, sem criar, alterar ou executar testes.

## Pedido de implementação

Quero armas que mudam o jeito de lutar (alcance, ritmo, técnica) e quero saber quanto cada peça aguenta: duas picaretas
iguais podem estar em estados diferentes. Quero aviso antes de quebrar e um jeito de consertar sem precisar da vila.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T18-equipamento-visual.md, user-docs/tasks/T18b-armas-durabilidade-reparo.md,
assets/data/equipamento/LEIA-ME.md e design/gdd/inventory-sheet-hud.md. Use uma branch da tarefa na pasta `D:\Progr\SpiritOfMurin` e preserve as minhas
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
