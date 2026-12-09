# T15 — Primeiro vilarejo

**Estado:** implementada e ampliada em `main` até 2026-12-08 ([relatório inicial](../relatorios/2026-12-05-t15-cais-da-lanterna.md), [Cais jogável](../relatorios/2026-12-08-cais-jogavel.md), [revisão](../relatorios/2026-12-08-revisao-projeto-e-cais.md), [GDD](../../design/gdd/vilarejo.md)); testes manuais pendentes · **Frente:** F · **Depende de:** T06 · **Origem:** pedido 14 item 6.F (`user-docs/relatorios/prompts/14-organizacao-criacao-conteudo.md`), pedido 13 item 11 (Moedas, `prompts/13-mira-tecnicas-bolsa-moedas.md`), `user-docs/futuro-do game/gpt.md` (Faisão Cauda-de-Fogo "para vender na primeira vila"); visão geral em `user-docs/tasks/T14-npcs-biomas-assentamentos.md`

## Objetivo do jogador

Depois de caçar e coletar, seguir o riacho (ou o caminho decidido) e chegar a um vilarejo pequeno. Entrar, conversar com duas ou três pessoas, vender peles, carne ou ervas a um comerciante, ver as Moedas subirem e comprar alguma coisa útil com elas. Voltar outro dia e encontrar o vilarejo igual, com o que comprou e vendeu lembrado.

## O que está implementado em `main`

- **Geração e proteção:** Cais da Lanterna integrado à Planície, com layouts, portões e acessos para os recintos e margem.
- **Serviços e personagens:** Lumi e Mei nas barracas, Brasa na oficina, Tomé no píer, Nilo no curral e moradores com horários/rotas.
- **Interiores:** residências, Casa de Chá e oficina, com retorno para o ponto da porta.
- **Vida do Cais:** rotinas de dia/noite, animais no curral e missão curta “Marcas no curral”.
- **Arte e edição:** elementos visuais próprios, editor de posicionamento F7 e dados salvos em `assets/data/plains/cais-posicoes.json`.

## Pendências atuais

- A implementação consta em relatórios e tem build reportado sem erros; isso não substitui o percurso manual completo.
- Ver a lista verificável em [`testes-pendentes.md`](testes-pendentes.md). Ainda faltam confirmar passagens/cercas, entradas e saídas, save/resume da missão e rotinas, duas sementes e uma jornada antiga.
- Os itens em “Critérios de aceite” e “Roteiro de teste” abaixo servem como base para a rodada autorizada pelo criador; não foram executados nesta auditoria.
## Critérios de aceite (jogáveis e testáveis)

1. Nas sementes 20261126 e 777, o vilarejo existe na faixa decidida, não tem objetos gerados nem animais dentro e aparece no mapa depois de visto.
2. **Entrar:** andar até a entrada e passar por ela não troca de cena (ou troca, se decidido) e o jogador fica dentro dos limites do vilarejo.
3. **Conversar:** E perto do comerciante abre a fala com nome e opções; avançar e sair funcionam por teclado e mouse; abrir/fechar a fala não executa corte, passo, Ki ou consumo.
4. **Vender material:** com 1 Pele Fina e 0 Moedas, vender deixa 0 Pele Fina e Moedas = preço em dados; a bolsa e o saldo atualizam na hora.
5. **Comprar:** com Moedas suficientes, comprar uma erva diminui as Moedas pelo preço e põe a erva na bolsa; com Moedas insuficientes, aparece "falta N Moedas" e nada muda.
6. **Ciclo completo de jornada:** acordar, recolher a bolsinha de +25, caçar um coelho, vender a pele, comprar algo — tudo pelo fluxo normal.
7. Meditar, fechar e continuar preserva Moedas, itens comprados, estoque e o vilarejo descoberto.
8. Jornada antiga (fixture `tests/fixtures/saves/jornada_antes_do_ki.json`) carrega, encontra o vilarejo intacto e consegue vender e comprar.
9. Com a loja fechada à noite (se decidido), a fala diz isso e a loja não abre; de dia abre.

## Roteiro de teste

1. Unidade: preço por item e qualidade; venda e compra via `Wallet` (saldo exato, recusa sem efeito colateral); estoque; serialização do vilarejo.
2. Integração `VilarejoCheck` (fases `lugar`, `entrar`, `conversar`, `vender`, `comprar`, `noite`, `save`, `oldsave`) nas duas sementes.
3. Evidências do viewport: vilarejo visto de fora, mapa com o vilarejo, fala do comerciante, tela de venda antes/depois, compra recusada e aceita.
4. Jogar pelo Painel → Jogar: da clareira ao vilarejo, vender e comprar.

## Prompt original (referência histórica; T15 já implementada)

```text
Tarefa T15 do SpiritOfMurin — Primeiro vilarejo.

Antes de tudo, leia GUIA.md, user-docs/tasks/README.md, user-docs/tasks/T14-npcs-biomas-assentamentos.md e user-docs/tasks/T15-primeiro-vilarejo.md. Leia user-docs/relatorios/2026-11-26-moedas.md, src/Items/Wallet.cs, design/gdd/plains-first-stretch.md §3.1 (AddStamp) e design/art/art-bible.md (visual procedural; sprites foram rejeitados em §8.12). Confirme no README de tasks que a T06 está pronta.

Quero um primeiro vilarejo pequeno onde eu consiga entrar, conversar com 2 ou 3 pessoas, vender material (peles, carne, ervas) e comprar algo usando as Moedas da jornada. O vilarejo é feito à mão e encaixado pela semente, aparece no mapa depois de visto, fica protegido de geração e de animais, e lembra tudo no save. Toda compra e venda passa por Wallet.Receive / Wallet.Spend, com recusa sem efeito colateral.

Antes de implementar, pergunte-me as "Decisões abertas" da T15 (e as da T14 que ainda estiverem abertas: lugar e moeda), uma por vez, com opções e recomendação. Mostre o vilarejo, os NPCs e a tela da loja numa prancha HTML em user-docs/relatorios/ antes de pedir aprovação.

Regras:
- Organize vilarejo, construções, NPCs, falas, loja e preços conforme docs/elementos/PADRAO.md (pode usar /create).
- Preços, margem, estoque, falas e horário da loja em assets/data/.
- Testes com saves isolados (user://teste_*.json), sementes 20261126 e 777, a jornada antiga tests/fixtures/saves/jornada_antes_do_ki.json, janela no monitor 2; inclua no PainelDeTestes (tools/painel-testes/Suites.cs) e em tools/godot/testes-janela.ps1.
- Evidências só do viewport do jogo, em production/qa/evidence/<data>_primeiro-vilarejo/. Nunca capture a área de trabalho.
- Termine todas as partes primeiro e rode a bateria completa com janela uma única vez no fim.
- Feche seguindo o CLAUDE.md: dotnet build, testes, relatório em user-docs/relatorios/ + índice (com um roteiro curto pelo Painel → Jogar dizendo onde fica o vilarejo), commits atômicos, push para origin. Atualize a T15 em user-docs/tasks/README.md com links.
```
