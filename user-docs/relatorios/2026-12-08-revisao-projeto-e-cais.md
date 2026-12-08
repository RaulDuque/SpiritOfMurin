# Revisão do SpiritOfMurin e fechamento do Cais

## Estado do projeto

O projeto tem campanha, Planície procedural, exploração, combate, fauna, cavernas, masmorras, progressão, equipamento, mapa, inventário e salvamento no código. A vila ampliada, o editor F7 e a rota com Juca dão suporte à próxima rodada de jogo. A fase registrada em `project.yaml` e `production/stage.txt` é Concept. Pela implementação, a avaliação desta revisão é protótipo jogável em consolidação, com o percurso completo do primeiro marco ainda por demonstrar numa rodada controlada.

O brief pede enfrentar uma guarda, descobrir uma técnica no mundo e voltar para usá-la. A revisão conferiu a presença de sistemas, arquivos e propostas, sem reproduzir a campanha inteira. Fonte C# distribuída entre 15 módulos principais, com 66 arquivos C# e cenas nas pastas de teste examinadas. Arquivos de teste e cenas são contagens de artefatos, sem equivalência direta com cobertura. Há runners locais de unidade, Planície e jornada. O comando de teste configurado aponta para um addon gdUnit que não consta no checkout. Também não foram encontrados workflows ativos em `.github/workflows` nem um preset de exportação Windows. O verificador de artefatos referenciado pela skill não estava disponível no caminho previsto; o diagnóstico foi feito por inventário direto.

## O que entra no Git

- Nova planta do Cais com dois portões, acessos laterais ao curral, horta e bancos, barracas e postes reposicionados.
- Ramais de terra e pisos dos currais procedurais.
- Editor F7 para mover e inserir objetos, desfazer e salvar. Inclui o JSON de posições já salvo pelo criador.
- `exemple-visual/` segue ignorado.

## Prioridades de produção

1. **Fechar o primeiro percurso.** Executar o [prompt 03 de validação da Trilha do Riacho](../../promp-codex/01-trilha-do-riacho/README.md) em 20261126, 777 e uma semente registrada. Conferir despertar, travessia, Juca, chegada ao Cais, pista, retorno e meditar/continuar. Na vila, atravessar portões e vãos e conferir as portas e os postes reposicionados.
2. **Dar função ao Cais.** Usar [05 Casa de Chá](../../promp-codex/06-cais-fidelidade-visual/05-casa-de-cha/PROMPT.md), [13 Curral e fauna](../../promp-codex/06-cais-fidelidade-visual/13-curral-fauna/PROMPT.md) e [16 NPCs e rotinas](../../promp-codex/06-cais-fidelidade-visual/16-npcs-rotinas/PROMPT.md). Entregar uma cena curta com moradores e animais. A missão das marcas no curral, com pista no caderno, segue como proposta.
3. **Fechar a progressão do primeiro trecho.** [02 Primeira ruptura](../../promp-codex/02-primeira-ruptura/README.md) e [03 Maestria e travessias](../../promp-codex/03-maestria-e-travessias/README.md) são propostas de melhoria para sistemas já presentes. Validar pista antes do nível 10 e a primeira execução de técnica em contexto.
4. **Dar consequência ao retorno e ao combate.** [04 Encomenda do Brasa](../../promp-codex/04-encomenda-machado-de-jade/README.md) e [05 Combate e encontro humano](../../promp-codex/05-combate-entre-encontros/README.md). Usar preço, retirada e resultado do machado como percurso único. Depois, testar se o jogador reconhece a mesma abertura do javali em um adversário humano.
5. **Preparar distribuição.** Alinhar o comando de QA com os runners reais, criar preset de exportação Windows e comprovar que uma instalação limpa abre e retoma a jornada.

O [índice de fidelidade do Cais](../../promp-codex/06-cais-fidelidade-visual/README.md) reúne 19 prompts. Casas, margem, mobiliário, iluminação e composição têm entregas parciais registradas na [prévia jogável](../../promp-codex/06-cais-fidelidade-visual/PROVA-JOGAVEL.md). A entrada na Casa de Chá, os jardins com arbustos e as rotinas do curral ainda são tarefas. A expansão do editor para casas, cercas e ruas saiu da prioridade desta rodada.

## Verificação

- `dotnet build --no-restore` passou com zero erros.
- Em rodada anterior, o editor foi exercitado no Godot sem salvar o teste de inserção, desfazer e mover barraca com comerciante.
- Implementado. Testes da publicação aguardam solicitação do criador.

[Pedido original](prompts/35-revisao-projeto-e-publicacao.md)
