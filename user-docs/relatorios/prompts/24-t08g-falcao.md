# Pedido 24 — T08g: Falcão-de-Vento e Falcão Asas-de-Nuvem

*Enviado em 2026-11-30. Resumo fiel do pedido do criador, item por item. Relatório: [2026-11-30-t08g-falcao.md](../2026-11-30-t08g-falcao.md).*

**0.** Confirma a opção B para os lobos à noite (existem de dia e ficam mais agressivos à noite).

**1. Trabalho:**
- partir da `origin/main` com a T08f; worktree temporária apagada após o push; preservar as edições locais;
- ler a ficha do falcão e os padrões;
- não criar nem executar testes, não abrir o jogo, não gravar vídeos; compilar ao final;
- prancha das definições de arte.

**2. Habitat e voo:**
- territórios de caça em áreas abertas, perto dos Campos das Tocas ou das bordas das clareiras, estáveis por semente e sem
  conflitar com o Bosque do Orvalho nem com a Encosta;
- voo circular alto com uma sombra nítida que acompanha a altura e a trajetória;
- ao avistar um coelho, um filhote de cervo desprotegido ou o jogador em área aberta: um guincho com o `!` vermelho e um
  voo rasante.

**3. Combate:**
- no alto, não é atingível por golpes do chão;
- depois do rasante, uma janela de recuperação ao abrir as asas para subir, para contra-atacar ou usar o Disparo de Ki (K);
- compatível com foco, contato, empurrão leve e assistência.

**4. Asas-de-Nuvem:** 1% por território, um sorteio, identidade persistente; plumagem branco-azulada com rastro de vento;
Pluma Leve.

**5. Materiais e rastros:**
- Penas de Voo (melhores que as de faisão), Garras e Carne de Ave, ligados a Esfolar e Preparo, e na bolsa como obter cada
  um;
- penas caídas e marcas de garra onde houve rasante, examináveis com Rastreamento;
- persistência.

**6. Arte:**
- `FalcaoArt.cs` e `plains_falcao.json` editáveis: corpo, envergadura (planando e no mergulho), cauda, bico, garras,
  sombra, cores e rastro, altura, raio, aviso, rasante e janela;
- prancha com os dois falcões nas poses e uma cena com a sombra e o protagonista;
- Inspeção F → 9; um Asas-de-Nuvem no Mapa de testes.

**7. Fechamento:**
- design, guia, relatório e índice;
- escrever: "Implementado e compilado. Testes aguardam solicitação do criador.";
- commits e push na `main`;
- entregar: os links, o caminho a pé até um território na semente 20261126, a tabela de arquivos e a próxima tarefa (T09).
