# 11E · Votação em lote

**Histórico das rodadas 11E e 11E.2.** A votação atual está reunida em [11E.6 · Escamas entre Rios e Bosques](2026-12-22-atelier11e6-escamas.md). Os códigos a seguir pertencem às rodadas originais.

[Prancha](2026-12-18-atelier11e-repteis.html) · [Fundamentação](2026-12-18-atelier11e-repteis.md). Nenhum item aprovado por antecipação. Custos relativos estimados para C#. A escolha 06 é independente e só autoriza HUD se indicada explicitamente.

| Nº e situação atual | A | B | C | Parecer, custo e efeito |
|---|---|---|---|---|
| 01 · Víbora de espessura quase fixa | Campina fina, terrosa | Guardiã musculosa, cabeça larga | Emboscada com cintura cervical e cauda gradual | **C** · médio. A camufla melhor, B ocupa a pedra, C separa a cabeça sem engrossar toda a silhueta. |
| 02 · Onda por tempo | Manter onda e parar em repouso | Percurso curto reamostrado por distância | Cadeia com restrições iterativas | **B** · médio. Cauda segue curvas sem deslizar parada. C exige mais iterações e controle de estabilidade. |
| 03 · Ataque espelhado em X | Ponta correta e cabeça simples | S progressivo, mandíbula e presa ancorada | B com rastro de extensão | **B** · médio. A direção travada fica legível sem confundir rastro e dano. |
| 04 · Jade por paleta | Natural verde | Ancestral com facetas e olhos | Ki em faixas móveis | **B** · baixo. Leitura rara em poucos pixels sem denunciar o esconderijo. |
| 05 · Pedra especial desenhada à parte | Manter contorno plano | Topo irregular, terra, fissura e capim reativo | Musgo e tufos mais densos | **B** · médio. Integra o 09 mantendo o aviso visível. C aumenta oclusão. |
| 06 · Barra verde e tempo | Conservar HUD | Acrescentar ícone de gota ao tempo | Marcas de doses | **B** · baixo, condicionado à aprovação. Ajuda leitura sem cor. C pode sugerir aumento de dano inexistente. |
| 07 · Tartaruga lateral | Margem pequena e redonda | Guardiã robusta | Peregrina com apoios articulados | **C** · médio. Mostra a direção e a passada sem aumentar a colisão. |
| 08 · Domo de três placas | Placas lisas | Placas centrais e laterais com aro gasto | Fissuras e relevos densos | **B** · médio. Volume legível a 1× sem parecer minério. |
| 09 · Fechamento imediato | Corte de pose | Antecipar na reação, fechar no estado, Neck ao sair | Recolher membros em cascata antes do fechamento | **B** · médio. Sincroniza a guarda inclusive quando um golpe interrompe a caminhada. C pode sugerir bloqueio antecipado. |
| 10 · Arco só na Assistência | Manter arco | Lábio frontal direcional e arco opcional | Acrescentar brilho contínuo na frente | **B** · baixo. Permite procurar o flanco com assistência desligada. |
| 11 · Musgo uniforme | Casco Verde | Jardim Ancestral em ilhas com raízes | Guardiã Milenar com vegetação alta | **B** · médio. Mantém a erva em destaque sem cobrir a frente. |
| 12 · Planta some em vida e estado ausente na carcaça | Planta ou ausência | Folhas, corte discreto e parte na carcaça | B mais realce quando alcançável | **B** · médio. Reconhecer o que já foi colhido e deixar a oferta ao prompt existente. C exige sincronizar alcance no desenho. |
| 13 · Sombra local | Só luz ambiente | Sombra única e recorte discreto dependente da luz | Reflexos animados frequentes | **B** · baixo. Separa o dorso do solo sem revelar animais ocultos. |
| 14 · PixelPainter e pilha local | Manter desenho direto | Curvas locais e composição única com FaunaPixel | Cache de poses pré-geradas | **B** · médio. Reutiliza contorno e paletas. Medir limpeza do buffer. C cresce com rumos, ajustes e fases. |
| 15 · Expositores com fases parciais | Manter seleção existente | Mesmo desenho na campanha, Galeria, Inspeção, carcaças e mapa opcional | B com novos cenários de demonstração | **B** · médio. Comparação coerente sem ampliar escopo nem povoar o laboratório. |

## Recomendações da primeira rodada

    Víbora          01C · 02B · 03B · 04B · 05B
    Veneno e HUD    06B
    Tartaruga       07C · 08B · 09B · 10B · 11B · 12B
    Integração      13B · 14B · 15B

## 11E.2F · Complemento em lote

[Atlas dos rios e cumes](2026-12-18-atelier11e-repteis-atlas.html) · As decisões 01–15 continuam independentes. As escolhas abaixo orientam estudos futuros. Não autorizam distribuição nem implementação.

| Nº e tema | A | B | C | Recomendação, esforço e consequência |
|---|---|---|---|---|
| 16 · Referências sem lista anterior verificável | Fixar nomes provisórios | Conciliar V01–12 e T01–10 com a lista de origem antes de oficializar | Descartar séries | **B**, baixo. Preserva a referência preferida sem inventar aprovação. |
| 17 · Rare binário | Só rótulos | Oito eixos independentes e adaptadores | Substituir sorteios | **B**, médio. O Livro pode crescer sem alterar resultados antigos. |
| 18 · Poder | Escalar com idade | Reino opcional por ID | Derivar do porte | **B**, baixo. Permite natural perigoso e espiritual pacífico. |
| 19 · Anatomias | Mesmo molde | Famílias com crânio, locomoção e perfil próprios | Desenho exclusivo por indivíduo | **B**, médio. Leitura de capuz, constrição e nadadeiras antes da cor. |
| 20 · Paletas | Fixas | Combinações autorais por família | Qualquer combinação na campanha | **B**, médio. Provador permanece livre sem destruir sinais raros. |
| 21 · Gigantes | Apenas panoramas | Estudar um encontro isolado antes do mundo contínuo | Tentar todos os biomas | **B**, alto. Prova futura de visibilidade e saída segura. |
| 22 · Imugi | Forma única | I01–05 como narrativa opcional | Progressão obrigatória | **B**, alto. Mantém a possibilidade de ficar serpente. |
| 23 · Eclipse | Solar | Caos | Senhora do Eclipse | **C**, médio. A íris em anel mantém contraste sobre céu escuro. |
| 24 · Tartaruga-Dragão | Guardiã | Dragão de Casco Ancestral | Soberana | **B**, médio. Chifres e barbilhões distinguem o único pescoço de Xuanwu. |
| 25 · Kappa | Habitante | Travesso | Guardião | **B**, médio. A mão elevada e o prato nivelado comunicam personalidade. |
| 26 · Direções | Quatro e centro apenas em estudo | Cinco fixos | Sem centro | **A**, baixo. Huanglong permanece opcional. |
| 27 · Primeiro território futuro | Oceano | Montanhas por altitude | Celestial | **B**, médio. Sopé e escarpa permitem comparar presa, cobertura e passagem. |
| 28 · Tigre branco | Baihu automático | Identidades separadas | Excluir o branco | **B**, baixo. A cor natural não concede título sagrado. |
| 29 · Livro | Página pelo nome | Chave estável com aliases e projeção do legado | Reiniciar descobertas | **B**, médio. Mantém XP, títulos e históricos sem duplicar recompensas. |

## Resposta consolidada sugerida

    Víbora e veneno      01C 02B 03B 04B 05B 06B
    Tartaruga            07C 08B 09B 10B 11B 12B
    Integração           13B 14B 15B
    Catálogo             16B 17B 18B 19B 20B 21B
    Entidades e regiões  22B 23C 24B 25B 26A 27B 28B 29B
    Preferências         anexar seleção TXT ou JSON da aba T, se desejado
    Originais            indicar a referência de tartaruga e as listas ausentes, se disponíveis
