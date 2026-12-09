# 01 — Biomas e exploração: a expansão além do Cais

*Status: proposta de design, 2026-12-09. Nada aqui está implementado.*
*Dono: Murim World Architect.*
*Escopo de escrita: `docs/design/murim/mundo/01-biomas-e-exploracao.md`.*
*Fora do escopo: plantas de vilas e dungeons, chefes, loot exato, fauna e técnicas. Esses detalhes ficam em `docs/design/murim/vilas-e-dungeons/`, `docs/design/murim/personagens-e-mobs/` e `docs/design/murim/tecnicas/`.*

## 0. Regra de ouro: o que é real e o que é proposta

| Camada | O que é | Como aparece neste documento |
|---|---|---|
| **Real no jogo** | Planície, Cais da Lanterna, cavernas geradas, Masmorra do Eco, Masmorra do Sulco, mineração, esfolamento, forja do Mestre Brasa, Livro de Técnicas e os atributos atuais | Citado como base, sem prometer mudança |
| **Dado que já existe no repositório** | Mithril, carmesim, pedra espiritual, veios grandes e os habitats `caverna`, `dungeon` e `tumulo` | A expansão usa esses dados; hoje os veios grandes só aparecem no mapa de testes |
| **Proposta deste documento** | Os quatro biomas, PER e VON, maré, miasma, frio de altitude, facções, itens, receitas, pontos de descanso e o poço secreto do Cais | Marcado com "(proposta)" quando o nome ou a regra ainda não existe |
| **Fora deste documento** | Plantas de sala, chefes, números de dano, loot exato, código C#, cenas e assets | Aponta o arquivo irmão ou o dono |

**Regra de conflito:** se uma ideia daqui divergir de um GDD já implementado, o GDD vence. Este arquivo é uma camada de mundo, não uma reescrita de sistemas.

## 1. Como ler

- **1 ladrilho** = 32 px. **1 bloco** = 16 ladrilhos = 512 px. É a mesma conta de `clima-e-agua.md`.
- **Tempo a pé** usa a velocidade base de 105 px/s, sem bônus de AGI e sem terreno difícil.
- **POI** é ponto de interesse: um lugar com leitura própria, tesouro escondido e, quando faz sentido, altar ou entrada de caverna. Cada bioma tem exatamente três.
- **Porta** é o que o jogador precisa saber ou fazer para passar. Não é uma chave mágica nem um marcador no mapa.
- **Volta** é a rota de retorno garantida. Nenhuma rota principal é de mão única.
- **Proposta** é tudo o que ainda não existe no código ou nos dados. Onde há dúvida, o texto diz "hoje" e "proposta" na mesma linha.

## 2. Visão macro

O Cais da Lanterna é a dobradiça. O riacho desce da **Serra das Nuvens**, atravessa a Planície e alarga na **Costa do Mar Interior**. A oeste, o **Pântano da Névoa Negra** é o leito antigo que o rio abandonou. Sob os três, o **Subterrâneo** guarda as veias de minério, as tumbas e a cidade que afundou.

O jogador vê os três destinos do portão do Cais antes de escolher: a silhueta azul da serra, o brilho do farol na costa e a névoa que sobe do juncal. Nenhum deles é um corredor. Cada bioma tem uma silhueta, um recurso, um verbo de travessia e uma facção próprios.

```
                         N
        +----------------------------------+
        |         SERRA DAS NUVENS         |
        |  Mirante do Falcão               |
        |  Clã da Lâmina do Penhasco       |
        |  Templo dos Sinos                |
        |  (3 entradas da mina)            |
        +----------------+-----------------+
                         | Trilha do Penhasco
                         |
 O +---------------------+---------------------+ S
   | PÂNTANO DA          |  VILA DO CAIS       | COSTA DO MAR
   | NÉVOA NEGRA         |  (hub, seguro)      | INTERIOR
   | Passarela / Aldeia  |                     | Farol / Seita
   | Lago / Tumba        |                     | Naufrágios
   +----------+----------+----------+----------+----------+
              |                     |                     |
              +------ Canal dos Juncos -------------------+
                                    |
                    +---------------+---------------+
                    |          SUBTERRÂNEO          |
                    |  Caverna de Mineração (3)     |
                    |  Tumba de Mestre Antigo       |
                    |  Cidade Submersa / Ecos       |
                    +-------------------------------+
```

```mermaid
flowchart TD
  Cais[Cais da Lanterna]
  Serra[Serra das Nuvens]
  Pantano[Pântano da Névoa Negra]
  Costa[Costa do Mar Interior]
  Sub[Subterrâneo]
  Cais <-->|Trilha do Penhasco| Serra
  Cais <-->|Trilha do Juncal| Pantano
  Cais <-->|Estrada da Maré| Costa
  Serra <-->|Passo da Chuva, opcional| Pantano
  Pantano <-->|Canal dos Juncos| Costa
  Serra <-->|3 entradas de mina| Sub
  Pantano <-->|2 entradas de tumba| Sub
  Costa <-->|3 grutas de maré| Sub
```

**Regras de desenho da macroestrutura**

1. **Uma porta, uma lição.** Cada bioma ensina um verbo diferente: a Costa ensina a esperar a maré; o Pântano, a ler o caminho na névoa; a Serra, a medir o vão e o vento; o Subterrâneo, a orientar-se sem horizonte.
2. **Uma facção, um recurso.** O Clã domina o mithril e a forja pesada; a Seita domina o nácar e a água; o Pântano dá ervas e ferro de lodo; o Subterrâneo dá as pedras espirituais e as três chaves.
3. **Nada de mundo vazio.** Cada corredor de transição tem um marco de leitura, mas não é um bioma disfarçado. O conteúdo principal fica nos três POIs de cada região.
4. **Sem viagem rápida.** O retorno é sempre possível a pé. O poço do Cais, quando existir, é atalho de dois sentidos, não teletransporte.

## 3. Portas de região e rotas

**Corredor de transição (padrão para todas as rotas):** 2 blocos (1.024 px) de extensão, um marco de pedra em cada ponta, nenhum animal ou objeto gerado a menos de 1 bloco da porta, e o nome da região aparece no mapa na primeira chegada. O marco de retorno sempre aponta para o Cais.

| Rota | Sentido | Como se vai | Tempo a pé | O que muda na volta | Leitura da porta |
|---|---|---|---|---|---|
| Cais ↔ Serra | norte, a montante | Trilha do Penhasco, 3 curvas | ~2,5 min | mesma trilha; à noite, o vento aumenta | estandarte de lâmina e sino de vento |
| Cais ↔ Pântano | oeste | Trilha do Juncal e passarelas | ~2 min | mesma trilha; na cheia, algumas tábuas submergem | juncos claros e sino de boia |
| Cais ↔ Costa | sul, a jusante | Estrada da Maré, 2 vaus | ~2 min | mesma estrada; na maré alta, nadar ou esperar | sino de maré e cheiro de sal |
| Serra ↔ Pântano | noroeste | Passo da Chuva, opcional | ~3 min | mesma passagem; aberta após o teste do Clã | cachoeira e degraus de pedra |
| Pântano ↔ Costa | sudoeste | Canal dos Juncos, dique a pé | ~3 min | mesmo dique; futuro barco em ~1 min | água doce de um lado, salgada do outro |
| Serra ↔ Subterrâneo | vertical | Fenda do Vento (nível 1), Poço da Forja (nível 2) e Poço dos Sinos (nível 3) | 30 a 60 s por nível | escadas e cordas; a câmara selada fica aberta | veio exposto e correntes de ar |
| Pântano ↔ Subterrâneo | vertical | Boca da Névoa (anel superior) e Olho do Lago (anel inferior) | 40 a 80 s | escadas dos anéis; a porta da cidade fica aberta | sino abafado e degraus gastos |
| Costa ↔ Subterrâneo | vertical e maré | Gruta do Farol, Poço da Maré e Fenda da Maré | 30 a 70 s | mesma gruta; na cheia, a saída baixa fecha | sino de maré e água salgada na pedra |
| Subterrâneo interno | três anéis | Mina nível 3 ↔ Cidade; Tumba inferior ↔ Cidade; Cidade ↔ portão do mar | 1 a 3 min | portas de pedra ficam abertas depois das chaves | eco diferente em cada anel |

**Regras de volta**

- **Toda rota principal é de dois sentidos.** Não há porta que feche atrás do jogador.
- **Atalhos opcionais** (Poço dos Sinos, Olho do Lago, Fenda da Maré) também abrem nos dois sentidos depois de descobertos.
- **A maré é a única janela que fecha.** A gruta baixa fica submersa na cheia. O jogador espera, nada ou volta depois; o sino do farol avisa 30 s antes.
- **Desmaio:** hoje o jogador acorda na esteira da clareira. A expansão propõe um **marco de descanso** por região (proposta), para o retorno não ser uma caminhada de 10 minutos. Enquanto ele não existir, a rota de volta é longa e isso é uma decisão de produção, não uma regra fechada.

## 4. Progressão recomendada

As faixas de nível são provisórias. A trava real é o que o jogador aprendeu, a ferramenta que carrega e a rota que já conhece. Nenhuma porta principal depende só de nível.

| Etapa | Região | Nível alvo | Verbo | Recurso que puxa a próxima | Chave da etapa |
|---|---|---|---|---|---|
| 0 | Cais da Lanterna | 1–10 | comércio, forja, conversa | Moedas, jade, obsidiana | nenhuma |
| 1 | Costa do Mar Interior | 8–11 | esperar a maré, andar na água | Nácar, sal, cobre | Chave de Coral |
| 2 | Pântano da Névoa Negra | 10–13 | ler a névoa, atravessar lama | Lótus Negro, ferro de lodo, âmbar | Selo do Mestre, no sarcófago da Tumba acessada pelo Pântano |
| 3 | Serra das Nuvens | 12–15 | medir vão, vencer frio e vento | Mithril, quartzo, gelo eterno | Chave de Bronze |
| 4 | Subterrâneo | 14–18 | orientar-se no escuro, minerar fundo | Pedra espiritual, carmesim, mithril | as três chaves |
| 5 | Portão dos Três Ecos | 18+ | reunir o que aprendeu | nenhum | futuro |

**Rota recomendada, a "rota do pescador":** Costa → Pântano → Serra → Subterrâneo. A Costa vem primeiro porque segue o riacho que o jogador já conhece, ensina a maré sem exigir item raro e dá o nácar que a Seita usa. O Pântano vem depois porque os antídotos da Costa tornam o miasma legível. A Serra fecha a parte de cima com o Clã e o mithril. O Subterrâneo junta as três chaves.

**Rotas alternativas**

- **Rota do duelista:** Serra → Pântano → Costa → Subterrâneo. O Clã recebe bem quem chega com uma lâmina e um teste de coragem. O frio e os vãos pedem Passo Longo pleno cedo.
- **Rota do erborista:** Pântano → Costa → Serra → Subterrâneo. A Erboristeria abre atalhos de névoa e o Lótus Negro vira antídoto antes do primeiro gás.
- **Rota do explorador:** Costa → Serra → Pântano → Subterrâneo. O farol e o templo dão as duas chaves mais fáceis de localizar; o Pântano fica para o fim, quando o jogador já tem luz e antídoto.

**Portas suaves e o que elas pedem**

| Porta | O que pede | Onde se aprende | Se faltar |
|---|---|---|---|
| Grutas de maré | maré baixa ou andar sobre a água (KI) | Seita, farol, prólogo | esperar a maré ou voltar depois |
| Miasma do Pântano | Erboristeria 1 + Raiz Amarga, ou máscara de junco (proposta) | Costa e Planície | ficar nas passarelas seguras |
| Vão de 64/96 px | Passo Longo pleno | Atelier 04, na Planície | usar a volta longa |
| Escuro do Subterrâneo | tocha + Sentido da Pedra | Planície, Masmorra do Sulco | seguir a parede e o mapa |
| Veio grande | picareta e Minerador Iniciante | Planície, mina | minerar veios pequenos |
| Câmara selada | Chave de Bronze | Templo dos Sinos | voltar com a chave |

## 5. Atributos e ofícios

**Conjunto alvo desta expansão:** FOR, CON, AGI, INT, PER, VON e KI. **Hoje a ficha tem** FOR, VIT, INT, CON, AGI, SOR e KI. PER e VON são propostas e não existem no código. Enquanto não existirem, nenhuma rota principal depende deles: tocha, Erboristeria, Rastreamento, Raiz Amarga e altares fazem o papel.

| Atributo | O que faz nesta expansão | Onde pesa | Proposta de número |
|---|---|---|---|
| **FOR** | empurra laje, quebra parede rachada, carrega minério e segura a corda | Serra, Subterrâneo | +6% de dano corpo a corpo já existe; cada ponto reduz 2% no custo de vigor ao escalar, teto 30% |
| **CON** | aguenta frio, gás e veneno; segura o vigor | Serra, Pântano, Subterrâneo | cada ponto reduz 2% no dano de veneno/gás e 1 s no acúmulo de frio, teto 45% |
| **AGI** | equilibra na pedra molhada, corrige o passo na correnteza, sobe escada quebrada | Costa, Serra | cada ponto reduz 2% na penalidade de pedra molhada e correnteza, teto 30% |
| **INT** | lê inscrições, prepara antídotos, entende mapas e mecanismos de maré | Pântano, Costa, Subterrâneo | cada ponto reduz 1 s na leitura e dá +5% no rendimento de antídotos, teto 40% |
| **PER** | vê o caminho na névoa, acha cache, lê a maré e o escuro | todos | cada ponto aumenta 5% no raio de leitura, teto 40%; revela a pista antes do tesouro |
| **VON** | resiste ao miasma, à pressão da tumba e às visões | Pântano, Subterrâneo | cada ponto reduz 3% no acúmulo de miasma/pressão, teto 45%; em 0, o altar ainda funciona, mas a visão mente |
| **KI** | anda sobre a água, acende selos, reforça a ferramenta, paga o passo | Costa, Subterrâneo | os custos atuais continuam; 10 Ki/s para andar na água e 15 Ki por selo de porta |

**Substitutos enquanto PER e VON não existirem**

| Porta proposta | Substituto hoje | Como o jogador lê |
|---|---|---|
| PER na névoa | tocha + juncos claros + Mapa do Juncal | "a névoa fecha, mas o junco claro marca o caminho" |
| VON no miasma | Raiz Amarga + máscara de junco (proposta) + altar | "o ar pesa; a raiz amarga compra 60 s" |
| PER no escuro | tocha + Sentido da Pedra | "sem luz, o mapa só mostra o que você já viu" |
| VON na tumba | altar + oferenda + página | "a pressão empurra; o altar é o lugar de respirar" |

**Ofícios e o que a expansão pede**

- **Esfolar:** as carcaças novas alimentam bolsas, capas, cordas e armaduras leves. O grau muda a qualidade do couro como hoje. A espécie e o drop exato ficam com o Bestiary.
- **Minerador:** os veios grandes já existem nos dados e só nascem em `caverna`, `dungeon` e `tumulo`. A expansão é a primeira a usá-los no mundo jogável. Os bônus de grau continuam: Iniciante +5% de chance, Adepto +1 minério, Mestre +1 minério e +10% de chance.
- **Fabricação:** bolsa impermeável, capa de altitude, corda de junco, máscara de névoa e lampião de cristal são propostas de receita. Nenhuma está implementada.
- **Erboristeria:** antídotos, pasta para frio e máscara de névoa. O Lótus Negro é a planta-assinatura do Pântano.
- **Rastreamento:** ler pegadas no barro, marcas de maré na pedra e fios de junco quebrados. É o que substitui PER na primeira passada.
- **Lenhador:** pinheiro de altitude, salgueiro e mangrove. A madeira de altitude é mais leve e serve para cabos e flechas futuras.

## 6. Clima, corpo e travessia

**Regras globais**

1. **O clima continua o do T09.** A expansão não pede motor novo: pede pesos por região e uma camada local (névoa, frio, maré). Os cinco estados atuais (calmo, vento, chuva leve, chuva forte, tempestade) continuam valendo.
2. **Nenhum perigo invisível.** Todo dano tem sinal de 1 a 2 s antes: som, cor, partícula ou movimento. O jogador que lê o sinal consegue recuar.
3. **Nenhum perigo sem volta.** A rota segura nunca fecha por completo. A maré fecha uma gruta, mas o jogador espera ou volta; o miasma drena, mas não prende.
4. **Custo é pressão, não bloqueio.** Frio, miasma e gás tiram vigor, Ki ou Vida devagar e forçam retorno. Nenhum deles trava a porta principal.
5. **Queda não mata.** Em penhasco, o corpo volta ao último apoio seguro, sem perder item, com 1 s de atordoamento. O susto é o castigo.
6. **A maré é a única janela que fecha.** O relógio fica no farol e no sino da costa. O ciclo proposto é de 6 min: 1,5 min enchendo, 1,5 min cheia, 1,5 min vazando, 1,5 min baixa. Na cheia, a água sobe 2 ladrilhos; na baixa, desce 1. O sino toca 30 s antes de cada virada.

| Região | Clima dominante | Pressão | Regra | Sinal de leitura |
|---|---|---|---|---|
| **Serra das Nuvens** | vento e tempestade | frio, ar fino, pedra que cai | após 90 s exposto, a regeneração de vigor cai 50%; acima da cota 2, passos e cortes custam +20% de vigor; fogueira, abrigo ou capa de altitude zeram o contador. O vento empurra 40 px/s nas lajes. | folhas e poeira subindo, assobio que cresce, pedrinhas pulando |
| **Pântano da Névoa Negra** | calmo, chuva leve e chuva forte | miasma, lama, água que sobe | fora das passarelas seguras, 1 de Vida a cada 6 s (piso 1) e regeneração de Ki em 0; Raiz Amarga, máscara ou altar cortam por 60 s. Chuva forte sobe 1 ladrilho em 2 min e baixa em 5 min. | junco claro na margem, bolha preta na água, sino de boia |
| **Costa do Mar Interior** | vento e tempestade | maré, correnteza, pedra molhada | ciclo de 6 min; a correnteza empurra 40 px/s; pedra molhada reduz a velocidade em 15%; grutas baixas só abrem na baixa. | sino de maré, linha de algas na pedra, espuma nos olhos da gruta |
| **Subterrâneo** | sem clima externo | escuro, gás, desmoronamento | a luz do personagem é o padrão; a tocha soma o raio atual. Gás em bolsão de musgo amarelo: 1 de Vida a cada 5 s. Desmoronamento avisa com poeira e estalo, bloqueia o veio por 1 dia e não mata. | musgo amarelo, poeira fina, eco que muda |

**Nota de tuning:** os números de frio, miasma e gás são pontos de partida. A primeira passada deve medir o tempo de travessia e o custo de vigor com um personagem de nível 10 sem equipamento raro. Se o jogador voltar só para beber água, a pressão está alta demais.

## 7. Serra das Nuvens

**Fantasia:** "subir até o vento esquecer o chão." A serra é o bioma da altura e da medida: o jogador aprende a olhar o vão antes de saltar, a sentir o vento antes de andar na laje e a reconhecer o peso de uma lâmina boa.

**Silhueta:** três faixas de pedra empilhadas, com pinheiros tortos, escadas de degraus irregulares e um mar de nuvens abaixo. De longe, o jogador vê a silhueta do Clã no meio da encosta e o Templo dos Sinos no ponto mais alto. A paleta é azul-cinza, verde escuro e ocre de forja.

**Escala:** 3 faixas (Pé da Serra, Cinturão de Neblina, Cume), 3 POIs, 3 entradas de mina, 2 saídas de superfície (Cais e Pântano). O percurso do pé ao cume leva de 8 a 12 min a pé, com as voltas.

### 7.1 Perigos e travessia

- **Vento:** empurra 40 px/s nas lajes expostas. O jogador pode andar contra, mas o custo de vigor sobe. O vento muda de direção a cada 20 a 40 s; a fumaça da forja do Clã é o indicador.
- **Frio e ar fino:** após 90 s exposto, a regeneração de vigor cai 50%; acima da cota 2, passos e cortes custam +20% de vigor. Fogueira, abrigo, capa de altitude ou o interior do Clã zeram o contador.
- **Pedra que cai:** nas encostas íngremes, uma pedra avisa com poeira e estalo antes de rolar. O jogador desvia para o lado; a pedra não persegue.
- **Vãos:** 48 px (Passo Longo fraco ou salto), 64 px (Passo Longo pleno) e 96 px (só o pleno, na diagonal). O vão de 96 px é o portão do Templo dos Sinos.
- **Escalada:** hoje não existe. A expansão propõe pontos de escalada com corda (proposta) que pedem FOR e uma corda de junco ou cânhamo. Sem corda, o jogador usa a trilha longa; nenhuma rota principal exige escalar.
- **Queda:** volta ao último apoio, sem dano e sem perda de item. O jogador perde tempo, não progresso.

### 7.2 Recursos

| Recurso | Onde | Como se obtém | Para que serve | Estado |
|---|---|---|---|---|
| Minério de ferro | veios pequenos e médios, mina | picareta | ferramentas, peças, pregos | real |
| Quartzo | veios pequenos e médios | picareta | foco, vidro, oferenda | real |
| Carvão | veios pequenos e médios, mina | picareta | forja, fogueira | real |
| Mithril (Pluma de Metal) | veios pequenos na encosta; grandes na mina | picareta | lâminas leves e duráveis | real; o grande só nasce em caverna |
| Resina de altitude | pinheiro de altitude | machado ou coleta | tocha, impermeabilização | proposta de nome |
| Gelo eterno | fendas altas, sombra o ano todo | picareta | têmpera de forja, conserva | proposta |
| Cristal de geada | veios de quartzo no cume | picareta | foco de Ki, lampião | proposta |
| Couro de altitude | cabra-das-nuvens, carneiro de penhasco | esfolar | capa, bornal, coldre | proposta de drop |
| Pena de falcão | falcão-de-vento | esfolar ou coleta | flechas, leque, oferenda | proposta |

**Leitura de mineração:** a Serra é a região do ferro, do quartzo e do mithril. O veio grande de mithril é o prêmio da mina, não da superfície. O jogador que só tem picareta de pedra consegue quebrar o veio pequeno; o grande pede paciência, escora e uma picareta melhor (proposta), mas não uma nova profissão.

### 7.3 Os três POIs

#### POI 1 — Mirante do Falcão

- **Papel:** primeiro mirante, aula de vento e de vão.
- **O que se vê:** uma plataforma de pedra sobre o mar de nuvens, três sinos de vento pendurados num arco de ferro e uma fenda escura atrás. O chão tem marcas de botas antigas.
- **Tesouro escondido:** um cache sob o terceiro degrau. A pista é o desgaste dos sinos: eles batem na ordem 2-1-3, e a marca no metal repete essa ordem. Abrir na ordem certa (PER) revela 40 Moedas, uma Pena de Falcão e a **Página do Vento** (Pista).
- **Altar:** **Altar dos Três Ventos**, encostado no arco. Oferenda de resina ou quartzo. Bênção proposta "Vento nas Costas": +10% de velocidade por 2 min, uma vez por dia. Não é obrigatória.
- **Entrada de caverna:** **Fenda do Vento**, atrás da plataforma. Leva à Galeria Superior da Caverna de Mineração. A fenda tem 48 px e o vento empurra para fora; FOR e CON ajudam, mas a trilha longa do Clã contorna.
- **Porta:** a última curva tem um vão de 64 px. Passo Longo pleno ou a volta longa pela trilha do Clã.
- **Volta:** a mesma trilha. O marco de retorno fica no início da plataforma, com o sino menor apontando para o Cais.

#### POI 2 — Clã da Lâmina do Penhasco

- **Papel:** facção, forja e porta da mina.
- **O que se vê:** uma aldeia fortificada numa saliência, com pátio de treino, forja, torre do sino e estandartes de lâmina. O portão olha para a trilha; o cheiro de carvão chega antes da vista.
- **Tesouro escondido:** o relicário do fundador, atrás da forja. Abrir depois do teste do Clã ou durante a noite (PER/AGI). Contém 80 Moedas, uma amostra de **Lâmina de Mithril** (proposta) e o **Mapa das Veias**, que revela os veios grandes da mina no mapa.
- **Altar:** **Altar do Fundador**, uma espada fincada na pedra. Oferenda de mithril ou quartzo. Bênção proposta "Bênção do Penhasco": +10% de dano com lâminas pesadas por um dia, ou uma página de técnica a definir.
- **Entrada de caverna:** **Poço da Forja**, no quintal. Desce à Galeria do Fundo (mina nível 2). O Clã libera depois do teste; sem isso, o poço tem uma tampa de ferro e um vigia.
- **Porta:** o teste do Clã. Três cortes limpos no poste em 6 s, ou 100 Moedas, ou entrada escondida. O teste é o gancho de facção; a planta da vila e o nome dos campeões ficam no arquivo irmão.
- **Volta:** o portão principal para a trilha. O poço tem escada de corda para a mina.

#### POI 3 — Templo dos Sinos

- **Papel:** templo alto, técnica e entrada secreta da mina.
- **O que se vê:** três sinos de bronze num templo suspenso por correntes de pedra, acima das nuvens. Um sino está rachado. A escada é feita de lajes soltas e o vento assobia entre elas.
- **Tesouro escondido:** o relicário sob o sino maior. Abre quando os três sinos soam na mesma respiração (um pulso de KI ou uma rajada forte). Contém 60 Moedas, o **Sino de Vento** (foco de Ki, proposta), a **Página do Vento II** e a **Chave de Bronze**.
- **Altar:** **Altar do Silêncio**, onde o vento para. Meditar uma vez dá a "Compreensão do Vento" (página do Livro) e uma visão do Poço dos Sinos.
- **Entrada de caverna:** **Poço dos Sinos**, um poço vertical que desce ao Poço Sem Fim (mina nível 3). Precisa de corda (proposta) ou Salto Leve com ledges; sem isso, o jogador vê o fundo e volta.
- **Porta:** um vão de 96 px entre a última laje e o templo. Só o Passo Longo pleno cruza. A rota longa pelo Clã chega ao templo por baixo, mas é mais perigosa.
- **Volta:** a corda do poço tem um gancho de retorno; a escada longa volta ao Clã.

### 7.4 Conexões e ganchos

- **Cais ↔ Serra:** Trilha do Penhasco, dois sentidos, ~2,5 min.
- **Serra ↔ Pântano:** Passo da Chuva, opcional, ~3 min, aberto após o teste do Clã.
- **Serra ↔ Subterrâneo:** três entradas, uma por POI. O jogador pode escolher por onde descer.
- **Gancho do Clã:** o Clã da Lâmina do Penhasco quer provar que a serra não pertence à Seita. O teste, a forja e a disputa de honra ficam no arquivo irmão. Aqui ficam só a porta, o altar e o recurso.
- **Gancho da mina:** o Poço da Forja é a porta "civilizada"; a Fenda do Vento é a porta "de quem achou"; o Poço dos Sinos é a porta "de quem dominou o passo".
- **Status:** nenhuma cena, item ou código da Serra existe hoje. Este bloco é proposta.

## 8. Pântano da Névoa Negra

**Fantasia:** "andar sobre um mundo que afunda." O Pântano é o bioma da leitura: a névoa esconde o caminho, mas os juncos claros, os sinos e as marcas na madeira mostram. O jogador aprende a confiar em pistas pequenas, não em setas.

**Silhueta:** um mar de juncos altos, água preta e telhados afundados. De longe, o jogador vê a torre do campanário e uma luz verde-fraca sobre o Lago do Lótus Negro. A paleta é verde-oliva, preto e âmbar.

**Escala:** 3 ilhas de terra firme (Passarela, Aldeia, Lago), 3 POIs, 2 entradas da tumba, 3 saídas de superfície (Cais, Costa e a opcional Serra). O percurso de uma ponta à outra leva de 10 a 15 min a pé, com as passarelas.

### 8.1 Perigos e travessia

- **Névoa:** reduz o raio de leitura. De dia, o jogador vê o caminho seguro e o próximo marco; à noite, precisa de tocha ou do Mapa do Juncal. A névoa não esconde o chão, esconde a direção.
- **Miasma:** fora das passarelas seguras, 1 de Vida a cada 6 s (piso 1) e regeneração de Ki em 0. Raiz Amarga, máscara de junco (proposta) ou altar cortam por 60 s. O miasma nunca mata; ele empurra o jogador de volta.
- **Lama:** velocidade 0,6× e 1 de vigor por segundo andando. A lama profunda tem uma borda mais clara; o jogador consegue ler antes de entrar.
- **Água que sobe:** chuva forte sobe 1 ladrilho em 2 min e baixa em 5 min. A sala baixa do campanário e o Olho do Lago dependem desse nível.
- **Fogos-fátuos:** à noite, luzes pequenas imitam a passarela. Elas não atacam; levam a uma poça funda. A tocha revela a diferença entre a luz quente e a luz verde.
- **Travessia:** passarelas de madeira, pedras de passo, água rasa e nado. A água funda é lenta e a correnteza do canal empurra 20 px/s. O jogador pode andar sobre a água com KI, mas o Pântano não exige isso para a rota principal.

### 8.2 Recursos

| Recurso | Onde | Como se obtém | Para que serve | Estado |
|---|---|---|---|---|
| Ferro de lodo | bancos de lama, veios pequenos | picareta | ferramentas resistentes à corrosão | proposta |
| Turfa negra | ilhas de junco, camadas fundas | pá | combustível de forja, calor | proposta |
| Lótus negro | Lago do Lótus Negro | Erboristeria ou faca | antídoto, visão, oferenda | proposta |
| Âmbar de pântano | troncos e raízes | coleta | comércio, foco de Ki | proposta |
| Junco de fibra | margens e passarelas | faca | corda, máscara, esteira, cesto e filtro de A02 | proposta |
| Raiz amarga | lama revirada | Erboristeria | antídoto, chá | real |
| Pele de cobra | víbora da grama | esfolar | bolsa, tiras, oferenda | real |
| Ventosa de sanguessuga | água parada | esfolar ou coleta | filtro, antídoto | proposta |
| Couro de jacaré | margens fundas | esfolar | bolsa impermeável, capa | proposta |

**Leitura de mineração:** o Pântano não tem veio grande. O ferro de lodo é uma coleta de superfície, boa para ferramentas baratas e para a forja de Brasa. O prêmio mineral do Pântano está na tumba, não no barro.

### 8.3 Os três POIs

#### POI 1 — Passarela dos Afogados

- **Papel:** primeira passarela, aula de névoa e caminho seguro. Jori das Palafitas (M04) orienta o retorno e a pedra de quatro pegadas de T05, Três Pegadas no Junco.
- **O que se vê:** uma passarela de madeira meio submersa, postes cobertos de musgo e um sino de boia que toca sem vento. Fogos-fátuos desviam quem sai do caminho.
- **Tesouro escondido:** uma bolsa impermeável sob a sétima tábua. A pista é o poste sem musgo na linha d'água. Contém 30 Moedas, Âmbar de Pântano e o **Mapa do Juncal**, que mostra as passarelas seguras no mapa.
- **Altar:** não tem altar. Tem um pequeno santuário de junco onde se deixa uma moeda por passagem segura (flavor, sem efeito).
- **Entrada de caverna:** não. A passarela leva à Aldeia Afundada.
- **Porta:** a passarela é aberta. Fora dela, a lama reduz a velocidade e drena vigor. À noite, os fogos-fátuos imitam o caminho; a tocha e o mapa ajudam.
- **Volta:** a mesma passarela. No fim, um barco de junco marcado (futuro) volta ao Cais pelo canal.

#### POI 2 — Aldeia Afundada

- **Papel:** ruína habitada, altar e entrada da tumba.
- **O que se vê:** telhados e um campanário acima da água, sinos que tocam ao anoitecer, casas acessíveis por telhados e passarelas quebradas. A água bate na porta da casa maior.
- **Tesouro escondido:** a sala alagada do campanário. No nível baixo da água, um baú com 50 Moedas, o **Sino de Bronze** (proposta) e a **Página da Névoa**. Nadar ou andar na água rasa, conforme o nível.
- **Altar:** **Altar da Santa Afogada**, na plataforma do campanário. Oferenda de Lótus Negro. Bênção proposta "Fôlego da Névoa": resistência a veneno por 10 min.
- **Entrada de caverna:** **Boca da Névoa**, no porão da casa maior. Uma escada de pedra desce ao Anel Superior da Tumba de Mestre Antigo.
- **Porta:** a porta do campanário está entupida de detritos (FOR) ou se entra pelo telhado (AGI). A sala alagada depende do nível da água (chuva).
- **Volta:** a escada do porão volta à aldeia. Uma fileira de lanternas marca a passarela.

#### POI 3 — Lago do Lótus Negro

- **Papel:** altar central, tesouro de VON e entrada baixa da tumba.
- **O que se vê:** um lago circular negro, lótus que brilham fraco e pedras de passo que submergem na cheia. A névoa é mais densa no centro e o silêncio é maior.
- **Tesouro escondido:** uma cavidade sob o altar. Abrir com a mente clara (VON, ou queimar um lótus para dissipar a névoa). Contém 70 Moedas, Lótus Negro ×3, o **Anel de Junco** (proposta: reduz o miasma) e a **Página da Névoa II**.
- **Altar:** **Altar da Névoa**, com três tigelas. Oferenda de Raiz Amarga revela o caminho seguro por uma noite; oferenda de Lótus Negro mostra uma visão da tumba.
- **Entrada de caverna:** **Olho do Lago**, um redemoinho que desce ao Anel Inferior da tumba. Só na água baixa (depois da chuva) e com KI para não ser puxado.
- **Porta:** pedras de passo na água baixa. Na cheia, andar sobre a água (KI) ou nadar. VON para o tesouro; sem VON, a visão mente e o baú parece vazio até o jogador voltar com a mente limpa.
- **Volta:** as pedras levam de volta à passarela. Se o jogador cair, a correnteza o devolve à margem, sem dano.

### 8.4 Conexões e ganchos

- **Cais ↔ Pântano:** Trilha do Juncal, dois sentidos, ~2 min.
- **Pântano ↔ Costa:** Canal dos Juncos, ~3 min a pé; futuro barco em ~1 min.
- **Pântano ↔ Serra:** Passo da Chuva, opcional, ~3 min.
- **Pântano ↔ Subterrâneo:** Boca da Névoa (anel superior) e Olho do Lago (anel inferior).
- **Gancho da Tumba:** a Tumba de Mestre Antigo é o labirinto do bioma. Os três anéis, o sarcófago e o Selo do Mestre ficam no arquivo irmão; aqui ficam as duas portas, o altar e o tesouro que dá a página.
- **Gancho do miasma:** o Pântano é o primeiro lugar em que a Erboristeria vira sobrevivência, não só cura. O jogador que veio da Costa com antídoto lê o bioma; o que veio sem, volta.
- **Status:** nenhuma cena, item ou código do Pântano existe hoje. Este bloco é proposta.

## 9. Costa do Mar Interior

**Fantasia:** "seguir o riacho até o mar e aprender que a água tem hora." A Costa é o bioma da paciência ativa: o jogador lê a maré, escolhe a janela e atravessa. O mar não é uma parede; é um relógio.

**Silhueta:** falésias claras, praias de areia escura, um farol inclinado e um mar interior calmo demais para ser oceano. De longe, o jogador vê a luz do farol e as velas da Seita escondidas na gruta. A paleta é azul-petróleo, areia e branco de espuma.

**Escala:** 3 trechos (Farol, Seita, Naufrágios), 3 POIs, 3 grutas de maré, 2 saídas de superfície (Cais e Pântano). O percurso de uma ponta à outra leva de 8 a 12 min a pé, com as marés.

### 9.1 Perigos e travessia

- **Maré:** ciclo de 6 min, com 1,5 min em cada fase. Na cheia, a água sobe 2 ladrilhos; na baixa, desce 1. As grutas baixas só abrem na baixa. O sino do farol toca 30 s antes de cada virada.
- **Correnteza:** 40 px/s nas bocas de gruta e nos canais. Nadar contra ela custa o dobro; andar sobre a água com KI ignora a correnteza, mas gasta 10 Ki/s.
- **Pedra molhada:** velocidade −15%, sem dano. AGI reduz a penalidade. A pedra seca acima da linha de maré é o caminho seguro.
- **Sal e vento:** a tempestade joga espuma e reduz a visão. Não enferruja equipamento nesta versão; isso fica como proposta futura, se o dono de durabilidade quiser.
- **Travessia:** nadar, andar sobre a água, esperar a maré, futuro barco da Seita. Nenhuma rota principal exige barco.

### 9.2 Recursos

| Recurso | Onde | Como se obtém | Para que serve | Estado |
|---|---|---|---|---|
| Sal marinho | poças de maré, rochas secas | coleta | conserva, alquimia, oferenda | proposta |
| Nácar | conchas e carapaças | coleta ou esfolar | foco de Ki, incrustação, comércio | proposta |
| Âmbar marinho | praias e cascos | coleta | comércio, oferenda, foco | proposta |
| Coral de Ki | grutas rasas | faca ou picareta | foco de Ki, lampião | proposta |
| Cobre | rochas da falésia, comércio da Seita | picareta ou troca | bronze, fio, ferramenta | real |
| Estanho | rochas da falésia, comércio da Seita | picareta ou troca | bronze | real |
| Carapaça de tartaruga | tartaruga de riacho e mar | esfolar | bolsa, proteção leve | real |
| Quitina de caranguejo | praia e poças | esfolar | ferramenta, proteção leve | proposta |
| Pele de peixe | peixes grandes | esfolar | bolsa impermeável | proposta |

**Leitura de mineração:** a Costa não é uma mina. O cobre e o estanho aparecem nas falésias e no comércio da Seita, e o sal é a coleta-assinatura. O prêmio mineral está nas grutas de maré, que dão coral e nácar, não veios grandes.

### 9.3 Os três POIs

#### POI 1 — Farol da Maré

- **Papel:** primeira leitura da maré, altar e entrada de gruta.
- **O que se vê:** um farol abandonado numa falésia, a lanterna rachada, a casa do faroleiro e poças de maré na base. O sino toca antes da virada.
- **Tesouro escondido:** o armário da sala da lanterna. A chave está sob uma tábua solta da casa do faroleiro (PER). Contém 40 Moedas, a **Lente de Nácar** (proposta: foco de Ki e luz) e a **Página da Maré**.
- **Altar:** **Altar do Mar**, na base, com oferendas de concha. Oferenda de Nácar dá a "Bênção da Maré" (proposta: andar sobre a água custa metade do Ki por 5 min).
- **Entrada de caverna:** **Gruta do Farol**, na base. Só na maré baixa. Leva à Galeria da Maré, que conecta à Cidade Submersa.
- **Porta:** a escada interna do farol (AGI) ou a escada externa quebrada (FOR + corda, proposta). A gruta espera a maré.
- **Volta:** a porta do farol e a trilha da falésia. O sino avisa antes de a gruta inundar.

#### POI 2 — Seita da Maré Oculta

- **Papel:** facção, técnica de água e portal para a cidade.
- **O que se vê:** uma gruta com lanternas, doca curva e piscina de treino. A entrada fica atrás da cachoeira da falésia ou numa poça de maré. Eles desconfiam do Clã da serra.
- **Tesouro escondido:** o cofre atrás da piscina de treino. Abrir com a confiança da Seita (missão) ou durante a cerimônia (PER/AGI). Contém 90 Moedas, uma amostra de **Lâmina de Nácar** (proposta), a **Página da Maré II** e a **Chave de Coral**.
- **Altar:** **Altar da Maré Oculta**, uma piscina com reflexo da lua. Meditar uma vez dá a "Compreensão da Maré" (página do Livro) e a visão do Poço da Maré.
- **Entrada de caverna:** **Poço da Maré**, no fundo da gruta. Desce à Cidade Submersa. Só na maré baixa e com a Seita de acordo.
- **Porta:** encontrar a entrada (PER), passar no teste da Seita (atravessar a piscina sem tocar o fundo, com KI) ou entrar escondido.
- **Volta:** a doca da Seita para a costa. Um barco (futuro) vai ao Cais.

#### POI 3 — Praia dos Naufrágios

- **Papel:** tesouro de maré, entrada baixa e leitura das correntes.
- **O que se vê:** uma praia de cascos encalhados, ossos brancos e uma costela gigante. Na maré baixa, os barcos são acessíveis; na cheia, eles balançam e mudam de lugar.
- **Tesouro escondido:** a cabine do capitão do "Gaivota Negra". Um cofre com 60 Moedas, Âmbar Marinho ×2, o **Mapa das Correntes** e uma pista da Chave de Coral. A fechadura tem um mecanismo de maré (INT/PER) ou um ninho de caranguejos.
- **Altar:** não tem altar. Há um "farol de ossos" onde marinheiros deixam oferendas (flavor).
- **Entrada de caverna:** **Fenda da Maré**, uma gruta que só abre na maré baixa. Leva ao nível inferior da Cidade Submersa. A correnteza empurra 40 px/s; KI ou timing.
- **Porta:** maré baixa e natação. O cofre só fica acessível quando o navio encalha.
- **Volta:** a trilha da praia. Na cheia, o caminho baixo alaga e o jogador nada ou espera.

### 9.4 Conexões e ganchos

- **Cais ↔ Costa:** Estrada da Maré, dois sentidos, ~2 min.
- **Costa ↔ Pântano:** Canal dos Juncos, ~3 min a pé; futuro barco em ~1 min.
- **Costa ↔ Subterrâneo:** Gruta do Farol, Poço da Maré e Fenda da Maré, todas com janela de maré.
- **Gancho da Seita:** a Seita da Maré Oculta quer manter o portão do mar fechado e testar quem chega de fora. O teste, a doca e a disputa com o Clã ficam no arquivo irmão. Aqui ficam a porta, o altar, a Chave de Coral e o nácar.
- **Gancho da maré:** a Costa é o único bioma em que o relógio do mundo vira porta. O jogador que entende a maré ganha atalhos; o que não entende espera.
- **Status:** nenhuma cena, item ou código da Costa existe hoje. Este bloco é proposta.

## 10. Subterrâneo

**Fantasia:** "o mundo tem um porão, e ele está vivo." O Subterrâneo é o bioma da orientação: sem horizonte, o jogador aprende a ler eco, luz, veio e chão. Cada anel é uma pergunta diferente.

**Silhueta:** três anéis de pedra sob os biomas, ligados por poços e galerias. A mina cheira a carvão e ferro; a tumba, a poeira e incenso velho; a cidade, a água parada e bronze. A paleta é preto-azulada, jade e âmbar de lamparina.

**Escala:** 3 anéis (Mina, Tumba, Cidade), 3 POIs, 8 entradas de superfície (3 da Serra, 2 do Pântano, 3 da Costa) e 1 entrada secreta proposta no poço do Cais. O percurso de uma ponta à outra leva de 15 a 25 min, com as chaves.

### 10.1 Perigos e travessia

- **Escuro:** a luz do personagem é o padrão; a tocha soma o raio atual. Sem luz, o jogador vê o chão imediato e o mapa só mostra o que já viu. O Sentido da Pedra revela salas e veios no raio.
- **Gás:** bolsões em musgo amarelo. 1 de Vida a cada 5 s, sem derrubar abaixo de 1. A tocha não limpa o gás; ventilação, máscara ou altar limpam. A fogueira montada afasta morcegos, mas não o gás.
- **Desmoronamento:** o teto instável avisa com poeira e estalo. Se o jogador insiste, o veio bloqueia por 1 dia e o jogador perde 1 de Vida. Não mata, não enterra, não perde item.
- **Água subterrânea:** rio no nível 2, enchentes na cidade. A água rasa é lenta; a funda exige nado e o jogador pode ser empurrado. A maré da Costa não chega aqui; o nível da cidade sobe com a chuva da superfície, com atraso de 2 min.
- **Labirinto:** a mina é vertical, a tumba é circular, a cidade é uma malha de canais. O mapa (M) desenha o que foi visto; o Sentido da Pedra mostra o resto no raio. Nenhuma parede falsa é obrigatória; toda parede falsa tem uma pista.
- **Travessia:** escadas, cordas, poços, passarelas de pedra, nado e botes de mina. O jogador nunca precisa de uma técnica que não possa aprender no bioma.

### 10.2 Recursos

| Recurso | Onde | Como se obtém | Para que serve | Estado |
|---|---|---|---|---|
| Minério de ferro | mina, níveis 1 e 2 | picareta | ferramentas, peças | real |
| Carvão | mina, níveis 1 e 2 | picareta | forja, luz | real |
| Quartzo | mina, níveis 1 e 2 | picareta | foco, vidro | real |
| Jade | mina, nível 2; tumba | picareta | condução de Ki | real |
| Obsidiana | mina, nível 2; tumba | picareta | corte frágil | real |
| Mithril | mina, nível 2 e 3 | picareta | lâminas leves | real; grande só em caverna |
| Carmesim | mina, nível 3; cidade | picareta | lâminas pesadas, pigmento | real; grande só em caverna |
| Pedra espiritual | mina, nível 3; tumba | picareta | Ki, altar, lampião | real; grande só em caverna/tumba |
| Ouro | mina, nível 3; cidade | picareta | comércio, forja | real |
| Prata | mina, nível 2; cidade | picareta | comércio, foco | real |
| Cristal de veio | mina, nível 3; cidade | picareta | luz, foco | proposta |
| Osso fossil | tumba, cidade | coleta | agulha, cabo, oferenda | proposta |

**Leitura de mineração:** o Subterrâneo é o único lugar em que os veios grandes aparecem no mundo jogável. A mina tem três níveis, cada um com uma resistência e um prêmio. A tumba e a cidade têm veios menores, mas pedra espiritual e carmesim de qualidade. O jogador que só quer ferro não precisa descer ao nível 3; o que quer mithril, sim.

### 10.3 Os três POIs

#### POI 1 — Caverna de Mineração (3 níveis)

- **Papel:** mina, recurso e primeira chave.
- **O que se vê:** três níveis ligados por poços e escadas. A Galeria Superior tem trilhos, escoras e gaiola de passarinho. A Galeria do Fundo tem rio subterrâneo e veios grandes. O Poço Sem Fim tem teto instável e veios raros.
- **Tesouro escondido por nível:**
  - **Nível 1:** cache atrás de uma parede rachada (PER) com 40 Moedas, uma **Picareta de Ferro** (proposta) e o **Mapa das Veias**.
  - **Nível 2:** câmara alagada (nadar) com 70 Moedas, uma amostra de **Veio-Mãe de Mithril** (proposta) e a **Página do Veio**.
  - **Nível 3:** câmara selada (Chave de Bronze) com 120 Moedas, o **Coração de Mithril** (proposta) e a **Página do Eco**.
- **Altar:** **Altar dos Mineiros** no nível 1 (oferenda de carvão; bênção proposta "Fôlego de Pedra": +10% de resistência a gás por 10 min) e **Altar do Veio-Mãe** no nível 3 (oferenda de pedra espiritual; visão do veio).
- **Entrada de caverna:** três na Serra (Fenda do Vento, Poço da Forja e Poço dos Sinos) e uma saída para a Cidade Submersa no nível 3.
- **Porta:** picareta para os veios; escora (proposta) para o teto instável; Chave de Bronze para a câmara selada; luz para o nível 3.
- **Volta:** escadas e poços com corda. A saída para a cidade é de dois sentidos depois de aberta.

#### POI 2 — Tumba de Mestre Antigo

- **Papel:** labirinto, técnica e chave.
- **O que se vê:** três anéis de pedra em volta de uma câmara central. O Anel do Silêncio tem piso invisível; o Anel do Peso tem pilares que esmagam; o Anel do Eco tem som e Ki. No centro, o sarcófago do mestre e uma espada quebrada.
- **Tesouro escondido:** a câmara do sarcófago. Abrir com os três anéis completos. Contém 120 Moedas, a **Espada do Mestre** (relíquia, proposta), a **Página do Mestre Antigo** e o **Selo do Mestre**. Um cofre falso no Anel do Silêncio pune a pressa (VON).
- **Altar:** **Altar do Mestre Antigo**, diante do sarcófago. Oferenda de Pedra Espiritual. Dá a "Compreensão do Mestre" (página de lore do Livro). As duas estelas de técnica da tumba ensinam T02 e T04.
- **Entrada de caverna:** duas no Pântano (Boca da Névoa, anel superior; Olho do Lago, anel inferior) e uma porta para a Cidade Submersa depois do Selo.
- **Porta:** conclua as provas dos três anéis. A orientação por tochas e as oferendas aos altares servem às provas de percepção e vontade enquanto PER e VON forem propostas. A porta da cidade precisa do Selo do Mestre.
- **Volta:** escadas dos dois anéis. A porta da cidade é de dois sentidos depois de aberta.

#### POI 3 — Cidade Submersa e Salão dos Ecos

- **Papel:** hub subterrâneo, fecho das três rotas e porta final.
- **O que se vê:** uma cidade antiga em parte alagada, com canais, casas de pedra, uma cúpula caída e o Salão dos Ecos, onde o som desenha o mapa. O Portão dos Três Ecos fica no centro.
- **Tesouro escondido:** a Torre do Sino. Um cofre com 150 Moedas, o **Sino dos Ecos** (proposta), o **Mapa da Cidade** e a **Página dos Ecos**. Um guardião de pedra (futuro) ou um puzzle de som protege.
- **Altar:** **Altar dos Três Ecos**, no centro, com três encaixes para a Chave de Bronze, o Selo do Mestre e a Chave de Coral. Com as três, o Portão dos Três Ecos abre para a Câmara do Eco (futuro).
- **Entrada de caverna:** quatro oficiais: mina nível 3 (Serra), tumba anel inferior (Pântano), Poço da Maré (Costa) e Fenda da Maré (Costa). Uma quinta, secreta: o **Poço do Cais** (proposta), que sobe ao poço da vila e vira atalho de dois sentidos depois de aberto.
- **Porta:** as três chaves. A cidade em si pede luz, Sentido da Pedra e uma rota segura pelas enchentes.
- **Volta:** cada entrada tem um marco. O Poço do Cais é o atalho para o hub.

### 10.4 Conexões e ganchos

- **Serra ↔ Subterrâneo:** três entradas, uma por POI da Serra.
- **Pântano ↔ Subterrâneo:** duas entradas, uma por metade da tumba.
- **Costa ↔ Subterrâneo:** três grutas de maré, todas com janela.
- **Subterrâneo interno:** a mina nível 3, a tumba inferior e o portão do mar encontram a cidade. As três chaves abrem o Portão dos Três Ecos.
- **Gancho da mina:** a Caverna de Mineração tem três níveis, altar, gás e elevador. A planta, os veios exatos e o guardião ficam no arquivo irmão.
- **Gancho da tumba:** a Tumba de Mestre Antigo tem três anéis, sarcófago e as estelas de T02 e T04. O Vigia dos Entalhes (B11) reage à leitura, e o Guardião da Última Vigília (B12) ocupa a sala antes do sarcófago. A planta e as provas ficam no arquivo irmão.
- **Gancho da cidade:** a Cidade Submersa é o hub e o fecho. O Portão dos Três Ecos e a Câmara do Eco ficam para a próxima entrega.
- **Status:** nenhuma cena, item ou código do Subterrâneo existe hoje. Este bloco é proposta.

## 11. Recursos, mineração e forja

### 11.1 Mapa de recursos por região

| Região | Minério-assinatura | Coleta-assinatura | Esfolamento-assinatura | Forja-assinatura |
|---|---|---|---|---|
| **Serra das Nuvens** | mithril, quartzo, ferro, carvão | resina, gelo eterno, cristal de geada | couro de altitude, pena de falcão | lâminas pesadas e leves, têmpera fria |
| **Pântano da Névoa Negra** | ferro de lodo (superfície) | turfa, lótus negro, âmbar, junco | pele de cobra, couro de jacaré | ferramentas resistentes, antídotos, máscaras |
| **Costa do Mar Interior** | cobre, estanho, coral | sal, nácar, âmbar marinho | carapaça, quitina, pele de peixe | lâminas curvas, incrustação de nácar |
| **Subterrâneo** | mithril, carmesim, pedra espiritual, jade, obsidiana, ouro, prata | cristal de veio, osso fossil | couro grosso, asa de morcego | moldes antigos, ligas de Ki |

**Regra de exclusividade:** cada bioma tem pelo menos um recurso que só ele dá na prática. A Serra dá o mithril em quantidade; o Pântano dá o lótus e o ferro de lodo; a Costa dá o nácar e o sal; o Subterrâneo dá a pedra espiritual e o carmesim em veio grande. O jogador que quer uma peça completa precisa visitar mais de um bioma.

### 11.2 Mineração

- **Veios pequenos e médios** são a base. Os grandes só nascem nos habitats `caverna`, `dungeon` e `tumulo`, que já existem nos dados. A expansão é a primeira a colocá-los no mundo jogável.
- **Resistência:** a mina nível 1 usa veios de 6 a 11 de dureza; o nível 2, de 11 a 20; o nível 3, de 17 a 22. A picareta de pedra funciona; a lapidada acelera. Uma picareta de ferro (proposta) reduz o número de golpes, mas não é obrigatória.
- **Escora (proposta):** o teto instável do nível 3 avisa antes. Sem escora, o jogador pode minerar, mas corre o risco de bloquear o veio por 1 dia. A escora é feita de tora + tira e se gasta.
- **Minerador:** os bônus atuais continuam. O veio grande dá mais prática por trabalho real, como qualquer veio; não dá prática em dobro.
- **Regra de ouro:** nenhum veio exclusivo é a única fonte de uma receita obrigatória. O mithril melhora; não trava a história.

### 11.3 Esfolamento

- **O ciclo:** abater, esfolar, preparar, fabricar. O grau de Esfolar muda a qualidade do couro, como hoje. A expansão acrescenta carcaças de altitude, pântano, costa e caverna.
- **Couro de altitude:** capa, bornal e coldre. A capa reduz o frio da Serra; o bornal aumenta a carga; o coldre é visual.
- **Couro de jacaré:** bolsa impermeável e capa de chuva. A bolsa protege ervas e mapas do Pântano.
- **Carapaça e quitina:** proteção leve e ferramentas. A carapaça é o material de escudo futuro; hoje não há escudo, então vira bolsa e reforço.
- **Asa de morcego:** capa leve e foco de vento. A pena de falcão é para flechas futuras, não para o arco atual.
- **Nenhuma espécie nova é declarada aqui.** Nomes, níveis e drops exatos ficam com o Bestiary; este documento só define o que o mundo precisa que exista.

### 11.4 Forja

**Hoje:** Mestre Brasa faz três peças raras (Machado de Jade, Lâmina de Obsidiana, Colete Casca-de-Ferro) e conserta peças. A expansão não muda essas receitas.

**Proposta de forjas regionais:**

| Peça proposta | Oficina | Materiais | Efeito pretendido | Estado |
|---|---|---|---|---|
| Lâmina de Mithril | Clã da Lâmina do Penhasco | 2 mithril + 1 tora + 1 tira | leve, durável, boa condução | proposta |
| Lâmina de Nácar | Seita da Maré Oculta | 1 nácar + 1 obsidiana + 1 cabo | corte curvo, resistente à corrosão | proposta |
| Colete de Couro de Altitude | Clã ou Brasa | 1 couro de altitude + 2 tiras | reduz o frio da Serra | proposta |
| Anel de Junco | Pântano | 1 junco + 1 âmbar | reduz o miasma | proposta |
| Lampião de Cristal de Veio | Subterrâneo | 1 cristal + 1 cobre | luz sem tocha, gasta Ki | proposta |
| Machado de Ferro de Lodo | Brasa | 2 ferro de lodo + 1 tora | ferramenta barata e resistente | proposta |

**Regra de forja:** cada forja regional tem uma identidade, mas nenhuma é obrigatória para a rota principal. O jogador pode terminar a expansão com as peças de Brasa e os achados do mundo. As receitas regionais são propostas. As encomendas de Brasa que usam materiais do bestiário B01–B12 e suas aplicações em alquimia estão nas [tabelas de drops, forja e alquimia](../personagens-e-mobs/02-tabelas-drops-e-forja.md).

## 12. Livro de Técnicas

**Técnicas que já existem e viram porta**

| Técnica | Onde se aprende hoje | Como ajuda na expansão |
|---|---|---|
| Passo Lateral | Vale, prólogo | desvia de guardas e contorna pilares na tumba |
| Passo Longo | Vale, prólogo | cruza os vãos de 64/96 px da Serra |
| Salto Leve | Masmorra do Eco | sobe ledges e passa por cima de placas |
| Sentido da Pedra | Masmorra do Sulco | revela salas, veios e gás no escuro |
| Disparo de Ki | prólogo e ruptura | acende selos, abre portas e quebra cristais |
| Reforço de Ki | técnica secreta | acelera mineração e segura o vento |

**Páginas e técnicas adicionais para uma rodada futura**

As oito técnicas secretas deste pacote são T01 a T08, definidas em [Artes marciais e combos secretos](../tecnicas/01-artes-marciais-e-combos-secretos.md). Os nomes e efeitos abaixo são ideias para a fila futura. As páginas citadas neste mapa funcionam como pistas, recompensas opcionais ou registros de lore até que uma técnica adicional seja aprovada.

| Página | Onde | Estado inicial | Técnica proposta | O que abre | Dono |
|---|---|---|---|---|---|
| Página do Vento | Mirante do Falcão | Pista | Passo do Vento | um passo curto no ar que ignora o vento por 1 s | designer de técnicas |
| Página do Vento II | Templo dos Sinos | Pista | Escuta do Vento | revela correntes de ar e atalhos de laje | designer de técnicas |
| Página da Névoa | Aldeia Afundada | Pista | Respiração da Névoa | limpa veneno e vê melhor na névoa por 30 s | designer de técnicas |
| Página da Névoa II | Lago do Lótus Negro | Pista | Manto da Névoa | reduz o miasma em área por 60 s | designer de técnicas |
| Página da Maré | Farol da Maré | Pista | Passo da Maré | avanço curto sobre a água, deixando rastro | designer de técnicas |
| Página da Maré II | Seita da Maré Oculta | Pista | Contra-Maré | para a correnteza e empurra quem está perto | designer de técnicas |
| Página do Veio | Mina, nível 2 | Pista | Veio Vivo | sente minério através da rocha por 8 s | designer de técnicas |
| Página do Eco | Mina, nível 3 | Pista | Pulso do Eco | onda de som que revela salas e atordoa | designer de técnicas |
| Página do Mestre Antigo | Tumba | Lore | — | registro da tumba e das provas | roteiro |
| Página dos Ecos | Cidade Submersa | Pista | Escuta dos Ecos | mapa de som da cidade por 10 s | designer de técnicas |

**Regras do Livro**

- A página entra como **Pista**. A técnica só ganha nome, tecla e números no **primeiro uso bem-sucedido**, como já acontece com o Salto Leve e o Sentido da Pedra.
- Nenhuma página é obrigatória para a rota principal. Elas são recompensa de exploração e porta opcional.
- Nomes, custos e efeitos são propostas. O designer de técnicas é o dono; este documento só define onde a página nasce e o que ela promete.
- O Livro não revela a solução de portas, armadilhas ou tesouros. A pista é sempre uma frase do mundo, não um passo a passo.

## 13. Ganchos de facção e sub-áreas

| Gancho | Onde | O que quer | O que dá | O que trava | Detalhe |
|---|---|---|---|---|---|
| **Clã da Lâmina do Penhasco** | Serra, POI 2 | provar que a serra não pertence à Seita; manter o passo aberto | teste de honra, forja, acesso ao Poço da Forja, mapa das veias | o poço e a rota curta do templo | arquivo irmão de vilas e dungeons |
| **Seita da Maré Oculta** | Costa, POI 2 | manter o portão do mar fechado; testar quem chega de fora | teste da piscina, Chave de Coral, página da maré, barco futuro | o Poço da Maré e a rota da cidade | arquivo irmão de vilas e dungeons |
| **Caverna de Mineração** | Subterrâneo, POI 1 | explorar os três níveis sem acordar o que dorme | ferro, quartzo, mithril, pedra espiritual, chave da câmara | a câmara selada do nível 3 | arquivo irmão de vilas e dungeons |
| **Tumba de Mestre Antigo** | Subterrâneo, POI 2 | guardar o que o mestre deixou | Selo do Mestre, Página do Mestre Antigo, relíquia | a porta da Cidade Submersa | arquivo irmão de vilas e dungeons |
| **Cidade Submersa** | Subterrâneo, POI 3 | reunir as três chaves | hub, mapa da cidade, atalho do poço do Cais (proposta) | o Portão dos Três Ecos | próxima entrega |

**Tensão entre facções**

- O Clã e a Seita têm uma trégua velha e uma desconfiança mais velha. O Clã acha que a Seita esconde o mar; a Seita acha que o Clã fecha a serra.
- O jogador pode agradar os dois. As chaves não são exclusivas; a reputação muda diálogo, preço e qual teste é oferecido primeiro.
- Nenhuma facção é obrigatória para a rota principal além das chaves. O jogador pode entrar escondido, comprar o acesso ou fazer o teste. O teste é sempre a rota mais barata e a que dá mais página.
- As três chaves são independentes: Chave de Bronze (Templo dos Sinos), Selo do Mestre (Tumba) e Chave de Coral (Seita). O Portão dos Três Ecos pede as três.

**O que fica para o arquivo irmão**

- Plantas de vila, clã, seita, mina, tumba e cidade.
- Nomes, falas, rotinas e preços dos NPCs.
- Chefes, guardiões, números de dano e loot exato.
- Receitas, itens e ids novos.
- A Câmara do Eco e o que ela guarda.

## 14. Estado real vs proposta

| Elemento | Hoje no jogo | Neste documento | Dependência |
|---|---|---|---|
| Planície, Cais, cavernas, masmorras | real | base de tudo | nenhuma |
| Mineração, esfolamento, forja do Brasa | real | regras citadas, sem mudança | nenhuma |
| Livro de Técnicas | real | páginas novas propostas | designer de técnicas |
| Atributos FOR, VIT, INT, CON, AGI, SOR, KI | real | base atual | nenhuma |
| PER e VON | não existem | propostos | progressão, ficha, UI |
| Quatro biomas | não existem | propostos | gerador, cenas, arte |
| Maré, miasma, frio, gás | não existem | propostos | clima, status, dados |
| Facções Clã e Seita | não existem | propostas | quests, diálogo, arte |
| Novos itens e minérios | alguns dados existem (mithril, carmesim, pedra espiritual) | nomes e fontes propostos | itens, dados, arte |
| Receitas regionais | não existem | propostas | forja, itens |
| Pontos de descanso regionais | não existem | propostos | save, UI, cenas |
| Poço do Cais | não existe | proposto | cena da vila, colisão |
| Portão dos Três Ecos | não existe | proposto | dungeon, chaves |
| Código C# | fora do escopo | não editar | Lead Dev |
| Assets e cenas | fora do escopo | não editar | Tech Artist |

**O que este documento não decide**

- A planta exata de cada dungeon ou vila.
- O nome e o número de cada chefe.
- O loot exato de cada baú.
- Os ids, preços e receitas dos itens novos.
- A arquitetura de cena, save ou geração.
- A UI da maré, do miasma e dos pontos de descanso.

## 15. Dependências e arquivos irmãos

**GDDs lidos para esta proposta**

- `design/gdd/plains-progression.md` (atributos, ofícios, mineração, esfolamento, forja).
- `design/gdd/plains-first-stretch.md` (Planície e primeiros lugares).
- `design/gdd/cavernas.md` (cavernas geradas, habitats, luz, memória).
- `design/gdd/masmorras.md` (labirinto, armadilhas, sentinela, baú, atalho).
- `design/gdd/clima-e-agua.md` (clima, água, lagos, vegetação).
- `design/gdd/maestria-travessias.md` (Passo Longo, vãos, prática).
- `design/gdd/materiais-raros.md` (jade, obsidiana, couro Casca-de-Ferro, raridade).
- `design/gdd/vilarejo.md` (Cais, portões, forja, horários).
- `design/gdd/reinos-cultivo.md` (Reunião de Ki, Refinamento, teto).
- `design/gdd/world-resources.md` (elementos, ferramentas, drops).

**Dados consultados**

- `assets/data/elements/` (árvores, rochas, minérios, veios grandes).
- `assets/data/plains/plains_items.json` (itens e receitas atuais).
- `assets/data/caverna/caverna.json` (boca, luz, espécies, selos).
- `assets/data/masmorra/masmorra.json` (salas, armadilhas, tesouro).
- `assets/data/plains/plains_vilarejo.json` (Cais, pessoas, preços).

**Arquivos irmãos**

- `docs/design/murim/vilas-e-dungeons/` para plantas, facções, NPCs, chefes e loot.
- `docs/design/murim/personagens-e-mobs/` para fauna, variantes e drops de carcaça.
- `docs/design/murim/tecnicas/` para nomes, custos e efeitos das técnicas.

**Regra de conflito:** se um número ou nome já implementado divergir, o GDD implementado e o id estável vencem. Este documento é uma camada de expansão, não uma fonte de verdade sobre o código.

## 16. Critérios de aceite deste documento

1. Cada um dos quatro biomas tem exatamente três POIs, e cada POI tem um tesouro escondido.
2. Cada POI tem uma rota de volta explícita; nenhuma rota principal é de mão única.
3. As três chaves (Bronze, Coral e Selo) podem ser obtidas em qualquer ordem, e o Portão dos Três Ecos pede as três.
4. Todo perigo tem sinal de leitura e uma forma de recuar; nenhum dano é invisível.
5. Cada bioma tem pelo menos um recurso exclusivo que alimenta mineração, esfolamento ou forja.
6. O texto distingue, em cada seção, o que é real, o que é dado existente e o que é proposta.
7. Nenhum arquivo C#, cena ou asset foi alterado por este documento.

## 17. Perguntas em aberto

- **PER e VON são oficiais?** Se sim, entram na ficha e na progressão; se não, as portas usam tocha, Erboristeria e altares.
- **Qual bioma é a primeira fatia vertical?** A recomendação é a Costa, por seguir o riacho e ensinar a maré sem item raro.
- **A maré fica em 6 min ou acompanha o dia de 8 min?** O ciclo curto mostra a mecânica em uma sessão; o ciclo longo é mais realista e mais lento.
- **Os nomes dos itens novos estão aprovados?** Mithril, carmesim e pedra espiritual já existem nos dados; ferro de lodo, lótus negro, nácar, sal e coral são propostas.
- **O poço do Cais pode ser um atalho?** Ele fica dentro da cerca segura; a proposta é abrir por dentro e virar dois sentidos, sem quebrar a regra de "Aqui não".
- **Os pontos de descanso regionais substituem a esteira ou convivem com ela?** A proposta é conviver: a esteira continua sendo o save principal; o marco regional é retorno e respiro.
- **Quem é o dono da Câmara do Eco?** O próximo arquivo de dungeon e o designer de chefes.

<!-- FIM -->

