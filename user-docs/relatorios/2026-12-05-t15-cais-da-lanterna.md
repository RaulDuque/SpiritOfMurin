# T15 — Cais da Lanterna, o primeiro vilarejo

*2026-12-05. Branch `t15/primeiro-vilarejo`, integrada à `main`. Decisões 1 a 26 em
[`promptgpt/T15-decisoes-pendentes.md`](../../promptgpt/T15-decisoes-pendentes.md), prancha aprovada no commit d9d8715
([prancha](2026-12-05-t15-prancha-cais-da-lanterna.html)), design em [`design/gdd/vilarejo.md`](../../design/gdd/vilarejo.md).*

**Implementado e compilado. Testes aguardam solicitação do criador.** Não abri o jogo, não rodei testes, simulações nem o
Painel. A compilação final (`dotnet build`) terminou com 0 erros.

## O que entrou

- **O lugar.** A vila se encaixa num vau do riacho, na margem oeste. O poste da lanterna vermelha fica 5 ladrilhos ao sul
  do vau, junto à água, e é o primeiro sinal. O portão norte fica 4 ladrilhos depois, e o cais com o barco fica 5 ladrilhos
  dentro da cerca. A cerca encosta na margem sem invadi-la, então sobra a faixa de areia para andar a pé até o portão e até
  o cais.
- **A busca é finita.** (1) Faixa de 15 a 18 blocos ao sul. (2) Rio abaixo até 40 blocos. (3) De 40 a 60 blocos nas duas
  margens, só em blocos nunca explorados. (4) Reserva além do lugar protegido mais ao sul do save. (5) Se nem a reserva
  tiver lugar limpo, usa o primeiro vau dela. Em cada tentativa, a vila inteira precisa caber longe de lagos (e da folga
  deles), cavernas (incluindo a entrada gravada do Sulco), travessias, Bosque, Encosta, lugares fixos e do que uma jornada
  antiga explorou ou mexeu. A entrada mais próxima (portão ou cais) fica a 7.560 px ou mais do despertar. A posição vai
  para o save e é reutilizada.
- **A vila**, desenhada como na prancha: cerca de bambu com portão, quatro casas baixas, poço, barraca de Tia Lumi com
  toldo listrado e balança, oficina de Mestre Brasa com forja e bigorna, cais com barco, Tomé sentado na ponta com a vara
  sobre a água. Na margem leste (só se a busca chegar lá), a vila sai espelhada.
- **Horários** pelo relógio da jornada. Lanternas das 18h30 às 6h. Tia Lumi das 6h às 19h; às 19h o toldo baixa e a
  janela da casa dela acende. Mestre Brasa das 6h às 21h; das 19h às 21h a forja é a luz mais forte, e ele e a bigorna
  ficam em silhueta. Depois das 21h só resta a brasa. **Ao chegar ou continuar às 20h:** lanterna acesa, toldo baixado,
  oficina atendendo.
- **Primeira entrada:** faixa "Cais da Lanterna", anotação no caderno e a casinha com a lanterna no mapa e no minimapa.
- **Segurança.** Dentro da cerca, corte, Reforço e Disparo são recusados antes de gastar Ki, Vigor ou durabilidade e antes
  da recarga, com "Aqui não". Andar, esquivar, falar, abrir a bolsa e consumir continuam livres. O Disparo para na cerca,
  também quando vem de fora pela abertura. A cerca e as aberturas barram os animais. Nada é gerado dentro da vila.
- **Conversas** no rodapé da tela, com o nome, a linha e as opções (W/S ou mouse; E, Enter ou clique; Esc fecha). As falas
  são as da decisão 23. A pista de Tomé vai para o caderno uma vez.
- **Barraca de Tia Lumi** (na bolsa, como a lista da fogueira). Ela paga pela tabela aprovada, incluindo **Pele de Cobra
  5**. Vende os sete itens com o estoque diário, reposto a cada amanhecer. A Bolsa Simples volta no 3º amanhecer. Cada
  linha mostra o valor e o saldo antes e depois. Sem dinheiro, aparece **"Falta 1 Moeda"** ou **"Faltam 8 Moedas"** e nada
  muda.
- **Oficina de Mestre Brasa.** O conserto vale para a unidade escolhida, pela regra da T18b com o material rendendo +50%.
  A mão de obra é de 3 Moedas (peça comum) ou 6 (jade, obsidiana, couro Casca-de-Ferro). O exemplo: **Machado de Jade
  38/150 → 113/135, com 1 Jade e 6 Moedas.** O aviso de perda da peça é calculado pelo máximo restante daquela unidade: o
  primeiro toque avisa, o segundo conserta mesmo assim. Peça inteira é recusada sem cobrar. Encomendas das três peças raras
  pela receita e mão de obra aprovadas: cobra uma vez, fica pronta no amanhecer seguinte, uma por modelo, e na retirada
  nasce uma unidade com a raridade sorteada uma vez.
- **Galeria:** a placa "Placa: Cais da Lanterna", ao lado da porta do Sulco, leva ao portão norte da vila da semente da
  Galeria. O Laboratório continua vazio.

## Dois caminhos curtos para experimentar

1. **Caminhada pela campanha.** Painel → "▶ Jogar" → Novo jogo (ou Continuar). Da clareira, ande uns 7 ladrilhos para o
   leste até o riacho e siga a margem oeste para o sul, sempre com a água à esquerda. Depois de um pouco mais de um minuto
   andando, um vau aparece e, logo depois dele, o poste com a lanterna vermelha. O portão norte fica 4 ladrilhos à frente, e
   o cais com o barco aparece alguns passos depois. Se essa faixa estiver ocupada (um lago, uma caverna, o que a jornada já
   andou), a vila fica mais ao sul pelo mesmo riacho.
2. **Atalho pela Galeria.** Painel → "▶ Jogar" → "Galeria de elementos". No alto da praça, ao lado das portas da Gruta do
   Eco e do Sulco, fica a placa "Placa: Cais da Lanterna". E nela leva ao portão norte, de fora, olhando para a vila.

## Quero mudar isto → arquivo → campo

Tudo em `assets/data/plains/plains_vilarejo.json`:

| Quero mudar | Campo |
|---|---|
| Faixa preferida (15–18 blocos), distância mínima (7.560 px) | `placement.band_chunks`, `placement.min_entrance_px` |
| Até onde a busca vai e a reserva | `placement.downriver_chunks`, `placement.wide_chunks`, `placement.fallback_*` |
| Vau → poste (5) → portão (4) | `placement.lantern_after_ford`, `placement.gate_after_lantern` |
| Quanto o riacho pode serpentear ao lado da cerca | `placement.creek_wobble_max` |
| Tamanho da cerca, portão, linha do cais | `layout.fence`, `layout.gate`, `layout.dock_row`, `layout.dock_into_water` |
| Onde ficam casas, poço, barraca, oficina, pessoas e lanternas | `layout.*` |
| Horários da lanterna, de Lumi e de Brasa | `hours.*` |
| Força e cor das luzes | `lights.*` |
| Preço, estoque e volta dos itens de Lumi | `shop.sells[]` |
| Quanto Lumi paga por item | `shop.buys` |
| Rendimento (+50%) e mão de obra (3 / 6) do conserto | `smith.repair_bonus`, `smith.repair_fee_common`, `smith.repair_fee_rare`, `smith.rare_materials` |
| Receitas, mão de obra e pistas das encomendas | `smith.orders[]` |
| Nomes e falas | `people.*` |
| "Aqui não", texto do caderno, placa da Galeria | `texts.*` |

Para mudar o desenho: `src/Elements/Vilarejo/VilarejoArt.cs` (peças) e `VilarejoPessoasArt.cs` (pessoas).

## Arquivos

- Dados: `assets/data/plains/plains_vilarejo.json`; textos "onde" das três peças raras em `assets/data/equipamento/`.
- Regras e leitura dos dados: `src/Plains/VillageSettings.cs` (`VillageSettings`, `VillageRules`).
- Onde nasce: `src/Plains/PlainsGenerator.Village.cs`.
- Jogo: `src/Plains/PlainsGame.Village.cs`; nós em `src/Plains/Village.cs`; conversa em `src/Plains/PlainsHud.cs`
  (`ShowTalk`); recusa das ações ofensivas em `src/Player/Player.cs` (`OffenseBlocked`); conserto com bônus em
  `src/Items/Durability.cs` (`PreviewWithBonus`); save em `src/Save/SaveGame.cs` (`VillageAt`, `VillageFound`,
  `VillageDawns`, `VillageStock`, `VillageBackOn`, `VillageOrders`, `VillageHeard`); ícone do mapa em `src/Game/MapIcons.cs`.
- Desenho: `src/Elements/Vilarejo/`.
- Documentação: `design/gdd/vilarejo.md`, `docs/elementos/INDICE.md`, `user-docs/tasks/testes-pendentes.md`.

## Observações

- **Save.** O jogo grava na meditação, como antes. Encomenda, pagamento e retirada estão no mesmo estado da jornada, então
  vão juntos no arquivo principal ou na cópia anterior (Atelier 06). Fechar sem meditar volta ao estado da última
  meditação, com o saldo e a encomenda juntos.
- **Amanheceres.** São contados pelo relógio da jornada, quando ele passa das 6h. A meditação não pula horas, então meditar
  e continuar não repõe a barraca nem apronta encomenda.
- **Bolsa cheia.** A bolsa não tem limite hoje. A checagem de "não cabe, fica com Brasa" está no código para quando houver
  limite.
- **Margem leste.** Só aparece se as três primeiras faixas falharem. As peças são espelhadas; vale conferir a aparência
  quando você testar.

## Roteiro pendente (quando você pedir)

Está em [`user-docs/tasks/testes-pendentes.md`](../tasks/testes-pendentes.md), bloco "T15 — Cais da Lanterna".
