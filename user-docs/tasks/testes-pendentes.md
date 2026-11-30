# Testes pendentes — o que foi implementado e ainda não foi testado

*Atualizado em 2026-11-30, depois da T08i (`main` em `c827703`). Pela regra do criador (CLAUDE.md → "Protocolos de
teste"), estas entregas foram só compiladas. Os testes rodam **quando você pedir**: diga "teste a T08e" (Protocolo
Exclusivo, só o que a entrega mexeu) ou "rode o Protocolo Total" (o jogo inteiro). Ao testar um item, marque `[x]` e anote
o resultado. Uma entrega sai desta lista quando todos os itens dela passarem.*

**Atenção:** as fases de teste destas entregas **ainda não existem** no Painel de Testes
(`tools/painel-testes/Suites.cs`). Elas são criadas quando você pedir os testes, com os grupos sugeridos abaixo.
- **Sementes:** 20261126 e 777.
- **Saves isolados:** `user://teste_*.json`.
- **Jornada antiga:** `tests/fixtures/saves/jornada_antes_do_ki.json`.
- **Janela:** no monitor 2.

Legenda: **[auto]** dá para verificar com teste automático. **[olho]** precisa de você olhando no seu monitor.

## Resumo

| Entrega | Grupos sugeridos no Painel | Itens [auto] | Itens [olho] | Relatório |
|---|---|---|---|---|
| T08d — Raposa Ruiva | `T08d` | 10 | 3 | [t08d-raposa](../relatorios/2026-11-30-t08d-raposa.md) |
| T08e — Cervos, Bosque do Orvalho, Cervo de Cristal | `T08e-bosque`, `T08e-manada` | 18 | 3 | [t08e-cervos](../relatorios/2026-11-30-t08e-cervos.md) |
| T08f — Lobos, Alfa, Alfa Carmesim, Encosta Cinzenta | `T08f-encosta`, `T08f-alcateia`, `T08f-cervos` | 28 | 2 | [t08f-lobos](../relatorios/2026-11-30-t08f-lobos.md) |
| T08g — Falcão-de-Vento e Asas-de-Nuvem | `T08g` | 14 | 4 | [t08g-falcao](../relatorios/2026-11-30-t08g-falcao.md) |
| T08i — Coelho Lunar, Casca-de-Ferro, Rastreamento grau 3 | `T08i` | 14 | 4 | [t08i-raros](../relatorios/2026-11-30-t08i-raros.md) |
| **Regressão compartilhada** (seção abaixo) | `T08-regressao` | 12 | — | — |
| **Total** | | **96** | **16** + 16 da conferência manual | |

**Ordem sugerida para rodar:**
1. a regressão compartilhada, porque mexe no que os jogos antigos usam: o javali, o coelho, o save e o gerador;
2. T08e, e depois T08f, porque os lobos dependem da manada;
3. T08d, T08g e T08i, que não dependem umas das outras.

**Antes da T09:** a T09 vai mexer na água e nos ladrilhos. Rodar pelo menos a regressão compartilhada antes evita misturar
um defeito antigo com um novo.

---

## Regressão compartilhada (T08d a T08i mexeram em sistemas usados por todos)

Grupo sugerido: `T08-regressao`. Roda nas duas sementes e na jornada antiga.

- [ ] [auto] **Gerador e semente:** os lugares fixos da clareira continuam iguais, na mesma ordem de criação:
  - o Bosque do Orvalho, depois a Encosta Cinzenta, depois os territórios de falcão;
  - os ladrilhos de cada lugar fixo: fogueira, esteira, bolsinha, sílex, galhos, pinheiro e trouxa, rocha e erva, tocas,
    faisões, víbora, tartaruga, gafanhoto, raposa, javali e terra revirada.
- [ ] [auto] **Sementes antigas:** um território de falcão sorteado **soma** ao ladrilho; nada do que a semente tinha some
  (comparar as features de um bloco antes e depois da T08g).
- [ ] [auto] **Save:** uma jornada salva antes da T08e carrega, ganha o bosque e o território longe do que tocou e grava
  `grove` e `wolf_den`. Carregar de novo os mantém no lugar.
- [ ] [auto] **Blocos:** a manada e a alcateia passam para o bloco onde os bichos estão e não somem na borda. Ao voltar ao
  bloco de origem, não aparece uma segunda manada ou alcateia.
- [ ] [auto] **Javali comum (o código passou a ser compartilhado com o cervo, o lobo e o Casca-de-Ferro):**
  - o Ki concentrado e o golpe reforçado quebram a investida;
  - a Lâmina atravessa o couro com a fração;
  - a barra aparece junto ao animal;
  - não dá para meditar investindo;
  - o `ReceiveHit` sem direção não resvala no javali comum.
- [ ] [auto] **`!` vermelho:** aparece no aviso do javali, do cervo macho, do lobo e do falcão, e some com
  `threat_mark: false`.
- [ ] [auto] **Empurrão de 5 px** no corte que acerta. Não empurra quem está com a guarda, nem a tartaruga, nem as aves
  (pássaros e falcão têm o próprio).
- [ ] [auto] **Ossos e Agulha de Osso:** os ossos saem com a carne de javali, cervo e lobo a partir do Preparo Iniciante, e
  1 Ossos vira 2 Agulhas.
- [ ] [auto] **Coelho e raposa:** a captura pelo falcão usa a mesma regra da raposa (`CatchByFox`): sem XP, carcaça que
  fica, as tocas da clareira poupadas. A raposa continua caçando o coelho da toca dela.
- [ ] [auto] **Pegadas:** coelho, javali e raposa continuam iguais com os novos ramos (cervo, lobo, marcas do falcão) em
  `PegadaArt` e `FreshTracks`.
- [ ] [auto] **Mapa de testes:** o quadrado maior (196 ladrilhos de altura) não cobre a fogueira, o bosque, a encosta nem
  os territórios garantidos.
- [ ] [auto] **Inspeção F:** as páginas 1 a 0 abrem, ←→ muda e **S** grava cada uma no seu JSON (a página 0 grava nos
  três arquivos).

---

## T08d — Raposa Ruiva e a caça ao coelho (2026-11-30)

Relatório: [t08d-raposa](../relatorios/2026-11-30-t08d-raposa.md) · Grupo sugerido no Painel: `T08d`

**Comportamento**
- [ ] [auto] A raposa só fica ativa ao amanhecer (5 h–8 h 30) e ao entardecer (17 h–20 h 30). Fora disso, dorme. A Prateada fica ativa também à noite.
- [ ] [auto] Ela escuta, se orienta, espreita e persegue um coelho real, e o coelho a ouve e corre para a toca.
- [ ] [auto] Os três desfechos acontecem:
  - freia na toca quando o coelho chega primeiro;
  - captura no contato, uma vez, deixando uma carcaça sem XP para você;
  - foge de você em zigue-zague para um arbusto.
- [ ] [auto] Desiste depois de 3,5 s ou se o coelho abrir 190 px.
- [ ] [auto] Nunca caça os coelhos das tocas garantidas da clareira.
- [ ] [auto] Percebe você a 90 px com Shift e a 150 px andando.

**Mundo e persistência**
- [ ] [auto] Há uma toca garantida entre os dois arbustos dos Campos das Tocas, nas duas sementes. As tocas sorteadas ficam poucas e afastadas.
- [ ] [auto] A Raposa Prateada sai em cerca de 5% dos indivíduos e é a mesma ao sair, meditar e continuar.
- [ ] [auto] A carcaça dá pele (pelo grau do Esfolar), carne, dentes e cauda, uma vez cada, e guarda o que já foi tirado.

**Rastros e ambiente**
- [ ] [auto] Deixa pegadas frescas em linha. O exame Adepto diz se ela segue um coelho; o Mestre diz se pegou ou perdeu.
- [ ] [olho] Os arbustos tremem e soltam folhas na passagem, diferente do vento.
- [ ] [olho] As 12 poses se leem no tamanho do jogo; a ponta da cauda e as orelhas aparecem entre os arbustos.

**Ferramentas**
- [ ] [olho] A Inspeção F → 6 e o encontro ao vivo no Mapa de testes funcionam.

---

## T08e — Bosque do Orvalho, cervos em manada e Cervo de Cristal (2026-11-30)

Relatório: [t08e-cervos](../relatorios/2026-11-30-t08e-cervos.md) · Grupos sugeridos: `T08e-bosque`, `T08e-manada`

**O bosque**
- [ ] [auto] O bosque existe nas duas sementes: 20261126 com centro em (−4, 22) e entrada em (−3, 16); 777 com centro em (17, 14). Tem a árvore antiga na entrada, flores, árvores espaçadas (pelo menos 2,6 ladrilhos) e pastagem sem árvores.
- [ ] [auto] Não cobre nenhum lugar fixo nem a água.
- [ ] [auto] Numa **jornada antiga** (`tests/fixtures/saves/jornada_antes_do_ki.json`), o bosque desvia de tudo o que ela tocou e fica gravado no save seguinte.
- [ ] [auto] Ao entrar, o nome aparece uma vez e a pista fica no mapa.

**A manada calma**
- [ ] [auto] A composição é fixa por semente: 20261126 tem 12 (3 machos, 6 fêmeas, 3 filhotes); 777 tem 12 (2, 6, 4).
- [ ] [auto] Os níveis ficam entre 4 e 6.
- [ ] [auto] Cada cervo tem o seu ritmo: nunca todos levantam a cabeça no mesmo quadro.
- [ ] [auto] O filhote se atrasa e alcança a mãe.
- [ ] [auto] Com Shift, dá para chegar a cerca de 60 px de um cervo pastando. Andando, ele percebe a 190 px.

**Alerta e fuga**
- [ ] [auto] O alerta passa em onda (0,18 s por salto) e a manada corre 0,8 s depois. Um golpe faz todos dispararem na hora.
- [ ] [auto] A fuga vai para uma saída sem água, contornando troncos e pedras, e a manada se reúne do outro lado, **inclusive ao cruzar a borda de um bloco** (a manada não some).

**Os machos defensores**
- [ ] [auto] Ocupam bloqueio, passagem e retaguarda. Só um faz o aviso por vez.
- [ ] [auto] A investida acerta uma vez. A galhada desvia golpes de frente durante o aviso e a investida. A recuperação aceita dano.
- [ ] [auto] Quando o último filhote chega e o grupo está a 280 px de você, os machos recuam. Se você continua perto, a manada foge mais um trecho.

**Cervo de Cristal**
- [ ] [auto] Sai em cerca de 1% das manadas (um sorteio por grupo) e é o mesmo adulto ao continuar.
- [ ] [olho] Ao entardecer, parado, o Ki sobe em fios.
- [ ] [auto] A **descoberta** (feita na T08f) dá uma página no Livro e 15 XP, uma única vez.

**Rastros e materiais**
- [ ] [auto] As pegadas do filhote são menores. As do macho firme são fundas e viram com ele. O Mestre lê a virada; o Adepto lê a composição.
- [ ] [auto] Os materiais saem uma vez por carcaça: couro por grau (o do filhote um grau abaixo), carne, chifre do macho e Chifre de Cristal (Adepto ou Iniciante + K; com menos, saem lascas).

**Ferramentas e visual**
- [ ] [olho] A Inspeção F → 7, a vitrine e o encontro no Mapa de testes funcionam.
- [ ] [olho] Responder às perguntas da prancha: o filhote continua visível sob a copa? Dá para identificar o defensor à distância?

---

## T08f — Lobos, Lobo Alfa, Alfa Carmesim e a Encosta Cinzenta (2026-11-30)

Relatório: [t08f-lobos](../relatorios/2026-11-30-t08f-lobos.md) · Grupos sugeridos: `T08f-encosta`, `T08f-alcateia`, `T08f-cervos`

**O território**
- [ ] [auto] A Encosta Cinzenta existe nas duas sementes: 20261126 com toca em (−18, −24) e entrada em (−15, −20); 777 com toca em (−26, −15).
- [ ] [auto] Tem ossadas, marcas de garra e a trilha de pegadas na entrada.
- [ ] [auto] Fica longe do bosque, dos lugares fixos e da água.
- [ ] [auto] Numa jornada antiga, desvia do que foi tocado e fica gravada no save.

**A alcateia calma**
- [ ] [auto] A composição é fixa: 20261126 tem 8 (o Alfa, 3 negros, 4 cinzentos); 777 tem 7.
- [ ] [auto] Os níveis ficam entre 5 e 8, e os do Alfa entre 8 e 10.
- [ ] [auto] Os lobos descansam, patrulham e farejam, cada um no seu ritmo.
- [ ] [auto] Com Shift, um lobo deitado só percebe você a cerca de 60 px. Andando, a 200 px. À noite, de mais longe.

**O combate**
- [ ] [auto] Depois do alerta, o Alfa uiva e o anel se forma. Só um lobo morde por vez; os outros fintam.
- [ ] [auto] O bote vem depois do `!` e da postura baixa (0,55 s), acerta uma vez e passa reto.
- [ ] [auto] O Aparo (U) de frente segura a mordida.
- [ ] [auto] O Alfa dá o bote a cada 3 botes da alcateia.
- [ ] [auto] Com 40% de perdas, 45% da vida ou o Alfa morto, a alcateia recua e o Alfa sai por último. Uma alcateia vencida não volta.
- [ ] [auto] A alcateia desiste se você se afastar mais de 560 px da toca.

**A caça aos cervos**
- [ ] [auto] Ao entardecer, com a manada a até 1800 px, os lobos cercam os cervos e mordem filhotes e fêmeas, nunca os machos.
- [ ] [auto] Os machos investem contra os lobos.
- [ ] [auto] O cervo morto por lobo não dá XP.
- [ ] [auto] Os lobos comem e voltam para a toca. Ver no Mapa de testes, ao entardecer.

**Alfa Carmesim e materiais**
- [ ] [auto] O Alfa Carmesim sai em cerca de 1% das alcateias e é o mesmo ao continuar.
- [ ] [auto] Os materiais saem uma vez por carcaça: Couro Resistente por grau, carne, presas (2 pares do Alfa), Couro Rúnico (Adepto ou Iniciante + K) e Presa Sangrenta.

**Rastros**
- [ ] [auto] As pegadas do Alfa são maiores.
- [ ] [auto] O exame Adepto lê o tamanho da alcateia.
- [ ] [auto] O exame Mestre lê o anel e o recuo.

**Ferramentas e visual**
- [ ] [olho] A Inspeção F → 8, a vitrine e a alcateia com o Alfa Carmesim no Mapa de testes funcionam.
- [ ] [olho] Responder às perguntas da prancha: dá para ver qual lobo vai dar o bote? O Alfa se distingue à distância?
- [x] ~~Decisão a confirmar: lobos mais agressivos à noite~~ — confirmada por você (B).

### Mudanças compartilhadas da T08f (afetam bichos antigos: incluir no teste)
- [ ] [auto] **`!` vermelho** sobre o javali, o cervo macho e o lobo durante o aviso; some com `threat_mark: false`.
- [ ] [auto] **Empurrão** de 5 px no animal atingido por um corte. Não empurra javali nem macho investindo, nem a tartaruga.
- [ ] [auto] **Ossos** saem com a carne de javali, cervo e lobo a partir do Preparo de Caça Iniciante. 1 Ossos vira 2 Agulhas de Osso.
- [ ] [auto] **Javali sem regressão:** quebra de guarda pelo Ki concentrado e pelo golpe reforçado, a Lâmina através do couro, a barra junto ao animal e "não dá para meditar investindo". Esses códigos passaram a ser compartilhados com o cervo e o lobo (`IGuarded`).
- [ ] [auto] **Save:** uma jornada salva antes da T08e/T08f carrega, ganha o bosque e o território e grava `grove` e `wolf_den`.

---

## T08g — Falcão-de-Vento e Falcão Asas-de-Nuvem (2026-11-30)

Relatório: [t08g-falcao](../relatorios/2026-11-30-t08g-falcao.md) · Grupo sugerido: `T08g`

**Territórios**
- [ ] [auto] 20261126 tem o território garantido no ladrilho (−9, −5), sobre os Campos das Tocas, e 8 sorteados num raio de 60 ladrilhos; 777 tem o garantido em (−9, −7).
- [ ] [auto] Os ladrilhos dos territórios mantêm o que tinham: o falcão é somado, nada some.
- [ ] [auto] Nenhum território fica no Bosque do Orvalho ou na Encosta Cinzenta.

**Voo e rasante**
- [ ] [auto] De dia ele circula a 72 px; à noite some e não pode ser atingido.
- [ ] [olho] A sombra acompanha a ave e muda de forma no mergulho.
- [ ] [auto] O guincho com o `!` dura 0,7 s antes do rasante e o ponto trava no fim; sair do ponto evita o dano.
- [ ] [auto] O rasante leva um coelho visível (sem XP para você; poupa as tocas da clareira), fere um filhote e acerta você uma vez em campo aberto.
- [ ] [auto] Sob uma árvore (a menos de 44 px), você não é alvo.

**A janela**
- [ ] [auto] No ar ele não pode ser focado nem atingido (nem pelo K).
- [ ] [auto] No chão, por 1,2 s (+3 s se comeu), e no começo da subida, o corte e o K acertam e o golpe o empurra.

**Asas-de-Nuvem e materiais**
- [ ] [auto] O Asas-de-Nuvem sai em cerca de 1% dos territórios e é o mesmo ao continuar.
- [ ] [olho] O rastro de vento aparece no voo e no rasante.
- [ ] [auto] Os materiais saem uma vez por carcaça: Penas de Voo (2 + 1 por grau do Esfolar), Garras, Carne de Ave e Pluma Leve (raro, à mão).

**Rastros**
- [ ] [auto] As marcas do rasante (garras e pena) ficam 120 s; o tufo de pelo aparece quando ele levou a presa.
- [ ] [auto] O Mestre diz se ele levou a presa ou errou.

**Ferramentas e visual**
- [ ] [olho] A Inspeção F → 9, a vitrine e o Asas-de-Nuvem ao vivo no Mapa de testes funcionam.
- [ ] [olho] Responder às perguntas da prancha: a sombra deixa claro onde o falcão está e a que altura? O rasante e a abertura se leem bem?
- [ ] [auto] **Regressão:** a raposa continua caçando os coelhos da toca dela. O falcão usa a mesma captura (`CatchByFox`) e poupa as mesmas tocas.

---

## T08i — Coelho Lunar, Javali Casca-de-Ferro e Rastreamento grau 3 (2026-11-30)

Relatório: [t08i-raros](../relatorios/2026-11-30-t08i-raros.md) · Grupo sugerido: `T08i`

**Rastreamento grau 3**
- [ ] [auto] Com Mestre, um raro vivo a até 640 px gera um pulso a cada 7 s, apontando para ele com até 20° de erro.
- [ ] [auto] A frase aparece uma vez por raro.
- [ ] [auto] Abaixo de Mestre, nada acontece.
- [ ] [auto] `enabled: false` e a lista `rares` funcionam.

**Coelho Lunar**
- [ ] [auto] Sai em cerca de 2% das tocas, nunca nas garantidas da clareira, e é o mesmo ao continuar.
- [ ] [auto] Ouve de 1,5× mais longe, congela menos e corre 1,3× (1,5× ao entardecer e à noite).
- [ ] [olho] O brilho é fraco de dia e forte ao entardecer e à noite.
- [ ] [auto] A primeira vez perto dele dá uma página no Livro e 12 XP, uma vez.
- [ ] [auto] Dá Pelo Lunar com Esfolar Iniciante ou mais; com Bruto, Pele Rasgada.

**Javali Casca-de-Ferro**
- [ ] [auto] Sai em cerca de 2% dos javalis, nunca no garantido da clareira, e é o mesmo ao continuar.
- [ ] [auto] Golpes de frente (110°) resvalam em qualquer estado, inclusive na recuperação.
- [ ] [auto] Pelos flancos e por trás, entram. O Disparo de Ki é julgado pelo lado do jogador. A Lâmina atravessa com a fração.
- [ ] [auto] Tem vida ×1,6, investida ×1,1 e +1 de dano.
- [ ] [auto] Dá Couro Casca-de-Ferro (Adepto, ou Iniciante + K; com menos, Couro Grosso) e Presa Pesada.
- [ ] [olho] As placas, as cerdas e a presa longa aparecem; o tamanho é 15% maior.

**Ferramentas e regressão**
- [ ] [olho] A Inspeção F → 0 mostra os quatro animais vivos e grava nos três arquivos.
- [ ] [olho] A seção RAROS do Mapa de testes funciona.
- [ ] [auto] **Regressão:** o javali e o coelho comuns não mudam (cores, frente, velocidade). O `ReceiveHit` do javali comum continua sem direção.

---

## Conferência só no seu monitor (o que só você consegue ver no seu PC)

Esta é a lista completa, a mesma de [README.md → Conferência manual](README.md#conferência-manual-o-que-só-você-consegue-ver-no-seu-pc),
reunida aqui para ficar tudo num lugar. As perguntas de cada prancha estão nas seções acima.

**Das entregas da T08**
- [ ] **T08i:** o pulso de Ki é discreto e claro? O brilho do Coelho Lunar e as placas do Casca-de-Ferro se leem à
  distância? ([prancha](../relatorios/2026-11-30-t08i-prancha-raros.html))
- [ ] **T08g:** a sombra deixa claro onde o falcão está e a que altura? O rasante e a abertura se leem bem?
  ([prancha](../relatorios/2026-11-30-t08g-prancha-falcao.html))
- [ ] **T08f:** dá para ver qual lobo vai dar o bote (o `!` e a postura)? O Alfa se distingue à distância? O empurrão de
  5 px está bom? ([prancha](../relatorios/2026-11-30-t08f-prancha-lobos.html))
- [ ] **T08e:** o filhote se vê sob a copa? Dá para reconhecer o macho que vai avançar à distância?
  ([prancha](../relatorios/2026-11-30-t08e-prancha-cervos.html))
- [ ] **T08d:** a cauda e as orelhas da raposa aparecem entre os arbustos? O tremor dos arbustos se distingue do vento?
  ([prancha](../relatorios/2026-11-30-t08d-prancha-raposa.html))
- [ ] **T08c:** o brilho nas lâminas do gafanhoto e a sombra do salto se leem sem a assistência? O tempo do Aparo (0,18 s)
  está justo ou apertado demais?

**De entregas anteriores**
- [ ] **F5 e F11 fora do editor:** desmarque "Integrar Jogo na Próxima Execução" (relatório
  [recuperacao-prototipo](../relatorios/2026-11-26-recuperacao-prototipo.md) §11) e confira a tela cheia.
- [ ] **Aparência do arco da guarda** do discípulo na ponte.
- [ ] **Modo de assistência:** áreas e números de dano novos (tamanho e leitura).
- [ ] **Dificuldade real do Sênior** numa luta sem reposição artificial de vida.
- [ ] **Brilho azul do Reforço e rastro maior do corte:** estão do jeito que você queria?
- [ ] **Andar sobre a água e nadar:** o custo de 10 Ki/s está bom?
- [ ] **T07:** a faixa da investida (cor e tracejado), a barra junto ao javali, o efeito de onde o Ki se desfaz e o cone do
  exame da pegada estão legíveis?
- [ ] **Diagonal** (0,8 da velocidade em cada eixo): está natural?
- [ ] **T18:** o chapéu de bambu, a túnica de viajante e o sabre no jogo; o custo de Vigor com a túnica (+10%) está bom?
- [ ] **Salgueiro e rocha de ferro** criados pelo `/create`: aparência aprovada?
