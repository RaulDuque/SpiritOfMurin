# Próximos prompts (prontos para mandar)

*Escrito em 2026-11-30, no fim da T09; atualizado no fim da T08h, da T10 e da T11. A ordem vem de [README](README.md) → "Ordem das próximas entregas":*
1. ~~**T08h (patos)**~~: feita em 2026-11-30;
2. ~~**T10 (pá, escavação e prospecção)**~~: feita em 2026-11-30;
3. ~~**T11 (cavernas, Gruta do Eco)**~~: feita em 2026-12-01;
4. **T12 (dungeon com tesouro, materiais, técnicas e armadilhas)**: a próxima.

*A T08j (inimigo humano, elite e chefe) continua presa à T14.*

**Regras comuns a todos** (o CLAUDE.md manda; repetidas aqui para o prompt ficar completo):
- **Ponto de partida e leitura:** comece pelo `origin/main` atualizado e leia GUIA.md, CLAUDE.md, user-docs/tasks/README.md, o
  arquivo da tarefa e docs/elementos/PADRAO.md.
- **Worktree:** trabalhe num worktree separado. Antes de publicar, veja se a main andou e integre, preservando a arte do
  criador. Remova só o seu worktree temporário, depois do push e limpo.
- **Testes:** não crie nem execute testes, não rode o Painel nem protocolos, não abra o jogo, não gere capturas nem
  vídeos. Faça uma única compilação final (`dotnet build`); se falhar, corrija e compile de novo. Registre o que conferir
  em user-docs/tasks/testes-pendentes.md.
- **Decisões:** valores reversíveis vão em dados. Uma decisão que mude combate, economia ou jornada vira pergunta objetiva,
  e as partes independentes continuam.
- **Fechamento:**
  - relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo → campo";
  - commits atômicos e push para a main;
  - na resposta: o link do commit, o do relatório e "Implementado e compilado. Testes aguardam solicitação do criador."
    (só se a compilação passou).

---

## T08h — Patos no lago ✓

*Executada em 2026-11-30 ([relatório](../relatorios/2026-11-30-t08h-patos.md)); o pedido usado está em
`user-docs/relatorios/prompts/27-t08h-patos.md`.*

---

## T10 — Pá, escavação e prospecção ✓

*Executada em 2026-11-30 ([relatório](../relatorios/2026-11-30-t10-escavacao.md), [GDD](../../design/gdd/escavacao.md)); o
pedido usado e as quatro decisões estão em `user-docs/relatorios/prompts/28-t10-pa-escavacao.md`.*

---

## T11 — Cavernas geradas e a Gruta do Eco ✓

*Executada em 2026-12-01 ([relatório](../relatorios/2026-12-01-t11-caverna.md), [GDD](../../design/gdd/cavernas.md)); o
pedido e as respostas estão em `user-docs/relatorios/prompts/29-t11-caverna.md`.*

---

## T12 — Dungeon de tesouro

```text
Tarefa T12 do SpiritOfMurin — Primeira dungeon de tesouro, atrás da passagem funda da Gruta do Eco.

Leia GUIA.md, CLAUDE.md, user-docs/tasks/README.md, user-docs/tasks/T12-primeira-dungeon.md, design/gdd/escavacao.md
("Lugares subterrâneos"), design/gdd/cavernas.md e os relatórios da T10 e da T11 (user-docs/relatorios/2026-12-01-t11-caverna.md).
Use as regras comuns de user-docs/tasks/proximos-prompts.md.

O que a T11 deixou:
- A passagem real: gruta_do_eco/passagem_funda (PlaceDef.PassageId), com leads_to = masmorra_do_eco
  (assets/data/lugares/lugares.json). As cavernas geradas usam caverna@tx,ty/passagem_funda → masmorra@caverna@tx,ty.
- O selo da Gruta do Eco: a laje com a marca de Ki (CaveSeal, desenho em src/Elements/Solo/CavernaArt.cs → Selo "ki").
  Os outros tipos: "desmoronamento" e "grade" (caverna.json → seals, seal_clues).
- A pista que o jogador já leva: "Na passagem funda da Gruta do Eco, uma laje lisa com uma marca que brilha fraco:
  responde ao Ki, mas falta algo para guiá-lo." — no caderno (id selo:gruta_do_eco), no mapa na boca da caverna e em
  PlaceState.Seen["selo"].
- O interior na mesma cena (src/Caves/CaveWorld.cs, PlainsGame.Cave.cs: EnterCave/LeaveCave, ActiveObjects, a memória por
  lugar em PlaceState), a fauna em dados com comportamento comum (CaveBrain/CaveCreature; caverna.json → species), a planta
  gerada (CaveLayout) e Underground.LargeVein (use habitat "dungeon" para as jazidas grandes de dungeon).
- A visão do criador (2026-12-01): as dungeons são geradas como LABIRINTOS cheios de armadilhas, tesouros e sentinelas,
  dentro das cavernas.

Implemente: abrir o selo da Gruta do Eco (a marca de Ki pede algo que guie o Ki — pergunte o quê) e a dungeon labirinto
gerada pela semente atrás dela (masmorra_do_eco, PlaceDef próprio em lugares.json): salas com armadilhas que se leem antes
(o vocabulário de aviso da T07: faixa, "!", tempo de leitura), sentinelas, escolha entre ir mais fundo ou voltar, um atalho
de retorno que fica aberto, baús com materiais (inclui as jazidas grandes de habitat dungeon), moedas e um fragmento de
técnica que se descobre experimentando (Livro de Técnicas, sem spoiler nos relatórios). Baús abertos, armadilhas
desarmadas, sentinelas abatidas e o atalho persistem (PlaceState). Os outros selos (desmoronamento, grade) podem ficar
fechados com a pista, ou ganhar o seu modo de abrir — pergunte.

Decisões a perguntar: o que abre a marca de Ki, que técnica o fragmento revela, quanto vale o tesouro (economia), se as
armadilhas tiram Vida ou só empurram, que sentinelas guardam a dungeon.
```

---

## Dúvidas antigas registradas para o criador

- **Falcão, "mostrar isso em mapas de deploy":** quer o **território do falcão** marcado no mapa (M) e no minimapa (um
  círculo ou um ícone de asas quando você já viu o falcão), ou outra coisa? Fica parado até você responder.
- **A "segunda coisa" nunca descrita:** num pedido antigo você escreveu "2 coisa" e descreveu só a primeira (testar só a
  lista de pendentes). Qual era a segunda?
