# Equipamento — uma peça por arquivo (T18)

Cada `.json` em `armas/`, `roupas/`, `capacetes/` e `ferramentas/` (T18c) é uma peça. O jogo lê a pasta inteira ao começar a jornada
(`src/Items/ItemCatalog.cs`, `LoadEquipment`) e põe as peças na bolsa junto com os itens de
`assets/data/plains/plains_items.json`. Arquivos que começam com `_` são regras, não peças. Como editar o desenho de
cada camada, com três exemplos: `docs/elementos/EQUIPAMENTO.md`. Para criar uma peça: `/create arma|roupa|capacete "…"`.

| Chave | O que é |
|---|---|
| `id` | nome estável, igual ao nome do arquivo. Um id publicado nunca muda: para algo parecido, crie uma variante |
| `name`, `description` | o que a bolsa mostra |
| `onde` | onde se consegue (aparece na bolsa e no relatório) |
| `base` | `true` só na túnica verde: nunca sai da bolsa e é vestida quando nada mais está no corpo |
| `equip`, `tool` | na faca: `knife` e o bloco de ferramenta da T05 (corta bambu, esfola). Nas ferramentas de `ferramentas/` (T18c): `axe`/`pickaxe` e o bloco `tool` (`kind`, `power`, `reach`, `damage` e `art`, o desenho na mão em `src/Elements/Tools/<Nome>Art.cs`) |
| `material` | T18c: o id do material raro da peça (`assets/data/materiais/propriedades.json`). Uma peça com `material` sorteia uma raridade por unidade (`assets/data/materiais/raridade.json`) e conduz o Ki se o material conduzir. Sem `material`, a peça não sorteia |
| `bonus` | T18c, opcional: bônus fixo de atributo (`{"for": 1}`) somado ao sorteio da unidade enquanto a peça está ativa e inteira |
| `durability` | T18b: quanto a peça aguenta. `max` (peça nova; o grau de Fabricação de quem fabrica soma), `per_use` (o que um uso que conta gasta; padrão 1, o capacete 0,5), `parried` (golpe aparado; padrão 0,5), `repair` (`item`, `count`, `restores`: o conserto na fogueira), `per_use_reinforced` (T05b: o desgaste do golpe reforçado da ferramenta, no lugar do `per_use`; a faca usa 2). Sem `durability`, a peça não se desgasta |

**`weapon`** (armas):

| Chave | O que é |
|---|---|
| `art` | o desenho na mão (`espada`, `faca_pedra`, `sabre_ferro`, `lanca_bambu`, `adagas_osso`: classe `<Nome>Art` em `src/Elements/Armas/`). O `Length` do desenho é (alcance − 11) / 20, para a ponta desenhada bater com o `reach` nas 8 direções |
| `kind` | `longa` (como a espada: três cortes e a estocada), `curta` (como a faca), `haste` (a lança, T18b) ou `dupla` (as adagas, T18b) |
| `arc` | T18b: meio arco do golpe em graus; 0 = o comum (75, ou seja, 150° no total). A lança usa 22 (estocada estreita) |
| `push` | T18b: quantas vezes o empurrão comum um golpe que acerta dá (padrão 1) |
| `reach` | alcance do corte em px. **É o mesmo número que a bolsa mostra e que o golpe usa** |
| `damage`, `chain` | dano de um corte; cortes no combo |
| `startup`, `active`, `recovery`, `cancel_at`, `lunge` | tempos do corte (s) e o avanço do corpo (px) |
| `third_extra`, `third_recovery`, `third_cancel`, `third_lunge`, `third_mult` | o último corte de um combo de 3 ou mais: tempos a mais, avanço e multiplicador de dano |
| `techniques` | as técnicas próprias da arma (ids em `_tecnicas_armas.json`), descobertas usando-a |

**`wear`** (roupas e capacetes):

| Chave | O que é |
|---|---|
| `slot` | `corpo` (roupa) ou `cabeca` (chapéu) |
| `art` | o desenho (`src/Elements/Roupas/` ou `src/Elements/Capacetes/`) |
| `defense` | fração do dano que segura (0.08 = 8%), somada às outras peças até `defense_cap`, depois da CON |
| `weight` | fração a mais de Vigor por corte e por passo (0.1 = +10%) |

**Regras** (`_regras.json`): `defense_cap` (o máximo que as roupas juntas seguram), `trouxa` (o que a trouxa de viajante
da Planície contém) e, desde a T18b, `durability`:

| Chave | O que é |
|---|---|
| `warn_at`, `danger_at` | frações em que a peça fica "Gasta" (0,25) e "Quase quebrando" (0,10) |
| `broken_damage` | dano de um golpe com a arma quebrada (1) |
| `repair_loss_first`, `repair_loss_step` | perda do máximo por conserto, em fração do máximo **original**: 10%, depois +5% a cada conserto |
| `whetstone_loss_factor`, `whetstone_restores`, `whetstone_item` | a Pedra de Amolar: perde um terço do que o conserto na fogueira perderia, devolve 10, item `pedra_amolar` |
| `repair_bonus_by_grade`, `max_bonus_by_grade` | Fabricação Bruto/Iniciante/Adepto/Mestre: quanto o conserto rende a mais e o máximo a mais de uma peça nova |
| `practice_per_material` | Fabricação ganha por material gasto num conserto |
| `quick_slot_pick` | qual unidade o atalho pega: `mais_gasta` (a da mão, senão a mais gasta que funciona) ou `menos_gasta` |
| `never_wear` | ids que nunca se desgastam (a espada do prólogo) |

Desde a T18c, `_regras.json` tem também `bonus`: `attr_cap` (o máximo que as peças ativas somam por atributo, +5) e `conduction_cap` (o teto da condução de Ki de uma peça, 0,4).

**Materiais raros (T18c):** `assets/data/materiais/propriedades.json` (identidade, condução, pesos do sorteio) e `raridade.json` (os seis graus). Regras: `design/gdd/materiais-raros.md`.

Regras completas: `design/gdd/durabilidade.md`. **Técnicas das armas** (`_tecnicas_armas.json`): nome, arma, `state` (`jogavel` ou `futura`),
`discover.cuts` (acertos com a arma para descobrir) e os números de cada uma.
