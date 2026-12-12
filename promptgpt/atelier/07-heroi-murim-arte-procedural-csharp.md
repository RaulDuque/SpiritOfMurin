# Ateliê 07 · O Espadachim Negro em movimento
## Prompt mestre para Codex ou Claude Code · SpiritOfMurin · Godot 4.7.2 / C#

> Execute este documento no projeto SpiritOfMurin. Comece pela fase 1 e pela prancha da fase 2. Entregue a prancha e aguarde minha aprovação visual. Quando eu disser “pode implementar”, retome na fase 3 com as escolhas aprovadas. Este arquivo contém todo o contexto necessário para uma conversa nova.

## Resultado que quero ver

Quando o jogador descer a margem do riacho ao entardecer, quero reconhecer o protagonista pelo coque, pela linha dos ombros, pelo casaco negro de borda bronze e pelo espaço entre as botas. Na diagonal, quero enxergar qual pé recebeu o peso e de que lado está a mão. Ao equipar o colete, a silhueta muda. Durante o despertar e a meditação, quero reconhecer a mesma pessoa.

Direção de arte original Murim/Wuxia em pixel art 2D vista de cima. Construa o protagonista do estilo **Código** integralmente com C# e parâmetros. As imagens de referência servem para estudar proporção, gesto e materiais. A geração em memória de uma textura a partir dos pixels faz parte do processo. Dispense PNGs externos em tempo de jogo, Blender, atlas novos, shaders obrigatórios e serviços de geração. Preserve a opção de estilo anterior, os arquivos originais e a seleção do jogador.

O objetivo desta entrega é um herói completo e equipado no fluxo normal de jogo. Quero poder criar novas combinações de roupas, paletas e itens com poucos parâmetros. A quantidade de combinações possíveis não justifica criar centenas de itens, mudar atributos ou inventar receitas.

## 1. Ler o projeto antes de desenhar

Trabalhe em `D:\Progr\SpiritOfMurin`. Leia `AGENTS.md`, `CLAUDE.md` e instruções locais aplicáveis. Confira alterações pessoais, branch, worktrees e `origin/main` atualizada. Crie ou retome `atelier/heroi-murim-csharp` na mesma pasta, sem clones, worktrees, OpenBot, agentes ou chats adicionais. Se a troca conflitar com trabalho local, explique os arquivos envolvidos antes de guardar ou mover qualquer coisa. Preserve tags, stash, upstream e recursos recuperados.

Base conferida na elaboração deste prompt: `ecf2331`. Trabalhe sobre a versão atual. Refaça o mapa de chamadas se ela já evoluiu. Comece pelas pranchas de `user-docs/relatorios/recuperacao-arte/`, em especial `prancha1-heroi-equipamentos.png`, `prancha1b-heroi-reinos-E0-E4.png`, `prancha3-diagonais-heroi-inicio.png` e `prancha3b-diagonais-heroi-equipado.png`. Consulte também a bíblia de arte, os dados dos equipamentos e os estudos de trajes disponíveis. Referências ausentes devem ser identificadas como tal.

### Onde a implementação já funciona

Os caminhos curtos da tabela partem de `src/Player/Visual/`.

| Local | O que conferir e aproveitar |
|---|---|
| `../Player.Codigo.cs` | `CurrentDollLook`, `DollFrame`, `DollTurn`, `RibbonPhase`, `DrawFighterCodigo`, `DrawKneelingCodigo` e `DrawLyingCodigo`. As poses especiais usam desenho próprio. |
| `DollLook.cs`, `Roupas/HeroiModelos.cs` | `DollLooks.ForPlayer`, paleta, formas, modelo, reino e equipamento. O modelo 01 é a escolha da campanha. Os dez modelos são experimentáveis no laboratório. |
| `DollBody.cs`, `Camadas/DollBodyAnchors.cs` | `DollSpec`, `Render`, `RenderQuarter`, `Turn`, pernas, cabeça, tronco, faixa, camadas, marcas e espelhamento. |
| `PixelBuffer.cs`, `DollTexture.cs` | Pixels ARGB, tons, composição, contorno, textura e silhueta com cache e descarte diferido. |
| `Roupas/Heroi01Camada.cs`, `HeroiCamadas.cs` na mesma pasta | Gola alta, fechos, aba, trabalho em bronze, mangas, modelos 02–10 e `HeroiPincel.Saia`. Compare também `RoupaPincel` e peças equipáveis. |
| `DollFigure.cs`, `DollArms.cs`, `Camadas/ICamadaArma.cs` | Posição dinâmica de ombro, mão, ponta, braços, objeto segurado e bainha. `DollAnchors` está em `ICamadaArma.cs`. |
| `Camadas/Camadas.cs`, `Armas/ArmasDesenhadas.cs`, `Armas/Ferramentas.cs`, `Armas/ArmaBrilho.cs` | Resolução do ID de arte, desenho por camada, material, raridade e fallback. |
| `Poderes/`, `DollAura.cs`, `EstiloPersonagens.cs`, `DollNpc.cs` | Efeitos atrás e à frente, troca de estilo e consumidores compartilhados. |

Antes da prancha, identifique a origem real dos pixels visíveis por pose e peça. Uma roupa opaca pode esconder a cintura redesenhada por baixo. O desenho ajoelhado não mede a cabeça de todas as poses. Separe a matriz da cabeça da área efetivamente ocupada pelo rosto e pelo cabelo. Registre dimensões, pivô e uma limitação concreta por vista na própria prancha.

### Complemento da auditoria de 12/12 · decisões em lote

Leia a [auditoria de conformidade](../auditoria-pos-openbot-decisoes.md) publicada em `95c6516`. Use as recomendações abaixo como proposta de direção. Registre as escolhas do criador quando ele as confirmar. A execução deste Ateliê começa pela prancha do protagonista. A aprovação dessa prancha cobre apenas o trabalho visual do herói que estiver explícito na resposta. A trilha, o mundo e a simulação têm rodadas próprias.

#### D15 · O mesmo herói em três momentos

1. **Despertar.** Confira quem escreve `Player.Lying` e em quais cenas. Na base auditada, `Player.cs` chama `DrawLying` com valor ≥ 0,99 e `DrawKneeling` no restante do intervalo positivo. Em `Player.Codigo.cs` as duas variantes consultam `CurrentDollLook()`. Na prancha, mostre deitado, apoiando-se para levantar, de joelhos e o primeiro quadro em pé. Indique quais são instantes da transição atual e quais são estudos. Proponho o 01 com figurino inicial fixo e cabeça descoberta na sequência de despertar. Resolva a aparência localmente no desenho da cena. Evite remover equipamento real, gravar um traje temporário, modificar bônus ou invalidar a jornada. Verifique se outros usos de `Lying` precisam de tratamento diferente.
2. **Em pé.** Ao retomar o controle, desenhe o equipamento efetivamente vestido. Compare a transição com e sem colete e chapéu, incluindo o caso de jornada restaurada. Amplie a linha de contato no chão para detectar deslocamento indevido. Preserve a posição do personagem no mundo e a continuidade da animação ao se levantar.
3. **Meditação durante a jornada.** Rastreie o fluxo da esteira em `src/Plains/PlainsGame.Realm.cs` e os respectivos consumidores. Identifique a pose que a cena usa de fato. Mostre o equipamento normal nesse contexto. Se ajoelhar durante a meditação exigir uma animação nova, apresente a ideia como alternativa para aprovação. Mantenha os estados do despertar e da meditação independentes.

O estilo Atual continua disponível como padrão quando não há preferência gravada. Preserve a seleção persistente por F4, a seleção de natureza por Shift+F4 e o isolamento dos modelos de laboratório. Na comparação use o mesmo modelo 01 no estilo Código, com uma referência do estilo Atual ao lado. Preserve a movimentação diagonal aprovada de 0,8 por eixo. Corrija deslizes visuais pelo ciclo de animação e pelo apoio dos pés.

#### D16 · O que vem de uma peça e o que vem do reino

- Trace uma peça real desde a unidade equipada até `src/Plains/PlainsGame.Equipment.cs`, `CurrentDollLook()`, `DollLooks.ForPlayer` e a camada desenhada. Registre em uma tabela curta a origem de cor-base, tintura, raridade, material, reino e cor individual. Indique os campos que têm valor efetivamente atribuído. A existência de `OutfitColor` e `HatColor` na chave do cache só mostra que o desenho pode recebê-los.
- Proponha, em colunas independentes, roupa básica, mesma peça com outro grau, mesma peça com outra cor individual ilustrativa e mesmo equipamento sob outro reino. Dê um exemplo de conflito entre cor do tecido, bronze, brilho do grau e marca de Ki. Recomendo tecido com sua cor própria, acabamento do material legível, raridade localizada e efeitos de reino em camadas separadas. Preserve a leitura dos itens antigos com cor ausente. O seletor de tintura por unidade e alterações no save dependem de uma decisão futura específica.
- O limite encontrado é `Player.DollRealm = System.Math.Min(2, Realm.Index)`. Compare os índices atuais E0, E1 e E2 com Reunião, Refinamento e Fundação de Ki em `assets/data/reinos/reinos.json`. Legende E3 e E4 como **estudos de arte** em uma área opcional. Preserve o teto, as condições de ruptura, os custos e a progressão. Se os dados evoluírem, registre a diferença antes de assumir um novo estágio.

#### Fila de correções depois do herói · propostas para o criador

As letras abaixo seguem a legenda da auditoria. Use este quadro como resposta sugerida em lote. Antes de executar uma rodada futura, confira alterações posteriores, a aprovação correspondente e o estado real das jornadas.

| Decisão | Escolha sugerida e critério de entrega |
|---|---|
| D01 · A | Persistir a rota integral entre primeiro vau e portão gravado. Usar os 20 ladrilhos apenas como recorte de acabamento. Preservar rotas longas. Recompor somente o trecho ausente das reduzidas, com busca finita e sem apagar terreno alterado. Conferir que uma segunda carga preserva o mesmo traçado. |
| D02 · R | Após D01, Juca sai do Cais às 7h, alcança o primeiro vau por volta das 10h, trabalha até 12h e retorna antes das 17h quando a passagem está livre. Conferir a posição após meditar e continuar. |
| D03 · R | Reativar os dois gestos de verificar e erguer o covo, falas contextuais e pista de subida pela manhã. Conservar a chave de caderno e evitar duplicatas nos saves antigos. |
| D04 · R | Calcular ramais pela rota completa. Hoje o recorte de 20 nunca atinge o mínimo de 24. Até três ramais válidos nos vaus, com seixos indicando a via principal mesmo quando atravessa o riacho. |
| D05 · A | Prancha própria com a textura atual e faixas de 32, 48 e 64 px a 1× e 3×. Comparar pegadas, coleta e transição na chegada de dia e às 18h40. Medidas finais dependem dessa aprovação. |
| D06 · R | Placa da Trilha na Galeria leva ao primeiro vau real. A placa do Cais continua levando ao portão. Conferir poste em terreno firme e água rasa entre os seixos. |
| D07 · R | Juca espera em solo seguro diante de javali, lobo ou víbora a até seis ladrilhos inclusive. Retoma após a passagem, respeita o desvio de até três ladrilhos e regressa se bloqueado. |
| D08 · A | Antes de alterar o gasto, esclarecer como a ação distingue alvo explícito, direção livre e animal ao lado de Juca. Demonstrar as três situações. Recusar ação dirigida a Juca antes do custo e preservar a ação legítima contra o animal. |
| D09 · A | Preferir o primeiro vau acessível com continuação segura para voltar à margem oeste. Considerar um vau bloqueado mais adiante e impedir que a rota libere a recompensa de maestria por outro acesso. |
| D10 · A | Verificar a cadeia de obtenção da jade no jogo. Propor jade pequena rara de volta ao Bosque do Orvalho e alinhar a pista de Brasa às fontes ativas. Preservar preço e receita. |
| D11 · A | Revisar os 24 arquivos de distribuição por habitat, distinguindo peso relativo de chance por ladrilho. Comparar disponibilidade inicial e raridade antes de ajustar densidade. |
| D12 · A | Prancha específica dos 36 desenhos minerais nos dois estilos, com os originais do criador como referência de silhueta e paleta. Aguardar aprovação antes de trocar o padrão. |
| D13 · A | Manter a clareira aberta e demonstrar acesso aos primeiros recursos, ferramentas e encontros. Preservar áreas visitadas e modificadas. |
| D14 · M | Respeitar a curadoria P4 da margem, vegetação e trouxa. Conservar o acervo artístico retirado do sorteio. |
| D15 · A | Propor o figurino fixo do despertar e a aparência equipada na jornada, conforme os três momentos acima. |
| D16 · A | Avaliar cor individual na prancha. Manter os três índices ativos e apresentar estágios posteriores como estudos. |
| D17 · M | Preservar Cais ampliado, interiores, moradores, rotinas, Casa de Chá e missão do curral. T14b continua com escopo próprio. |
| D18 · A | Preservar P3. Registrar para validação autorizada perseguição, retorno ao abrigo e coesão ao atravessar limites de blocos antes de rever as exceções. |

## 2. Aprovação visual obrigatória

Produza uma prancha HTML local, autônoma, em `user-docs/relatorios/AAAA-MM-DD-atelier07-heroi-murim.html`. Atualize o índice. Nesta fase use referências existentes e estudos de desenho isolados no HTML. Identifique claramente cada captura existente e cada proposta ilustrativa. Use a mesma escala, fundo e fase de animação em cada par. Não altere fontes do jogo nem compile para produzir a primeira proposta.

1. **Escolha do traje.** Mostre o 01 atual, A com a gola alta e os dois fechos refinados, B com lapela cruzada em Y e aba frontal mais longa. A é minha recomendação inicial para o 01. Aplique a gola em Y também a um modelo que já a use, como o 02. Um seletor alterna preenchimento, silhueta sólida e âncoras. Permita esconder legendas.
2. **Giro.** Mesma pessoa em S, SO, O, NO, N, NE, L, SE, pousada na mesma linha. Ampliações inteiras 1×, 3× e 6×, filtro de vizinho mais próximo. Destaque os dois perfis e as quatro diagonais. Mostre uma volta completa e permita pausar ou avançar quadro a quadro.
3. **Gesto.** Repouso, contato, passagem, apoio oposto, corrida, ação com ferramenta, gesto de Ki, ajoelhado e deitado. Compare o pé de apoio, a mão e o atraso da fita em três instantes. Inclua a silhueta da pós-imagem.
4. **Equipamento.** Exiba o modelo 01 nas vestes básicas, túnica de viajante, colete de pele, Casca-de-Ferro, chapéu de bambu e gorro. Use as comparações da D16 com uma variável por vez e identifique cores ilustrativas. Inclua miniaturas de 01–10.
5. **Objetos nas mãos.** Mãos vazias, espada, sabre, par de adagas, lança, Machado de Jade e uma ferramenta lapidada. Demonstre a ordem de camadas de frente e costas. Compare duas peças do mesmo tipo com material ou grau diferente. Inclua um exemplo de fallback.
6. **Ambiente.** Recortes no enquadramento real do jogo em relva, lama, margem às 18h40 e gruta escura. Mostre o casaco junto à luz da forja e o personagem em movimento próximo a um NPC do Cais. Preserve a cor dos minérios. Mostre a sombra de contato e a luz do cenário.
7. **Decisão objetiva.** Termine com a opção recomendada, diferenças entre A e B, medidas propostas, limites visíveis e perguntas que ainda alterariam a implementação. Reúna dúvidas em um único bloco numerado. Publique a prancha na branch e ofereça caminho local, link e commit. Aguarde aprovação.

## 3. Depois da aprovação · desenho e proporção

Use o material da prancha aprovada como especificação. Faça primeiro o ciclo completo do 01 de frente, perfil e costas, com uma diagonal, uma roupa e um item. Resolva as sobreposições antes de estender aos demais. Prossiga até fechar todos os casos aprovados.

### Coordenadas e anatomia

- Na base examinada, `DollBody.W/H = 64/72` e `Ox/Oy = 32/56`. `PixelBuffer.Set` trabalha em relação aos pés, com Y positivo para baixo. `(0,0)` coincide com a origem do personagem. A área endereçável é X de −32 a 31 e Y de −56 a 15. Reserve margem para o contorno. Conserve tamanho, pivô, escala, câmera, colisão e ordenação pelo pé. O protótipo 64×64 com pivô (32,59) precisa de conversão, nunca de uma segunda origem.
- Estude rosto visível de aproximadamente 7×8 px, queixo reduzido nas duas últimas linhas e corpo com cerca de 3,5 alturas de cabeça como comparação visual. Meça o corpo atual com cabelo, chapéu e pés. Ajuste as proporções ao resultado aprovado e ao porte dos NPCs. A matriz atual de cabeça de 14×13 inclui espaços e cabelo.
- Use perfis por linha para clavícula, ombros, tórax, cintura e aba. Comece pelos 12 px de tronco frontal e 8 de perfil atuais. Experimente a transição de meias-larguras 6 → 4 → 7. O quadril sustenta o peso. As botas devem conservar sola, faixa do cano e separação entre os pés. Evite a faixa vertical única da calça.
- Modele queixo, têmpora, nuca, volume do coque, grampo e mechas laterais. Olhos e sobrancelhas ocupam poucos pixels de alto contraste. De costas aparecem nuca e amarração. Em três quartos, o olho distante e a lateral do rosto ocupam menos espaço. Chapéu deve cobrir o cabelo de forma coerente.
- O casaco do 01 usa negro azulado `#34323C`, bronze `#B9833E` e faixa de couro `#4A3426` como ponto de partida. Gola alta, dois fechos, punhos e ombreiras devem continuar reconhecíveis. Use lapela interna clara, gola cruzada, fivela com pedra, fios dourados e bordados somente onde o traje aprovado pedir. Dê espaço ao pano entre os detalhes.
- Dê às mangas uma abertura que segue o antebraço. A mão deve emergir do punho. Mostre uma dobra no cotovelo e a margem em sombra da manga distante. A barra se abre em duas abas sobre a calça. A fenda revela a camada inferior de verdade. Cinto, avental, fechos e ombreiras acompanham a mesma cintura e os mesmos ombros.

### Rasterização em C# · código de referência para integrar

Aproveite as ideias de `WuxiaPixelCanvas` e `BuildWuxiaCharacter` dentro das classes existentes. Os trechos seguintes são referências para adaptar e revisar. Reutilize operações equivalentes que já existam. Evite um segundo buffer completo, contorno duplicado e conversões de textura paralelas.

**Traços.** Para o corpo em cache, estes métodos cabem em `PixelBuffer`. A linha horizontal é inclusiva, permite extremos invertidos, corta nas bordas e pode escrever zero para recortar uma camada temporária. O traço inteiro de Bresenham serve para lapela, fivela, cordão ou costura. Para objetos ao vivo use o `PixelPainter` existente.

```csharp
public void Span(int y, int x0, int x1, uint color)
{
    int row = y + Oy;
    if ((uint)row >= (uint)H) return;
    if (x0 > x1) (x0, x1) = (x1, x0);
    int left = Math.Max(x0, -Ox);
    int right = Math.Min(x1, W - Ox - 1);
    if (right < left) return;
    Array.Fill(Px, color, row * W + Ox + left, right - left + 1);
}

public void Stitch(int x0, int y0, int x1, int y1, uint color)
{
    int dx = Math.Abs(x1 - x0);
    int dy = -Math.Abs(y1 - y0);
    int stepX = x0 < x1 ? 1 : -1;
    int stepY = y0 < y1 ? 1 : -1;
    int error = dx + dy;
    while (true)
    {
        Set(x0, y0, color);
        if (x0 == x1 && y0 == y1) break;
        int twice = 2 * error;
        if (twice >= dy) { error += dy; x0 += stepX; }
        if (twice <= dx) { error += dx; y0 += stepY; }
    }
}
```

**Perfil da roupa.** Exemplo para uma camada frontal, antes do espelhamento. Usa o centro entre duas colunas para que uma largura de 12 continue tendo 12 pixels. Derive o perfil da pose uma vez e compartilhe-o entre a roupa básica, a camada vestida e os adornos que dependem da largura.

```csharp
private static void PaintFrontCloth(PixelBuffer layer, in DollBodyAnchors a, in Tone fabric)
{
    int center = a.TorsoLeft + a.TorsoWidth / 2;
    int shoulder = a.TorsoWidth / 2;
    int waist = Math.Max(2, shoulder - 2);
    for (int y = a.ShoulderY; y <= a.HemY; y++)
    {
        int half;
        if (y <= a.WaistY)
        {
            int height = Math.Max(1, a.WaistY - a.ShoulderY);
            half = shoulder - (shoulder - waist) * (y - a.ShoulderY) / height;
            if (y == a.ShoulderY) half--;
        }
        else
        {
            int height = Math.Max(1, a.HemY - a.WaistY);
            half = waist + (shoulder + 1 - waist) * (y - a.WaistY) / height;
        }
        int left = center - half;
        int right = center + half - 1;
        layer.Span(y, left, right, fabric.Base);
        layer.Set(left, y, fabric.Shade);
        layer.Set(right, y, fabric.Light);
    }
}
```

Aplique o perfil à base visível também. Um retângulo mais largo por baixo preencheria os recortes. Preserve os limites de `DollBodyAnchors.For` e confira `HeroiPincel.Saia`, a aba específica de 01 e o ponto onde as pernas começam. Para uma abertura que mostre a calça, pinte painéis esquerdo e direito com o intervalo certo. Limpar o buffer final apagaria as pernas. Adapte perfil, costas e braço distante à orientação.

**Gola em Y e fivela.** Estudo frontal para as roupas aprovadas com gola cruzada. Use os tons de `DollLook` ou da paleta da peça. A lapela externa passa sobre a interna. A fivela é um quadro de três linhas. O exemplo de origem chamava `Span` com cinco argumentos. Use quatro por linha ou `Rect` para a área.

```csharp
int cx = a.TorsoLeft + a.TorsoWidth / 2;
int top = a.ShoulderY;
layer.Stitch(cx - 3, top, cx + 1, top + 5, lining);
layer.Stitch(cx + 2, top, cx - 1, top + 5, trim);
layer.Stitch(cx - 1, top + 5, cx - 1, a.WaistY - 1, trim);
layer.Rect(cx - 1, a.WaistY, 3, 3, trim);
layer.Set(cx, a.WaistY + 1, accent);
```

Coloque a fivela na etapa que desenha a faixa, depois do tecido. Confira a composição das camadas antes de usar esse trecho. Nas diagonais atuais, `Turn` descarta as colunas −4 e +3 do tronco. Evite concentrar nelas o único fecho, a ponta da gola ou o brilho da fivela. Redesenhe a diagonal quando a compressão eliminar um detalhe essencial.

**Cor por material.** `Tone.Of` já varia matiz, saturação e valor. Compare a rampa atual com uma rampa de tecido que dirige a sombra ao índigo e o reflexo ao dourado suave. Para seda fria use um reflexo puxado ao ciano. Mantenha pele, bronze, couro, jade, pelagem e metal com respostas distintas. Os tons do tecido servem ao volume local. Conserve a iluminação dinâmica do ambiente e a leitura dos efeitos de Ki.

Exemplo opcional dentro de `Tone`, reutilizando `Hsv` e `FromHsv` do projeto. A interpolação circular segue o percurso mais curto. Atenue a mudança para cinzas. Mantenha os canais ARGB e o zero transparente.

```csharp
private static float ShiftHue(float hue, float target, float weight)
{
    float delta = target - hue;
    delta -= MathF.Floor(delta + 0.5f);
    float result = hue + delta * weight;
    return result - MathF.Floor(result);
}

public static Tone Cloth(uint color)
{
    if ((color >> 24) == 0) return default;
    Hsv(color, out float h, out float s, out float v);
    uint alpha = color & 0xFF000000u;
    uint Pack(float hue, float saturation, float value)
    {
        uint rgb = FromHsv(hue, Math.Clamp(saturation, 0f, 1f),
            Math.Clamp(value, 0f, 1f));
        return alpha | (rgb & 0x00FFFFFFu);
    }
    float weight = MathF.Min(1f, s * 3f);
    uint light = Pack(ShiftHue(h, 0.12f, 0.06f * weight), s * 0.88f, v + 0.11f);
    uint shade = Pack(ShiftHue(h, 0.66f, 0.11f * weight), s * 1.10f, v * 0.76f);
    uint dark = Pack(ShiftHue(h, 0.66f, 0.17f * weight), s * 1.14f, v * 0.50f);
    return new Tone(light, color, shade, dark);
}
```

Os pesos acima são propostas visuais. Compare a 1× e ajuste por material. Use a mesma rampa nos braços e no corpo da mesma peça. Aplique os novos tons apenas ao desenho aprovado. Preserve cores personalizadas, tintura, grau, marcas de reino e o significado de cor ausente. Use massas de dois ou três tons e reserve o quarto para detalhes legíveis. Evite bordas brilhantes em todas as superfícies.

## 4. Movimento, profundidade e equipamento

- Preserve `DollView.Front/Back/Side`, `Quarter`, `Mirror`, a histerese de `DollTurn` e o ritmo de `DollFrame`. O corpo usa `dy = -s.Bob`. A inclinação `Lean` já desloca a textura. Aplique cada transformação uma vez. Confira o centro entre colunas no espelhamento. Preserve a movimentação e a velocidade diagonal escolhidas.
- Use a ideia de articulações do rig procedural nas âncoras existentes. Ombro, cotovelo visual, punho, mão, quadril, joelho e sola devem formar um gesto contínuo. A planta do pé fica apoiada durante a transferência de peso. A cabeça acompanha a respiração com deslocamento discreto. A faixa e a ponta do cabelo respondem com atraso de uma fase e voltam ao repouso. Aproveite as três fases de `Tail` e `RibbonPhase`. Uma fita presa ao coque tem raiz fixa e ponta móvel. O cabelo deve mudar de ordem conforme passa atrás da gola ou à frente do ombro.
- Preserve as diferentes silhuetas dos dez modelos, inclusive a cauda longa do 06 e os personagens sem coque. No laboratório, selecione modelos pelo controle existente. A troca de modelo não altera a jornada. Mantenha o laboratório vazio na entrada.
- Revise ajoelhado e deitado nos métodos específicos. Reconstrua a dobra do joelho, a barra assentada, a mão sobre a perna e o coque visto de lado. Deitado, distribua o peso entre cabeça, ombro e quadril. Use o figurino definido para cada momento na D15 e aprovado na prancha. Não rotacione uma figura em pé para simular outra pose.
- Preserve a sequência de `DrawFighterCodigo`: efeitos atrás, `DollFigure.Behind`, corpo em cache, `DollFigure.InFront`, efeitos à frente, com os respectivos `Flush`. Mantenha o contorno externo de 1 px com `Outline` e as bordas locais com `Compose`. Evite linha preta dupla entre mão e manga. Mantenha as silhuetas dos rastros alinhadas ao mesmo corpo.
- Garanta que o recorte local continue coerente ao espelhar. Se uma luz tiver direção do mundo, aplique-a na etapa que conhece a cena. Evite inserir hora, clima ou posição contínua na chave do corpo. A sombra de contato deve acompanhar os pés, sem duplicar a projeção da cena.

## 5. Variações paramétricas de itens e efeitos

Quero uma linguagem visual que suporte muitas combinações com poucos dados. Conserve as peças e atributos já cadastrados. Use os IDs de `weapon.art` e `tool.art`, `HeldArtCodigo`, `CamadasArma.Resolve`, `ItemPalette`, `WeaponMaterial`, `WeaponRarity` e `WeaponTint`. Consulte a implementação real dos desenhos a que as camadas delegam. Mantenha desenhos únicos e os fallbacks de itens antigos. Altere apenas os parâmetros visuais que o desenho aprovado precisar.

- Separe família de silhueta, distribuição de largura, curvatura visual, detalhe da guarda ou cabeça, acabamento do material e brilho do grau. Uma espada reta, um sabre curvo, uma lança e um machado devem ser identificáveis em preto sólido. Adagas em par conservam a leitura das duas mãos. Leque é uma ideia de família futura, fora do catálogo desta entrega.
- A curva é amostrada entre a mão e a ponta já determinadas pela pose. Reutilize `ICamadaArma.Espinha`, `NaMao`, `NoCorpo`, `Comprimento` e `Curva`. A prévia, o brilho de reforço e o desenho visual devem usar a mesma espinha. `Comprimento` participa de `Pose` e `DollTurn`. Conserve os valores e a ponta efetiva. Sem mudanças em alcance, dano, custos, velocidade de ataque ou colisão.
- Exemplo de interpolação de espessura visual, em pixels. Use valores obtidos dos desenhos existentes. Amostre poucos pontos ao longo da curva, arredonde uma vez no final e use o pintor existente para unir segmentos. Evite calcular perfis ou criar coleções a cada quadro.

```csharp
private static float WidthAt(float t, float root, float middle, float end)
{
    t = Math.Clamp(t, 0f, 1f);
    if (t <= 0.5f)
        return root + (middle - root) * (2f * t);
    return middle + (end - middle) * (2f * t - 1f);
}
```

- Para uma peça com bainha, use a âncora real do quadril e o contrato de `NoCorpo`. Mostre a diagonal e o acabamento onde a pose permitir. Evite pintar a bainha fixa no corpo em cache. Mãos vazias e ferramentas respeitam a presença real de acessórios. Uma peça quebrada ou trocada deve refletir o estado efetivo no próximo desenho.
- Jade recebe reflexo translúcido curto em verde frio, obsidiana tem planos escuros com aresta estreita e couro Casca-de-Ferro tem placas foscas e costura. Tecido, couro, metal e pedra precisam diferir em área de luz e desenho. Preserve a assinatura do Machado de Jade, Lâmina de Obsidiana e Colete Casca-de-Ferro. Raridade segue `DollLooks.Tints/Gleams` e `ArmaBrilho`. Evite uma aura contínua em toda peça.
- Compare o mesmo herói em E0–E2 com o mesmo equipamento. Reserve E3/E4 para a seção de estudos da prancha. Mostre a energia vindo do gesto e das marcas de reino. Preserve `CamadasPoder.AjustarLook`, `MarcasNoCorpo`, rastro, recuperação, salto, Disparo, Reforço e Sentido da Pedra. Mantenha os sinais de ação legíveis no claro e no escuro. Preserve os números da T18c.

## 6. Cache, compatibilidade e revisão técnica

1. `CurrentDollLook()` guarda a aparência composta. `DollTexture.Get` e `GetSilhouette` guardam texturas por combinação de estado. A primeira ocorrência de uma nova vista, pose, fase ou peça pode gerar trabalho. Registre o custo esperado como hipótese até que haja medições autorizadas.
2. Mantenha `DollBody` e `PixelBuffer` utilizáveis no desenho offline em C# puro. Aproveite `Scratch`, buffers de três quartos, `_copy`, `_mark` e `_bytes` quando aplicável. Use a conversão ARGB → RGBA8 de `Bake` e o descarte de `Image` existente. Preserve `Cap`, `Pending`, `Sweep`, `Descartar` e o descarte diferido de texturas. Evite clone do buffer, arrays de cores ou criação de textura durante um acerto de cache.
3. Garanta que tudo que muda pixels do corpo participe da chave normalizada. Hoje `Lean` é deslocamento e `Tail` só entra para `HairStyle.Knot`. Se uma nova aba ou fita de outro penteado passar a depender de fase, reutilize uma fase discreta existente ou ajuste a chave só nesse caso. Trate corpo e silhueta em conjunto. Variáveis contínuas de tempo, ângulo e brilho ficam nas camadas vivas.
4. Confira o ciclo inteiro de vestir, retirar, mudar cor, trocar modelo, equipar chapéu e voltar ao traje básico. Preserve as substituições por `BodyLayer` e `HatLayer`, a tintura, o fallback e os campos de aparência do save. Não derive bônus de atributos de parâmetros de arte. Não grave texturas ou poses temporárias na jornada.
5. Verifique estaticamente os consumidores de desenho compartilhado: campanha, prólogo, Vale, Inspeção, Galeria, laboratório e NPCs. Se uma mudança de anatomia afetar todo o Cais, isole o perfil do protagonista no caminho de aparência apropriado. Preserve as dimensões e assinaturas dos NPCs. Evite decisões pelo nome exibido ou pela cor do casaco.
6. Conserve a estratégia de pixels e âncoras como solução principal. Das ideias de `Bone2D` e `Polygon2D`, aproveite articulações, hierarquia, distribuição de peso e movimento secundário. Uma migração para outro sistema de animação exigiria uma decisão de arquitetura futura. Evite duplicar o sistema de personagens nesta tarefa.

## 7. Critérios para fechar a entrega

Após a aprovação, integre o trabalho em commits pequenos e coerentes. Faça revisão direta de referências, assinaturas, arte selecionada, limites de buffer e dependências. Confira se os trechos ilustrativos foram adaptados à versão real do jogo. Remova apenas experimentos seus sem uso. Atualize a prancha com a procedência de cada exemplo. Identifique o que precisa de captura após a autorização de execução.

| Cena para conferir quando autorizado | Resultado esperado |
|---|---|
| Giro lento de oito direções com parado e caminhada | Mesma altura de apoio, sem inversão dupla, tremor ou desaparecimento de fechos. |
| Movimento diagonal, pausa, retorno e mudança de modelo | Cabelo responde ao gesto, sola firme e silhueta acompanha o corpo. |
| Despertar, levantar e meditar durante uma jornada equipada | Figurino inicial nas poses aprovadas do despertar, equipamento real em pé e durante a meditação, com inventário e bônus preservados. |
| Trocar colete e gorro, tirar tudo, repetir com tintura e grau | Nenhuma camada antiga persiste. O detalhe visível corresponde à unidade equipada. |
| Alternar ferramenta, mãos vazias, item de duas mãos e efeito de Ki | Mão, objeto e efeito alinhados e sem acessórios duplicados. |
| Entardecer no Cais, lama e caverna | Rosto, mãos e pés distinguíveis. A luz local preserva o contraste do tecido negro. |
| Alternar os dez modelos no laboratório e voltar à campanha | O 01 reaparece conforme a regra da campanha. Sem contaminação de aparência ou de save. |
| Meditar e continuar uma jornada antiga e uma equipada | A aparência deriva das peças salvas e as propriedades permanecem corretas. |
| Repetir troca de modelos e efeitos quando houver permissão | Registrar ocupação dos caches, picos de quadros e descarte das texturas. Reportar só medições observadas. |

Faça apenas a compilação final com `dotnet build --no-incremental`. Repita somente se precisar corrigir erros de compilação. A execução do jogo, Godot, Painel, testes, simulações e utilitários que exigem compilação adicional depende do meu pedido. Registre o roteiro no bloco Ateliê 07 de `user-docs/tasks/testes-pendentes.md`.

Em `user-docs/relatorios/`, entregue um relatório curto com antes/depois, mapa “quero alterar → arquivo → método ou dado”, escolhas, arquivos modificados, resultado da compilação e pendências de validação. Atualize o índice. Descreva como ajustar cabeça, gola, cintura, aba, fita, material e brilho sem reescrever o personagem.

Quando autorizado a publicar a implementação, integre à `main`, confira o commit em `origin/main` e só então remova a branch temporária integrada local e remota. Termine na `main` preservando as edições do criador. Envie o SHA, a prancha, o relatório e um roteiro curto para experimentar o 01 e comparar os demais modelos.
