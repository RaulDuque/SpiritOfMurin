# T12b — Segunda masmorra

Execute somente esta entrega. Leia primeiro a [ficha do projeto](../../user-docs/tasks/T12b-segunda-masmorra.md) e as decisões registradas desde a T13. Se a main já tiver parte do pedido, implemente apenas o que falta. Antes de publicar, incorpore com segurança os commits que o criador tiver enviado.

## Percurso que quero jogar

Quero que a segunda masmorra seja reconhecível pela forma de entrar e pelo perigo da primeira sala. Proponha ao criador o sinal do cenário que permite deduzir a entrada. Se a solução depender do Disparo pleno, considere a T13 e os custos reais antes e depois da ruptura. Uma jornada que descobriu a entrada cedo deve poder voltar depois.

Defina IDs próprios para lugar, selo, salas, armadilha, guardião, atalho e prêmio. Ao desmaiar continuo na esteira; ao sair voluntariamente volto à entrada correta. Preserve o saldo, o fragmento, os baús e o atalho da primeira masmorra. A prancha comum deve permitir distinguir aviso, contato e recuperação sem revelar o enigma; deixe somente as instruções de solução no documento separado.

## Pedido de implementação

Quero uma segunda masmorra com uma entrada que não se parece com a laje da Gruta do Eco: um desenho novo, com um enigma,
que responde a cada tentativa e abre para sempre quando acerto. Lá dentro quero reconhecer as regras da primeira
masmorra e achar pelo menos uma armadilha nova, um guardião novo e um prêmio novo.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T12-primeira-dungeon.md, user-docs/tasks/T12b-segunda-masmorra.md, design/gdd/masmorras.md e
design/gdd/cavernas.md. Não leia arquivos *-SOLUCAO.md nem seções de spoiler. Use uma branch da tarefa na pasta `D:\Progr\SpiritOfMurin` e preserve as
minhas edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a compilação final
(dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- A entrada nova, com um enigma na própria entrada e resposta na pedra a cada tentativa; aberta, fica gravada.
- O lugar novo em assets/data/lugares/lugares.json, com id estável.
- Uma planta com salas e piso próprios, reaproveitando o gerador da T12.
- Uma armadilha nova com aviso, ativo e pausa, e a área no Modo de Assistência.
- Um guardião diferente da Estátua da Mestra, com aviso, ativo e abertura.
- Tesouro uma vez só e um fragmento que não repita o Salto Leve; atalho que abre por dentro; memória completa.
- Prancha HTML com a entrada, a armadilha e o guardião antes do código.
- Números e textos em dados (assets/data/masmorra/). A solução do enigma vai só num *-SOLUCAO.md separado, nunca no
  relatório comum, no GDD comum nem nos textos do jogo.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) A forma de entrar: A) a laje que só abre pelo lado certo; B) o sulco aberto com o Disparo de Ki (diga se pede a versão
   plena, que volta na ruptura da T13); C) a porta do relógio de sombra.
2) Onde fica: A) atrás do selo de uma caverna gerada; B) numa ruína na superfície; C) depois da Masmorra do Eco.
3) O guardião: A) bronze com escudo; B) criatura grande de caverna; C) dois que se revezam.
4) A armadilha nova: A) piso que desaba; B) jatos de vapor; C) correnteza num canal.
5) O fragmento: A) técnica de espada; B) um uso novo do Ki; C) pista do segundo reino.

4. Fechamento
Atualize design/gdd/masmorras.md (sem solução), o índice dos elementos e as pendências. Relatório sem spoiler em
user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo → campo"; a solução num *-SOLUCAO.md à parte.
Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes aguardam
solicitação do criador." (só se a compilação passou).

A regra de tempo desta rodada inclui o Painel, protocolos, capturas e vídeos: deixe-os para quando eu pedir. Compile uma vez no fechamento, repetindo somente para corrigir falha de compilação. Diferencie no relatório comportamento implementado, decisão pendente e observação real em jogo. Inclua um roteiro curto para eu experimentar depois.
