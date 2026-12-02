# T06b — Bolsa, ícones e tipografia

**Estado:** pronta em 2026-12-02 ([relatório](../relatorios/2026-12-02-t06b-bolsa-icones-fontes.md); testes aguardam o criador) · **Frente:** interface · **Continua:** [T06](T06-inventario-ficha-hud.md) (bolsa, ficha, HUD) · **Depende de:** T06 · **Ajuda:** T18b, T18c, T19, T20 (todas mostram mais números na bolsa e na ficha) · **Origem:** pedido do criador de 2026-12-02 ("bolsa, ícones e tipografia"); `design/art/art-bible.md` §7.3 e §7.4 · **Tamanho estimado:** 2,5 sessões (prancha de ícones; prancha de fontes e troca; utilidade da bolsa)

## Objetivo do jogador

Abrir a bolsa e reconhecer cada coisa pela forma, mesmo de relance e mesmo sem distinguir bem as cores: sílex não se
confunde com pedra bruta, minério não se confunde com pepita, erva não se confunde com antídoto, picareta não se
confunde com machado. Ler "Ki 65/100" e "1,1" sem esforço, em janela e em tela cheia. Sentir que fazer a Bolsa Simples
deu algo a mais do que a tecla H.

## O que o jogo já faz (conferido no código em 2026-12-02)

- **Bolsa Simples** (`bolsa_simples` em `assets/data/plains/plains_items.json`): receita `bolsa_pele` ou `bolsa_couro`;
  com ela, **H** usa a melhor erva sem abrir a bolsa (`PlainsGame`, procura por `QuickSlot` e ordena por
  `RegenAmount + HealNow`). Sem a bolsa, H recusa (decisão da T06).
- **Bolsa** em `src/Game/BagPanel.cs` (abas, grade, detalhe), regras em `src/Items/BagRules.cs`. **Sem capacidade nem
  peso:** `src/Items/Inventory.cs` guarda quantidades sem limite.
- **Ícones** desenhados em código, um `case` por id, em `src/Game/ItemIcons.cs` (desenho de 16×16 com contorno de tinta).
  Pontos que se confundem hoje:
  - `silex` e `pedra_bruta`: dois pedaços cinzentos;
  - `minerio_ferro` e `pepita_ouro`: dois caroços, diferentes só na cor;
  - `grama_sangue_*` e `raiz_amarga`: plantas verdes pequenas;
  - `machado_*` e `picareta_*`: cabo com cabeça de pedra, mudando só o formato da ponta;
  - `minerio_cobre`, `jade_bruta`, `obsidiana` e outros minérios **não têm ícone**: caem no quadrado genérico (`default`).
- **Fonte:** todos os painéis usam `ThemeDB.FallbackFont`, a fonte padrão do Godot (`BagPanel.cs`, `BookPanel.cs`,
  `CombatText.cs`, `GainFeed.cs`, `ControlsPanel.cs`, `MapView.cs`). A bíblia de arte pede uma fonte de pixel livre (OFL ou
  parecida) com os acentos do português, texto de 8–9 px, títulos de 12 px e mínimo de 8 px (`art-bible.md` §7.3).
- **Tela:** janela e tela cheia (F11) em `src/Game/DisplayManager.cs`.
- **Arte do protagonista:** referência aprovada em `src/Player/Player.cs` e nas camadas da T18. Esta tarefa não mexe nela.

## O que falta

1. **Prancha de ícones** (HTML em `user-docs/relatorios/`), cada par lado a lado em **tamanho real (1×)** e
   **ampliado (4×)**, em cor e em cinza (para conferir a forma sem cor), sobre o fundo da bolsa:
   - sílex × pedra bruta (lasca afiada com gume claro × bloco redondo e áspero);
   - minério × pepita (rocha com veio e matriz × caroço liso e brilhante sem matriz);
   - erva × antídoto (folhas em leque × raiz retorcida com terra);
   - picareta × machado (ponta dupla em T × lâmina larga de um lado só);
   - mais os minérios sem ícone, numa família reconhecível (mesma rocha, veio de cor e forma diferentes).
   Duas propostas por par, para o criador escolher.
2. **Prancha de fontes** com 3–4 fontes de pixel livres (licença e acentos conferidos antes de entrar na prancha),
   mostrando "Poção", "Minério", "Nível 10", "Ki 65/100" e "1,1", em:
   - janela (640×360 ampliada) e tela cheia;
   - ficha (C), Livro de Técnicas, bolsa, rodapé, números de combate (assistência).
   A fonte atual fica na prancha como referência.
3. **Trocar a fonte** num lugar só (um tema ou uma classe de fontes), não painel por painel.
4. **Utilidade a mais da Bolsa Simples**, escolhida pelo criador (opções abaixo), sem capacidade, peso nem bloqueio de
   itens antigos, a menos que o criador peça.
5. **Ícones novos** aprovados entram em `ItemIcons.cs`; nenhum id muda.

## Dependências

- **T06:** bolsa, ficha, atalhos e H.
- **Bíblia de arte §7.3 e §7.4** (regras de fonte e de ícone).
- **Liga-se com:** T18b (barrinha de durabilidade no ícone), T18c (ícones dos minérios), T19 (comida nova), T20
  (barra de prática na ficha). Fazer a T06b antes delas evita refazer textos e ícones.

## Decisões abertas (do criador)

1. **O que a Bolsa Simples dá além do H?**
   - A) **compartimentos:** um bolso de ervas (H) e um bolso de comida (tecla nova, por exemplo G, come a melhor comida
     para o que falta agora);
   - B) **preparar consumíveis fora da fogueira:** amassar erva com raiz e fazer um emplastro que cura mais;
   - C) **uma fileira "à mão"** na própria bolsa: 3 itens escolhidos ficam no topo e aparecem ao passar o mouse no HUD.
   Recomendação: **A**. É uma diferença que se sente em toda luta e não cria regra nova de inventário.
2. **Capacidade e peso:** A) continuam fora (recomendado agora); B) capacidade por espaços, com a Bolsa Simples dando
   mais; C) peso que afeta o Vigor. **Nada disso entra sem a sua confirmação**, e um item antigo nunca fica preso.
3. **Fonte:** escolha na prancha. Se nenhuma servir, A) manter a atual; B) uma fonte para títulos e outra para números;
   C) pedir mais candidatas.
4. **Números com vírgula:** "1,1" (como hoje nos textos) ou "1.1"? Recomendação: vírgula, como no português.

## Dados editáveis (proposta)

- `assets/data/plains/plains_hud.json`: `font_body`, `font_title`, `font_numbers` (caminhos), tamanhos por uso
  (`size_body: 8`, `size_title: 12`, `size_min: 8`), `decimal_separator: ","`.
- `assets/fonts/<nome>/` com o arquivo da fonte e a licença (`OFL.txt` ou equivalente).
- `assets/data/plains/plains_items.json → bolsa_simples`: `passive` atualizado e, se a decisão 1 for A,
  `pockets: ["erva", "comida"]`.
- Ações novas em Esc → Controles (`src/Game/Bindings.cs`), por exemplo `eat_best`.

## Critérios de conclusão (jogáveis)

1. A prancha de ícones existe, com cada par em 1× e 4×, em cor e em cinza, e o criador escolheu.
2. Na bolsa, em tamanho real, consigo dizer qual é o sílex e qual é a pedra bruta, qual é o minério e qual é a pepita,
   sem ler o nome.
3. Os minérios que antes eram quadrados genéricos têm ícone próprio.
4. A fonte escolhida aparece na bolsa, na ficha, no Livro, no rodapé, nos ganhos e nos números de combate, com todos os
   acentos, em janela e em tela cheia.
5. A Bolsa Simples faz a coisa nova decidida, explicada na bolsa ("passive").
6. Jornada antiga abre com todos os itens, nenhum bloqueado.
7. O protagonista continua idêntico.

## Exemplos jogáveis

- **No escuro da gruta:** com a luz baixa, abro a bolsa e acho a Raiz Amarga pela forma retorcida, sem confundir com a
  Grama Sangue-de-Coelho.
- **O bolso de comida:** cansado depois da manada, aperto G e o jogo come a carne assada que mais devolve Vigor; o
  rodapé mostra "+32 vigor".
- **A ficha em tela cheia:** abro a ficha em F11 e leio "Ki 65/100" e "Nível 10" no mesmo tamanho e no mesmo traço do
  Livro.

## Prompt pronto para executar

```text
Tarefa T06b do SpiritOfMurin — Bolsa, ícones e tipografia.

Quero reconhecer cada item pela forma, não só pela cor, e ler bem os números em janela e em tela cheia. Quero também que
fazer a Bolsa Simples dê algo a mais do que a tecla H da erva.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T06-inventario-ficha-hud.md, user-docs/tasks/T06b-bolsa-icones-tipografia.md e, da bíblia de arte, só
as seções 7.3 (tipografia) e 7.4 (ícones) de design/art/art-bible.md. Use uma worktree separada e preserve as minhas
edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a compilação final
(dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- Uma prancha HTML de ícones em user-docs/relatorios/: sílex × pedra bruta, minério × pepita, erva × antídoto, picareta ×
  machado, e os minérios sem ícone; cada par em 1× e ampliado, em cor e em cinza, duas propostas por par. Trabalhe a
  silhueta, não só a cor.
- Uma prancha HTML de fontes de pixel livres (confira licença e acentos antes), com "Poção", "Minério", "Nível 10",
  "Ki 65/100" e "1,1" na janela, na tela cheia, na ficha, no Livro, na bolsa e nos números de combate, ao lado da fonte
  atual.
- Depois da minha escolha: os ícones em src/Game/ItemIcons.cs e a fonte trocada num lugar só, com tamanhos em dados.
- A utilidade nova da Bolsa Simples que eu escolher. Não introduza capacidade, peso nem bloqueio de itens antigos sem
  me perguntar.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) A utilidade da Bolsa Simples: A) bolso de ervas e bolso de comida; B) preparar consumíveis fora da fogueira; C) uma
   fileira "à mão".
2) Capacidade e peso: A) continuam fora; B) capacidade; C) peso.
3) A fonte (pela prancha).
4) Vírgula ou ponto nos números.

4. Fechamento
Atualize design/gdd/inventory-sheet-hud.md, a bíblia de arte §7.3 e §7.4 se eu aprovar, o índice dos elementos e as
pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo → campo". Commits
atômicos e push para a main. Envie o link do commit, o das pranchas, o do relatório e "Implementado e compilado. Testes
aguardam solicitação do criador." (só se a compilação passou).
```
