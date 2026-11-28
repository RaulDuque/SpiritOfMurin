# Pedido 18 — T08a: faisões (e árvores, Atlas e lobos)

*Enviado em 2026-11-28. Texto integral do criador: a mensagem dele e o prompt da T08 colado em seguida. Relatório: [2026-11-28-t08a-faisoes.md](../2026-11-28-t08a-faisoes.md).*

```text
a arvore de estao aprovadas pode mover os aquivos delas de user-docs\assets\protagonista\player\gpt\flora\Arvores-Murim  para ficar om as outras  arvores ,  tambem criei mais alguma variçoes de pedras e da fauna  e criei um novo mob o lobo ele deve aparcer a noite e agrecivo e ataca em  grupo  e ataca tano os coelho quanto os javalis e o jogador  o lobos spwnam em grupos de de  2 a 5 ,  ao serem derrotas pode dropar  dentes de lobos e se esfolado podemos conseguir a pele deles e
```

```text
Vamos começar a T08 do SpiritOfMurin. Estou editando o visual do protagonista à mão no meu diretório principal. Trabalhe na fauna em um worktree separado, em uma branch própria, a partir da main atual. Confira o estado do Git antes. Deixe minhas alterações locais comigo, inclusive para eu poder abrir a Inspeção e testar enquanto você trabalha. Os commits desta entrega devem conter os arquivos da fauna e suas integrações. Se a publicação encontrar mudanças minhas nos mesmos arquivos, preserve as duas e me explique qualquer conflito que dependa de uma escolha artística.

Leia GUIA.md, user-docs/tasks/README.md, user-docs/tasks/T08-fauna-expandida-chefes.md, o relatório da T07 e o relatório da T18. Na primeira pergunta, apresente a escolha de ordem registrada na T08: começar pelos faisões, pela víbora e tartaruga, ou pelos lobos. Minha indicação inicial é T08a, os faisões. Pergunte uma vez e siga a espécie que eu confirmar. Se eu escolher os faisões, execute o percurso abaixo.

1. Quero encontrar um bando de 3 a 5 faisões no chão dos Campos das Tocas durante o dia. Antes de programar a arte final, mostre uma prancha HTML com o faisão no tamanho da partida e ampliado. Quero ver o sentinela com o pescoço erguido, a corrida, a decolagem e a diferença visual entre o faisão no chão e os pássaros ambientais que cruzam o céu. Inclua a proposta do Faisão Cauda-de-Fogo e diga como abrir a prancha no Windows.

2. Faça o encontro funcionar pelo percurso normal. Se eu parar a certa distância, consigo observar o bando. Quando o sentinela me perceber, ele ergue o pescoço, os outros correm dois passos e levantam voo para as árvores. Quero perceber esse intervalo olhando os corpos. O faisão no chão aceita foco com Espaço e mostra nome e nível. Os bandos altos continuam ambientando o céu. Confira que o foco se encerra corretamente quando a ave sai do alcance.

3. Use o que já existe na Planície: horário, habitats por semente, vegetação reativa, rastreamento, caça, carcaça e bolsa. Ao conseguir uma caça, quero recolher Penas e Carne de Ave uma vez por carcaça. Registre em dados o que eu puder ajustar, como tamanho do grupo, distância de alerta, duração da corrida e elegibilidade da variante. Explique qual é a unidade do sorteio do raro e preserve o resultado ao sair do bloco, meditar e continuar. A venda das penas fica vinculada à futura vila.

4. Quero conseguir modificar o faisão tão facilmente quanto modifiquei minha túnica. Organize desenho, comportamento e dados conforme docs/elementos/PADRAO.md. Na Inspeção, mostre os estados e indique os caminhos reais para editar penacho, asas, sombra e tempo de fuga. Verifique o estado atual de /create mob: se ele ainda gerar só ficha, diga isso com precisão. Para esta entrega, o faisão precisa aparecer, reagir e ser testável na campanha.

5. Teste nas sementes 20261126 e 777, com saves isolados e a jornada antiga. Confira grupo e habitat, ordem sentinela → corrida → voo, ave focável no chão, bando distante fora do foco, coleta única e persistência da variante. Para o raro, use um teste determinístico e documente como vê-lo na Inspeção. Grave um vídeo curto do viewport em que eu consiga ver o bando antes de ele perceber o jogador e acompanhar a fuga inteira.

6. Inclua os testes no Painel e no script de janela. Rode os testes específicos durante o desenvolvimento e a bateria completa uma vez ao final. No relatório, separe verificações aprovadas, códigos de saída e repetições. As instabilidades antigas do coelho e das técnicas seladas já estão documentadas na T18; se aparecerem, identifique a fase e a semente.

Feche conforme o CLAUDE.md e o /subir-git. Atualize o índice marcando somente a subentrega concluída. Me passe o commit, o relatório, o vídeo, os arquivos que posso editar e um roteiro curto para encontrar o bando pelo Painel → Jogar. Deixe as perguntas sobre lobos, chefes e inimigos humanos para as respectivas entregas.
```

**Respostas durante a sessão:**
1. Ordem: "T08a — Faisões".
2. Árvores aprovadas: "Colocar no mundo".
3. Pacote Atlas-Rochas-e-Fauna: "Tudo no mapa de testes".
4. Prancha do faisão: "Aprovado, cor A vinho-brasa".
