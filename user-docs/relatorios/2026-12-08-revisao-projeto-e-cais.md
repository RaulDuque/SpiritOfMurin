# Revisão do SpiritOfMurin e fechamento do Cais

## Estado do projeto

O projeto tem campanha, Planície procedural, exploração, combate, fauna, cavernas, masmorras, progressão, equipamento, mapa, inventário e salvamento no código. A vila ampliada, o editor F7 e a rota com Juca dão suporte à próxima rodada de jogo. Na data desta revisão, a fase registrada em `project.yaml` e `production/stage.txt` era Concept; a auditoria de 2026-12-09 a passou para Production pelo critério do repositório. Pela implementação, a avaliação desta revisão é protótipo jogável em consolidação, com o percurso completo do primeiro marco ainda por demonstrar numa rodada controlada.

O brief pede enfrentar uma guarda, descobrir uma técnica no mundo e voltar para usá-la. A revisão conferiu a presença de sistemas, arquivos e propostas, sem reproduzir a campanha inteira. Fonte C# distribuída entre 15 módulos principais, com 66 arquivos C# e cenas nas pastas de teste examinadas. Arquivos de teste e cenas são contagens de artefatos, sem equivalência direta com cobertura. Há runners locais de unidade, Planície e jornada. O comando de teste configurado aponta para um addon gdUnit que não consta no checkout. Também não foram encontrados workflows ativos em `.github/workflows` nem um preset de exportação Windows. O verificador de artefatos referenciado pela skill não estava disponível no caminho previsto; o diagnóstico foi feito por inventário direto.

## O que entra no Git

- Nova planta do Cais com dois portões, acessos laterais ao curral, horta e bancos, barracas e postes reposicionados.
- Ramais de terra e pisos dos currais procedurais.
- Editor F7 para mover e inserir objetos, desfazer e salvar. Inclui o JSON de posições já salvo pelo criador.
- `exemple-visual/` segue ignorado.

## Prioridades de produção

1. **Fechar o primeiro percurso.** Executar o [prompt 03 de validação da Trilha do Riacho](../../promp-codex/01-trilha-do-riacho/README.md) em 20261126, 777 e uma semente registrada. Conferir despertar, travessia, Juca, chegada ao Cais, pista, retorno e meditar/continuar. Na vila, atravessar portões e vãos e conferir as portas e os postes reposicionados.
2. **Validar a função do Cais.** [05 Casa de Chá](../../promp-codex/06-cais-fidelidade-visual/05-casa-de-cha/PROMPT.md), [13 Curral e fauna](../../promp-codex/06-cais-fidelidade-visual/13-curral-fauna/PROMPT.md) e [16 NPCs e rotinas](../../promp-codex/06-cais-fidelidade-visual/16-npcs-rotinas/PROMPT.md) já estão implementados: Casa de Chá com entrada e salão, curral com animais e moradores com rotas (ver [Cais da Lanterna na campanha](2026-12-08-cais-jogavel.md)). A missão “Marcas no curral”, com pista no caderno, também está implementada. Falta a validação manual listada em [testes pendentes](../tasks/testes-pendentes.md).
3. **Validar a progressão do primeiro trecho.** A primeira ruptura e o nível 10 (T13, [relatório de 2026-12-02](2026-12-02-t13-reinos.md)) e a maestria pelo uso com travessias ([Atelier 04, 2026-12-03](2026-12-03-atelier04-maestria-travessias.md)) estão implementados. Os prompts [02 Primeira ruptura](../../promp-codex/02-primeira-ruptura/README.md) e [03 Maestria e travessias](../../promp-codex/03-maestria-e-travessias/README.md) seguem como propostas de melhoria sobre esses sistemas. Validar a pista antes do nível 10 e a primeira execução de técnica em contexto.
4. **Dar consequência ao retorno e ao combate.** [04 Encomenda do Brasa](../../promp-codex/04-encomenda-machado-de-jade/README.md) e [05 Combate e encontro humano](../../promp-codex/05-combate-entre-encontros/README.md). Usar preço, retirada e resultado do machado como percurso único. Depois, testar se o jogador reconhece a mesma abertura do javali em um adversário humano.
5. **Preparar distribuição.** Alinhar o comando de QA com os runners reais, criar preset de exportação Windows e comprovar que uma instalação limpa abre e retoma a jornada.

O [índice de fidelidade do Cais](../../promp-codex/06-cais-fidelidade-visual/README.md) reúne 19 prompts. Casas, margem, mobiliário, iluminação e composição têm entregas parciais registradas na [prévia jogável](../../promp-codex/06-cais-fidelidade-visual/PROVA-JOGAVEL.md). A entrada na Casa de Chá e as rotinas do curral já estão implementadas ([Cais da Lanterna na campanha](2026-12-08-cais-jogavel.md)); os jardins com arbustos ([11 Vegetação](../../promp-codex/06-cais-fidelidade-visual/11-vegetacao-terreno/PROMPT.md)) ainda são tarefa. A expansão do editor para casas, cercas e ruas saiu da prioridade desta rodada.

## Verificação

- `dotnet build --no-restore` passou com zero erros.
- Em rodada anterior, o editor foi exercitado no Godot sem salvar o teste de inserção, desfazer e mover barraca com comerciante.
- Implementado. Testes da publicação aguardam solicitação do criador.

## Cronologia alinhada (Sprint 1, Pacote A)

- Casa de Chá, curral com fauna, rotinas dos moradores e “Marcas no curral”: implementados até 2026-12-08 ([Cais da Lanterna na campanha](2026-12-08-cais-jogavel.md)).
- T13 (nível 10, reinos e primeira ruptura): implementada em 2026-12-02. Atelier 04 (maestria e travessias): implementado em 2026-12-03.
- T14a (Trilha do Riacho e Juca): implementada; checklist manual em [testes pendentes](../tasks/testes-pendentes.md).
- Validação manual e testes desses itens aguardam solicitação do criador. Nenhum teste, painel ou jogo foi executado nesta atualização.

[Pedido original](prompts/35-revisao-projeto-e-publicacao.md)
