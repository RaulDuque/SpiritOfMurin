# Vida e Ki pagos com Vigor; lobos que caçam, devoram e protegem filhotes (2026-12-02)

**Implementado e compilado. Testes aguardam solicitação do criador.** O que conferir está em
[testes-pendentes.md](../tasks/testes-pendentes.md) → "Vitais e lobos".

## 1. O pedido

> "vida e ki podem se regenerar com tempo consumindo o vigor enquanto vida ou ki estiverem baixos; vigor regenera mais
> devagar. lobos caçam durante a noite se o jogador entra no território deles; eles não param de atacar até que ele mate
> os lobos ou que ele saia do território dele. lobos também caçam outros animais que entram em seu território e os
> devoram; leva 1 min esse devorar; eles se reúnem na presa e comem; se o jogador entrar no território eles param de
> comer para o atacar. alcateias com filhotes dão mais dano, e se o jogador matar os lobos antes de eles devorarem a presa
> ele pode pegar os recursos da presa."

## 2. O que mudou

**Vida e Ki**
- Abaixo de metade, a Vida e o Ki voltam sozinhos, pagando com Vigor.
  - A Vida sobe 0,25/s e cada ponto custa 6 de Vigor.
  - O Ki sobe 3/s e cada ponto custa 0,5 de Vigor.
  - A Vida é paga primeiro.
- A recuperação para no limite, quando o Vigor acaba e por 5 s depois de levar um golpe.
- O veneno continua segurando o Ki.
- O trecho verde depois da barra de Vida (o mesmo da erva) mostra o que ainda vai voltar.
- **O Vigor volta mais devagar:** ×0,6 (na ficha, 14 → 8,4/s).
- O Ki continua voltando sozinho como antes (`ki_free_regen_mult` = 1). Com 0, ele passa a voltar só pagando Vigor.

**Lobos**
- **À noite, no território:** entrar no território de caça (320 px da toca) faz a alcateia atacar direto, sem precisar
  perceber você antes.
  - À noite, com você lá dentro, eles não recuam por perdas: atacam até morrerem ou até você sair.
  - De dia, tudo continua como na T08f.
- **Caçam outros animais:** coelho, javali, raposa, faisão e cervo (fêmea e filhote) que entram no território são caçados
  a qualquer hora.
  - Quando a presa cai, deixa a carcaça normal. A alcateia se reúne e come por **60 s**, e a carcaça perde as partes aos
    poucos.
  - No fim, a carcaça some para sempre.
  - Se você entra no território ou chega perto da carcaça, eles param de comer e atacam.
  - Se você mata ou espanta os lobos antes do fim, as partes que sobraram são suas (E ou K).
- **Filhotes:** 35% das alcateias têm 1–3 filhotes.
  - Os filhotes ficam na toca, não lutam e são desenhados menores e mais redondos.
  - Com um filhote vivo, as mordidas dos adultos tiram ×1,3, e o foco diz "Protegendo filhotes".
  - Bater num filhote chama a alcateia. A morte dele fica gravada e deixa Carne de Lobo.

## 3. Interpretações

- **Animais que viram presa:** os que já deixavam carcaça. O pato (na água), a tartaruga, a víbora, os insetos e o falcão
  ficaram fora. Dá para pôr algum deles em `prey_kinds`.
- **Interromper a refeição:** conta como invasão entrar no território ou chegar a até 160 px da carcaça, porque um cervo
  pode cair longe da toca.
- **XP:** presa abatida pelos lobos não dá XP para você.
- **Progresso da refeição:** não é gravado. Se o bloco descarregar, a carcaça fica com o que sobrou.
- **Onde vale a recuperação:** só na Planície (e nas cavernas). O Vale e os campos de teste ficam sem.

## 4. Quero mudar isto → arquivo → campo

| Quero mudar | Arquivo | Campo |
|---|---|---|
| Ligar ou desligar a recuperação | `plains_progression.json` | `recovery.enabled` |
| O limite de Vida e de Ki | `plains_progression.json` | `recovery.life_low`, `recovery.ki_low`, `recovery.stop_at` |
| Velocidades e preços | `plains_progression.json` | `recovery.life_per_second`, `ki_per_second`, `vigor_per_life`, `vigor_per_ki` |
| Pausa depois do golpe | `plains_progression.json` | `recovery.delay_after_hit` |
| A lentidão do Vigor | `plains_progression.json` | `recovery.vigor_regen_mult` |
| Recuperação livre do Ki | `plains_progression.json` | `recovery.ki_free_regen_mult` |
| Território de caça | `plains_lobo.json` | `hunt_territory_radius` |
| Lutar até o fim à noite | `plains_lobo.json` | `night_no_retreat` |
| Quais animais são presa | `plains_lobo.json` | `prey_kinds`, `prey_bite_damage`, `prey_circle_radius` |
| Tempo para devorar | `plains_lobo.json` | `feed_seconds` (era 14, agora 60), `feed_guard_radius`, `feed_reach` |
| Filhotes | `plains_lobo.json` | `pup_chance`, `pups_min/max`, `pup_health`, `body_radius_pup`, `pup_damage_mult`, `pup_den_radius`, `pup_speed`, `pup_rest_seconds_min/max`, `shape.filhote` |
| Desenho do filhote | `src/Elements/Fauna/LoboArt.cs` | constantes `Filhote*` e a paleta `Filhote` no topo |
| Nome, nível e XP do filhote | `plains_progression.json` | `creatures.wolf_pup`, `xp.hunt_per_level.wolf_pup` |

**Regras:**
- vitais: `design/gdd/plains-progression.md` §3.3.1;
- lobos: `design/gdd/fauna-lobo.md` §3.12.

**Código:**
- vitais: `src/Progression/RecoveryRules.cs`;
- lobos: `src/Creatures/WolfPackBrain.cs` e `Wolf.cs`.

## 5. Atenção para os testes antigos

Alguns testes zeram `KiRegen` para medir o Ki (`NovidadesCheck`, `TechCheck`, `AtributosCheck`). Com o Ki abaixo de
50%, a recuperação paga com Vigor pode atrapalhar essas medidas. Se falharem, use `Player.Recovery = null` neles.

## 6. Compilação

`dotnet build`: **0 erros, 4 avisos** (os 4 antigos).
