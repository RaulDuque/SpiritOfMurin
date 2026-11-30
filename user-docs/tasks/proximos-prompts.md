# Próximos prompts (prontos para mandar)

*Escrito em 2026-11-30, no fim da T09; atualizado no fim da T08h. A ordem vem de [README](README.md) → "Ordem das próximas entregas":*
1. ~~**T08h (patos)**~~: feita em 2026-11-30;
2. **T10 (pá, escavação e prospecção)**: a próxima;
3. **T11 (primeira caverna com fauna e jazidas grandes)**;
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

## T10 — Pá, escavação e prospecção

```text
Tarefa T10 do SpiritOfMurin — Pá, escavação e prospecção (as regras comuns de cavernas e dungeons).

Leia GUIA.md, CLAUDE.md, user-docs/tasks/README.md e user-docs/tasks/T10-escavacao-cavernas-dungeons.md. Leia também docs/elementos/PADRAO.md, design/gdd/clima-e-agua.md (lagos e profundidade: a pá não cava na água) e o relatório dos minérios (user-docs/relatorios/2026-11-30-t09-clima-e-agua.md → "Minérios"). Use as regras comuns de user-docs/tasks/proximos-prompts.md.

Implemente o que a T10 pede como base comum:
- A pá: ferramenta nova (item, desenho, dados), que cava solo mole (relva, lamaçal, margem) e nunca água (WaterDepth.Shallow/Deep) nem rocha. Picareta continua para rocha exposta.
- Prospecção: sinais no chão (terra remexida, brilho, pedrinhas de cor) que o Rastreamento ou a Erboristeria leem; cavar acha materiais por habitat (dados).
- Estado persistente: o buraco cavado fica (WorldState, como Worked), uma jornada antiga carrega igual.
- Aproveite os 12 minérios já integrados (pacote Minerais de Cultivo, assets/data/elements/minerios/<material>/, desenhos em src/Elements/Minerios/<material>/Veio*Art.cs, materiais em plains_items.json: minerio_cobre, minerio_estanho, carvao, minerio_prata, minerio_ouro, jade_bruta, obsidiana, minerio_mithril, fragmento_espiritual, pedra_espiritual, minerio_carmesim, mais ferro e quartzo): a prospecção aponta veios pequenos e médios enterrados (a pá os expõe, a picareta os minera), sem mudar os ids publicados (rocha_ferro e rocha_quartzo continuam as médias).
- O modelo de lugar subterrâneo (caverna/dungeon/tumulo): o tipo de cena, a entrada e a saída no mesmo ponto da superfície, o save por lugar. As jazidas grandes (assets/data/elements/minerios/*/minerio_*_grande.json, habitats caverna/dungeon/tumulo) passam a ter onde nascer.
- Não cave lagos nem a margem de um lago com bando de patos (T08h): a pá respeita PlainsGenerator.DepthAt e LakeAt.
- Os quatro materiais do pacote antigo (ametista, chumbo, cinábrio, zinco, em user-docs/assets/mundo/minerios/Jazidas-Murim/02-Dez-Novos) continuam decisão do criador: pergunte antes de usá-los.

Decisões a perguntar: onde a pá aparece (fabricação? achada?), se cavar gasta Vigor, o que a prospecção mostra no mapa.
```

---

## T11 — Primeira caverna com fauna e jazidas grandes

```text
Tarefa T11 do SpiritOfMurin — Primeira caverna jogável.

Leia GUIA.md, CLAUDE.md, user-docs/tasks/README.md, user-docs/tasks/T11-primeira-caverna.md e o relatório da T10 (o modelo de lugar subterrâneo e o save). Use as regras comuns de user-docs/tasks/proximos-prompts.md.

Implemente a primeira caverna: a boca numa encosta de pedra da Planície (respeite os lagos, o riacho, o bosque e a encosta dos lobos, como os lagos fazem em PlainsGenerator.Lakes.cs → LakeFits), a troca para o lugar escuro (eco, gotejar, a luz do personagem), as jazidas GRANDES (habitats caverna) mineradas com a picareta, uma fauna própria da caverna (pergunte qual espécie, com ficha e prancha, no padrão da T08), a passagem fechada com a pista que leva à dungeon da T12, e a saída no mesmo ponto da superfície. O veio esgotado e o bicho morto continuam assim ao voltar.

Decisões a perguntar: a espécie da caverna, a luz (tocha? Ki?), o que fecha a passagem.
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
