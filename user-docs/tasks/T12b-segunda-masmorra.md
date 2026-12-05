# T12b — Segunda masmorra

**Estado:** implementada e compilada (2026-12-05, etapa 2; [relatório](../relatorios/2026-12-05-t12b-segunda-masmorra.md)); testes aguardam o criador · **Frente:** D · **Continua:** [T12](T12-primeira-dungeon.md) (a Masmorra do Eco) · **Depende de:** T12, T11, T10 · **Combina com:** T13 (o Disparo de Ki volta pleno na ruptura do primeiro reino) · **Origem:** pedido do criador de 2026-12-02; regra registrada no fim da T12: cada masmorra nova precisa de uma entrada visual diferente, com um enigma; `design/gdd/masmorras.md` §3.1 ("As próximas masmorras vão ter outras formas de entrar") · **Tamanho estimado:** 3 sessões (entrada e enigma; planta e armadilha nova; guardião e tesouro)

> **Sem spoiler:** esta ficha descreve formas de entrar e escolhas de design, nunca a solução. A solução do enigma, quando
> existir, vai só num arquivo `*-SOLUCAO.md` separado, como na T12.

## Objetivo do jogador

Achar, em outro lugar do mundo, uma segunda entrada antiga que **não se parece** com a laje da Gruta do Eco. Perceber
pelo próprio desenho dela que é preciso fazer algo diferente, experimentar, errar com resposta clara e, ao acertar, ver a
entrada se abrir para sempre. Lá dentro, reconhecer as regras aprendidas na primeira masmorra (aviso → ativo → pausa,
atalho que abre por dentro) e encontrar pelo menos uma coisa nova: uma armadilha, um guardião, um prêmio.

## O que o jogo já faz (conferido no código e nos documentos em 2026-12-02)

- **A Masmorra do Eco (T12):** planta gerada pela semente e pelo id do lugar, 6 ou 7 salas, armadilhas de placa, lâmina e
  dardo com aviso, desvio opcional, Estátua da Mestra como sentinela, baú com Moedas, materiais e um fragmento, atalho que
  abre por dentro. Código em `src/Dungeons/` e `src/Plains/PlainsGame.Dungeon.cs`; desenhos em `src/Elements/Masmorra/`;
  números em `assets/data/masmorra/masmorra.json` (`rooms`, `traps`, `sentinel`, `treasure`, `detour_cache`, `seal`,
  `light`, `room_words`). Regras em `design/gdd/masmorras.md`.
- **Lugares e entradas:** `assets/data/lugares/lugares.json` (lido por `src/World/Underground.cs`), com `kind`, `anchor`
  (`""`, `encosta`, `primeira`, `dentro`), `leads_to` e a direção de saída. A Masmorra do Eco usa `anchor: "dentro"`
  (entra-se pela laje da gruta).
- **Memória por lugar:** `PlaceState` em `SaveData.places` (`Opened`, `Seen`, `Disarmed`, `Dead`, `Collected`,
  `Worked`), como na tabela do GDD §3.7.
- **Selos fechados à espera:** nas cavernas geradas, a passagem funda leva a `masmorra@…`, que ainda não existe em
  `lugares.json`; o desmoronamento e a grade continuam fechados com a pista da T11 (`masmorras.md` §3.1 e §5).
- **Ferramentas do jogador que uma entrada pode pedir:** corte da lâmina, Ki na laje (`[ki]`), **Disparo de Ki**
  (`combat_techniques.json → ki_wave`: versão enfraquecida desde o nível 3, alcance 105; versão plena com alcance 210, que
  volta na ruptura do primeiro reino pela decisão da T13), Salto Leve (T12), pá (T10), tocha (T11), hora do dia e clima
  (T04/T09).
- **Livro e caderno:** pistas vão ao caderno com E; técnicas e fragmentos vão ao Livro com estados (Pista, Decifrado).

## O que falta

1. **Uma entrada visual nova**, que se distingue da laje do Eco à primeira vista, com um enigma gravado ou desenhado nela e
   uma resposta na pedra a cada tentativa (o que faltou, sem dizer a solução).
2. **Onde ela fica** (decisão abaixo) e o cadastro em `lugares.json`, com id estável.
3. **Planta própria:** reaproveita o gerador da T12 com outro conjunto de salas e outro piso, para não parecer a mesma
   masmorra.
4. **Pelo menos uma armadilha nova** com aviso, ativo e pausa legíveis sem som e com a área desenhada pelo Modo de
   Assistência, como as da T12.
5. **Um guardião diferente** da Estátua da Mestra, com aviso, ativo e abertura próprios.
6. **Tesouro e fragmento:** prêmio uma vez só; um fragmento que não repita o Salto Leve.
7. **Atalho e memória:** como na T12 (abre por dentro, fica aberto, salas vistas no mapa).
8. **Jornada antiga:** carrega com a segunda masmorra intocada e a entrada fechada.

## Dependências

- **T12:** gerador da planta, armadilhas, sentinela, baú, atalho, memória.
- **T11 / T10:** cavernas geradas, selos, `PlaceState`, `Underground`.
- **T13:** se a entrada usar o Disparo de Ki pleno, ela só abre depois da ruptura do primeiro reino.
- **T04 / T09:** se a entrada depender da hora ou do clima.

## Decisões do criador (2026-12-05)

1. **Entrada:** masmorra maior (11 salas, três alas); as três formas viram três portões em sequência: laje direcional →
   relógio de sombra (poço de luz) → sulco de Ki (Disparo pleno; antes da ruptura a luz para no meio).
2. **Local:** atrás da grade de uma caverna gerada (a média ou grande mais perto da clareira).
3. **Guardião:** dois vigias que se revezam.
4. **Armadilha:** as três (vapor, piso que desaba, correnteza), reutilizáveis.
5. **Fragmento:** uso novo do Ki (Sentido da Pedra) + pista do segundo reino ("As Catorze Estrelas").

Prancha: `user-docs/relatorios/2026-12-05-t12b-prancha-segunda-masmorra.html`; relatório da etapa:
`user-docs/relatorios/2026-12-05-t12b-decisoes-e-prancha.md`.

## Decisões abertas (do criador, texto original de 2026-12-02)

1. **A forma de entrar** (cada uma é uma entrada visual diferente; o enigma exato e a solução ficam para o
   `*-SOLUCAO.md`):
   - A) **a laje que só abre pelo lado certo:** uma laje de pé, com faces diferentes; só responde quando o jogador age do
     lado que o enigma indica. Mais fácil de ler; parecida com a laje do Eco no material, diferente na pergunta;
   - B) **o sulco aberto com o Disparo de Ki:** uma parede com um sulco longo e reto que só se abre quando o Ki percorre
     o sulco inteiro de uma vez, de longe. Usa uma técnica que o jogador já tem e combina com a T13: se pedir o alcance
     pleno, vira uma recompensa da ruptura;
   - C) **proposta nova, a porta do relógio de sombra:** um pilar e um círculo de marcas no chão diante de uma porta
     lisa; a porta responde só quando a sombra do pilar e a ação do jogador concordam com o que o enigma diz. Usa o dia e
     a noite que já existem e não pede nenhuma técnica nova.
   Recomendação: **B**. É a mais diferente da laje do Eco, ensina um uso novo para uma técnica conhecida, e a ponte com a
   ruptura da T13 dá peso à volta do Disparo pleno. A **C** é a melhor se você quiser uma masmorra que qualquer jogador do
   nível 3 abra.
2. **Onde fica:** A) atrás do selo de uma caverna gerada (o desmoronamento ou a grade que hoje só dão a pista);
   B) numa ruína na superfície, num bioma já existente (Encosta Cinzenta ou Bosque do Orvalho); C) mais fundo, depois da
   Masmorra do Eco. Recomendação: **A** com a entrada do tipo B; **B** com a entrada do tipo C (o sol precisa bater).
3. **O guardião:** A) um guardião de bronze com escudo (precisa contornar, como a tartaruga); B) uma criatura grande de
   caverna (a aranha mãe); C) dois guardiões menores que se revezam. Recomendação: **A**: ensina outra leitura de combate
   sem precisar da T14 (humanos).
4. **A armadilha nova:** A) piso que desaba (cai uma sala abaixo, sem dano, e precisa voltar); B) jatos de vapor com
   ritmo; C) correnteza num canal (usa a água da T09). Recomendação: **B**: mesma linguagem de aviso das outras, nova na
   forma.
5. **O fragmento:** A) uma técnica de espada (eco do Dao da Espada); B) um uso novo do Ki (por exemplo, sentir o veio
   através da pedra); C) uma pista ligada ao segundo reino (Refinamento de Ki). Recomendação: **A**, porque o jogo ainda
   não deu técnica de espada por exploração depois do prólogo.

## Dados editáveis (proposta)

- `assets/data/lugares/lugares.json`: um lugar novo (id estável, por exemplo `masmorra_<nome>`), com `kind: "dungeon"`, o
  `anchor` decidido e `leads_to` no lugar de origem.
- `assets/data/masmorra/<id>.json` (novo, mesmo esquema de `masmorra.json`) ou um bloco por masmorra dentro de
  `masmorra.json`: `rooms`, `traps` (a armadilha nova com `warn`, `active`, `pause`, `mode`, `disarmable`), `sentinel` (o
  guardião novo), `treasure`, `entrance` (o tipo de entrada, o custo de cada tentativa, os textos do enigma).
- `assets/data/combat_techniques.json`: os números da técnica do fragmento.
- Desenhos novos em `src/Elements/Masmorra/` (entrada, piso, armadilha, guardião), um `<Nome>Art` por elemento.

## Critérios de conclusão (jogáveis)

1. A entrada nova se distingue da laje do Eco numa captura de tela, sem legenda.
2. Ler a entrada põe o enigma no caderno; cada tentativa errada responde na pedra mostrando o que faltou; a certa abre
   para sempre (salvar e continuar mantém aberta).
3. A planta tem salas e piso diferentes da Masmorra do Eco nas duas sementes de referência.
4. A armadilha nova avisa antes do dano e o Modo de Assistência desenha a mesma área e os mesmos tempos.
5. O guardião tem aviso, ativo e abertura; caído, continua caído.
6. O tesouro sai uma vez; o fragmento entra no Livro como Pista e vira técnica na primeira execução.
7. O atalho abre por dentro e fica aberto; desmaiar acorda na esteira com a memória da masmorra.
8. Jornada antiga carrega com a entrada fechada e nada dentro mexido.
9. Nenhum texto do relatório comum, da ficha ou do jogo entrega a solução.

## Exemplos jogáveis

- **A parede do sulco:** numa caverna gerada, atrás da grade, encontro uma parede com um sulco reto e longo. Encosto e
  dou Ki com K: a luz anda um palmo e apaga. O caderno ganha o enigma. Volto depois e experimento outra coisa.
- **A sala do vapor:** na terceira sala, as frestas do chão chiam e soltam um fio de vapor antes do jato. Espero um ciclo
  dos degraus, atravesso na pausa e chego ao outro lado sem dano.
- **O guardião de bronze:** de frente, o escudo segura o corte com faíscas. Depois do golpe de cima dele, o escudo fica
  baixo por um instante e o flanco abre.

## Prompt pronto para executar

```text
Tarefa T12b do SpiritOfMurin — Segunda masmorra.

Quero uma segunda masmorra com uma entrada que não se parece com a laje da Gruta do Eco: um desenho novo, com um enigma,
que responde a cada tentativa e abre para sempre quando acerto. Lá dentro quero reconhecer as regras da primeira
masmorra e achar pelo menos uma armadilha nova, um guardião novo e um prêmio novo.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T12-primeira-dungeon.md, user-docs/tasks/T12b-segunda-masmorra.md, design/gdd/masmorras.md e
design/gdd/cavernas.md. Não leia arquivos *-SOLUCAO.md nem seções de spoiler. Use uma worktree separada e preserve as
minhas edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a compilação final
(dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- A entrada nova, com um enigma na própria entrada e resposta na pedra a cada tentativa; aberta, fica gravada.
- O lugar novo em assets/data/lugares/lugares.json, com id estável.
- Uma planta com salas e piso próprios, reaproveitando o gerador da T12.
- Uma armadilha nova com aviso, ativo e pausa, e a área no Modo de Assistência.
- Um guardião diferente da Estátua da Mestra, com aviso, ativo e abertura.
- Tesouro uma vez só e um fragmento que não repita o Salto Leve; atalho que abre por dentro; memória completa.
- Prancha HTML com a entrada, a armadilha e o guardião antes do código.
- Números e textos em dados (assets/data/masmorra/). A solução do enigma vai só num *-SOLUCAO.md separado, nunca no
  relatório comum, no GDD comum nem nos textos do jogo.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) A forma de entrar: A) a laje que só abre pelo lado certo; B) o sulco aberto com o Disparo de Ki (diga se pede a versão
   plena, que volta na ruptura da T13); C) a porta do relógio de sombra.
2) Onde fica: A) atrás do selo de uma caverna gerada; B) numa ruína na superfície; C) depois da Masmorra do Eco.
3) O guardião: A) bronze com escudo; B) criatura grande de caverna; C) dois que se revezam.
4) A armadilha nova: A) piso que desaba; B) jatos de vapor; C) correnteza num canal.
5) O fragmento: A) técnica de espada; B) um uso novo do Ki; C) pista do segundo reino.

4. Fechamento
Atualize design/gdd/masmorras.md (sem solução), o índice dos elementos e as pendências. Relatório sem spoiler em
user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo → campo"; a solução num *-SOLUCAO.md à parte.
Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes aguardam
solicitação do criador." (só se a compilação passou).
```
