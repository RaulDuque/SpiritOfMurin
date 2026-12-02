# Reinos de cultivo e a primeira ruptura (T13)

*Criado em 2026-12-02. Fonte única das decisões da T13. Dados: `assets/data/reinos/reinos.json`. Código:
`src/Progression/Realms.cs`, `src/Progression/PlayerStats.cs` (teto), `src/Plains/PlainsGame.Realm.cs`, a pedra em
`src/Elements/Reinos/PedraInscricaoArt.cs`. A solução da missão, passo a passo, fica só em
`user-docs/relatorios/2026-12-02-t13-reinos-SOLUCAO.md`.*

## 1. Overview

O corpo do espadachim tem um teto por reino de cultivo. No primeiro reino, **Reunião de Ki**, o nível para no 10. O jogo
continua igual (andar, caçar, coletar, fabricar, praticar ofícios), mas a XP só fica guardada. Uma pedra gasta junto à
esteira desperta e fala em três compreensões. Reunidas, meditar na esteira rompe para o **Refinamento de Ki**, uma única
vez, e devolve o **Disparo de Ki** à forma plena.

## 2. Player Fantasy

"Meu corpo chegou ao limite; agora preciso entender, não só treinar." A ruptura é sentida nas mãos: o disparo que voltou
fraco no nível 3 volta a ser o do Vale.

## 3. Detailed Rules

### 3.1 Quatro conceitos separados

| Conceito | O que é | Onde vive |
|---|---|---|
| Nível do personagem | XP do corpo, pontos de atributo | `PlayerStats` (`Level`, `Xp`), save `level`/`xp` |
| Reino de cultivo | avanço conquistado por missão | `RealmProgress`, save `realm` |
| Proficiência de ofício | graus por uso (Esfolar, Erboristeria…) | `Proficiencies`, save `practice` — **a trava do reino não interrompe** |
| Nível da criatura | do animal, visto ao focar | `CreatureLevels` (sem mudança) |

### 3.2 Decisões do criador (2026-12-02)

| # | Decisão | Escolha |
|---|---|---|
| 1 | Nomes | Reunião de Ki → Refinamento de Ki → Fundação de Ki |
| 2 | Missão | Três compreensões (Água, Vento, Eco) + meditar na esteira |
| 3 | XP na trava | Acumula até 1 nível; entra na ruptura; o excedente se perde (a ficha mostra) |
| 4 | Prêmio | Disparo de Ki pleno (o Concentrado acompanha, se já descoberto) |
| 5 | Pista | Inscrição numa pedra junto à esteira |
| 6 | Recuperação paga com Vigor | O reino melhora os números: `recovery_mult` (Refinamento ×1,25) |
| 7 | Segunda masmorra | Fica na T12b (`user-docs/tasks/T12b-segunda-masmorra.md`) |

### 3.3 O teto

- Cada reino tem `cap` em dados (Reunião de Ki: 10; os seguintes: 0 = sem teto, decisão futura).
- Ao chegar ao teto: **um** aviso (banner + mensagem), guardado no save (`realm_cap_notice`). A barra mostra
  "Nv 10 · LIMITE · XP guardada x/y".
- A XP que chega no teto é guardada até `stored_xp_levels` × XP do nível 10→11 (1 nível). O que passar disso é contado em
  `xp_lost` e aparece na ficha. Uma recompensa grande que cruze o teto segue a mesma regra (9→10, o resto guardado).
- A ficha mostra: "Reino: Reunião de Ki · Limite: nível 10", a XP guardada e a perdida, a pista curta ("a pedra gasta
  junto à esteira") e, depois de ler a pedra, as três compreensões marcadas.

### 3.4 A pedra e as compreensões

- A pedra fica junto à esteira (`mission.inscription_offset`), existe desde o começo e só desperta no teto.
- Ler a pedra no teto registra a pista (sem marcador no mapa) e abre a missão. Antes do teto: "marcas que o seu Ki ainda
  não alcança".
- As compreensões só contam depois de ler a pedra. Detalhes (o que fazer, quanto tempo) ficam no arquivo de solução e em
  `reinos.json` → `mission.understandings`.
- **Quem já fez a descoberta antes:** a compreensão do Eco conta sozinha para quem já tem o Fragmento do Eco, o Salto Leve
  ou a laje aberta.

### 3.5 A ruptura

- Meditar na esteira no teto, com a pedra lida e as três compreensões, rompe para o próximo reino **antes** de gravar a
  jornada. O id do reino deixado vai para `broke_from`: meditar de novo, recarregar ou continuar não dá o prêmio duas vezes.
- O teto sobe (Refinamento: sem teto por ora) e a XP guardada entra (no máximo o nível 11).
- O prêmio: `ki_wave` → plena; `ki_charge` → plena se já descoberta. O Livro mostra "Plena".

| Disparo de Ki | Enfraquecido (antes) | Pleno (depois) |
|---|---|---|
| Custo | 45 Ki + 10 vigor | 30 Ki |
| Alcance | 105 px | 210 px |
| Velocidade | 300 px/s | 380 px/s |
| Dano | 1 | 2 |
| Concentrado (se descoberto) | 3 de dano, 150 px, 15 vigor | 6 de dano, 260 px, sem vigor |

- Diferente do **Salto Leve** (deslocamento ganho na masmorra) e do **Reforço de Ki** (técnica secreta de golpe): o prêmio
  é a técnica de distância voltar inteira.

### 3.6 Recuperação

- A regeneração **livre** do Ki continua `base.ki_regen × recovery.ki_free_regen_mult` (`plains_progression.json`), igual
  em todos os reinos.
- A recuperação **paga com Vigor** (Vida e Ki por segundo) é multiplicada por `recovery_mult` do reino; o Vigor por ponto
  não muda.

## 4. Formulas

- `teto_efetivo = cap > 0 ? max(cap, legacy_cap) : 0`
- No teto: `xp_guardada = min(xp, round(xp_para_proximo(nível) × stored_xp_levels))`; `xp_perdida += excesso`.
- Ruptura: `nível` sobe enquanto `xp ≥ xp_para_proximo(nível)` e não há teto.
- Recuperação paga: `vida/s = life_per_second × recovery_mult`; `ki/s = ki_per_second × recovery_mult`.

## 5. Edge Cases

- **Jornada antiga sem reino:** entra na Reunião de Ki. Se já estava acima do 10, aquele nível vira o teto
  (`legacy_cap`): nada se perde; o próximo nível espera a ruptura.
- **Mapa de Testes:** o personagem nível 100 nunca fica preso (`legacy_cap` = 100, aviso suprimido).
- **Retorno das técnicas no nível 3:** sem mudança (`techniques_returned`).
- **Salto Leve e Fragmento do Eco:** sem mudança; servem como prova da compreensão do Eco.
- **Meditar, fechar, continuar:** a etapa (pedra lida, compreensões) fica no save; a ruptura só acontece uma vez.

## 6. Dependencies

T06 (ficha), T09 (lagos, clima), T11/T12 (laje guiada, Fragmento do Eco), `plains-progression.md` §3.3.1 (recuperação).

## 7. Tuning Knobs

`reinos.json`: `realms[].cap`, `realms[].recovery_mult`, `stored_xp_levels`, `mission.inscription_offset`,
`mission.understandings.*.still_seconds`, `water_reach`, `wind_min`, `texts.*`.

## 8. Acceptance Criteria

Os da ficha `user-docs/tasks/T13-reinos-cultivo-nivel10.md`; o roteiro manual está em `user-docs/tasks/testes-pendentes.md`
→ "T13".

## 9. Referência e decisões futuras

- Referência pedida pelo criador: https://rtoc.fandom.com/wiki/Category:Cultivation_Stages (formação do dantian; no
  Refinamento, 14 estrelas e abertura de meridianos). **Em 2026-12-02 o site recusou a leitura automática (HTTP 402).** A
  ordem dos reinos posteriores não foi conferida nas páginas de cada reino, e eles não foram listados de memória. O
  criador confere a sequência no navegador (a categoria está em ordem alfabética), e ela entra aqui.
- Ficam como decisões futuras: o teto do Refinamento e da Fundação; as **14 estrelas** como marcos longos do Refinamento
  (quantas por nível, a duração de cada uma); os caminhos do Céu e da Terra; os rituais das rupturas seguintes.
