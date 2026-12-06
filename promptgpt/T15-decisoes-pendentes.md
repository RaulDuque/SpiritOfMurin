# T15 — Primeiro vilarejo: decisões pendentes (em lote)

*2026-12-05 · branch `t15/primeiro-vilarejo` · ficha: `user-docs/tasks/T15-primeiro-vilarejo.md` · visão geral:
`user-docs/tasks/T14-npcs-biomas-assentamentos.md` · peças raras: `design/gdd/materiais-raros.md` (T18c) · conserto:
`design/gdd/durabilidade.md` (T18b)*

**Situação (2026-12-05):** o criador respondeu às decisões 5 a 26 em lote (seção "Respostas do criador", logo abaixo).
Elas valem e substituem as propostas e recomendações das seções seguintes, que ficam como registro do que foi perguntado.
Nada de código de jogo foi escrito. Próximo passo: a prancha HTML
(`user-docs/relatorios/2026-12-05-t15-prancha-cais-da-lanterna.html`), que espera o "pode implementar" do criador.

## Já aprovado

| # | Decisão | Resposta |
|---|---|---|
| 1 | Lugar | **A, beira do riacho.** Na margem oeste, achada seguindo a água. O primeiro sinal é a **cerca de bambu com a lanterna**, que pode aparecer antes como aviso. O **cais** marca a chegada. A prancha mostra o que se vê do vau, de dia e ao anoitecer |
| 1a | Distância | Faixa preferida de **15–18 blocos ao sul** da clareira. **Mínimo de 7.560 px** em linha reta do ponto onde se desperta até a primeira entrada acessível: pelo menos 1 minuto andando, mesmo com +20% de Agilidade |
| 1b | Busca e jornadas antigas | Preserva o que já foi explorado ou mexido, a entrada gravada do Sulco, as cavernas conhecidas, as escavações e as travessias. Se a faixa estiver ocupada, segue rio abaixo até 40 blocos; depois, de 40 a 60 blocos, nas duas margens, só em blocos nunca explorados. Se ainda falhar, calcula pelo save até onde vão os lugares protegidos ao sul e reserva logo depois deles um trecho acessível da margem oeste onde a vila inteira caiba. A busca sempre termina, e a posição fica **gravada na jornada** |
| 2 | Nome | **Cais da Lanterna** |
| 3 | Pessoas | **Tia Lumi**, comerciante (a balança pendurada no toldo); **Pescador Tomé**, morador (a vara sobre a água; dá uma pista curta sobre algo rio acima); **Mestre Brasa**, ferreiro (a bigorna recortada contra a luz da forja) |
| 4 | O que Lumi vende | **A**: Grama Sangue-de-Coelho, Raiz Amarga, Carne Macia Assada, Tocha, Tira de Amarração, Pedra de Amolar e Bolsa Simples. A **bolsa é a compra maior** da barraca |

Regras gerais já pedidas (não são decisões):
- Toda compra, venda e encomenda confere saldo, materiais e estoque antes de descontar qualquer coisa. Uma recusa não
  muda nada.
- Ao meditar e continuar, a vila, os itens e as Moedas correspondem à mesma gravação.
- O grau de raridade é sorteado **uma única vez**, quando a peça nasce (regra da T18c, `UnitStore.Sync → RollNew`). O
  conserto preserva o grau, os bônus e o histórico de desgaste (o contador de consertos da T18b).

## Respostas do criador (2026-12-05, aprovadas em lote)

| # | Resposta | O que fica valendo |
|---|---|---|
| 5 | **A** | A tabela de preços. A prancha mostra a transação do ponto de vista do jogador: chega com 0, vende 1 Pele Fina por 8, compra 1 Grama Sangue-de-Coelho por 6 e sai com 2 Moedas |
| 6 | **A, 30** | Bolsa Simples a 30 Moedas. A receita da fogueira continua. Com as 25 da bolsinha e 1 Pele Fina, compra a bolsa e sobram 3 |
| 7 | **A** | Erva 5, raiz 3, carne assada 4, tochas 3, tiras 6, pedras de amolar 2, repostas até esses limites ao amanhecer. A bolsa tem máximo de 1 e volta no **terceiro amanhecer depois da compra**. O que o jogador vende não abastece a barraca. Meditar e continuar preserva o estoque e o dia da próxima reposição |
| 8 | **A, com exceção** | Lumi compra materiais comuns da caça e da coleta. **Exceção:** recompra Grama Sangue-de-Coelho e Raiz Amarga por 2 cada (e as vende por 6): são os únicos itens da própria barraca que ela recompra. Aceita a **Pele de Cobra** comum que Tomé cita. Materiais raros e peças prontas ficam fora. O valor aparece antes de confirmar |
| 9 | **A** | Lumi atende das 6h até antes das 19h. Às 19h o toldo baixa, e a fala de fechada diz que ela volta de manhã |
| 10 | **A** | Brasa atende das 6h até antes das 21h. Das 19h às 21h ainda dá para consertar, encomendar ou retirar. Depois das 21h ficam as brasas, e o serviço reabre às 6h |
| 11 | **A** | Dentro da cerca, as ações ofensivas são bloqueadas **antes** de gastar Ki, Vigor, durabilidade ou iniciar a recarga. A dica "Aqui não" basta. Caminhar, esquivar, conversar, abrir a bolsa e consumir continuam livres. Animais ficam fora da cerca. A segurança vale também para um projétil lançado de fora que atravesse a entrada |
| 12 | **A** | Brasa conserta uma peça do jogador e fabrica peças raras por encomenda |
| 13 | **A** | As três encomendas: Machado de Jade, Lâmina de Obsidiana e Colete Casca-de-Ferro |
| 14 | **A** | Machado: 2 Jade da Carpa Celeste + 1 Tora de Pinho + 1 Tira de Amarração. Lâmina: 2 Obsidiana do Portão Sombrio + 1 Galho Rijo + 1 Tira. Colete: 1 Couro Casca-de-Ferro + 2 Tiras + 1 Agulha de Osso (consumida). Os ids das peças e dos ingredientes que já existem |
| 15 | **A** | Mão de obra: machado 24, lâmina 18, colete 30 Moedas, além dos materiais. Antes de aceitar, mostra o preço e quanto o jogador tem de cada ingrediente. Se faltar algo, diz o que falta e não mexe no saldo nem nos materiais |
| 16 | **A, com a pista de C** | As fontes jogáveis atuais. Brasa dá uma pista curta e opcional de onde procurar o material da receita escolhida. Os raros vêm da exploração e da caça. Os desenhos dos minérios do criador ficam como estão |
| 17 | **A** | Pronta no amanhecer seguinte. No máximo uma pendente de cada modelo, contando a pronta que espera retirada. Cobra uma vez, na aceitação. Na retirada, cria um único exemplar e sorteia o grau uma vez. Se a bolsa não comportar a peça, ela fica pronta com Brasa. Pedido, pagamento e entrega correspondem à mesma jornada, ao continuar pelo save principal ou pela cópia anterior (Atelier 06) |
| 18 | **A** | Máximo inicial das peças de Brasa: machado 150, lâmina 45, colete 200. Pagar pelo trabalho não dá prática de Fabricação |
| 19 | **A** | A regra da T18b no exemplar escolhido, com o contador de consertos da unidade compartilhado com a fogueira. Brasa devolve 50% a mais sobre a recuperação-base do material, até o novo máximo. Grau e propriedades preservados. A prévia mostra durabilidade atual, resultado, material e taxa. Exemplo: no primeiro conserto do Machado de Jade, o máximo cai de 150 para 135 e 1 Jade recupera até 75 pontos. Se o próximo conserto fizer a peça desaparecer, avisa antes de cobrar |
| 20 | **A** | Taxa: 3 Moedas para peça comum e 6 para peça de material raro. Depende do material da peça, não do grau sorteado |
| 21 | **A** | Armas, ferramentas, roupas e capacetes que têm durabilidade e regra de conserto. Aceita uma peça quebrada que ainda exista e recusa uma inteira sem cobrar. Com dois exemplares iguais, mostra o grau e o desgaste de cada um para o jogador escolher |
| 22 | **A, texto ajustado** | "Rio acima, vi uma víbora nas pedras quentes. A Lumi compra a pele." A pista vai uma vez para o caderno, sem marcador. O lugar e a venda correspondem ao que o jogador encontra |
| 23 | **B** | Até 80 caracteres por fala obrigatória, avançar e pular por teclado ou mouse. A pista da 22 fica na conversa opcional de Tomé. Lumi aberta: "Quer vender o que trouxe ou levar algo para a volta?" · Barraca fechada: "A balança dorme. Volte de manhã." · Tomé: "Puxe um banco. Hoje o peixe mordeu cedo." · Brasa: "Trouxe material? Posso fazer uma peça ou consertar a sua." · Encomenda pronta: "Sua encomenda está pronta. Quer levar?" |
| 24 | **A** | No mesmo mapa da Planície, com a entrada norte e o acesso pelo cais. Na primeira entrada, mostra "Cais da Lanterna" e registra a descoberta no mapa. Os 7.560 px valem até a entrada acessível mais próxima do despertar, contando os dois acessos. A posição escolhida fica gravada na jornada |
| 25 | **A** | Uma placa na Galeria de elementos leva à entrada norte da vila da semente da Galeria. O Laboratório de testes abre vazio. Na campanha, a vila se descobre seguindo o riacho |
| 26 | **A** | "Moedas" e o saldo atual da carteira para compra, venda, encomenda e conserto |

**O que a prancha precisa responder** (pedido do criador):
- Do vau, de dia e ao anoitecer, a lanterna é reconhecível como primeiro sinal e o cais como chegada, na escala real do jogo?
- Às 20h, o toldo, a luz e a silhueta da bigorna mostram que Lumi fechou e Brasa ainda trabalha? Os três NPCs se distinguem a 1×?
- Na barraca, fica claro quanto se recebe pela pele, quanto se paga pela erva e quanto sobra?
- Na oficina, dá para escolher entre dois exemplares da mesma peça, prever o desgaste depois do conserto e distinguir uma
  encomenda pendente de uma pronta?

## O que já está definido no código e nas fichas (só para consulta)

| Assunto | Hoje | Onde |
|---|---|---|
| Moedas | Saldo inteiro, `Wallet.Receive` / `Wallet.Spend` com recusa, bolsinha de +25 perto da esteira | `src/Items/Wallet.cs` |
| Receita da Bolsa Simples na fogueira | 1 Pele Comum + 2 Tiras de Amarração (1 Pele Rasgada dá 2 tiras) | `plains_items.json` → `bolsa_pele` |
| Receitas previstas das três peças raras | Machado de Jade: 2 Jade da Carpa Celeste + 1 Tora + 1 Tira. Lâmina de Obsidiana: 2 Obsidiana + 1 Galho Rijo + 1 Tira. Colete Casca-de-Ferro: 1 Couro Casca-de-Ferro + 2 Tiras + 1 Agulha de Osso (gasta) | campo `onde` de cada peça em `assets/data/equipamento/` |
| De onde vêm os materiais raros | Jade: veios Escama de Jade e Leque da Carpa (Bosque do Orvalho, margens) e Cauda da Ascensão (grutas, masmorras, túmulos). Obsidiana: Farpa do Umbral e Pilares do Silêncio (encosta dos lobos) e Portão Sem Sombra (subterrâneo). Couro Casca-de-Ferro: Javali Casca-de-Ferro (1 em 50 javalis), com Esfolar Adepto ou Iniciante guiando o Ki. Agulha de Osso: 1 Ossos dá 2 (ossos de javali, cervo ou lobo, com Preparo Iniciante) | `design/gdd/materiais-raros.md` §3.1, `plains_items.json` |
| Números das peças | Machado de Jade: força 2, durabilidade 150, condução 15%. Lâmina: dano 3, encadeia 2, alcance 24, durabilidade 45. Colete: defesa 0,16, peso 0,14, durabilidade 200 | arquivos das peças |
| Material do conserto | Machado: 1 Jade (devolve 50). Lâmina: 1 Obsidiana (devolve 15). Colete: 2 Tiras (devolve 40) | `durability.repair` de cada peça |
| Regra do conserto (T18b) | Cada conserto baixa o máximo: 10%, depois 15%, 20%… do máximo original. No zero do máximo, a peça some (a lista avisa antes). A Pedra de Amolar perde um terço disso. Fabricação: Iniciante e Adepto devolvem +25% no conserto, Mestre +50%; peça nova com +20% (Adepto) ou +40% (Mestre) de máximo | `_regras.json` → `durability` |

## Decisões pendentes

### 5. Tabela de preços (proposta)
**Pergunta:** você aprova os preços de compra e de venda de Lumi?

**O que Lumi paga (você vende):**

| Item | Moedas (proposta) |
|---|---|
| Pele Rasgada / Comum / **Fina** | 2 / 4 / **8** |
| Couro Rasgado / Comum / Grosso | 3 / 6 / 12 |
| Carne crua Macia / Rija | 2 / 1 |
| Presas de Javali | 5 |
| Tendão | 2 |
| Grama Sangue-de-Coelho / Raiz Amarga | 2 / 2 |
| Outros materiais comuns da caça e da coleta | mesma escala no arquivo de dados (lista completa no relatório da implementação) |

**O que Lumi cobra (você compra):**

| Item | Moedas (proposta) |
|---|---|
| **Grama Sangue-de-Coelho** | **6** |
| Raiz Amarga | 6 |
| Carne Macia Assada | 5 |
| Tocha | 4 |
| Tira de Amarração | 3 |
| Pedra de Amolar | 10 |
| **Bolsa Simples** | **30 ou 40** (decisão 6) |

**Opções:** A) aprovar como está; B) mudar números (escreva quais).

**Recomendação:** A.

**Efeito para o jogador:**
- Chega com 0 Moedas, vende 1 Pele Fina (**+8 → 8**), compra 1 erva (**−6 → 2**): **sai com 2 Moedas**.
- Com as 25 Moedas da bolsinha:
  - kit da volta (erva, raiz, carne e tocha = 21), **sobram 4**;
  - kit de reparo (Pedra de Amolar, erva, carne e tocha = 25), **exato**;
  - 4 ervas = 24, **sobra 1**.

### 6. Preço da Bolsa Simples (proposta), depende de 5
**Pergunta:** a bolsa custa 30 ou 40 Moedas?

**Opções:**
- **A) 30.** Com as 25 Moedas, basta **1 Pele Fina** (25 + 8 = 33): você compra a bolsa e sai com 3. Também dá com
  2 Peles Comuns ou 3 Peles Rasgadas. Sem as 25: 4 Peles Finas.
- **B) 40.** Com as 25 Moedas, são **2 Peles Finas** (25 + 16 = 41, sobra 1). Sem elas: 5 Peles Finas. Vira uma meta
  para a segunda visita.

**Recomendação:** A. O percurso que você quer jogar (bolsinha, uma caçada, uma pele, uma compra útil) termina com a bolsa
já na primeira ida, e ela continua cinco vezes mais cara que a erva.

**Efeito para o jogador:** decide se a compra maior cabe na primeira visita ou fica para a seguinte. A receita na fogueira
continua existindo: a loja vende comodidade.

### 7. Estoque e reposição ao amanhecer (proposta), depende de 5
**Pergunta:** você aprova o estoque diário e a reposição?

| Item | Estoque por dia (proposta) |
|---|---|
| Grama Sangue-de-Coelho | 5 |
| Raiz Amarga | 3 |
| Carne Macia Assada | 4 |
| Tocha | 3 |
| Tira de Amarração | 6 |
| Pedra de Amolar | 2 |
| Bolsa Simples | 1, repõe **a cada 3 dias** |

**Opções:**
- **A)** repõe tudo no primeiro amanhecer depois da compra, e a bolsa a cada 3 amanheceres;
- **B)** não repõe (estoque único por jornada);
- **C)** estoque sem limite.

**Recomendação:** A. O estoque gravado no save é o da última reposição menos o que você comprou. O que você vende a Lumi
**não** entra no estoque dela.

**Efeito para o jogador:** voltar outro dia encontra a barraca cheia de novo, e não dá para esvaziar a loja de uma vez.

### 8. O que Lumi compra
**Pergunta:** quais itens Lumi aceita comprar?

**Opções:**
- **A)** só materiais comuns da caça e da coleta. Não compra materiais raros (jade, obsidiana, Couro Casca-de-Ferro,
  minérios de cultivo, penas e couros raros: ficam para o ferreiro e para o leilão da T16), nem peças prontas, nem os
  itens que ela vende. Regra fixa: o preço de compra dela é sempre **pelo menos o dobro** do que ela paga pelo mesmo item;
- **B)** compra tudo, inclusive raros, por um preço baixo;
- **C)** compra também peças prontas, por uma fração do valor.

**Recomendação:** A.

**Efeito para o jogador:** não existe lucro em comprar e revender. Os materiais raros não somem numa venda impensada,
porque seguem para as encomendas de Brasa (decisões 13 a 17).

### 9. A loja à noite
**Pergunta:** a barraca de Lumi fecha à noite?

**Opções:**
- **A)** fecha **das 19h às 6h** (proposta). Lumi dorme; o toldo fica baixado; a fala diz "Volte de manhã" e a loja não
  abre;
- **B)** fica aberta o tempo todo.

**Recomendação:** A. Usa o dia e a noite que já existem e dá motivo para a lanterna.

**Efeito para o jogador:** chegar ao anoitecer pede esperar perto da fogueira da vila ou voltar de manhã. A prancha
mostra a barraca aberta de dia e fechada ao anoitecer.

### 10. Mestre Brasa à noite, depende de 9
**Pergunta:** a oficina segue o mesmo horário?

**Opções:**
- **A)** a forja fica acesa até **21h** (proposta): a bigorna aparece recortada contra a luz ao anoitecer, e Brasa atende
  até as 21h; das 21h às 6h ele dorme e só a brasa fica visível;
- **B)** o mesmo horário de Lumi;
- **C)** atende o tempo todo.

**Recomendação:** A. É o contraluz da bigorna que você pediu na prancha, e ainda dá uma hora a mais para quem chega
tarde.

**Efeito para o jogador:** mesmo chegando depois das 19h, ainda dá para consertar ou buscar uma encomenda.

### 11. Atacar perto de um NPC
**Pergunta:** o que acontece se o jogador ataca dentro da vila?

**Opções:**
- **A)** dentro da cerca da vila, golpe, técnica, Disparo de Ki e passo de ataque não saem; aparece uma dica curta ("Aqui
  não"). Animais não entram na vila;
- **B)** o golpe sai, mas não acerta NPCs;
- **C)** o golpe sai e acerta: a vila reage (portas fecham, a loja se recusa por um dia).

**Recomendação:** A, nesta etapa.

**Efeito para o jogador:** a vila é um lugar seguro. Andar, esquivar, abrir a bolsa, comer e conversar continuam normais.
Abrir a fala ou a loja nunca dispara uma ação no mundo (regra da T06).

### 12. Serviços do Mestre Brasa
**Pergunta:** o que Brasa faz nesta entrega?

**Opções:**
- **A)** conserto de peças **e** encomendas das peças raras;
- **B)** só conserto;
- **C)** só encomendas.

**Recomendação:** A.

**Efeito para o jogador:** a vila passa a ter um destino para os minérios das cavernas e um conserto sem precisar de
fogueira.

### 13. Quais encomendas entram nesta entrega, depende de 12
**Pergunta:** quais peças Brasa aceita encomendar agora?

**Opções:**
- **A)** as três: Machado de Jade, Lâmina de Obsidiana e Colete Casca-de-Ferro;
- **B)** só o Machado de Jade e a Lâmina de Obsidiana (o colete fica para depois, porque o couro é raro: 1 em 50 javalis);
- **C)** só o Machado de Jade.

**Recomendação:** A. As três receitas já estão reservadas para ele, e a raridade do couro é parte da graça do colete.

**Efeito para o jogador:** decide quais peças raras já podem ser obtidas na campanha. Até agora, elas só existem no
Laboratório.

### 14. Receita de cada encomenda (proposta), depende de 13
**Pergunta:** você aprova os ingredientes? São os que já estão escritos nos arquivos das peças.

| Peça | Ingredientes (proposta) |
|---|---|
| Machado de Jade | 2 Jade da Carpa Celeste + 1 Tora de Pinho + 1 Tira de Amarração |
| Lâmina de Obsidiana | 2 Obsidiana do Portão Sombrio + 1 Galho Rijo + 1 Tira de Amarração |
| Colete Casca-de-Ferro | 1 Couro Casca-de-Ferro + 2 Tiras de Amarração + 1 Agulha de Osso (gasta) |

**Opções:** A) aprovar; B) mudar (escreva quais).

**Recomendação:** A.

**Efeito para o jogador:** você leva os materiais e Brasa faz a peça. Tora, Galho Rijo, Tiras e Agulha são comuns; o
material raro é o que dá o trabalho.

### 15. Preço da encomenda em Moedas (proposta), depende de 5 e 14
**Pergunta:** quanto Brasa cobra pelo trabalho, além dos materiais?

| Peça | Moedas (proposta) |
|---|---|
| Machado de Jade | 24 |
| Lâmina de Obsidiana | 18 |
| Colete Casca-de-Ferro | 30 |

**Opções:**
- **A)** os valores acima;
- **B)** pela metade (12 / 9 / 15);
- **C)** de graça (só os materiais).

**Recomendação:** A. Cada encomenda custa entre 2 e 4 Peles Finas, perto do preço da Bolsa Simples. O material raro
continua sendo o obstáculo principal; as Moedas dão um motivo para vender o que se caça.

**Efeito para o jogador:** a ordem natural fica: caçar → vender a Lumi → encomendar a Brasa.

### 16. Origem jogável dos ingredientes, depende de 13
**Pergunta:** você aceita as origens que já existem, sem fonte nova?

**Opções:**
- **A)** as origens atuais (tabela "já definido" acima). Brasa não vende materiais raros;
- **B)** Brasa também vende 1 Jade e 1 Obsidiana por semana, caros (proposta: 20 Moedas cada);
- **C)** Tomé ou Brasa dão uma pista sem marcador de onde achar os veios.

**Recomendação:** A, com a pista C só como fala curta de Brasa ("Jade? Procure nas margens do bosque."), sem marcador.

**Efeito para o jogador:**
- O Machado de Jade é viável cedo, porque o jade pequeno aparece no Bosque do Orvalho.
- A Lâmina pede a encosta dos lobos ou uma caverna.
- O Colete depende de achar um Javali Casca-de-Ferro.

### 17. Quando a encomenda fica pronta
**Pergunta:** a peça sai na hora ou depois?

**Opções:**
- **A)** fica pronta no **amanhecer seguinte**. Materiais e Moedas saem só quando Brasa aceita, depois de conferidos; a
  encomenda fica gravada no save; buscá-la é falar com ele de novo. Até uma encomenda por peça de cada vez;
- **B)** sai na hora;
- **C)** leva um tempo real fixo (proposta: 2 horas do relógio do jogo).

**Recomendação:** A. Dá sentido à palavra "encomenda" e um motivo para voltar à vila.

**Efeito para o jogador:**
- Uma ida para encomendar, outra para buscar (ou dormir perto e buscar de manhã).
- O grau de raridade é sorteado no momento em que a peça nasce, na entrega, uma única vez.

### 18. A Fabricação na peça nova de Brasa
**Pergunta:** a peça feita por Brasa recebe bônus de máximo da Fabricação?

**Opções:**
- **A)** não: sai com o máximo do arquivo (Machado 150, Lâmina 45, Colete 200). A sua Fabricação não conta, porque quem
  fabrica é ele;
- **B)** Brasa trabalha como Mestre: +40% de máximo em toda peça (210 / 63 / 280);
- **C)** vale a sua Fabricação (Adepto +20%, Mestre +40%).

**Recomendação:** A. Mantém os números aprovados na prancha da T18c e não deixa a encomenda mais forte que a fabricação
própria futura.

**Efeito para o jogador:** a peça encomendada é exatamente a que você viu no Laboratório, com o grau sorteado.

### 19. Conserto com Brasa
**Pergunta:** como o conserto dele se compara com o da fogueira?

**Opções:**
- **A)** a mesma regra da T18b: o mesmo material da peça, a mesma perda de máximo (10%, 15%, 20%…), o **mesmo contador** de
  consertos da unidade. Brasa devolve como Mestre (+50% do que o material devolve), sem precisar de chama, e cobra uma
  taxa em Moedas (decisão 20). O grau, os bônus e o desgaste acumulado são preservados;
- **B)** como A, mas Brasa perde só **metade** do máximo que a fogueira perderia (um conserto melhor, pago);
- **C)** exatamente igual à fogueira, sem o bônus de Mestre (só não precisa de chama).

**Recomendação:** A. O conserto continua tendo custo permanente, que é a regra que você criou, e Brasa vale a viagem
porque devolve mais.

**Efeito para o jogador:**
- Exemplo com o Machado de Jade gasto: 1 Jade devolve 75 em vez de 50.
- O máximo cai de 150 para 135 no primeiro conserto, como na fogueira.
- Uma peça perto de sumir mostra o mesmo aviso antes.

### 20. Taxa do conserto (proposta), depende de 19
**Pergunta:** quanto custa cada conserto com Brasa?

**Opções:**
- **A)** 3 Moedas para peças comuns e 6 para peças raras (com `material`);
- **B)** proporcional aos pontos devolvidos (1 Moeda a cada 10 pontos, no mínimo 1);
- **C)** de graça.

**Recomendação:** A. É simples de ler na tela e barato perto do preço da encomenda.

**Efeito para o jogador:** o conserto com Brasa custa menos de uma Pele Fina.

### 21. O que Brasa conserta, depende de 19
**Pergunta:** quais peças ele aceita?

**Opções:**
- **A)** toda peça com durabilidade: armas, ferramentas, roupas e capacetes (as roupas hoje só se consertam na fogueira);
- **B)** só armas e ferramentas;
- **C)** só as três peças raras.

**Recomendação:** A. Uma peça quebrada (no zero) também pode ser consertada, como na fogueira. Uma peça inteira é recusada
sem custo.

**Efeito para o jogador:** a vila conserta tudo. A fogueira continua valendo para quem está longe.

### 22. A pista de Tomé rio acima
**Pergunta:** o que Tomé conta ter visto?

**Opções:**
- **A)** "Rio acima, nas pedras quentes, a víbora toma sol. A pele dela vale bem com a Lumi." (Pedras do Riacho; liga a
  pista à venda);
- **B)** "Rio acima, um pato verde feito jade. Só aparece cedo." (o Pato-de-Jade, raro; pode não estar perto do riacho
  nessa semente);
- **C)** "Rio acima, perto do vau, uma tartaruga velha. Casco duro, carne boa." (a tartaruga da margem úmida).

**Recomendação:** A. A víbora fica sempre na margem do riacho, ao norte da clareira, então a pista funciona em toda
semente, e a Pele de Cobra fecha o ciclo caçar → vender. A pista vai para o caderno uma vez, sem marcador.

**Efeito para o jogador:** dá vontade de subir o riacho de novo depois da primeira venda.

### 23. As falas obrigatórias
**Pergunta:** você aprova o limite e as falas de abertura (proposta)?

**Regra:** cada fala obrigatória tem no máximo **80 caracteres**, com avançar/pular por teclado e mouse; "Perguntar" é
opcional.

| Quem | Fala de abertura (proposta) |
|---|---|
| Tia Lumi (de dia) | "Pesou na mão? Eu pesei na balança. Quer vender ou comprar?" |
| Tia Lumi (fechada) | "A balança dorme. Volte de manhã." |
| Pescador Tomé | "O peixe morde cedo. Rio acima, as pedras quentes guardam víbora." |
| Mestre Brasa | "Traga o metal, eu dou a forma. Consertar ou encomendar?" |
| Mestre Brasa (pronta) | "Saiu da água fria. É sua." |

**Opções:** A) aprovar; B) mudar (escreva quais).

**Recomendação:** A.

**Efeito para o jogador:** nenhuma fala trava o jogo por mais de uma linha antes das opções.

### 24. Entrar na vila
**Pergunta:** a vila é uma cena separada ou fica no mesmo mapa?

**Opções:**
- **A)** mesmo mapa, sem trocar de cena: a cerca tem duas entradas (norte, pelo caminho da margem, e o cais); o nome
  aparece ao passar a cerca pela primeira vez, e a vila entra no mapa;
- **B)** troca de cena ao passar o portão.

**Recomendação:** A. O dia, a noite e o clima continuam iguais dentro e fora, e a vista do vau na prancha é a vista real.

**Efeito para o jogador:** você vê a vila chegando, sem tela de carregamento.

### 25. Atalho para experimentar
**Pergunta:** como chegar rápido à vila para testar?

**Opções:**
- **A)** uma placa na **Galeria de elementos** (Painel → "▶ Jogar" → "Galeria de elementos") que leva até a entrada norte do
  Cais da Lanterna da semente da Galeria. O laboratório continua vazio;
- **B)** só pela campanha (o minuto de caminhada);
- **C)** um novo cenário no menu "Cenário de teste" do laboratório.

**Recomendação:** A. Segue o mesmo caminho da porta do Sulco e não mexe no laboratório.

**Efeito para o jogador:** para testar, a vila fica a um clique e um passo; na campanha, continua a um minuto de
caminhada.

### 26. Moeda
**Pergunta:** a moeda continua única e com o nome "Moedas" (decisões 2 e 3 da T14)?

**Opções:**
- **A)** sim, só "Moedas";
- **B)** cobre, prata e ouro;
- **C)** Moedas mais pedras espirituais para itens de cultivo.

**Recomendação:** A, por enquanto. A troca de nome fica para quando a cidade (T16) chegar.

**Efeito para o jogador:** um único saldo no alto da bolsa e em todas as telas da vila.

## Dependências entre decisões

- 6 e 7 dependem de 5.
- 10 depende de 9.
- 13 depende de 12; 14, 16 e 17 dependem de 13; 15 depende de 5 e de 14.
- 20 e 21 dependem de 19.
- 18 e 19 só valem se 12 for A ou incluir o serviço correspondente (B só conserto: vale 19 a 21; C só encomendas: vale 18).

## Respostas (preenchidas pelo criador em 2026-12-05)

```text
5.  Preços:                      A
6.  Bolsa Simples:               A (30)
7.  Estoque e reposição:         A (bolsa volta no 3º amanhecer depois da compra)
8.  O que Lumi compra:           A, recompra só erva e raiz por 2; aceita Pele de Cobra
9.  Loja à noite:                A (6h até antes das 19h)
10. Brasa à noite:               A (6h até antes das 21h)
11. Atacar perto de NPC:         A (bloqueio antes de gastar; vale para projétil de fora)
12. Serviços de Brasa:           A
13. Encomendas nesta entrega:    A (as três)
14. Receitas:                    A
15. Preço das encomendas:        A (24/18/30)
16. Origem dos ingredientes:     A, com a pista curta de C
17. Quando fica pronta:          A (amanhecer seguinte; uma por modelo)
18. Fabricação na peça de Brasa: A (sem prática de Fabricação)
19. Conserto com Brasa:          A (contador compartilhado; aviso antes de sumir)
20. Taxa do conserto:            A (3/6, pelo material)
21. O que Brasa conserta:        A (escolha entre exemplares iguais)
22. Pista de Tomé:               A (texto ajustado)
23. Falas:                       B (textos da tabela acima)
24. Entrar na vila:              A
25. Atalho para testar:          A
26. Moeda:                       A
```
