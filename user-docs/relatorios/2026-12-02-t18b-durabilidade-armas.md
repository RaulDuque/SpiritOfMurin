# T18b: desgaste, conserto e as armas Haste e Adagas

*2026-12-02 · ficha: [T18b](../tasks/T18b-armas-durabilidade-reparo.md) · GDD novo: [durabilidade.md](../../design/gdd/durabilidade.md) ·
prancha: [2026-12-02-t18b-prancha-armas-conserto.html](2026-12-02-t18b-prancha-armas-conserto.html) · prompt:
`promptgpt/pos-t13/04-T18b-armas-durabilidade-reparo.md` · solução das técnicas (abrir só depois de jogar):
[2026-12-02-t18b-SOLUCAO.md](2026-12-02-t18b-SOLUCAO.md)*

**Situação:** implementado e compilado (`dotnet build`: 0 erros, 4 avisos antigos). **Testes aguardam solicitação do
criador.** Pela regra desta rodada, não abri o jogo, não rodei o Painel nem os protocolos, não criei nem alterei testes e
não fiz capturas nem vídeos. **Nada deste relatório foi observado em jogo.** O que está abaixo é o que o código faz, como
foi escrito. Só a prancha HTML foi aberta, no navegador, para você escolher.

## Suas decisões (2026-12-02)

| Pergunta | Escolha |
|---|---|
| Famílias de arma | Você gostou das quatro. Entram agora **Haste (Lança de Bambu) e Adagas (Adagas de Osso)**. **Bastão e Pesada** ficam registrados para a próxima entrega de armas, com os números da prancha |
| Conserto sem vila | **A + B**: na fogueira acesa, com o material da peça; e a Pedra de Amolar, pela bolsa, no que está na mão |
| No zero | **B, Quebrada**: fica na bolsa até ser consertada |
| O máximo baixa? | **A sua regra**: cada conserto tira 10%, depois 15%, 20%, 25%… do máximo **original**. Quando o máximo chega a 0, a peça é destruída e some |
| A Pedra de Amolar conta? | **Sim, com perda menor**: um terço da perda da fogueira, na mesma contagem de consertos |
| Túnica verde e espada | **No prólogo nada se desgasta; depois dele, tudo**, inclusive a túnica verde |
| Atalho com duas iguais | **A**: a da mão; senão, a mais gasta que ainda funciona |
| Fabricação nos marcos | **Regra 1**: peça mais forte |
| Prática do conserto | **+1 por material**; peça cheia não se conserta; **Lenhador e Minerador aprovados como estão** |

**Decisão minha, a confirmar:** a túnica verde se desgasta e se conserta, mas **não some**. O conserto que levaria o
máximo dela a 0 aparece recusado ("fica com você"). Ela é a roupa base e nunca sai da bolsa, e com defesa 0, quebrada,
não muda nada em combate.

## O percurso que você pediu: as duas picaretas (como o código faz)

1. **Fabrico duas Picaretas de Pedra.** A bolsa mostra **duas casas**, "Picareta de Pedra #1 50/50" e "#2 50/50", cada uma
   com a sua barrinha. Com Fabricação Adepto, cada uma sai 60/60; com Mestre, 70/70.
2. **Uso a #1 num veio.** Cada golpe que tira trabalho gasta 1. Golpe no ar, na pedra sem veio, com a ferramenta errada ou
   no veio esgotado não gasta. Vários alvos no mesmo golpe contam uma vez.
3. **A 25%** (12/50): "Picareta de Pedra #1 está gasta (12/50)." e a barra fica âmbar. **A 10%** (5/50): o aviso de
   "quase quebrando", um som curto e a barra vermelha.
4. **Reparo a mais gasta.** E na fogueira acesa abre a lista de sempre, com a seção **Consertar**. A linha da #1 mostra:
   - a unidade e se está na mão;
   - "✓ 1 Sílex: tenho 3";
   - "Durabilidade 5/50 → 25/45 (+20)";
   - "Máximo 50 → 45 (−5: 1º conserto, 10% do original 50)";
   - "Prática: Fabricação +1";
   - "✓ precisa de chama: a fogueira está acesa".

   Com a fogueira em brasa, a linha mostra "✗ precisa de chama… (ponha lenha)" e o conserto não sai. Tudo é conferido de
   novo no momento de confirmar. Faltando o Sílex, a recusa diz o que falta e **não gasta nada**.
5. **Saio com a outra no atalho.** O atalho guarda "picareta", não uma unidade. Ao usá-lo, ele pega a da mão; se nenhuma
   está na mão, pega a mais gasta que ainda funciona. A barrinha no atalho mostra qual será. Se a da mão quebra e há outra
   que funciona, a outra vai sozinha para a mão. Desequipar, trocar de área, dormir ou continuar a jornada mantêm a mesma
   unidade selecionada.

## O que foi implementado

- **Unidades** (`src/Items/Durability.cs`, puro, sem nós):
  - ferramentas, armas, roupas e capacetes viram unidades com número, durabilidade atual, máximo atual, máximo original e
    consertos feitos;
  - materiais e comida continuam em pilhas;
  - as unidades seguem a contagem da bolsa: quando sai uma peça, sai a que não está em uso, primeiro a quebrada e depois a
    mais gasta.
- **Desgaste** (`src/Plains/PlainsGame.Durability.cs`):
  - **ferramenta:** um golpe que tirou trabalho;
  - **pá:** um golpe que cavou;
  - **faca e outras lâminas:** cada pele tirada de uma carcaça;
  - **arma:** um contato por golpe, mesmo com vários alvos; guarda, couro e casca também contam;
  - **golpe aparado:** 0,5;
  - **roupa:** cada golpe que acertou o corpo; o capacete gasta 0,5. Veneno, esquiva e invulnerabilidade não gastam.
- **Quebrada:**
  - a ferramenta recusa o trabalho e não toca no elemento;
  - a arma dá dano 1;
  - a roupa não entra na defesa;
  - a faca não esfola.
- **Conserto na fogueira:** seção na lista da T19, como descrito acima. Os preparos, a lenha, o reacender e o recolher
  (que devolve 4 pedras) continuam iguais. A chuva sem abrigo apaga a fogueira, como antes, e a fumaça ainda espanta os
  morcegos.
- **Pedra de Amolar:**
  - fabrica-se com 1 Pedra Úmida + 1 Pedra Bruta;
  - tem 5 usos, que são a própria durabilidade dela, e no zero some;
  - pela bolsa, "Afiar" mostra antes o resultado (por exemplo "14/50 → 24/48") e afia o que está na mão;
  - roupas não aceitam a pedra.
- **Fabricação, Regra 1:**
  - a peça fabricada nasce com o máximo do grau: Adepto +20%, Mestre +40%; a receita mostra "Sai com durabilidade 60/60
    (Fabricação Adepto: base 50)";
  - o conserto rende +25% no Iniciante e no Adepto e +50% no Mestre.
- **Prática:** +1 de Fabricação por material gasto no conserto, e só quando ele devolveu pontos. Peça cheia não aparece
  para conserto; pela pedra, é recusada com "inteira".
- **Bolsa e atalhos** (`src/Game/BagPanel.cs`, `src/Game/QuickBar.cs`):
  - uma casa por unidade, com "Durabilidade 37/60 · Gasta" e, quando já foi consertada, "Consertada 2× · máximo 37 (era 50)";
  - a comparação "Durabilidade: Picareta #1 12/50 → esta 50/50";
  - a barrinha no ícone e no atalho;
  - na comparação de armas, também o **arco** e a **abertura depois do golpe**.
- **Lança de Bambu e Adagas de Osso:**
  - dados: `assets/data/equipamento/armas/lanca_bambu.json` e `adagas_osso.json`;
  - receitas na aba Fabricação;
  - desenho: `LancaBambuArt` e `AdagasOssoArt`, nas 8 direções; a segunda adaga aparece na mão de trás;
  - ícones na bolsa;
  - aparecem na Inspeção e no Mapa de testes.
- **Alcance e desenho concordam:** a ponta desenhada fica a 11 + 20 × `Length` px dos pés, na mesma elipse 3/4 em todas as
  direções. Com `Length` = (alcance − 11) / 20, a lança desenha a ponta em 54 px e as adagas em 20 px.
- **O golpe da lança:**
  - é estreito (arco de 44°): o teste de acerto, o capim cortado e o desenho usam o mesmo arco;
  - a lança só varre o próprio arco, então a ponta fica onde acerta;
  - o rastro é um risco curto lá na ponta.
- **Técnicas:**
  - **Varredura Baixa (lança):** o 2º golpe vira uma varrida de 160° que empurra 3×;
  - **Corte Cruzado (adagas):** o 4º corte acerta duas vezes, com dano em dobro.

  As duas se descobrem usando a arma. A descoberta entra no Livro como "com a Lança de Bambu: o 2º golpe do combo". O número
  de acertos está só no [relatório de solução](2026-12-02-t18b-SOLUCAO.md).
- **Save, formato 2 → 3:** grava as unidades, a da mão, as vestidas e a última usada de cada item. A jornada antiga ganha
  cada peça cheia pela contagem da bolsa. A mão e as roupas pegam a #1 do que tinham, e os atalhos continuam apontando
  para o item.

  Exemplo: o colete vestido e outro na bolsa viram duas unidades, e a vestida é a #1. Carregar de novo não cria unidades,
  porque a contagem manda. Ruptura, masmorra, lugares, fogueiras e reino ficam como estavam, porque os campos novos são
  só acréscimos.
- **A Agulha de Osso** continua gasta só na costura, uma por peça. O conserto nunca pede agulha.

### A mesma picareta em cada grau (Regra 1 aprovada)

Picareta de Pedra gasta até 14 pontos, 1 Sílex (devolve 20), primeiro conserto (−10% do original):

| Grau | Peça nova | Conserto de 14 |
|---|---|---|
| Bruto | 50/50 | 14 → 34/45 |
| Iniciante (10) | 50/50 | 14 → 39/45 |
| Adepto (25) | **60/60** | 14 → 39 (máximo 60 → 54 numa peça feita no Adepto) |
| Mestre (40) | **70/70** | 14 → 44 (máximo 70 → 63 numa peça feita no Mestre) |

E a sua regra de perda, na mesma picareta (50): 50 → 45 → 37 → 27 → 14 → 0. No 5º conserto ela se desfaz, e a lista avisa
em vermelho antes de confirmar.

### As duas famílias no primeiro duelo (o que o jogador sente)

- **Lança de Bambu:**
  - alcança 54 px, então você acerta o lobo **enquanto ele finta** (ele chega a 26 px);
  - a estocada é estreita, sai em 0,12 s e só libera o passo em 0,30 s;
  - golpear no aviso do bote ainda dá tempo de sair (0,46 s, contra os 0,55 s do aviso), por pouco;
  - com dois lobos de lados diferentes, ela pega um só.
- **Adagas de Osso:**
  - alcançam 20 px, menos que a finta: é preciso entrar;
  - em troca, quatro cortes saem em 0,49 s sem nenhuma abertura, e o passo fica livre em 0,09 s;
  - o momento certo é logo depois do bote, quando o lobo fica 0,9 s parado: cabem dois combos.

## Quero mudar isto → arquivo → campo

| Quero mudar | Arquivo | Campo |
|---|---|---|
| Quanto cada peça aguenta | a peça: `assets/data/plains/plains_items.json` (ferramentas, Pedra de Amolar) ou `assets/data/equipamento/**/<id>.json` | `durability.max` |
| Quanto um uso gasta / um golpe aparado | a peça | `durability.per_use`, `durability.parried` |
| Material e quanto o conserto devolve | a peça | `durability.repair.item`, `count`, `restores` |
| Limiares de "Gasta" e "Quase quebrando" | `assets/data/equipamento/_regras.json` | `durability.warn_at`, `danger_at` |
| Dano da arma quebrada | `_regras.json` | `durability.broken_damage` |
| Perda do máximo por conserto (10%, +5%) | `_regras.json` | `durability.repair_loss_first`, `repair_loss_step` |
| Pedra de Amolar: perda (1/3) e devolução (10) | `_regras.json` | `durability.whetstone_loss_factor`, `whetstone_restores` |
| Pedra de Amolar: usos e receita | `plains_items.json` | `pedra_amolar.durability.max`; `recipes` → `pedra_amolar` |
| Fabricação por grau | `_regras.json` | `durability.repair_bonus_by_grade`, `max_bonus_by_grade` |
| Texto dos benefícios da Fabricação | `assets/data/plains/plains_progression.json` | `skills.fabricacao.benefits` |
| Prática por material no conserto | `_regras.json` | `durability.practice_per_material` |
| Qual unidade o atalho pega | `_regras.json` | `durability.quick_slot_pick` (`mais_gasta` / `menos_gasta`) |
| Peças que nunca se desgastam | `_regras.json` | `durability.never_wear` |
| Alcance, arco, dano, tempos da lança / das adagas | `assets/data/equipamento/armas/lanca_bambu.json`, `adagas_osso.json` | `weapon.reach`, `arc`, `damage`, `chain`, `startup`, `active`, `recovery`, `cancel_at`, `lunge`, `push` |
| Receitas da lança e das adagas | `plains_items.json` | `recipes` → `lanca_bambu`, `adagas_osso` |
| Técnicas novas (arco, empurrão, dano do último corte, quando se descobrem) | `assets/data/equipamento/_tecnicas_armas.json` | `varredura_baixa`, `corte_cruzado` |
| Desenho da lança / das adagas | `src/Elements/Armas/LancaBambuArt.cs`, `AdagasOssoArt.cs` | as cores e `Length` = (alcance − 11) / 20 |
| Ícones | `src/Game/ItemIcons.cs` | `lanca_bambu`, `adagas_osso`, `pedra_amolar` |
| Cores da barrinha | `src/Game/BagPanel.cs` | `DrawWearBar` |

## Implementado × pendente × observado

| | Situação |
|---|---|
| Unidades, desgaste por uso, avisos, Quebrada | implementado, não observado |
| Conserto na fogueira (lista, chama, recusa sem gastar) e Pedra de Amolar | implementado, não observado |
| Regra de perda do máximo, peça que se desfaz, túnica verde que fica | implementado, não observado (a túnica que fica é decisão minha, a confirmar) |
| Fabricação Regra 1 e prática do conserto | implementado, não observado |
| Lança e Adagas (dados, receitas, arte nas 8 direções, ícones, técnicas, Livro) | implementado, não observado; a arte não foi vista nem em prancha, só no código |
| Save formato 3 e migração | implementado, não observado |
| Bastão e Pesada | **pendente**: próxima entrega de armas |
| XP e ofício dos preparos da T19 (`meat_cooked` nos preparos; chá e infusão → Erboristeria; caldo → Preparo) | **pendente, sua aprovação**; não bloqueia a durabilidade |
| Conferir a interação E na fogueira, que agora abre a lista (T19) | **pendente**, segue em [testes-pendentes](../tasks/testes-pendentes.md) |
| Observação real em jogo | **nenhuma**: aguarda você |

## Roteiro curto para experimentar depois

1. Mapa de testes (Painel → "Mapa de testes"): veja a lança e as adagas nos manequins e na Inspeção, girando nas 8 direções.
2. Fabrique duas Picaretas de Pedra. A bolsa mostra #1 e #2. Quebre veios com a #1 até "Gasta" e depois "Quase quebrando".
3. Golpeie o ar, uma pedra sem veio e um veio esgotado: o número não muda.
4. Monte uma fogueira, aperte E e conserte a #1. Compare o antes → depois e o máximo. Deixe a fogueira virar brasa e tente
   de novo: a recusa não gasta nada.
5. Fabrique a Pedra de Amolar. Com a picareta na mão, use "Afiar" pela bolsa e veja os 5 usos acabarem.
6. Ponha "picareta" num atalho e deixe a da mão quebrar: a outra vai para a mão.
7. Fabrique a lança e enfrente a alcateia: estoque enquanto eles fintam e espere o bote antes de estocar de novo. Depois,
   as adagas: entre logo depois do bote.
8. Medite, feche e Continuar: as durabilidades, a unidade na mão e a vestida voltam iguais. Carregue uma jornada antiga:
   tudo cheio, a mesma peça na mão.

## Commits

Branch `main`, a partir de `a71c94f`, em commits atômicos:
1. unidades, desgaste, conserto e save no formato 3;
2. Lança de Bambu e Adagas de Osso, com arte, técnicas e receitas;
3. GDD de durabilidade e as referências nos GDDs, no LEIA-ME e no índice;
4. prancha, relatórios, pendências e tarefas.
