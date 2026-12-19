# Ateliê 08R · A Alma da Planície em C#

Continuação em [08R.2 · Campanha e fauna](2026-12-19-atelier08r2.md). Avaliação em jogo pendente.

19/12/2026 · atelier/08r-harmonizacao-ambiental · auditoria 1e4bff6 sobre main 8184d4c.

**Direção autorizada** · 01B · 02B · 03B · 04F · 05B · 06B · 07B · 08B · 09B · 10B · 11B · 12B · 13B. A aprovação da proposta permitiu implementar. O resultado visual e o funcionamento em campanha aguardam avaliação do criador.

## O que mudou

|Decisões|Arquivos em src|Resultado e limites|
|---|---|---|
|01B|Campaign/CampaignRoot, Player/Visual/EstiloPersonagens, Save/Prefs (comentário)|Nova jornada e Continuar reiniciam Código. A troca manual emite Mudou sem gravar natureza. O carregamento de blocos não chama IniciarJornada. F4 continua independente.|
|02B|Plains/PlainsWorld, Elements/WorldElement e Flora/NaturezaViva, ArvoreDoBosqueDezArt e FloraCodigo|O canal 1808 empresta silhuetas do próprio acervo por espécie e coordenada. Sem instanciar novos recursos. Reutiliza paletas por modelo e mantém o corte e o toco do recurso hospedeiro uma única vez. [Inventário das 24 definições](2026-12-19-atelier08r-inventario.md).|
|03B|Elements/Flora/NaturezaRaster, World/Obstacle e Vale/ValeTerrain|Detecção por amostras da máscara alfa, transição de VisibilidadeCopa e textura auxiliar de tronco por recorte PNG. No Vale, o pinheiro alternativo usa o PNG com proteção e conserva o desenho antigo como reserva. O recorte de madeira usa posição e cor. Conferir galhos e contornos escuros manualmente.|
|04F, 05B, 06B|Plains/ChunkGround e ValeFlora|Rampas frias no solo e na água, luz palha, acentos de jade e orvalho. Manchas de ruído 109, hash 1810, umidade e sombra do bloco, flores, brotos, samambaias, raízes, musgo, juncos, cogumelos, rastros e reflexos decorativos. Os mapas existentes são aproximações de cobertura e umidade. Os adornos estáticos podem permanecer como serrapilheira depois da coleta.|
|07B|Plains/ChunkGround.Riacho e WaterFx|O vau dependia de vizinhos verticais, a profundidade de poça mudava por fileira e os efeitos desenhavam barras de duas linhas regulares. Agora há distância assinada às caixas da classe oposta, até 24 vizinhos, mistura suave de −32 a +14 px, oscilação mundial, interpolação de profundidade e ondulação fragmentada. Areia úmida e pedras parcialmente submersas. Não foi possível demonstrar no motor que todas as faixas desapareceram.|
|08B, 12B|Plains/CaisGarden, Village, VillageDistrictProp e VillagePublicProp|Detalhes ancorados na própria arte de casas, cercas, poço, banca, oficina, curral, santuário, horta, embarcadouro e jardineiras. Duas paletas ornamentais. Reutiliza Lenha e Canicos. Não há pontos de colisão nem emissores novos. Em layouts personalizados conferir sobreposição.|
|09B|Plains/PlainsShadows|Contato alinhado a −3 px e linha de tronco com três impressões de penumbra vazada no eixo de SceneLight. Projeção dos demais corpos preservada.|
|10B|Plains/Pickup|Base de contato, veio rubro em folhas curvas, madeira irregular e flancos do sílex. Ícone de vitrine preservado.|
|11B|Plains/Ambient e World/Obstacle|Frente de vento longitudinal com variação lateral e calmaria. Atraso por tufo, flor solidária à haste, bambu, arbusto e camadas das árvores reutilizam o campo de vento. A animação de base pode persistir na pausa da rajada.|
|13B|ValeFlora, PlainsShadows, NaturezaRaster e desenho em blocos|Atlas compartilhado, sombra gerada uma vez por cena e máscara de madeira sob demanda. Não há nós por folha nem nova superfície permanente por bloco.|

## Desempenho e preservação

Estimativas para RGBA8 sem mipmaps nem custos do driver. Atlas 160 × 12 ≈ 7,5 KiB e máscara 32 × 24 = 3 KiB. Cada máscara PNG adicional custa largura × altura × 4 bytes, por exemplo 18,2 KiB em 63 × 74. As matrizes emprestadas usam a preparação de BosqueDesenho. O custo depende dos recortes, das camadas e das variantes preparadas. Nenhuma chave nova por quadro, hora ou posição no cache das árvores. O terreno usa a consolidação e o descarregamento existentes. O halo do vau usa 24 vetores temporários na pilha. Custo adicional na preparação de blocos e nas projeções visíveis. Não há medição de memória, chamadas GPU ou FPS.

Revisão estática direta dos 22 arquivos C#, sem revisor independente. Corrigidos na revisão o risco de repetição de cortes e tocos, a emissão da flor fora do passe de desenho e a comparação da clareira fixa. Nenhum JSON, PNG original, matriz mineral, distribuição, save, IA, colisão ou regra de travessia foi editado. Não houve acesso de escrita ao perfil pessoal. Os três arquivos pessoais ficaram fora do commit. A branch dos répteis permanece em e2f6c98.

## Evidência e prancha

O ambiente restrito bloqueou a inicialização do SDK no Registro. A única compilação efetiva com `dotnet build --no-incremental` terminou em 12,84 s, 0 erros e 2 avisos em arquivos alheios à alteração, CS0108 em InventarioCheck.cs linha 160 e CS0219 em TechCheck.cs linha 143. Não foram executados testes, simulações, Godot, jogo ou Painel.

Na [prancha](2026-12-19-atelier08r.html) use os três botões de comparação e o modo isolado. Revisão visual no Chrome dos 18 ambientes com variações de luz, chuva e escalas, inclusive comparação direta PNG na cena 03. Corrigido o seletor de escala, layout e favoritos que retornava índice zero. O Canvas reutiliza matrizes, hash, pigmentos, rampa, máscara da sombra e parâmetros da transição. A posição das plantas, o mapa de água, o vento, a iluminação e a aproximação de transparência não reproduzem uma sessão de Godot. Só a referência privada selecionada pelo usuário é mídia real.

## Roteiro manual

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

- [ ] **07h–09h · Vale ou clareira inicial.** Continuar uma jornada antiga e observar o estilo inicial. Caminhar atrás do pinheiro, alternar Shift+F4, cruzar um bloco e um interior. Voltar pelo menu e conferir Código. F4 troca apenas personagens.
- [ ] **09h–11h · Bosque do Orvalho e encosta.** Comparar silhuetas, pés, galhadas de sombra, bambus, pausas de vento e leitura da fauna. Conferir tocos após corte e raízes próximas às rochas.
- [ ] **11h–14h · Riacho, primeiro vau e lama.** Mover a câmera nas diagonais e ao longo das duas margens. Procurar linhas retas ou degraus. Conferir leitura de profundidade, coleta da erva, navegação, pesca e travessia.
- [ ] **15h–17h · Trilha e portão norte.** Acompanhar Juca, conferir passagem, sombras e sinais de coleta. No Cais visitar poço, mercado, oficina, fundos das casas, curral, canteiros e santuário.
- [ ] **18h–21h · Embarcadouro e lago.** Conferir primeira lanterna, reflexos, contorno em chuva quando ocorrer, transparência e legibilidade noturna. Revisitar blocos e observar FPS e memória. [Lista de regressão](../tasks/testes-pendentes.md).

Aguardando aprovação estética final na branch da tarefa. Sem integração à main.

[Prancha](2026-12-19-atelier08r.html) · [Auditoria](2026-12-19-atelier08r-flora.md) · [Decisões](2026-12-19-atelier08r-decisoes.md)
