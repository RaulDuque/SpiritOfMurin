# Próximos prompts (prontos para mandar)

*Escrito em 2026-11-30, no fim da T09; atualizado no fim da T08h e da T10. A ordem vem de [README](README.md) → "Ordem das próximas entregas":*
1. ~~**T08h (patos)**~~: feita em 2026-11-30;
2. ~~**T10 (pá, escavação e prospecção)**~~: feita em 2026-11-30;
3. **T11 (primeira caverna com fauna e jazidas grandes)**: a próxima;
4. **T12 (dungeon com tesouro, materiais, técnicas e armadilhas)**.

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

## T11 — Primeira caverna com fauna e jazidas grandes

```text
Tarefa T11 do SpiritOfMurin — Primeira caverna jogável.

Leia GUIA.md, CLAUDE.md, user-docs/tasks/README.md, user-docs/tasks/T11-primeira-caverna.md, o relatório da T10
(user-docs/relatorios/2026-11-30-t10-escavacao.md) e design/gdd/escavacao.md → "Lugares subterrâneos" (o roteiro de como
montar a entrada e voltar pela mesma boca). Use as regras comuns de user-docs/tasks/proximos-prompts.md.

O que a T10 deixou pronto para usar (não refaça):
- src/World/Underground.cs: PlaceDef (id estável, kind caverna/dungeon/tumulo, scene, tile + anchor "encosta", exit,
  exit_distance, leads_to), PlaceState (collected, worked, opened, disarmed, dead, seen, visited; PlaceState.Mark dá uma
  recompensa uma vez) e Underground (Load, ResolveMouths, IsMouth, Enter → cena, Leave → posição e direção na superfície,
  StateOf, Snapshot/Restore, LargeVein(catalog, kind, roll) para as jazidas grandes já cadastradas em
  assets/data/elements/minerios/*/minerio_*_grande.json, habitat "caverna").
- assets/data/lugares/lugares.json: a lista de lugares (vazia) — cadastre aqui a caverna.
- No jogo: PlainsGame.Below (Underground carregado e restaurado em PlaceDigs, src/Plains/PlainsGame.Dig.cs), gravado em
  SaveData.Places e SaveData.InsidePlace; Gen.DigProtected = Below.IsMouth já impede a pá e as pistas na boca.
- A picareta e o trabalho em rocha: WorldElement + ResourceRules (src/Elements/), o mesmo usado pelos veios que a pá expõe
  (DigSite.cs, DigRules.cs); o desenho comum das jazidas em src/Elements/Minerios/JazidaArt.cs.
- A troca de cena da campanha: src/Campaign/CampaignRoot.cs (prólogo → Planície).

Implemente a primeira caverna: a boca numa encosta de pedra da Planície (cadastrada em lugares.json com anchor "encosta";
respeite os lagos, o riacho, o bosque e a encosta dos lobos — faça os lagos evitarem a boca como PlainsGenerator.Lakes.cs →
LakeFits evita o resto, e carimbe a boca com AddStamp), o desenho da boca como elemento no padrão, a troca para o lugar
escuro (eco, gotejar, a luz do personagem), as jazidas GRANDES (Underground.LargeVein, habitat caverna) mineradas com a
picareta com o trabalho em PlaceState.Worked, uma fauna própria da caverna (pergunte qual espécie, com ficha e prancha, no
padrão da T08), a passagem fechada (leads_to) com a pista que leva à dungeon da T12, e a saída pela mesma boca
(Underground.Leave). O veio esgotado e o bicho morto continuam assim ao voltar. A mesma caverna aparece no Mapa de testes.

Decisões a perguntar: a espécie da caverna, a luz (tocha? Ki?), o que fecha a passagem, e onde se desperta ao continuar uma
jornada gravada lá dentro (na boca, recomendado, ou dentro).
```

---

## T12 — Dungeon de tesouro

```text
Tarefa T12 do SpiritOfMurin — Primeira dungeon de tesouro.

Leia GUIA.md, CLAUDE.md, user-docs/tasks/README.md, user-docs/tasks/T12-primeira-dungeon.md e os relatórios da T10 e da T11. Use as regras comuns de user-docs/tasks/proximos-prompts.md.

Implemente a dungeon atrás da passagem da T11: salas com armadilhas que se leem antes (o mesmo vocabulário de aviso da T07: faixa, "!", tempo de leitura), escolha entre ir mais fundo ou voltar, um atalho de retorno que fica aberto, baús com materiais (inclui as jazidas grandes de habitat dungeon), moedas e um fragmento de técnica que se descobre experimentando (Livro de Técnicas, sem spoiler nos relatórios). Baús abertos, armadilhas desarmadas e o atalho persistem na jornada.

Decisões a perguntar: que técnica o fragmento revela, quanto vale o tesouro (economia), se as armadilhas tiram Vida ou só empurram.
```

---

## Dúvidas antigas registradas para o criador

- **Falcão, "mostrar isso em mapas de deploy":** quer o **território do falcão** marcado no mapa (M) e no minimapa (um
  círculo ou um ícone de asas quando você já viu o falcão), ou outra coisa? Fica parado até você responder.
- **A "segunda coisa" nunca descrita:** num pedido antigo você escreveu "2 coisa" e descreveu só a primeira (testar só a
  lista de pendentes). Qual era a segunda?
