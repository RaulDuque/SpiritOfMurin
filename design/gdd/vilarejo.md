# Cais da Lanterna — o primeiro vilarejo

*T15. Decisões 1 a 26 do criador em `promptgpt/T15-decisoes-pendentes.md` (2026-12-05), prancha aprovada no commit
d9d8715 (`user-docs/relatorios/2026-12-05-t15-prancha-cais-da-lanterna.html`) e as três propostas aprovadas no pedido de
implementação: Pele de Cobra a 5 Moedas, encaixe com o poste da lanterna 5 ladrilhos ao sul do vau, lanterna das 18h30 às
6h. Dados: `assets/data/plains/plains_vilarejo.json`.*

## 1. Overview

O Cais da Lanterna é uma vila de pescadores na margem oeste do riacho, encontrada seguindo a água para o sul. Fica no
mesmo mapa da Planície, sem troca de cena. Tem cerca de bambu, portão norte, cais com barco, quatro casas baixas, um poço,
a barraca de Tia Lumi junto ao cais e a oficina de Mestre Brasa no canto noroeste. Pescador Tomé fica sentado na ponta do
cais. Na barraca, o jogador vende materiais comuns e compra sete itens com as Moedas da jornada. Na oficina, conserta
peças pela regra da T18b com 50% a mais de rendimento e encomenda as três peças raras da T18c. O lugar é escolhido uma vez
por jornada, gravado e reutilizado.

## 2. Player Fantasy

"Segui o riacho por um bom tempo. Primeiro vi uma lanterna vermelha na margem, depois o portão e o cais. Vendi as peles da
caçada, vi as Moedas subirem e voltei com uma erva e uma tocha. À noite, a forja de Brasa é a luz mais forte da vila." A
vila é um respiro: dentro da cerca ninguém ataca e nada ataca o jogador.

## 3. Detailed Rules

**Lugar (decisões 1, 24 e proposta 2)**
- A vila se encaixa num vau do riacho. O poste da lanterna fica `lantern_after_ford` (5) linhas depois do fim do vau, na
  margem, junto à água. A cerca norte fica `gate_after_lantern` (4) linhas depois do poste. O cais fica na linha
  `dock_row` (5) dentro da cerca e entra `dock_into_water` (1,6) ladrilho na água.
- A cerca (16 × 17 ladrilhos) encosta na margem sem invadi-la. Entre a cerca e a água sobra a faixa de margem para andar a
  pé. A pegada da vila inclui a cerca, a faixa de margem, o riacho ao lado e a linha do poste.
- A pegada, com folga de `protect_margin`, precisa estar livre de lagos (e do disco de folga de cada lago), bocas de
  caverna (incluindo a entrada gravada do Sulco), travessias, Bosque do Orvalho, Encosta Cinzenta, lugares fixos e do que
  uma jornada antiga explorou ou mexeu (blocos andados, coletas, mortes, marcas, pistas, fogueiras, buracos).
- A entrada mais próxima (portão norte ou ponta do cais junto à cerca) fica a pelo menos `min_entrance_px` (7.560 px) em
  linha reta do despertar.
- **Busca finita:** (1) margem oeste com a cerca na faixa de 15 a 18 blocos ao sul; (2) rio abaixo até 40 blocos;
  (3) de 40 a 60 blocos, primeiro na margem oeste, depois na leste, só em blocos nunca explorados; (4) a reserva: calcula
  pelo save a linha mais ao sul dos lugares protegidos, soma `fallback_beyond_chunks` e procura por `fallback_span_chunks`
  blocos; (5) se nem a reserva tiver lugar limpo, usa o primeiro vau dela. A posição vai para o save (`VillageAt`) e é
  reutilizada.
- Na margem leste, a vila é espelhada: o cais aponta para oeste.

**Entrada (decisão 24)**
- Na primeira entrada na cerca: faixa "Cais da Lanterna", anotação no caderno e a marca no mapa e no minimapa.

**Horários (decisões 9, 10 e proposta 3), pelo relógio da jornada**
- Lanternas: acesas das 18h30 às 6h.
- Tia Lumi: das 6h até antes das 19h. Às 19h o toldo baixa e a barraca fecha. Fechada, responde "A balança dorme. Volte de
  manhã." Às 20h a janela da casa dela está acesa.
- Mestre Brasa: das 6h até antes das 21h. Das 19h às 21h a forja é a luz mais forte, e Brasa e a bigorna ficam em
  silhueta contra o laranja. Depois das 21h só resta a brasa.

**Segurança (decisão 11)**
- Dentro da cerca, corte, Reforço e Disparo de Ki são recusados antes de gastar Ki, Vigor ou durabilidade e antes de
  iniciar a recarga. Aparece "Aqui não". Andar, esquivar, falar, abrir a bolsa e consumir continuam livres.
- O Disparo de Ki para na cerca, também quando vem de fora e passa por uma entrada.
- A cerca e as duas aberturas (portão e cais) têm corpos na camada de água: os animais não entram, e o jogador passa
  pelas aberturas.
- Dentro da pegada não nasce objeto gerado nem animal.

**Conversas (decisões 3, 22 e 23)**
- E perto da pessoa abre a fala com nome, a linha (até 80 caracteres) e as opções. W/S ou o mouse escolhem; E, Enter ou
  clique confirmam; Esc, a tecla da bolsa ou o botão direito fecham.
- Tia Lumi: "Quer vender o que trouxe ou levar algo para a volta?" → "Vender e comprar" abre a barraca na bolsa.
- Pescador Tomé: "Puxe um banco. Hoje o peixe mordeu cedo." → "Perguntar": "Rio acima, vi uma víbora nas pedras quentes.
  A Lumi compra a pele." A pista vai para o caderno uma vez, sem marcador.
- Mestre Brasa: "Trouxe material? Posso fazer uma peça ou consertar a sua." Com encomenda pronta: "Sua encomenda está
  pronta. Quer levar?" Opções: levar a encomenda, consertar ou encomendar, e "Onde acho o material para…" (uma pista curta
  por peça).

**Barraca de Tia Lumi (decisões 4 a 8, 26 e proposta 1)**
- Ela paga: Pele Rasgada 2, Comum 4, Fina 8; Couro Rasgado 3, Comum 6, Grosso 12; Carne crua Macia 2, Rija 1; Presas de
  Javali 5; Tendão 2; Grama Sangue-de-Coelho 2 (todas as qualidades); Raiz Amarga 2; Pele de Cobra 5; os outros materiais
  comuns de caça e coleta na mesma escala (em dados). Não compra material raro nem peça pronta. Dos itens dela, recompra
  só erva e raiz.
- Ela vende: Grama Sangue-de-Coelho 6, Raiz Amarga 6, Carne Macia Assada 5, Tocha 4, Tira de Amarração 3, Pedra de Amolar
  10, Bolsa Simples 30.
- Estoque diário: erva 5, raiz 3, carne 4, tocha 3, tira 6, pedra 2. A cada amanhecer volta ao limite. A Bolsa Simples tem
  1 e volta no 3º amanhecer depois da compra. A venda do jogador não abastece a barraca. Meditar ou continuar mantém o
  estoque e a contagem dos amanheceres.
- Cada linha mostra o valor e o saldo antes e depois. Compra: confere aberta, estoque e saldo antes de descontar; falta
  de dinheiro diz "Falta 1 Moeda" ou "Faltam 8 Moedas" e nada muda.

**Oficina de Mestre Brasa (decisões 12 a 21)**
- **Conserto:** a unidade escolhida (com duas peças iguais, cada uma aparece com o grau e o desgaste). Regra da T18b: o
  máximo cai primeiro (10%, 15%, 20%… do original, contador compartilhado com a fogueira); depois o material devolve 50%
  a mais que a base, até o novo máximo. Grau e propriedades ficam. A prévia mostra durabilidade atual, resultado,
  material e mão de obra. Peça inteira: recusa sem cobrar. Peça quebrada que ainda existe: aceita. Se o conserto levar o
  máximo daquela unidade a 0, o primeiro toque avisa e o segundo conserta mesmo assim (a peça se desfaz). A túnica verde
  não aceita o conserto que a desfaria. Não dá prática de Fabricação.
- **Mão de obra do conserto:** 3 Moedas para peça comum, 6 para peça de material raro (jade, obsidiana, couro
  Casca-de-Ferro). Depende do material, não do grau.
- **Encomendas:** Machado de Jade (2 Jade da Carpa Celeste + 1 Tora + 1 Tira de Amarração + 24 Moedas), Lâmina de
  Obsidiana (2 Obsidiana + 1 Galho Rijo + 1 Tira + 18), Colete Casca-de-Ferro (1 Couro Casca-de-Ferro + 2 Tiras + 1
  Agulha de Osso, gasta, + 30). Mostra o preço e quanto o jogador tem de cada ingrediente antes de aceitar; o que falta é
  dito e nada é gasto. Cobra uma vez, ao aceitar. No máximo uma por modelo, contando a pronta. Fica pronta no amanhecer
  seguinte. Na retirada nasce uma unidade, com máximo 150 / 45 / 200, e a raridade é sorteada uma vez. Não dá prática.
- Encomenda, pagamento e retirada ficam no mesmo estado da jornada: vão juntos no save principal ou na cópia anterior
  (Atelier 06).

**Atalho da Galeria (decisão 25)**
- Na Galeria de elementos, a placa "Placa: Cais da Lanterna" leva ao portão norte da vila da semente da Galeria. O
  Laboratório abre vazio. Na campanha, a vila é encontrada seguindo o riacho.

## 4. Formulas

- **Distância da entrada:** `d = min(|portão|, |cais|)` em px a partir de (0, 0); aceita quando `d ≥ 7.560`.
  7.560 = 105 px/s × 1,2 (Agilidade +20%) × 60 s: pelo menos um minuto andando, mesmo com o bônus.
- **Linhas:** `poste = fim_do_vau + 5`; `cerca_norte = poste + 4`; `cais = cerca_norte + 5`.
- **Cerca na margem oeste:** `coluna_leste = floor(min(CreekX(y) − meia_largura − margem) − 0,5)` nas linhas da cerca.
- **Conserto com Brasa:** `perda = round(original × (0,10 + 0,05 × consertos))`; `novo_máx = máx − perda`;
  `ganho = round(base × 1,5)`; `depois = min(novo_máx, ceil(atual) + ganho)`. Se `novo_máx ≤ 0`, a peça se desfaz.
  Exemplo: Machado de Jade 38/150, primeiro conserto: perda 15 → 135; ganho 50 × 1,5 = 75; 38 + 75 = 113 → **113/135**,
  com 1 Jade e 6 Moedas.
- **Encomenda pronta:** `amanheceres ≥ amanhecer_do_pedido + 1`.
- **Bolsa Simples de volta:** `amanhecer_da_compra + 3`.
- **Exemplos de saldo:** chega com 0, vende 1 Pele Fina → 8, compra 1 erva → 2. Com 25 + 1 Pele Fina = 33, compra a Bolsa
  Simples → 3.

## 5. Edge Cases

- **Faixa ocupada** (lago, caverna, travessia, o que a jornada já andou): a busca desce o rio, depois a faixa larga nas
  duas margens, depois a reserva. Termina sempre.
- **Jornada antiga:** a vila evita o que ela já explorou ou mexeu. Uma vez escolhida, a posição fica gravada e não muda.
- **Mudar os números do encaixe:** não move a vila de uma jornada já gravada.
- **Continuar às 20h:** a lanterna acesa, o toldo baixado, Brasa atendendo, a bigorna recortada contra a forja.
- **Meditar e continuar:** estoque, amanheceres, encomendas e a pista de Tomé voltam iguais. O relógio do jogo não pula
  na meditação, então nenhum amanhecer é contado a mais.
- **Golpe guardado no buffer ao cruzar o portão:** não sai (a mesma checagem roda no início da ação).
- **Disparo de fora pela abertura:** para na cerca.
- **Peça inteira, peça quebrada, duas iguais:** recusa sem cobrar; aceita; cada unidade numa linha.
- **Encomenda dupla:** recusada enquanto houver uma do mesmo modelo, pronta ou não.
- **Bolsa cheia:** a bolsa não tem limite hoje. Se um dia tiver, a encomenda fica pronta com Brasa.
- **Laboratório:** sem vila.

## 6. Dependencies

- **Riacho e vaus** (`PlainsGenerator.CreekX`, `IsFordRow`), **carimbos** (`AddStamp`), **lagos**, **cavernas**
  (`CaveAt`, `SulcoCave`), **travessias**, **Bosque** e **Encosta** (`design/gdd/plains-first-stretch.md`,
  `clima-e-agua.md`, `cavernas.md`, `maestria-travessias.md`).
- **Moedas** (`src/Items/Wallet.cs`), **bolsa** (`design/gdd/inventory-sheet-hud.md`).
- **Durabilidade e conserto** (`design/gdd/durabilidade.md`): `DurabilityRules.PreviewWithBonus`.
- **Peças raras** (`design/gdd/materiais-raros.md`): a raridade sorteada quando a unidade nasce.
- **Relógio do dia** (`DayNight`), **save** (Atelier 06), **mapa** (`MapIcon.Village`).

## 7. Tuning Knobs

Tudo em `assets/data/plains/plains_vilarejo.json`:

| Quero mudar | Campo |
|---|---|
| Faixa preferida, distância mínima, busca rio abaixo, faixa larga, reserva | `placement.*` |
| Distância vau → poste → portão | `placement.lantern_after_ford`, `placement.gate_after_lantern` |
| Tamanho da cerca, portão, linha do cais, quanto ele entra na água | `layout.fence`, `layout.gate`, `layout.dock_row`, `layout.dock_into_water` |
| Onde fica cada casa, poço, barraca, oficina, pessoa | `layout.*` |
| Horários | `hours.*` |
| Luzes | `lights.*` |
| Preço, estoque e volta de cada item da barraca | `shop.sells[]` |
| Quanto Lumi paga | `shop.buys` |
| Rendimento e mão de obra do conserto | `smith.repair_bonus`, `smith.repair_fee_common`, `smith.repair_fee_rare`, `smith.rare_materials` |
| Receitas, mão de obra e pistas das encomendas | `smith.orders[]` |
| Nomes e falas | `people.*` |
| Avisos | `texts.*` |

## 8. Acceptance Criteria

1. Nas sementes 20261126 e 777, a vila existe na margem, a entrada mais próxima está a 7.560 px ou mais do despertar, não
   há objeto gerado nem animal dentro, e ela aparece no mapa depois da primeira entrada.
2. A lanterna aparece antes do portão e do cais quando se desce o riacho.
3. Dentro da cerca, corte, Reforço e Disparo não gastam nada e mostram "Aqui não". Andar, esquivar, falar, bolsa e
   consumo funcionam.
4. Com 0 Moedas e 1 Pele Fina: vender → 8; comprar 1 erva → 2. Comprar sem saldo: "Falta 1 Moeda" / "Faltam 8 Moedas", e
   nada muda.
5. Estoque reposto ao amanhecer; Bolsa Simples só no 3º amanhecer; venda do jogador não abastece.
6. Às 20h: lanterna acesa, toldo baixado, Brasa atendendo, bigorna em silhueta. Depois das 21h, só brasa.
7. Machado de Jade 38/150 → 113/135 com 1 Jade e 6 Moedas. Peça inteira recusada sem cobrar. Aviso antes do conserto que
   desfaz a peça.
8. Encomenda: o que falta é dito sem gastar; aceita cobra uma vez; pronta no amanhecer seguinte; uma por modelo; na
   retirada uma unidade com raridade sorteada.
9. Meditar, fechar e continuar preserva Moedas, estoque, encomendas, amanheceres, a vila descoberta e a posição.
10. Na Galeria, a placa leva ao portão norte. O Laboratório abre vazio.

## T14a · Trilha do Riacho · Ateliê 10 aprovado em 15/12/2026

Os ramais seguem o terreno de base e o eixo da jornada. Uma escavação altera a passagem local, preservando a orientação conhecida. Se a ligação antiga não puder ser demonstrada, conservar os dados e suspender a ronda. Um retorno atrasado continua após o amanhecer quando há passagem. Se o caminho permanecer fechado, Juca espera em segurança e pode encerrar a ronda anterior fora de vista antes da saída seguinte.

O primeiro vau acessível e o acesso imediatamente ao norte do portão gravado delimitam a rota. O jogador encontra a água sozinho. Até três ramais secos e os marcos orientam sem revelar a vila. Descoberta por bloco. Prioridade à margem oeste e travessias rasas. O registro da jornada mantém a ordem vau–Cais. Registros incertos permanecem suspensos até recuperação segura.

Juca dos Covos, aprendiz de Tomé, sai do Cais às 7h em sentido inverso ao registro. A meta é alcançar o vau às 10h e trabalhar até meio-dia. Volta com meta de 16h45 e encerra às 17h se estiver seguro. Perigo a até seis ladrilhos interrompe o trabalho. Desvio local de até três ladrilhos Manhattan do obstáculo. Espera ou recuo prevalecem sobre o horário. Assobio a oito ladrilhos, sandálias com Rastreamento e pista única. Ação livre preserva custo. Juca não é alvo do foco de combate. [Decisões e limites](../../user-docs/relatorios/2026-12-15-atelier10-caminhos-e-viajantes.md).
