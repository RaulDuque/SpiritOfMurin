# 11E · Votação em lote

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

## Resposta sugerida

    Víbora          01C · 02B · 03B · 04B · 05B
    Veneno e HUD    06B
    Tartaruga       07C · 08B · 09B · 10B · 11B · 12B
    Integração      13B · 14B · 15B
