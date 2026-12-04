# Atelier 02: objetos reconhecíveis e paisagem com profundidade

*Entrega de 2026-12-03, feita numa cópia separada da main (`D:/Progr/SpiritOfMurin-atelier02`, branch
`atelier/objetos-paisagem`). A pasta principal não foi tocada. Prancha:
[2026-12-03-atelier02-prancha.html](2026-12-03-atelier02-prancha.html), para abrir no navegador.*

## 1. Itens que se reconhecem pelo desenho

**O que compartilhava desenho antes:**
- As carnes cruas e assadas de cada espécie tinham a mesma forma e só mudavam de cor. Cervo, raposa e lobo eram o mesmo
  retângulo.
- Coelho, raposa, prateada, cervo, lobo, rúnico e casca-de-ferro usavam o mesmo couro esticado.
- Chá e infusão eram a mesma xícara.
- Raiz, casca e broto eram barras marrons parecidas.

**Agora cada espécie tem um corte próprio:**

| Espécie | Corte |
|---|---|
| Coelho | lombo com fibra |
| Javali | bisteca com osso e borda de gordura |
| Faisão | coxa com osso |
| Tartaruga | cunha sob a pele escamada |
| Raposa | costela |
| Cervo | pernil com junta |
| Lobo | naco com tendão |

**Cru e assado:**
- **Cru:** contorno do corte, fibra e gordura branca.
- **Assado:** a peça encolhe e arredonda, aparece mais osso onde a carne recuou, e a crosta escura tem brilho e gordura
  dourada.

**Peles e couros:**
- Todas mostram a **dobra**, com uma linha clara na borda, e o **avesso** claro.
- As peles com pelo têm as abas das patas e a dobra embaixo à esquerda.
- Os couros grossos têm o canto chanfrado e a espessura visível.
- O grau muda o desenho, não só a cor: a rasgada tem furo, borda mordida e uma pata perdida; a fina tem todas as abas e
  brilho.

**Raízes e preparos:**
- A Raiz Amarga fica em pé, bifurcada e com o miolo amarelo. A casca é um rolo e o broto, um cone de bainhas.
- O caldo vai numa **tigela larga**, o chá numa **xícara pequena** e a infusão num **frasco lacrado**.

**Na prancha:**
- Cada família tem uma faixa sem legenda e, embaixo, os nomes, que só aparecem quando você clica em "mostrar nomes".
- Tudo aparece no tamanho da bolsa (2 px de tela por pixel do desenho) e no da barra de atalhos (1 px).
- Há também uma bolsa com quantidade e atalho nos cantos, a barra de atalhos e o antes e depois dos itens que já eram grade.
- A conferência confirmou que **nenhum pixel fica sob as etiquetas** de quantidade (largura de "12") ou de atalho.

**Preservado:** os minerais que você desenhou e todos os IDs, receitas e dados.

## 2. Entrada da Gruta do Eco

**O afloramento:**
- O afloramento agora é natural. A pedra da esquerda é a mais alta, a do meio apoia sobre a abertura e a da direita é a
  mais baixa.
- Duas fraturas passam de uma pedra à outra. Há raízes descendo para as fendas e musgo nas frestas perto do chão.
- A abertura é irregular e mais alta do lado alto.

**A soleira:**
- A soleira é de terra gasta e livre, sem as lajes retas de antes.
- Uma faixa pequena de cascalho conduz até ela e rareia ao longo da trilha.

**Mantido:** a pedra clara com a faixa ocre continua de referência de longe. A pedra lavrada fica reservada à masmorra.

**Onde vale:** a mesma arte serve à campanha (`CaveMouthNode`, criado por `PlainsWorld` para cada boca, com a Gruta do Eco
entre elas) e ao Mapa de testes.

**Conferido no código** (a prancha repete a conferência):
- O nó fica em `CaveMouth.Threshold` (o centro da base do tile).
- O E responde a até `InteractRadius + 10` px dessa origem (`PlainsGame.Interactables`).
- A abertura foi desenhada centrada nessa origem.
- O recesso da colisão (|x| < 16, de y 0 a −22) cabe dentro da abertura desenhada.
- Nenhum polígono se cruza.
- As constantes que formam a colisão não mudaram.

## 3. Rochas, luz e profundidade

**A pedra grande:**
- Ganhou face superior, face lateral com um flanco iluminado e outro na sombra, e base escura.
- O perfil varia: **exposta** (alta, com estratos e o pé recuado), **enterrada** (baixa, com a relva subindo pelo pé) e
  **fraturada** (uma fratura do topo à base, com lascas).

**A luz:**
- A direção da luz é a que o jogo já calculava (o relógio e as fogueiras), agora num só lugar, `SceneLight`.
- O lado iluminado segue o sol de dia e a fogueira à noite, e esquenta perto do fogo.

**As sombras:**
- A **sombra de contato** fica colada ao pé, sempre.
- A **projetada** gira com o sol, foge da fogueira, sai da largura toda da base da pedra e fica mais fraca na chuva.
- Ela continua na camada −6, abaixo das pistas (−5), das travessias e escavações (−4) e de tudo o que fica em pé. Por isso
  nunca cobre uma pista, uma rachadura de mineração ou um aviso de golpe.

**Rachaduras de mineração:** traço escuro com lábio claro do lado da luz, mais largo quando a pedra está para ceder.

## 4. Travessias que dá para avaliar olhando

**Vala (32 px):**
- Chão de terra entre duas paredes internas.
- Os **dois apoios baixos** de cada margem ganharam contorno, face superior clara e gasta no meio, face lateral, sombra de
  contato e uma sombra curta que segue a luz.

**Escarpa (64 px):**
- A **face de pedra ao sul do alto** comunica a altura com estratos, escurece para o pé e projeta sombra na planície.
- Uma borda de rocha marca o lado do alto. O abismo escurece para o meio.
- A sombra do alto cai no vão do lado oposto à luz, sempre mais escura que o fundo.
- Um **pouso** de pedra clara em volta da segunda marca da Mestra mostra onde o passo pleno chega, a 7 px ou mais da borda.

**As bordas reais** do vão são desenhadas por último, exatamente sobre a colisão, por cima de qualquer sombra.

**Sem mudança:** colisões, distâncias, custo dos passos, 100/150 execuções, trava de reino, recompensa e
`plains_travessias.json`. O laboratório continua abrindo vazio, e a demonstração é a de sempre: **Cenário de teste →
Travessias dos passos**.

**Direção de arte:** a vala, a escarpa, a regra natural × lavrado e as duas sombras entraram no art bible, seção 6.6. A
versão anterior está em `design/art/historico/2026-12-03-art-bible-v6-antes-do-atelier02.md`.

## Arquivos de arte que você pode editar

| O quê | Arquivo |
|---|---|
| Carnes cruas e assadas (linhas e paletas por espécie) | `src/Elements/Itens/IconesCarneArt.cs` |
| Peles e couros: 6 moldes (forma e grau) e paletas por espécie | `src/Elements/Itens/IconesPeleArt.cs` |
| Raiz, casca, broto, caldo, chá e infusão | `src/Elements/Itens/IconesErvaArt.cs` |
| Formato das grades (cor com `*` = vapor sem contorno) | `src/Elements/Itens/IconeGrade.cs` |
| Entrada da gruta: `Faces`, `Linhas`, `Cascalho`, cores; marco ocre em `Marco` | `src/Elements/Rocks/BocaCavernaArt.cs` |
| Pedra grande: perfis, cinzas, terra e relva, rachaduras, tom do fogo | `src/Elements/Rocks/RochaArt.cs` |
| Vala, apoios, escarpa, face sul, pouso, bordas | `src/Elements/Rocks/TravessiaArt.cs` |
| Luz e sombras: alcance da fogueira, suavização na chuva, cores e força | `src/Plains/SceneLight.cs` |
| A prancha (gerar de novo depois de editar) | `python tools/pranchas/prancha_atelier02.py` |

## Conferido pela prancha × o que precisa ser visto em movimento

**Conferido pela prancha:**
- Silhueta e cor de cada ícone a 1× e 2×.
- Os cantos livres na bolsa.
- O antes e depois dos ícones que já eram grade.
- A entrada da gruta (antes e depois, 1× e 3×) com o recesso e o ponto de interação marcados.
- A validade dos polígonos.

As pedras e as travessias passaram por uma prévia minha fora do jogo (manhã e tarde) e não entram na prancha.

**Precisa ser visto no jogo, em movimento:**
- As pedras de manhã, ao meio-dia, de tarde, ao lado da fogueira e na chuva: a troca do flanco iluminado, a sombra projetada
  e o tom do fogo.
- As rachaduras durante a mineração.
- A gruta na escala da Planície, com o personagem entrando pela soleira.
- A vala e a escarpa em Cenário de teste → Travessias dos passos: os apoios, a altura da face sul, o pouso e as bordas com a
  sombra girando.
- Os ícones na bolsa real com a fonte do jogo.
- O custo de desenho das pedras com muitas na tela. Cada linha agora pinta faixas de cor em vez de pixels soltos.

## Testes

Implementado. Testes aguardam solicitação do criador. Nenhum protocolo foi rodado, e o jogo e o Painel não foram abertos.

Compilação final: `dotnet build` com **0 erros** na segunda tentativa. A primeira acusou um nome repetido em `TravessiaArt` (a cor e o método `Pouso`), já corrigido. Os 4 avisos estão em arquivos que esta entrega não toca (`Inspecao.cs`,
`InventarioCheck.cs`, `Player.cs`, `TechCheck.cs`). Houve uma compilação intermediária por engano no meio do trabalho, além
da final. Os itens para conferir estão em [testes-pendentes.md](../tasks/testes-pendentes.md), seção "Atelier 02".
