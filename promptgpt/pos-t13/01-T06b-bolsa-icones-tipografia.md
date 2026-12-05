# T06b — Bolsa, ícones e tipografia

Execute somente esta entrega. Leia primeiro a [ficha do projeto](../../user-docs/tasks/T06b-bolsa-icones-tipografia.md) e as decisões registradas desde a T13. Se a main já tiver parte do pedido, implemente apenas o que falta. Antes de publicar, incorpore com segurança os commits que o criador tiver enviado.

## Percurso que quero jogar

Comece pelo caminho que mais exige leitura rápida: levei uma mordida na gruta, abri a bolsa e preciso reconhecer a Raiz Amarga entre a erva de Vida, a carne e os minérios. Use itens reais e quantidades diferentes nas pranchas. Inclua o foco do teclado, o equipado e o número do atalho sobre o desenho: nenhum deles deve cobrir a parte que identifica o item. Mostre a ficha também com o aviso de limite do reino e XP guardada. Quero ver acentos, decimais, contraste e números estreitos no tamanho em que jogo.

Se a opção aprovada criar uma ação de bolso, respeite o remapeamento, conflitos com os oito atalhos, seleção por teclado e o H que já exige a Bolsa Simples. Ao fabricar ou carregar uma bolsa antiga, o novo benefício entra uma única vez. Não confunda o exemplo de tecla da ficha com decisão minha.

## Pedido de implementação

Quero reconhecer cada item pela forma, não só pela cor, e ler bem os números em janela e em tela cheia. Quero também que
fazer a Bolsa Simples dê algo a mais do que a tecla H da erva.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T06-inventario-ficha-hud.md, user-docs/tasks/T06b-bolsa-icones-tipografia.md e, da bíblia de arte, só
as seções 7.3 (tipografia) e 7.4 (ícones) de design/art/art-bible.md. Use uma branch da tarefa na pasta `D:\Progr\SpiritOfMurin` e preserve as minhas
edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a compilação final
(dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- Uma prancha HTML de ícones em user-docs/relatorios/: sílex × pedra bruta, minério × pepita, erva × antídoto, picareta ×
  machado, e os minérios sem ícone; cada par em 1× e ampliado, em cor e em cinza, duas propostas por par. Trabalhe a
  silhueta, não só a cor.
- Uma prancha HTML de fontes de pixel livres (confira licença e acentos antes), com "Poção", "Minério", "Nível 10",
  "Ki 65/100" e "1,1" na janela, na tela cheia, na ficha, no Livro, na bolsa e nos números de combate, ao lado da fonte
  atual.
- Depois da minha escolha: os ícones em src/Game/ItemIcons.cs e a fonte trocada num lugar só, com tamanhos em dados.
- A utilidade nova da Bolsa Simples que eu escolher. Não introduza capacidade, peso nem bloqueio de itens antigos sem
  me perguntar.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) A utilidade da Bolsa Simples: A) bolso de ervas e bolso de comida; B) preparar consumíveis fora da fogueira; C) uma
   fileira "à mão".
2) Capacidade e peso: A) continuam fora; B) capacidade; C) peso.
3) A fonte (pela prancha).
4) Vírgula ou ponto nos números.

4. Fechamento
Atualize design/gdd/inventory-sheet-hud.md, a bíblia de arte §7.3 e §7.4 se eu aprovar, o índice dos elementos e as
pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo → campo". Commits
atômicos e push para a main. Envie o link do commit, o das pranchas, o do relatório e "Implementado e compilado. Testes
aguardam solicitação do criador." (só se a compilação passou).

A regra de tempo desta rodada inclui o Painel, protocolos, capturas e vídeos: deixe-os para quando eu pedir. Compile uma vez no fechamento, repetindo somente para corrigir falha de compilação. Diferencie no relatório comportamento implementado, decisão pendente e observação real em jogo. Inclua um roteiro curto para eu experimentar depois.
