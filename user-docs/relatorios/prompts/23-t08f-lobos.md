# Pedido 23 — T08f: Lobos em alcateia, Lobo Alfa e Alfa Carmesim (e as decisões pendentes)

*Enviado em 2026-11-30. Resumo fiel do pedido do criador, item por item. Relatório: [2026-11-30-t08f-lobos.md](../2026-11-30-t08f-lobos.md).*

**0. Decisões fechadas antes da T08f**
1. Descoberta do Cervo de Cristal (T08e): **opção A**. Ao chegar perto dele pela primeira vez, ganha uma página no Livro e
   uma XP pequena, uma única vez por jornada.
2. Da revisão (incluir agora ou deixar limpo na T08):
   - um `!` vermelho curto sobre os animais agressivos antes da investida;
   - um leve empurrão no animal ao acertar um corte;
   - ossos e tendões no Preparo de Caça para agulhas de costura e futuros arcos curtos.

**1. Trabalho e regra de tempo:**
- partir da `origin/main` com a T08e e preservar as edições locais; usar uma worktree temporária e apagá-la após o push;
- ler a ficha dos lobos, os padrões da fauna e a ligação com os cervos;
- não criar nem executar testes, não abrir o jogo, não gravar vídeos; compilar ao final;
- preparar a prancha das definições de arte.

**2. Habitat:**
- o território dos lobos na Planície gerada por semente (por exemplo, Clareira das Pedras ou Encosta Cinzenta), afastado da
  fogueira;
- preservar o Bosque do Orvalho, o lamaçal, as tocas e os marcos;
- posição estável por semente e compatível com jornadas antigas;
- sinais na entrada: ossadas, marcas de garras e rastros frescos;
- no relatório, o caminho a pé desde a fogueira na semente 20261126.

**3. Ecologia:**
- alcateias de 5 a 9: 1 Alfa, maior, e 4 a 8 comuns, negros/carvão ou cinza-prateados/brancos; dados em `plains_lobo.json`;
- calmos: descansam, patrulham, farejam; com Shift dá para observar de longe;
- perto dos cervos, cercam a manada enquanto os machos defendem a retirada.

**4. Combate:**
- cerco coordenado com flancos, avanços curtos e recuos;
- o Alfa uiva para coordenar, lidera as investidas mais pesadas e recua por último;
- `!` vermelho e postura baixa antes do bote, para desviar ou aparar;
- contato, foco, dano e assistência pelas regras atuais.

**5. Alfa Carmesim:**
- chance rara por alcateia, um sorteio por grupo, identidade persistente;
- pigmentos e listras carmesim e olhos intensos;
- mais agressivo e resistente;
- Presa Sangrenta e Couro Rúnico (com Esfolar adequado).

**6. Materiais e rastros:**
- Carne de Lobo, Couro Resistente (Esfolar), Presas, e na bolsa como obter cada um;
- pegadas menores nos comuns e maiores e mais fundas no Alfa; o padrão de cerco lido pelo Rastreamento;
- persistência entre blocos e ao recarregar.

**7. Arte e edição:**
- código e JSON fáceis de editar: corpo, focinho, orelhas, cauda e cores do comum; escala, ombros e postura do Alfa; manchas
  do Carmesim; tamanho da alcateia, raio de cerco, tempo de bote, limiar de recuo;
- prancha HTML com os quatro visuais e uma cena no território com o protagonista;
- poses na Inspeção (o pedido dizia F → 7, que já é a dos cervos; ficou F → 8);
- uma alcateia com o Alfa Carmesim no Mapa de testes.

**8. Fechamento:**
- atualizar o design, o guia de edição, o relatório e o índice de tarefas;
- escrever: "Implementado e compilado. Testes aguardam solicitação do criador.";
- commits e push na `main`;
- entregar: os links, o caminho até a alcateia, a tabela de arquivos e a próxima tarefa sugerida (T08g ou T09).
