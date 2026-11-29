# Pedido 21 — T08d: Raposa Ruiva, caça ao coelho e reação do ambiente

*Enviado em 2026-11-30. Texto integral do criador. Relatório: [2026-11-30-t08d-raposa.md](../2026-11-30-t08d-raposa.md).*

**Respostas às decisões (uma por vez):**
1. Materiais: "Pele de raposa, carne de raposa, dentes e cauda — segue ideia do primeiro e do 2 — Esfolar vai ter níveis
   futuramente: quanto maior o nível maior a qualidade."
2. Variante rara: **Raposa Prateada, 5% por indivíduo**.

```text
SpiritOfMurin — T08d: Raposa Ruiva, caça ao coelho e reação do ambiente

1. Regra de trabalho a partir de agora

Quero usar esta rodada para criar conteúdo. Sou eu quem vai dizer quando é hora de testar. Essa regra substitui o Protocolo Exclusivo automático das entregas anteriores. Tanto o Exclusivo quanto o Total ficam disponíveis para quando eu pedir expressamente.

Registre essa mudança no CLAUDE.md e no fluxo /subir-git, onde hoje houver instrução de executar testes automaticamente. Nesta entrega, não crie nem execute testes, fases de QA, baterias, repetições ou percursos automáticos. Também não abra o jogo para conferir o resultado nem grave vídeo de validação. Preserve os testes e os botões que já existem para eu poder usá-los depois. Continue fazendo commits e push. No relatório, basta registrar "Implementado. Testes aguardam solicitação do criador."

2. Escopo e pasta de trabalho

Implemente a T08d inteira: a Raposa Ruiva como animal da Planície, sua relação com o jogador, a caça ao Coelho de Campo e as reações visíveis no ambiente. Deixe os cervos da T08e para a próxima entrega.

Reutilize D:\Progr\SpiritOfMurin-t08 se esse worktree estiver livre e parta da origin/main que contém a T08c. Minha pasta de edição e jogo é D:\Progr\SpiritOfMurin. Preserve minhas mudanças manuais, inclusive os desenhos de animais, árvores e rochas. Consulte a ficha da T08, o padrão de elementos e o código atual do coelho antes de criar a raposa.

3. O encontro que quero ter na campanha

Quero caminhar pelos Campos das Tocas ao amanhecer, ver a ponta de uma cauda entre dois arbustos e perceber que tem uma raposa observando alguma coisa. Se eu parar, quero conseguir acompanhar a cena de longe. Primeiro ela escuta, depois se orienta para um coelho que está de fato ali e começa a se aproximar. Quero poder escolher entre ficar quieto para ver a caça, chegar perto com Shift ou correr até ela e espantá-la.

Use a borda entre o campo aberto, as tocas e os arbustos como habitat. Dê à raposa atividade ao amanhecer e ao entardecer, conforme a ficha. Deixe em dados a frequência, o limite de indivíduos próximos, o nível e os horários. A aparição deve respeitar a semente e a geração em blocos. Quero que encontrar uma raposa seja um acontecimento e que os coelhos da área inicial continuem fazendo parte da jornada.

4. Comportamento da raposa

Dê movimentos reconhecíveis a cada momento:

- Em repouso, ela pode sentar, enrolar a cauda junto das patas e virar as orelhas para um ruído.
- Ao notar um coelho, ela se levanta, baixa o corpo e passa a andar devagar. O focinho e as orelhas indicam qual presa chamou sua atenção.
- Quando decide perseguir, ela estica o corpo e usa a cauda para marcar as mudanças de direção. Ela deve contornar troncos e pedras e atravessar os arbustos que já permitem passagem.
- Ao perceber o jogador de longe, ela para e observa. Se ele continuar se aproximando, ela baixa a cauda e foge em zigue-zague para uma cobertura próxima. A raposa ruiva comum evita combate com o jogador.
- Quando perde a presa, pode farejar a última posição percebida por um breve momento e depois voltar ao seu território. Deixe em dados quando ela desiste. Quero que seja possível despistá-la.

Aproveite os modos de movimento e os ruídos que já existem para o jogador. Andar quieto com Shift deve permitir uma aproximação mais cuidadosa. A raposa também precisa perceber o coelho quando o jogador está completamente parado.

5. Caça entre dois animais reais

A raposa escolhe um Coelho de Campo presente no mundo. Use a posição, a toca e o comportamento reais desse indivíduo. A aproximação da raposa deve chegar ao sistema de percepção do coelho, para que ele possa erguer as orelhas, disparar e tentar alcançar a toca como já faz durante a partida.

Quero três desfechos possíveis:

- O coelho chega primeiro. Ele mergulha na toca, a raposa freia perto da entrada, fareja e acaba desistindo.
- A raposa alcança o coelho em campo aberto. A captura ocorre no contato e resolve o destino daquele coelho uma única vez.
- Eu interrompo a perseguição. Se eu assustar a raposa antes da captura, ela foge de mim e o coelho pode aproveitar para escapar.

Se houver mais de um coelho, mantenha a escolha de presa compreensível durante a perseguição. Se a presa entrar na toca, morrer, sair de alcance ou ficar inacessível, encerre a perseguição de forma coerente. Preserve o resultado ao atravessar a borda de um bloco. Se houver carcaça ou materiais, um único animal deve gerar uma única oportunidade de coleta.

6. O que a paisagem conta ao jogador

Faça os arbustos reagirem na ordem e na direção em que os animais realmente os atravessarem. Quero conseguir ver uma moita se mexer com o coelho e, um instante depois, a mesma moita abrir de novo com a passagem da raposa. Isso deve continuar legível quando o vento estiver soprando.

Integre as pegadas ao Rastreamento da T07. Diferencie a pata da raposa das marcas do coelho. Os rastros devem acompanhar o trajeto real, inclusive quando os dois mudarem de direção ou se separarem. Ao examinar uma pegada com E, use o grau de Rastreamento existente para revelar a informação correspondente. Se houver uma erva ao lado, preserve a escolha pela roda do mouse da T06.

Use o foco, o nome, o nível e os ícones conforme as convenções atuais da fauna. Respeite na bolsa, no mapa e no minimapa as regras de descoberta que já estiverem em vigor para essa espécie.

7. Arte da raposa e autonomia para eu editar

Quero a raposa desenhada por código no mesmo estilo do jogo. A silhueta deve funcionar no tamanho real: focinho estreito, orelhas triangulares, patas escuras e cauda ruiva volumosa com ponta clara. Quando ela se esconder parcialmente no capim, a cauda e as orelhas ainda devem denunciar sua presença.

Prepare uma prancha HTML de criação em user-docs/relatorios/ com a raposa ao lado do coelho e de um arbusto, na escala da partida e ampliada. Mostre as poses que mais mudam a leitura: sentada, farejando, espreitando, correndo e freando diante da toca. A prancha serve para eu escolher e editar o visual; pode ser feita diretamente a partir das definições de arte, sem executar o jogo.

Siga docs/elementos/PADRAO.md. Separe a arte, o comportamento e os dados. Quero encontrar com facilidade:
- onde alongar o focinho ou engrossar a cauda;
- onde mudar a pelagem, a ponta da cauda e as patas;
- onde ajustar a distância de percepção do jogador e do coelho;
- onde mudar a velocidade de aproximação, perseguição e fuga;
- onde ajustar território, horários e tempo de desistência.

As decisões ainda abertas são os materiais e a possível variante rara. Apresente essas escolhas de forma curta, uma por vez. Enquanto eu decido, avance na raposa comum e nas partes que independem da resposta. Registre o que eu aprovar na ficha da espécie.

8. Inspeção, mapa e entrega

Acrescente a raposa à Inspeção para que EU possa alternar as poses e mexer nos valores depois. No Mapa de Testes que já existe, coloque uma toca, um coelho, uma raposa e arbustos com espaço suficiente para eu observar a perseguição ou interferir nela. Preserve o personagem de nível 100 com todas as técnicas. O pedido aqui é montar o encontro no mapa para meu uso posterior.

Na campanha, deixe um caminho natural para encontrar a espécie. Ao terminar, me diga de onde sair, para que lado andar e em qual período do dia procurar.

Atualize a T08d, o índice de tarefas e um relatório curto com o que foi implementado, as decisões artísticas, os caminhos dos arquivos editáveis e a situação da validação. Feche com commits e push pelo /subir-git seguindo a nova regra. Me entregue o link do commit, da prancha e do relatório. Deixe a T08e, dos cervos em manada, indicada como próxima tarefa. Eu aviso quando quiser iniciar a rodada de testes.
```
