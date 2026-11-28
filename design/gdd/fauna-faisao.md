# Fauna — Faisão (T08a)

*Criado em 2026-11-28 com a T08a. É a fonte única das decisões do faisão; a T08 (`user-docs/tasks/T08-fauna-expandida-chefes.md`)
aponta para cá. Prancha: `user-docs/relatorios/2026-11-28-t08a-prancha-faisao.html`. Valores em
`assets/data/plains/plains_faisao.json`.*

## 1. Overview

Um bando de 3 a 5 faisões bica o chão aberto dos Campos das Tocas durante o dia. Um sentinela vigia. Quando percebe o
jogador, ergue o pescoço (o sinal); os outros correm dois passos e todos levantam voo para as árvores. No chão, a ave
aceita foco (Espaço) com nome e nível e pode ser caçada: a carcaça dá Penas e Carne de Ave, uma vez cada. Um bando em
cada quatro tem um Faisão Cauda-de-Fogo, de penas vinho-brasa.

## 2. Player Fantasy

"Se eu chegar devagar, vejo o bando inteiro bicando; se pisar forte, o pescoço do vigia sobe e eu tenho um instante." O
jogador aprende a ler as aves como aviso, a se aproximar agachado e a aproveitar o intervalo entre o sinal e o voo.

## 3. Detailed Rules

- **Onde e quando:** um bando garantido nos Campos das Tocas junto ao início (num ladrilho já fixo, as sementes antigas não
  mudam) e outros com sorteio próprio em capim vazio a até 2 ladrilhos do capim com arbustos (`pheasant_flock_chance` em
  `plains_worldgen.json`). Das `day_from` às `day_to` horas no chão; fora disso dormem nas árvores (não aparecem).
- **Percepção:** o sentinela (a primeira ave viva) percebe o jogador pela distância e pelo jeito de andar: parado
  `alert_still`, agachado (Shift) `alert_sneak`, andando `alert_walk`, lutando `alert_loud`.
- **Sequência:** alerta (só o sentinela de pescoço erguido; os outros continuam bicando) por `signal_seconds` → corrida para
  longe do jogador por `run_seconds` a `run_speed` → decolagem (sobe a `flight_height` em `takeoff_seconds`) e voo a
  `flight_speed`, rumo à árvore mais próxima do lado contrário ao jogador → some depois de `flight_seconds`.
- **Golpe:** um golpe em qualquer ave pula o sinal (corrida imediata). `health` golpes de força 1 derrubam a ave.
- **Foco:** a ave no chão (altura ≤ `focus_max_height`) entra no foco com "Faisão · Nv N · Assustadiço". Voando, ou longe
  demais, o foco acaba. Os bandos ambientais do céu (`Birds`) não são nós de criatura e nunca entram no foco.
- **Carcaça:** "penas" (à mão, sem lâmina): `feathers` Penas de Faisão, ou `rare_feathers` Penas de Cauda-de-Fogo;
  "carne" (com lâmina, regra do Preparo de Caça): Carne de Ave. Cada parte uma vez por carcaça, guardada no estado do mundo.
  Carne de Ave assa na fogueira (Carne de Ave Assada, vigor).
- **Variante rara (decisão do criador: cor A, vinho-brasa):** sorteada **por bando** (o lugar dele no mundo, com a semente).
- **Venda das penas:** vinculada à primeira vila (T15).

## 4. Formulas

- `tamanho = flock_min + hash(semente, bando, 1) mod (flock_max − flock_min + 1)`.
- `raro = hash24(semente, bando, 2) / 2^24 < rare_chance`; a ave rara é `hash(semente, bando, 3) mod tamanho`.
  Conferido em 14 641 bandos: 25% ± 2% nas sementes 20261126 e 777.
- `altura(t) = flight_height × clamp(t / takeoff_seconds, 0, 1)`.
- `nível = HarvestRules.CreatureLevel(progressão, semente, "pheasant", id da ave)` entre 1 e 3.

## 5. Edge Cases

- **Sair do bloco e voltar:** o bando é refeito igual (tamanho, raro, posições); as aves abatidas voltam como carcaça (só as
  partes ainda não tiradas); as que voaram voltam inteiras (o bando "pousou de novo").
- **Meditar e continuar:** nada novo é salvo: tamanho e raro vêm do sorteio fixo; os abatidos vêm de `dead`/`parts_taken`.
- **Jornada antiga:** carrega normalmente; o bando garantido aparece.
- **Um corte pega duas aves juntas:** cada uma cai com sua carcaça.
- **Noite com o bando já assustado:** ele termina o voo; só no dia seguinte volta ao chão.

## 6. Dependencies

- **Gerador** (`PlainsGenerator`): `FeatureKind.PheasantFlock`, `NearBushes`.
- **Mundo** (`PlainsWorld`): `Hour`, `Fell`, `PartsOf("pheasant")`, carcaças.
- **Combate e foco** (`PlainsGame`): `OnBlade`, `ToggleFocus`, `TakePart`.
- **Progressão** (`plains_progression.json` → `creatures.pheasant`, `hunt_per_level.pheasant`).
- **Bíblia de arte** §4.3 (a cor do raro fica fora do vermelho-ocre de intenção).
- Depois: T08d (raposa: bando fugindo denuncia o predador), T15 (venda das penas).

## 7. Tuning Knobs (`assets/data/plains/plains_faisao.json`)

| Chave | Hoje | Faixa segura | Afeta |
|---|---|---|---|
| `flock_min` / `flock_max` | 3 / 5 | 2–8 | tamanho do bando |
| `spread` | 42 px | 20–80 | o quanto o bando se espalha |
| `alert_walk` / `alert_sneak` / `alert_still` / `alert_loud` | 92 / 38 / 22 / 130 | sneak < walk < loud | o quanto dá para chegar perto |
| `signal_seconds` | 0,7 s | 0,3–1,5 | a janela entre o sinal e a corrida |
| `run_seconds` / `run_speed` | 0,45 s / 62 px/s | — | "os dois passos" |
| `takeoff_seconds` / `flight_height` / `flight_speed` / `flight_seconds` | 0,35 / 40 / 95 / 2,4 | — | a fuga |
| `health` | 2 | 1–4 | golpes para derrubar |
| `rare_chance` | 0,25 | 0–1 | bandos com Cauda-de-Fogo |
| `feathers` / `rare_feathers` | 2 / 2 | — | penas por carcaça |
| `pheasant_flock_chance` (worldgen) | 0,012 | 0–0,05 | quantos bandos fora do garantido |

## 8. Acceptance Criteria (`tests/integration/FaisaoCheck.cs`, sementes 20261126 e 777)

1. `grupo`: bando de 3–5 nos Campos das Tocas perto do início; de longe continua bicando; à noite não aparece.
2. `fuga`: agachado não assusta; andando, alerta a ~92 px; o sentinela ergue o pescoço enquanto os outros bicam; corrida
   após 0,7 s; decolagem 0,45 s depois; some após 2,4 s de voo.
3. `foco`: os bandos do céu nunca entram no foco; a ave no chão entra com nome e nível; voando ou longe, sai.
4. `caca`: um corte de sabre derruba a ave; penas à mão e carne, uma vez cada; a carcaça não volta.
5. `raro`: sorteio fixo por bando; a carcaça do Cauda-de-Fogo dá as penas raras.
6. `persiste` → `persiste2`: bando e raro iguais ao voltar e ao continuar; a ave abatida fica carcaça.
7. `oldsave`: a jornada antiga carrega e tem o bando.
8. Unidade (`PheasantTests`): sequência e tempos, percepção, noite, golpe, tamanho e taxa do raro.
