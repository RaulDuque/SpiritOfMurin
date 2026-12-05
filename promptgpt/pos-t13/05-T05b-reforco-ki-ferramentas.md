# T05b — Reforço de Ki na coleta

Execute somente esta entrega. Leia primeiro a [ficha do projeto](../../user-docs/tasks/T05b-reforco-ki-ferramentas.md) e as decisões registradas desde a T13. Se a main já tiver parte do pedido, implemente apenas o que falta. Antes de publicar, incorpore com segurança os commits que o criador tiver enviado.

## Percurso que quero jogar

Na frente de um pinheiro, mostre o resultado para a ferramenta que tenho agora, incluindo trabalho parcial do tronco. Calcule golpes restantes com arredondamento para cima e use a mesma regra ao aplicar o golpe. Na comparação inclua Ki total, desgaste total e se a peça aguenta terminar. Repita a lógica para os veios expostos pela pá e as jazidas grandes subterrâneas.

Resolva custo, trabalho e desgaste como um único golpe. Defina o comportamento ao faltar Ki antes de gastar a durabilidade; mostre o motivo. Se duas formas visuais do mesmo alvo recebem contato no mesmo golpe, conte o trabalho uma vez. Ao voltar à espada, o contador de cargas segue exatamente a decisão aprovada. O avanço de ofício da T20 usa o trabalho realmente descontado do alvo.

## Integração com a T18b

Parta da main contendo `c476b4a` ou posterior. Leia o [relatório da T18b](../../user-docs/relatorios/2026-12-02-t18b-durabilidade-armas.md) e o [design da durabilidade](../../design/gdd/durabilidade.md). Use a unidade equipada no save de formato 3, o desgaste em `src/Items/Durability.cs` e o fluxo de contato em `src/Plains/PlainsGame.Durability.cs`. O reforço substitui o custo normal pelo custo reforçado daquele golpe. Evite descontar os dois pelo mesmo contato. Preserve o máximo atual após consertos, o desgaste separado de cada unidade e a regra existente do atalho ao quebrar. Uma troca para a ferramenta reserva só pode afetar o próximo golpe.

Antes de fixar os parâmetros, mostre lado a lado um pinheiro inteiro, um veio já rachado e uma ferramenta quase quebrada. Use o saldo de Ki disponível, o trabalho restante e a durabilidade atual da peça. Por exemplo, com gasto proposto de 2 por golpe, uma picareta com 1 restante exige uma decisão explícita: recusar o reforço ou permitir um último golpe que a quebre. Use a mesma política na previsão e no contato. Se o jogador optar pelo golpe normal, ele deve conseguir ver quantos golpes e quanto desgaste faltam por esse caminho.

Mantenha o total de prática condicionado ao trabalho produtivo e os bônus de Lenhador e Minerador aprovados na T18b. Reparar segue a prática própria de Fabricação. Registre a regra especial da túnica verde e os ofícios dos preparos da T19 como decisões pendentes independentes. Bastão e Pesada ficam para a entrega de armas. Os testes existentes do formato antigo e da bolsa continuam na lista de pendências. Nesta rodada não os altere. Faça apenas a compilação final; repita somente se for preciso corrigir falha de compilação.

## Pedido de implementação

Quero aplicar Ki no machado e na picareta para precisar de menos golpes, pagando Ki e um pouco mais de desgaste. Quero
ver antes, com os números do jogo, algo como "normal: 6 golpes · reforçado: 4", quanto Ki custa e quanto a ferramenta
gasta no trabalho inteiro. Golpe no ar, no toco ou com a ferramenta errada não pode custar nada.

1. Base e regra de tempo
Parta da origin/main atualizada (com a T18b pronta: confira no README de tasks). Leia GUIA.md, CLAUDE.md,
docs/elementos/PADRAO.md, user-docs/tasks/T05b-reforco-ki-ferramentas.md, design/gdd/world-resources.md e o relatório
da T18b. Use uma branch da tarefa na pasta `D:\Progr\SpiritOfMurin` e preserve as minhas edições manuais. Não crie nem execute testes, não abra o jogo:
só a compilação final (dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- Trabalho reforçado por golpe produtivo (power × multiplicador), Ki por golpe produtivo e desgaste reforçado, tudo em
  dados (combat_techniques.json → ki_reinforce.tool e tool.durability de cada ferramenta).
- Só golpes que fazem trabalho de verdade gastam Ki e desgaste; os outros dizem por quê e não gastam nada.
- A comparação normal × reforçado calculada dos dados, na bolsa e ao focar o elemento, usando o trabalho que falta.
- Corrigir o Reforço de combate para que golpes de ferramenta nunca gastem as cargas da arma.
- O brilho azul do Reforço na cabeça da ferramenta.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Como ligar: A) o mesmo gesto, pagando por golpe produtivo; B) segurar Shift ao golpear; C) o Reforço de combate vale
   também nas ferramentas.
2) Cargas de combate que sobram ao trocar para o machado: A) ficam para a arma; B) somem; C) viram reforço da ferramenta.
3) Multiplicador e Ki por golpe: 1,5 e 6, ou outros.
4) Desgaste reforçado: A) o dobro; B) igual; C) o dobro só em ferramenta de pedra.
5) O reforço vale para a pá? E para o bambu?

4. Fechamento
Atualize design/gdd/world-resources.md, o GDD da durabilidade e as pendências. Relatório em user-docs/relatorios/ +
índice, com a tabela "quero mudar isto → arquivo → campo" e a tabela de golpes da ficha recalculada com os números
finais. Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes
aguardam solicitação do criador." (só se a compilação passou).

A regra de tempo desta rodada inclui o Painel, protocolos, capturas e vídeos: deixe-os para quando eu pedir. Compile uma vez no fechamento, repetindo somente para corrigir falha de compilação. Diferencie no relatório comportamento implementado, decisão pendente e observação real em jogo. Inclua um roteiro curto para eu experimentar depois.
