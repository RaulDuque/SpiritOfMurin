# Fauna: sono e período de atividade (T13)

*Criado em 2026-12-02. Dados: `assets/data/plains/plains_fauna.json` → `sono`. Regras: `src/Creatures/SleepRules.cs`.
Desenho comum (respiração, olho fechado, "z"): `src/Elements/Fauna/SonoArt.cs`.*

## 1. Visão geral

Cada espécie tem um período de atividade (`diurno`, `noturno`, `crepuscular` ou `sempre`). Ao anoitecer, o animal
diurno que está calmo vai até o abrigo dele, deita, fecha os olhos e dorme. Ao amanhecer, ele acorda calmo e volta à
rotina. Dá para distinguir um animal dormindo de um parado: ele fica enrolado ou deitado, com o olho fechado (um traço no
lugar do ponto), respira devagar e, de vez em quando, sobe um "z" pequeno e fraco.

## 2. Regras

- **Indo para o abrigo:** o animal continua acordado no caminho. Se ouvir você, reage como de dia.
- **Dormindo:** ele não pasta nem anda. Acorda com uma ameaça real: um golpe, você dentro do raio de despertar (que muda
  conforme você está parado, agachado, andando ou correndo/golpeando) ou um predador por perto (lobo ou raposa caçando).
  Acordado por uma ameaça, ele reage como reagiria acordado.
- **Primeiros segundos no abrigo** (`settle_seconds`): o animal está deitado, mas de olho aberto. Depois disso, dorme.
- **Bloco carregado à noite:** o animal nasce no lugar de sempre, que fica junto ao abrigo, e deita logo. Nenhum estado
  novo vai para o save. O sono sai só da hora, da semente e do id. Por isso, descarregar e recarregar um bloco não
  duplica bandos nem ressuscita presas: os mortos continuam lidos do `WorldState`, como antes.
- **Diferença entre indivíduos:** cada animal vai dormir e acorda até `spread_hours` depois do horário da espécie. O
  atraso é fixo pela semente, não é sorteado a cada carga.
- **Virada da hora no meio de uma ação** (resultado escolhido): a ação termina primeiro. Uma fuga do coelho acaba na toca;
  quando o tempo de esconderijo termina, ele sai, deita na boca da toca e dorme. A investida do javali termina com a
  recuperação e a volta ao lamaçal, e só então ele dorme. Os patos assustados na água voltam para a margem quando se
  acalmam e dormem lá. Se o bando levantou voo, a migração já começou e termina como antes, no outro lago, até a manhã
  seguinte (`PlainsGame.Ducks`). O faisão segue a ficha dele: termina o voo e só volta ao chão no dia seguinte.

## 3. Tabela

| Espécie | Período | Abrigo | Acorda quando |
|---|---|---|---|
| Coelho de Campo | diurno, 20h30–5h30 | boca da própria toca, enrolado | golpe, você perto, raposa caçando ou lobo; acorda e mergulha na toca |
| Coelho Lunar | sempre (não dorme) | — | fauna-raros.md: mais ativo ao entardecer e à noite |
| Javali da Mata e Casca-de-Ferro | diurno, 21h–5h30 | o próprio lamaçal, deitado de barriga | golpe ou você perto: raspa o casco e investe; lobo: levanta e fica atento |
| Pato | diurno, horas do `plains_pato.json` | caniço da margem (o lugar de descanso do bando), cabeça sobre o dorso | você perto: alarme e água, sem a pausa do pato atento; golpe: voo e migração; lobo: alarme e água |
| Cervo | diurno, horas do `plains_cervo.json` | a manada deita junta onde está | sem mudança na percepção (ficha do cervo) |
| Raposa Ruiva e Prateada | crepuscular | já dormia enrolada na toca | sem mudança (fauna-raposa.md) |
| Faisão | diurno | dorme nas árvores e não aparece | sem mudança (fauna-faisao.md) |
| Falcão | diurno | poleiro distante, não aparece | sem mudança (fauna-falcao.md) |
| Tartaruga | diurno | no riacho | sem mudança (fauna-vibora-tartaruga.md) |
| Víbora | diurno | sob a pedra | sem mudança |
| Gafanhoto | diurno | o tufo, quase sem reagir | sem mudança (fauna-gafanhoto-louva.md) |
| Lobo | noturno | — | sem mudança: caça à noite no território (fauna-lobo.md) |
| Fauna das cavernas | sempre | — | o subterrâneo ignora a luz do dia |

**Mudança na ficha do pato:** antes, "à noite o bando não aparece na margem". Agora, o bando dorme visível no caniço da
margem, como o criador pediu na T13 (juncos como abrigo). Para voltar ao comportamento antigo, apague a linha `pato` de
`sono.especies`.

## 4. Campos (`sono`)

`enabled`, `settle_seconds` e `especies.<id>` com: `activity`, `sleep_from`, `wake_at`, `spread_hours`,
`shelter_distance`, `shelter_search`, `wake_still`, `wake_sneak`, `wake_walk`, `wake_loud`, `wake_predator`,
`breath_seconds`, `zzz`, `sentinel` e `nota`. O `_doc` do arquivo explica cada um. Uma variante sem linha própria usa a
linha da espécie.

## 5. Critérios de aceitação

1. À noite, o coelho dorme enrolado na boca da toca, de olho fechado e respirando. Andando perto, você o acorda e ele
   mergulha na toca. Agachado, você chega mais perto antes de acordá-lo.
2. À noite, o javali dorme deitado no lamaçal. Um golpe ou você chegando perto faz ele raspar o casco e investir.
3. À noite, os patos dormem na margem, no caniço. Chegando perto, você ouve o alarme e eles vão para a água.
4. No mapa de testes, sem relógio, ninguém dorme.
5. Recarregar um bloco à noite não muda quem está vivo nem quantos animais existem.

## 6. Pendências

- O cervo não tem pose de sono nova. Ele continua com a pose "deitado" de cabeça erguida que já existia, e a linha
  `cervo` (`sentinel`, `breath_seconds`) está nos dados, mas o código ainda não a lê.
- `shelter_search` ainda não é usado: o coelho, o javali e o pato têm um abrigo fixo (toca, lamaçal, caniço).
