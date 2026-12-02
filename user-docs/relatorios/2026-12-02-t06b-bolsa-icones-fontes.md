# T06b — bolsa, ícones e tipografia

*2026-12-02. Pedido: `promptgpt/pos-t13/01-T06b-bolsa-icones-tipografia.md`. Worktree separada (`t06b`), integrada à
`main`. **Implementado e compilado. Testes aguardam solicitação do criador.** Nenhum teste foi criado ou executado, o
Painel não rodou e o jogo não foi aberto.*

## Resumo

| Parte | Situação |
|---|---|
| Prancha dos ícones | **Feita**: [2026-12-02-t06b-prancha-icones.html](2026-12-02-t06b-prancha-icones.html). Escolha do criador aplicada |
| Prancha das fontes | **Feita**: [2026-12-02-t06b-prancha-fontes.html](2026-12-02-t06b-prancha-fontes.html). Escolha do criador aplicada |
| Ícones novos em `ItemIcons.cs` | **Implementado**, sem mudar nenhum id |
| Marcas da casa da bolsa | **Implementado** (as marcas propostas) |
| Fonte trocada num lugar só, com tamanhos em dados | **Implementado**: Silkscreen, corpo 8 px e títulos 16 px |
| Separador decimal | **Implementado**: vírgula, num campo de dados |
| Bolso de comida da Bolsa Simples | **Implementado**: ação `eat`, tecla G, trocável |
| Capacidade e peso | **Ficaram fora**, como a ficha manda sem a sua confirmação. Nenhum item antigo fica preso |
| Compilação final | `dotnet build`: **0 erros, 4 avisos**, os mesmos 4 antigos (`Inspecao.cs:131`, `Player.cs:390`, `InventarioCheck.cs:159`, `TechCheck.cs:143`) |

## Suas escolhas

| Pergunta | Resposta |
|---|---|
| O que a Bolsa Simples dá além do H | Bolsos: ervas (H) e comida |
| Tecla do bolso de comida | **G** (a da ficha era só exemplo; você escolheu G) |
| Fonte | **C · Silkscreen** |
| Ícones | Como recomendado: Sílex A, Pedra Bruta A, Ferro A, Pepita A, Grama A, **Raiz Amarga B**, Picareta A, Machado A, minérios B, Penas de Jade B, marcas propostas |
| Decimal | **Vírgula** (1,1) |

## O que foi feito

### Pranchas

- **Ícones:** a cena de partida é "mordido na caverna". A bolsa aparece aberta nas abas Consumíveis, Materiais e
  Ferramentas, e há também a barra de atalhos, cada uma em três versões: atual, A e B. Os itens são reais e têm
  quantidades diferentes, com o foco do teclado, o ✓, o número do atalho e a quantidade. Cada par confuso aparece a 1×,
  2× e 4×, em cor e em cinza. Os 11 minérios que caíam no desenho genérico e as Penas de Jade também têm propostas.
  - Um botão troca as marcas atuais pelas propostas.
  - Outro mostra a área livre das marcas.
- **Fontes:** antes da prancha, conferi a licença (OFL 1.1, pelo `OFL.txt` do repositório oficial google/fonts) e os
  acentos de cada fonte, na tabela de caracteres do próprio `.ttf`.
  - Os quadros estão no tamanho de jogo, sem suavização, em ×2 (janela) e ×3 (tela cheia).
  - Contextos: HUD com "Ki 65/100" e "Nível 10", a ficha com o limite do reino e a XP guardada, o Livro, o detalhe da
    bolsa, os números de combate e uma prova de acentos, decimais e números estreitos.
  - A fonte atual aparece ao lado, para comparar.
  - A Pixelify Sans saiu da lista, porque perde os acentos abaixo de 13 px.

### Ícones (`src/Game/ItemIcons.cs`)

- Os desenhos escolhidos viraram **grades de pixels** no fim do arquivo. São as mesmas da prancha. Cada caractere é uma
  cor da paleta, e o contorno de tinta é posto em volta sozinho.
- Itens desenhados de novo:
  - sílex, pedra bruta, minério de ferro e pepita de ouro;
  - as quatro qualidades da Grama Sangue-de-Coelho (o vermelho da ponta diz a qualidade);
  - a Raiz Amarga;
  - picareta e machado, de pedra e lapidados;
  - os 11 minérios de cultivo, que antes eram o quadrado genérico;
  - as Penas de Jade.
- Os outros ícones continuam como estavam. Nenhum id mudou.

### Marcas da casa (`src/Game/BagPanel.cs` → `DrawSlot`)

- A **quantidade** fica numa etiqueta de tinta, embaixo à direita.
- O **atalho** fica numa etiqueta de jade, em cima à direita.
- O que está **na mão** ganha um canto de jade em cima à esquerda (o ✓ saiu).
- O **foco** ganha uma moldura interna de jade.
- O centro da casa fica livre para o desenho.

### Fonte (`src/Game/UiFont.cs`, `assets/data/plains/plains_hud.json` → `font`)

- **Um lugar só:** no início, `UiFont.Apply()` (chamado pelo autoload `Display`) carrega o arquivo de `font.file` sem
  suavização, sem hinting e em pixel inteiro, e o torna a fonte de todas as telas.
  - Com `file` vazio, voltam a fonte padrão do Godot e os tamanhos antigos.
- **Tamanhos em dados:** cada texto passa seu tamanho por `UiFont.Px`.
  - Com a Silkscreen, o que pedia menos de 13 px sai em 8 px (`size_body`).
  - Os títulos dos painéis (Bolsa, Ficha, Livro, Mapa, Controles) saem em 16 px (`size_title`).
  - Os números de combate usam `size_numbers` (8 px) e `size_numbers_big` (16 px, crítico e dano recebido).
  - A Silkscreen tem grade de 8 px. Por isso, só os múltiplos de 8 ficam nítidos.
- **Símbolos que faltam na Silkscreen:** → ↓ − ⋮ ▸ ✓ ✗ vêm da fonte antiga, que fica como reserva.
- O arquivo e a licença ficam em `assets/fonts/silkscreen/` (`Silkscreen-Regular.ttf`, `OFL.txt`).
- Para descartar o jeito que eu tentei antes e não funcionou: o “tamanho fixo” do Godot (`FixedSize`) só vale para
  fontes de bitmap. A Silkscreen é de contorno, então os tamanhos são escolhidos em `UiFont.Px`.

### Separador decimal

- `font.decimal_separator` (",") vale para **todo número mostrado**. No início, o jogo passa a usar o português do
  Brasil com o separador escolhido.
- Os três lugares que escreviam o português na mão agora usam o mesmo campo:
  - `DamageRules.Format`;
  - `BagRules`;
  - a prévia de FOR na ficha.

### Bolso de comida (`src/Plains/PlainsGame.Pockets.cs`)

- A Bolsa Simples ganhou `pockets: ["erva", "comida"]` (`plains_items.json`). O H continua sendo a erva.
- A ação nova `eat` (padrão **G**) come a comida que completa o Vigor que falta: a menor que basta; se nenhuma basta, a
  maior. Assim não se gasta a carne grande à toa.
  - Com o Vigor cheio, nada é gasto.
  - Sem a bolsa, o jogo explica o que falta.
- Teclado e conflitos:
  - a ação entra em Esc → Controles, onde pode ser trocada e onde o conflito é avisado como nas outras;
  - G não conflita com os 8 atalhos (1–6, Q, R) nem com o H;
  - a seleção pelo teclado na bolsa continua igual.
- A barra de atalhos ganha o G, com o desenho da comida que seria comida agora e o total de comida. Com o Vigor abaixo
  da metade, o rodapé mostra "[G] comida".
- O texto da bolsa (`passive`) agora usa a tecla configurada: troque o G e o texto troca junto.
- **O benefício entra uma vez:**
  - ao fabricar a bolsa, um aviso explica os dois bolsos;
  - numa jornada de antes da T06b que já tinha a bolsa, o aviso do bolso de comida aparece **uma vez**, ao carregar;
  - o save guarda o que já foi explicado (`pockets_told`);
  - duas bolsas não somam nada.

## Quero mudar isto → arquivo → campo

| Quero mudar isto | Arquivo | Campo |
|---|---|---|
| A fonte do jogo (ou voltar à antiga) | `assets/data/plains/plains_hud.json` | `font.file` (vazio = fonte padrão do Godot) |
| Tamanho do texto comum | idem | `font.size_body` (8; com a Silkscreen, múltiplos de 8) |
| Tamanho dos títulos dos painéis | idem | `font.size_title` (16) |
| A partir de que tamanho um texto vira título | idem | `font.title_from` (13) |
| Números de golpe comum / crítico e dano recebido | idem | `font.size_numbers` (8) / `font.size_numbers_big` (16) |
| Tamanho dos botões do próprio Godot (pausa) | idem | `font.size_controls` (16) |
| Vírgula ou ponto nos números | idem | `font.decimal_separator` ("," ou ".") |
| Um desenho de ícone (cores ou forma) | `src/Game/ItemIcons.cs` | a grade do id em `Grids` (as linhas e a paleta `Pal(...)`) |
| As cores das marcas da casa | `src/Game/BagPanel.cs` | `Jade`, `Ink` (e o desenho em `DrawSlot`) |
| O que a bolsa deixa à mão | `assets/data/plains/plains_items.json` | `bolsa_simples.pockets` |
| O texto da bolsa | idem | `bolsa_simples.passive` e `description` (`[heal]` e `[eat]` viram as teclas) |
| A tecla padrão do bolso de comida | `tools/godot/setup_input.gd` (e o `project.godot` gerado) | `"eat"` |
| A tecla na sua máquina | no jogo: Esc → Controles | "Comida da bolsa (T06b)" |
| Quanto cada comida devolve | `plains_items.json` | `vigor_now` de cada carne |

## Decisões pendentes

- Nenhuma decisão obrigatória ficou aberta.
- **Se a Silkscreen apertar algum painel:** ela é larga e só tem maiúsculas. Um texto que cabia pode passar da borda ou
  quebrar em mais linhas. A troca é um campo: a Tiny5 (A na prancha) é a mais estreita das quatro. Diga se quiser outra
  fonte ou outro tamanho.
- **Números de combate em outra fonte:** a prancha mostra a Press Start 2P como opção. Hoje os números usam a mesma
  fonte do texto.
- **Os símbolos que faltam** (→ ✓ ✗ −) aparecem na fonte antiga, suavizados. Se destoarem, dá para desenhá-los em
  pixel ou trocá-los por "->" e "x".

## Observação real em jogo

- **Nenhuma.** O jogo não foi aberto nesta entrega. Tudo acima foi implementado e compilado, sem nada visto em jogo. As
  pranchas mostram como deve ficar, simulado no navegador sem suavização.
- Ao abrir o editor, o Godot vai criar `assets/fonts/silkscreen/Silkscreen-Regular.ttf.import`. Esse arquivo pode entrar
  no próximo commit. Sem ele, o jogo lê o `.ttf` direto.

## Roteiro curto para experimentar

1. Abra uma jornada que já tinha a Bolsa Simples. O aviso do bolso de comida deve aparecer uma vez.
2. Aperte **I**:
   - os títulos devem sair em 16 px e o texto em 8 px, na Silkscreen;
   - na aba Consumíveis, procure a Raiz Amarga, que agora é deitada e tem o miolo amarelo;
   - na aba Materiais, compare o sílex com a pedra bruta e o minério com a pepita.
3. Ponha a Raiz Amarga no atalho 1 com a bolsa aberta. A etiqueta de jade aparece em cima à direita, e a quantidade
   embaixo.
4. Corra até o Vigor cair abaixo da metade, com duas carnes assadas diferentes na bolsa. Aperte **G**: deve sair a carne
   que completa o Vigor.
5. Esc → Controles → "Comida da bolsa": troque o G. O texto da Bolsa Simples e a barra de atalhos mudam junto.
6. Aperte **C** (ficha) e **F11**: "Nível 10", "Ki 65/100" e a linha do limite do reino devem estar nítidos, com
   vírgula nos decimais.

## Arquivos

- **Pranchas:** `user-docs/relatorios/2026-12-02-t06b-prancha-icones.html`, `…-prancha-fontes.html`.
- **Fonte:**
  - `assets/fonts/silkscreen/Silkscreen-Regular.ttf` e `OFL.txt`;
  - `src/Game/UiFont.cs`, `HudSettings.cs`, `DisplayManager.cs`;
  - `plains_hud.json`;
  - os painéis e as telas que escrevem texto, com o tamanho passando por `UiFont.Px`: `BagPanel`, `BookPanel`,
    `CombatText`, `ControlsPanel`, `GainFeed`, `MapView`, `NearBar`, `QuickBar`, `SheetPanel`, `TargetMarker`,
    `PlainsHud`, `PlainsGame.Cave`, `PlainsGame.Dungeon`, `PlainsGame.TestMap` e `ValeFx`.
- **Decimal:** `src/Combat/DamageRules.cs`, `src/Items/BagRules.cs`, `src/Plains/PlainsGame.cs`.
- **Ícones e marcas:** `src/Game/ItemIcons.cs`, `src/Game/BagPanel.cs`.
- **Bolso:**
  - `src/Plains/PlainsGame.Pockets.cs`, `PlainsGame.cs`;
  - `src/Items/ItemCatalog.cs` (`Pockets`), `src/Save/SaveGame.cs` (`PocketsTold`);
  - `src/Game/Bindings.cs`, `tools/godot/setup_input.gd`, `project.godot`;
  - `plains_items.json`.
- **Documentos:**
  - `design/gdd/inventory-sheet-hud.md`;
  - `design/art/art-bible.md` §7.3 e §7.4, com a versão anterior em `design/art/historico/2026-12-02-art-bible-v5-antes-da-t06b.md`;
  - `docs/elementos/INDICE.md`;
  - `user-docs/tasks/testes-pendentes.md` (seção "T06b"), `user-docs/tasks/README.md`,
    `user-docs/tasks/T06b-bolsa-icones-tipografia.md`.
