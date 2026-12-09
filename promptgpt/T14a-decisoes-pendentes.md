# T14a — Caminhos gerados e viajantes: decisões pendentes (em lote)

*2026-12-06 · branch `t14a/caminhos-e-viajantes` · visão geral: `user-docs/tasks/T14-npcs-biomas-assentamentos.md` ·
vila: `design/gdd/vilarejo.md` (T15) · cidade: `user-docs/tasks/T16-cidade-e-leilao.md` · inimigo humano: T08j em
`user-docs/tasks/T08-fauna-expandida-chefes.md`*

**Situação (2026-12-06):** o criador aprovou em lote a opção A nas decisões 1 a 18, com os detalhes da seção "Respostas
do criador", logo abaixo. Elas valem e substituem as propostas das seções seguintes, que ficam como registro do que foi
perguntado. Nenhum código foi escrito. Próximo passo: a prancha HTML
(`user-docs/relatorios/2026-12-06-t14a-prancha-trilha-do-riacho.html`), que espera a aprovação visual do criador.

## Respostas do criador (2026-12-06, aprovadas em lote: A em 1 a 18)

**1–5. Percurso e orientação**
- A Trilha do Riacho começa no primeiro vau ao sul da clareira. Você acha a água sozinho e, no vau, percebe o capim
  pisado seguindo rio abaixo.
- Ela vai pela margem oeste, com a água à vista. Num desvio por obstáculo, atravessa por um vau e volta pelo **primeiro
  vau acessível depois do bloqueio**.
- Nos até 3 ramais curtos, a pilha de três seixos indica o **caminho principal que realmente chega ao Cais**, também onde
  ele precisa atravessar o rio.

**6–9. Juca dos Covos**
- Aprendiz de Tomé, com cesto de bambu e vara curta. O assobio se ouve a 8 ladrilhos. As marcas de sandália aparecem
  com Rastreamento. A conversa usa a ação de interação, com a tecla remapeável.
- Sai às 7h, chega ao primeiro vau perto das 10h, verifica os covos até as 12h e volta antes das 17h, num dia de
  percurso livre.
- Pode ser encontrado trabalhando: a pose em que se abaixa junto à água para erguer um covo. A primeira conversa
  registra a pista uma vez no caderno.
- Dá passagem e é imune a dano. Uma ação dirigida a ele é recusada antes de gastar recursos. Um golpe mirado num
  javali ao lado dele atinge o javali normalmente.
- Espera de lado quando há perigo e retoma o percurso quando a passagem fica livre.

**10–12. Aparência**
- Picada de 1 ladrilho, trilha de 1,5 e caminho de 2 nos três blocos finais.
- Capim tombado na margem seca, toras rachadas sobre a lama, areia com poste de amarração na aproximação do vau.
- Lado a lado, na escala do jogo, a pilha de seixos que orienta, a pedra comum que a picareta quebra e o cascalho que
  fica depois, cada um com silhueta própria.
- Ao entardecer, dá para seguir a terra batida e reconhecer uma pegada de javali que cruza o caminho. A primeira luz que
  anuncia a vila continua sendo a lanterna vermelha.

**13–15. Jornada e mapa**
- A rota é traçada uma vez e gravada na mesma jornada que contém a posição do Cais. Liga o vau ao portão norte gravado,
  com o mínimo de 7.560 px entre o despertar e a entrada da vila.
- Preserva escavações, cascalho de pedra minerada, habitats, cavernas, a entrada do Sulco e as travessias de maestria.
  Um desvio pode dar a volta na escarpa, mas a margem da recompensa continua exigindo a técnica prevista.
- Se você cavar depois sobre a trilha, Juca contorna por até 3 ladrilhos. Sem passagem, volta pelo trecho acessível.
- No mapa e no minimapa, só os trechos já vistos.

**16–18. Escopo**
- Uma trilha, Juca e a placa da Galeria que leva ao primeiro vau. O Laboratório abre vazio.
- Para a T16, a rota fica extensível a partir do portão norte pelo lado de terra.
- Para a T08j, ficam expostos o traçado, o grau de desgaste e os vaus.
- Missões e memória de outros encontros ficam para a T14b.

**Prancha pedida:**
- a mesma bifurcação de dia e ao entardecer, a 1× e a 3×, para escolher o ramo do Cais antes de ler a legenda;
- Juca andando, dando passagem e verificando o covo;
- um exemplo de jornada antiga em que a trilha contorna um obstáculo e chega ao portão já gravado.

```text
1–18: A (com os detalhes acima)
```

## Uma caminhada (como ficaria com as recomendações)

Você acorda na clareira e anda para leste, para o barulho da água. Na margem não existe trilha ainda, só capim e as
pedras do riacho. Rio abaixo, no primeiro vau, aparece uma picada fraca: o capim tombado numa faixa estreita e a terra
clara por baixo, vindo da água e seguindo para o sul pela margem oeste, a três ladrilhos do barranco. Você segue. No
segundo vau a picada se divide: um ramo atravessa a água rasa, o outro continua na margem. Do lado do rio há uma pequena
pilha de seixos redondos, as pedras que só o riacho faz. Você fica no ramo da pilha. No Lamaçal das Raízes, alguém
deitou duas toras rachadas sobre a lama, e nelas há pegadas de javali mais nítidas que as suas. Perto do meio-dia, um
homem magro com um cesto de covos nas costas vem no sentido contrário. Ele para, dá passagem e diz: "Não perca a água
de vista. Quem perde, perde o caminho de casa." A trilha engrossa, fica batida, ganha um poste de amarração gasto antes
de um vau. Ao entardecer a terra do caminho ainda se destaca do capim escuro. Então você vê a lanterna vermelha na
margem e, depois dela, o portão e o cais.

## O que já existe e o que não existe

- **Riacho** de norte a sul, cerca de 7 ladrilhos a leste do despertar (`CreekX`), com **vau** de 3 linhas a cada 28
  (`IsFordRow`). Tipos de chão: capim, margem, água, vau, arbustos e lama.
- **Cais da Lanterna** na margem oeste, 15 a 18 blocos ao sul (de 7.680 a 9.216 px), com a entrada a **7.560 px** ou mais
  do despertar, gravado no save (`VillageAt`). A lanterna fica 5 linhas depois de um vau, e o portão norte 4 linhas
  depois da lanterna. Dentro da pegada não nasce nada.
- **Proteções que a busca da vila já respeita:** lagos, bocas de caverna e a entrada do Sulco, travessias, Bosque,
  Encosta, lugares fixos e o que a jornada já andou ou mexeu.
- **Trilhas de hoje são só de animais:** pegadas que levam a tocas e lamaçais, e a trilha da alcateia. Não existe
  caminho de gente.
- **NPCs:** os três do Cais ficam parados. Nenhum NPC anda pelo mundo.
- **Mapa:** marca a vila depois da entrada. Não existe desenho de caminho no mapa.

## Decisões

### Por onde passa a primeira trilha

**1. Onde a trilha começa**
- **A** No **primeiro vau ao sul da clareira**, na margem oeste. Da clareira até a água não há nada. *Recomendada.*
- **B** Na borda da clareira, com uma picada até o riacho.
- **C** Só nos últimos 5 blocos antes do Cais.

**Na partida:**
- Com A, você ainda acha o riacho sozinho, e a trilha só confirma que seguir a água era o certo. A descoberta pela água
  fica intacta.
- Com B, a trilha leva você pela mão desde o primeiro minuto, e o riacho vira só um detalhe do caminho.
- Com C, a trilha quase não existe na viagem, e os viajantes têm pouco onde andar.

**2. Como a trilha acompanha o riacho**
- **A** Pela **margem oeste**, a **2 a 4 ladrilhos do barranco**, sempre com a água à vista. Só cruza para a margem
  leste por um vau quando a oeste estiver bloqueada, e volta no vau seguinte. *Recomendada.*
- **B** Por cima da faixa de margem, colada à água.
- **C** Afasta-se até 10 ladrilhos e volta, como trilha de caça.

**Na partida:**
- Com A, a faixa de margem continua livre para as pedras quentes da víbora, as tartarugas e os juncos, e os encontros
  acontecem ao lado do caminho, não em cima dele.
- Com B, o caminho passa por cima desses habitats.
- Com C, o rio some de vista em trechos e a orientação piora.

**3. Bifurcações**
- **A** Nos **vaus**, até **3** ao longo da viagem. Em cada um, um ramo curto atravessa a água e **morre** em 6 a 10
  ladrilhos, num lugar de pescador ou de caçador: uma pedra de pesca, um tronco caído ou um mirante. *Recomendada.*
- **B** Ramos que levam a lugares conhecidos: Campos das Tocas, Lamaçal, Bosque e Encosta.
- **C** Nenhuma nesta entrega.

**Na partida:**
- Com A, existe uma escolha real, e errar custa só alguns segundos.
- Com B, os lugares que hoje você descobre sozinho passam a ter placa, e perde-se descoberta.
- Com C, a trilha fica uma linha só e não ensina a ler caminhos antes da T16.

**4. Como reconhecer, numa bifurcação, o ramo que acompanha o rio**
- **A** Uma **pilha de seixos de rio** (3 pedras redondas, claras, empilhadas) na beira do ramo do riacho. O ramo do rio
  também é o **mais largo e mais batido**, e o outro some depois de uns passos. *Recomendada.*
- **B** Uma tira de pano vermelho amarrada num galho.
- **C** Só a largura e o desgaste, sem marco.

**Na partida:**
- Com A, a pedra é do próprio riacho e não anuncia a vila. A lanterna continua sendo o primeiro sinal de gente.
- Com B, o vermelho chega antes da lanterna e gasta a surpresa dela.
- Com C, a leitura fica sutil demais a 1×, sobretudo ao anoitecer.

**5. Nome da trilha** (aparece na faixa ao pisar nela pela primeira vez e no mapa)
- **A** **Trilha do Riacho.** *Recomendada: diz o que é sem dizer aonde vai.*
- **B** Caminho dos Covos.
- **C** Sem nome. Só o desenho no mapa.

### Quem você encontra e por quê

**6. O primeiro viajante**
- **A** **Juca dos Covos**, aprendiz do Pescador Tomé. Sai do Cais de manhã e sobe a Trilha do Riacho até o primeiro vau
  para olhar os covos (armadilhas de peixe de bambu) presos nas pedras. Depois volta. Leva um cesto de covos nas costas
  e uma vara curta. *Recomendada: liga a trilha ao Cais sem revelar o lugar.*
- **B** **Mascate Odair**, que vende três itens básicos (erva, tira, tocha) e compra peles comuns no caminho, como uma
  barraca que anda.
- **C** **Irmã Sereno**, peregrina que sobe o rio para meditar no Bosque do Orvalho e fala do Ki.

**Na partida:**
- Com A, você o vê de longe pela silhueta do cesto, e ele dá passagem e fala. Quando você chega ao Cais, ele está lá à
  tarde, e Tomé fala dele.
- Com B, existe comércio antes do Cais, e a viagem perde parte do motivo.
- Com C, a fala puxa para o cultivo (T13) e se afasta do caminho.

**7. O que você pode perceber e fazer com ele**
- **A** **Ver, ouvir e falar.**
  - **Ver:** você o vê de longe na trilha.
  - **Ouvir:** a 8 ladrilhos ouve o assobio dele. Com o Rastreamento, as pegadas de sandália aparecem na trilha.
  - **Falar:** E abre uma fala curta, que muda com a hora, o clima e o que você carrega. Ele para e dá um passo para fora
    da trilha quando você chega perto.
  - Fica no caderno uma vez: "Juca dos Covos — sobe a trilha de manhã."

  *Recomendada.*
- **B** A + uma troca simples: ele troca 1 peixe seco por 2 Galhos Rijos.
- **C** Só ver e ouvir, sem fala.

**Na partida:**
- Com A, você tem uma pessoa viva na estrada, sem missão. As missões ficam para a T14b.
- Com B, você ganha um item novo (peixe seco) para equilibrar.
- Com C, a presença é atmosférica, mas muda.

Exemplos de fala para a opção A (até 80 caracteres cada, editáveis em dados):

| Quando | Fala |
|---|---|
| Primeira vez, de manhã | "Bom dia. Não perca a água de vista. Quem perde, perde o caminho de casa." |
| Com pele ou couro na bolsa | "Isso vale moeda rio abaixo. Lá tem quem compre." |
| Na chuva | "Covo cheio em dia de chuva. O rio trabalha por mim." |
| Perto de um javali | "Devagar. Ele bebe aqui toda manhã. Deixe passar." |
| Voltando, à tarde | "Já vou. Antes do escuro quero estar debaixo de telhado." |

**8. Horário do viajante**
- **A** **Todo dia:** sai do Cais às 7h, chega ao primeiro vau perto das 10h, fica até as 12h olhando os covos e está de
  volta ao Cais antes das 17h. À noite não há ninguém na trilha. *Recomendada.*
- **B** Em dias sorteados pela semente, como 1 a cada 2.
- **C** Só até você falar com ele pela primeira vez. Depois, só no Cais.

**Na partida:**
- Com A, você aprende a rotina e pode contar com ele. Ele nunca carrega luz depois do pôr do sol, então a lanterna do
  Cais continua sendo a primeira luz.
- Com B, encontrá-lo vira sorte.
- Com C, a trilha volta a ficar vazia.

**9. Se você atacar o viajante, ou um animal chegar perto dele**
- **A** O golpe é **recusado** antes de gastar Ki, Vigor ou durabilidade, com "Aqui não", como dentro da cerca. Os
  animais **não** atacam o viajante: diante de javali, lobo ou víbora a até 6 ladrilhos, ele para e espera, de lado. Ele
  não leva dano. *Recomendada: sem consequência que só a T14b saberia lembrar.*
- **B** O golpe acerta, ele foge e some por 3 dias. A memória completa fica para a T14b.
- **C** Os animais podem feri-lo. Ele desmaia e volta no dia seguinte.

**Na partida:**
- Com A, a estrada é segura para ele, e o perigo humano chega com a T08j.
- Com B e C, nascem consequências que precisam de memória e de regras de perdão.

### Como o caminho parece um lugar usado

**10. Quanto a trilha se gasta ao longo da viagem**
- **A** **Três graus de desgaste**, do vau para o Cais. *Recomendada.*
  - **Picada:** 1 ladrilho de largura, capim tombado e terra aparecendo em manchas.
  - **Trilha:** 1,5 ladrilho de terra batida, contínua, com as bordas de capim pisado.
  - **Caminho:** nos últimos 3 blocos antes do portão, 2 ladrilhos de terra firme com seixos empurrados para as bordas.
- **B** Um único desenho do começo ao fim.
- **C** Dois graus: picada e caminho.

**Na partida:**
- Com A, a trilha diz "você está chegando" sem placa, pelo chão.
- Com B, fica mais simples, mas sem progressão.

**11. Desenhos concretos por trecho** (os três vão para a prancha a 1× e a 3×, de dia e ao entardecer)

| Trecho | Proposta A *(recomendada)* | Alternativa B |
|---|---|---|
| **Margem seca** | Terra ocre clara, capim tombado nas bordas apontando para fora da trilha, seixos soltos e uma marca de cesto arrastado | Terra igual e sem detalhe |
| **Lama** | Duas toras rachadas deitadas sobre a lama, uma poça com reflexo e marcas de sandália nas pontas das toras. A lama fica funda ao redor, e as pegadas de animal aparecem nela mais escuras que nunca | Pedras de passagem, de 3 a 5 lajes chatas |
| **Aproximação do vau** | A trilha se abre em leque e vira areia grossa e seixos, e a margem fica rebaixada. Um **poste de amarração** de madeira com corda gasta, nunca uma lanterna. Pegadas de cervo convergem do capim para o vau | O leque sem o poste |

**Na partida:** com A, cada trecho tem um sinal de uso humano, e o vau vira ponto de encontro de pessoas e de bichos.

**12. Como a trilha se lê a 1× e ao anoitecer, sem esconder pegadas e coleta**
- **A** As regras abaixo. *Recomendada.*
  - A terra da trilha é o chão **mais claro** da Planície, mas menos saturada que o capim. Ao entardecer e à noite, a
    tinta do dia cai igual sobre tudo, e a trilha continua a faixa mais clara.
  - As pegadas de animal são desenhadas **por cima** da trilha, escuras sobre claro, com mais contraste que no capim.
  - Ervas, sílex e galhos não nascem no centro da trilha, só nas bordas. O brilho de coleta não muda.
  - Nenhuma luz ao longo da trilha.
- **B** A trilha é mais escura que o capim, como terra úmida.
- **C** A com pedrinhas claras nas bordas que refletem à noite.

**Na partida:**
- Com A, você enxerga o caminho no escuro e ainda lê as pegadas dele, que viram a melhor superfície de rastreamento do
  mapa.
- Com B, a trilha some ao anoitecer, e as pegadas, escuras sobre escuro, também.
- Com C, a trilha fica mais legível à noite, mas mais enfeitada.

### Como a rota cabe numa jornada existente

**13. Quando a rota é traçada e o que ela respeita**
- **A** É **traçada uma vez por jornada e gravada no save**, como a vila: na primeira vez em que a jornada carrega
  depois desta entrega, ou num jogo novo. *Recomendada.*
  - A rota liga o primeiro vau ao **portão norte gravado** do Cais. A vila nunca se move.
  - Ela procura o caminho mais curto pela margem oeste e **contorna**:
    - **lagos**, com o disco de folga da T15;
    - **vãos de maestria**, as travessias, com folga de 3 ladrilhos. O caminho dá a volta pela escarpa e nunca marca o
      atalho;
    - **bocas de caverna** conhecidas ou não, e a **entrada do Sulco**, com folga de 2 ladrilhos;
    - **buracos** cavados, **árvores, rochas e bambus em pé** (o que bloqueia o corpo);
    - **Bosque do Orvalho** e **Encosta Cinzenta**, pela borda.
  - Ela **nunca apaga** um objeto: passa entre eles. Toco, cascalho e o que você já cortou ficam onde estão, e a trilha
    passa ao lado ou por cima do que não bloqueia.
  - Se a margem oeste estiver fechada (por exemplo, um lago encostado no riacho), cruza no vau mais próximo para a margem
    leste e volta no vau seguinte.
- **B** É recalculada a cada carga a partir da semente.
- **C** É desenhada só em blocos nunca explorados.

**Na partida:**
- Com A, a estrada fica onde você a viu, mesmo que depois você cave um buraco nela: o buraco fica no caminho, e a trilha
  continua a mesma.
- Com B, cavar ou derrubar algo pode fazer a trilha mudar de lugar entre uma sessão e outra.
- Com C, a jornada antiga tem uma trilha com buracos onde você já passou.

**14. O que acontece com o que você faz em cima da trilha depois**
- **A** O que você cava, derruba ou constrói (fogueira) fica, e a trilha não se refaz. O viajante contorna o obstáculo
  pelo lado, até 3 ladrilhos. Se não conseguir passar, volta ao Cais e espera o dia seguinte. *Recomendada.*
- **B** A trilha "se conserta" no amanhecer seguinte: buracos nela se fecham mais rápido (o assentar da T10 em 1 dia).
- **C** Não é permitido cavar nem acender fogueira sobre a trilha.

**Na partida:**
- Com A, o mundo lembra o que você fez.
- Com B, a trilha parece mantida por gente de verdade.
- Com C, aparece uma recusa nova.

**15. O mapa**
- **A** A trilha aparece no mapa e no minimapa **só onde você já viu**, com o nome depois da primeira vez. *Recomendada.*
- **B** A trilha inteira aparece quando você chega ao Cais, porque Tomé desenha para você.
- **C** A trilha não aparece no mapa.

**Na partida:**
- Com A, o mapa registra o que você andou.
- Com B, você ganha uma recompensa por chegar, mas a volta perde a descoberta.

### Até onde vai esta entrega

**16. Conteúdo da T14a**
- **A** A Trilha do Riacho, do primeiro vau até o Cais, com até 3 ramos curtos, os três graus de desgaste, os três
  trechos desenhados e o poste de amarração. Mais Juca dos Covos com rotina, falas em dados, caderno, mapa e
  minimapa. E o atalho da Galeria: uma placa "Trilha do Riacho" que leva ao primeiro vau. *Recomendada.*
- **B** A + um segundo viajante (o Mascate).
- **C** Só a trilha, sem viajante.

**Na partida:** com A, a viagem ao Cais ganha caminho e gente, e o resto da T14 (missões, memória, outros viajantes)
espera a T14b.

**17. Preparação para a cidade (T16)**
- **A** **Só reservar.** A trilha fica guardada como uma lista de pontos com nome e graus, num formato que a T16 estende:
  um caminho novo pode **sair do portão norte do Cais, contornar a cerca pelo lado de terra** e seguir para a cidade. Não
  se desenha nada além do Cais agora, e o interior do Cais não muda. *Recomendada.*
- **B** Abrir agora um **portão sul** na cerca do Cais, ainda sem caminho.
- **C** Decidir tudo na T16.

**Na partida:**
- Com A, nada aparece depois do Cais. A T16 já encontra o formato pronto e não precisa mexer no Cais aprovado.
- Com B, o jogador vê um portão que não leva a lugar nenhum.

**18. Ligação com a T08j (inimigo humano)**
- **A** Nenhum perigo humano na T14a. A trilha expõe o que a T08j vai usar: "está na trilha?", "qual grau?", "onde estão
  os vaus da trilha" e a rotina do viajante como modelo de NPC que anda. *Recomendada.*
- **B** Reservar já 1 ponto de emboscada (uma curva entre arbustos) para a T08j preencher.
- **C** Não pensar na T08j agora.

**Na partida:**
- Com A, a T14a é tranquila, e a T08j depois escolhe onde o perigo aparece, a partir das suas respostas à decisão 5 da
  T08 (discípulo errante, bandido de estrada ou caçador furtivo).
- Com B, um trecho fica marcado antes de saber quem ataca.

## Dependências registradas

- **T15:** portão norte gravado (`VillageAt`), pegada protegida, falas e o modelo de pessoa (`VillagePerson`). A trilha
  termina fora da pegada, no portão.
- **T16:** estende a lista de pontos da trilha a partir do portão norte (decisão 17).
- **T08j:** usa as consultas da trilha e o modelo de NPC que anda (decisão 18). A pergunta 5 da T08 continua aberta.
- **T14b:** memória do viajante, missões, outros viajantes (decisões 7 e 9 deixam o lugar pronto).
- **T10 e T09:** buracos, lagos e chuva entram no traçado e nas falas (decisões 7, 13 e 14).

## Respostas (copie, troque as letras e mande de volta)

```text
1.  Onde a trilha começa:                A
2.  Como acompanha o riacho:             A
3.  Bifurcações:                         A
4.  Sinal na bifurcação:                 A
5.  Nome da trilha:                      A (Trilha do Riacho)
6.  Primeiro viajante:                   A (Juca dos Covos)
7.  O que fazer com ele:                 A (falas da tabela)
8.  Horário:                             A (7h–17h, todo dia)
9.  Ataque e animais:                    A
10. Desgaste:                            A (picada, trilha, caminho)
11. Desenhos por trecho:                 A (margem seca, toras na lama, poste no vau)
12. Leitura a 1× e ao anoitecer:         A
13. Traçado na jornada:                  A (uma vez, gravado; contorna e nunca apaga)
14. O que você faz na trilha:            A
15. Mapa:                                A
16. Conteúdo da entrega:                 A
17. Preparação para a T16:               A
18. Ligação com a T08j:                  A
```
