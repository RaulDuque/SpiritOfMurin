# Pacote Criativo 01 — Arco principal, encontros de estrada e estelas

*Autor: Murim Lore & Narrative Writer · Criado em 2026-12-09 · Revisão de consistência com o documento de técnicas e o bestiário em 2026-12-09 · Status: **rascunho para revisão do criador** (nada aqui está implementado; nenhum `.cs` ou asset foi tocado).*
*Escopo: sinopse do arco da Clareira e do Cais da Lanterna até Jianghu; 6 encontros aleatórios; pistas jogáveis (estelas, fragmentos e dicas de treino) para as técnicas T01–T08, alinhadas aos nomes e comandos do documento de técnicas.*

---

## 0. Como ler este documento

**Marcas usadas em todo o texto**

| Marca | Significa |
|---|---|
| **[EXISTE]** | Já está em `design/gdd/` ou `assets/data/`. Citado com a fonte. Não foi alterado. |
| **[NOVO]** | Proposta desta equipe criativa. Precisa de aprovação do criador antes de virar lore oficial. |
| **[SINCRONIZAR]** | Depende de outro autor do Pacote Criativo 01 (mundo, clãs, técnicas, mestres e mobs). |
| ⚑ | Palavra ou fato que depende de outro autor ou de um teste no jogo (direção, ordem, contagem, local). Lista em §5.9. |

**Regras de escrita herdadas do projeto**
- **Pilar 2 (o estilo é seu):** estelas e manuais dão *fragmentos*, nunca receitas. Nenhum texto entrega a sequência inteira.
- **Anti-pilar de texto longo:** toda pista tem uma **linha curta** (a que aparece ao ler) e um **texto longo** opcional (para quem pedir "ler mais").
- **Pilar 3 (o mundo se lembra):** todo encontro grava um fato no estado da jornada (ver §4, coluna "Fato gravado").
- **Cor da pista:** ciano-branco, cortes geométricos de raio constante (`design/gdd/game-concept.md`, Visual Identity Anchor). Nada decorativo usa esse destaque.
- **Solução fora das instruções:** a resposta de cada técnica fica num arquivo `*-SOLUCAO.md` do autor das técnicas, não aqui.

---

## 1. Âncoras de lore que já existem

Tudo abaixo é **[EXISTE]**; o arco novo se apoia nisto sem contradizer.

| Fato | Fonte |
|---|---|
| O jogador é um espadachim cultivador. No Vale de Bambus ele enfrenta o Discípulo da Guarda Fechada, encontra o manual partido, aprende o passo lateral com as pegadas da **Mestra** (túmulo) e vence o **Espadachim Sênior**. | `design/gdd/campaign-prologue.md` |
| O Sênior revive, diz "Você acha que pode me derrotar? Pois vou garantir que não." e explode. O espadachim é lançado para cima das montanhas e acorda na **Planície Verdejante**, sem itens, com o **Livro de Técnicas** selado. | `campaign-prologue.md` §3.2–3.3 |
| No nível 3 as técnicas voltam **Enfraquecidas**. No nível 10 o corpo bate no teto do reino **Reunião de Ki**. Uma pedra gasta junto à esteira fala em três compreensões (Água, Vento, Eco). Reunidas, meditar rompe para o **Refinamento de Ki** e devolve o Disparo de Ki pleno. Reinos: Reunião → Refinamento → Fundação. | `design/gdd/reinos-cultivo.md` |
| **Gruta do Eco** (a 3–5 blocos da clareira), a **Masmorra do Eco** (laje, marca no sulco, Estátua da Mestra, Salto Leve) e a **Masmorra do Sulco** (três portões, Sentido da Pedra, página "As Catorze Estrelas", pista do segundo reino). | `cavernas.md`, `masmorras.md` |
| **Cais da Lanterna**: vila de pescadores na margem oeste do riacho. Pescador Tomé, Tia Lumi, Mestre Brasa (forja e conserto, três peças raras por encomenda). Lanterna vermelha acesa das 18h30 às 6h. Dentro da cerca ninguém ataca. | `design/gdd/vilarejo.md` |
| **Trilha do Riacho** e **Juca dos Covos** (aprendiz de Tomé, sobe do Cais ao primeiro vau). Perigo humano na trilha fica para a T08j. | `promptgpt/T14a-decisoes-pendentes.md` |
| Lugares nomeados da Planície: Clareira do Despertar, Campos das Tocas, Lamaçal das Raízes, Pedras do Riacho, Bosque do Orvalho, Espinhaço dos Lobos, saída para o Vale de Bambus (posto de vigia com uma espada simples). | `user-docs/tasks/T14-npcs-biomas-assentamentos.md` |
| Missão curta "Marcas no curral" (Nilo, Mei, Brasa, Tomé). | `T14` e `vilarejo.md` |
| Materiais raros de forja: Jade da Carpa Celeste, Obsidiana, Couro Casca-de-Ferro. | `vilarejo.md` §3 |
| As oito técnicas T01–T08 têm nome, escola, comando em ações abstratas, custo e vias de descoberta; os seis mestres M01–M06 têm região e lição. As pistas deste documento **seguem** esses dois arquivos, sem alterá-los. | `docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md`, `docs/design/murim/personagens-e-mobs/01-mestres-npcs-e-mobs.md` |
| Mecânicas citadas pelo briefing que **existem**: FOR, INT, CON, AGI, KI (e VIT, SOR), Livro de Técnicas, esfolamento, mineração, forja (Fabricação), Rastreamento, Erboristeria. | `plains-progression.md` §3.2, §3.4 |

> **Atenção, divergência com o briefing:** o briefing cita os atributos **PER** e **VON**. No código e no GDD os atributos são **FOR, VIT, INT, CON, AGI, SOR e KI**. Aqui eu **não uso PER nem VON como gatilho mecânico**. Onde a ideia de percepção aparece, uso o ofício **Rastreamento**; onde aparece vontade, uso **CON + KI**. Se o criador quiser PER e VON como atributos novos, é decisão de sistema (Game Designer), e os encontros do §4 aceitam a troca sem reescrita.

---

## 2. Sinopse do arco principal — "As Marcas que Ninguém Apagou"

### 2.1 Premissa **[NOVO]**

O espadachim perdeu tudo no fim do prólogo. Quem o lançou para longe foi o Sênior, e o Sênior não agiu sozinho. Existe uma ordem que caminha pelo mundo de Jianghu **apagando técnicas**: raspa estelas, queima manuais, desfaz pegadas. Chamam-na, em voz baixa, de **Ordem do Pó** (o pó é o que sobra de uma estela raspada).

A Mestra do Vale deixou **oito Marcas**, duas para cada uma das quatro escolas do mundo (as técnicas ficam espalhadas pelas regiões de forma desigual: Subterrâneo 3, Pântano 2, Costa 2, Serra 1): **Punho e Palma, Lâmina e Espada, Passos Leves, Cultivo Interno de Ki**. São as técnicas secretas **T01 a T08**. Nenhuma está num livro só; cada uma está dividida em fragmentos que só se encaixam para quem **entende**, não para quem copia. O Dao da Espada não é a oitava marca. É o que o jogador faz quando junta as marcas do jeito dele, e o mundo lhe dá um nome.

A Ordem do Pó quer o contrário: que ninguém *entenda* mais nada, e que o que se faz com a espada volte a ser só obediência a um estilo de clã.

### 2.2 O que o jogador sabe e quando

```
 SABE DESDE O INÍCIO          DESCOBRE NO MEIO                 DESCOBRE NO FIM
 ┌──────────────────┐   ┌──────────────────────────┐   ┌─────────────────────────┐
 │ O Sênior me       │   │ Alguém raspa estelas e    │   │ O Sênior era o último   │
 │ lançou longe.     │──▶│ queima manuais. A Mestra  │──▶│ aluno da Mestra e foi   │
 │ Meu Livro está    │   │ deixou oito marcas.       │   │ convencido a "garantir" │
 │ selado.           │   │ As escolas as guardam.    │   │ que ninguém as lesse.   │
 └──────────────────┘   └──────────────────────────┘   └─────────────────────────┘
```

O último ponto é **[NOVO]** e contradiz nada do prólogo: a fala do Sênior ("Pois vou garantir que não") fica ambígua no jogo atual e passa a ter resposta. **Conferir com o criador** se o Sênior deve ser redimível ou vilão final.

### 2.3 Estrutura em atos

O mundo é aberto e o jogador escolhe a ordem das regiões do Ato III. O que o fixa é o **conhecimento** (Pilar 3: portão de conhecimento, não de item-chave), nunca uma porta trancada por item.

| Ato | Lugar | Objetivo | Portão de conhecimento | O que muda nas mãos (Pilar 1) |
|---|---|---|---|---|
| **Prólogo** **[EXISTE]** | Vale de Bambus | Perder para o Sênior e ser lançado para longe | — | Passo lateral, Lâmina Silenciosa |
| **I. A Clareira** **[EXISTE]** | Planície, esteira, Gruta do Eco, Masmorra do Eco e do Sulco | Sobreviver sem nada, chegar ao nível 10, ler a pedra, romper para o Refinamento | Ler a pedra gasta junto à esteira | Disparo de Ki pleno, Salto Leve, Sentido da Pedra |
| **II. O Cais da Lanterna** **[EXISTE + NOVO]** | Cais, Trilha do Riacho | Aprender a vender, consertar e ouvir boatos; achar a primeira *marca raspada* | Reconhecer o selo do Penhasco na espada simples (ver §2.4) | Nenhuma técnica nova; abre o mapa de rumores |
| **III. Quatro margens** **[NOVO]** | Serra das Nuvens, Pântano da Névoa Negra, Costa do Mar Interior, Subterrâneo | Reunir as oito Marcas e descobrir quem as apaga | Cada estela, fragmento e dica só faz sentido junto de outra; nenhuma estela é obrigatória (§5) | T01 a T08 |
| **IV. O Portão de Jianghu** **[NOVO]** | A entrada do mundo grande | Encarar a Ordem do Pó e o Sênior; o mundo dá nome ao estilo do jogador | Ter descoberto pelo menos uma combinação própria | O nome da arte (Pilar 2) |

### 2.4 Capítulos

#### Ato I — A Clareira **[EXISTE]**
Nada novo na mecânica. Duas **cargas de lore** para acrescentar sem mexer nas regras:
- **A pedra gasta junto à esteira** tem uma linha final raspada. Lê-se só: *"…e quem raspou isto não quis que fosse lido."* Planta a ideia da Ordem do Pó sem nomear.
- **A página "As Catorze Estrelas"** (Masmorra do Sulco) já aponta o segundo reino. Ganha um rodapé: *"Duas Marcas por escola. Oito ao todo. Pergunte onde a água pára."* — ponte para o Ato III.

#### Ato II — O Cais da Lanterna **[EXISTE + NOVO]**
O jogador desce o riacho, vê a lanterna vermelha, entra na vila.
- **Pescador Tomé** fala de "gente que sobe do Mar Interior com o sal". O riacho atravessa a Planície e deságua na Costa do Mar Interior, conforme o [mapa de biomas](../mundo/01-biomas-e-exploracao.md).
- **Mestre Brasa** examina a **espada simples do posto de vigia** (a do Vale de Bambus): atrás do guarda-mão há um **selo de forja** que ele reconhece como de uma forja da montanha. *"Isto saiu do Penhasco. Alguém de lá passou por aqui, ou alguém roubou de lá."* **Gancho da Serra.** Na mesma conversa, Brasa mostra a margem raspada de um catálogo (fragmento F-T03, §5.3) e comenta que *"brasa só pega se o fole e o fôlego sopram juntos"* (dica D-T08a, §5.5).
- **Tia Lumi** compra o que o jogador caçou e mostra, sem querer, um papel de embrulho: um **trecho de manual queimado nas bordas** (fragmento F-T05, §5.4). **Gancho do Pântano.**
- **Juca dos Covos**, no vau, vê gente "da névoa" na outra margem. **Gancho do Pântano e da Costa.**

*Saída do ato:* o jogador carrega três pontas soltas e escolhe qual seguir.

#### Ato III-A — Serra das Nuvens e o Clã da Lâmina do Penhasco **[NOVO + SINCRONIZAR]**
- **Região:** montanha de névoa alta, desfiladeiros, vento que desvia projéteis. Minério exclusivo, perigos e pontos de interesse **[SINCRONIZAR com World Architect]**.
- **Clã da Lâmina do Penhasco:** hub de escola marcial, pátio de treino na beira do abismo, hierarquia de discípulos e reputação **[SINCRONIZAR com Sect & Dungeon Designer]**.
- **Conflito:** o clã jura estilo único e proíbe "inventar". O jogador chega com técnicas que o clã nunca viu. A reputação sobe se ele prova domínio, desce se ensina o que aprendeu.
- **Marcas:** **T03** (Lâmina/Espada), com **Hana da Bainha Fria (M03)** no pátio lateral do Clã. O diário do desertor (F-T04, §5.3) aponta para T04, cuja estela fica na Tumba (Subterrâneo).
- **Gancho da Ordem:** uma estela do clã foi raspada *por dentro*, o que só um discípulo do clã faria.

#### Ato III-B — Pântano da Névoa Negra **[NOVO + SINCRONIZAR]**
- **Região:** lama funda, névoa que apaga a leitura do Ki, trilhas de toras como as do Lamaçal das Raízes da Planície **[EXISTE]** em escala maior.
- **Marcas:** **T05 e T06** (Passos Leves), com **Jori das Palafitas (M04)** na Passarela dos Afogados e **Suyin do Sal Silencioso (M05)** no bambuzal. O pântano é onde o passo se aprende: quem pisa errado afunda.
- **Gancho da Ordem:** pegadas de passo perfeito que **não deixam marca**; é o rastro de quem apaga a própria pegada.

#### Ato III-C — Costa do Mar Interior e a Seita da Maré Oculta **[NOVO + SINCRONIZAR]**
- **Região:** maré que descobre uma escada de pedra duas vezes por dia, grutas marinhas, naufrágios.
- **Seita da Maré Oculta:** escola de **Cultivo Interno de Ki** que ensina a respirar com a maré. Só se encontra na maré baixa **[SINCRONIZAR]**.
- **Marcas:** **T07 e T08** (Cultivo Interno), com **Ivo do Barro Morno (M06)**, abade da Seita. T08 não tem estela nem mestre: só dicas (§5.5).
- **Gancho da Ordem:** a Seita nega a Ordem do Pó; mas seu abade tem poeira nas mangas.

#### Ato III-D — O Subterrâneo **[NOVO + SINCRONIZAR]**
- **Região:** caverna de mineração em labirinto de 3 níveis e a **Tumba de Mestre Antigo** com as estelas de T02 e T04 no percurso do Vigia dos Entalhes e a sala do Guardião da Última Vigília. Usa as regras já existentes de armadilha (aviso, ativo, pausa), Estátua-sentinela e atalho que abre por dentro (`masmorras.md`).
- **Marcas:** **T01 e T02** (Punho/Palma), com **Nami do Junco (M01)** na Boca da Névoa e **Ruan das Fendas (M02)** na antecâmara da Tumba; a Tumba guarda ainda a estela de **T04** (Lâmina, a Garça). Punho e Palma ficam aqui porque a Tumba ensina a *bater na pedra e ouvir o que ela responde*.
- **Revelação:** a Tumba guarda uma estela raspada **e** a única que a Ordem não achou: *a que mostra como se reconhece quem raspa.*

#### Ato IV — O Portão de Jianghu **[NOVO]**
Quando o jogador tem *entendimento suficiente* (ao menos uma combinação própria nomeada pelo jogo e a leitura de pelo menos três regiões), um viajante do Cais traz a notícia: **o Portão de Jianghu** fica na saída do último desfiladeiro. O clímax:

1. A Ordem do Pó cerca o Portão para raspar a **estela-mãe** (a que a Mestra deixou para o mundo, não para o clã).
2. O **Sênior** aparece. Sua postura é a Guarda Fechada do prólogo, só que agora o jogador conhece a resposta.
3. O duelo é uma **revanche em três tempos**: o jogador recebe em cada tempo um dos três pedaços que o Sênior ensinou sem querer (o Aparo, o Recuo, a Abertura) e responde com algo que *ele mesmo* montou.
4. **O mundo dá nome ao estilo do jogador.** Aqui o texto final é composto pelo sistema de memória, não escrito à mão: nome gerado a partir das peças usadas (Pilar 2 e 3).

*Final aberto:* Jianghu fica à vista, e o Livro de Técnicas ganha uma página em branco: "A próxima marca é sua."

### 2.5 Linha do tempo resumida

```mermaid
flowchart LR
    P["Vale (prólogo)<br/>perde para o Sênior"] --> A1["I. Clareira<br/>nv.10, ruptura"]
    A1 --> A2["II. Cais da Lanterna<br/>3 pontas soltas"]
    A2 --> S["Serra<br/>T03"]
    A2 --> N["Pântano<br/>T05/T06"]
    A2 --> C["Costa<br/>T07/T08"]
    S --> U["Subterrâneo<br/>T01/T02/T04"]
    N --> U
    C --> U
    U --> J["IV. Portão de Jianghu<br/>Ordem do Pó + Sênior"]
```

> O Subterrâneo é o único destino com ordem implícita: a estela que reconhece a Ordem só faz sentido depois de ter visto raspaduras em pelo menos **duas** das outras regiões.

---

## 3. Elenco mínimo do arco **[NOVO]**

Só entram aqui nomes que sustentam o arco. Mestres ocultos e mobs ficam com o Character & Bestiary Designer.

| Quem | O que é | Onde aparece |
|---|---|---|
| **A Mestra** | Mestra do Vale. Autora das oito Marcas. **[EXISTE]** como túmulo, estátua e pegadas; sem nome próprio no GDD. | Vale, Masmorra do Eco, Subterrâneo |
| **O Sênior** | Último aluno da Mestra. **[EXISTE]** como chefe do prólogo; passado **[NOVO]**. | Prólogo, Portão |
| **Ordem do Pó** | Facção que apaga técnicas. | Em toda parte, sempre pelas marcas |
| **Ivo do Barro Morno (M06)** | Abade da Seita da Maré Oculta e mestre de T07 · Círculo Pequeno do Céu. | Costa do Mar Interior |
| **Um Discípulo do Penhasco** | Representante do Clã da Lâmina do Penhasco, com nome a definir. | Serra |

---

## 4. Seis encontros aleatórios de estrada e de tesouro

### 4.0 Regras comuns

- **Sorteio:** por semente e por bloco, como a fauna; no máximo um encontro a cada 3 blocos andados, nunca dentro de um assentamento nem a menos de 6 ladrilhos de uma pegada protegida **[EXISTE]** (`vilarejo.md`).
- **Sem marcador no mapa.** O encontro se descobre pelo sinal descrito em "Gatilho".
- **Gate por mecânica existente**, nunca por item-chave: FOR, CON, AGI, INT, KI e os ofícios Rastreamento, Minerador, Esfolar, Fabricação, Erboristeria.
- **Entradas dependentes de inimigo humano** (E3) esperam a **T08j** (discípulo errante, bandido de estrada, caçador furtivo). Até lá, ficam desligadas por uma flag.
- **Cada encontro grava um fato** (coluna "Fato gravado") no banco de fatos da jornada, para o mundo lembrar (Pilar 3). Os ids abaixo são propostas.
- **Recompensa:** Moedas (carteira), materiais (esfolamento, mineração, forja), fragmentos de técnica (Livro) ou uma *marca raspada* que alimenta o arco.

### 4.1 Resumo

| # | Nome | Região | Tipo | Resolve por |
|---|---|---|---|---|
| E1 | O Viajante dos Covos Vazios | Planície / Trilha do Riacho | Viajante ferido | Erboristeria, Rastreamento |
| E2 | A Pele Marcada | Planície e arredores | Mapa de tesouro | Esfolar, Rastreamento |
| E3 | O Desfiladeiro das Três Perguntas | Serra das Nuvens | Emboscada de teste | AGI, FOR, CON |
| E4 | A Lanterna que Não Aquece | Pântano da Névoa Negra | Estranho na névoa | INT, KI, Rastreamento |
| E5 | A Escada da Maré Baixa | Costa do Mar Interior | Tesouro por horário | AGI, CON |
| E6 | O Minerador Soterrado | Subterrâneo | Resgate e veio escondido | Minerador, FOR |

---

### E1 — O Viajante dos Covos Vazios *(estrada / viajante ferido)*

- **Onde:** margem oeste da Trilha do Riacho, num ramo curto de vau. **[EXISTE]** o trecho; o personagem é **[NOVO]**.
- **Gatilho:** entre 13h e 17h, sem chuva forte, com o jogador ainda sem ter visitado o Cais **ou** após falar com Juca pela primeira vez. Sinal: um cesto de covos virado e **marcas de arrasto** (visíveis só com Rastreamento Iniciante ou acima; sem isso, só se ouve gemido a 8 ladrilhos).
- **Cena (texto jogável):**
  > Um homem de capa de palha está caído ao lado do cesto. A perna tem um corte feio, de lâmina, não de bicho. *"Não é nada... a capa me salvou."* Ele não olha para você; olha para a mão que escondeu atrás das costas.
- **Escolhas e desfechos**
  1. **Tratar o ferimento** (Grama Sangue-de-Coelho ou Raiz Amarga **[EXISTE]**): ele agradece e deixa **uma página queimada nas bordas** (fragmento F-T05, §5.4). Fato: `enc_e1_ajudou`.
  2. **Perguntar sobre a mão escondida:** com Rastreamento Adepto, o jogador vê **poeira cinza nos dedos**. Ele foge se for pressionado; ninguém é ferido. Fato: `enc_e1_poeira_vista` (dica da Ordem do Pó).
  3. **Passar de largo:** o homem some; no Cais, Tomé comenta que "um dos nossos fregueses não voltou". Fato: `enc_e1_ignorado`.
- **Recompensa:** F-T05 (ou 2 Moedas e silêncio, se ignorado). Sem combate.
- **Dependências:** nenhuma (não é inimigo humano).

### E2 — A Pele Marcada *(mapa de tesouro)*

- **Onde:** qualquer carcaça de caça média ou grande (javali, cervo, lobo) na Planície ou nas bordas das regiões novas.
- **Gatilho:** esfolar com **Esfolar Adepto** ou acima uma carcaça com a flag de sorteio `pele_marcada` (≈ 1 em 12 carcaças). Antes de Adepto, a marca passa despercebida e some com o couro curtido.
- **Cena:**
  > Por dentro do couro, alguém queimou com ponta de ferro quente três riscos e uma linha curva. A linha é a margem de um rio; os riscos são degraus.
- **Escolhas e desfechos**
  1. **Seguir o mapa:** leva a um **esconderijo de bandido antigo** a 2–3 blocos (Planície) ou a uma **laje com sulco gravado** (se o jogador já passou pela Gruta do Eco). Dentro: Moedas, 1–2 materiais de forja (Jade, Obsidiana ou Couro Casca-de-Ferro raros) e **um fragmento** (F-T01 ou F-T02, §5.2).
  2. **Vender o couro marcado a Tia Lumi:** ela compra por 12 Moedas e diz *"couro de gente cuidadosa"*. Fato: `enc_e2_vendido`.
  3. **Levar a Brasa:** ele reconhece o ferro de marcar e diz de que forja saiu. Gancho do Penhasco (§2.4).
- **Recompensa:** variável por escolha 1; informação por escolha 3.
- **Dependências:** [SINCRONIZAR] com World Architect para os pontos de esconderijo.

### E3 — O Desfiladeiro das Três Perguntas *(emboscada de teste)* — **depende da T08j**

- **Onde:** Serra das Nuvens, no único desfiladeiro que une a base do monte ao pátio do Clã da Lâmina do Penhasco.
- **Gatilho:** o jogador entra no desfiladeiro sem **escolta do clã** (convite de discípulo) e com reputação do clã **menor que a de "visitante"** (valor a definir pelo Sect Designer).
- **Cena:**
  > O vento corta em dois tons. Três discípulos descem das pedras sem pressa. O mais novo fala: *"Quem sobe sem convite responde três vezes: com os pés, com o braço, com o fôlego."*
- **Escolhas e desfechos** (três provas, uma por atributo; **não é combate letal**)
  1. **Pés** (AGI): atravessar uma ponte de cordas sob vento lateral.
  2. **Braço** (FOR): erguer e posicionar uma laje no vão.
  3. **Fôlego** (CON + KI): subir correndo um lance de escada de pedra sem tropeçar.
  - **Passou nas 3:** o clã o acolhe como "visitante" e abre o pátio. Fato: `enc_e3_aceito`.
  - **Passou em 1 ou 2:** o clã o deixa subir, mas **de olho**; as lojas cobram +10% por uma estação. Fato: `enc_e3_tolerado`.
  - **Falhou em todas:** é devolvido à base com respeito. Pode tentar de novo no dia seguinte.
- **Recompensa:** acesso e reputação; nunca um fragmento direto.
- **Dependências:** T08j (inimigo humano), Sect Designer (reputação), Game Designer (valor das provas).

### E4 — A Lanterna que Não Aquece *(estranho na névoa)*

- **Onde:** Pântano da Névoa Negra, em trilha de toras, entre 19h e 5h.
- **Gatilho:** névoa densa (clima da T09) **e** o jogador carregando uma tocha ou lanterna acesa. Sinal: uma luz azulada que **parece andar na frente** em linha, sempre a 6 ladrilhos.
- **Cena:**
  > A luz azul para quando você para. Quando você avança, ela avança. Não esquenta, não tem cheiro de fogo. Mais à frente, uma sombra de homem curvado segura uma lanterna igual à sua, mas a chama dele está apagada.
- **Escolhas e desfechos**
  1. **Seguir a luz:** com **INT** suficiente para ler o padrão das toras, ela leva a um **banco seguro** no meio do lamaçal (descanso e Ki). Com INT baixa, leva a lama funda (perde vigor, nunca a vida). Fato: `enc_e4_seguiu`.
  2. **Falar com a sombra** (KI): o homem é um **peregrino afogado** que repete uma frase de manual (fragmento F-T06, §5.4). Quem tem Ki para "ouvir" a frase inteira ganha o fragmento; quem não tem ouve ruído. Fato: `enc_e4_ouviu`.
  3. **Apagar a própria tocha:** a luz some e a névoa fica só névoa; é a escolha mais segura e a menos recompensadora. Fato: `enc_e4_apagou`.
- **Recompensa:** F-T06 (escolha 2), ou nada além da segurança. Sem combate; é o único encontro 100% de leitura.
- **Dependências:** T09 (névoa e noite), World Architect (periculosidade do pântano).

### E5 — A Escada da Maré Baixa *(tesouro por horário)*

- **Onde:** Costa do Mar Interior, uma escada de pedra descoberta pela maré.
- **Gatilho:** maré baixa (a cada ~12 h, janela de ~40 min) e o jogador no ponto certo da costa. Sinal: **a água recua mostrando degraus com algas e uma argola de ferro**.
- **Cena:**
  > Dezoito degraus descem da areia para uma porta de madeira inchada. A argola de ferro tem gravado um círculo quebrado, o mesmo círculo que você viu no selo da espada simples. A maré já começa a voltar.
- **Escolhas e desfechos**
  1. **Descer rápido** (AGI + CON): o jogador alcança o nicho, abre o baú e sai antes da maré. Dentro: **um rolo de bambu selado** (fragmento F-T07, §5.5) e Moedas. Fato: `enc_e5_resgatou`.
  2. **Descer com cuidado e ficar preso na maré:** perde vigor e uma peça de equipamento ganha desgaste; ainda leva o rolo se aguentar a subida. Fato: `enc_e5_quase`.
  3. **Esperar a próxima maré:** o nicho está **vazio**: a Ordem do Pó chegou antes. Só resta a argola quebrada e pó. Fato: `enc_e5_tarde` e uma **marca raspada** (gancho da Ordem).
- **Recompensa:** F-T07; ou desgaste; ou pista da Ordem.
- **Dependências:** World Architect (relógio da maré), Seita da Maré Oculta (o rolo pertenceu a ela).

### E6 — O Minerador Soterrado *(resgate e veio escondido)*

- **Onde:** Subterrâneo, na Caverna de Mineração de 3 níveis, nos desvios de jazida (`cavernas.md` já tem "desvio de mineração").
- **Gatilho:** ruído de pancada ritmada vindo de trás de uma parede (som de picareta) **e** o jogador com picareta equipada. Sinal: três batidas, pausa, três batidas.
- **Cena:**
  > Atrás de um monte de entulho, uma voz abafada: *"Tem alguém? A viga cedeu... não consigo mais empurrar."* Pelas frestas, o brilho de um minério que você não conhece.
- **Escolhas e desfechos**
  1. **Cavar o resgate** (Minerador + FOR): o jogador abre passagem. O minerador (um **velho do Cais** se o jogador já visitou a vila, ou um desconhecido se não) o recompensa com **uma amostra do veio** e conta onde aprendeu a reconhecê-lo. Fato: `enc_e6_resgatou`.
  2. **Resgate e depois cobrar:** o velho dá a mesma amostra, mas conta menos. Sem penalidade mecânica.
  3. **Ignorar e pegar o veio sozinho:** exige a mesma picareta, mas o corredor desaba atrás: o jogador sai por baixo (dano, nunca morte). O minerador morre. Fato: `enc_e6_deixou`; o velho deixa de aparecer no Cais.
- **Recompensa:** material de forja exclusivo do Subterrâneo **[SINCRONIZAR]**, **uma nota de mineração** (pista do Subterrâneo) e, no caso 1, uma indicação sobre uma estela da Tumba (F-T01 ou F-T02, §5.2).
- **Dependências:** World Architect (minério exclusivo do Subterrâneo), Sect Designer (planta da caverna).

---

## 5. Estelas, fragmentos e pistas de treino — alinhados às técnicas T01 a T08

Fonte dos nomes e comandos: [documento de técnicas](../tecnicas/01-artes-marciais-e-combos-secretos.md), seções 4, 7 e 8. Fonte dos mestres: [bestiário](../personagens-e-mobs/01-mestres-npcs-e-mobs.md). **Nenhuma técnica, comando, custo ou requisito foi alterado aqui.** Só as palavras das pistas foram ajustadas.

### 5.1 Convenções

- **Técnicas oficiais** (nome, escola, comando em ações abstratas, vias de descoberta do documento de técnicas):

| ID | Técnica | Escola | Comando | Vias do documento de técnicas |
|---|---|---|---|---|
| T01 | Palma do Rio Parado | Punho e Palma | `[lock]` + `[ki]` x2 em 0,5 s | estela dos bambus · treino com javali |
| T02 | Raiz que Racha a Pedra | Punho e Palma | `[sneak]` + `[cut]` | estela da tumba · treino de terra |
| T03 | Fio Contra o Aparo | Lâmina e Espada | `[parry]` e, em 0,3 s, `[cut]` | treino (cinco aparos) |
| T04 | Garça que Gira | Lâmina e Espada | segurar `[cut]` 0,5 s e soltar | estela da garça · experimentação em campo aberto |
| T05 | Três Pegadas no Junco | Passos Leves | `[step]` x3 em zigue-zague | pedra de quatro pegadas |
| T06 | Vento Sem Rastro | Passos Leves | `[lock]` + `[sneak]` + `[step]` | estela do bambu · treino de esquiva |
| T07 | Círculo Pequeno do Céu | Cultivo Interno de Ki | `[lock]` + `[ki]` parado 3 s | estela de cultivo · observação |
| T08 | Brasa do Dantian | Cultivo Interno de Ki | `[reinforce]` + `[ki]` juntos, Vigor ≥ 40 | experimentação |

- **Quatro tipos de pista**, todos opcionais entre si:
  - **E-T0x · Estela:** pedra gravada. Linha curta + texto longo ("ler mais"). Ciano-branco, cortes geométricos de raio constante.
  - **F-T0x · Fragmento:** papel, tira de pano, diário ou voz encontrados **fora** do lugar de origem (encontros do §4, Cais, Seita). Antes chamado "M-T0x"; **renomeado** para não colidir com os mestres **M01–M06** do bestiário.
  - **D-T0x · Dica de treino ou de experimentação:** fala de NPC, gesto de mestre ou cena de ambiente que aponta *o que tentar*, nunca *como apertar*. Não é item nem texto lido.
  - **Mestre (M01–M06):** demonstração e prática, conforme a condição de discipulado do bestiário.
- **Regra de ouro: nenhuma estela é obrigatória.** Toda técnica tem **pelo menos duas vias independentes**, exceto onde o documento de técnicas só prevê uma (T03 por treino, T05 pela pedra, T08 por experimentação; ver §5.8). Estela raspada nunca fecha uma via (§5.7).
- **Pistas são fragmentos (Pilar 2).** Nenhum texto dá a sequência inteira nem cita botões. Usam imagens de pé, mão e sopro. Quando o documento de técnicas diz que a estela "mostra os dois toques" (T01), o texto traz "duas vezes", não o comando.
- **Livro de Técnicas:** uma ficha única por técnica, mesmo se o jogador aprender por mais de uma via (bestiário). Cada ficha traz um **Texto do Livro ao descobrir** (linha curta, sem o comando: o comando aparece depois de aprender, pela interface do Livro).
- **⚑ = a conferir.** Palavra ou fato que depende do autor das técnicas, do World Architect ou do Lead Dev. A lista completa está em §5.9.
- **Cuidado de nomenclatura:** `T01…T20` também são as tarefas de produção. Sugestão: `TEC-01…TEC-08` no jogo. Aqui mantenho T01–T08 conforme o pedido.
- **Tom:** curto, imperativo, um pouco enigmático; depois de ler, o jogador sempre consegue *tentar* algo.

---

### 5.2 Punho e Palma — T01 e T02 (Subterrâneo)

> **Mão vazia ⚑.** O documento de técnicas propõe que Punho e Palma só disparem com a mão vazia. As pistas de T01 e T02 repetem essa ideia em imagem ("a mão limpa"), para o jogador não descobrir pela falha.

#### T01 · Palma do Rio Parado — `[lock]` + `[ki]` x2

**E-T01 — Estela "A Palma que Não Treme"** *(nome do documento de técnicas)*
- **Onde:** bambuzal acima da Boca da Névoa, a entrada do Subterrâneo ⚑ (o documento diz só "perto dos bambus"; o abrigo de Nami fica sob as raízes desse bambuzal).
- **Linha curta:** *"A palma que não treme pergunta duas vezes antes de o rio passar."*
- **Texto longo:**
  > Olhe para quem vem até ele ter certeza de que vem. Então a mão pergunta, e pergunta de novo, depressa, antes que o rio chegue. Só a mão vazia sabe parar a água.
- **Entrega:** manter o olhar no alvo, *duas* perguntas rápidas, mão vazia. **Não entrega:** botões, janela de 0,5 s, Ki.

**D-T01 — Treino com o javali (Nami do Junco, M01, Boca da Névoa)**
- **Cena:** Nami bate **dois dedos no remo** enquanto fala. Fala curta: *"O javali conta antes de vir: bufa, raspa, vem. Pare a conta dele com a palma, não com o corpo. Três vezes, e a palma aprende."*
- **O jogador entende:** olhar para o bicho, esperar o aviso, responder com a palma ao aviso de investida. A batida dupla de Nami espelha os dois toques sem dizê-los.
- **Fora do mestre:** Juca dos Covos diz no vau que *"o javali bufa antes de vir; quem bufa de volta passa ileso"* ⚑ (ainda vago; só uma imagem).

**F-T01 — Página do Minerador Cantor** *(encontros E2 e E6)*
- **Suporte:** folha de papel de arroz em mina, letra de minerador.
- **Linha curta:** *"Quem para o rio não empurra: espera o rio mostrar a margem."*
- **Texto longo:**
  > Anotado para quem vier: o antigo da tumba nunca soltava a vista do que vinha. Quando o bicho decidia, a mão perguntava duas vezes, curto, e o bicho voltava como quem esqueceu o caminho. Estava sempre de mão limpa. Ferro na mão desfaz a pergunta.
- **Entrega:** esperar a decisão do inimigo, resposta curta, mão vazia. **Não entrega:** número de toques exato (a estela já diz "duas vezes").

**Texto do Livro ao descobrir:** *"Palma do Rio Parado. Olhe até o aviso, pergunte duas vezes, com a mão vazia."*

---

#### T02 · Raiz que Racha a Pedra — `[sneak]` + `[cut]`

**E-T02 — Estela do Punho no Chão** *(estela de tumba com um punho batendo no chão)*
- **Onde:** Tumba de Mestre Antigo, antecâmara de Ruan. É **uma das duas estelas** que o Vigia dos Entalhes (B11) reconhece ao ser cruzado sem parada; a outra é a de T04 (§5.3) ⚑.
- **Linha curta:** *"Abaixe-se para que a pedra não saiba de onde você veio."*
- **Texto longo:**
  > A raiz não bate: ela insiste. Desça até a terra reconhecer o seu peso, e então bata, e bata no mesmo lugar, até ela entender. Mão aberta, nunca ferro. A rachadura é para quem pisa, não para a rocha: nenhum veio se abre por ela.
- **Entrega:** postura baixa + golpe, repetição no mesmo ponto, mão vazia, e que **não serve para minerar**. **Não entrega:** raio, custo, Vigor.

**D-T02 — Treino de terra (Ruan das Fendas, M02, antecâmara da Tumba)**
- **Cena:** Ruan sopra a poeira de uma laje e diz: *"Terra mole aprende; pedra, não. Escolha um ponto de terra e volte a ele. Três vezes."* Em seguida, mostra com a mão a poeira que se levanta em anel.
- **O jogador entende:** agachar, golpear o mesmo ponto de terra, três vezes.

**F-T02 — Nota de Discípulo de Punho** *(encontro E2, ou na Seita da Maré Oculta)*
- **Suporte:** tira de pano com caligrafia apressada.
- **Linha curta:** *"Meu mestre dizia: a raiz racha a pedra porque insiste, não porque pesa."*
- **Texto longo:**
  > Passei um inverno agachado, batendo no mesmo palmo de chão. Pensei que fosse castigo. No fim do inverno a terra abriu como fruta madura. O treino que a raiz faz também não faz barulho.
- **Entrega:** insistência no mesmo ponto, postura baixa.

**Texto do Livro ao descobrir:** *"Raiz que Racha a Pedra. Desça, e bata onde já bateu. A terra cede a quem insiste."*

---

### 5.3 Lâmina e Espada — T03 (Serra) e T04 (Subterrâneo, pista narrativa na Serra)

#### T03 · Fio Contra o Aparo — `[parry]` e, em 0,3 s, `[cut]`

> **Sem estela, por desenho.** O documento de técnicas só prevê treino (cinco aparos). Mantive assim: o jogador aprende a técnica fazendo, e as pistas só *apontam* o que treinar.

**D-T03 — Treino dos cinco aparos (Hana da Bainha Fria, M03, pátio lateral do Clã do Penhasco)**
- **Cena:** Hana dá o ritmo batendo com a bainha na pedra do pátio e diz: *"Aparar não é parar. É abrir uma porta de um tempo curto. Quem entra nela corta mais longe do que o braço."* O jogador só entende "aparo, depois corte, logo".
- **Dica de progressão (Livro):** o Livro mostra uma linha parcial em cada aparo bom: após o **primeiro**, *"o aparo é o começo de algo"*; após o **terceiro**, *"algo se abre logo depois dele"*; no **quinto**, o anúncio da técnica. **⚑ Depende do estado "pista parcial" do Livro (§6.2).**

**F-T03 — Margem do Catálogo de Forja** *(Brasa, no Cais; ou encontro E2)*
- **Suporte:** margem de um catálogo, parcialmente raspada **de dentro** (gancho da Ordem do Pó).
- **Linha curta:** *"Ferro que aparou ainda sabe onde o outro está. Responda antes que ele esfrie."*
- **Texto longo:**
  > (…raspado…) logo depois do aparo, a lâmina tem um instante em que o corte sai maior do que o braço (…raspado…) quem usa esse instante ganha alcance sem ganhar peso.
- **Entrega:** a ideia de "logo depois do aparo" e o ganho de alcance. **Não entrega:** o tempo exato nem o botão.

**Texto do Livro ao descobrir:** *"Fio Contra o Aparo. Depois do aparo, corte antes de o ferro esfriar."*

---

#### T04 · Garça que Gira — segurar `[cut]` 0,5 s e soltar

**E-T04 — Estela da Garça** *(estela de tumba com uma garça girando)*
- **Onde:** Tumba de Mestre Antigo, segunda estela do par que o Vigia dos Entalhes (B11) reconhece. A primeira é a de T02 (§5.2).
- **Linha curta:** *"A garça só gira quando o lago a cerca."*
- **Texto longo:**
  > Um golpe que espera dentro do peito não pergunta quantos são. Segure o corte até a água parar; solte quando todos estiverem ao alcance da asa. Quem solta cedo é só um corte comum.
- **Entrega:** segurar o corte e soltar; contexto de ser cercado. **Não entrega:** a duração de 0,5 s, o custo, nenhum botão. ⚑ "Segure" depende da seção 8, item 5 do documento de técnicas.

**D-T04 — Experimentação em campo aberto** *(sem mestre, conforme o bestiário)*
- **Cena:** Hana, ao ver uma roda de discípulos treinando, comenta: *"Quando três te cercam, o braço quer girar. Deixe-o querer, uma vez."* O comentário vale como convite para tentar, **não ensina** a técnica (Hana ensina T03, não T04).
- **O jogador entende:** em campo aberto, com mais de um inimigo perto, vale *segurar* o golpe em vez de repeti-lo.

**F-T04 — Diário do Discípulo Desertor** *(achado no Pântano ou na Costa, fora dos encontros fixos)*
- **Suporte:** diário curto, páginas arrancadas.
- **Linha curta:** *"Fui cercado em campo aberto e o corpo girou sozinho. Foi a única vez."*
- **Texto longo:**
  > O clã ensina dois movimentos e um respiro. Eu nunca consegui o terceiro. Só uma vez, no campo de bambu, com cinco na minha volta, o corpo esperou o corte inteiro e o soltou de uma vez. Ninguém no clã chama isso de técnica. Eu chamo de lago.
- **Entrega:** campo aberto, vários inimigos, *esperar* o corte. **Ponte:** o "respiro" liga a Lâmina ao Cultivo Interno (T07/T08).

**Texto do Livro ao descobrir:** *"Garça que Gira. Segure o corte até o lago cercar, e solte."*

---

### 5.4 Passos Leves — T05 e T06 (Pântano da Névoa Negra)

#### T05 · Três Pegadas no Junco — `[step]` x3 em zigue-zague, 0,6 s

**E-T05 — Pedra de Quatro Pegadas** *(objeto de descoberta de T05)*
- **Onde:** Passarela dos Afogados, acima do vau, junto de Jori das Palafitas (M04).
- **O que se vê:** quatro marcas de pé claras na pedra, uma de partida e três de caminho, com o junco dobrado ao lado de cada uma. Pisar na ordem certa ensina a técnica (documento de técnicas). Segue o padrão das três pegadas do passo lateral do prólogo **[EXISTE]**.
- **Linha curta:** *"Onde o pé estava, onde o pé foi, onde o pé voltou, onde o pé parou."* ⚑ (se a pedra for lida em texto)
- **Texto longo:**
  > Quem passou aqui contou três vezes sem repetir o lado. O junco se dobrou onde ele pisou e levantou atrás. Não procure uma quarta pegada: ela é o lugar onde você estava.
- **Entrega:** três passos, sem repetir o lado, e que a quarta marca é a partida ⚑. **Não entrega:** o botão nem a janela de 0,6 s.

**D-T05 — Aposta de chá (Jori das Palafitas, M04)**
- **Cena:** Jori aposta chá sobre quem chega com o pé seco e diz: *"Pé seco são três tábuas, e nenhuma na mesma linha da outra."* Ele mostra a pedra e deixa o jogador tentar.
- **O jogador entende:** três passos, alternando.

**F-T05 — Página queimada nas bordas** *(encontro E1 · Tia Lumi no Cais)*
- **Suporte:** metade de manual de papel de arroz, bordas carbonizadas.
- **Linha curta:** *"O primeiro passo escolhe. O segundo desmente. O terceiro volta."*
- **Texto longo:**
  > (…queimado…) o junco só deixa passar quem não se repete: o lado que o primeiro passo escolheu, o segundo nega, e o terceiro confirma que o segundo tinha razão (…queimado…) quem aprende não pode mais ser seguido. A **Ordem** gosta de quem não deixa marca.
- **Entrega:** três passos, alternância ("escolhe, desmente, volta") ⚑. **Gancho da Ordem do Pó.**

**Texto do Livro ao descobrir:** *"Três Pegadas no Junco. O primeiro escolhe, o segundo desmente, o terceiro volta."*

> **Observação:** o documento de técnicas prevê **uma só via** para T05 (a pedra). Os fragmentos e Jori apontam para ela; nenhuma estela é necessária. Se o criador quiser uma segunda via (por exemplo, treino com a ponte de toras), é decisão do autor das técnicas ⚑.

---

#### T06 · Vento Sem Rastro — `[lock]` + `[sneak]` + `[step]`

**E-T06 — Estela do Passo sobre a Névoa** *(estela na mata de bambu)*
- **Onde:** bambuzal em terra firme, a caminho da Aldeia Afundada, onde Suyin do Sal Silencioso (M05) sopra a concha ⚑ (o documento diz só "mata de bambu").
- **Linha curta:** *"Quem some não corre: abaixa-se sob o aviso e anda depois."*
- **Texto longo:**
  > O aviso é o presente do inimigo: veja-o chegar. Abaixe-se sob ele e dê o passo; o vento leva só quem já se fez leve. As folhas que se erguem à sua volta são o sinal de que você já foi.
- **Entrega:** olhar o alvo que vai atacar, abaixar, depois o passo. **Não entrega:** o Ki gasto, os 1,5 s de sumiço. ⚑ "abaixar-se" e "andar depois" dependem dos itens 3 e 4 da seção 8 do documento de técnicas.

**D-T06 — Treino de esquiva (Suyin do Sal Silencioso, M05)**
- **Cena:** Suyin sopra a concha quando começa a demonstração: o som marca o aviso. Fala: *"A concha avisa, o corpo abaixa, o pé anda. Três vezes, e o vento aprende você."*
- **O jogador entende:** esquivar-se de avisos de ataque, com o corpo baixo, três vezes.

**F-T06 — Frase do Peregrino Afogado** *(encontro E4)*
- **Suporte:** voz, recitada pela sombra; fica no caderno.
- **Linha curta:** *"…baixe antes de andar. Quem baixa não deixa rastro."*
- **Texto longo:**
  > Antes de dar o passo, lembre do último e faça-o mais baixo. O rastro fica no chão só para quem sabe lê-lo; quem baixou antes de passar deixa pouco para ler.
- **Entrega:** a ordem (baixar, depois passar) e a ponte para **Rastreamento** [EXISTE] (o rastro que "só quem lê pegadas acha").

**Texto do Livro ao descobrir:** *"Vento Sem Rastro. Veja o aviso, abaixe-se, e ande. O inimigo procura o que já passou."*

---

### 5.5 Cultivo Interno de Ki — T07 e T08 (Costa do Mar Interior)

#### T07 · Círculo Pequeno do Céu — `[lock]` + `[ki]` parado 3 s

**E-T07 — Estela do Mestre Sentado** *(estela de cultivo)*
- **Onde:** parede interna da Seita da Maré Oculta, visível só na maré baixa. [Cidade da Maré e Seita](../vilas-e-dungeons/01-cidades-clas-e-tumbas.md)
- **Linha curta:** *"Sente-se onde ninguém precisa de você. Conte até o mar contar."*
- **Texto longo:**
  > O mestre não respira: espera o ar entrar. Fique parado, olhe para nada e deixe o Ki subir da barriga até a cabeça. Quem se mexe antes do fim da conta ainda não aprendeu a esperar.
- **Entrega:** ficar parado, sem alvo, esperar uma conta ⚑ (a "conta do mar" é uma imagem; se for "três", o texto longo aceita "três ondas"). **Não entrega:** botões, os 3 s, o custo.

**D-T07 — Observação de repouso (Ivo do Barro Morno, M06, e Tia Lumi no Cais)**
- **Cena (Ivo):** interrompe a conversa para ouvir o sino da maré e diz: *"O sino não bate em ninguém e mesmo assim se faz ouvir. Sente-se um instante e olhe para o mar que sobe."*
- **Cena (Lumi):** *"Dá pra recuperar sem chá, filho: quem espera junto ao fogo, sem bater em nada, vê o Ki voltar sozinho."* Imagem do documento de técnicas: parar e recuperar Ki duas vezes sem golpes.
- **Dica de progressão (Livro):** após a **primeira** recuperação em repouso, linha parcial: *"o corpo sabe voltar sozinho"*; na **segunda**, o anúncio. **⚑ Depende do estado "pista parcial".**

**F-T07 — Rolo de Bambu da Maré** *(encontro E5)*
- **Suporte:** rolo de bambu selado com cera de abelha.
- **Linha curta:** *"Quem descansa duas vezes sem bater em ninguém descobre que o descanso também é golpe."*
- **Texto longo:**
  > A Seita guarda em segredo: o Ki que ninguém bate volta, e o que volta bem cuidado volta com juros. O abade diz que o corpo que aprendeu a esperar não precisa mais de chá.
- **Entrega:** a ideia de repouso como ganho; ponte para o chá de erva **[EXISTE]**.

**Texto do Livro ao descobrir:** *"Círculo Pequeno do Céu. Fique parado, sem alvo, e deixe o céu devolver o que o corpo gastou."*

---

#### T08 · Brasa do Dantian — `[reinforce]` + `[ki]` juntos, Vigor ≥ 40

> **Sem estela, por desenho.** O documento de técnicas diz "experimentação". As pistas abaixo apontam para o *corpo cheio e as duas mãos juntas* sem dar botão nem número. **Nunca** usam o verbo "segurar", para não colidir com o Disparo Concentrado (item 1 da seção 8 do documento de técnicas).

**D-T08a — Brasa, no fole da forja (Mestre Brasa, Cais)** **[NOVO]**
- **Cena:** *"Brasa só pega se o fole e o fôlego sopram juntos. É segredo de forja e de gente."* (Brasa fala da forja; o jogador pode ou não ligar a pista ao corpo.)

**D-T08b — O abade e a brasa (Ivo do Barro Morno, M06)**
- **Cena:** depois de conversar com o jogador com Vigor alto, Ivo comenta: *"Seu corpo está cheio. Cheio é o momento em que uma brasa acende sozinha, se as duas mãos se tocarem."* ⚑ "cheio" é deliberadamente vago, para não dar o número 40.

**F-T08 — Nota do Abade** *(entregue por Ivo a quem merece a Seita)*
- **Suporte:** tira de seda dobrada em oito.
- **Linha curta:** *"Meu mestre dizia: a brasa do ventre só acende com o corpo cheio e as duas mãos juntas."*
- **Texto longo:**
  > Raspei uma estela porque a Ordem me prometeu a Seita em troca. Não cumpriram. Do que apaguei restou uma frase: a brasa do ventre. Eu a deixei de fora de propósito, porque quem a descobre sozinho não precisa de nenhum mestre.
- **Entrega:** corpo cheio + duas mãos juntas; gancho narrativo da Ordem (o abade confessa uma raspadura, sem dizer qual).

**Texto do Livro ao descobrir:** *"Brasa do Dantian. Corpo cheio, duas mãos juntas: a brasa acende e queima no ventre."*

---

### 5.6 Matriz de vias por técnica

| ID | Estela | Treino ou experimentação | Mestre (bestiário) | Fragmento |
|---|---|---|---|---|
| T01 | E-T01 (bambuzal da Boca da Névoa) ⚑ | D-T01 (javali) | M01 Nami do Junco | F-T01 |
| T02 | E-T02 (Tumba, antecâmara) | D-T02 (terra) | M02 Ruan das Fendas | F-T02 |
| T03 | **nenhuma (por desenho)** | D-T03 (5 aparos) | M03 Hana da Bainha Fria | F-T03 |
| T04 | E-T04 (Tumba, 2ª estela) ⚑ | D-T04 (campo aberto) | **nenhum (por desenho)** | F-T04 |
| T05 | pedra de quatro pegadas (Passarela dos Afogados) | — | M04 Jori das Palafitas | F-T05 |
| T06 | E-T06 (bambuzal de Suyin) | D-T06 (esquiva) | M05 Suyin do Sal Silencioso | F-T06 |
| T07 | E-T07 (Seita, maré baixa) | D-T07 (observar) | M06 Ivo do Barro Morno | F-T07 |
| T08 | **nenhuma (por desenho)** | experimentação | **nenhum (por desenho)** | F-T08 |

Cada técnica tem pelo menos duas pistas **fora** do lugar de origem; o que o jogador lê numa região completa o que viu em outra, sem entregar a sequência. Quem leu os fragmentos de Serra, Pântano e Costa percebe a ponte "respiro → Ki" (T04 → T07/T08).

```
 T01/T02/T04  Subterrâneo ──(raspaduras)──┐
 T03          Serra ──────(diário F-T04)──┤
 T05/T06      Pântano ────(F-T05, F-T06)──┼──▶ Ordem do Pó e Portão de Jianghu
 T07/T08      Costa ──────(Nota do Abade)─┘
```

### 5.7 Quando a pista é raspada **[NOVO]**

Se o jogador chega a um lugar depois da Ordem, a estela aparece **raspada**: sem texto longo, e a linha curta mostra só *"…e quem raspou isto não quis que fosse lido."* A estela raspada:
- **Não fecha a via.** O treino, o mestre e o fragmento da mesma técnica continuam disponíveis (§5.6). A técnica **continua aprendível**.
- **Dá uma pista de quem raspou** (poeira cinza, pegada que apaga a si mesma), alimentando o arco.
- **Nunca é aplicada a T03, T05 e T08** (as vias únicas ou sem estela), para não criar bloqueio.

### 5.8 Mapa de descoberta por região e uso dos mestres

| Região | Técnicas | Pistas e mestres |
|---|---|---|
| Subterrâneo | T01, T02, T04 | Bambuzal da Boca da Névoa (E-T01, Nami), Tumba de Mestre Antigo (E-T02 e E-T04; Ruan; B11 reconhece as duas estelas) |
| Serra das Nuvens | T03 (e a pista F-T04) | Pátio lateral do Clã (Hana); sem estela |
| Pântano da Névoa Negra | T05, T06 | Passarela dos Afogados (pedra, Jori), bambuzal de Suyin (E-T06, D-T06); F-T06 vem do E4 |
| Costa do Mar Interior | T07, T08 | Seita (E-T07, Ivo); D-T08 e F-T08; F-T07 vem do E5 |
| Cais da Lanterna | dicas para T03, T07, T08 | F-T03 (Brasa), D-T07 (Lumi), D-T08a (Brasa) |

O **Pilar 1** (aprender é a recompensa) fica preservado: quem passa por todas as regiões aprende por mais de um caminho, e quem insiste num só já tem um.

### 5.9 Tabela de conferência **[SINCRONIZAR]** (⚑)

A conferência é só **"sim / não / ajustar para X"**. Nada abaixo altera uma técnica.

| # | Item | O que o texto assume | A conferir com |
|---|---|---|---|
| 1 | T01 e T07 partem do mesmo `[lock]` + `[ki]` (seção 8, item 2 do documento de técnicas) | T01 = olhar o alvo, duas batidas rápidas, mão vazia. T07 = parado, sem alvo, longa espera. O texto os distingue por **alvo × sem alvo** e **rápido × parado**. | Martial Arts & Ki Designer |
| 2 | T07/T08 × Disparo Concentrado (segurar mais de 0,22 s) | Textos de T08 usam "juntas", nunca "segure". T07 usa "fique parado". | idem; Lead Dev |
| 3 | T04: segurar `[cut]` ainda não verificado no jogo (item 5) | "Segure o corte e solte." Se mudar, só troca o verbo. | idem |
| 4 | T05: quatro marcas × três passos | A quarta marca é a de partida. | idem; World Architect |
| 5 | T05: onde está a pedra | A trilha passa pela Passarela dos Afogados (Pântano, com Jori). Local confirmado no documento de biomas. | Conferido |
| 6 | T06 × passo lateral e dash (itens 3 e 4) | "Abaixe-se sob o aviso e ande depois." Se a prioridade mudar, só troca a ordem das palavras. | Martial Arts & Ki Designer |
| 7 | T08: Vigor ≥ 40 | "Corpo cheio", sem número. Se o limite mudar, os textos não mudam. | idem |
| 8 | Mão vazia (T01 e T02) | Os textos repetem "mão vazia" ou "mão limpa". | idem |
| 9 | Locais das estelas | E-T01 no bambuzal da Boca da Névoa; E-T02 e E-T04 são as duas estelas da Tumba (as que o B11 reconhece); E-T06 no bambuzal de Suyin; E-T07 na parede da Seita. | World Architect; Sect Designer |
| 10 | T05, T08 sem estela; T04 sem mestre | Por desenho do documento de técnicas e do bestiário. | idem |
| 11 | Livro de Técnicas: estado "pista parcial" | As dicas de progressão de T03 e T07 precisam dele. Sem o estado, são cortadas e as outras pistas bastam. | Game Designer; Lead Dev |
| 12 | Nomenclatura | Fragmentos usam `F-T0x`, mestres usam `M01–M06`. As técnicas mantêm `T01–T08` neste pacote. | Producer |

> **Regra:** se uma sequência final mudar, o Lore Writer só reescreve as palavras marcadas (⚑). Os parágrafos foram escritos de modo que trocar uma direção, um verbo ou um número **não quebre o resto**.

---

## 6. Ganchos, dependências e sincronização

### 6.1 Ganchos que o arco oferece a outros autores

| Gancho | Para quem | O que se pede |
|---|---|---|
| Riacho desemboca no Mar Interior | World Architect | Confirmar a geografia ou propor outra rota fluvial |
| Selo de forja do Penhasco na espada simples do posto de vigia | World Architect, Lead Dev | Decidir se a espada fica num objeto do mundo (arte) ou só num diálogo de Brasa |
| Pátio de treino na beira do abismo e reputação do clã (E3) | Sect & Dungeon Designer | Definir a reputação mínima que o E3 exige; E3 abre o caminho até Hana (M03) |
| Seita só visível na maré baixa | World Architect, Sect Designer | Relógio de maré compatível com `DayNight` |
| Mestres M01–M06 e as vias de T01–T08 | Character & Bestiary Designer | **Alinhados** (§5.6). T04 não tem mestre instrutor. Em T08, Ivo e Brasa dão pistas, e a descoberta vem pela experimentação. |
| Ordem do Pó e as pegadas que se apagam | Bestiary Designer | Mobs "caçadores de marca" (artistas marciais hostis) |
| Tumba de Mestre Antigo com duas estelas lidas no mesmo percurso | Sect & Dungeon Designer | Conferido. O Vigia dos Entalhes (B11) reconhece E-T02 e E-T04. |
| Nome do estilo do jogador no final | Game Designer | O texto final do Ato IV deve vir do sistema de memória |

### 6.2 Dependências técnicas e de design

| Dependência | De quem | Efeito se atrasar |
|---|---|---|
| **T08j** (inimigo humano) | Game Designer / Lead Dev | E3 fica desligado; o Clã (e Hana, M03) só pode ser alcançado por outro caminho |
| **T14b** (missões curtas e memória dos NPCs) | Lead Dev | Os fatos `enc_*` não são lidos pelos NPCs até lá; ficam gravados no estado mesmo assim |
| **T09** (clima, névoa, noite) | Lead Dev | E4 não dispara; F-T06 pode ser entregue por outro caminho (Suyin e a estela do bambuzal bastam para T06) |
| **T13** (reinos) | Já existe | Ato I usa só o que já está implementado |
| **Livro de Técnicas** | Já existe | Precisa de um estado novo para "pista parcial" (fragmento sem técnica); decisão de sistema |
| Conflitos de comando (seção 8 do documento de técnicas) | Martial Arts & Ki Designer | Textos com ⚑ ficam a conferir (§5.9) |
| Mestres, mobs e materiais | Character, Bestiary, World | Recompensas do §4 podem mudar de nome |

### 6.3 Perguntas para o criador **[uma por vez, quando quiser]**

1. **A Ordem do Pó e o Sênior:** o Sênior pode ser redimido na revanche final, ou é só vilão?
2. **PER e VON:** quer esses atributos no jogo? Hoje os encontros usam Rastreamento e CON+KI no lugar.
3. **Fim:** o nome do estilo do jogador sai só do sistema, ou o jogo tem um nome fixo para a arte "oficial" da Mestra?
4. **Nomenclatura:** prefixar técnicas como `TEC-01…TEC-08` para não colidir com as tarefas T01–T20?

---

## 7. O que este documento **não** faz

- Não edita `.cs`, assets, cenas ou dados do jogo.
- Não altera nome, comando, custo, requisito ou efeito de nenhuma técnica. Só escreve as pistas.
- Não decide números de balanceamento (custos de Ki/Vigor, duração de janelas, reputação mínima).
- Não resolve a sequência de nenhuma técnica; só dá fragmentos.
- Não nomeia o Sênior, a Mestra nem os discípulos. Os mestres M01–M06 e o abade Ivo usam os nomes do bestiário.
- Não substitui o desenho de dungeons, mapas e mobs dos outros pacotes.
