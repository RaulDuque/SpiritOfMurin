# Ateliê 07 · O Espadachim Negro

12/12/2026 · Base `0236348` · [Prancha autônoma](2026-12-12-atelier07-heroi-murim.html) · [Direção das 18 decisões e fila de tarefas](../../promptgpt/auditoria-pos-openbot-decisoes.md)

**Recomendo A.** O rosto fica separado do metal por uma borda escura. Dois fechos curtos deixam espaço para a manga atravessar o peito. Na versão B, a diagonal clara conduz o olhar até o cinto, mas a aba três pixels mais comprida cobre parte do passo. O Y funciona melhor como identidade do Andarilho 02.

Baixe o HTML e abra no navegador. Comece a 1× em SE, alterne entre cor e silhueta, depois confira a 6× o pé apoiado. No provador escolha pele e bambu e acione **Ver levantamento**. A escala é a da grade de desenho em pixels CSS com zoom do navegador em 100%. A câmera e a escala física do monitor podem produzir outra leitura.

## Auditoria visual

| Evidência | O que fica | Limite observado |
|---|---|---|
| [T18 em 83dc1e7](t18-prancha/padrao.png), [conjunto](t18-prancha/conjunto.png), Player.cs em c5e6fbf e [bíblia](../../design/art/art-bible.md) | Túnica clara, perneiras escuras, contraste com a Guarda e cabeça descoberta no despertar | A hierarquia claro/escuro muda em Código. Evitar que o casaco se confunda com um NPC escuro. Preservar Atual como padrão sem preferência |
| a331d15, d1e13cb, consolidação 6353232 e [escala recuperada](recuperacao-arte/h01-escala.png) | 01, bronze, coque, fita vermelha e vistas em três quartos | O corpo frontal compacto aproxima fecho, punho e cintura. A compressão de Turn perde as colunas −4 e +3. Manter os pontos únicos no centro |
| [Desenhos recuperados](recuperacao-arte/) e 76 anexos locais | 49 PNG, 11 Markdown, 9 patches, 5 diffs, 1 vídeo e 1 Python. Prefixos SHA-256 conferidos. Cruzamento por nome e conteúdo dos textos técnicos | Inventário completo, seleção visual das referências relevantes. Vídeo e utilitário não executados. Os anexos brutos permanecem locais |
| Estudos A e B | Gesto, mechas, queixo, roupa aberta, separação dos pés, ombro distante em sombra | Desenhos próprios do HTML. O 01 móvel é uma aproximação. Recortes T18 e h01 e imagens do arquivo conservam os pixels de referência. As comparações sintéticas não são medições da main |

Os patches locais de prefixos 57fa06bf, c9f16a30 e d358ae31 e os diffs heroi01 e diagonais compartilham soluções com a árvore atual. Aproveitar RibbonPhase, RenderQuarter, DollTurn e a separação de modelos. Reaplicar os patches inteiros arriscaria sobrescrever a consolidação. Não houve diferença em src entre ecf2331 e 0236348.

Na prancha, relva e margem são recortes de modelo-01-planicie-codigo. Lama e gruta são estudos com curral-terra e rock1_1. A oficina, lajes e píer vêm de assets/art/vilarejo, Tomé de assets/art/cais-prova. O tom das 18h40, a luz de forja e as sombras são propostos. Faltam capturas equivalentes da versão atual em cada local. Os originais de equipamentos, reinos, diagonais e dez modelos estão incorporados para consulta offline.

## D15 · De onde vem cada pose

- [PlainsGame.cs](../../src/Plains/PlainsGame.cs#L452) inicia Lying em 1 quando há despertar. Ao levantar, reduz o valor por dt / 0,9. [Player.cs](../../src/Player/Player.cs) escolhe deitado a partir de 0,99, joelhos no restante positivo e pose normal em zero. [Vitrine](../../src/Dev/Vitrine.cs#L88) também força 0,5 e 1. A exceção de figurino precisa do contexto do despertar.
- [Player.Codigo.cs](../../src/Player/Player.Codigo.cs#L185) desenha retângulos próprios com CurrentDollLook. Deitado usa cabeça 9 × 9 e joelhos usa largura 10 com topo variável. Ambos consultam HatStyle, que não equivale a executar HatLayer. Um colete pode aparecer enquanto um chapéu de camada fica ausente. Para o despertar, resolver localmente o traje inicial do 01 até o último quadro positivo. No primeiro quadro controlável usar a aparência efetiva, inclusive na jornada restaurada. Sem trocar unidades, bônus, posição, colisão ou save.
- [Interaction](../../src/Plains/PlainsGame.Interaction.cs#L363) chama [Journey.Meditate](../../src/Plains/PlainsGame.Journey.cs#L38). Depois da proteção contra investidas, define Spot, tenta ruptura, restaura recursos, ilumina a esteira e salva Snapshot. [Realm](../../src/Plains/PlainsGame.Realm.cs) trata inscrição, condições e reino. A meditação conserva a pose corrente. Ajoelhar seria novo.
- Manter F4 persistente, Shift+F4 independente, campanha Código 01 e laboratório vazio na entrada com 01–10 locais. Manter 0,8 por eixo de PlayerTuning. Ajustar o apoio pelo desenho, sem mudar o vetor de movimento.

## D16 · Casca-de-Ferro da unidade ao pixel

[Catálogo](../../assets/data/equipamento/roupas/colete_casca_ferro.json) → [ApplyWear](../../src/Plains/PlainsGame.Equipment.cs#L87) → CurrentDollLook → [ForPlayer](../../src/Player/Visual/DollLook.cs#L91) → [ColeteCascaFerroCamada](../../src/Player/Visual/Roupas/ColeteCascaFerroCamada.cs).

| Dado | Origem real | Tratamento recomendado |
|---|---|---|
| Forma e cor | Wearing e WornIn escolhem wear.art. BodyLayer substitui a base. Vestir define camisa e placa #5B5852 | Perfilar também a camada opaca, senão a cintura nova fica escondida |
| Material | couro_casca_ferro no catálogo. O desenho especializado resolve placas, cerdas e rebites | Preservar os planos foscos e a costura a cada três linhas |
| Grau e tintura | TakeWearUnit e WornUnit resolvem a unidade. OutfitTint e HatTint derivam da cor da raridade. Os IDs seguem em OutfitRarity e HatRarity | Manter acentos nos rebites e fivela. O punho violeta da prancha é uma alternativa ilustrativa |
| Cor própria | OutfitColor e HatColor entram na chave. ApplyWear não os atribui. ItemPalette usa a tintura quando a cor é zero | Preservar os itens antigos. A amostra índigo não cria seletor nem campo persistente |
| Reino | [Dados](../../assets/data/reinos/reinos.json) e Min(2, Realm.Index). E0 Reunião, E1 Refinamento, E2 Fundação de Ki | Manter o selo separado da cor da roupa e o cinábrio livre do chapéu. E3/E4 apenas estudos |

## Mapa de ajuste após aprovação

Caminhos relativos a [src/Player/Visual](../../src/Player/Visual/).

| Quero alterar | Arquivo e ponto de intervenção | Restrição |
|---|---|---|
| Cabeça, coque, mechas e fita | DollBody.cs · Head, HairExtras, Streamer e matrizes. Player.Codigo.cs · RibbonPhase | Perfil exclusivo do herói. Não alterar DollNpc, cauda do 06 nem criar coque sob o chapéu |
| Ombro, cintura e aba | Camadas/DollBodyAnchors.cs · For, DollBody.cs · Render e RenderQuarter, Roupas/Heroi01Camada.cs · Saia | Meias-larguras 6 → 4 → 7. Abrir a fenda na roupa antes de compor. Preservar a calça |
| Gola, bronze e punhos | Heroi01Camada · Gola, Frente, Costas e PintarBraco. HeroiCamadas · 02 | Base #34323C, bronze #B9833E e couro #4A3426. Dois ou três tons largos e brilho pontual |
| Passo, mão, objeto e efeito | Player.Codigo · DollFrame, DollTurn, DrawFighterCodigo. DollFigure, DollArms, ICamadaArma, ArmaBrilho | Conservar âncoras, espinha, alcance e fallback. Efeitos atrás → Behind → corpo → InFront → efeitos à frente, com Flush |
| Luz e memória | PixelBuffer · Compose e Outline, DollTexture · Key, Get, GetSilhouette, Sweep | Contorno único, luz de cena fora da chave e pós-imagem com a mesma pose |

64 × 72 × 4 = 18.432 bytes de pixels RGBA8 por textura. A 600 entradas seriam 10,55 MiB por conjunto, antes de metadados e descarte pendente. É cálculo teórico. Manter buffers reutilizados, Lean fora da chave, Tail discreto para Knot e descarte diferido. Acompanhar corpo e silhueta juntos quando houver autorização. Não há medição de FPS ou memória nesta fase.

## Decisões visuais restantes

| Nº | Opções | Recomendação e consequência |
|---|---|---|
| 1 | A alta, B cruzada ou conservar o 01 | **A** preserva dois fechos e deixa o Y para o 02 |
| 2 | Perfil novo ou volume compacto atual | **Novo** com 43 px do coque à sola, face próxima de 7 × 8 e cintura de 8. Exige ajustar cada sobreposição opaca |
| 3 | Inserir apoio de mão ou manter só os dois desenhos atuais antes de ficar em pé | **Inserir** dentro dos mesmos 0,9 s. Requer desenho intermediário, sem prolongar o bloqueio |
| 4 | Esteira com pose corrente ou ajoelhar equipado | **Corrente** mantém a resposta imediata. Ajoelhar exige animação independente e decisão sobre interrupção |
| 5 | Grau em rebites e fivela ou também no punho | **Rebites e fivela** para preservar o bronze. Índigo apenas como estudo de cor individual em ambas as opções |
| 6 | Luz lateral discreta e fita com atraso ou manter iluminação local e fases atuais sem refinamento | **Discreta e atraso** com três fases, sem duplicar a sombra da cena. Exige conferir leitura no escuro |

**Resposta sugerida** — 1 A, 2 novo, 3 inserir, 4 corrente, 5 rebites e fivela, 6 discreta e atraso. A implementação aguarda aprovação explícita.

## Estado da entrega

Mudanças limitadas à prancha, este relatório, índice de relatórios e auditoria. Revisão estática direta, sem revisor independente. Sem compilação, testes, simulação, execução do HTML, jogo, Godot ou Painel. Na etapa de implementação aprovada, registrar o roteiro do Ateliê 07 em testes-pendentes.md. Validação posterior pelo criador deve cobrir o giro, o despertar, a esteira equipada, a troca de peças e as luzes do Cais e da gruta.
