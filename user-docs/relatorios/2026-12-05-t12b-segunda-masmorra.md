# T12b: segunda masmorra. Etapa 2: a Masmorra do Sulco

*2026-12-05 · branch `t12b/segunda-masmorra` → `main` · pedido: `promptgpt/pos-t13/07-T12b-segunda-masmorra.md` · ficha:
`user-docs/tasks/T12b-segunda-masmorra.md` · etapa 1: [2026-12-05-t12b-decisoes-e-prancha.md](2026-12-05-t12b-decisoes-e-prancha.md)*

> **Sem spoiler.** Este relatório diz como cada portão responde, nunca o que o abre. A solução está só em
> [2026-12-05-t12b-SOLUCAO.md](2026-12-05-t12b-SOLUCAO.md).

## Situação

| Parte | Estado |
|---|---|
| As 11 salas em três alas, com a planta gerada pela semente e espelhada | **Implementado** |
| Portão 1 (laje direcional na caverna gerada), portão 2 (relógio de sombra), portão 3 (sulco de Ki) | **Implementado** |
| Vapor, piso que desaba e correnteza, com a mesma área no efeito e no Modo de Assistência | **Implementado** |
| Vigia do Sol e Vigia da Lua se revezando, cada caído gravado separadamente | **Implementado** |
| Baú, achado do fosso, atalho, portão de pedra, todos com ids próprios do Sulco | **Implementado** |
| Sentido da Pedra (técnica do fragmento) e "As Catorze Estrelas" (pista no Livro) | **Implementado** |
| Masmorra do Eco e a entrada vazia do laboratório | **Preservadas** (os ids, os dados e o código do Eco não mudaram) |
| Porta na Galeria de elementos para a caverna da laje | **Implementado** (caminho curto, abaixo) |
| Entrada em toda semente, gravada no save; jornadas antigas preservadas | **Implementado** (fechamento, abaixo) |
| Compilação | `dotnet build`: **0 erros** (4 avisos antigos, de outros arquivos) |
| Testes | **Implementado e compilado. Testes aguardam solicitação do criador.** Nenhum jogo, teste, simulação ou Painel foi aberto |
| Observação real em jogo | **Nenhuma ainda.** Tudo abaixo é comportamento implementado, ainda não visto rodando |

## O que foi feito

- **Onde fica.** Cada jornada escolhe uma caverna gerada ainda não visitada, de preferência com grade, média ou grande, a
  mais perto da clareira. A escolha fica gravada no save (detalhes em "Fechamento", abaixo). Nela, a grade sai e a laje
  direcional fica de pé na câmara funda, com espaço para dar a volta. As outras cavernas não mudam. O lugar novo em
  `lugares.json` é `masmorra_do_sulco`.
- **Portão 1, a laje direcional:** solta, com duas faces gravadas (a de trás aparece quando você passa para trás dela).
  `[use]` lê o enigma e o põe no caderno; `[ki]` faz uma tentativa (10 Ki). A pedra responde de três formas diferentes.
  Aberta, vira degraus, e `[use]` desce.
- **A planta.** Ala 1: antessala com patamar de mosaico seguro e frestas de vapor ao lado; corredor que desaba (as lajes
  rachadas derrubam no fosso, sem dano; sempre há um caminho de lajes inteiras); o fosso, com um achado e uma subida
  estreita; o poço de luz. Ala 2: o canal com a correnteza, a cisterna opcional com um veio grande, a galeria do vapor
  (colunas em onda), a sala do sulco. Ala 3: o vestíbulo, a câmara dos vigias, o portão de pedra, o tesouro e a porta do
  atalho, que destranca por dentro e leva à antessala.
- **Portão 2, relógio de sombra:** disco de luz, pilar, cinco marcas e uma porta com uma ave. A sombra anda com a hora do
  jogo; à noite, não há sombra. `[use]` no disco faz uma tentativa, e há cinco respostas: sem sol, entre as marcas, "não
  concordam", "quase" e aberta. A luz do poço muda com o dia.
- **Portão 3, sulco de Ki:** só o Disparo real responde. Ele acende o sulco até onde chegou e diz a porcentagem. O tiro
  que passa por cima só tremula. A mão na porta redonda com `[ki]` acende um palmo. O Disparo pleno, que volta na ruptura
  da T13, é o que percorre o sulco inteiro; com o enfraquecido, a porta pode ser achada cedo e retomada depois.
- **Vigias:** só um fica aceso. Ele anda, avisa (lâmina erguida, olhos acesos), golpeia em arco de 120° e abre a guarda
  1,1 s depois do golpe. Fora disso, desvia os golpes com faíscas. O apagado recebe todo o dano, e um anel enche no chão
  dele. A cada dois golpes, a luz corre pelo friso por 1,2 s e eles trocam. Cada caído fica gravado; ao voltar, o que
  sobrou luta sozinho, sempre aceso. Com os dois caídos, o portão desce. No Modo de Assistência: o arco em vermelho, o
  apagado e a abertura em verde.
- **Prêmio.** O baú dá 90 Moedas, 3 pepitas de ouro, 2 minérios de prata, 2 quartzos e 1 pedra espiritual, uma vez só.
  Dá também duas páginas no Livro. "Fragmento do Sulco" (Pista) vira a técnica **Sentido da Pedra** no primeiro uso
  (agachado + `[ki]`, 20 Ki, pulso de 220 px por 8 s que contorna veios e achados enterrados; em cavernas e masmorras,
  marca no mapa as salas ainda não vistas dentro do raio, com borda tracejada). "As Catorze Estrelas" mostra só o começo
  antes do Refinamento de Ki e se completa na ruptura, com um aviso curto.
- **Memória com ids próprios:** `portao_laje`, `portao_sombra`, `portao_sulco`, `portao_vigias`, `bau_sulco`,
  `atalho_sulco`, `achado_fosso`, `vigia_sol`, `vigia_lua`, mais as armadilhas (`vapor#…`, `desaba#…`, `correnteza#0`,
  `vapor_galeria#…`), no estado do lugar `masmorra_do_sulco`.
- **Correções ao lado:**
  - o Disparo de Ki dentro de cavernas e masmorras agora aparece (antes ia para a camada da superfície, que fica escondida
    lá embaixo) e some junto com a caverna ao sair;
  - ao sair de uma masmorra, os números voltam a `masmorra.json`, para a laje da Gruta do Eco não perder o enigma dela;
  - a prancha da etapa 1 perdeu duas regras CSS vazias na linha 22 (`.x1 { } .x3 { }`), que não eram usadas (pedido do
    criador nesta sessão).

## Fechamento (decisões do criador, 2026-12-05)

1. **Inspeção:** a aba "Masmorra" fica para depois. A prancha da etapa 1 e a porta da Galeria de elementos servem de prévia.
2. **Entrada em toda semente** (`PlainsGenerator.ChooseSulcoCave`, números em `masmorra_do_sulco.json → entrance`):
   - a busca anda anel a anel de células de caverna em volta da clareira, a mais perto primeiro, desempate pelo id;
   - limite: `rings_max` = 9 anéis (20×20 células); preferência pela caverna com grade, média ou grande, no anel mais perto
     que tiver uma; sem ela no limite, uma média ou grande com outro selo; depois qualquer caverna gerada;
   - alternativa garantida: sem nenhuma caverna disponível, uma boca nova com grade, média, no primeiro ponto que caiba em
     anéis de chunks a partir de `fallback_from_chunks` (8), longe das outras cavernas e da Pá Velha;
   - escolhida, a entrada grava id, ladrilho e tamanho no save (`SulcoCaveId`, `SulcoCaveTile`, `SulcoCaveSize`) e volta
     no mesmo lugar ao carregar (a boca nova é refeita no mesmo ladrilho).
3. **Jornadas antigas:** só contam cavernas em que o jogador nunca entrou, então uma grade já vista continua grade. Uma
   jornada com entrada gravada fica com ela e com todo o progresso. Uma jornada da primeira versão da T12b (sem entrada
   gravada, mas com a masmorra já começada: uma pista `sulco:` ou algo na memória do lugar) fica com a caverna da regra
   daquela versão.
4. **Caminho curto:** conferido no código, do botão até a porta (abaixo). O laboratório continua abrindo vazio.
5. **Ao lado:** a conferência retroativa do Eco (T13) criava, sem querer, uma memória vazia para cada lugar conhecido. Agora
   ela só lê, para não confundir "caverna visitada" com "caverna conhecida".

## Caminho curto para experimentar

1. No Painel de testes, clique em **"▶ Jogar"**. Na tela inicial do jogo, escolha **"Galeria de elementos"** (a última
   opção). A porta fica na **Galeria**: não depende de cenário. O botão "Mapa de testes (todos os itens)" do Painel e a
   opção "Laboratório de testes (vazio)" abrem o laboratório vazio, sem a porta.
2. Na Galeria, a porta fica no canto nordeste do quadrado, a oeste da porta da Gruta do Eco, com o título
   "T12b — MASMORRA DO SULCO". `[use]` entra na mesma caverna da campanha (a Galeria usa a semente fixa 20261126 e um
   arquivo próprio, `user://teste_mapa.json`).
2. Siga até a câmara funda, onde está a laje de pé. Leia com `[use]` e experimente com `[ki]`. As respostas aparecem na
   própria pedra e no caderno.
3. Lá embaixo: olhe um ciclo do vapor do patamar de mosaico, atravesse o corredor pelas lajes sem trincas e suba pelo
   poço de luz.
4. Para o portão 3 e os vigias você vai precisar do Disparo pleno (depois da ruptura). Na Galeria, a progressão liberada
   ajuda a chegar lá mais rápido.
5. Na campanha: entre nas cavernas ainda não visitadas perto da clareira até achar a que tem uma laje de pé no lugar da grade.

## Quero mudar isto → arquivo → campo

| Quero mudar | Arquivo | Campo |
|---|---|---|
| Tamanho e posição de uma sala | `assets/data/masmorra/masmorra_do_sulco.json` | `rooms.<id>` (`size`, `at`), `jitter`, `size_jitter` |
| Largura dos corredores / da subida do fosso | idem | `corridor_half`, `climb_half` |
| Patamar seguro da antessala | idem | `landing` |
| Espaço e onda das frestas de vapor | idem | `vapor_rows_step`, `vapor_cols_step`, `vapor_wave` |
| Tempos, raio e dano do vapor | idem | `traps.vapor` |
| Lajes que desabam (tamanho, tempos) | idem | `flag_size`, `traps.desaba` |
| Correnteza (largura, empurrão, dano, passo na água) | idem | `traps.correnteza` (`width`, `push`, `damage`, `slow`) |
| Vigias (vida, dano, arco, ritmo, troca) | idem | `watchers.sol`, `watchers.lua`, `watchers.strikes_per_turn`, `watchers.swap_warn`, `watchers.plinth_offset` |
| Custo e textos da laje direcional | idem | `gates.laje` (`ki_cost`, `side_margin`, `offset`, `inscription`, `answers`) |
| Horas das marcas, janela, sombra | idem | `gates.sombra` (`marks`, `door_mark`, `window`, `tip_radius`, `shadow_min/max`, `day_start/end`) |
| Comprimento do sulco e tolerâncias | idem | `gates.sulco` (`length`, `mouth_radius`, `aim_degrees`, `touch`) |
| Tesouro e achado do fosso | idem | `treasure`, `detour_cache` |
| Textos das páginas | idem | `fragment_page`, `stars_page` |
| Ids da memória | idem (não mudar depois de publicado) | `ids` |
| Luz dos braseiros e do poço | idem | `light` (`brazier_*`, `shaft_*`) |
| Frase de cada sala | idem | `room_words` |
| Custo, raio e tempo do Sentido da Pedra | `assets/data/combat_techniques.json` | `sentido_pedra.full` |
| Nome e tipo do lugar | `assets/data/lugares/lugares.json` | `masmorra_do_sulco` |
| Desenho da laje, relógio, sulco | `src/Elements/Masmorra/` | `LajeDirecionalArt`, `RelogioSombraArt`, `SulcoKiArt` |
| Desenho das armadilhas e dos vigias | `src/Elements/Masmorra/` | `VaporArt`, `DesabaArt`, `CorrentezaArt`, `VigiaArt` |
| Pisos das salas e patamar | `src/Elements/Masmorra/MasmorraArt.cs` | `Piso` (casos do Sulco), `Patamar` |
| Qual caverna recebe a laje (limite, preferência, boca garantida) | `assets/data/masmorra/masmorra_do_sulco.json` | `entrance` (`rings_start`, `rings_max`, `sizes`, `seal`, `fallback_size`, `fallback_from_chunks`, `fallback_span_chunks`) |

## Arquivos

- **Dados:** `assets/data/masmorra/masmorra_do_sulco.json` (novo), `assets/data/lugares/lugares.json`,
  `assets/data/combat_techniques.json`.
- **Código novo:** `src/Dungeons/DungeonLayout.Sulco.cs`, `src/Dungeons/SulcoGates.cs`, `src/Dungeons/Watcher.cs`,
  `src/Plains/PlainsGame.Sulco.cs`, `src/Elements/Masmorra/{LajeDirecional,RelogioSombra,SulcoKi,Vapor,Desaba,Correnteza,Vigia}Art.cs`.
- **Código alterado:**
  - `src/Dungeons/{DungeonLayout,DungeonSettings,DungeonWorld,TrapCycle,SentinelBrain}.cs`;
  - `src/Caves/{CaveLayout,CaveWorld}.cs`;
  - `src/Plains/{PlainsGame,PlainsGame.Cave,PlainsGame.Dungeon,PlainsGame.TestMap,PlainsGenerator.Caves}.cs`;
  - `src/Combat/TechniqueData.cs`, `src/Game/BookPanel.cs`, `src/Elements/Masmorra/MasmorraArt.cs`.
- **Documentos:**
  - `design/gdd/masmorras.md` (seção T12b, sem solução);
  - `docs/elementos/INDICE.md`;
  - `user-docs/tasks/T12b-segunda-masmorra.md`;
  - `user-docs/tasks/testes-pendentes.md` (bloco "T12b");
  - este relatório e o `*-SOLUCAO.md`.

## Testes

Implementado e compilado. Testes aguardam solicitação do criador. O que conferir está em
`user-docs/tasks/testes-pendentes.md` → "T12b".
