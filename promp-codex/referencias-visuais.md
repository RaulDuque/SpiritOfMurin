# Referências visuais e próximos prompts

**Projeto** Spirit of Murin. **Data** 2026-12-07.

## Prioridade

Comece com uma cena curta na **Trilha do Riacho**, contendo o vau, a curva da margem, o poste e Juca. Compare a cena atual com uma proposta original a 1× e 3×, de dia e ao entardecer. Use Jianghu para profundidade, leitura a 32 px e direção de arte wuxia; use Cainos para composição, agrupamento de objetos e transições. O traçado da T14a já foi implementado e compilado. Representação visual, mapa, Juca e validação de jogo estão pendentes.

## Inventário local

Consulte todas as pastas durante o diagnóstico e registre os arquivos que realmente informam cada escolha. As referências de sistemas futuros ficam disponíveis para a fase em que fizerem sentido.

### Terreno, ruínas e altura

[JianghuImmortalPeaksLite](<../exemple-visual/JianghuImmortalPeaksLite>) · [Pixel Art Top Down - Basic v1.2.3](<../exemple-visual/Pixel Art Top Down - Basic v1.2.3>) · [rocha](<../exemple-visual/rocha>) · [ruinas](<../exemple-visual/ruinas>)

Observe a face vertical de penhascos, a borda por vizinhança, a leitura de escadas, a escala e as sombras de contato.

### Água e margem

[fundo-agua](<../exemple-visual/fundo-agua>) · [tesouros-praia](<../exemple-visual/tesouros-praia>)

Use a correnteza e os seixos como referência do vau. Guarde a vegetação submersa e os tesouros para lagos e margem quando houver uma função clara.

### Vegetação e biomas

[arbusto](<../exemple-visual/arbusto>) · [arvores](<../exemple-visual/arvores>) · [arvores-misticas](<../exemple-visual/arvores-misticas>) · [floresta-sangue](<../exemple-visual/floresta-sangue>) · [planta-frutifera](<../exemple-visual/planta-frutifera>)

Separe silhueta, densidade e contraste da copa; reserve cores fortes e brilhos para plantas ou biomas especiais.

### Cais, interiores e assentamentos

[cenario-casa](<../exemple-visual/cenario-casa>) · [guilda-medieval](<../exemple-visual/guilda-medieval>) · [igreja-dragao](<../exemple-visual/igreja-dragao>) · [loja-medival](<../exemple-visual/loja-medival>) · [culto-dragao-caido](<../exemple-visual/culto-dragao-caido>)

Estude circulação e objetos junto às paredes. Use o Cais como primeira aplicação e guarde as referências monumentais para seitas e cidades.

### Fauna e seres vivos

[animais](<../exemple-visual/animais>) · [animais-2](<../exemple-visual/animais-2>) · [planta-carnivora](<../exemple-visual/planta-carnivora>) · [slime](<../exemple-visual/slime>)

Estude pés no chão, repouso, preparação e recuperação. Priorize os animais existentes; plantas hostis e slimes ficam no repertório para encontros futuros.

### Personagens e inimigos

[orcs](<../exemple-visual/orcs>) · [swordsman-1-3-nao-e-murin](<../exemple-visual/swordsman-1-3-nao-e-murin>) · [Vampiros](<../exemple-visual/Vampiros>)

Compare cadência, silhueta, peso e poses de aviso. Crie figurinos e gestos Murim próprios para Juca e o primeiro rival humano.

### Cavernas e masmorras

[cristais](<../exemple-visual/cristais>) · [dungeon](<../exemple-visual/dungeon>) · [dungeon-morto-vivo](<../exemple-visual/dungeon-morto-vivo>) · [dungeon-objects](<../exemple-visual/dungeon-objects>) · [dungeon-objects-2](<../exemple-visual/dungeon-objects-2>) · [objetos-caverna](<../exemple-visual/objetos-caverna>)

Separe chão seguro, parede, passagem, baú e perigo. Use brilho como indicação de interação ou fenômeno do lugar.

### Interface

[livro-magia](<../exemple-visual/livro-magia>)

Estude borda, miolo e hierarquia no Livro, na ficha, no inventário e no caderno.

## Uso dos arquivos

- **Jianghu Lite.** Abra o projeto separado em `exemple-visual/JianghuImmortalPeaksLite/Godot/project.godot` para estudar a cena e o TileSet Match Corners. A licença local permite uso e adaptação em jogo, veda redistribuir os arquivos e veda uso para treinar IA.
- **Cainos Basic.** Veja `Scene Overview.png` e `Texture/` na pasta correspondente. Os PNGs servem para testes locais. O pacote Unity é parte da demonstração original. A página permite uso em jogos e modificações e restringe a redistribuição do pacote.
- **CraftPix.** As pastas baixadas são referências conforme orientação do criador. Confira a licença específica se for proposto incorporar algum arquivo ao jogo. A licença padrão de freebies permite adaptação e uso em jogos, com restrições à redistribuição da arte.
- Previews e folhas de sprite de terceiros ficam como material de estudo. Crie elementos próprios para a versão implementada conforme o padrão procedural atual. Uma experiência local com arte importada exige decisão explícita sobre escala, estilo e destino dos arquivos.

## Instrução comum aos prompts

Leia `AGENTS.md`, `project.yaml`, `docs/elementos/PADRAO.md`, `docs/elementos/INDICE.md` e a bíblia de arte vigente em `design/`. Confira o status do Git e a implementação atual antes de escolher arquivos. Observe as referências e anote a decisão que elas ajudam a tomar: silhueta, volumetria, contraste, direção dos pés, animação ou composição. Em cada fase mostre os caminhos exatos e o rascunho para aprovação antes de editar. Reuse as classes da família e guarde valores de jogo nos dados. Mudanças visuais usam a escala e a câmera reais do jogo. Compile se houver C# e rode o jogo e os testes conforme o protocolo e a solicitação do criador. Registre PASSOU, FALHOU ou NÃO RODOU com evidência quando houver.

## Prompt 01 — Trilha, vau, poste e Juca

**Início.** Leia as decisões da T14a e os prompts em `promp-codex/01-trilha-do-riacho/`. Escolha um trecho existente com margem, água e aproximação do caminho. Da referência Jianghu, extraia como o contorno e a face vertical comunicam altura. De Cainos, extraia como piso interrompido e margens conduzem o olhar. Compare com as referências de água, pedras, pontes e NPCs. Mostre uma proposta de vau em que água rasa, seixos, correnteza e terra batida indiquem a travessia. Mostre a silhueta de Juca com cesto, andando e levantando o covo.

**Meio.** Após aprovação, desenhe usando os dados da rota existente. Use vizinhança e variações estáveis para conectar trechos entre blocos. Preserve colisão, margens, escavações, lugares protegidos e saves antigos. Ligue Juca ao traçado e à rotina já aprovada. Revele no mapa os trechos descobertos e inclua a entrada de Galeria prevista na T14a.

**Fim.** Quando autorizada, valide a leitura do vau sem legenda em luz diurna e no entardecer, passagem a pé, horário de Juca, desvio de escavação, retorno e retomada do save. Registre três sementes e atualize o relatório da T14a. A comparação deve mostrar onde o jogador percebeu que o caminho continua do outro lado.

## Prompt 02 — Protagonista, rival e fauna

**Início.** Compare Jianghu, Palm Master, Fistmaster, a referência preto e vermelho e as pastas de fauna e inimigos. Escolha uma ação de combate (aviso, golpe e recuperação) e uma ação de fauna (a investida do javali). Mostre a silhueta à escala de jogo e em frente, lado, costas e diagonais. Apresente o que permanece reconhecível sem efeitos.

**Meio.** Com aprovação, use as poses por camadas e famílias de criaturas existentes. Separe pés, centro, arma e efeito de Ki para preservar leitura e alinhamento. Valide primeiro um golpe e uma investida. A implementação do rival depende da base móvel da T14. Consulte `promp-codex/03-maestria-e-travessias/` para manter as janelas de prática e `promp-codex/05-combate-entre-encontros/` para a leitura compartilhada da abertura.

**Fim.** Compare quadros da preparação, contato e recuperação. Registre se o jogador reconhece a ação e se o ponto de dano acompanha a pose. Amplie para outras ações e fauna após o resultado.

## Prompt 03 — Ambientes, Cais, ruínas e cavernas

**Início.** Compare interiores, cais, barcos, pontes, aldeias, árvores, ruínas, cenário wuxia e dungeons do catálogo. Escolha uma única área por rodada: frente do Cais, caminho da Gruta do Eco ou uma sala de masmorra. Faça um rascunho com passagem, bloqueio, ponto de interesse e objeto interativo. Use a ordem de leitura do Cainos e a profundidade do Jianghu.

**Meio.** Com aprovação, desenhe módulos originais de chão, borda, altura e sombra. Reuse o gerador por semente e as áreas feitas à mão. Volumes altos precisam de base e face distinguíveis. Baús precisam de silhueta reconhecível nos estados aberto e fechado. Controle densidade pela função do local e preserve a iluminação própria do jogo.

**Fim.** Compare cenas a 1×, confirme caminhos e colisões, e registre a leitura de baús, portas e obstáculos de dia ou na iluminação da caverna. Use os aprendizados no próximo ambiente.

## Prompt 04 — Interface, ruptura e encomenda do Brasa

**Início.** Compare Xianxia RPG UI Kit com `livro-magia` e o HUD atual. Rascunhe uma tela: ficha no limite do cultivo ou comparação do Machado de Jade. Priorize estados pendentes, espaços legíveis para valor e custo e ícones reconhecíveis sem depender de cor.

**Meio.** Com aprovação, reaproveite os controles e dados existentes. A ficha apresenta o próximo indício da primeira ruptura sem revelar a solução. A interface do Brasa compara golpes e Ki com um alvo de referência identificado, depois a bolsa pode mostrar a previsão para o alvo real. Siga os prompts de primeira ruptura e Machado de Jade já escritos.

**Fim.** Quando autorizado, confira o estado antes e no teto, a descoberta prévia, o caso de Ki insuficiente, leitura em janela e tela cheia e a comparação com controles remapeados. Registre resultado e evidência.

## Registro desta entrega

Planejamento e catálogo. A organização local foi conferida. A primeira rodada proposta é a cena do vau da T14a. Testes de jogo e mudanças de arte aguardam execução autorizada.

## Catálogo de links dos autores

Capturas 1–2: penhascos, transições, paleta e poses do Jianghu. Capturas 3–5: escadas, piso quebrado, muros, agrupamento de objetos e baús do Cainos.

### Personagens, NPCs e fauna

- [free top down orc game character pixel art](https://craftpix.net/freebies/free-top-down-orc-game-character-pixel-art/)
- [free top down hunt animals pixel sprite pack](https://craftpix.net/freebies/free-top-down-hunt-animals-pixel-sprite-pack/)
- [tiny rpg character asset pack](https://zerie.itch.io/tiny-rpg-character-asset-pack)
- [2d pixel art male and female character](https://gandalfhardcore.itch.io/2d-pixel-art-male-and-female-character)
- [wuxia palm master 2d animated martial arts character pack](https://hsdsz.itch.io/wuxia-palm-master-2d-animated-martial-arts-character-pack)
- [384 northern steppe frozen taiga characters](https://hoantdz.itch.io/384-northern-steppe-frozen-taiga-characters)
- [half cyborg chinese wuxia swordsman c7aa](https://www.sprite-ai.art/gallery/half-cyborg-chinese-wuxia-swordsman-c7aa)
- [chinese wuxia cultivator with black and red accents 9cd7](https://www.sprite-ai.art/gallery/chinese-wuxia-cultivator-with-black-and-red-accents-9cd7)
- [free top down animals farm pixel art sprites](https://craftpix.net/freebies/free-top-down-animals-farm-pixel-art-sprites/)
- [free vampire 4 direction pixel character sprite pack](https://craftpix.net/freebies/free-vampire-4-direction-pixel-character-sprite-pack/)
- [free predator plant mobs pixel art pack](https://craftpix.net/freebies/free-predator-plant-mobs-pixel-art-pack/)
- [free slime mobs pixel art top down sprite pack](https://craftpix.net/freebies/free-slime-mobs-pixel-art-top-down-sprite-pack/)
- [top down village farm animals sprite sheet](https://craftpix.net/product/top-down-village-farm-animals-sprite-sheet/)
- [goblin pixel art character sprite pack](https://craftpix.net/product/goblin-pixel-art-character-sprite-pack/)
- [wuxia fistmaster 2d animated martial arts character pack](https://hsdsz.itch.io/wuxia-fistmaster-2d-animated-martial-arts-character-pack)

### Cenário, vilas e biomas

- [tiny swords](https://pixelfrog-assets.itch.io/tiny-swords)
- [jianghu immortal peaks lite](https://infreak.itch.io/jianghu-immortal-peaks-lite)
- [jianghu immortal peaks](https://infreak.itch.io/jianghu-immortal-peaks)
- [mystic woods](https://game-endeavor.itch.io/mystic-woods)
- [world build pack](https://anokolisa.itch.io/world-build-pack)
- [free 100 wuxia xianxia pixel art battlebacks](https://hoantdz.itch.io/free-100-wuxia-xianxia-pixel-art-battlebacks)
- [cultivation flora seeds wuxia asset pack](https://realpoisontree.itch.io/cultivation-flora-seeds-wuxia-asset-pack)
- [chinese wuxia pixel art tileset dlc](https://comshadow.itch.io/chinese-wuxia-pixel-art-tileset-dlc)
- [jianghu is out wuxia top down pixel art by day and by night](https://infreak.itch.io/jianghu/devlog/1735294/jianghu-is-out-wuxia-top-down-pixel-art-by-day-and-by-night)
- [free medieval fortress top down pixel minigame kit](https://craftpix.net/freebies/free-medieval-fortress-top-down-pixel-minigame-kit/)
- [free top down trees pixel art](https://craftpix.net/freebies/free-top-down-trees-pixel-art/)
- [free forest objects top down pixel art](https://craftpix.net/freebies/free-forest-objects-top-down-pixel-art/)
- [free top down bushes pixel art](https://craftpix.net/freebies/free-top-down-bushes-pixel-art/)
- [main characters home free top down pixel art asset](https://craftpix.net/freebies/main-characters-home-free-top-down-pixel-art-asset/)
- [free rocky area objects pixel art](https://craftpix.net/freebies/free-rocky-area-objects-pixel-art/)
- [free rocks and stones top down pixel art](https://craftpix.net/freebies/free-rocks-and-stones-top-down-pixel-art/)

### Água, pontes e cais

- [free bridges top down pixel art asset pack](https://craftpix.net/freebies/free-bridges-top-down-pixel-art-asset-pack/)
- [boats docks pack pixel art 32x32 top down](https://mutterpixel-studio.itch.io/boats-docks-pack-pixel-art-32x32-top-down)
- [free top down seabed objects pixel art](https://craftpix.net/freebies/free-top-down-seabed-objects-pixel-art/)
- [2d pixel fishing village pack dock interior boats npcs](https://craftpix.net/product/2d-pixel-fishing-village-pack-dock-interior-boats-npcs/)

### Masmorras e cavernas

- [free pixel dungeon props and objects asset pack](https://craftpix.net/freebies/free-pixel-dungeon-props-and-objects-asset-pack/)
- [free pixel art dungeon objects asset pack](https://craftpix.net/freebies/free-pixel-art-dungeon-objects-asset-pack/)
- [free 2d top down pixel dungeon asset pack](https://craftpix.net/freebies/free-2d-top-down-pixel-dungeon-asset-pack/)
- [free top down pixel art cave objects](https://craftpix.net/freebies/free-top-down-pixel-art-cave-objects/)
- [glowing cave objects pixel art asset pack](https://craftpix.net/product/glowing-cave-objects-pixel-art-asset-pack/)

### Interface, loja e licenças

- [file licenses](https://craftpix.net/file-licenses/)
- [CraftPix](https://craftpix.net/)
- [xianxia rpg ui kit](https://hoantdz.itch.io/xianxia-rpg-ui-kit)

