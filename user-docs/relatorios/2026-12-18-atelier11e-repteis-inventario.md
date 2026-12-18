# 11E · Inventário da base 8184d4c

Linhas de origem dos métodos e propriedades centrais. Caminhos relativos à raiz. Os hashes abreviados identificam as versões locais lidas.

| Fonte | Linhas | SHA-256 parcial | Métodos e referências |
|---|---:|---|---|
| [src/Elements/Fauna/ViboraArt.cs](../../src/Elements/Fauna/ViboraArt.cs) | 239 | bd8af476d1cf | Padrao L67, OuPadrao L70, Draw L119, Espinha L159, Fase L185, Cabeca L188, Capim L204, PedraQuente L220 |
| [src/Elements/Fauna/TartarugaArt.cs](../../src/Elements/Fauna/TartarugaArt.cs) | 198 | 1146ccb7aa59 | Padrao L53, OuPadrao L56, Draw L96, X L130, Casco L133, Pernas L148, Cabeca L159, Musgo L172, Virada L188 |
| [src/Elements/Fauna/FaunaPixel.cs](../../src/Elements/Fauna/FaunaPixel.cs) | 178 | b3702764dd2e | Begin L47, Small L56, Bird L63, Oval L70, S L80, Row L81, Dot L92, Line L98, Poly L110, Ink L135, Bounds L138, Paint L139, Coat L161, Shoulder L172 |
| [src/Creatures/Viper.cs](../../src/Creatures/Viper.cs) | 200 | f8086d175372 | ViperId L31, Own L34, _Ready L37, Safe L56, _ExitTree L59, _Process L66, Stirring L69, _Draw L72, BodyRadius L105, CanBeHit L107, Kind L109, HealthLeft L113, HealthMax L115, HealthExact L117, _Ready L122, _PhysicsProcess L129, ReceiveHit L146, Pose L155, PoseOf L158, _Draw L165, DrawAssist L183 |
| [src/Creatures/ViperBrain.cs](../../src/Creatures/ViperBrain.cs) | 279 | 2d20018ee208 | ToCurva L42, Parse L104, Load L106, Current L110, Reload L112, Use L114, Step L150, StrikeOut L169, LineLocked L171, Enter L182, AlertDistance L189, IsDay L196, IsNoon L198, Tip L204, Update L207, TakeHit L258, DistanceToSegment L268, IsRare L278 |
| [src/Creatures/Turtle.cs](../../src/Creatures/Turtle.cs) | 131 | dc86848533f8 | BodyRadius L46, CanBeHit L48, Kind L50, HealthLeft L54, HealthMax L56, HealthExact L58, HerbReady L63, _Ready L66, _PhysicsProcess L74, Dry L89, ReceiveHit L96, ReceiveHitFrom L99, Pose L109, PoseOf L112, _Draw L120 |
| [src/Creatures/TurtleBrain.cs](../../src/Creatures/TurtleBrain.cs) | 222 | 1569694cb638 | ToCasco L19, Parse L65, Load L67, Current L71, Reload L73, Use L75, ShellClosed L123, Neck L125, Enter L134, ThreatDistance L137, IsDay L140, Update L143, Withdraw L182, PickWander L185, IsFront L195, DamageFrom L203, TakeHit L210, IsRare L221 |
| [src/Creatures/Carcass.cs](../../src/Creatures/Carcass.cs) | 104 | 200927331bf7 | R L33, _Draw L36 |
| [src/Combat/Poison.cs](../../src/Combat/Poison.cs) | 48 | 8311e0754def | Max L21, Active L23, Bite L28, Set L31, Cure L34, Tick L40 |
| [src/Plains/PlainsGame.Riacho.cs](../../src/Plains/PlainsGame.Riacho.cs) | 116 | f3b15c0f7d81 | Venom L24, UpdateVenom L30, OnViperBit L47, CureVenom L74, HerbInReach L82, HerbPrompt L85, PickHerb L88, SnapshotCreek L101, RestoreCreek L102, NearestViper L105 |
| [src/Plains/PlainsGame.Rare.cs](../../src/Plains/PlainsGame.Rare.cs) | 125 | 3741c838b86b | RareKey L24, UpdateQiSense L41 |
| [src/Plains/PlainsGame.Interaction.cs](../../src/Plains/PlainsGame.Interaction.cs) | 604 | abd645e014c4 | L176, L209, L219, L271, L291, L359, L415, L437, L442 |
| [src/Plains/PlainsGame.Inventory.cs](../../src/Plains/PlainsGame.Inventory.cs) | 487 | c89773c9b5e3 | L281, L283 |
| [src/Plains/PlainsGame.Combat.cs](../../src/Plains/PlainsGame.Combat.cs) | 322 | ad59353243f5 | L145, L158, L159, L231, L232, L262 |
| [src/Plains/PlainsHud.cs](../../src/Plains/PlainsHud.cs) | 859 | 0d97b78f843f | PoisonText L408, SetPoison L411 |
| [src/Plains/PlainsWorld.cs](../../src/Plains/PlainsWorld.cs) | 690 | 5f60c052188b | MakeTurtle L599 |
| [src/Plains/PlainsGenerator.cs](../../src/Plains/PlainsGenerator.cs) | 733 | a21a5b5ae6ad | CreekX L127, CreekReach L140, CreekReachAt L144, CreekOffsetAt L168, InCreekChannel L170, OnSteepCreekBank L173, HasCreekRock L181, CreekFlowDirection L187, NearCreek L658 |
| [src/Plains/PlainsGenerator.Dig.cs](../../src/Plains/PlainsGenerator.Dig.cs) | 122 | 9412897c5151 | L95 |
| [src/Plains/PlainsGame.TestMap.cs](../../src/Plains/PlainsGame.TestMap.cs) | 814 | d481ce9bcdac | L155, L158, L159, L160, L161, L162, L167, L168, L595, L596, L601, L604, L609, L610 |
| [src/Dev/InspecaoFauna.cs](../../src/Dev/InspecaoFauna.cs) | 599 | 5dcac6d3e6bb | ViperLoop L342, DrawViper L352, TurtleLoop L391, DrawTurtle L400 |
| [src/Dev/Vitrine.cs](../../src/Dev/Vitrine.cs) | 449 | 73af0582cac1 | SmallFauna L147, BigFauna L233 |
| [assets/data/plains/plains_vibora.json](../../assets/data/plains/plains_vibora.json) | 68 | 866424da28bf | L3, L4, L21 |
| [assets/data/plains/plains_tartaruga.json](../../assets/data/plains/plains_tartaruga.json) | 40 | 5d53d91e476c | L3, L10, L14, L15 |
| [AGENTS.md](../../AGENTS.md) | 122 | 46c2c8c543a7 | Referência de contexto |
| [design/art/art-bible.md](../../design/art/art-bible.md) | 1034 | aaa32c95c3ee | L14, L18, L977, L988, L994, L996, L1002, L1014, L1025, L1027, L1034 |
| [design/gdd/combat-tracking-fauna.md](../../design/gdd/combat-tracking-fauna.md) | 160 | 3b37fce93b95 | Referência de contexto |
| [design/gdd/fauna-cervo.md](../../design/gdd/fauna-cervo.md) | 252 | 31a532a9bdbc | L36 |
| [design/gdd/fauna-faisao.md](../../design/gdd/fauna-faisao.md) | 89 | d6a830495889 | Referência de contexto |
| [design/gdd/fauna-falcao.md](../../design/gdd/fauna-falcao.md) | 153 | b617d326008d | Referência de contexto |
| [design/gdd/fauna-gafanhoto-louva.md](../../design/gdd/fauna-gafanhoto-louva.md) | 159 | ea3789e58ce3 | L37 |
| [design/gdd/fauna-lobo.md](../../design/gdd/fauna-lobo.md) | 283 | fea77e5c5aaf | L171 |
| [design/gdd/fauna-pato.md](../../design/gdd/fauna-pato.md) | 140 | f9e1494aae82 | Referência de contexto |
| [design/gdd/fauna-raposa.md](../../design/gdd/fauna-raposa.md) | 89 | a2fa4b62a5a1 | Referência de contexto |
| [design/gdd/fauna-raros.md](../../design/gdd/fauna-raros.md) | 117 | 4d046a5cf9a4 | L74 |
| [design/gdd/fauna-sono.md](../../design/gdd/fauna-sono.md) | 73 | e3ad6a552b37 | L43, L44 |
| [design/gdd/fauna-vibora-tartaruga.md](../../design/gdd/fauna-vibora-tartaruga.md) | 203 | b7d850bd7e04 | L1, L5, L6, L11, L14, L16, L20, L21, L28, L34, L39, L69, L88, L89, L90, L91, L92, L93, L94, L101, L104, L111, L116, L122, L124, L126, L127, L129, L141, L145 |
| [promptgpt/auditoria-pos-openbot-decisoes.md](../../promptgpt/auditoria-pos-openbot-decisoes.md) | 380 | bbe4aaa945d3 | L38, L54, L141 |
| [user-docs/relatorios/2026-11-28-t08b-prancha-vibora-tartaruga.html](../../user-docs/relatorios/2026-11-28-t08b-prancha-vibora-tartaruga.html) | 97 | fcd094b2edf3 | L3, L20, L21, L26, L37, L49, L51, L52, L54, L55, L60, L61, L62, L63, L64, L65, L66, L68, L70, L91, L92, L93, L94, L95 |
| [user-docs/relatorios/2026-12-12-atelier07-heroi-murim.md](../../user-docs/relatorios/2026-12-12-atelier07-heroi-murim.md) | 93 | bc617413e660 | L7, L20, L25 |
| [user-docs/relatorios/2026-12-12-recuperacao-pos-openbot.md](../../user-docs/relatorios/2026-12-12-recuperacao-pos-openbot.md) | 115 | cd3da470c256 | Referência de contexto |
| [user-docs/relatorios/2026-12-14-atelier08-natureza-viva.md](../../user-docs/relatorios/2026-12-14-atelier08-natureza-viva.md) | 78 | 0024391f9d06 | L16, L41 |
| [user-docs/relatorios/2026-12-14-atelier09-rochas-jazidas.md](../../user-docs/relatorios/2026-12-14-atelier09-rochas-jazidas.md) | 256 | 0b0e672ed2fe | Referência de contexto |
| [user-docs/relatorios/2026-12-15-atelier10-caminhos-e-viajantes.md](../../user-docs/relatorios/2026-12-15-atelier10-caminhos-e-viajantes.md) | 176 | 118609a75aaa | L41, L63, L114, L141 |
| [user-docs/relatorios/2026-12-16-atelier11a-fauna-lobos.md](../../user-docs/relatorios/2026-12-16-atelier11a-fauna-lobos.md) | 176 | da7948c4f9f9 | L76 |
| [user-docs/relatorios/2026-12-16-atelier11b-fauna-cervos-javalis.md](../../user-docs/relatorios/2026-12-16-atelier11b-fauna-cervos-javalis.md) | 180 | 76dae6e1c8a8 | L22, L43, L77 |
| [user-docs/relatorios/2026-12-17-atelier11c-coelhos-raposas-decisoes.md](../../user-docs/relatorios/2026-12-17-atelier11c-coelhos-raposas-decisoes.md) | 32 | 7fc3ba0739dc | Referência de contexto |
| [user-docs/relatorios/2026-12-17-atelier11c-coelhos-raposas.md](../../user-docs/relatorios/2026-12-17-atelier11c-coelhos-raposas.md) | 154 | 7833848a8528 | L22, L45, L52, L121, L140 |
| [user-docs/relatorios/2026-12-17-atelier11d-aves-11g.md](../../user-docs/relatorios/2026-12-17-atelier11d-aves-11g.md) | 16 | d3b985a1d350 | Referência de contexto |
| [user-docs/relatorios/2026-12-17-atelier11d-aves-decisoes.md](../../user-docs/relatorios/2026-12-17-atelier11d-aves-decisoes.md) | 32 | bf6e8c87f472 | L1 |
| [user-docs/relatorios/2026-12-17-atelier11d-aves-inventario.md](../../user-docs/relatorios/2026-12-17-atelier11d-aves-inventario.md) | 128 | e8965d7a9424 | L1, L8, L14, L41, L86, L93, L111 |
| [user-docs/relatorios/2026-12-17-atelier11d-aves.md](../../user-docs/relatorios/2026-12-17-atelier11d-aves.md) | 128 | 3fa251a48716 | L1, L9, L16, L50, L123 |
