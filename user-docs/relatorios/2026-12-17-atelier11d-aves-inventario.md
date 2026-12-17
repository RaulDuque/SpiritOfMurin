# 11D · Inventário de aves

## Inventário final · aprovação estética definitiva

13 fontes em c5191cd, todas sob src.

- Creatures — Hawk.cs, Pheasant.cs, Duck.cs e Carcass.cs fornecem estado, deslocamento e variante.
- Elements/Fauna — AveArt.cs, FaunaPixel.cs, FalcaoArt.cs, FaisaoArt.cs e PatoArt.cs compõem o desenho e os efeitos.
- Dev — Vitrine.cs, InspecaoFauna.cs, InspecaoPato.cs e InspecaoFalcao.cs apresentam amostras.
- Referências intactas — Creatures/HawkBrain.cs, Creatures/DuckFlockBrain.cs e Plains/PlainsGame.TestMap.cs. Validação funcional pendente.

## Implementação posterior à base

[AveArt.cs](../../src/Elements/Fauna/AveArt.cs) concentra Hawk, Pheasant, Duck, Wing, Feather, Feet, Tail, Head, Breast e Folded. FaunaPixel.Bird seleciona os oito tons por variante. FalcaoArt.Montar, Ave, Caixa e Sombra substituem a montagem antiga. FaisaoArt e PatoArt fornecem Draw e Carcaca. Os três controladores fornecem fase e direção. Os números de linha abaixo pertencem à auditoria anterior.

Base a26ce36 · [Auditoria](2026-12-17-atelier11d-aves.md) · caminhos relativos à raiz do projeto. Números de linha dessa revisão. A relação inclui classes de apoio e referências incidentais. O índice textual associa ocorrências ao método anterior quando a assinatura cabe em uma linha. Para o fluxo de execução, usar a auditoria.

## Código

| Arquivo | Métodos e pontos de entrada |
|---|---|
| [Carcass](../../src/Creatures/Carcass.cs) | _Draw L36 |
| [Duck](../../src/Creatures/Duck.cs) | Own L62, Px L66, TileOf L68, _Ready L71, SpotFor L117, SleepId L125, Safe L127, Roll L128, _ExitTree L131, Startle L149, _PhysicsProcess L155, Enter L192, IsWater L232, IsDeep L233, IsWalkable L234, WalkPath L237, SwimPath L239, DivePath L241, Refuge L244, DiveTarget L254, Bubble L263, DrawBubbles L265, _Ready L343, ReceiveHit L346, GoToWater L358, GoToBank L361, TakeOff L373, StartFlight L375, Jitter L377, PlanToWater L380, Drive L394, Follow L462, PoseNow L473, Pose L488, _Draw L497 |
| [DuckFlockBrain](../../src/Creatures/DuckFlockBrain.cs) | Parse L106, Load L108, Reload L113, HearDistance L148, AlarmDistance L150, Tick L156, Rouse L192, Startle L195, Go L197, HeightAt L204, ReactDelay L207, IsDay L210, LakeHasFlock L213, Size L216, RareIndex L219, HomeTile L225, FlockIdOf L234, DuckIdOf L236, Path L243, Roll L268, Hash L270 |
| [FaunaRoll](../../src/Creatures/FaunaRoll.cs) | Hash L11, Roll01 L23 |
| [FaunaSettings](../../src/Creatures/FaunaSettings.cs) | Reload L67, Parse L69, Load L71, Contains L92, Words L95 |
| [FaunaSleep](../../src/Creatures/FaunaSleep.cs) | Sweep L32, WakeAll L46, Visit L53 |
| [FaunaWeather](../../src/Creatures/FaunaWeather.cs) | Reset L24 |
| [Hawk](../../src/Creatures/Hawk.cs) | BreakGuard L66, ReceiveHitThrough L68, _Draw L77, _Ready L81, Spared L92, GatherPrey L100, InOpen L117, _PhysicsProcess L126, Take L151, Mark L159, ReceiveHit L173, ReceiveHitFrom L176, Pose L190, PoseOf L195, _Draw L213, IsRare L229 |
| [HawkBrain](../../src/Creatures/HawkBrain.cs) | ToForma L22, Parse L68, Load L70, Reload L75, Enter L155, IsDay L158, Update L164, Circle L235, Pick L246, TakeHit L261, IsRare L271 |
| [Pheasant](../../src/Creatures/Pheasant.cs) | BirdId L42, Own L45, _Ready L48, Safe L72, Roll L73, _ExitTree L76, Startle L89, _PhysicsProcess L92, Enter L110, _Ready L177, ReceiveHit L180, Drive L192, _Draw L225 |
| [PheasantFlockBrain](../../src/Creatures/PheasantFlockBrain.cs) | Parse L58, Load L60, AlertDistance L95, Tick L98, Startle L120, Go L122, HeightAt L129, IsDay L132, Size L135, RareIndex L142, Hash L148 |
| [WolfPackBrain](../../src/Creatures/WolfPackBrain.cs) | ToForma L29 |
| [InspecaoFalcao](../../src/Dev/InspecaoFalcao.cs) | GetHawk L12, SetHawk L25, DrawHawk L49 |
| [InspecaoFauna](../../src/Dev/InspecaoFauna.cs) | Knob L33, _Ready L113, _Process L126, Key L153, Get L194, Set L223, Save L267, _Draw L300, DrawPheasant L320 |
| [InspecaoPato](../../src/Dev/InspecaoPato.cs) | GetDuck L23, SetDuck L36, DuckAt L52, DrawDuck L60 |
| [Vitrine](../../src/Dev/Vitrine.cs) | SmallFauna L147, BigFauna L233, _UnhandledInput L391 |
| [FaisaoArt](../../src/Elements/Fauna/FaisaoArt.cs) | Draw L62, X L107, Cabeca L110, Asas L119, Sombra L140 |
| [FalcaoArt](../../src/Elements/Fauna/FalcaoArt.cs) | OuPadrao L79, Eixo L152, Tela L156, R L161, Flush L167, Frame L174, Draw L184, Montar L191, Ave L203, Caixa L219, Envergadura L232, Voo L244, Mergulho L274, Pousado L308, Sombra L355, Rastro L381 |
| [FaunaAmbiente](../../src/Elements/Fauna/FaunaAmbiente.cs) | Dry L9 |
| [FaunaPixel](../../src/Elements/Fauna/FaunaPixel.cs) | Begin L38, Small L47, Oval L54, S L64, Row L65, Dot L76, Line L82, Poly L94, Ink L119, Paint L123, Coat L145, Shoulder L156 |
| [LoboArt](../../src/Elements/Fauna/LoboArt.cs) | Tons L143 |
| [PatoArt](../../src/Elements/Fauna/PatoArt.cs) | FormaDe L230, Draw L244, Sombra L287, Bolha L295 |
| [PegadaArt](../../src/Elements/Fauna/PegadaArt.cs) | R L18, Draw L21 |
| [SonoArt](../../src/Elements/Fauna/SonoArt.cs) | Inspira L19, Dormindo L22, OlhoFechado L25, Zzz L31 |
| [Landmarks](../../src/Plains/Landmarks.cs) | Referências de dados e tipos |
| [PlainsGame.Combat](../../src/Plains/PlainsGame.Combat.cs) | OnCreatureSpawned L143, OnCreatureDied L220, Describe L301 |
| [PlainsGame.Dig](../../src/Plains/PlainsGame.Dig.cs) | ExtraDigRefusal L149 |
| [PlainsGame.Ducks](../../src/Plains/PlainsGame.Ducks.cs) | UpdateDucks L28, SpawnFlock L65, VisitorTile L80, Migrate L89, CheckJadeDiscovery L105, SnapshotDucks L123, RestoreDucks L124 |
| [PlainsGame.Hawk](../../src/Plains/PlainsGame.Hawk.cs) | HookHawk L15, HawkFellText L26, ExamineHawk L30 |
| [PlainsGame.Interaction](../../src/Plains/PlainsGame.Interaction.cs) | TrackKind L21, TargetName L200, PartName L269, TakePart L390, Examine L530 |
| [PlainsGame.Rare](../../src/Plains/PlainsGame.Rare.cs) | RareKey L24 |
| [PlainsGame.TestMap](../../src/Plains/PlainsGame.TestMap.cs) | SetupLabMenu L47, SetupModelMenu L82, StampTestArea L135, _Draw L152, _Draw L264, _Process L290, _Draw L303, SetupTestMap L476 |
| [PlainsGame.Village.Pens](../../src/Plains/PlainsGame.Village.Pens.cs) | _Draw L172 |
| [PlainsGame.Water](../../src/Plains/PlainsGame.Water.cs) | PlaceLakes L60, LegacyLakeCells L80, UpdateWater L110, UpdateWaders L184, UpdateTouch L216 |
| [PlainsGenSettings](../../src/Plains/PlainsGenSettings.cs) | Referências de dados e tipos |
| [PlainsGenerator.Caves](../../src/Plains/PlainsGenerator.Caves.cs) | CaveFits L323 |
| [PlainsGenerator.Dig](../../src/Plains/PlainsGenerator.Dig.cs) | FeaturesAt L34, DigHabitat L54, SignAt L60, DucksHome L73, DigRefusal L80, OldShovelTile L105 |
| [PlainsGenerator](../../src/Plains/PlainsGenerator.cs) | PlaceStartGuarantees L309, GrasshopperTile L412, IsHawkTerritory L425, HawkCandidate L440, RawFeaturesAt L495, AnimalRollAt L592 |
| [PlainsWorld](../../src/Plains/PlainsWorld.cs) | PartsOf L478, PartsOf L481, PartsOf L500, Announce L511, MakeNode L519, MakeFox L615, MakeHawk L631, KilledByPredator L655, OnDied L660 |
| [SaveGame](../../src/Save/SaveGame.cs) | Referências de dados e tipos |
| [plains_faisao](../../assets/data/plains/plains_faisao.json) | flock_min, flock_max, spread, day_from, day_to, alert_still, alert_sneak, alert_walk, alert_loud, signal_seconds, run_seconds, run_speed, takeoff_seconds, flight_height, flight_speed, flight_seconds, focus_max_height, health, body_radius, rare_chance, feathers, rare_feathers |
| [plains_falcao](../../assets/data/plains/plains_falcao.json) | day_from, day_to, altitude, circle_radius, circle_degrees, territory_radius, spot_rabbit, spot_fawn, spot_player, targets_player, player_open_radius, spare_start_rabbits, tell_seconds, dive_speed, dive_min_seconds, catch_radius, hit_radius, dive_damage, fawn_damage, ground_seconds, feed_seconds, climb_seconds, focus_max_height, dive_cooldown, player_dive_cooldown, hit_push, health, body_radius, mark_seconds, flight_feathers, flight_feathers_per_grade, rare_chance, shape |
| [plains_fauna](../../assets/data/plains/plains_fauna.json) | track_seconds, track_spacing_rabbit, track_spacing_boar, track_spacing_fox, threat_mark, qi_sense, hit_knockback_px, track_max, track_sector_degrees, track_hint_seconds, parry_nudge_px, boar_flinch_seconds, boar_flinch_px, rabbit_dive_seconds, lamina_through_factor, near_bar_seconds, combat_radius, seen_radius, parry_window, parry_recovery, parry_vigor_cost, parry_arc_degrees, sono |
| [plains_pato](../../assets/data/plains/plains_pato.json) | flock_min, flock_max, flock_chance, spread, day_from, day_to, hear_still, hear_sneak, hear_walk, hear_loud, alarm_still, alarm_sneak, alarm_walk, alarm_loud, wary_calm_seconds, wary_max_seconds, signal_seconds, react_stagger, walk_speed, swim_speed, flee_swim_speed, shallow_sink_px, deep_sink_px, calm_distance, calm_seconds, insist_radius, insist_seconds, dive_seconds, dive_speed, dive_cooldown, bubble_interval, bubble_seconds, takeoff_seconds, flight_height, flight_speed, flight_seconds, migrate_radius_tiles, focus_max_height, health, body_radius, rare_chance, feathers, rare_feathers, discover_radius, discover_xp |
| [plains_worldgen](../../assets/data/plains/plains_worldgen.json) | pheasant_flock_chance, lakes, hawk_chance, hawk_spacing_tiles, hawk_min_start_tiles |

## Fontes de direção e histórico

Leitura local integral por arquivo para extração e comparação temática. A última coluna identifica a versão lida pelo prefixo SHA-256.

| Documento | Linhas | SHA-256 parcial |
|---|---:|---|
| [AGENTS](../../AGENTS.md) | 122 | 46c2c8c543a7 |
| [art-bible](../../design/art/art-bible.md) | 1025 | 32d03b28a810 |
| [combat-tracking-fauna](../../design/gdd/combat-tracking-fauna.md) | 160 | 3b37fce93b95 |
| [fauna-cervo](../../design/gdd/fauna-cervo.md) | 252 | 31a532a9bdbc |
| [fauna-faisao](../../design/gdd/fauna-faisao.md) | 89 | d6a830495889 |
| [fauna-falcao](../../design/gdd/fauna-falcao.md) | 153 | b617d326008d |
| [fauna-gafanhoto-louva](../../design/gdd/fauna-gafanhoto-louva.md) | 159 | ea3789e58ce3 |
| [fauna-lobo](../../design/gdd/fauna-lobo.md) | 283 | fea77e5c5aaf |
| [fauna-pato](../../design/gdd/fauna-pato.md) | 140 | f9e1494aae82 |
| [fauna-raposa](../../design/gdd/fauna-raposa.md) | 89 | a2fa4b62a5a1 |
| [fauna-raros](../../design/gdd/fauna-raros.md) | 117 | 4d046a5cf9a4 |
| [fauna-sono](../../design/gdd/fauna-sono.md) | 73 | e3ad6a552b37 |
| [fauna-vibora-tartaruga](../../design/gdd/fauna-vibora-tartaruga.md) | 203 | b7d850bd7e04 |
| [03-fauna-e-murim](../../promptgpt/atelier/03-fauna-e-murim.md) | 11 | 5305b02885f4 |
| [11a-fauna-viva-lobos-e-alcateia](../../promptgpt/atelier/11a-fauna-viva-lobos-e-alcateia.md) | 147 | 2e7359400bb7 |
| [11b-fauna-viva-cervos-e-javalis](../../promptgpt/atelier/11b-fauna-viva-cervos-e-javalis.md) | 174 | 0f4e1d9eaa44 |
| [auditoria-pos-openbot-decisoes](../../promptgpt/auditoria-pos-openbot-decisoes.md) | 380 | bbe4aaa945d3 |
| [2026-11-26-regra-fechamento-entregas](../../user-docs/relatorios/2026-11-26-regra-fechamento-entregas.md) | 20 | 40e9ea0340c4 |
| [2026-11-28-t08a-faisoes](../../user-docs/relatorios/2026-11-28-t08a-faisoes.md) | 151 | c85654375ef6 |
| [2026-11-28-t08b-vibora-tartaruga](../../user-docs/relatorios/2026-11-28-t08b-vibora-tartaruga.md) | 210 | ad66c51e9437 |
| [2026-11-29-t08c-gafanhoto-louva-deus](../../user-docs/relatorios/2026-11-29-t08c-gafanhoto-louva-deus.md) | 199 | 7463ecc299fe |
| [2026-11-30-t08d-raposa](../../user-docs/relatorios/2026-11-30-t08d-raposa.md) | 96 | 567fe463b298 |
| [2026-11-30-t08e-cervos](../../user-docs/relatorios/2026-11-30-t08e-cervos.md) | 209 | 3adcaab6170d |
| [2026-11-30-t08f-lobos](../../user-docs/relatorios/2026-11-30-t08f-lobos.md) | 142 | a30a633d9919 |
| [2026-11-30-t08g-falcao](../../user-docs/relatorios/2026-11-30-t08g-falcao.md) | 111 | 649da3e270d9 |
| [2026-11-30-t08h-patos](../../user-docs/relatorios/2026-11-30-t08h-patos.md) | 142 | 0b8a59018c41 |
| [2026-11-30-t08i-raros](../../user-docs/relatorios/2026-11-30-t08i-raros.md) | 109 | 4a5ae9ea37d6 |
| [2026-11-30-testes-t08](../../user-docs/relatorios/2026-11-30-testes-t08.md) | 94 | 5d1bf811ebba |
| [2026-12-12-atelier07-heroi-murim](../../user-docs/relatorios/2026-12-12-atelier07-heroi-murim.md) | 93 | bc617413e660 |
| [2026-12-14-atelier08-natureza-viva](../../user-docs/relatorios/2026-12-14-atelier08-natureza-viva.md) | 78 | 0024391f9d06 |
| [2026-12-14-atelier09-rochas-jazidas](../../user-docs/relatorios/2026-12-14-atelier09-rochas-jazidas.md) | 256 | 0b0e672ed2fe |
| [2026-12-15-atelier10-caminhos-e-viajantes](../../user-docs/relatorios/2026-12-15-atelier10-caminhos-e-viajantes.md) | 176 | 118609a75aaa |
| [2026-12-16-atelier11a-fauna-lobos](../../user-docs/relatorios/2026-12-16-atelier11a-fauna-lobos.md) | 176 | da7948c4f9f9 |
| [2026-12-16-atelier11b-fauna-cervos-javalis](../../user-docs/relatorios/2026-12-16-atelier11b-fauna-cervos-javalis.md) | 180 | 76dae6e1c8a8 |
| [2026-12-17-atelier11c-coelhos-raposas-decisoes](../../user-docs/relatorios/2026-12-17-atelier11c-coelhos-raposas-decisoes.md) | 32 | 7fc3ba0739dc |
| [2026-12-17-atelier11c-coelhos-raposas](../../user-docs/relatorios/2026-12-17-atelier11c-coelhos-raposas.md) | 154 | 7833848a8528 |
| [18-t08a-faisoes](../../user-docs/relatorios/prompts/18-t08a-faisoes.md) | 33 | 3ce0fe8f56be |
| [19-t08b-vibora-tartaruga](../../user-docs/relatorios/prompts/19-t08b-vibora-tartaruga.md) | 25 | d0774a0f7fbf |
| [20-t08c-gafanhoto-louva-deus](../../user-docs/relatorios/prompts/20-t08c-gafanhoto-louva-deus.md) | 57 | db445fdc782d |
| [21-t08d-raposa](../../user-docs/relatorios/prompts/21-t08d-raposa.md) | 85 | 80ffa83e002f |
| [22-t08e-cervos](../../user-docs/relatorios/prompts/22-t08e-cervos.md) | 110 | 8f2b87296d25 |
| [23-t08f-lobos](../../user-docs/relatorios/prompts/23-t08f-lobos.md) | 60 | 851c0ff3bcd9 |
| [24-t08g-falcao](../../user-docs/relatorios/prompts/24-t08g-falcao.md) | 44 | d4dab7331b4e |
| [25-t08i-raros](../../user-docs/relatorios/prompts/25-t08i-raros.md) | 44 | 58b9b8e23ff4 |
| [27-t08h-patos](../../user-docs/relatorios/prompts/27-t08h-patos.md) | 37 | 1ed2056885a2 |
| [T07-combate-rastreamento-fauna](../../user-docs/tasks/T07-combate-rastreamento-fauna.md) | 130 | d33da9dedf9b |
| [T08-fauna-expandida-chefes](../../user-docs/tasks/T08-fauna-expandida-chefes.md) | 204 | 6085970f8916 |

## Evidências visuais históricas por nome de arquivo

- [05-foco-no-faisao.png](../../production/qa/evidence/2026-11-28_t08a-faisoes/jogo_20261126/05-foco-no-faisao.png)
- [05-foco-no-faisao.png](../../production/qa/evidence/2026-11-28_t08a-faisoes/jogo_777/05-foco-no-faisao.png)
- [t08g_falcao_circulando.png](../../production/qa/evidence/2026-11-30_fauna-t08/t08g_falcao_circulando.png)
- [t08g_falcao_guincho.png](../../production/qa/evidence/2026-11-30_fauna-t08/t08g_falcao_guincho.png)
- [t08g_falcao_no_chao.png](../../production/qa/evidence/2026-11-30_fauna-t08/t08g_falcao_no_chao.png)
