# GDD: Planície Verdejante — primeira progressão

*Criado: 2026-11-26 · Status: Implementado (primeira passada, números provisórios)*
*Fontes: `user-docs/futuro-do game/gpt.md` (atributos, graus de Esfolar, Rastreamento, Erboristeria, Preparo de Caça, faixas de nível das criaturas) e `design/gdd/plains-first-stretch.md` (o trecho que esta progressão amplia)*
*Pilares: 1 "Aprender é a recompensa", 3 "O mundo se lembra, e você também", 4 "Maestria nas mãos"*

## 1. Overview

A primeira progressão põe, por cima do trecho jogável da Planície:
- **nível e XP do personagem**, com pontos de atributo para seis atributos: VIT, INT, CON, AGI, SOR e KI;
- **vigor e Ki** como recursos visíveis no HUD;
- **ofícios (proficiências) que sobem pelo uso, com nível de 1 a 50 (T20):** Esfolar, Preparo de Caça, Erboristeria, Rastreamento, Lenhador, Minerador e Fabricação (Alquimista reservado para as poções);
- **níveis das criaturas**, revelados ao focar o animal;
- **trilhas de pegadas** que levam a animais reais;
- **os primeiros usos dos materiais:** assar carne, tiras de amarração e a Bolsa Simples;
- **Meditar e Continuar no Godot:** salvamento local, tela de título com Continuar e Novo jogo.

## 2. Player Fantasy

"Cada coisa que faço me ensina." Na primeira caça, a pele sai rasgada. Na segunda, a mão já sabe o caminho e a pele sai inteira. Com Ki, a lâmina guia a pele um grau acima.

O jogador lê uma pegada, segue a direção e encontra a toca. Volta à fogueira, assa a carne e recupera o fôlego. Sobe de nível e decide, vendo o número mudar antes de confirmar, se quer mais Vida, mais fôlego ou mais sorte. Medita, fecha o jogo e, ao voltar, a Planície é a mesma, com o que ele conquistou.

## 3. Detailed Rules

### 3.1 Nível e XP
- O personagem começa no nível 1. Para ir do nível L ao L+1 são precisos `xp_base · xp_growth^(L−1)` XP: 20, 30, 45, 68…
- Cada nível dá `points_per_level` (2) pontos de atributo.
- **De onde vem o XP:**
  - caça: `hunt_per_level[espécie] × nível da criatura × multiplicador de diferença de nível`;
  - primeira fabricação de cada receita: 5;
  - primeira vez que examina cada trilha: 3;
  - cada planta nova: 1;
  - cada carne assada: 2;
  - cada marco de ofício (T20, só nos marcos): Iniciante 10, Adepto 25, Mestre 50.
- **O HUD mostra** "Nv N · XP x/y (faltam z)" e, havendo pontos, "· N pontos (C)".

### 3.2 Atributos
Os valores de base são os do personagem de nível 1 atual: Vida 10, velocidade 105 px/s, passo de 34 px.

| Atributo | Efeito de 1 ponto |
|---|---|
| FOR | +6% no dano corpo a corpo (espada, faca, cortes e estocada). Os disparos de Ki não usam FOR. *Entrou em 2026-11-27 (pedido 14), substituindo a decisão anterior de ficha sem FOR.* |
| VIT | +2 de Vida máxima. A Vida atual sobe junto. O HUD continua com "Vida N%" e a cura pendente em verde |
| INT | +12% na potência dos preparos medicinais (Grama Sangue-de-Coelho e Raiz Amarga) |
| CON | +10 de vigor máximo, +10% na recuperação do vigor e −3% no dano recebido (teto de 45%) |
| AGI | +4% de velocidade ao andar, +5% de distância do passo e −5% no tempo de recuperação do corte e do passo. Cada bônus tem teto de 40% |
| SOR | +5 pontos percentuais na chance de material secundário (base 10%: tendão na caça, uma planta ou uma lasca a mais na coleta) e +1 ponto percentual na chance de crítico (base 5%, teto 40%) |
| KI | +15 de Ki máximo (base 100) |

- **Bônus das peças (T18c):** cada valor derivado lê os pontos investidos mais o bônus das peças ativas, até +5 por atributo. A ficha mostra "FOR 3 (+1)" e a origem. Um aumento de máximo vindo de peça nunca cura. As regras estão em `design/gdd/materiais-raros.md`.
- **Ficha (C):** W/S escolhe o atributo. Antes de gastar, a ficha mostra a mudança concreta, por exemplo "Vida máxima: 10 → 12". E gasta 1 ponto.
- A prévia é calculada aplicando o ponto a uma cópia da ficha. Por isso nunca diverge do efeito real.

- **Dano, defesa e crítico (pedido 14):** cada golpe do personagem que acerta passa por FOR (só corpo a corpo), pelo Reforço de Ki (quando ativo) e por uma rolagem de crítico. O crítico multiplica o dano por 1,5. Cada golpe recebido perde a fração de CON. O prólogo não tem ficha: lá não há FOR, crítico nem defesa de CON. O código é `src/Combat/DamageRules.cs`.
- **Vida do inimigo em números:** a barra do animal focado (Espaço) e a do lutador travado no Vale mostram "atual/máximo" dentro da barra, por exemplo "6/6", "4,7/6". Barra e números descem juntos.
- **Números de dano (Modo de assistência):** em Esc → Modo de assistência → "Mostrar números de dano" (desligado por padrão, salvo nas preferências), cada golpe que tira Vida mostra o valor subindo do alvo. O crítico aparece maior e dourado, com "!", e a primeira vez com a palavra "crítico". O dano recebido aparece em vermelho com sinal de menos sobre o personagem. O código é `src/Game/CombatText.cs`.

### 3.3 Vigor e Ki
- **Vigor** (barra ocre): o passo gasta 12, o corte gasta 3. Sem vigor, a ação não sai e aparece "Sem fôlego".
  - Volta sozinho, a 14/s × 0,6 = 8,4/s (pedido 2026-12-02: mais devagar), depois de 0,6 s sem gastar.
  - Carne assada devolve vigor na hora.
- **Ki** (barra verde-água, no estilo do protótipo): volta a 0,5/s, e meditar enche.
  - **Uso nesta entrega:** K numa carcaça esfola com Ki. Com Esfolar Iniciante ou acima e 15 de Ki, o material sai um grau acima.
  - Com Esfolar Mestre, K nas presas do javali faz a **extração espiritual** (Presa Espiritual).

#### 3.3.1 Recuperação do corpo (pedido do criador 2026-12-02, "vitais")

> "vida e ki podem se regenerar com tempo consumindo o vigor enquanto vida ou ki estiverem baixos; vigor regenera mais devagar."

- **Vida baixa** (abaixo de `life_low` = 50% do máximo): a Vida volta sozinha, `life_per_second` = 0,25/s, pagando `vigor_per_life` = 6 de Vigor por ponto.
- **Ki baixo** (abaixo de `ki_low` = 50%): o Ki volta `ki_per_second` = 3/s, pagando `vigor_per_ki` = 0,5 de Vigor por ponto. A recuperação livre antiga do Ki (`base.ki_regen`, 0,5/s) continua, multiplicada por `ki_free_regen_mult` (1 = como antes; 0 = o Ki só volta pagando Vigor ou meditando).
- **Para** no limite em que começou (ou em `stop_at`, se for maior: aí começa abaixo do limite e segue até `stop_at`), quando o Vigor acaba, com o personagem desmaiado, e por `delay_after_hit` = 5 s depois de cada golpe recebido.
- **Ordem:** a Vida é paga primeiro; o Ki usa o Vigor que sobrar no mesmo instante. O gasto da recuperação não reinicia a espera do Vigor (`vigor_regen_delay`), então o Vigor continua voltando enquanto paga.
- **Veneno (T08b):** com veneno o Ki não volta, nem o livre nem o pago com Vigor. A Vida continua podendo voltar (o veneno tem o seu piso próprio).
- **Vigor mais lento:** a recuperação do Vigor em vigor (base com CON) é multiplicada por `vigor_regen_mult` = 0,6. A ficha (C) já mostra o valor com o multiplicador.
- **HUD:** enquanto a Vida se recupera, o trecho verde depois da barra de Vida (o mesmo da erva) mostra quanto ainda volta com o Vigor que há, e o texto ganha "+".
- **Onde vale:** só na Planície (e nas cavernas, que são a mesma cena). O Vale e os campos de teste não ligam a recuperação.
- Código: `src/Progression/RecoveryRules.cs` (contas puras e `RecoveryData`), `Player.UpdateRecovery`.

### 3.4 Proficiências (ofícios) — T20, decisões do criador de 2026-12-02

**Curva.** Cada ofício tem nível de 1 a 50. A prática do nível L ao L+1 é `round(10 × 1,07^(L−1))`: 10 no nível 1, 18 no 10, 51 no 25, 140 no 40, 257 no 49. Os graus são marcos: **Iniciante no nível 10** (119 de prática), **Adepto no 25** (582), **Mestre no 40** (1855); o nível 50 pede 3787. Todos os ofícios, inclusive os quatro antigos, usam a mesma curva. Dados: `plains_progression.json → skill_curve`.

**Ofícios.** Esfolar, Preparo de Caça, Erboristeria, Rastreamento, **Lenhador**, **Minerador** e **Fabricação**. **Alquimista** existe nos dados com `hidden: true` e não aparece na ficha até as poções.

**De onde vem a prática** (`skill_practice`):
- **Lenhador e Minerador:** cada golpe conta o trabalho que tirou de verdade (`per_work` 1 por unidade), limitado ao que faltava no alvo. Um veio minerado pela metade guarda o trabalho feito (WorldState), e terminar depois só conta o resto. Ao derrubar ou esgotar, +4 (`finish_bonus`). Ferramenta melhor e Reforço de Ki terminam antes, com o mesmo total por árvore ou veio. Golpe sem trabalho (ferramenta errada, toco, ar, pedra sem veio) dá zero. A família do elemento escolhe o ofício (`by_family`: árvore e bambu → Lenhador, rocha → Minerador).
- **Fabricação:** cada receita feita na bancada dá +1 por ingrediente gasto e +2 por peça pronta (`craft_per_input`, `craft_per_piece`). O lote é o da receita (não há fabricação em lote além disso). Equipar a peça e usar os bolsos G e H não contam.
- **Ofícios antigos:** +10 por coisa nova (`per_key`; a chave registra a carcaça, a parte, a planta ou a trilha, e reabrir não conta). Assar carne dá +3 por peça ao Preparo de Caça (`cook_per_piece`, sem chave: cada carne é nova).
- **Variedade:** +10 uma vez por identidade nova em cada ofício (`variety_bonus`). A identidade é a espécie do elemento (`species` no JSON: pinheiro, salgueiro, bambu, ferro, quartzo…; as variantes contam como a mesma), o animal da carcaça ou da trilha, a planta, a carne assada ou a peça fabricada (`discovery` da receita; vazio = o item que sai).
- A prática tem casas decimais. A ficha mostra uma casa ("3,5/10").

**Quanto custa cada marco** (hipóteses: recurso comum, ferramenta qualquer, um bônus de variedade de +10 contado uma vez):

| Marco | Prática | Pinheiros (6 + 4) | Salgueiros (5 + 4) | Rochas de ferro (7 + 4) | Veios grandes de ferro (11 + 4) | Peças (~5 cada, 11 identidades) | Carcaças esfoladas (10) |
|---|---|---|---|---|---|---|---|
| Nível 10 · Iniciante | 119 | 11 | 13 | 10 | 8 | 8 | 10 |
| Nível 25 · Adepto | 582 | 58 | 64 | 52 | 39 | 95 | 57 |
| Nível 40 · Mestre | 1855 | 185 | 205 | 168 | 123 | 349 | 184 |
| Nível 50 | 3787 | 378 | 420 | 344 | 252 | 736 | 377 |

Variar acelera: o primeiro pinheiro, o primeiro salgueiro e o primeiro bambu dão +10 cada ao Lenhador; cada minério novo dá +10 ao Minerador.

**Benefícios por grau** (texto e números em dados, `skills.<id>.benefits`; o código lê o grau 0–3 como antes):

| Grau | Esfolar | Preparo de Caça | Erboristeria | Rastreamento | Lenhador | Minerador | Fabricação |
|---|---|---|---|---|---|---|---|
| 0 Bruto | Pele Rasgada / Couro Rasgado (só para tiras) | 1 carne; a carne assada recupera o vigor base | erva amassada (cura 3) | animal e direção | o que a árvore tem | o que o veio tem | as receitas conhecidas |
| 1 Iniciante | Pele Comum / Couro Comum; com Ki, um grau acima | +25% de vigor ao assar; ossos dos animais grandes | cortada no talo (cura 4) | distância; as 3 próximas pegadas brilham | +5% de chance de resina, casca ou broto | +5% de chance de achado | conserto rende +25% (T18b) |
| 2 Adepto | Pele Fina / Couro Grosso (intactos) | 2 carnes; +50% | bem colhida (cura 5) | revela o nível do animal | +1 tora (ou vara de bambu) | +1 minério | peça nova +20% de máximo; conserto +25% |
| 3 Mestre | extração espiritual com Ki (Presa Espiritual) | 2 carnes; +75% | seiva viva (cura 6, mais rápido) | a trilha inteira à frente fica brilhando | +1 tora e +10% de chance | +1 minério e +10% de chance | peça nova +40% de máximo; conserto +50% |

T18b (decisões do criador, 2026-12-02): a Fabricação segue a **Regra 1** da prancha. Os números ficam em
`assets/data/equipamento/_regras.json` → `durability.repair_bonus_by_grade` e `max_bonus_by_grade`. Consertar dá +1 de
Fabricação por material gasto; uma peça cheia não se conserta e não dá prática. Os bônus de **Lenhador e Minerador** acima
foram **aprovados como estão**. Detalhes em [durabilidade.md](durabilidade.md).

O +1 vai para o material principal do elemento (a última entrada de `drops`: a tora, o minério). A chance soma ao bônus do elemento e respeita o teto (`cap`) dele (`extra_yield`, `bonus_chance`).

**XP do personagem.** Só nos marcos: Iniciante +10, Adepto +25, Mestre +50 (`xp.skill_milestone`). A XP passa por `GainXp`. Na trava do reino (T13, nível 10) vai para a reserva como qualquer XP. **Os ofícios não param na trava:** a prática e os níveis de ofício continuam subindo. Cortar árvores e fabricar mantêm a XP que já tinham (`xp` de cada elemento, `first_craft`).

**Jornadas antigas.** O grau que a jornada tinha (pelos limiares antigos, `skills.<id>.thresholds`) vira o nível do marco, com a barra no começo: Iniciante → 10, Adepto → 25, Mestre → 40. Assim todos os benefícios continuam, inclusive a extração espiritual do Mestre. Um Bruto guarda a prática antiga × 10, abaixo do Iniciante. As chaves antigas continuam valendo (nada já praticado conta de novo). A jornada passa a gravar `skill_practice`, `skill_variety` e `skill_last`. O campo `practice` antigo continua escrito, arredondado.

**Na ficha (C).** Abaixo dos atributos fica uma linha compacta por ofício: nome, grau, nível, barra desenhada e prática atual/necessária do nível ("3,5/10"; "máximo" no 50). As colunas são medidas com a fonte em uso, para caber "Preparo de Caça" e "Rastreamento". W/S ou o mouse selecionam a linha. A caixa da direita mostra o grau e o nível, o benefício de agora, o próximo marco (nível, grau, quanto falta e o benefício) e o último ganho, com o motivo (por exemplo "+1 de prática: golpe em Pinheiro (3/6 do trabalho)"). Antes do primeiro ganho, mostra como o ofício sobe. A ficha tem 600 px de largura, e o reino fica sob a caixa da direita.

- **Carcaças:** cada parte é controlada separadamente. Coelho: pele e carne. Javali: couro, Carne Rija e presas (o que o brief prevê). Uma carcaça usada pela metade volta só com o que falta.

### 3.5 Rastreamento: trilhas
- O coelho e o javali garantidos do início sempre deixam uma trilha que começa dentro da clareira. Os outros deixam trilha com `trail_chance` (60%), de 4 a 7 tiles.
- As pegadas são espaçadas a 22 px e apontam para o animal. Pata para o coelho, casco para o javali.
- E numa pegada examina:

  > "Pegadas pequenas, de coelho. Seguem para o noroeste."
  - com Iniciante, a distância;
  - com Adepto, o nível do animal.

### 3.6 Níveis das criaturas
- **Coelho:** níveis 1–2. **Javali:** níveis 3–5. O nível é fixo pela semente e pelo id do animal.
- **Efeito mensurável por nível acima do mínimo:**
  - coelho: +12% de audição e +8% de velocidade de corrida;
  - javali: +1 acerto de vida, +6% de velocidade de investida e +0,5 de dano (arredondado para baixo).
- **XP:** a caça vale `× clamp(1 + 0,15 × (nível da criatura − nível do personagem), 0,4, 1,6)`.
- **O que o jogador aprende não muda com o nível:** o congelamento do coelho antes de fugir, o aviso de 0,8 s e a recomposição de 1 s do javali.
- **Espaço** foca o animal mais próximo a até 170 px: "Javali da Mata · Nv 4 · Territorial", com a barra de vida dele.

### 3.7 Materiais
- **Fogueira** (leste da clareira) e as **fogueiras montadas** (T19, `design/gdd/acampamento.md`): E abre a lista do que dá
  para cozinhar ali, com "tenho X de Y", o efeito com os seus números de agora e a prática. As receitas "na fogueira" só
  ficam ativas a até `cook_radius` px de uma fogueira **acesa** (`acampamento.json`).
  - Preparos da T19: Caldo de Ossos (Vida, Preparo de Caça), Chá de Erva de Água (Ki, Erboristeria), Infusão Amarga
    (veneno, Erboristeria). Kit da fogueira, Gorro de Pele e Colete de Couro de Lobo contam Fabricação (a agulha se gasta).
  - Carne Macia Assada: +25 de vigor. Carne Rija Assada: +40.
  - Somam +25% de vigor por grau de Preparo.
- **Receitas:**
  - Tira de Amarração ×2: 1 Pele Rasgada (ou ×3 de 1 Couro Rasgado);
  - Bolsa Simples: 1 Pele Comum + 2 Tiras (ou 1 Couro Comum + 1 Tira).
- **Bolsa Simples:** com ela, **H** usa a melhor erva sem abrir o inventário.
- O inventário mostra os ingredientes, o resultado e o efeito de cada receita. A fabricação consome a quantidade certa, uma vez.

### 3.8 Meditar e Continuar
- **Esteira de palha** (nordeste da clareira): E medita.
  - Enche o Ki e o vigor.
  - Marca o ponto onde se desperta depois de desmaiar ou de usar Continuar.
  - Grava a jornada em `user://jornada_planicie.json` (formato 1) e a lê de volta. Só confirma se a leitura bater.
  - Não medita com um javali avisando ou investindo por perto.
- **O que a gravação guarda:**
  - semente e ponto de meditação;
  - objetos coletados;
  - animais mortos, com a posição da carcaça, e partes tiradas;
  - trilhas examinadas;
  - inventário em ordem e equipamento;
  - Vida, vigor e Ki;
  - nível, XP, pontos e atributos;
  - prática e chaves de prática;
  - receitas já feitas.
- **Título:**
  - **Continuar** aparece em destaque, com a data, o nível e a semente.
  - **Novo jogo** pede confirmação: "Não, manter a jornada" vem marcado.
  - Uma gravação danificada mostra um aviso, e o jogo começa normalmente.

## 4. Formulas

| Fórmula | Definição | Exemplo |
|---|---|---|
| XP para o próximo nível | `round(20 · 1,5^(L−1))` | L1→2: 20; L2→3: 30; L3→4: 45 |
| XP da caça | `round(base_espécie · nível · clamp(1 + 0,15·(nc − np), 0,4, 1,6))` | Coelho Nv 1, personagem Nv 1: 6 · 1 · 1 = 6. Javali Nv 4, personagem Nv 1: 9 · 4 · 1,45 = 52 |
| Vida máxima | `10 + 2·VIT` | VIT 1 → 12 |
| Potência medicinal | `1 + 0,12·INT` | INT 1: erva comum 4 → 4,48 |
| Vigor máximo / recuperação | `50 + 10·CON` / `14·(1 + 0,1·CON)·vigor_regen_mult` por s | CON 1 → 60 e 15,4 × 0,6 = 9,24/s |
| Recuperação da Vida (por s) | `ganho = min(life_per_second·dt, stop·VidaMax − Vida, Vigor / vigor_per_life)`; custo = `ganho · vigor_per_life`; corre se `Vida < life_low·VidaMax` | Vida 3/10, Vigor 50: +0,25/s por 1,5 de Vigor/s; de 3 a 5 leva 8 s e custa 12 de Vigor |
| Recuperação do Ki (por s) | o mesmo com `ki_low`, `ki_per_second`, `vigor_per_ki`; mais `ki_regen · ki_free_regen_mult` livre | Ki 20/100: +3/s pagos (1,5 de Vigor/s) + 0,5/s livre; de 20 a 50 em cerca de 8,6 s |
| Dano corpo a corpo dado | `base · reforço · (1 + 0,06·FOR) · (crítico ? 1,5 : 1)`; `reforço` = 1,1 durante o Reforço de Ki | Faca (1) com FOR 5: 1,3; crítico: 1,95 |
| Dano de Ki dado | `base · (crítico ? 1,5 : 1)` | Disparo pleno (3): 3; crítico: 4,5 |
| Chance de crítico | `min(0,40, 0,05 + 0,01·SOR)`; crítico quando a rolagem em [0, 1) é menor | SOR 5 → 10% |
| Dano recebido | `dano · (1 − min(0,45, 0,03·CON))` | Golpe de 4 com CON 5: 3,4 |
| AGI | `1 + min(0,4, 0,04·AGI)` velocidade; `1 + min(0,4, 0,05·AGI)` passo; `1 − min(0,4, 0,05·AGI)` recuperação | AGI 1 → 109,2 px/s |
| Chance secundária | `min(0,9, 0,10 + 0,05·SOR)`; o sorteio é fixo por (semente, id) | SOR 1 → 15%. Mais SOR só acrescenta objetos que dão o secundário |
| Ki máximo | `100 + 15·KI` | KI 1 → 115 |
| Nível de ofício (T20) | prática do nível L ao L+1 = round(10 × 1,07^(L−1)); grau = marcos atingidos em 10 / 25 / 40 | 119 de prática: nível 10, Iniciante |
| Vigor da carne assada | `vigor_do_item · (1 + 0,25·Preparo)` | Carne Macia com Preparo 1: 31 |
| Nível da criatura | `min + floor(sorteio(semente, "lvl:"+id) · (max − min + 1))` | javalis da semente 20261126: Nv 3–5 |

## 5. Edge Cases

- **Reabrir uma carcaça vazia ou reexaminar uma trilha:** nada acontece (sem item, prática ou XP), só o texto da pegada.
- **K com Esfolar Bruto:** a pele sai rasgada e aparece o aviso de que ainda não sabe guiar o Ki. K sem Ki suficiente: material normal, sem gasto.
- **K nas presas abaixo de Mestre:** presas comuns e aviso.
- **Carcaça usada pela metade e gravada:** ao continuar, volta só com a parte que falta.
- **Animal morto depois da gravação:** fechar sem meditar perde esse progresso. O jogo retoma a última meditação.
- **Usar erva com a Vida cheia ou carne com o vigor cheio:** recusado.
- **Gastar ponto sem pontos:** recusado.
- **VIT com a Vida pela metade:** a Vida sobe junto com o máximo (+2).
- **Vida e Ki baixos ao mesmo tempo com pouco Vigor:** a Vida leva o Vigor primeiro; o Ki espera o que sobrar.
- **Golpe durante a recuperação:** ela para por `delay_after_hit` e recomeça sozinha, se ainda estiver abaixo do limite.
- **Vigor zerado:** nada volta pelo corpo até o Vigor voltar (8,4/s base).
- **Desmaio:** acorda na esteira, ou no despertar se ainda não meditou, com Vida e vigor cheios.
- **Gravação danificada:** aviso no título e jogo novo.
- **Novo jogo com jornada salva:** só apaga depois de "Sim, começar de novo".
- **Fogueira longe:** as receitas de assar aparecem desativadas no inventário, com "na fogueira".
- **H sem bolsa:** explica que é preciso fabricar a Bolsa Simples. H sem ervas: "a bolsa está sem ervas".

## 6. Dependencies

- **Depende de:**
  - `plains-first-stretch.md` (mundo por semente, faca, coelho, javali, ervas);
  - `src/Player` (vigor, multiplicadores, Vida máxima ajustável);
  - mapa de entradas (`sheet` C, `heal` H; `ki` K e `lock` Espaço já existiam).
- **Usado por (próximas entregas):** saída para o Vale, espada no posto de vigia, outras espécies, Coelho Lunar (extração espiritual compatível), fogueira e meditação no Vale.
- **Retrocompatibilidade:** o `plains-first-stretch.md` passa a depender deste documento para coleta, carcaças e HUD.

## 7. Tuning Knobs

Tudo está em `assets/data/plains/plains_progression.json`, com o esquema no bloco `_doc`. Itens e receitas ficam em `plains_items.json`; as trilhas, em `plains_worldgen.json` (`trail_*`).

| Ajuste | Faixa segura | O que muda |
|---|---|---|
| `xp_base` | 15–30 | Ritmo do primeiro nível. Com 20, o percurso normal (faca, pista, coelho, carne assada, tiras) chega ao nível 2 |
| `xp_growth` | 1,3–1,7 | Ritmo dos níveis seguintes |
| `per_point.*` | metade a dobro dos valores atuais | Força de cada atributo. AGI tem teto em `agi_cap` |
| `per_point.for_melee_damage` | 0,03–0,10 | Quanto cada FOR soma ao dano corpo a corpo |
| `per_point.con_damage_reduction` / `con_reduction_cap` | 0,01–0,05 / 0,30–0,60 | Defesa de CON e o seu teto (acima de 0,6 os golpes quase não doem) |
| `base.crit_chance` / `per_point.sor_crit_chance` / `crit_cap` | 0–0,10 / 0,005–0,02 / 0,25–0,50 | Frequência do crítico |
| `base.crit_multiplier` | 1,25–2,0 | Força do crítico |
| `base.step_vigor_cost` | 8–18 | Com 50 de vigor, cerca de 4 passos seguidos |
| `base.ki_preserve_cost` | 10–30 | Quantas esfolas com Ki por meditação |
| `recovery.life_low` / `ki_low` / `stop_at` | 0,2–0,8 / 0,2–0,8 / 0 ou acima do limite | Quando o corpo começa e para de se recuperar |
| `recovery.life_per_second` / `ki_per_second` | 0,1–1 / 1–10 | Velocidade da recuperação |
| `recovery.vigor_per_life` / `vigor_per_ki` | 2–15 / 0,2–2 | Preço em Vigor de cada ponto |
| `recovery.delay_after_hit` | 2–10 | Quanto tempo o combate impede a recuperação |
| `recovery.vigor_regen_mult` | 0,4–1 | Lentidão do Vigor (1 = como antes do pedido 2026-12-02) |
| `recovery.ki_free_regen_mult` | 0–1 | 0 faz o Ki depender só do Vigor e da meditação |
| `recovery.enabled` | true/false | Liga ou desliga a recuperação paga com Vigor |
| `skill_curve` | base > 0, growth ≥ 1, grade_levels crescentes ≤ max_level | Ritmo dos ofícios e onde ficam os graus (T20) |
| `skill_practice` | ≥ 0 | Prática por trabalho, ao terminar, por variedade, por chave, por carne assada, por ingrediente e por peça (T20) |
| `skills.*.benefits`, `extra_yield`, `bonus_chance`, `hidden` | 4 entradas por grau | O que cada grau dá; Alquimista escondido (T20) |
| `skills.*.thresholds` | crescentes | Só para converter jornadas de antes da T20 |
| `creatures.*` | — | Faixas de nível e força por nível. Não mexem nos tempos de aviso |

## 8. Acceptance Criteria

1. Jornada nova: nível 1, mãos vazias, Vida, vigor e Ki cheios, e o HUD mostra quanto falta para o próximo nível.
2. A primeira pegada da clareira diz o animal e a direção, e dá Rastreamento e XP uma vez. Seguindo as pegadas a pé, chega-se à toca.
3. Espaço mostra o nome, o nível e o temperamento do animal.
4. Esfolar 0 dá Pele Rasgada e sobe para 1. A caça seguinte dá Pele Comum. K com Ki dá Pele Fina e gasta 15 de Ki.
5. O javali dá couro (pelo grau de Esfolar), Carne Rija e presas, cada um uma vez.
6. A carne assada na fogueira recupera o vigor gasto nos passos. As tiras e a bolsa consomem os materiais uma vez. H usa a erva da bolsa.
7. O primeiro nível dá 2 pontos. A ficha mostra a mudança antes de gastar, e cada atributo muda o número prometido; AGI é medida na velocidade real.
8a. FOR, CON e crítico (pedido 14): com FOR 5 o corte da faca tira 1,3; com a rolagem de crítico fixa em 0 tira 1,95 e o número aparece com "!"; com CON 5 um golpe de 4 tira 3,4. A barra do animal focado mostra "atual/máximo" e desce junto com o número. Com "Mostrar números de dano" desligado nenhum número aparece. Uma jornada de antes do FOR carrega com FOR 0. (`tests/integration/AtributosCheck.cs`, `tests/unit/Plains/DamageRulesTests.cs`)
8. Meditar grava. Depois de fechar e abrir: Continuar no título restaura a semente, o lugar, o inventário, o nível, os pontos, os atributos, as proficiências, a Vida, o Ki e o vigor. Carcaças usadas não voltam, coletas não voltam e gravar de novo não multiplica nada.
9. Recuperação do corpo (pedido 2026-12-02): com Vida 3/10, Vigor cheio e sem golpes por 5 s, a Vida sobe 0,25/s até 5/10 e o Vigor cai 6 por ponto (menos o que volta sozinho); com Vida 6/10 nada acontece. Com Ki 20/100 o Ki sobe 3,5/s até 50. Com veneno o Ki não sobe. Com Vigor 0 nada sobe. Um golpe pausa tudo por 5 s. A recuperação do Vigor na ficha mostra 8,4/s com CON 0.
