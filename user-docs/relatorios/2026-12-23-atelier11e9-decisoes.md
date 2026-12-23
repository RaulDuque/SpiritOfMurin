# Ateliê 11E.9 · Escamas, Olhares e Perspectiva

[Abrir a prancha](2026-12-23-atelier11e9-escamas-olhares.html) · [Relatório anterior e Inspeção Hidrográfica](2026-12-23-atelier11e8-hidrografia.md)

**Situação em 23/12/2026.** O criador aprovou os troncos e ramos dos arbustos e manteve o javali D (+35%). A frente das aves da 11E.8 foi reprovada. As víboras precisam de refinamento. A hidrografia v3 continua aguardando avaliação pessoal. O estudo abaixo fica restrito ao navegador.

## Como comparar

1. Selecione a família e a variante. A prancha começa pausada. Use **Ver** sob cada alternativa para levá-la à comparação. Os retratos das aves permanecem de frente para facilitar a decisão.
2. Confira primeiro o quadro fixo em **1×** com o Espadachim Negro B de 48 px. Depois use a lupa, o fundo neutro e a grade a partir de 4×. O quadro real mantém a escala com qualquer ajuste de zoom. As lupas começam em 6×. Use a rolagem nas ampliações grandes.
3. Para as víboras, experimente as curvas entre 75% e 125%, desligue as escamas e ligue as guias. Compare a volta interna, o estreitamento antes do crânio e as poses 09 a 13. Para as aves, compare as três fases congeladas do Sul, as oito vistas na mesma fase e a rotação com **Bando**.
4. **−1** e **+1** deslocam um quadro de 1/60 s. A barra tem 720 quadros. A estrela guarda família, variante, alternativa, pose e movimento. Os favoritos são locais ao navegador, sem vínculo com a jornada. Se o navegador bloquear o armazenamento local, valem durante a sessão.

## Escolhas para a próxima rodada

As recomendações são independentes. Pode misturar alternativas e indicar ajustes por variante.

| Nº | Escolha | Alternativas e consequências | Recomendação |
|---|---|---|---|
| 1 | Cabeça da Grama | A conserva o crânio anterior. B +15% mantém a discrição no capim. C +25% dá espaço à pupila e à mandíbula. D +35% domina mais a silhueta compacta. | **C** pela leitura em 1× sem encobrir a curva do pescoço. |
| 2 | Cabeça da Jade | A conserva a matriz antiga. B +15% favorece o perfil esguio. C +25% equilibra placa mineral e pescoço. D +35% reforça o caráter raro e pode ocultar parte da espiral. | **C** para deixar as escamas minerais diferenciarem a variante. D é a alternativa de maior imponência. |
| 3 | Falcão | A tem máscara compacta. B destaca a sobrancelha e a ponta do bico. C amplia o crânio e ocupa mais o peito. | **B** para distinguir o olhar da ave de rapina, inclusive no Asas-de-Nuvem. |
| 4 | Faisão | A reduz a gola visível. B separa a máscara vermelha da cabeça verde. C enfatiza a crista e aproxima a cabeça do dorso. | **B** para preservar a separação da cabeça e da gola nas duas plumagens. |
| 5 | Pato | A reduz o bico. B usa uma espátula larga e curta. C alarga também a testa e afasta os olhos. | **B** para manter a leitura de pato sem perder o pescoço do Jade. |

**Resposta sugerida se concordar com todas as escolhas — 1C · 2C · 3B · 4B · 5B.** As três aves podem ser escolhidas separadamente. Os percentuais das víboras são dimensões nominais antes do arredondamento em pixels.

## Auditoria artística e técnica

**Víboras.** Em `src/Elements/Fauna/ViboraArt.cs`, Espinha já reamostra o comprimento. O corpo usa blocos centrados em 81 pontos e alterna a marca pela posição na lista. Cabeca recebe cabeça e pescoço, mas a matriz é posicionada pelo lado e pela cabeça. A tangente do pescoço não orienta as escamas do crânio. Em `src/Creatures/Viper.cs`, Travel depende da distância percorrida e o repouso já tem um relógio próprio. Convém conservar essas regras.

O novo estudo usa 13 posturas, espirais e curvas com pontos de controle, reamostragem por comprimento de arco e raios graduais da cauda ao pescoço. Os comprimentos nominais são 70 e 116 px. Em cada trecho, a posição transversal determina volume e ventre. Nos cruzamentos, os trechos posteriores no percurso cauda–cabeça encobrem os anteriores. A rotação do crânio usa a tangente dos últimos seis pixels. A forma A conserva a orientação antiga. O quadro anterior reproduz o estudo 11E.8 em Canvas. Poses inéditas têm como comparação a postura antiga mais próxima.

**Aves.** Em `src/Elements/Fauna/AveArt.cs`, Head projeta o comprimento do bico sobre o eixo vertical. Na vista Sul, essa distância se soma à posição baixa da cabeça em relação a Breast. Wing e Tail já projetam as articulações e as penas separadamente. O estudo mantém esses componentes, mas desenha uma máscara craniana por espécie, com zonas de testa, olhos, nuca e bico conforme o rumo. A projeção encurta o bico frontal e muda a ordem das camadas entre vista anterior e posterior. As asas usam ombro, cotovelo e punho, com abertura em leque na frenagem do falcão.

FalcaoArt, FaisaoArt, PatoArt e a página de anatomia da Inspeção usam AveArt. As seis variantes estão representadas. O morcego em MorcegoArt usa matrizes próprias para repouso e duas poses de asa. Sua limitação é a ausência de uma rotação equivalente, sem o problema de projeção do bico. Nenhuma alteração de caverna foi feita.

## Evidências e limites

Foram abertas no Chrome as pranchas [11E.4](2026-12-18-atelier11e-repteis-refinamento.html), [11E.5](2026-12-18-atelier11e-repteis-movimento.html), [11E.6](2026-12-22-atelier11e6-escamas.html), [11E.7](2026-12-22-atelier11e7-08r3.html), [Atlas das bacias](2026-12-22-atelier11e7-bacias.html) e [11E.8](2026-12-22-atelier11e8-peso-repouso-voo.html). Foram reaproveitados o espadachim, o cenário procedural, as paletas e os desenhos de referência da rodada anterior.

Conferência visual no Chrome da nova prancha em fundo neutro e ambiente natural, incluindo 26 vistas de posturas, 48 combinações de rumo e variante das aves, as propostas faciais, as três fases de asa congeladas e o quadro de referência em 1×. Durante a revisão, o fundo reutilizado retinha a primeira criatura. Separar a superfície de desenho eliminou a imagem residual nas variantes raras.

As animações são estudos gráficos em Canvas. A grade e a lupa ajudam a identificar saltos de um pixel nas mudanças de máscara. As curvas extremas ainda podem aproximar trechos nas espirais. Os ciclos não medem tempo de combate, custo na campanha ou colisões. A implementação C# depende de escolha artística e de autorização posterior. Revisão direta, sem agentes ou revisão independente. Nenhuma compilação, execução de Godot, jogo, Painel, teste ou simulação de jogo nesta rodada.
