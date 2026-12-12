# Recuperação pós-OpenBot · 12/12/2026

## Fechamento da auditoria a partir de 08ac1f0

[Correções bf30692](https://github.com/RaulDuque/SpiritOfMurin/commit/bf306922784c10fafeb587479617700ef4005aac) · [Histórico de publicação deste relatório](https://github.com/RaulDuque/SpiritOfMurin/commits/main/user-docs/relatorios/2026-12-12-recuperacao-pos-openbot.md)

### Situação atual

- Removidas som_pedras e som_shadows por git worktree remove após verificar caminhos, ausência de links e arquivos novos, e conferir os 27 arquivos ignorados de cada pasta em bin/obj. A única worktree restante é D:\Progr\SpiritOfMurin.
- Originais preservados nas tags locais recuperacao-08ac1f0-som_pedras (088e2ee) e recuperacao-08ac1f0-som_shadows (579e7ce). O diff das pastas contra as tags era vazio. Os dois arquivos de pedras coincidiam com a main. Em sombras a única diferença era a ordem da verificação de validade antes de ler Lit, mantida a proteção da main. Para consultar um original, use `git show recuperacao-08ac1f0-som_shadows:src/Plains/PlainsShadows.cs`.
- As três alterações pessoais ficaram fora da entrega, com o mesmo diff. Preservados stash, tags e upstream.
- Repositório GitHub com um colaborador, o proprietário, zero hooks, chaves de implantação, workflows, execuções e runners registrados. Zero integrações revogadas. Apps instalados e OAuth da conta exigem autenticação no navegador. Não há confirmação de revogação externa.
- O gerenciamento oficial do OpenBot não estava disponível. Os bancos foram consultados somente para leitura. Os anexos técnicos e artísticos selecionados foram preservados em 76 arquivos locais conferidos byte a byte, fora da árvore pública. O arquivo local não acompanha o push. Os registros com caminho vazio não foram contabilizados como arquivos independentes. A origem e a disponibilidade de conteúdo remoto continuam sem confirmação.

| Histórico | Identificadas | Excluídas agora | Total excluído | Apenas arquivadas agora | Preservadas por dúvida | Pendentes confirmadas |
|---|---:|---:|---:|---:|---:|---:|
| OpenBot local | 19 | 0 | 0 | 0 | 0 | 19 |
| Codex automático | 6 | 0 | 6 | 0 | 2 | 0 |

### Escopo estático e resultados

Varredura dos 450 C# em src (71.397 linhas na base), por módulo, com comparação das alterações desde o pai de 6108887 até 08ac1f0. A coluna Δ conta arquivos C# diferentes no intervalo, incluindo a integração anterior. A busca por blocos repetidos, métodos removidos, pontos de atualização, eventos e caminhos foi complementada por leitura dos trechos críticos. Isso não equivale a revisão manual linha por linha, análise dinâmica de memória ou validação de FPS. Sem subagentes.

| Módulo | Arquivos | Δ | Inspeção e decisão |
|---|---:|---:|---|
| Audio | 1 | 0 | Reprodução por gerador e histórico limitado a 80 entradas. |
| Campaign | 1 | 0 | Transição de cenas entre título, Vale e Planície, prólogo e retomada preservados. |
| Caves | 4 | 0 | Configuração, entrada e saída da gruta e interação com a fauna da superfície. |
| Combat | 7 | 1 | Dados de técnicas e representação de Ki. Sem mudança de custos ou dano. |
| Creatures | 36 | 5 | Grupos, matilhas, presas e suspensão por distância. Liberada a lista de descarte ao despertar a fauna. |
| Dev | 11 | 1 | Galeria e seleção de desenhos. Renomeado o método privado que ocultava Show do Godot. |
| Dungeons | 9 | 0 | Resolução do arquivo por local e alternativa padrão, Eco e Sulco. |
| Elements | 194 | 42 | Desenhos, sombras, camadas e texturas. Tratamento de compressão, descarte de imagens temporárias, remoção de mipmaps antes de reescrever alfa e chave de cache com tipo de âncora. |
| Game | 20 | 5 | HUD, fontes, remapeamento e inscrições em Bindings.Changed. |
| Items | 8 | 0 | Catálogo, fabricação, reparo e desgaste. 14 arquivos de equipamento sem ID repetido. |
| Main | 1 | 0 | Entrada e encaminhamento de cenas preservados. |
| Plains | 88 | 35 | Streaming por orçamento, anel imediato, descarte, sementes, margem, água, comércio, patrulha e Trilha. Reuso da lista interna de interações e do índice escolhido, mantendo cópia na API pública. Filtro de objetos removidos e limpeza ao sair. |
| Player | 47 | 45 | Orientação, roupa, pose, arma, maestria e estilos. Mantida referência local às técnicas durante callbacks do reforço e liberada imagem temporária de Ki. |
| Progression | 6 | 0 | Dados de reino, prática e atributos. Sem ajuste de progressão. |
| Save | 3 | 1 | Leitura, migração de Qi, escrita temporária e cópia anterior. Corrigida aceitação indevida de objeto vazio e falha por campos nulos ou coordenadas inválidas. |
| Vale | 9 | 1 | Prólogo, inventário restaurado e redesenho da água. |
| World | 5 | 2 | Cache de grupos também filtra nós liberados na transição entre física e desenho, e descarta referências ao sair da Planície. |

Os formatos 1 a 3 mantêm suas migrações. Game, Format e Spot já eram gravados no formato 1 (7e65dc2). Agora a leitura exige os três e rejeita estruturas que interromperiam a restauração de itens ou criaturas. Campos posteriores omitidos mantêm os padrões. Arquivos incompletos que dependiam dos valores implícitos desses três campos passam a acionar a leitura da cópia anterior.

Sem exclusões de arquivos de src, assets ou scenes no intervalo comparado. As rotinas gráficas antigas de tronco, copa e árvore tiveram substituições. Os blocos semelhantes entre BosqueModelos e desenhos individuais foram mantidos por atenderem caminhos de desenho distintos. Os IDs de arte dos 73 JSONs de elementos encontram correspondência nominal nas classes, inclusive os veios de cultivo. Conferidos nomes das 40 rochas, famílias de cristais, referências do Cais e amostras da galeria. Não foi identificada desativação integral de um sistema aprovado. A auditoria não garante equivalência de cada cena em execução.

### Compilação do fechamento

Uma execução de dotnet build --no-incremental, 0 erros e 2 avisos preexistentes, CS0108 em InventarioCheck.cs:160 e CS0219 em TechCheck.cs:143. Nenhum teste ou simulação. Jogo, Godot e Painel não foram iniciados nesta etapa.

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

- [Conferir recuperação de jornada, alvos, transições e imagens](../tasks/testes-pendentes.md).

---

## Registro histórico da primeira etapa

A integração [6353232](https://github.com/RaulDuque/SpiritOfMurin/commit/63532325788ba904eab6b03c7ebe03925a9a8201) foi confirmada na main do GitHub. O fechamento documental acompanha este relatório.

## Estado inicial e limites

Main local c3bb7924ed2d02f22407c1f40d34a6c26444d965, origin/main 83ded9eb2e5253c8d6e29f65a807f381b0ad1adb, três commits à frente. Nenhuma alteração preparada ou arquivo novo visível. Permanecem fora da publicação o PainelDeTestes.exe modificado e as edições de docs/design/murim/README.md e tecnicas/01-artes-marciais-e-combos-secretos.md. Preservados os estudos ignorados em exemple-visual, .scratch, configurações pessoais, evidências, stash e tags. Sem novo clone ou worktree.

A busca de coautoria explícita encontrou 77 commits, incluindo 12 merges, desde 6108887 em 08/12. A comparação da base anterior com a main inicial abrange 367 arquivos. Atribuição por metadados não identifica todas as edições sem assinatura. A revisão estática foi dirigida aos riscos da integração, sem atestar cada linha nem comportamento em execução. A missão proibiu agentes, portanto não houve revisão independente.

## Fontes e escolhas

As três pastas pedidas já estavam ausentes do disco e do registro de worktrees. Zero exclusões físicas. Não há como garantir a recuperação de resíduos locais sem registro. As fontes disponíveis foram branches, stash, anexos e arquivos compartilhados.

- **Diagonais**. d1e13cb alterou quatro arquivos. A versão a331d15 já continha as vistas 3/4, âncoras e histerese de 5 graus. Mantive essa evolução e a velocidade aprovada de 0,8 por eixo em PlayerTuning. Sem mudança de física, câmera ou colisões nesta integração.
- **Herói**. Integrado a331d15 com as nove entradas do stash 64b631b. HeroiCamadas.cs, HeroiModelos.cs e HeroiT2.cs estavam no terceiro pai a5561be. O estilo Código usa o modelo 01 na campanha. Os dez modelos ficam no laboratório, que reabre em 01. A escolha temporária deixa de reter a cena inteira. Removi o evento sem assinantes e a rota T2 sem seletor válido. O [estudo vetorial T2](recuperacao-arte/HeroiT2.cs.txt) tem uma vista espelhada sem caminhada completa e fica fora da compilação.
- **Natureza**. ae7d023 e 0fc7f62 já estavam na main local. Publicados pinheiro, arbusto, rocha, orçamento de desenho, margem e atualização dos elementos. O diff dos dois arquivos de som_pedras contra a main inicial era vazio. Mantidos os desenhos de jazidas de cultivo, a alternância PNG/Código e a raridade da curadoria A1. Não se alteraram pesos ou IDs nesta recuperação.
- **Arte**. [28 PNGs distintos](recuperacao-arte/) recuperados de material compartilhado, incluindo [modelos](recuperacao-arte/prancha-10-modelos-protagonista.png), [diagonais](recuperacao-arte/prancha3b-diagonais-heroi-equipado.png) e [natureza](recuperacao-arte/nat-estados.png). São referências anteriores. Duplicatas binárias e saídas de compilação ficaram fora. Total de 41 arquivos recuperados ou integrados frente à main inicial, sendo 11 fontes do herói e laboratório, uma de sombras, 28 imagens e um estudo. A correção adicional de combate fica fora dessa conta.
- **Estabilidade**. Integrado o patch de som_shadows. As sombras conferem validade e presença na árvore antes de consultar posição, inclusive nas fogueiras. O combate verifica validade antes de consultar alvos em cache. O desenho reaproveita a perpendicular da sombra. Sem medição de FPS.
- **Continuidade**. Mantidos streaming P3, chão P1, grupos P2, margens P4, Cais e rotinas, Trilha do Riacho, ajustes de vida ao carregar e estilos C2. Em src/Save o período alterou Prefs para os estilos. SaveGame continua com gravação temporária, substituição e recuperação por .anterior. Sem migração nova. Equipamentos, cultivo, inventário, travessias, fauna, comércio e masmorras ainda requerem conferência em jogo.

## Git

Tags locais recuperacao-20261212-base-main (c3bb792), recuperacao-20261212-diagonais (d1e13cb) e recuperacao-20261212-heroi-stash (64b631b). A tag preexistente recuperacao-20261212-pre-consolidacao continua intacta. As duas variantes com históricos divergentes ficaram protegidas por tags após integração seletiva. O stash original continua disponível.

Branches locais retiradas após publicação, agrupadas por prefixo e ponta inicial:

| Grupo | Branches e commits |
|---|---|
| arte | c-personagens-3-versoes 39db2b2, c2-diagonais d1e13cb, c2-heroi01 a331d15, c2-natureza-volume 0fc7f62, c2-personagens-codigo bcb891b |
| estabilizacao | equipamento-planicie-jornada 3ee2bc8, perfis-qa c7a09ba |
| fix | pedras-margem-bend e plains-shadows-disposed em 83ded9e |
| perf | fps-overlay f0c4083, p1-chao-baked 6035c24, p2-elementos e26216d, p3-streaming c5e7bc7 |
| recuperacao | consolidacao-20261212 c3bb792, heroi01-alteracoes-locais 64b631b |
| sprint2 | 2a-natureza 58eda42, 2b-vilarejo 7f47c57, 2c-npcs 91233c6 |
| demais | codex 2b82fc1, sprint3/a-curadoria eb72d27, t14a/caminhos-e-viajantes b797d6d, worldgen/p4-margem-sem-arvore 6cc8600 |

Origin ficou apenas com main. Removida codex remota. A referência origin/t14a já não existia no servidor e foi podada localmente. Upstream preservado. A branch desta entrega, recuperacao/consolidacao-pos-openbot, deve ser retirada ao confirmar o fechamento. As duas worktrees preexistentes em Temp continuam em 83ded9e com HEAD destacado e diffs preservados, fora dos três caminhos autorizados.

## Controle e acesso

AGENTS.md e CLAUDE.md registram as 15 preferências e resolvem a incompatibilidade entre revisão delegada obrigatória e proibição de agentes sem autorização. A publicação depende da autorização do proprietário. Não foi encontrado hook Git ativo, webhook do repositório, colaborador OpenBot, serviço, processo ou tarefa agendada correspondente. Uma rotina local estava inativa e o fluxo não tinha gatilhos cadastrados. Nenhum servidor MCP registrado no OpenBot. Zero desativações ou revogações confirmadas. Os dados externos de agentes e anexos permanecem. A API de instalações retornou 403 e a integração GitHub disponível não demonstrou acesso a todas as instalações. Conferir GitHub Apps e OAuth na conta e retirar eventual acesso exclusivo ao projeto.

| Histórico | Encontradas | Excluídas | Arquivadas nesta rodada | Origem incerta preservada | Pendentes confirmadas |
|---|---:|---:|---:|---:|---:|
| OpenBot local | 19 | 0 | 0 | 0 | 19 |
| Codex automático confirmado | 6 | 6 | 0 | 2 | 0 |

## Validação e continuidade

Uma compilação final com dotnet build --no-incremental, 0 erros e 4 avisos já presentes em .scratch/build-2a.log. CS0108 em Inspecao.cs:132 e InventarioCheck.cs:160, CS8602 em Player.cs:428 e CS0219 em TechCheck.cs:143. Conferidos 122 JSONs de assets, assinaturas de 215 PNGs de assets e caminhos literais res:// em fontes, cenas e recursos examinados, sem ausência detectada. Referências dinâmicas e aparência dependem da execução.

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

- [Checklist de laboratório, campanha, sombras e jornadas](../tasks/testes-pendentes.md)
- [Decisões externas e limpeza restante](../../promptgpt/recuperacao-pos-openbot-decisoes-pendentes.md)

Priorizar jornada antiga e cópia anterior antes de novas mudanças de persistência. Conferir os anexos técnicos restantes no gerenciamento oficial antes da exclusão externa. Nenhum teste, jogo, editor ou Painel foi iniciado.
