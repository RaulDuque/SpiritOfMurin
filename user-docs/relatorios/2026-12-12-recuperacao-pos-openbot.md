# Recuperação pós-OpenBot · 12/12/2026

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
