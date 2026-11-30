# Resumo do dia — 2026-11-30

*Tudo o que fizemos hoje no SpiritOfMurin, na ordem em que aconteceu. Foram 30 commits na `main`, de `1802f62` a este
relatório. Cada entrega tem o seu relatório detalhado, com o link na seção dela.*

## Em uma olhada

| # | O que | Situação |
|---|---|---|
| 1 | Revisão do prompt antigo de fauna | feita; o que faltava foi distribuído pelas tarefas |
| 2 | **T08e** — Bosque do Orvalho, cervos em manada, Cervo de Cristal | implementada, **testada e aprovada** |
| 3 | **T08f** — Encosta Cinzenta, lobos em alcateia, Alfa, Alfa Carmesim | implementada, **testada e aprovada** |
| 4 | Decisões pequenas: descoberta do Cervo de Cristal, `!` vermelho, empurrão, ossos | implementadas na T08f, testadas |
| 5 | **T08g** — Falcão-de-Vento e Asas-de-Nuvem | implementada, **testada e aprovada** |
| 6 | **T08i** — Coelho Lunar, Javali Casca-de-Ferro, Rastreamento grau 3 | implementada, **testada e aprovada** |
| 7 | Lista de testes pendentes | criada, completada e, no fim, zerada |
| 8 | **Rodada de testes** da T08d à T08i e da conferência manual | 164 verificações automáticas + 31 itens aprovados por você; 2 defeitos achados e corrigidos |
| 9 | Pasta **Atlas** movida para as pastas do padrão | feita |
| 10 | **Minérios de cultivo** em 3 tamanhos | integrados; as grandes só em cavernas, dungeons e túmulos |

**A T08 está completa** em tudo o que não depende de outra tarefa: T08a a T08g e T08i prontas e testadas. Só restam a
**T08h** (patos), que espera a T09, e a **T08j** (inimigo humano, elite e chefe), que espera a T14. **Próxima: T09 — Água e
folhagem reativas.**

---

## 1. Revisão do prompt antigo de fauna

Você pediu para conferir um prompt antigo (fauna, proficiências, visual, combate, HUD) e aproveitar só o que fosse útil.
- **O que já estava no jogo:** graus do Esfolar, Erboristeria, Rastreamento por graus, bordas suaves do terreno, Y-Sort,
  faixa da investida, barra junto ao animal, ganhos sobre a cabeça, "+" na ficha, seta na pegada, coelho fugindo para a toca.
- **O que faltava e foi distribuído:** lobos (T08f), falcão (T08g), Rastreamento grau 3 (T08i), respingos e ondulação da
  água (T09), o `!` vermelho, o empurrão e os ossos (decididos por você e feitos na T08f).
- A tabela completa está no [relatório da T08e](2026-11-30-t08e-cervos.md#revisão-do-prompt-antigo-de-fauna).

## 2. T08e — Bosque do Orvalho, cervos em manada e Cervo de Cristal

[Relatório](2026-11-30-t08e-cervos.md) · [prancha](2026-11-30-t08e-prancha-cervos.html) · design `design/gdd/fauna-cervo.md`

- **O bosque:** um **Bosque do Orvalho** por mundo, gravado na jornada e longe de tudo o que uma jornada antiga tocou. Tem
  o Salgueiro dos Anciãos na entrada, flores de orvalho, árvores com espaço entre as copas e a pastagem no meio.
- **A manada:** de **7 a 13 cervos**, cada um no seu ritmo (pasta, ergue a cabeça, o filhote se atrasa e alcança a mãe).
  - O **alerta sobe em onda**, e a fuga vai pela saída mais livre do terreno real.
  - Os **machos** ocupam bloqueio, passagem e retaguarda, avisam a investida (a galhada baixa), investem e recuam quando o
    grupo está a salvo.
  - A manada passa de um bloco para outro sem sumir.
- **O raro:** o **Cervo de Cristal** sai em 1% das manadas, com o Ki subindo em fios ao entardecer.
- **Materiais e rastros:** couro por grau, carne, chifres e Chifre de Cristal; pegadas de filhote e de macho firme.
- **Ferramentas:** Inspeção F → 7 e uma manada no Mapa de testes.
- **A pasta temporária `SpiritOfMurin-t08`** (uma cópia sem nada a aproveitar) foi apagada.

## 3. T08f — Encosta Cinzenta, lobos, Alfa e Alfa Carmesim

[Relatório](2026-11-30-t08f-lobos.md) · [prancha](2026-11-30-t08f-prancha-lobos.html) · design `design/gdd/fauna-lobo.md`

- **O território:** a **Encosta Cinzenta**, uma por mundo, com ossadas, marcas de garra e trilha na entrada.
- **A alcateia:** de **5 a 9 lobos**, o Alfa e lobos negros ou cinzentos.
  - **Calma:** descansam, patrulham e farejam.
  - **Ataque:** o Alfa **uiva** e eles **cercam em anel**. **Um por vez** se agacha com o `!` e dá o bote, que dá para
    aparar; os outros fintam.
  - **Recuo:** com perdas, recuam, e o Alfa é **o último a sair**.
- **A ligação com os cervos:** ao entardecer, a alcateia caça a manada, e os machos defendem.
- **O raro:** o **Alfa Carmesim** sai em 1% das alcateias e dá Couro Rúnico e Presa Sangrenta.
- **Ferramentas:** Inspeção F → 8 e uma alcateia no Mapa de testes.
- **Lobos à noite:** a opção **B** (mais agressivos à noite) foi aplicada e depois **confirmada por você**.

## 4. Decisões pequenas (fechadas antes da T08f)

- **Descoberta do Cervo de Cristal:** opção A, uma página no Livro e 15 XP, uma vez.
- **`!` vermelho** sobre o javali, o cervo macho, o lobo e o falcão antes do ataque.
- **Empurrão** de 5 px no animal atingido por um corte.
- **Ossos** com Preparo de Caça Iniciante, que viram **Agulha de Osso**.

## 5. T08g — Falcão-de-Vento e Falcão Asas-de-Nuvem

[Relatório](2026-11-30-t08g-falcao.md) · [prancha](2026-11-30-t08g-prancha-falcao.html) · design `design/gdd/fauna-falcao.md`

- **Territórios:** um garantido **sobre os Campos das Tocas** e outros sorteados em relva aberta, somados ao ladrilho
  (nenhuma semente perdeu nada).
- **O voo:** circula alto com a **sombra nítida** no chão. Guincha com o `!` e mergulha em linha reta sobre coelhos,
  filhotes ou você em campo aberto.
- **A janela:** no chão, de asas abertas, ele fica ao alcance do corte e do Disparo de Ki.
- **O raro:** o **Asas-de-Nuvem** sai em 1% dos territórios, com rastro de vento e a Pluma Leve.
- **Materiais e rastros:** Penas de Voo por grau do Esfolar, Garras e Carne de Ave; as marcas do rasante ficam no chão.
- **Ferramentas:** Inspeção F → 9 e o Asas-de-Nuvem no Mapa de testes.

## 6. T08i — Coelho Lunar, Javali Casca-de-Ferro e Rastreamento grau 3

[Relatório](2026-11-30-t08i-raros.md) · [prancha](2026-11-30-t08i-prancha-raros.html) · design `design/gdd/fauna-raros.md`

- **Rastreamento grau 3:** no Mestre, um **pulso de Ki** aponta o raro vivo mais perto, a até 640 px. Pode ser ajustado e
  desligado no JSON.
- **Coelho Lunar:** 2% das tocas. É prateado, brilha à noite e é mais arisco e veloz. Dá Pelo Lunar e uma página no Livro.
- **Javali Casca-de-Ferro:** 2% dos javalis. Tem placas metálicas e a **frente blindada sempre**: é preciso acertar o
  flanco. Dá Couro Casca-de-Ferro e Presa Pesada.
- **Os garantidos da clareira** nunca são raros, para o começo do jogo ficar igual.
- **Ferramentas:** Inspeção F → 0 e os raros no Mapa de testes, com o Rastreamento Mestre.

## 7. A lista de testes pendentes

- Criada em `user-docs/tasks/testes-pendentes.md`.
- Completada com a regressão do que as entregas compartilham, uma ordem sugerida e a conferência manual.
- No fim do dia, **zerada**: tudo foi testado e aprovado.

## 8. A rodada de testes

[Relatório dos testes](2026-11-30-testes-t08.md) · fotos em `production/qa/evidence/2026-11-30_fauna-t08/`

- **O teste:** criei o `tests/integration/T08Check`, com uma fase por entrega, a regressão e a fase visual. Ele está no
  Painel de Testes (grupos `T08-regressao`, `T08d` a `T08i`), que foi publicado de novo.
- **Automático:** **164 verificações**, nas duas sementes, todas passando.
- **No olho:** **31 itens** aprovados por você nas caixas de seleção. São os das entregas novas e os 12 pendentes de
  entregas antigas (F5/F11, o arco da guarda, o Sênior, o Reforço, a água, a diagonal, a T18, o `/create`, a T07 e a T08c).
- **Dois defeitos achados e corrigidos:**
  1. o **alerta dos cervos** não subia em onda (quase toda a manada levantava a cabeça no mesmo quadro);
  2. o **empurrão** não acontecia no javali que o próprio golpe tinha posto em aviso.

## 9. A pasta Atlas nas pastas do padrão

Seu pacote "Atlas-Rochas-e-Fauna" saiu de `src/Elements/Atlas`:
- as **11 rochas** foram para `src/Elements/Rocks`;
- os **coelhos, javalis e lobos** foram para `src/Elements/Fauna`;
- a malha de pixels (`PixelForma`, `ModeloAnimal`) foi para `src/Elements`;
- o visualizador foi para `src/Dev`.

As cenas de `scenes/atlas` foram atualizadas e reimportadas. As rochas do Atlas **continuam só no Mapa de testes**
(`"so_teste": true`). As suas cópias em `user-docs/assets/mundo/rochas/` são iguais, exceto que não têm essa linha.

## 10. Minérios de cultivo em 3 tamanhos

Pacote "Minerais de Cultivo" (`user-docs/assets/mundo/minerios/`), aplicado na versão final:
- **12 materiais:** ferro, quartzo, cobre, estanho, carvão, prata, ouro, jade, obsidiana, mithril, carmesim e pedra
  espiritual, cada um em **pequena, média e grande**, com desenho próprio.
- **Raridade:** fica no peso dos `habitats`. Os comuns aparecem na relva e na margem; os raros, na encosta e no bosque.
- **As grandes**, como você pediu, ficam **só em `caverna`, `dungeon` e `tumulo`**. Esses terrenos chegam com a T10–T12,
  então por enquanto as grandes só aparecem no Mapa de testes e na Inspeção.
- **Ids antigos:** o ferro e o quartzo médios mantêm `rocha_ferro` e `rocha_quartzo`, e as jornadas antigas continuam
  certas.
- **O que ficou de fora:** o pacote anterior, "Jazidas Murim", tinha também ametista, chumbo, cinábrio e zinco. A
  atualização para "Minerais de Cultivo" removia esses quatro, então eles não entraram. Se quiser, eles voltam.

---

## Onde mexer (o mais pedido hoje)

| Para mudar… | Arquivo |
|---|---|
| Cervos (forma, manada, alerta, retirada) | `assets/data/plains/plains_cervo.json`; desenho `src/Elements/Fauna/CervoArt.cs` |
| Lobos (forma, alcateia, cerco, bote, recuo) | `assets/data/plains/plains_lobo.json`; desenho `src/Elements/Fauna/LoboArt.cs` |
| Falcão (voo, aviso, rasante, janela) | `assets/data/plains/plains_falcao.json`; desenho `src/Elements/Fauna/FalcaoArt.cs` |
| Coelho Lunar · Casca-de-Ferro · pulso de Ki | `plains_coelho.json`, `plains_javali.json`, `plains_fauna.json` → `qi_sense`; desenho em `CoelhoArt.cs` e `JavaliArt.cs` |
| Bosque · Encosta · territórios de falcão | `assets/data/plains/plains_worldgen.json` → `grove`, `wolf_den`, `hawk_*` |
| Minérios | `assets/data/elements/minerios/<material>/*.json`; desenho `src/Elements/Minerios/<material>/Veio*Art.cs` e `JazidaArt.cs` |
| Rochas (incluindo as do Atlas) | `assets/data/elements/rochas/*.json`; desenho `src/Elements/Rocks/` |
| `!` vermelho · empurrão · ossos | `plains_fauna.json` → `threat_mark`, `hit_knockback_px`; `plains_progression.json` → `bones` |

## Em aberto

- **Falcão, "mostrar isso em mapas de deploy":** ainda não sei se é o território do falcão no mapa (M) e no minimapa, ou
  outra coisa.
- **A "segunda coisa"** da sua mensagem ("2 coisas, primeira…") não chegou.
- **Rochas do Atlas na Planície:** hoje só no Mapa de testes. Para soltar, apague `"so_teste": true`.
- **Os 4 minérios do pacote antigo** (ametista, chumbo, cinábrio, zinco): entram se você quiser.
- **Testes:** os minérios novos e a mudança da pasta Atlas só foram compilados. Testam-se quando você pedir.
- **Próxima tarefa: T09 — Água e folhagem reativas.**
