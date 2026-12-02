# Masmorras de tesouro e a Masmorra do Eco (T12)

*Criado em 2026-12-02 (T12). Dados: `assets/data/masmorra/masmorra.json`, `assets/data/lugares/lugares.json`,
`assets/data/combat_techniques.json → salto_leve`. Código: `src/Dungeons/`, `src/Plains/PlainsGame.Dungeon.cs`. Desenhos:
`src/Elements/Masmorra/`. **As soluções (a laje e o comando da técnica) não estão aqui:** ficam em
`user-docs/relatorios/2026-12-02-t12-masmorra-SOLUCAO.md`.*

## 1. Visão geral

A primeira masmorra de tesouro fica atrás da laje da passagem funda da Gruta do Eco (`gruta_do_eco/passagem_funda` →
`masmorra_do_eco`). A laje se abre com uma pista que se aprende dentro da própria gruta, e a abertura fica gravada. Lá
embaixo há um pequeno labirinto gerado pela semente e pelo id do lugar: seis ou sete salas em volta, armadilhas que se
leem pelo desenho, um desvio opcional, a Estátua da Mestra como sentinela, um baú com Moedas, materiais e um fragmento de
técnica, e uma porta que se destranca por dentro e encurta a volta.

## 2. Fantasia

O jogador volta à laje que não abriu e reconhece no desenho dela algo que viu na toca. Experimenta, erra e vê a pedra
responder. Quando acerta, a laje afunda. Lá embaixo, ele para antes de cada sala: olha a armadilha completar um ciclo,
nota a placa afundar sob o pé e sai a tempo, atravessa a galeria no próprio ritmo. Decide se vale entrar no desvio por
um brilho. Reconhece a postura da Mestra numa estátua que acorda e precisa aprender o ritmo dela. No tesouro, puxa a
tranca de uma porta e percebe que está de volta à primeira sala. É o momento em que o labirinto faz sentido.

## 3. Regras

**3.1 Decisões do criador (2026-12-02)**
- **A entrada da primeira masmorra:** a laje pede duas ações que o jogador já conhece, deduzidas de uma marca na gruta e
  de um enigma na própria laje. As próximas masmorras vão ter outras formas de entrar.
- **A sentinela:** uma estátua que lembra a Mestra (a postura do prólogo), com ritmo próprio.
- **O fragmento:** movimento, um salto leve (Qinggong básico).
- **Armadilhas:** dano normal; podem levar ao desmaio (acorda na esteira, como sempre; o que foi feito lá dentro fica).
- **Tesouro:** 60 Moedas pela carteira e o ouro como material comum (`pepita_ouro`), mais os materiais do baú.
- **Outros selos:** o desmoronamento e a grade das cavernas geradas continuam fechados, com a pista da T11, até o criador
  escolher como funcionam.

**3.2 A laje e a marca**
- A laje só responde quando a passagem leva a uma masmorra que existe em `lugares.json` (hoje, a Gruta do Eco).
- **A marca na parede da toca:** um sulco inteiro que começa numa concavidade e termina num anel. De tempos em tempos,
  uma luz fraca corre por ele, sempre no mesmo sentido. Com E, a frase vai para o caderno. O lado da concavidade é fixo
  pela semente e pelo lugar.
- **A laje:** o mesmo desenho, com um trecho partido. Com E, o jogador lê o enigma gravado (`seal.inscription`).
- **Toda tentativa responde na pedra:** a luz corre pelo sulco e se apaga onde falta algo, com faíscas e poeira. Cada
  tentativa custa `seal.ki_cost` de Ki.
- **Aberta:** a laje afunda no chão, `Opened["passagem_funda"]` fica gravado na memória da gruta, o caderno e o mapa
  ganham a descida. Com E nos degraus, o jogador desce.
- **Jornada antiga:** quem já tinha a pista da T11 continua com ela; a marca e o enigma completam o que falta.

**3.3 A planta (pura: semente + id do lugar)**

| Sala | Papel | O que se percebe |
|---|---|---|
| Antessala | os degraus de volta à gruta; a primeira armadilha | dos degraus, longe da faixa, se vê um ciclo inteiro dos dardos |
| Corredor das placas | a bifurcação: segue para a galeria ou desce ao desvio | lajes um pouco mais altas; uma afunda sob o pé e levanta poeira |
| Galeria | 2–3 faixas de lâmina ou dardo, defasadas no tempo | o trilho se move ou a abertura acende; há uma pausa |
| Desvio (opcional) | uma jazida grande (habitat `dungeon`, mineração de sempre) e um brilho | o brilho se vê da porta; uma faixa de dardos e uma placa pesada guardam |
| Passagem (às vezes) | a sétima sala, entre a galeria e a sentinela | o eco duplo dos passos |
| Câmara da sentinela | a Estátua da Mestra no centro de um anel | a postura, a poeira nos ombros, os olhos |
| Sala do tesouro | o baú; atrás, a porta do atalho com a tranca deste lado | a porta leva de volta à antessala |

- **Espelho:** a semente decide de que lado ficam as placas e o tesouro; cada sala se desloca até `jitter` px e varia de
  tamanho até `size_jitter`.
- **Alcançável sem o atalho:** antessala → placas → galeria → (passagem) → sentinela → (portão) → tesouro. O portão desce
  quando a estátua cai.
- **O atalho:** um corredor do tesouro até a antessala, fechado por uma porta de pedra. A tranca fica no lado do tesouro;
  do lado da antessala a porta é lisa. Destrancada, fica aberta para sempre (`Opened["atalho"]`) e aparece no mapa.
- **Reconhecer pelo chão:** cada sala tem o seu piso (lajes gastas, ladrilhos quadrados, lajes compridas, entulho, anel,
  ladrilhos com friso dourado), um braseiro e uma frase na primeira vez (`room_words`).
- **Mapa (M):** mostra as salas vistas, os corredores entre elas, os que levam a salas ainda não vistas (tracejado com
  "?"), a subida, o baú fechado, a jazida de pé e, depois de aberto, o atalho.

**3.4 As armadilhas**
- **Cada uma tem aviso, fase ativa e pausa**, com um sinal próprio que funciona com o som desligado:
  - **placa:** afunda e levanta poeira; depois, as pontas sobem no círculo atingido;
  - **lâmina:** um brilho corre para fora da fenda e a lâmina sobe no trilho; depois, ela varre a faixa;
  - **dardo:** a abertura acende e solta um pó; depois, os dardos cruzam a faixa.
- O som reforça o início do aviso (`warn`; a placa, `stone`).
- **Modo em dados (`mode`):** `ciclo` repete sozinha; `pisar` dispara quando alguém pisa e se rearma depois da pausa;
  `uma_vez` dispara uma vez e fica gasta para sempre (`Disarmed`).
- **Desarmar (`disarmable`):** com [use] durante a pausa, a armadilha fica desarmada para sempre.
- **Um disparo, um contato:** cada disparo tem um número. Ficar parado na placa por vários quadros conta como um contato
  só.
- **Modo de Assistência:** desenha o círculo ou a faixa com a **mesma geometria** e os **mesmos tempos** de
  `TrapCycle.Contains`/`TryHit`: no aviso o preenchimento cresce, e no ativo fica forte.
- **No ar** (o salto leve), as placas não sentem o pé. Lâminas e dardos acertam do mesmo jeito.

**3.5 A Estátua da Mestra** (`masmorra.json → sentinel`)
- **Ritmo:** parada até o jogador chegar a `perceive` → desperta (`wake`: poeira dos ombros, olhos acendendo) → anda
  devagar → ao alcance, o **aviso** (`warn`: a espada erguida, mais poeira, olhos acesos, contorno de ameaça e o "!").
  Durante `track_fraction` do aviso ela segue o jogador; depois a direção trava.
- **Ataque:** um **corte em arco** largo (`reach`, `arc_degrees`, `active`), que conta um contato por corte.
- **Abertura:** longa (`recover`), com trincas de luz na pedra. Aparada de frente, a abertura cresce `parried_extra`.
- **Território:** nunca sai da câmara (`leash`); se o jogador sai, ela volta ao pedestal.
- **Integração:** entra no foco (nome, nível, "Guardiã"), na barra perto do alvo, no corte, no Disparo de Ki e na
  assistência (o arco no aviso e o anel verde-jade na abertura).
- **Ao cair:** vira cacos, dá `drops` e `xp` uma vez, fica caída (`Dead["sentinela"]`) e o portão do tesouro desce.

**3.6 O tesouro e o fragmento**
- **Uma recompensa só:** o baú marca `Opened["bau"]` primeiro e, no mesmo passo, dá as Moedas (pela carteira), os itens e
  a página do fragmento. Apertar de novo, sair, desmaiar ou continuar depois de meditar não repete nem divide o prêmio.
- **O fragmento** entra no Livro como a página "Fragmento do Eco" (estado **Pista**), com uma frase para experimentar. A
  técnica ainda não tem nome, tecla nem números.
- **A primeira execução bem-sucedida** cria a página da técnica (**Salto Leve**: nome, sequência de teclas com os
  controles remapeados e os números de `combat_techniques.json`). A página do fragmento passa a **Decifrado**.
- **Interromper entre os dois momentos:** o Livro guarda o estado da página (Pista ou Decifrado) e a técnica, e o save
  grava o Livro. Por isso volta exatamente onde parou.
- **O salto leve, comparado com os outros movimentos:**
  - **passo lateral:** contorna um alvo travado;
  - **passo longo:** uma arrancada rente ao chão;
  - **andar sobre a água:** Shift sobre a água funda, gastando Ki;
  - **salto leve:** o único que tira o corpo do chão. A sombra fica, o corpo sobe `height`. Não dá invulnerabilidade.

**3.7 Memória (`PlaceState`, por lugar, em `SaveData.places`)**

| O quê | Onde | Id |
|---|---|---|
| Laje: trecho riscado, laje aberta, marca vista | estado da gruta | `Worked["sulco"]`, `Opened["passagem_funda"]`, `Seen["marca"]`, `Seen["selo"]` |
| Salas vistas | estado da masmorra | `Seen["antessala"]`, `Seen["placas"]`… |
| Armadilhas desarmadas ou gastas | idem | `Disarmed["antessala#0"]`, `Disarmed["desvio#1"]` |
| Sentinela | idem | `Dead["sentinela"]` |
| Baú, atalho | idem | `Opened["bau"]`, `Opened["atalho"]` |
| Brilho do desvio | idem | `Collected["desvio"]` |
| Jazida do desvio | idem | `Worked["veio#0"]` |

O estado da Gruta do Eco continua separado: as jazidas rachadas, os bichos abatidos e o beco não mudam ao descer.

**3.8 Rotas**
- **Descer:** pela laje aberta, até os degraus da antessala.
- **Subir:** pelos degraus da antessala, que levam à Gruta do Eco, ao lado da laje e virado para dentro da gruta.
- **Sair da gruta:** pela boca de sempre, aquela por onde se entrou (também a do Mapa de Testes).
- **Desmaiar lá dentro:** acorda na esteira, e a memória fica.
- **Continuar uma jornada:** sempre começa na superfície.

## 4. Fórmulas

- **Mudanças de sala:** `rooms = clamp(rand(rooms_min, rooms_max), 6, 7)` e `espelho = ±1`, os dois com
  `Hash(seed, id + "|masmorra")`.
- **Centro de uma sala:** `(at.x × espelho + U(−jitter, jitter), at.y + U(−jitter, jitter))`; a antessala não se desloca.
- **Meia medida de uma sala:** `size / 2 × (1 + U(−size_jitter, size_jitter))`.
- **Ciclo de uma armadilha:** `warn + active + pause`. As faixas da galeria começam defasadas em
  `ciclo × i / faixas + U(0; 0,2)`.
- **Placa:** dispara com o pé a até `trigger` px do centro; atinge um círculo de `reach` (+ o raio do corpo).
- **Faixa:** atinge quem está a até `width/2` (+ o raio do corpo) da linha, entre 0 e `length`.
- **Arco da estátua:** acerta quem está a até `reach` (+ o raio do corpo) e cujo ângulo em relação ao olhar dela é no
  máximo `arc_degrees/2` (+ `atan(raio/distância)`).
- **Salto leve:** velocidade = `distance / time`; altura no instante `u = t/time` é `sin(πu) × height`.
- **Lado da concavidade:** `Hash(seed, lugar + "|sulco") & 1`.

## 5. Casos de borda

- **Jornada antiga:** carrega com a masmorra intocada e a laje fechada (`Opened` vazio). A pista antiga continua no
  caderno.
- **Selos das cavernas geradas:** a passagem leva a `masmorra@…`, que não está em `lugares.json`. A laje fica como na T11
  (só a pista).
- **Ki insuficiente na laje:** a laje recusa com a mensagem do Ki que falta; nada muda.
- **Desmaiar no meio do baú:** não há meio. A abertura é um passo só.
- **Pisar de novo numa placa `uma_vez` gasta:** nada acontece, nem depois de recarregar (`Disarmed`).
- **A estátua e a porta:** ela não sai da câmara. O portão só desce com ela caída.
- **Mapa de Testes:** a boca do mapa leva à mesma Gruta do Eco, com a mesma memória. De lá, a laje leva à mesma
  Masmorra do Eco, e a subida devolve à boca do mapa.

## 6. Dependências

- **T07** (aviso → ativo → abertura, assistência);
- **T08c** (aparo);
- **T10** (`PlaceState`, `Underground`);
- **T11** (gruta, laje, luz, mapa, desmaio);
- **T05** (mineração das jazidas grandes);
- **T06** (bolsa, alvo do E);
- `Wallet` (Moedas);
- Livro de Técnicas (páginas e estados).

## 7. Botões de ajuste

- **`masmorra.json`:**
  - `rooms_*`, `jitter`, `size_jitter`, `corridor_half`, `rooms.<papel>` (a planta);
  - `plates_*`, `gallery_*`, `traps.<id>` (o ritmo das armadilhas);
  - `sentinel.*`;
  - `treasure.*`, `detour_cache.*` (a tabela do tesouro);
  - `seal.*` (a laje);
  - `light.*`, `room_words`.
- **`combat_techniques.json → salto_leve`:** os números da técnica.
- **`lugares.json → masmorra_do_eco`:** o nome e o tipo.
- **`plains_items.json → pepita_ouro`.**

## 8. Critérios de aceite

1. A laje responde a cada tentativa com luz, faíscas e poeira. A tentativa certa abre a laje, e ela continua aberta
   depois de salvar e continuar.
2. Nas sementes 20261126 e 777, a planta tem 6–7 salas, uma bifurcação, o desvio opcional e o atalho. A entrada, a
   sentinela e o tesouro são alcançáveis sem o atalho.
3. Cada armadilha mostra o seu sinal pelo tempo de `warn` antes do dano. Atravessar na pausa não machuca. Parado numa
   placa, um disparo tira Vida uma vez só.
4. Com o Modo de Assistência, a área desenhada é a mesma do dano.
5. A estátua avisa, ataca em arco e fica aberta. Caída, continua caída, e o portão desce.
6. O baú dá as 60 Moedas (o saldo sobe na hora), os materiais e a página do fragmento, uma vez só. A técnica só ganha
   nome depois da primeira execução.
7. A porta abre só pelo lado do tesouro, leva à antessala e continua aberta depois de recarregar. O mapa mostra o atalho.
8. Subir pelos degraus volta à Gruta do Eco ao lado da laje; sair da gruta volta à boca certa. Desmaiar volta à esteira
   sem duplicar nada.
9. As jazidas rachadas da Gruta do Eco continuam rachadas depois de ir à masmorra e voltar.
