# T20 — Proficiências de ofício

Execute somente esta entrega. Leia primeiro a [ficha do projeto](../../user-docs/tasks/T20-proficiencias-longas.md) e as decisões registradas desde a T13. Se a main já tiver parte do pedido, implemente apenas o que falta. Antes de publicar, incorpore com segurança os commits que o criador tiver enviado.

## Percurso que quero jogar

Quero minerar um veio pela metade, ir embora e terminá-lo depois: a parte que já me deu prática não pode contar de novo. Use o trabalho efetivo, limitado ao restante do alvo. Uma picareta melhor encurta o trabalho e preserva o total que posso aprender com aquele veio. Fabrique em lote somente conforme as regras já existentes; conte as peças concluídas e dê o bônus de descoberta uma vez por identidade definida nos dados.

Na ficha, faça uma linha por ofício com nível, barra, próximo benefício e motivo do último ganho. Entregue no relatório exemplos calculados de árvores, veios e receitas para chegar ao primeiro marco e ao Mestre. Durante a trava da T13 a prática continua e somente a XP do personagem segue as regras de reserva. Preserve os bônus atuais de quem já é Mestre e o acesso a materiais espirituais.

## Pedido de implementação

Quero abrir a ficha e ver, em cada ofício, o nível, a barra de prática atual/necessário, o nome do grau e o que o
próximo marco dá. Quero que a prática repetida pareça evolução ao longo de horas, que trabalho de verdade e variedade
sejam recompensados e que bater num toco esgotado não dê nada.

1. Base e regra de tempo
Parta da origin/main atualizada (com a T13: confira no README de tasks). Leia GUIA.md, CLAUDE.md,
docs/elementos/PADRAO.md, user-docs/tasks/T20-proficiencias-longas.md, design/gdd/plains-progression.md (§3.1, §3.4 e
§3.7) e o GDD dos reinos da T13. Use uma worktree separada e preserve as minhas edições manuais. Não crie nem execute
testes, não abra o jogo: só a compilação final (dotnet build). Registre o que conferir em
user-docs/tasks/testes-pendentes.md.

2. O que construir
- Níveis de ofício com barra atual/necessário e os graus Bruto, Iniciante, Adepto e Mestre como marcos, curva em dados.
- Fabricação, Lenhador e Minerador ao lado de Esfolar, Erboristeria, Rastreamento e Preparo de Caça. Alquimista fica
  reservado para as poções.
- Prática pelo trabalho feito: o trabalho que cada golpe tirou, bônus ao terminar, bônus por espécie nova; golpe sem
  trabalho dá zero; ferramenta melhor e reforço de Ki não mudam o total por árvore ou veio.
- Benefícios de cada marco em dados (sai o texto fixo de Proficiencies.Benefit).
- Conversão das jornadas antigas preservando os benefícios já ganhos e as chaves de prática.
- A trava do reino (nível 10 até a ruptura) não para os ofícios.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Quantos níveis e onde ficam os graus: A) 1–20, graus em 5, 10 e 15; B) 1–10; C) 1–30.
2) Os ofícios de hoje ficam mais lentos? A) todos; B) o primeiro marco continua rápido; C) só os novos.
3) Conversão: A) grau vira o nível do marco; B) prática multiplicada; C) A e as chaves antigas continuam valendo.
4) Alquimista na ficha antes das poções: A) não aparece; B) apagado; C) com pista.
5) XP do personagem pela prática: A) 1 por prática nova; B) só nos marcos; C) nenhuma.

4. Fechamento
Atualize design/gdd/plains-progression.md §3.4 (curva, ofícios, exemplos de quantas árvores, veios e peças levam a cada
marco), o guia e as pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo →
campo". Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes
aguardam solicitação do criador." (só se a compilação passou).

A regra de tempo desta rodada inclui o Painel, protocolos, capturas e vídeos: deixe-os para quando eu pedir. Compile uma vez no fechamento, repetindo somente para corrigir falha de compilação. Diferencie no relatório comportamento implementado, decisão pendente e observação real em jogo. Inclua um roteiro curto para eu experimentar depois.
