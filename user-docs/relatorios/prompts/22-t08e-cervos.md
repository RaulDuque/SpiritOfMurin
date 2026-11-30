# Pedido 22 — T08e: Bosque do Orvalho, cervos em manada e Cervo de Cristal (e a revisão de um prompt antigo)

*Enviado em 2026-11-30. Texto do criador. Relatório: [2026-11-30-t08e-cervos.md](../2026-11-30-t08e-cervos.md).
A primeira parte pede para revisar um prompt antigo de fauna e aproveitar o que for útil. A revisão está no relatório e em
`user-docs/tasks/README.md` → "Revisão do prompt antigo de fauna".*

## Parte 1 — revisar o prompt antigo

> pode ler e verificar o que já foi executado desse arquivo e adicionar o que falta; esse é um prompt antigo, só colocar o
> que for útil, se não for deixa para lá. […] acho que a maioria já está no jogo, mas é legal revisar.

O prompt antigo trazia:
- a tabela da fauna: cervos (7–13, 2–3 machos na retaguarda; Cervo de Cristal), lobos (5–9, Alfa; Alfa Carmesim),
  Gafanhoto-Lâmina (Louva-a-Deus Jade), Tartaruga de Riacho (Musgo-Antigo) e Falcão-de-Vento (Asas-de-Nuvem);
- as proficiências: Esfolar por graus até a Extração Espiritual, Colheita/Erboristeria, Sentido Selvagem/Rastreamento
  (pegadas; composição do grupo; variação de Ki de um raro) e Açougue/Preparo (cortes melhores, ossos e tendões);
- o ciclo da primeira área;
- o visual: bordas suaves no terreno, Y-Sort, água e folhagem reativas (respingos, ondulação, mais lento na água);
- o combate: "!" vermelho antes do ataque, faixa da investida, flash no desvio, hit-flash e empurrão, barra junto ao
  animal;
- a interface: fundo no rodapé de atalhos, ganhos flutuando sobre a cabeça, números iguais no HUD (6/12), botões "+" na
  ficha;
- a ecologia: seta na direção da pegada e o coelho fugindo para a toca.

## Parte 2 — T08e (texto integral)

```text
sobre o Pode começar a T08e do SpiritOfMurin — Bosque do Orvalho, cervos em manada e Cervo de Cristal. se ainda nao tiver
feito e pasta D:\Progr\SpiritOfMurin-t08 nao lebro porque ela foi feita mas pode pegar o que tiver de util dela e depois
apagar ela ela um codpio do game atual

Quero entrar no bosque durante o dia e encontrar uma manada espalhada pela relva. Se eu ficar quieto, consigo observar os
adultos pastando e os filhotes acompanhando as fêmeas. Se eu avançar de repente, quero ver os filhotes fugindo e entender,
pela posição dos machos, que eles ficaram para proteger a retirada. Quando o último filhote alcançar o grupo, os
defensores também devem recuar. Quero poder assistir a esse encontro inteiro sem precisar iniciar combate.

1. Trabalho e regra de tempo
Reutilize D:\Progr\SpiritOfMurin-t08 se estiver livre. Parta da origin/main que contém a T08d e preserve minhas edições em
D:\Progr\SpiritOfMurin. Leia a ficha dos cervos na T08, o padrão de elementos e os relatórios da fauna que forem
necessários para esta implementação. Desenvolva apenas a T08e. Os lobos ficam para a T08f.
A regra continua: eu decido quando testar. Nesta entrega, não crie nem execute testes, não rode protocolos, não abra o
jogo e não grave vídeos de validação. Compile ao final. Se a compilação apontar um erro, corrija e compile de novo. Pode
preparar a prancha diretamente das definições de arte.

2. Bosque do Orvalho
Crie o habitat dentro da Planície gerada por semente. Quero reconhecer sua entrada pela árvore antiga, pelas flores úmidas
e pelas clareiras de pastagem. Aproveite as árvores e a vegetação que já criei ou aprovei. Deixe espaço entre as copas
para eu conseguir enxergar os filhotes e acompanhar a retirada da manada.
Escolha o local de forma estável para cada semente. Preserve a clareira inicial, tocas, recursos já trabalhados e marcos
de missão. Em jornadas antigas, dê preferência a terreno compatível e livre para encaixar o bosque. Se a área prevista
estiver ocupada, procure outra posição adequada. No relatório, descreva um caminho para eu chegar a pé desde a fogueira e
diga quais sinais procurar.

3. Vida da manada
Crie grupos de 7 a 13 cervos no total, incluindo fêmeas, filhotes e 2 a 3 machos defensores. Use os níveis 4 a 6 da ficha
como referência e deixe composição, distâncias e tempos nos dados.
Dê a cada cervo uma atividade simples enquanto o grupo está calmo. Um abaixa o focinho para pastar, outro ergue a cabeça,
um filhote se atrasa e alcança a fêmea. Evite que todos levantem a cabeça ou troquem de direção no mesmo quadro. Permita
que o jogador se aproxime com Shift e observe mais de perto conforme as regras de percepção existentes.
Quando um membro perceber perigo, faça o alerta chegar aos vizinhos. As fêmeas procuram uma saída caminhável, os filhotes
acompanham e os defensores ocupam a retaguarda. Use o terreno real: troncos, pedras, margens e arbustos. Quero ver a
manada contornar um obstáculo e se reunir do outro lado, inclusive ao cruzar a borda entre blocos.

4. Machos defensores e combate
Um defensor se coloca entre o jogador e a manada, firma os cascos, abaixa a galhada e anuncia a investida. Outro protege a
passagem usada pelo grupo. Se houver um terceiro, ele cobre a retaguarda conforme houver espaço. Mostre pela postura qual
macho está prestes a avançar.
O defensor tem um motivo para lutar: ganhar tempo. Se eu sair do caminho ou mantiver distância, ele pode sustentar a
posição e depois recuar. Se eu insistir, quero poder ler o avanço, desviar e aproveitar a recuperação. Use contato, foco,
dano, efeitos e assistência conforme as regras existentes. Quando a manada ganhar distância suficiente, os sobreviventes
devem interromper a defesa e tentar alcançá-la. Deixe editáveis a distância de segurança, a duração do aviso e o momento
da retirada.

5. Cervo de Cristal
Use a regra da ficha: 1% por manada elegível. Faça um único sorteio para o grupo e, se der raro, escolha um adulto para
carregar a variante. Preserve a identidade do indivíduo ao sair da área, meditar, fechar e continuar. Uma manada grande
continua tendo a mesma chance de raro que uma pequena.
Quero identificar o Cervo de Cristal pela silhueta dos chifres translúcidos e pelo Ki suave dentro deles. Ao entardecer, dê
uma pista visual discreta que recompense quem parar para observar. A ficha sugere uma descoberta por chegar perto do raro.
Se ela for ganhar registro no Livro, experiência ou outro prêmio, apresente essa decisão para mim. Enquanto isso, avance
no desenho e no comportamento já definidos.

6. Rastros, caça e persistência
Use as pegadas da T07 e a reação dos arbustos da T08d. Um filhote deixa marcas menores. Um macho que sustenta a retaguarda
deixa marcas mais fundas e, ao virar para defender o grupo, sua trilha muda de direção. Com Rastreamento mais alto, quero
conseguir interpretar esse movimento pelo exame das pegadas.
Implemente Carne de Cervo, Couro Macio ligado a Esfolar e chifres nos adultos que têm galhada. O raro pode fornecer
Chifre de Cristal, um catalisador espiritual para uso futuro. Mostre na bolsa como obter cada material. Preserve o que já
foi retirado de cada carcaça e a identidade dos integrantes da manada ao carregar blocos vizinhos. Deixe a futura ligação
com os lobos registrada na tarefa deles.

7. Arte e edição manual
Organize desenho, comportamento e dados para eu poder mudar as coisas à mão. Quero localizar facilmente:
- o corpo da fêmea, as proporções e as manchas do filhote;
- o pescoço, as pernas e a galhada do macho;
- os chifres e as cores de Ki do Cervo de Cristal;
- o tamanho da manada, a quantidade de defensores e as distâncias de alerta e retirada;
- as árvores e a vegetação que identificam o Bosque do Orvalho.
Prepare uma prancha HTML com os quatro visuais no tamanho real da partida e ampliados. Mostre também uma composição no
bosque com o protagonista próximo: quero avaliar se o filhote continua visível sob a copa e se consigo identificar o
defensor à distância. Na Inspeção, disponibilize as poses de pastar, alerta, fuga, defesa e investida conforme o papel de
cada animal. No Mapa de Testes, monte uma manada para eu observar depois e disponibilize o Cervo de Cristal para edição
visual.

8. Fechamento
Atualize o design, o guia de edição, o relatório e o índice de tarefas. Registre a situação com precisão: "Implementado e
compilado. Testes aguardam solicitação do criador." Feche com commits e push conforme o CLAUDE.md.
Me entregue os links do commit, da prancha e do relatório, o caminho até o bosque na campanha e os arquivos em que posso
editar cada tipo de cervo. Deixe a T08f — lobos em alcateia, Alfa e Alfa Carmesim — como próxima tarefa.
```
