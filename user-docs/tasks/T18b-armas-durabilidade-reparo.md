# T18b — Novas armas, durabilidade e reparo

**Estado:** feita em 2026-12-02 (implementada e compilada; testes aguardam o criador; [relatório](../relatorios/2026-12-02-t18b-durabilidade-armas.md), [GDD](../../design/gdd/durabilidade.md), [prancha](../relatorios/2026-12-02-t18b-prancha-armas-conserto.html)) · **Frente:** personagem · **Continua:** [T18](T18-equipamento-visual.md) (armas, roupas e capacetes trocáveis) · **Depende de:** T18, T06 (bolsa e atalhos), T05 (ferramentas) · **É base para:** T05b (Ki nas ferramentas), T18c (materiais raros) · **Origem:** pedido do criador de 2026-12-02 ("armas, durabilidade e reparo") · **Tamanho estimado:** 4 sessões (unidades e save; desgaste e reparo; bolsa e avisos; famílias de armas)

## Objetivo do jogador

Escolher a arma pelo jeito de lutar: uma que alcança mais, uma que golpeia mais rápido, uma que abre uma técnica nova.
Saber, olhando a bolsa, quanto cada peça ainda aguenta: duas picaretas iguais podem estar em estados diferentes. Receber
um aviso antes de uma ferramenta quebrar e ter um jeito de consertá-la, com o que achou no mundo.

## O que o jogo já faz (conferido no código em 2026-12-02)

- **Armas (T18):** uma por arquivo em `assets/data/equipamento/armas/` (`espada`, `faca_pedra`, `pata_serrilhada`,
  `sabre_ferro`), com `weapon` (`kind` = `longa` ou `curta`, `reach`, `damage`, `chain`, tempos e `techniques`). Lidas
  por `src/Items/ItemCatalog.cs` (`LoadEquipment`); desenho em `src/Elements/Armas/<Nome>Art.cs`. Técnicas próprias em
  `_tecnicas_armas.json` (a Meia-Lua do sabre é jogável; Saque do Viajante e Corte Fluido são futuras).
- **Ferramentas (T05/T10):** `machado_pedra`, `machado_lapidado`, `picareta_pedra`, `picareta_lapidada`, `pa_velha`,
  `pa_lapidada` em `assets/data/plains/plains_items.json`, com `tool` (`kind`, `power`, `reach`, `damage`, `vigor`).
- **Roupas e capacete:** `tunica_verde` (base, nunca sai da bolsa), `tunica_viajante`, `chapeu_bambu`, com `defense` e
  `weight` (`src/Items/EquipRules.cs`, `src/Plains/PlainsGame.Equipment.cs`).
- **Bolsa:** `src/Items/Inventory.cs` guarda **só uma contagem por id** (`Count(id)`). Não existe "esta picareta" e
  "aquela picareta". A comparação com o que está na mão sai de `BagRules.CompareTools` e `EquipRules.CompareWeapons`.
- **Save:** `src/Save/SaveGame.cs` (`CurrentFormat = 2`): `Inventory` (id e contagem), `EquippedItem` (id), `Wearing`
  (espaço → id), `WeaponHits`. Os atalhos 1–6, Q, R ficam em `src/Save/Prefs.cs` (`QuickSlots`: espaço → id).
- **Não existe:** desgaste, quebra, conserto, nem famílias de arma além de `longa` e `curta`.
- **Material já anunciado para afiar:** `pedra_umida` ("Material de construção e de pedras de afiar, mais adiante").

## O que falta

1. **Unidades:** ferramentas, armas, roupas e capacetes passam a existir como unidades com um número próprio (id do item +
   um número da unidade + desgaste). Materiais e comida continuam em pilhas.
2. **Desgaste por peça, em dados:** `durability.max` e quanto cada uso gasta.
3. **Quando cada coisa se desgasta** (proposta, a confirmar):

| Peça | Gasta quando | Não gasta quando |
|---|---|---|
| Ferramenta (machado, picareta, pá) | um golpe que faz trabalho de verdade (árvore, veio, terra) | golpe no ar, ferramenta errada, toco ou veio já esgotado |
| Faca usada para esfolar | cada carcaça esfolada | abrir a bolsa, examinar |
| Arma | um golpe que acerta um animal ou inimigo (aparado conta metade) | golpe no ar, capim cortado |
| Roupa | cada golpe recebido que ela segurou (dano > 0 depois da CON) | veneno, queda, armadilha que não acertou |
| Capacete | igual à roupa, com metade do gasto | o mesmo |

4. **No zero:** conforme a decisão abaixo. O jogo nunca apaga uma peça sem avisar.
5. **Avisos:** a 25% a peça fica "Gasta" (marca no ícone e frase uma vez); a 10%, "Quase quebrando" (frase e som curto);
   no zero, a frase do que aconteceu.
6. **Bolsa:** "Durabilidade 37/60" no detalhe; uma barrinha no ícone; duas unidades do mesmo item aparecem separadas
   quando o desgaste é diferente; a comparação mostra também a durabilidade.
7. **Conserto:** pelo menos uma forma sem vila (decisão abaixo); o ferreiro da T15 conserta melhor, depois.
8. **Novas famílias de arma** que mudam alcance, ritmo ou técnica (proposta abaixo), cada uma com arte própria, receita
   ou lugar onde se acha, e uma técnica descoberta com o uso (como a Meia-Lua).
9. **Migração:** jornada antiga ganha cada peça como unidade cheia; o que estava na mão e vestido continua na mão e
   vestido; os atalhos que apontavam para um id continuam funcionando.

### Proposta de famílias de arma

| Família | Exemplo | Muda o quê | Técnica a descobrir |
|---|---|---|---|
| Haste (`haste`) | Lança de Bambu (vara de bambu + sílex + tira) | alcance maior, estocada em linha, giro lento | Varredura baixa (derruba o filhote, afasta o lobo) |
| Bastão (`bastao`) | Bastão de Pinho (tora + tira) | dano baixo, empurra mais, rompe a guarda com mais chance | Guarda giratória (apara dois golpes seguidos) |
| Adagas (`dupla`) | Adagas de Osso (ossos + tiras) | alcance curto, combo de 4, recuperação rápida | Corte cruzado (dois cortes no mesmo quadro) |
| Pesada (`pesada`) | Clava de Presa (tora + presa de javali) | lenta, dano alto, abre a casca da tartaruga | Golpe de cima (atordoa) |

## Dependências

- **T18:** catálogo de armas e roupas, camadas, Inspeção.
- **T06:** bolsa, comparação, atalhos.
- **T05/T10:** ferramentas e `ResourceRules.Strike` (onde se sabe se o golpe fez trabalho).
- **T15 (depois):** ferreiro que conserta e melhora.
- **T05b e T18c dependem desta tarefa.**

## Decisões do criador (2026-12-02)

Famílias: **Haste e Adagas** agora (gostou das quatro; Bastão e Pesada na próxima entrega de armas, com os números da
prancha). Conserto: **A + B**. No zero: **B**. Máximo: **regra do criador**: cada conserto tira 10%, 15%, 20%… do máximo
original, a peça some no máximo 0, e a Pedra de Amolar perde um terço disso. Túnica e espada: **no prólogo nada se
desgasta; depois, tudo**. Atalho: **A**. Fabricação: **Regra 1**. Prática do conserto: **+1 por material**; Lenhador e
Minerador aprovados.

## Decisões abertas (do criador, antes da entrega)

1. **O que acontece no zero?**
   - A) a peça some e devolve parte do material (por exemplo, a picareta de pedra devolve 1 Galho Rijo);
   - B) a peça fica "Quebrada" na bolsa: a ferramenta recusa o trabalho, a arma dá dano 1, a roupa perde a defesa, até ser
     consertada;
   - C) continua funcionando pior (metade do trabalho, metade do dano).
   Recomendação: **B**. Ninguém perde uma peça de que gostava por distração, e o conserto passa a ter sentido.
2. **Como consertar sem vila?**
   - A) na fogueira, gastando o material da peça (sílex para pedra, tira para pele, pedra polida para lapidada);
   - B) com uma Pedra de Amolar fabricada (Pedra Úmida + Pedra Bruta), usada pela bolsa em qualquer lugar;
   - C) não há conserto até o ferreiro (T15).
   Recomendação: **A + B**. A conserta tudo junto à fogueira; B conserta só lâminas e ferramentas, um pouco por vez, em
   qualquer lugar.
3. **Cada conserto baixa o máximo?** A) não; B) sim, um pouco (por exemplo −5% por conserto, até um piso); C) só o
   conserto de campo baixa, o do ferreiro não. Recomendação: **C**, quando a T15 existir; até lá, **A**.
4. **A túnica verde e a espada do prólogo se desgastam?** A) nenhuma das duas (a túnica é base, a espada só existe no
   Vale); B) a túnica se desgasta mas nunca some. Recomendação: **A**.
5. **Atalhos com duas unidades do mesmo item:** o atalho usa A) a unidade que está na mão, senão a mais gasta que ainda
   funciona; B) a menos gasta; C) uma unidade fixa escolhida na bolsa. Recomendação: **A** (gasta uma antes de começar a
   outra).
6. **Quais famílias entram primeiro?** Recomendação: **Haste e Adagas** (as mais diferentes do sabre e da faca, com
   materiais que já existem). Antes, uma prancha HTML com as quatro.

## Dados editáveis (proposta)

- Em cada ferramenta (`plains_items.json → tool`) e em cada peça (`assets/data/equipamento/**`):
  `"durability": { "max": 60, "per_use": 1, "parried": 0.5, "repair": { "item": "silex", "count": 1, "restores": 30 } }`.
- `assets/data/equipamento/_regras.json` (já existe): `warn_at: 0.25`, `danger_at: 0.10`, `broken_mode: "quebrada"`,
  `broken_damage: 1`, `field_repair_max_loss`, `quick_slot_pick: "mais_gasta"`.
- `assets/data/equipamento/armas/<id>.json`: `weapon.kind` com os valores novos (`haste`, `bastao`, `dupla`, `pesada`) e
  os números de cada uma; `_tecnicas_armas.json` com as técnicas novas.
- Item novo `pedra_amolar` em `plains_items.json`, se a decisão 2 incluir B.
- Números iniciais sugeridos (todos ajustáveis):

| Peça | Máximo | Dá para quanto |
|---|---|---|
| Machado de Pedra | 60 | uns 10 pinheiros (6 golpes cada) |
| Machado Lapidado | 150 | uns 50 pinheiros (3 golpes cada) |
| Picareta de Pedra | 50 | uns 7 veios de ferro (7 golpes cada) |
| Picareta Lapidada | 140 | uns 20 veios de ferro (4 golpes cada) |
| Faca de Pedra | 80 | 80 golpes que acertam ou 80 carcaças |
| Sabre de Ferro Gasto | 220 | uns 220 golpes que acertam |
| Túnica de Viajante | 100 | 100 golpes recebidos |
| Chapéu de Bambu | 60 | 120 golpes recebidos (metade do gasto) |

## Critérios de conclusão (jogáveis)

1. Fabrico duas picaretas de pedra, uso uma em dois veios e a bolsa mostra as duas separadas: "50/50" e "36/50".
2. Golpear o ar, um toco ou uma rocha com a ferramenta errada não muda o número.
3. A 25% aparece "Gasta" e a marca no ícone; a 10%, o aviso; no zero, o que a decisão disser, com a frase.
4. Consigo consertar sem vila do jeito decidido, e a bolsa mostra antes quanto volta e o que gasta.
5. Duas famílias novas de arma jogáveis, com arte nas 8 direções, comparação na bolsa e uma técnica que se descobre
   usando.
6. Uma jornada antiga (`tests/fixtures/saves/jornada_antes_do_ki.json`) carrega com cada peça cheia, a mesma peça na
   mão, as mesmas roupas e os atalhos funcionando.
7. Salvar com uma peça a 12/60, continuar: 12/60.

## Exemplos jogáveis

- **As duas picaretas:** guardo uma picareta nova de reserva. Na Gruta do Eco, a primeira chega a "Quase quebrando" no
  meio de um veio grande. O atalho continua apontando para "picareta" e, quando a primeira quebra, a de reserva vai para
  a mão.
- **A lança contra a alcateia:** com a Lança de Bambu, os lobos que fintam ficam fora do alcance deles e dentro do meu,
  mas o giro lento me obriga a esperar o bote antes de estocar.
- **Conserto na fogueira:** a túnica de viajante está em 18/100 depois dos lobos. Na fogueira, a bolsa diz "Consertar:
  1 Tira de Amarração → +30". Gasto duas tiras e ela volta a 78/100.

## Prompt pronto para executar

```text
Tarefa T18b do SpiritOfMurin — Novas armas, durabilidade e reparo.

Quero armas que mudam o jeito de lutar (alcance, ritmo, técnica) e quero saber quanto cada peça aguenta: duas picaretas
iguais podem estar em estados diferentes. Quero aviso antes de quebrar e um jeito de consertar sem precisar da vila.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T18-equipamento-visual.md, user-docs/tasks/T18b-armas-durabilidade-reparo.md,
assets/data/equipamento/LEIA-ME.md e design/gdd/inventory-sheet-hud.md. Use uma worktree separada e preserve as minhas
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
```
