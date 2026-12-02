# T18c — Equipamentos de materiais raros

Execute somente esta entrega. Leia primeiro a [ficha do projeto](../../user-docs/tasks/T18c-materiais-raros-propriedades.md) e as decisões registradas desde a T13. Se a main já tiver parte do pedido, implemente apenas o que falta. Antes de publicar, incorpore com segurança os commits que o criador tiver enviado.

## Percurso que quero jogar

Quero decidir se vale levar um machado condutor para uma expedição: ao selecioná-lo na bolsa, consigo ler quanto Ki economizaria no pinheiro à minha frente e quanto perde ou ganha em desgaste. Para cada peça aprovada, dê uma origem jogável dos ingredientes e um motivo para escolhê-la. Use os IDs e a arte publicados para os minérios. Não transforme um material de habitat subterrâneo em coleta de superfície.

Recalcule os valores derivados a partir das peças ativas. Resolva a ordem de bônus, tetos e arredondamentos em um único lugar. Trocar peças que alteram Vida ou Ki máximos não deve fornecer cura repetível. Explique o efeito de uma peça quebrada conforme a decisão da T18b. A ficha deve permitir distinguir bônus do atributo permanente e identificar a peça que o concedeu.

## Pedido de implementação

Quero que cada material raro tenha identidade (por exemplo, o jade conduz o Ki e o ferro resiste) e vire ferramentas,
armas e roupas que conduzem Ki melhor ou dão defesa, Vida ou bônus nos atributos (FOR, VIT, INT, CON, AGI, SOR, KI).
Quero ver a comparação na bolsa, ganhar o bônus ao equipar e perdê-lo ao trocar, inclusive depois de continuar a
jornada.

1. Base e regra de tempo
Parta da origin/main atualizada (com a T18b pronta: confira no README de tasks). Leia GUIA.md, CLAUDE.md,
docs/elementos/PADRAO.md, user-docs/tasks/T18c-materiais-raros-propriedades.md, assets/data/equipamento/LEIA-ME.md,
design/gdd/plains-progression.md §3.2 e os relatórios da T18b e da T05b (se pronta). Use uma worktree separada e preserve
as minhas edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a compilação final
(dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- A tabela de propriedades dos materiais em assets/data/materiais/propriedades.json.
- O campo bonus nas peças, somado ao ler cada atributo e nunca gravado no save (o save guarda só o que está equipado).
- A ficha com "FOR 3 (+1)" e a origem do bônus; a bolsa comparando os bônus e o material.
- O primeiro conjunto de peças que eu escolher, com prancha HTML antes do código, arte própria, ícones e prévia na
  Inspeção.
- Teto de bônus por atributo vindo de peças, em dados.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Onde se fazem as peças antes do ferreiro: A) Fabricação, só o que se lapida à mão; B) uma forja de pedra; C) nada
   antes do ferreiro.
2) Quais atributos uma peça pode dar: A) todos, com teto; B) só KI, CON, AGI e SOR; C) nenhum, só números da peça.
3) O primeiro conjunto: A) Machado de Jade + Lâmina de Obsidiana + Colete Casca-de-Ferro; B) outro; C) depois da prancha.
4) A condução de Ki vale para: A) só o Reforço; B) Reforço e Disparo; C) todas as técnicas com Ki.

4. Fechamento
Atualize design/gdd/plains-progression.md (ou um GDD novo de materiais), assets/data/equipamento/LEIA-ME.md, o índice
dos elementos e as pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo →
campo". Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes
aguardam solicitação do criador." (só se a compilação passou).

A regra de tempo desta rodada inclui o Painel, protocolos, capturas e vídeos: deixe-os para quando eu pedir. Compile uma vez no fechamento, repetindo somente para corrigir falha de compilação. Diferencie no relatório comportamento implementado, decisão pendente e observação real em jogo. Inclua um roteiro curto para eu experimentar depois.
