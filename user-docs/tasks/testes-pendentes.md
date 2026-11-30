# Testes pendentes — o que foi implementado e ainda não foi testado

*Atualizado em 2026-11-30, depois da rodada de testes da T08d à T08i. Pela regra do criador (CLAUDE.md → "Protocolos de
teste"), as entregas são só compiladas e os testes rodam **quando você pedir**: "teste a T08x" (Protocolo Exclusivo) ou
"rode o Protocolo Total". Cada entrega nova entra aqui com os itens a verificar.*

## Pendentes agora (entregues depois da rodada de testes de 2026-11-30)

**Pasta Atlas movida para as pastas do padrão** (commit `47b5dcb`)
- [ ] [auto] As 13 cenas de `scenes/atlas` abrem e desenham, e o Mapa de testes mostra as rochas, os coelhos, os javalis e
  os lobos do Atlas como antes.
- [ ] [olho] Nada mudou no desenho dessas peças.

**Minérios de cultivo em 3 tamanhos** (commit `3eef906`)
- [ ] [auto] Os 36 elementos de `assets/data/elements/minerios` carregam, cada um com o seu desenho. A picareta minera e
  dá os materiais reais (o teste `Elementos (padrão)` → catálogo cobre isso).
- [ ] [auto] Na Planície aparecem só as pequenas e as médias; as grandes nunca, porque só existem em
  `caverna`/`dungeon`/`tumulo`.
- [ ] [auto] Uma jornada antiga que minerou `rocha_ferro` ou `rocha_quartzo` continua igual.
- [ ] [olho] Os desenhos e as raridades dos 12 materiais nos 3 tamanhos (Mapa de testes e Inspeção).

## Verificado em 2026-11-30

Tudo o que estava nesta lista antes destas duas entregas foi verificado em 2026-11-30. O relatório está em
[2026-11-30-testes-t08](../relatorios/2026-11-30-testes-t08.md).

| Entrega | Automáticos (duas sementes) | Conferidos por você | Situação |
|---|---|---|---|
| Regressão compartilhada (`T08-regressao`) | 15/15 em cada semente | — | ✓ passou, depois de 1 correção (o empurrão) |
| T08d — Raposa Ruiva | 8/8 em cada semente | 3/3 | ✓ aprovada |
| T08e — Cervos, Bosque do Orvalho, Cervo de Cristal | 18/18 em cada semente | 4/4 | ✓ aprovada, depois de 1 correção (a onda do alerta) |
| T08f — Lobos, Alfa, Alfa Carmesim | 16/16 em cada semente | 4/4 | ✓ aprovada |
| T08g — Falcão-de-Vento e Asas-de-Nuvem | 11/11 em cada semente | 4/4 | ✓ aprovada |
| T08i — Raros e Rastreamento grau 3 | 14/14 em cada semente | 4/4 | ✓ aprovada |
| Conferência manual (T07, T08c, Vale, Sênior, Reforço, água, diagonal, T18, `/create`) | — | 12/12 | ✓ aprovada |

**Total da rodada:** 164 verificações automáticas (82 por semente) e 31 itens conferidos por você.

## Como rodar de novo

Os testes agora fazem parte do Painel: `tests/integration/T08Check.cs`, com os grupos `T08-regressao`, `T08d`, `T08e`,
`T08f`, `T08g` e `T08i`.
- Uma entrega: `PainelDeTestes.exe --auto --so=T08e`.
- Tudo: `PainelDeTestes.exe --auto`.
- Pela linha de comando: `tools/godot/testes-janela.ps1`.

As fotos da tela do jogo usadas na conferência ficam em `production/qa/evidence/2026-11-30_fauna-t08/` e vêm da fase
`visual`, sempre do jogo e nunca da área de trabalho.

## Observações que ficaram da conferência (não são testes)

- **Rochas:** as rochas que você adicionou estão marcadas `"so_teste": true`, então só aparecem no Mapa de testes. Os
  caminhos estão no relatório dos testes.
- **Lobo:** você vai melhorar a aparência dele.
- **Falcão:** "mostrar isso em mapas de deploy". Falta confirmar o que você quis dizer.
