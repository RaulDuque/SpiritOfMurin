# Plano de expansão do Cais da Lanterna

O Cais continua integrado à Planície. A expansão começa pelo espaço entre as casas e pelo percurso até as portas. Em entregas seguintes entram animais domésticos, uma peixaria acompanhada de Tomé e moradores que voltam para casa no fim do dia. A [estrutura da Planície](../docs/architecture/planicie-modulos.md) mostra onde editar cada parte.

## 1. Planta, distâncias e circulação

**Início.** Faça uma prancha na escala do jogo mostrando a planta hoje e a nova planta. A cerca atual mede 16 × 17 ladrilhos. As duas casas do sul têm só 14 px entre as paredes. Teste uma faixa livre de 48–64 px e marque as portas, os beirais e os obstáculos na prancha. Use o lado de terra para o espaço do curral. Mantenha claros os eixos do portão ao píer e da praça às residências.

**Implementação.** Ajuste os dados em `assets/data/plains/plains_vilarejo.json`, a colocação em `src/Plains/PlainsGenerator.Village.cs`, a montagem em `PlainsGame.Village.Layout.cs` e as ruas em `PlainsGame.Village.Paths.cs`. Use posições de portas e largura de circulação para conectar os ramais. Trate os limites da vila e a margem como restrições explícitas. Para jornadas com Cais já gravado, avalie a expansão a partir do portão existente antes de mudar a área ocupada. Proteja terrenos explorados e elementos modificados. Registre como a versão menor se comporta se não houver espaço para ampliar.

**Aceitação.** Caminhar do portão a cada porta, ao poço, à oficina e ao píer. Verificar as duas portas do sul a pé, depois de sair de um interior. Conferir a vila em pelo menos duas sementes e em uma jornada de teste que já conhecia o Cais.

## 2. Curral e galinheiro

**Início.** Mostre dois espaços servidos por um mesmo caminho. Sugestão de primeira rodada com porcos e vacas no curral, galinhas no galinheiro, e coelhos em cercado baixo. Faisão e javali são opções para outro cercado ou para o entorno, conforme a direção da fauna. O jogo já tem arte e comportamento de javali, faisão e coelho. Confirme quais espécies o criador quer ver na primeira rodada.

**Implementação.** Use a skill `create` para espécies novas e siga `docs/elementos/PADRAO.md`. Cada espécie tem arte, dados e prévia próprios. Use uma rotina simples de pastar, circular e repousar dentro do cercado. Reaproveite as famílias existentes quando fizer sentido. Ligue o portão do curral à planta e defina a interação e o comportamento ao reabrir um save antes de expandir a mecânica. Para a primeira versão, sugiro animais domésticos como ambientação, sem adicionar criação, reprodução ou economia de ração.

**Aceitação.** Verificar silhueta na escala de jogo, cercas e portões, movimento sem escapar do recinto e ausência de duplicatas ao sair da região e voltar. Conferir que o personagem consegue circular pelas áreas públicas.

## 3. Peixaria no cais

**Início.** Mostre o balcão perto do píer e defina o que a pessoa compra e vende. Sugestão inicial de peixe fresco e peixe seco, com estoque pequeno. Tomé continua pescando, e a banca tem um comerciante com rotina própria.

**Implementação.** Reaproveite as transações do módulo `PlainsGame.Village.Trade.cs`. Modele catálogo, preços e horários em dados. Dê à peixaria um identificador próprio para estoque e reposição. Caso os peixes virem itens novos, crie os dados e ícones pela skill `create`. Confirme como o peixe chega à banca e como o jogador o obtém antes de ligar a loja a uma mecânica de pesca.

**Aceitação.** Abrir e fechar no horário correto. Conferir compra com saldo suficiente e insuficiente, item entregue, estoque, reposição e persistência ao salvar e continuar. Tomé pesca com o anzol no canal e o tablado permanece caminhável.

## 4. Moradores em casa à noite

**Início.** Atribua residência a Lumi, Brasa, Tomé e ao comerciante de peixe. Mostre onde cada um trabalha, a casa associada e o período em que fica lá. Escolha a regra para entrar em casa quando já for tarde.

**Implementação.** Use IDs estáveis para moradores e residências. O módulo `PlainsGame.Village.Routine.cs` calcula se a pessoa está trabalhando ou em casa, e `PlainsGame.VillageMap.cs` monta o interior ao abrir a porta correta. Reaproveite o diálogo, com falas diferentes em casa. O mesmo morador deve existir em uma posição de cada vez. O relógio da jornada determina a posição após carregar o jogo.

**Aceitação.** Achar cada pessoa no trabalho de dia e dentro da residência correta à noite. Verificar mudança de horário com o personagem dentro de casa, ausência de duplicatas e retorno à mesma porta ao sair.

## Ordem e fechamento

1. Aprovar a planta e o tratamento de jornadas antigas.
2. Implementar espaço e circulação e verificar na prévia do Cais.
3. Entregar o primeiro curral e ajustar a escala da fauna.
4. Abrir a peixaria com um catálogo curto.
5. Ligar as casas à rotina noturna e testar a jornada completa.

Em cada etapa, apresentar rascunho e caminhos antes de editar conforme `AGENTS.md`. Preservar as artes do [registro de aparência aprovada](../docs/elementos/APARENCIA-APROVADA.md). Registrar compilação, teste solicitado, semente e o que ainda depende de avaliação do criador.



## Relatório de implementação

- **Planta.** Estrada de blocos de 38,5 px com curva própria, quatro acessos residenciais, caminhos para barraca, oficina e poço. Vão de 58 px entre paredes das casas do sul. A altura da cerca de jornadas novas passa a ser registrada ao salvar. A planta compacta continua disponível para jornadas antigas.
- **Animais.** Dois cercados com vacas, porcos, javali, galinhas, coelhos e faisão. O movimento é de ambientação e fica limitado ao recinto. A montagem pertence a `PlainsGame.Village.Pens.cs`.
- **Peixaria.** Mei vende peixe fresco e seco das 7h às 18h. Reposição ao amanhecer, com estoque gravado por ID de item. O peixe seco recupera 14 de Vigor.
- **Residências.** As casas foram atribuídas a Brasa, Tomé, Lumi e Mei. O horário determina a presença do morador dentro de casa e no local de trabalho. Os interiores usam a mesma planta residencial.
- **Verificação.** A compilação passou com quatro avisos preexistentes e zero erros. O Godot verificou nas sementes 20261126 e 89162 a vila no mapa da Planície, a curva de 38,5 px, as quatro residências com moradores à noite e o retorno de cada interior à sua entrada. A peixaria passou nos testes de cobrança, estoque máximo, fechamento e reposição. Permanecem a avaliação visual, o percurso a pé e o teste de gravar e recarregar o estoque.
