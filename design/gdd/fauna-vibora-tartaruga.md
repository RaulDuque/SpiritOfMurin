# Fauna — Víbora da Grama e Tartaruga de Riacho (T08b)

## 11E.7 · revisão visual

Espinha agora reamostra por comprimento de arco e usa distância acumulada para a onda, mantendo o bote vinculado à fase do cérebro. As medidas do JSON alimentam o perfil visual ampliado. Casco e pernas usam duas linhas de placas, quatro apoios e uma extensão progressiva ao espiar. Preservar os 70° para cada lado da frente, redução de 90% apenas com casco fechado, colheita, veneno e espólios. Validar em movimento antes do aceite final.

*Criado em 2026-11-28 com a T08b. É a fonte única das decisões das duas espécies; a T08
(`user-docs/tasks/T08-fauna-expandida-chefes.md`) aponta para cá. Prancha aprovada:
`user-docs/relatorios/2026-11-28-t08b-prancha-vibora-tartaruga.html`. Valores em `assets/data/plains/plains_vibora.json` e
`assets/data/plains/plains_tartaruga.json`.*

## 1. Overview

Dois encontros no riacho que já existe, que se distinguem só de olhar.
- **A Víbora da Grama** toma sol numa **pedra quente** da margem. Quando percebe o jogador, o **capim mexe**, ela se
  **enrola em S** (o aviso) e dá um **bote curto** em linha reta. Quem sai da linha escapa, e a **volta dela à pedra** é a
  abertura. A mordida envenena, e o veneno drena **Vida e Ki** até a **Raiz Amarga** neutralizá-lo.
- **A Tartaruga de Riacho** anda devagar na **margem úmida**. Ameaçada, **recolhe-se no casco**, e o casco fechado
  segura quase todo o golpe de frente. Depois de esperar quieta, ela **espia**: o pescoço sai, o casco abre, e o golpe
  entra inteiro. A variante **Musgo-Antigo** carrega uma erva espiritual, que se colhe **com calma**, sem matá-la.

## 2. Player Fantasy

- **Víbora:** "o capim mexeu: tem víbora. Se eu sair da linha do bote, ganho a volta dela inteira para golpear."
- **Tartaruga:** "não adianta bater no casco fechado de frente: espero ela espiar, ou vou pelo lado. Ou chego
  agachado e levo a erva sem machucar ninguém."

## 3. Detailed Rules

### 3.1 Onde e quando

- **Víbora:** numa pedra quente (`viperstone`) em ladrilho vazio da **margem** ou do **capim a até 2,5 ladrilhos da
  margem**, as Pedras do Riacho (`viper_stone_chance`), a pelo menos `viper_min_start_tiles` (8) do lugar onde o jogador
  acorda. Assim não há veneno ao lado da clareira.
  - Há uma garantida a **12 ladrilhos ao norte do início**, na margem oeste (um ladrilho fixo novo).
  - Fica na pedra das `day_from` às `day_to` horas. Fora disso, esconde-se sob a pedra: não aparece e não morde.
  - Perto do meio-dia (`noon_from`–`noon_to`) percebe de mais longe (`noon_alert_mult`).
- **Tartaruga:** num ladrilho vazio da **margem** (`turtle_chance`).
  - Há uma garantida a **9 ladrilhos ao sul do início**, na margem oeste (um ladrilho fixo novo).
  - Anda pela margem das `day_from` às `day_to` horas, sem entrar na água funda. À noite fica no riacho.
  - A integração com lagos fica para a T09.

### 3.2 Víbora: sinal → ação → abertura

1. **Percepção:** pela distância e pelo jeito de andar (`alert_still`, `alert_sneak`, `alert_walk`, `alert_loud`).
2. **O capim mexe** por `stir_seconds`. Os tufos em volta da pedra balançam e a língua aparece.
3. **Enrolada em S** por `warn_seconds`: é o aviso. Durante `track_fraction` do aviso, a cabeça segue o jogador.
   Depois, a linha do bote fica fixa.
4. **Bote:** se o jogador estiver a até `strike_trigger` no fim do aviso, a cabeça dispara pela linha.
   - O corpo avança `strike_lunge`, e a cabeça alcança `curve.alcance`, em `strike_seconds`.
   - A mordida acerta quem estiver a até `bite_radius` da linha e tira `bite_damage` Vida, antes do CON.
   - Uma esquiva (o passo de evasão) anula a mordida.
   - Se o jogador estiver mais longe, ela continua enrolada, vigiando, e relaxa depois de `calm_seconds` sem ninguém por perto.
5. **Volta à pedra:** a `return_speed`, durante pelo menos `recover_seconds`. **É a abertura**: ela não reage.
   - Na pedra, descansa `rest_seconds` antes de poder se alarmar de novo.
   - Ela não persegue, e só repete o bote depois de voltar à pedra.
6. **Golpes:** entram em qualquer estado, menos escondida. `health` golpes de força 1 a derrubam.

### 3.3 Veneno (decisão do criador: drena Vida E Ki)

- Cada mordida soma `venom.seconds_per_bite`. Uma nova mordida renova até o teto, `venom.max_seconds`.
- Enquanto dura:
  - drena `health_per_second` de Vida e `ki_per_second` de Ki;
  - **o Ki não se recupera sozinho**. Sem isso, a regeneração de 0,5/s anularia o dreno.
- **É leve:** sozinho, nunca baixa a Vida abaixo de `health_floor`. Só a mordida e os golpes derrubam.
- **Duração visível:** "Veneno N s" ao lado da Vida, uma barra que esvazia, e a barra de Vida verde enquanto ele dura.
- **Raiz Amarga** (`antidote: true`): usada pela bolsa ou pelo atalho, **neutraliza o veneno e ainda cura**
  (`heal_now`, multiplicado pela potência medicinal).
  - A bolsa mostra os dois efeitos.
  - Com veneno, dá para usá-la mesmo com a Vida cheia. Sem veneno e com a Vida cheia, ela não é gasta.
- **Ao desmaiar e voltar à esteira,** o veneno some. O que resta dele é gravado na jornada.

### 3.4 Tartaruga: o casco segue o estado real

1. **Andando:** passo lento (`walk_speed`) em volta do seu lugar (`wander_radius`), com o pescoço para fora.
2. **Ameaça:** jogador a até `threat_*`, conforme o jeito de andar, por pelo menos `react_seconds`.
   - Esse tempo de reação existe para que o barulho do golpe não feche o casco antes de a lâmina chegar.
   - Um golpe a recolhe na hora, **depois** do dano.
3. **Recolhida:** o casco fecha, e a cabeça e as patas somem.
   - Um golpe vindo da frente (até `front_half_angle`) perde `front_reduction` do dano e resvala: faísca, som seco, empurrão leve.
   - De lado ou por trás, entra inteiro.
   - Enquanto o jogador continua perto, a espera recomeça.
4. **Espiando:** depois de `withdraw_seconds` quieta, o pescoço sai em `peek_seconds`. **O casco está aberto**, e o
   golpe entra inteiro (a abertura). Uma nova ameaça a recolhe de novo.
5. **Regra única:** casco fechado ⇔ `Recolhida`. A redução vem do estado do cérebro (`TurtleBrain.ShellClosed`), o
   mesmo que decide o desenho.

### 3.5 Materiais (proficiências que já existem: Esfolar, Preparo de Caça, Erboristeria, Rastreamento)

| Material | De onde | Como, nesta versão |
|---|---|---|
| Pele de Cobra | carcaça da víbora | E com lâmina (**Esfolar**) |
| Glândula de Veneno | carcaça da víbora | E com lâmina (**Preparo de Caça**). **Extração e Alquimia ainda não existem**: fica guardada para elas |
| Glândula de Jade | carcaça da Víbora Jade | no lugar da Glândula de Veneno |
| Carne de Tartaruga | carcaça da tartaruga | E com lâmina (**Preparo de Caça**); assa na fogueira (Carne de Tartaruga Assada, vigor) |
| Carapaça Rachada | carcaça da tartaruga | E à mão |
| Casco Espiritual | carcaça da Musgo-Antigo | no lugar da Carapaça Rachada |
| Erva de Água | Musgo-Antigo viva (colheita calma) ou a carcaça dela, se a erva ainda estiver lá | E à mão (**Erboristeria**, prática) |

Cada parte vem uma vez por animal, guardada no estado do mundo (`parts_taken`). A erva colhida viva conta como a parte
"herb" já tirada, por isso a carcaça depois não a tem.

### 3.6 Colheita calma da erva (decisão do criador: como na prancha)

Chegue **agachado (Shift)**, sem golpear. Se a Musgo-Antigo não se recolher até você ficar a `herb_reach`, aparece
"E · colher a Erva de Água (com calma)".
- Se você chegar andando, ela se recolhe, e o E só diz para esperar.
- A colheita vale uma vez por tartaruga e fica gravada. Depois, ela segue viva, com o musgo e sem a erva.

## 4. Formulas

- `alerta = alert_{jeito} × (noon_alert_mult se noon_from ≤ hora < noon_to)`.
- `veneno_novo = min(max_seconds, veneno_atual + seconds_per_bite)`.
- Por quadro: `Vida −= min(health_per_second × dt, Vida − health_floor)` e `Ki −= min(ki_per_second × dt, Ki)`.
- `dano_tartaruga = dano × (1 − front_reduction)` se `Recolhida` e o golpe vem de até `front_half_angle` da frente.
  Senão, `dano`.
- `raro = FaunaRoll.Roll01(semente, id, 2) < rare_chance`, com a unidade = o **indivíduo** (o id do lugar,
  `viper@x,y` ou `turtle@x,y`).
  - Conferido em 20 000 lugares: 5% ± 1% nas duas sementes.
- `nível = HarvestRules.CreatureLevel(progressão, semente, tipo, id)`: víbora 2–4, tartaruga 1–3.

## 5. Edge Cases

- **Mais de uma mordida durante a invulnerabilidade do golpe:** a mordida não entra, e o veneno não soma.
- **A esquiva (passo):** anula a mordida e o veneno.
- **Víbora enrolada vigiando:** quem se aproxima recebe o bote quase na hora, com a linha fixada a cada novo aviso.
  Para provocar o aviso inteiro, é preciso se afastar até ela relaxar na pedra.
- **Tartaruga de costas para a água:** golpear "por trás" a partir da água não dá, porque nadando não se ataca. O lado
  seco é o caminho.
- **Sair do bloco e voltar:** a víbora abatida volta como carcaça, só com as partes não tiradas, e a pedra fica sem
  víbora. A tartaruga com a erva colhida volta sem a erva.
- **Meditar e continuar:** o veneno restante volta. Os sorteios dos raros não dependem de nada salvo.
- **Jornada antiga:** carrega sem veneno. A víbora e a tartaruga garantidas aparecem.
- **Sementes antigas:** os dois ladrilhos fixos novos trocam o que houvesse neles por sorteio. O resto não muda,
  porque os sorteios novos só usam ladrilhos vazios.

## 6. Dependencies

- **Gerador** (`PlainsGenerator`): `FeatureKind.ViperStone` e `Turtle`, `NearCreek`, `viper_stone_chance`, `turtle_chance`.
- **Mundo** (`PlainsWorld`): `ViperNest`, `MakeTurtle`, `PartsOf(kind, raro)`, `Announce`, carcaças.
- **Jogo** (`PlainsGame.Riacho.cs`): veneno, casco, colheita. `PlainsGame`: golpe direcional (`IDirectionalHit`),
  partes à mão, Raiz Amarga como antídoto.
- **HUD** (`PlainsHud.SetPoison`). **Save** (`SaveData.Poison`). **Itens** (`plains_items.json`, `ItemIcons`).
- **Progressão:** `creatures.viper` e `creatures.turtle`, `hides.viper`, `hunt_per_level`.
- **Depois:** T09 (tartarugas de lago), a Extração e a Alquimia (glândulas), T15 (venda).

## 7. Tuning Knobs

**`plains_vibora.json`**

| Chave | Hoje | Faixa segura | Afeta |
|---|---|---|---|
| `alert_walk` / `alert_sneak` / `alert_still` / `alert_loud` | 64 / 30 / 18 / 84 | still < sneak < walk < loud | o quanto dá para chegar perto |
| `stir_seconds` | 0,35 s | 0,1–1 | o capim mexendo antes do S |
| `warn_seconds` / `track_fraction` | 0,6 s / 0,7 | 0,3–1,2 / 0,4–0,9 | o aviso e a janela para sair da linha |
| `strike_trigger` / `strike_seconds` / `strike_lunge` / `bite_radius` | 36 / 0,2 / 10 / 7 | — | o alcance e a precisão do bote |
| `recover_seconds` / `return_speed` / `rest_seconds` | 1,4 s / 22 / 0,8 s | 0,6–3 | a abertura |
| `venom.seconds_per_bite` / `max_seconds` | 8 / 20 | — | o veneno e o teto |
| `venom.health_per_second` / `ki_per_second` / `health_floor` | 0,12 / 0,6 / 1 | — | o dreno |
| `rare_chance` | 0,05 | 0–1 | Víbora Jade |
| `curve.*` | 22 / 2 / 1,5 / 5 / 6 / 16 / 3 | — | o desenho (comprimento, onda, ondas, altura do S, cabeça, alcance, grossura) |

**`plains_tartaruga.json`**

| Chave | Hoje | Faixa segura | Afeta |
|---|---|---|---|
| `threat_walk` / `threat_sneak` / `threat_still` / `threat_loud` | 56 / 18 / 12 / 80 | sneak < `herb_reach` | quando ela se recolhe; agachado precisa caber na colheita |
| `react_seconds` | 0,3 s | 0,15–0,6 | o tempo para fechar o casco |
| `withdraw_seconds` / `peek_seconds` | 2,5 / 1,2 s | 1–5 / 0,5–2 | a espera e a abertura |
| `front_reduction` / `front_half_angle` | 0,9 / 70° | — | o quanto o casco fechado segura de frente |
| `herb_reach` | 28 px | > `threat_sneak` | a colheita calma |
| `rare_chance` | 0,05 | 0–1 | Musgo-Antigo |
| `shell.*` | 14 / 8 / 3 | — | o desenho do casco |

**`plains_worldgen.json`:** `viper_stone_chance` 0,015, `viper_min_start_tiles` 8 e `turtle_chance` 0,02.

## 8. Acceptance Criteria (`tests/integration/RiachoCheck.cs`, sementes 20261126 e 777)

1. `habitat`: as pedras com víbora ficam na margem ou no capim junto ao riacho, e as tartarugas na margem. De dia
   aparecem, à noite se escondem.
2. `vibora`, a sequência:
   - o capim mexe a cerca de 64 px;
   - S depois de 0,35 s e bote 0,6 s depois, medidos no relógio da víbora;
   - na linha, a mordida envenena e o HUD mostra;
   - fora da linha fixada, ela erra;
   - a volta à pedra é a abertura, e o golpe entra.
3. `vibora`, a carcaça: pele e glândula, uma vez cada.
4. `veneno`:
   - drena Vida e Ki, sem regenerar o Ki;
   - o HUD conta o tempo;
   - a Raiz Amarga pela bolsa neutraliza e cura, com os dois efeitos escritos;
   - nova mordida envenena de novo;
   - renova até 20 s (8 → 12,6 → 17,2 → 20);
   - nunca baixa a Vida abaixo de 1.
5. `tartaruga`:
   - recolhe-se depois do tempo de reação;
   - de frente, o casco fechado resvala (0,2 de 2);
   - de lado, entra inteiro;
   - espia depois de 2,5 s quieta, e o golpe entra inteiro;
   - carne e casco, uma vez cada.
6. `erva`: andando, ela se recolhe e não dá a erva. Agachado, colhe-se uma vez. A carcaça fica sem erva e dá o Casco
   Espiritual.
7. `raro`: cerca de 5% por indivíduo, fixo. A Jade dá a Glândula de Jade.
8. `persiste` → `persiste2`: a carcaça mantém só o que não foi tirado, e o veneno restante volta.
9. `oldsave`: a jornada antiga carrega sem veneno, e o mundo tem as duas espécies.
10. Unidade (`CreekFaunaTests`): aviso, bote e volta; sair da linha; noite, meio-dia e golpes; casco por estado;
    veneno com teto, dreno e cura; raros por indivíduo.
