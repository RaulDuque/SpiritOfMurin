# T19 — Acampamento, comida e costura

Execute somente esta entrega. Leia primeiro a [ficha do projeto](../../user-docs/tasks/T19-fogueiras-comida-roupas-de-pele.md) e as decisões registradas desde a T13. Se a main já tiver parte do pedido, implemente apenas o que falta. Antes de publicar, incorpore com segurança os commits que o criador tiver enviado.

## Percurso que quero jogar

Quero colher carne e pele numa expedição, escolher um chão seco, montar o acampamento e preparar algo com os recursos que trouxe. A prévia deve explicar por que uma margem alagada, soleira de caverna ou ponto de missão recusa a fogueira. Confirme a posição antes de consumir o kit. Guarde a identidade da fogueira montada e a política escolhida para combustível e chuva quando o bloco descarregar.

Na seleção de receita, mostre o efeito real para meu estado atual. Diferencie restaurar Ki, recuperar Vida e tratar veneno. A Raiz Amarga mantém a ação já publicada; alimento contra veneno não trata automaticamente o sangramento do morcego. Contabilize Fabricação ou Preparo no evento apropriado. Compare o gorro e o colete com o equipamento que realmente está vestido, incluindo o peso no Vigor.

## Integração com os ofícios da T20

Parta da main que contém `c0b569c` ou posterior. Leia o [relatório dos ofícios](../../user-docs/relatorios/2026-12-02-t20-proficiencias.md). Configure cada receita no caminho que já concede a prática. Fabricar o kit da fogueira e costurar o gorro ou colete passam pela Fabricação da T20, incluindo a chave de descoberta da receita. Instalar, recolher, reacender ou vestir não deve conceder novamente a prática de fabricação. Na cozinha, assar carne já concede 3 de prática de Preparo de Caça por peça. Encaminhe cada preparo novo ao ofício correspondente e explique no relatório o resultado de cozinhar uma porção e de cozinhar várias. Um cancelamento ou a falta de ingredientes preserva o saldo e a prática.

Mantenha a curva aprovada de 1 a 50 e a XP de personagem apenas nos marcos 10, 25 e 40. Durante a trava do reino, a XP do marco segue para a reserva pelas regras da T13. Os bônus de achados de Lenhador e Minerador aguardam avaliação do criador; benefícios de grau da Fabricação ficam para a T18b.

O bolso G escolhe comida para repor Vigor. Um preparo exclusivamente para Ki ou veneno continua acessível pela bolsa e pelos atalhos e não deve ser consumido por G quando o jogador só quer comer. A prévia de cada receita deve distinguir quantidade produzida, efeito por porção e prática do ofício, usando os valores efetivos do jogo.

## Pedido de implementação

Quero montar uma fogueira longe da clareira, num chão que aceite fogo, cozinhar ali e achá-la de novo quando voltar.
Quero comidas que fazem coisas diferentes (Vida, Ki, veneno) e ver o efeito antes de comer. E quero costurar roupas com
as peles da caça.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T19-fogueiras-comida-roupas-de-pele.md, design/gdd/plains-progression.md (§3.3.1 e §3.7),
design/gdd/clima-e-agua.md (a fogueira e a chuva) e assets/data/equipamento/LEIA-ME.md. Use uma branch da tarefa na pasta `D:\Progr\SpiritOfMurin` e
preserve as minhas edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a
compilação final (dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- A Fogueira de Pedras: fabricar, pôr no chão com prévia verde ou vermelha e o motivo, gravar na jornada e mostrar no
  mapa e no minimapa.
- E na fogueira abre a lista do que dá para cozinhar, com "tenho X de Y".
- Receitas distintas de fogueira para Vida, Ki e veneno, usando a mesma rotina de comer de hoje, com um campo novo de Ki.
  São comida e preparos, não poções.
- O efeito com os meus números de agora antes de consumir, na bolsa, no atalho e na lista da fogueira.
- Gorro e colete de pele (espaços cabeça e corpo da T18), com prancha HTML antes do código e prévia na Inspeção.
- A esteira continua sendo o único lugar que grava a jornada.
- Números, terrenos válidos, limites e receitas em dados (assets/data/plains/acampamento.json e plains_items.json).

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Combustível: A) não precisa; B) queima por um tempo e reacende com lenha; C) brasa quando estou longe.
2) Chuva: A) não apaga; B) apaga na chuva forte; C) apaga só sem abrigo.
3) Recolher: A) não se recolhe; B) devolve as pedras; C) devolve tudo.
4) Caverna e masmorra: A) não pode; B) só nas cavernas geradas; C) em qualquer lugar.
5) Espaços das roupas de pele: A) só corpo e cabeça; B) mais costas; C) mais mãos e pés.
6) A Agulha de Osso: A) gasta na costura; B) fica na bolsa como ferramenta.

4. Fechamento
Atualize o GDD (design/gdd/plains-progression.md §3.7 ou um GDD novo de acampamento), o índice dos elementos e as
pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo → campo". Commits
atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes aguardam
solicitação do criador." (só se a compilação passou).

A regra de tempo desta rodada inclui o Painel, protocolos, capturas e vídeos: deixe-os para quando eu pedir. Compile uma vez no fechamento, repetindo somente para corrigir falha de compilação. Diferencie no relatório comportamento implementado, decisão pendente e observação real em jogo. Inclua um roteiro curto para eu experimentar depois.
