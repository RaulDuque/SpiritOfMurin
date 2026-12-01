# Lag, espaçamento dos animais, água, nado e vento nas árvores (2026-12-01)

Pedido do criador: o jogo estava muito lento nas áreas cheias, as criaturas se juntavam em áreas lotadas, a água parecia
parada (tanto a superfície quanto o nado) e as árvores novas não tinham vento.

**Testes:** implementado. Testes aguardam solicitação do criador. Só rodou `dotnet build` (0 erros, os 4 avisos antigos).

## 1. Lag: o que pesava e o que mudou

O lag não vinha da quantidade de criaturas em si. Vinha de três coisas que cresciam juntas com elas:

| Causa | Antes | Agora |
|---|---|---|
| Árvores dos pacotes do criador (salgueiros e pinheiros novos) | cada árvore pintava **milhares** de retângulos a cada quadro (uma faixa por pixel de cor) | cada camada vira uma textura uma vez; o quadro só desenha tiras dela (algumas dezenas por árvore). O desenho é o mesmo pixel a pixel |
| Listas de criaturas e elementos | cada arbusto, raposa, falcão, cervo, coelho etc. pedia ao Godot a lista do grupo a cada quadro (`GetNodesInGroup`, que copia tudo para o C#). Com centenas de arbustos × dezenas de animais isso era o grosso do custo | a lista é montada uma vez por passo e compartilhada (`src/World/GroupCache.cs`) |
| Redesenho fora da tela | os blocos carregados vão bem além da tela (raio 2) e tudo se redesenhava mesmo longe da vista | árvores, arbustos, animais e capim alto só se redesenham na vista mais uma margem (`src/World/ScreenCull.cs`). O capim alto também junta os pixels de cada folha em retângulos maiores |

O que **não** mudou: a IA dos animais continua rodando em todos os blocos carregados (eles seguem vivendo fora da tela).

## 2. Espaçamento variado dos animais

Coelhos (tocas), javalis, bandos de faisões, víboras, tartarugas e gafanhotos agora têm cada um **um raio sorteado** entre
`animal_spacing_min_tiles` (2) e `animal_spacing_max_tiles` (5) ladrilhos, em `assets/data/plains/plains_worldgen.json`.
Um animal só nasce se nenhum outro de prioridade maior estiver dentro do seu raio. Como os raios variam, há vazios e
grupos esparsos, sem manchas lotadas. Raposas, falcões, o bosque dos cervos e a encosta dos lobos continuam com as regras
próprias. `animal_spacing_max_tiles: 0` desliga a regra.

Atenção: numa semente já jogada, alguns animais que existiam somem (o ladrilho fica vazio). Lugares garantidos do início
não mudam.

## 3. Água e nado

- **Superfície:** o lago ganhou cristas de onda que crescem, brilham e somem (mais com a rajada de vento) e faixas
  escuras lentas que cruzam a água funda; o riacho ganhou mais linhas de correnteza, cada uma no seu ritmo, nascendo e
  sumindo. A superfície redesenha 20 vezes por segundo (antes 15).
- **Entrar e sair da água funda:** respingos e um anel grande; o corpo afunda e volta (0,5 s).
- **Nadando:** balanço mais rápido, braçadas alternadas saindo da água à frente, esteira em V atrás, um anel e respingos a
  cada braçada. **Parado na água:** as mãos remam sob a superfície e anéis pequenos de tempos em tempos.
- Números em `assets/data/plains/plains_ambient.json` → `water_fx`: `lake_waves`, `creek_streaks`, `troughs`,
  `surface_fps`, `enter_splash_drops`, `enter_ripple_size`, `swim_idle_ripple`, `swim_stroke`.

## 4. Vento nas árvores novas

As árvores dos pacotes (`SalgueiroBosqueArt`, `PinheiroBosqueArt` e as dez de `ArvoreDoBosqueDezArt`) agora têm:
balanço lento por camada (cada árvore na sua fase), a rajada do clima da Planície e um tremor que corre pelas folhas e
pelos fios do salgueiro. Os fios do salgueiro soltam mais embaixo; as copas dos pinheiros mexem mais no alto; o tronco
fica parado. Em cada árvore (`look` do JSON), `"sway"` (padrão 1,4) e `"flutter"` (padrão 0,7) mudam a força.

## 5. O Pinheiro dos Dois Cumes separado em duas árvores

O Dois Cumes (`pinheiro_dois_cumes`), que aparece no Bosque do Orvalho, era um desenho com dois troncos num só elemento.
Agora o mesmo desenho e o mesmo código dão duas árvores independentes, cada uma centrada no próprio pé, com sombra, altura
e corte próprios:

| id novo | nome | `look.parte` | toras |
|---|---|---|---|
| `pinheiro_cume_baixo` | Pinheiro do Cume Baixo | 1 (o tronco baixo e a copa dele) | 1–2 |
| `pinheiro_cume_alto` | Pinheiro do Cume Alto | 2 (o tronco alto e a copa dele) | 2–3 |

Cada uma tem 60% do peso antigo em cada habitat (juntas aparecem um pouco mais que o Dois Cumes, por serem menores). O
`pinheiro_dois_cumes` continua existindo (um id publicado não muda), mas agora só no mapa de testes (`so_teste`).
Em `ArvoreDoBosqueArt.cs`, `look.parte` divide o desenho em cada camada de tronco (`Movimento = 0`) e serve para
qualquer desenho com vários troncos. Nos lugares já gerados, onde havia o Dois Cumes, agora há uma das duas árvores.

## Arquivos

- Desempenho: `src/World/GroupCache.cs`, `src/World/ScreenCull.cs`, `src/Elements/WorldElement.cs`, `src/Plains/Ambient.cs`,
  as criaturas em `src/Creatures/`, `src/Plains/PlainsGame*.cs`, `src/Plains/PlainsWorld.cs`.
- Árvores: `src/Elements/Flora/BosqueDesenho.cs` (novo), `ArvoreDoBosqueArt.cs`, `ArvoreDoBosqueDezArt.cs`.
- Espaçamento: `src/Plains/PlainsGenerator.cs`, `src/Plains/PlainsGenSettings.cs`, `plains_worldgen.json`.
- Água e nado: `src/Plains/WaterFx.cs`, `src/Plains/PlainsGame.Water.cs`, `src/Player/Player.cs`, `plains_ambient.json`.

## O que conferir quando for testar

1. Andar pelo bosque e pelos campos de arbustos: a fluidez.
2. Testes de geração com contagem fixa de animais por semente podem precisar de ajuste (a regra de espaçamento muda
   quantos animais nascem).
3. As conferências de arbusto (`MaxBend`) e de capim só funcionam com o elemento na tela, porque fora dela ele não anima.
