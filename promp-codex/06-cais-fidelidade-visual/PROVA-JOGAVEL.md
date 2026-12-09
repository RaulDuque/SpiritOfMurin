# Primeira prova jogável de arte em camadas

A prova troca três desenhos do Cais ampliado por PNGs com transparência. A casa usada fica a nordeste, perto da barraca da Lumi. O portão é o do norte e o poço é o da praça central. A semente de comparação é 20261126.

| Peça | Arquivo | Tamanho do PNG | Âncora usada em jogo |
| --- | --- | --- | --- |
| Casa de ardósia | `assets/art/cais-prova/casa-ardosia.png` | 259 × 224 | Centro do degrau frontal |
| Portão norte | `assets/art/cais-prova/portao.png` | 184 × 140 | Centro inferior da soleira |
| Poço | `assets/art/cais-prova/poco.png` | 94 × 124 | Base frontal do anel de pedra |

A ilustração fornecida pelo criador foi usada como referência na geração de cada peça. Os três PNGs foram aparados pelas bordas de alfa e exportados para a escala da prova. A arte está em `CaisRasterPreviewArt.cs`. A montagem, os corpos físicos, as portas e as luzes continuam em `PlainsGame.Village.Layout.cs`. Na prova, duas colisões pequenas alinham a passagem do portão às folhas abertas visíveis no PNG. A peça visual continua na ordenação por Y da vila.

## Abrir e comparar

O script `tools/godot/previa-cais.gd` abre com as sete peças das duas rodadas. F8 alterna entre panorama e câmera do personagem. Para a comparação com o desenho anterior, passe `--cais-arte-classica` depois de `--`. A campanha usa a arte raster por padrão no Cais ampliado. A opção `--cais-arte-classica` após `--` permite comparar com a arte procedural. Uma peça ausente volta ao desenho anterior.

## Verificação

- `dotnet build --no-restore` compilou com zero erros e quatro avisos preexistentes.
- Capturas do Godot nas duas versões, em F8 e na câmera do personagem, com a mesma semente e luz diurna.
- Nos dois modos, a porta da residência abre, usa a câmera do personagem e retorna ao exterior. Uma consulta física com a forma circular dos pés confirmou a passagem central do portão. No modo raster foram carregadas exatamente três texturas.
- A prova tem um sprite por objeto, com oclusão pela ordenação no chão. A janela iluminada faz parte da arte diurna. Máscaras de iluminação por peça, telhado separado, variantes laterais e a composição da vila inteira ficam para a produção dos demais prompts. Esta validação não mediu a sobreposição de silhuetas com máscaras da referência.

## Segunda rodada

| Peça | PNG | Tamanho |
| --- | --- | --- |
| Oficina de Brasa, cobertura de terracota e parede de pedra | `assets/art/cais-prova/oficina.png` | 219 × 164 |
| Casa de chá, palha, madeira e balcão sombreado | `assets/art/cais-prova/casa-cha.png` | 212 × 160 |
| Barraca de Lumi | `assets/art/cais-prova/barraca-lumi.png` | 120 × 121 |
| Peixaria de Mei | `assets/art/cais-prova/barraca-mei.png` | 119 × 124 |

A oficina usa a nova cobertura e mantém o forno animado, a bigorna e a luz em nós próprios. A casa de chá mantém o mesmo ponto de apoio e continua cenográfica. As bancas abertas usam o novo PNG. O C# mede o vão transparente sob o toldo para alinhar a face de cada comerciante. A posição da interação permanece no chão. Quando fecham, as bancas usam o desenho de fechamento existente.

O Godot carregou sete texturas na variante raster e zero na clássica. Às 13h, Brasa, Lumi e Mei apareceram em seus postos nas duas variantes. Às 22h, a rotina encerrou o expediente. As capturas incluem panorama, oficina e bancas em zoom normal e o mercado fechado. Compilação com zero erros e quatro avisos preexistentes. Compras, encomendas e persistência de estoque não foram retestadas nesta rodada.

## Casas, margem e recinto da horta

- `casa-frente-cinza.png` e `casa-frente-terracota.png` usam o centro do degrau frontal. `casa-varanda.png` fica no lote a nordeste, perto da barraca da Lumi. As três casas ao sul usam variantes de costas e a casa perto dos currais usa a vista lateral. As portas continuam ligadas aos acessos do mapa.
- O píer mantém a estrutura procedural e recebe as tábuas do novo PNG. O barco, o armazém e a carga são sprites separados. Tomé usa um sprite de perfil no cais. O código continua escolhendo um ponto de água para a linha nas duas orientações da vila.
- As lajes da praça e os detalhes dos ramais usam PNGs. A rua principal conserva a malha contínua de blocos, com cinza quente nas fiadas, para evitar emendas nas interseções.
- A horta e os dois currais compartilham um recinto quadrado na planta ampliada. O acesso a oeste liga o ramal à circulação interna. A cerca externa e as divisórias têm colisão nas bases. A variante raster usa canteiro, bebedouro e abrigo próprios.

Os PNGs recortados ficam em `assets/art/cais-prova/`. No Godot 4.7.2, os panoramas raster e clássico abriram na semente `20261126` com `--script res://tools/godot/previa-cais.gd -- --new`. F8 alterna entre o panorama e a câmera do personagem. A compilação registrou zero erros e quatro avisos preexistentes. Nesta rodada, a validação no jogo foi por captura de panorama.

## Editor de posicionamento

Na prévia, pressione **F7** ou clique em **Editor da vila**. Arraste postes, bancos, varais e canteiros da paleta para o mapa. Clique e arraste uma peça existente para mover, incluindo as duas barracas. Ao soltar, a montagem atualiza as colisões, as lanternas e o ponto dos comerciantes. **Esc** cancela o arraste, **Desfazer** reverte a última mudança da sessão e **Salvar** grava o arquivo `assets/data/plains/cais-posicoes.json`. Com a recarga automática, salvar pode reiniciar a janela no panorama.

Os lotes, as cercas, as casas e o traçado principal ainda são editados nos dados e no código. As posições salvas são usadas na planta ampliada da campanha.

## A vida no Cais

- Casa de Chá com porta no caminho frontal, salão, balcão, mesas e conversa com Dona Hana. A saída retorna para a vila.
- Nilo, o tratador, circula pela área dos currais durante o dia. Os pedestres da praça têm janelas de circulação. Os animais passeiam no recinto, se aproximam do cocho nos horários de alimentação e descansam à noite.
- A missão Marcas no curral começa com Nilo. O jogador examina as marcas, ouve Mei, Brasa e Tomé e volta ao tratador. As etapas e as anotações usam os dados de jornada existentes.
- No F7, também é possível arrastar os suportes de ferramentas, pilhas de lenha, cepos, barris e caixas existentes. As colisões são atualizadas ao posicionar.

A entrada e a saída da Casa de Chá e a sequência da missão foram verificadas no Godot na semente 20261126. A jornada de teste não gravou progresso. O teste não cobriu a retomada da missão por save nem um ciclo inteiro de rotinas.

[Voltar ao índice](README.md)
