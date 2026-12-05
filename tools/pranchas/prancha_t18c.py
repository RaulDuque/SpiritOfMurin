"""Prancha da T18c (materiais raros), feita das definições de arte e dos números do jogo, antes do código de jogo.

Lê:
- o colete (src/Elements/Roupas/ColeteCascaFerroArt.cs), o colete de lobo para comparar, a túnica verde e a cabeça;
- os ícones (src/Elements/Itens/IconesPecasRarasArt.cs; jade_bruta e obsidiana em src/Game/ItemIcons.cs; o couro em
  src/Elements/Itens/IconesPeleArt.cs).
O desenho na mão do Machado de Jade e da Lâmina de Obsidiana é transcrito de MachadoJadeArt.cs e LaminaObsidianaArt.cs
(as mesmas linhas e retângulos). A comparação no pinheiro usa uma cópia fiel de ToolKiRules.Plan (src/Items/ToolKi.cs)
com os números de combat_techniques.json → ki_reinforce.tool.

    python tools/pranchas/prancha_t18c.py

Saída: user-docs/relatorios/2026-12-04-t18c-prancha-materiais-raros.html
"""
import json
import math
import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "user-docs", "relatorios", "2026-12-04-t18c-prancha-materiais-raros.html")


def read(p):
    with open(os.path.join(ROOT, p), encoding="utf-8") as f:
        return f.read()


def rows(src, name):
    m = re.search(r"(?:string\[\] " + name + r"\s*=|" + name + r" =>)\s*\{(.*?)\};", src, re.S)
    return re.findall(r"\"([^\"]*)\"", m.group(1))


def pal(src, name="Colors"):
    m = re.search(name + r" = new\([^)]*\)\s*\{(.*?)\};", src, re.S)
    return {k: v for k, v in re.findall(r"\['(.)'\] = new\(\"(#[0-9a-fA-F]{6})\"\)", m.group(1))}


def palette_text(t):
    out = {}
    for par in t.split():
        if len(par) >= 4 and par[1] == "=":
            out[par[0]] = par[2:].lstrip("*")
    return out


# ---- figures -------------------------------------------------------------------------------------------------------
head_src = read("src/Elements/Corpo/CabecaArt.cs")
HEAD = {"front": rows(head_src, "Front"), "back": rows(head_src, "BackRows"), "side": rows(head_src, "Side"), "pal": pal(head_src, "Palette")}
tv = read("src/Elements/Roupas/TunicaVerdeArt.cs")
TUNICA = {"front": rows(tv, "FrontRows"), "back": rows(tv, "BackRowsM"), "side": rows(tv, "SideRows"), "pal": pal(tv),
          "cloth": pal(tv)["r"], "shade": pal(tv)["m"], "cuff": pal(tv)["t"], "cuffside": pal(tv)["d"], "cuffline": "#d49b27"}


def vest(path):
    c = read(path)
    return {**TUNICA, "front": rows(c, "FrontRows"), "back": rows(c, "BackRowsM"), "side": rows(c, "SideRows"), "pal": {**TUNICA["pal"], **pal(c)}}


OPTS = {"tunica": TUNICA, "colete_pele": vest("src/Elements/Roupas/ColetePeleArt.cs"),
        "colete_casca_ferro": vest("src/Elements/Roupas/ColeteCascaFerroArt.cs")}

# ---- icons ---------------------------------------------------------------------------------------------------------
ICONS = {}
raras = read("src/Elements/Itens/IconesPecasRarasArt.cs")
for iid, body, ptxt in re.findall(r'\["(\w+)"\] = new\(new\[\]\s*\{(.*?)\},\s*"([^"]*)"\)', raras, re.S):
    ICONS[iid] = {"rows": re.findall(r'"([^"]*)"', body), "pal": palette_text(ptxt)}
ii = read("src/Game/ItemIcons.cs")
for iid in ("jade_bruta", "obsidiana"):
    m = re.search(r'\["' + iid + r'"\] = new\(new\[\] \{(.*?)\}, Pal\((.*?)\)\)\)', ii)
    ICONS[iid] = {"rows": re.findall(r'"([^"]*)"', m.group(1)), "pal": dict(re.findall(r"\('(.)', \"(#[0-9a-fA-F]{6})\"\)", m.group(2)))}
pele = read("src/Elements/Itens/IconesPeleArt.cs")
ICONS["couro_casca_ferro"] = {"rows": rows(pele, "CouroGrosso"), "pal": palette_text(re.search(r'CascaFerro = "([^"]*)"', pele).group(1))}
ICONS["machado_pedra"] = {"rows": ["..abb.....", ".abbbbtt..", "abbbbbhh..", "abbbbbhh..", "abbbbbhh..", ".abbbbtt..", "..abb.hh..",
                                   "......hh..", "......hh..", "......hh..", "......hH..", "......HH.."],
                          "pal": {"a": "#e8e6dc", "b": "#8c8a80", "h": "#7a5a3a", "H": "#5a3e28", "t": "#c8b48a"}}


# ---- the hand drawings (transcribed from the Art files) ------------------------------------------------------------
def bres(x0f, y0f, x1f, y1f, c, w=1):
    x0, y0, x1, y1 = (int(round(v)) for v in (x0f, y0f, x1f, y1f))
    dx, dy = abs(x1 - x0), -abs(y1 - y0)
    sx, sy = (1 if x0 < x1 else -1), (1 if y0 < y1 else -1)
    err, out = dx + dy, []
    for _ in range(200):
        out.append([x0 - (w >> 1), y0 - (w >> 1), w, w, c])
        if x0 == x1 and y0 == y1:
            break
        e2 = 2 * err
        if e2 >= dy:
            err += dy; x0 += sx
        if e2 <= dx:
            err += dx; y0 += sy
    return out


def rect(x, y, w, h, c):
    return [[int(round(x)), int(round(y)), w, h, c]]


SWORD_LINE = 20  # px from the hand to the sword's tip in the board (the game's pose sets it; the ratio is what matters)
WOOD, WOODSHADE = "#7a5a3a", "#5a3e28"


def jade_axe(hand, d):
    j, js, je, bd = "#3fae7e", "#1f6e4c", "#a6f2c8", "#c9b48a"
    L = 0.55 * SWORD_LINE
    h = (hand[0] + d[0] * L, hand[1] + d[1] * L); n = (-d[1], d[0])
    ops = bres(*hand, *h, WOOD, 2) + bres(hand[0], hand[1] + 1, h[0], h[1] + 1, WOODSHADE, 1)
    ops += bres(h[0] - d[0] - n[0], h[1] - d[1] - n[1], h[0] - d[0] + n[0] * 4, h[1] - d[1] + n[1] * 4, js, 1)
    ops += bres(h[0] - n[0], h[1] - n[1], h[0] + n[0] * 4, h[1] + n[1] * 4, j, 3)
    ops += bres(h[0] + n[0] * 5 - d[0], h[1] + n[1] * 5 - d[1], h[0] + n[0] * 5 + d[0], h[1] + n[1] * 5 + d[1], je, 1)
    ops += rect(h[0] - d[0] * 2, h[1] - d[1] * 2, 2, 2, bd)
    return ops


def stone_axe(hand, d):
    st, se, bd = "#8c8a80", "#d6d4ca", "#c8b48a"
    L = 0.55 * SWORD_LINE
    h = (hand[0] + d[0] * L, hand[1] + d[1] * L); n = (-d[1], d[0])
    ops = bres(*hand, *h, WOOD, 2) + bres(hand[0], hand[1] + 1, h[0], h[1] + 1, WOODSHADE, 1)
    ops += bres(h[0] - n[0], h[1] - n[1], h[0] + n[0] * 4, h[1] + n[1] * 4, st, 3)
    ops += bres(h[0] + n[0] * 4 - d[0], h[1] + n[1] * 4 - d[1], h[0] + n[0] * 4 + d[0], h[1] + n[1] * 4 + d[1], se, 1)
    ops += rect(h[0] - d[0] * 2, h[1] - d[1] * 2, 2, 2, bd)
    return ops


def obsidian(hand, d):
    g, gl, tl, gr, wr = "#2a2430", "#8a6ab8", "#e0d0ff", "#5c3a1e", "#c9b48a"
    L = 0.65 * SWORD_LINE
    tip = (hand[0] + d[0] * L, hand[1] + d[1] * L); n = (-d[1], d[0])
    off = (math.copysign(1, n[0]), 0) if abs(n[0]) > abs(n[1]) else (0, math.copysign(1, n[1]))
    ops = bres(hand[0] + d[0] * 2, hand[1] + d[1] * 2, *tip, g, 2)
    ops += bres(hand[0] + d[0] * 4 + off[0], hand[1] + d[1] * 4 + off[1], tip[0] - d[0] * 2 + off[0], tip[1] - d[1] * 2 + off[1], gl, 1)
    ops += rect(*tip, 1, 1, tl) + rect(hand[0] - 1, hand[1] - 1, 3, 3, gr) + rect(hand[0] + d[0] * 1.5, hand[1] + d[1] * 1.5, 1, 1, wr)
    return ops


def stone_knife(hand, d):
    L = 0.4 * SWORD_LINE
    tip = (hand[0] + d[0] * L, hand[1] + d[1] * L)
    return bres(*hand, *tip, "#8c8a80", 2) + rect(hand[0] - 1, hand[1] - 1, 3, 3, "#5c3a1e")


DIRS = [("→", (1, 0)), ("↘", (0.7071, 0.7071)), ("↓", (0, 1)), ("↑", (0, -1)), ("←", (-1, 0))]
HANDS = {name: [{"cap": cap, "ops": f((0, 0), d)} for cap, d in DIRS]
         for name, f in [("machado_jade", jade_axe), ("machado_pedra", stone_axe), ("lamina_obsidiana", obsidian), ("faca_pedra", stone_knife)]}

# ---- the comparison at the pine (a faithful copy of ToolKiRules) ---------------------------------------------------
EPS = 0.0001
ct = json.loads(read("assets/data/combat_techniques.json"))["ki_reinforce"]["tool"]
KI_PER_HIT, WORK_MULT = ct.get("ki_per_hit", 6), ct.get("work_mult", 1.5)
PINE = json.loads(read("assets/data/elements/arvores/pinheiro.json"))["toughness"]
CONDUCTION_CAP = 0.4


def fewest(left, power, reinforced, m):
    if left <= EPS:
        return 0
    for t in range(1, 999):
        r = min(t, reinforced)
        if power * (r * m + t - r) >= left - EPS:
            return t
    return 999


def saves(left, power, reinforced, m):
    if reinforced <= 0 or m <= 1 or left <= EPS:
        return False
    best = fewest(left, power, reinforced, m)
    for r in range(0, reinforced + 1):
        if fewest(left, power, r, m) == best:
            return r > 0
    return True


def plan(reinforce, left, power, ki, dur, wear_plain, wear_r, kph):
    strikes = rein = 0; ki_used = wear = 0.0; breaks = -1
    while left > EPS and dur > EPS and strikes < 999:
        affordable = 999 if kph <= 0 else math.floor((ki + EPS) / kph)
        on = reinforce and saves(left, power, max(1, affordable), WORK_MULT) and ki + EPS >= kph
        strikes += 1
        if on:
            rein += 1; ki_used += kph; ki -= kph; work, w = power * WORK_MULT, wear_r
        else:
            work, w = power, wear_plain
        left -= work
        wear += min(w, dur); dur -= w
        if dur <= EPS:
            dur = 0; breaks = strikes
    return {"strikes": strikes, "rein": rein, "ki": ki_used, "wear": wear, "finishes": left <= EPS, "breaks": breaks, "dur": dur}


def ki_per_hit(conduction):
    """The one place of the rounding (EquipBonus.KiCost in the game): base × (1 − conduction, capped), rounded, at least 1."""
    return max(1, round(KI_PER_HIT * (1 - min(CONDUCTION_CAP, conduction))))


AXES = [
    {"id": "machado_pedra", "name": "Machado de Pedra", "power": 1, "dur": 60, "max": 60, "cond": 0, "note": "a referência da T05b"},
    {"id": "machado_lapidado", "name": "Machado Lapidado", "power": 2, "dur": 150, "max": 150, "cond": 0, "note": "mesma força do jade, sem condução"},
    {"id": "machado_jade", "name": "Machado de Jade", "power": 2, "dur": 150, "max": 150, "cond": 0.15, "note": "proposta: força 2 e condução 15%"},
    {"id": "machado_jade", "name": "Machado de Jade quase quebrando", "power": 2, "dur": 3, "max": 150, "cond": 0.15, "note": "3/150: quebra no 2º golpe reforçado, que ainda conta"},
]
COMPARE = []
for a in AXES:
    kph = ki_per_hit(a["cond"])
    COMPARE.append({**a, "kph": kph, "plain": plan(False, PINE, a["power"], 60, a["dur"], 1, 2, kph),
                    "rein": plan(True, PINE, a["power"], 60, a["dur"], 1, 2, kph)})

MODEL = {"head": HEAD, "opts": OPTS, "icons": ICONS, "hands": HANDS, "compare": COMPARE, "pine": PINE, "kph": KI_PER_HIT,
         "body": {"pants": "#3b352c", "shade": "#cbb37c", "boots": "#1c1915", "gold": "#d49b27", "skin": "#e2b58e",
                  "skinshade": "#c48b6c", "outline": "#17130e"}}

HTML = r"""<!doctype html>
<html lang="pt-BR">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>T18c · Materiais raros</title>
<style>
  :root { --bg:#1b1914; --ink:#ece5d0; --dim:#a39e8c; --jade:#6fd8d2; --card:#26231c; --rec:#ffd166; --line:#3a3528; --good:#8fd694; --bad:#f08a7a; }
  @media (prefers-color-scheme: light) { :root:not([data-theme="dark"]) { --bg:#f4efe2; --ink:#2a251c; --dim:#5f584a; --jade:#1d7a6e; --card:#fffaf0; --rec:#9a6a00; --line:#d8cfb8; --good:#2e7d32; --bad:#b23a2a; } }
  body { margin:0; background:var(--bg); color:var(--ink); font:15px/1.5 system-ui, "Segoe UI", sans-serif; }
  header { padding:16px; border-bottom:1px solid var(--line); }
  h1 { font-size:20px; margin:0 0 6px; } h2 { font-size:18px; margin:26px 16px 6px; color:var(--jade); }
  p, li { color:var(--dim); max-width:1050px; } p { margin:4px 16px; } ul { margin:4px 16px; }
  .bar { display:flex; gap:14px; flex-wrap:wrap; margin-top:8px; }
  select { background:var(--card); color:var(--ink); border:1px solid var(--line); padding:4px 8px; font:inherit; border-radius:4px; }
  .cards { display:flex; flex-direction:column; gap:16px; padding:8px 16px 16px; }
  .card { background:var(--card); border:1px solid var(--line); border-radius:6px; padding:12px; overflow-x:auto; }
  .card h3 { margin:0 0 4px; font-size:16px; }
  canvas { image-rendering:pixelated; display:block; }
  .row { display:flex; gap:12px; flex-wrap:wrap; align-items:flex-end; }
  .cap { font-size:12px; color:var(--dim); text-align:center; }
  table { border-collapse:collapse; margin:6px 16px; } td, th { border:1px solid var(--line); padding:4px 8px; font-size:14px; text-align:left; vertical-align:top; }
  .num { text-align:right; font-variant-numeric:tabular-nums; }
  .rare { color:var(--rec); font-weight:600; } .good { color:var(--good); } .bad { color:var(--bad); }
  code { font-size:13px; }
</style>
</head>
<body>
<header>
  <h1>T18c · Prancha dos materiais raros (antes do código de jogo)</h1>
  <div>Tudo aqui foi montado a partir dos arquivos de arte e dos números do jogo. O jogo não foi aberto: nada foi capturado. Suas decisões: <b>1 C</b> (nada se fabrica antes do ferreiro: as peças ficam no Laboratório e na Inspeção até a T15), <b>2</b> atributos por raridade de cada exemplar, com teto de <b>+5</b> por atributo somando as peças, <b>3 A</b> (este conjunto) e <b>4 B</b> (a condução vale para o Reforço e o Disparo).</div>
  <div class="bar">
    <label>Tamanho: <select id="scale"><option value="1">real ×1</option><option value="2">janela ×2</option><option value="4" selected>ampliado ×4</option></select></label>
    <label>Fundo: <select id="bg"><option value="#4a5a3a" selected>relva</option><option value="#6b5a40">terra</option><option value="#23262b">caverna</option></select></label>
  </div>
</header>

<h2>1 · As três peças a 1× e ampliadas, com a origem dos ingredientes</h2>
<div class="cards">
  <div class="card"><h3>Machado de Jade · ferramenta (machado)</h3>
    <div class="row"><div data-icon="machado_jade"></div><div data-icon="machado_pedra"></div><div data-hand="machado_jade"></div><div data-hand="machado_pedra"></div></div>
    <p><b>Material:</b> Jade da Carpa Celeste (<code>jade_bruta</code>, ícone publicado <span data-icon-inline="jade_bruta"></span>). <b>Origem jogável:</b> os veios publicados <code>minerio_jade_pequena</code> (Escama de Jade) e <code>minerio_jade_media</code> (Leque da Carpa) no Bosque do Orvalho, nas margens e entre os arbustos, e <code>minerio_jade_grande</code> (Cauda da Ascensão) nas grutas, masmorras e túmulos. Todos com a picareta.</p>
    <p><b>Receita proposta (abre no ferreiro, T15):</b> 2 Jade da Carpa Celeste + 1 Tora + 1 Tira de Amarração. <b>Por que escolher:</b> o jade conduz o Ki, então o Reforço da ferramenta custa menos por golpe. Corta como o Machado Lapidado (força 2, 150 de durabilidade).</p></div>
  <div class="card"><h3>Lâmina de Obsidiana · arma curta</h3>
    <div class="row"><div data-icon="lamina_obsidiana"></div><div data-hand="lamina_obsidiana"></div><div data-hand="faca_pedra"></div></div>
    <p><b>Material:</b> Obsidiana do Portão Sombrio (<code>obsidiana</code>, ícone publicado <span data-icon-inline="obsidiana"></span>). <b>Origem jogável:</b> os veios publicados <code>minerio_obsidiana_pequena</code> (Farpa do Umbral) e <code>minerio_obsidiana_media</code> (Pilares do Silêncio) na encosta dos lobos, e <code>minerio_obsidiana_grande</code> (Portão Sem Sombra) nas grutas, masmorras e túmulos.</p>
    <p><b>Receita proposta (T15):</b> 2 Obsidiana + 1 Galho Rijo + 1 Tira de Amarração. <b>Por que escolher:</b> corta fundo e quebra fácil. Dano 3 por corte (a espada dá 2, a faca 1), 2 cortes no combo, alcance 24, só 45 de durabilidade.</p></div>
  <div class="card"><h3>Colete Casca-de-Ferro · roupa (corpo)</h3>
    <div class="row"><div data-icon="colete_casca_ferro"></div><div data-icon="couro_casca_ferro"></div></div>
    <div class="row" data-fig="colete_casca_ferro"></div>
    <p class="cap" style="text-align:left">Para comparar, o Colete de Couro de Lobo (T19):</p>
    <div class="row" data-fig="colete_pele"></div>
    <p><b>Material:</b> Couro Casca-de-Ferro (<code>couro_casca_ferro</code>). <b>Origem jogável:</b> a carcaça do Javali Casca-de-Ferro (raro: 1 em 50 javalis, fora o do lamaçal da clareira), esfolada com Esfolar Adepto, ou Iniciante guiando o Ki.</p>
    <p><b>Receita proposta (T15):</b> 1 Couro Casca-de-Ferro + 2 Tiras de Amarração + 1 Agulha de Osso, que se gasta. <b>Por que escolher:</b> uma couraça. Defesa 16% (o colete de lobo dá 10%) e 200 de durabilidade (o de lobo, 120), mas pesa mais: +14% de Vigor por corte e por passo (o de lobo, +8%). Fica aberto na frente, como o de lobo, então a silhueta aprovada se mantém.</p></div>
</div>

<h2>2 · A identidade de cada material (<code>assets/data/materiais/propriedades.json</code>)</h2>
<table>
<tr><th>Material</th><th>Propriedade</th><th>O que empresta à peça</th><th>Atributos que o sorteio favorece</th><th>Nesta entrega</th></tr>
<tr><td>Jade da Carpa Celeste</td><td>conduz o Ki</td><td>condução 15%: o Reforço da ferramenta e o de combate, e o Disparo, custam menos Ki, só com a peça que age</td><td>KI, INT</td><td>Machado de Jade</td></tr>
<tr><td>Obsidiana do Portão Sombrio</td><td>corta fundo, quebra fácil</td><td>dano alto, durabilidade baixa (nos números da peça)</td><td>FOR, AGI</td><td>Lâmina de Obsidiana</td></tr>
<tr><td>Couro Casca-de-Ferro</td><td>couraça</td><td>defesa e durabilidade altas, mais peso (nos números da peça)</td><td>CON, VIT</td><td>Colete Casca-de-Ferro</td></tr>
<tr><td>Minério de Ferro, Cobre, Couro Rúnico, Pelo Lunar, Pluma Leve, Presa Pesada</td><td>resiste; conduz um pouco e gasta rápido; guarda Ki; sorte da lua; o ar segue; força bruta</td><td colspan="2">ficam na tabela com <code>"estado": "futuro"</code>, para o ferreiro (T15) e as próximas peças</td><td>—</td></tr>
</table>

<h2>3 · A comparação no pinheiro inteiro (o que a bolsa vai mostrar)</h2>
<p>O pinheiro tem __PINE__ de trabalho. O cálculo é o mesmo do golpe (<code>ToolKiRules.Plan</code>): considera o trabalho que resta no alvo, a durabilidade da peça e a regra econômica publicada (o reforço só nos golpes que poupam uma batida), que continua como está, aguardando a sua opinião. O Ki por golpe reforçado é __KPH__. Com condução, ele é arredondado num lugar só: Ki × (1 − condução, até 40%), arredondado, no mínimo 1.</p>
<table id="cmp"><tr><th>Peça (durabilidade)</th><th>Comum: golpes · Ki · desgaste</th><th>Reforçado: golpes · Ki · desgaste</th><th>Ki por golpe reforçado</th><th>De onde vem a diferença</th></tr></table>
<p><b>A vantagem que vem do jade</b> é a coluna do Ki: o Lapidado e o Jade têm a mesma força, e o Reforço sai 12 → 10 de Ki no pinheiro. A diferença para o Machado de Pedra (6 → 3 golpes) vem da força 2, não do material. Se um exemplar do Machado de Jade tiver atributos sorteados, a bolsa mostra também "FOR +0 → +2", por exemplo.</p>

<h2>4 · Raridade de cada exemplar (<code>assets/data/materiais/raridade.json</code>)</h2>
<table>
<tr><th>Raridade</th><th class="num">Chance</th><th>Atributos sorteados</th><th>Valor de cada um</th><th>Exemplo de Machado de Jade na bolsa</th></tr>
<tr><td>Comum</td><td class="num">60%</td><td>nenhum</td><td>—</td><td>Machado de Jade · condução 15%</td></tr>
<tr><td>Incomum</td><td class="num">25%</td><td>1</td><td>+1 a +2</td><td>Machado de Jade · Incomum · KI +2</td></tr>
<tr><td>Raro</td><td class="num">10%</td><td>2</td><td>+1 a +3</td><td>Machado de Jade · Raro · KI +3 · FOR +1</td></tr>
<tr><td>Épico</td><td class="num">4%</td><td>3 ou 4</td><td>+2 a +4</td><td>Machado de Jade · Épico · KI +4 · INT +3 · AGI +2</td></tr>
<tr><td>Lendário</td><td class="num">0,9%</td><td>5 ou 6</td><td>+3 a +5</td><td>Machado de Jade · Lendário · cinco ou seis atributos</td></tr>
<tr><td class="rare">Celestial</td><td class="num">0,1%</td><td>os 7</td><td>+5 em todos</td><td class="rare">Machado de Jade · Celestial · todos +5</td></tr>
</table>
<ul>
<li>O sorteio acontece quando o exemplar nasce. Ele usa a semente da jornada e o número da unidade, então é reproduzível, e fica gravado na unidade da T18b, junto com o desgaste. Uma jornada antiga carrega com as peças sem atributos.</li>
<li>Os atributos de cada exemplar são escolhidos entre os sete, com peso maior para os do material (o jade puxa KI e INT).</li>
<li>Só as peças de material raro (com <code>"material"</code> nos dados) sorteiam. As de pedra, osso e pele comum nunca sorteiam, para não virar uma fábrica de machados de pedra.</li>
</ul>

<h2>5 · Como o bônus entra na ficha</h2>
<ul>
<li><b>Ordem, num lugar só</b> (<code>EquipBonus</code>): os pontos que você investiu + a soma das peças ativas, com a soma das peças limitada a +5 por atributo. Os valores derivados (Vida e Ki máximos, dano, defesa da CON, crítico…) são calculados desse total a cada leitura. Nada disso vai para o save: o save guarda só as unidades e o que está na mão e no corpo.</li>
<li><b>Peças ativas:</b> a ferramenta ou a arma na mão, a roupa e o chapéu vestidos. Uma peça na bolsa não conta.</li>
<li><b>Ficha:</b> "FOR 3 (+2)". A linha de origem diz de onde veio: "+2 do Machado de Jade (Raro)". Quando o teto corta, aparece "+5 (teto; +7 nas peças)".</li>
<li><b>Sem cura repetível:</b> trocar uma peça que dá VIT ou KI muda só o máximo. A barra nunca enche por isso. Tirar a peça baixa o máximo, e o valor atual fica limitado a ele.</li>
<li><b>Peça quebrada</b> (decisão 1 B da T18b: a ferramenta recusa, a arma dá dano 1, a roupa não protege): <b>não dá bônus</b> de atributo nem condução até o conserto. A ficha diz "Machado de Jade quebrado: sem bônus".</li>
<li><b>Reserva:</b> se a ferramenta quebra e a reserva entra na mão, o golpe que quebrou conta com a peça que quebrou, e a reserva contribui a partir do golpe seguinte.</li>
<li><b>Continuar</b> pelo principal ou pela cópia anterior do Ateliê 06: os bônus são recalculados com as peças daquela gravação, porque não existe bônus gravado.</li>
</ul>

<script>
const M = __MODEL__;
const W = 48, H = 60, OX = 24, OY = 52;
function figure(robeId, view) {
  const ops = [];
  const R = (x, y, w, h, c) => ops.push([Math.round(x), Math.round(y), w, h, c]);
  const line = (x0f, y0f, x1f, y1f, c, w) => {
    let x0 = Math.round(x0f), y0 = Math.round(y0f), x1 = Math.round(x1f), y1 = Math.round(y1f);
    const dx = Math.abs(x1 - x0), dy = -Math.abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1; let err = dx + dy;
    for (let n = 0; n < 200; n++) { R(x0 - (w >> 1), y0 - (w >> 1), w, w, c); if (x0 === x1 && y0 === y1) break; const e2 = 2 * err; if (e2 >= dy) { err += dy; x0 += sx; } if (e2 <= dx) { err += dx; y0 += sy; } }
  };
  const paint = (rows, left, top, mirror, pal) => {
    for (let y = 0; y < rows.length; y++) { const row = rows[y];
      for (let s = 0; s < row.length;) { const ch = row[s]; let e = s + 1; while (e < row.length && row[e] === ch) e++;
        if (ch !== '.') { const off = mirror ? row.length - e : s; R(left + off, top + y, e - s, 1, pal[ch]); } s = e; } }
  };
  const robe = M.opts[robeId], B = M.body;
  const side = view === 'right' || view === 'left', back = view === 'back', s = view === 'left' ? -1 : 1, mirror = view === 'left';
  const fx = side ? s : 0, fy = side ? 0 : (back ? -1 : 1), nx = -fy, sy = -25, headY = -41;
  const key = back ? 'back' : side ? 'side' : 'front';
  const sleeve = (front, sh, hand) => {
    if (side) {
      if (front) { line(sh[0], sh[1], hand[0], hand[1], B.outline, 5); line(sh[0], sh[1], hand[0], hand[1], robe.shade, 3); line(sh[0], sh[1], hand[0], hand[1], robe.cloth, 2); R(hand[0] - 2, hand[1] - 3, 4, 2, robe.cuffside); R(hand[0] - 2, hand[1] - 1, 4, 1, robe.cuffline); }
      else { line(sh[0], sh[1], hand[0], hand[1], B.outline, 4); line(sh[0], sh[1], hand[0], hand[1], robe.shade, 2); R(hand[0] - 1, hand[1] - 1, 2, 2, robe.cuffside); }
    } else {
      line(sh[0], sh[1], hand[0], hand[1], robe.shade, 4); line(sh[0], sh[1], hand[0], hand[1], robe.cloth, 2);
      if (front) { const mx = Math.round((sh[0] + hand[0]) / 2), my = Math.round((sh[1] + hand[1]) / 2); R(mx - 1, my + 1, 3, 2, robe.shade); }
      R(hand[0] - 1, hand[1] - 2, 3, 2, robe.cuff);
    }
  };
  const backArm = () => {
    if (side) { const sh = [s * 2, sy + 2], hand = [s * 2 + s * 2.5, sy + 8.5]; sleeve(false, sh, hand); R(hand[0], hand[1], 2, 2, B.skinshade); }
    else { const sh = [-nx * 6, sy + 2], hand = [-nx * 6 - nx * 1 - fx, sy + 9]; sleeve(false, sh, hand); R(hand[0], hand[1], 2, 2, B.skin); }
  };
  const frontArm = () => { const hand = side ? [-s, sy + 9] : [nx * 7 + fx * 3, sy + 9]; sleeve(true, [side ? -s : nx * 6, sy + 2], hand); R(hand[0], hand[1], 2, 2, B.skin); };
  const boot = left => { const top = -8; R(left, top, 4, 7, B.pants); R(left, top + 3, 4, 1, B.shade); R(left - 1, top + 6, 6, 2, B.boots); R(left + 1, top + 6, 2, 1, B.gold); };
  if (side || back) backArm();
  if (back) frontArm();
  if (side) { boot(-4); boot(-2); } else { boot(-6); boot(2); }
  paint(robe[key], side ? -8 : -10, -27, mirror, robe.pal);
  const hd = M.head; paint(hd[key], -6, headY, mirror, hd.pal);
  const tail = side ? -s * 9 : back ? 8 : -8; line(0, headY + 3, tail / 2, headY + 4, hd.pal.t, 1); line(tail / 2, headY + 4, tail, headY + 7, hd.pal.j, 1);
  if (!back) { if (!side) backArm(); frontArm(); }
  return ops;
}
function canvasOps(ops, w, h, ox, oy, k, bg, outline) {
  const c = document.createElement('canvas'); c.width = w * k; c.height = h * k; c.style.width = w * k + 'px'; c.style.height = h * k + 'px';
  const g = c.getContext('2d'); g.fillStyle = bg; g.fillRect(0, 0, c.width, c.height);
  if (outline) { g.fillStyle = outline; ops.forEach(([x, y, ww, hh]) => g.fillRect((ox + x - 1) * k, (oy + y - 1) * k, (ww + 2) * k, (hh + 2) * k)); }
  ops.forEach(([x, y, ww, hh, col]) => { g.fillStyle = col; g.fillRect((ox + x) * k, (oy + y) * k, ww * k, hh * k); });
  return c;
}
function iconOps(id) {
  const ic = M.icons[id], ops = [];
  ic.rows.forEach((row, y) => { for (let x = 0; x < row.length; x++) if (row[x] !== '.') ops.push([x, y, 1, 1, ic.pal[row[x]]]); });
  return { ops, w: Math.max(...ic.rows.map(r => r.length)), h: ic.rows.length };
}
function box(c, text) { const b = document.createElement('div'); const cap = document.createElement('div'); cap.className = 'cap'; cap.textContent = text; b.append(c, cap); return b; }
const NAMES = { machado_jade: 'Machado de Jade', machado_pedra: 'Machado de Pedra', lamina_obsidiana: 'Lâmina de Obsidiana', faca_pedra: 'Faca de Pedra', colete_casca_ferro: 'Colete Casca-de-Ferro', couro_casca_ferro: 'Couro Casca-de-Ferro', jade_bruta: 'Jade', obsidiana: 'Obsidiana' };
function draw() {
  const k = +document.getElementById('scale').value, bg = document.getElementById('bg').value, ol = M.body.outline;
  document.querySelectorAll('[data-icon]').forEach(el => {
    const { ops, w, h } = iconOps(el.dataset.icon); el.innerHTML = '';
    el.append(box(canvasOps(ops, w + 4, h + 4, 2, 2, Math.max(2, k), '#2b2620', ol), 'ícone · ' + NAMES[el.dataset.icon]));
  });
  document.querySelectorAll('[data-icon-inline]').forEach(el => {
    const { ops, w, h } = iconOps(el.dataset.iconInline); el.innerHTML = ''; const c = canvasOps(ops, w + 2, h + 2, 1, 1, 2, '#2b2620', ol); c.style.display = 'inline-block'; c.style.verticalAlign = 'middle'; el.append(c);
  });
  document.querySelectorAll('[data-hand]').forEach(el => {
    el.innerHTML = ''; const row = document.createElement('div'); row.className = 'row';
    M.hands[el.dataset.hand].forEach(v => row.append(box(canvasOps(v.ops, 32, 32, 16, 16, k, bg, ol), v.cap)));
    el.append(row); const cap = document.createElement('div'); cap.className = 'cap'; cap.textContent = 'na mão · ' + NAMES[el.dataset.hand]; el.append(cap);
  });
  document.querySelectorAll('[data-fig]').forEach(el => {
    el.innerHTML = '';
    [['front', 'frente'], ['back', 'costas'], ['right', 'perfil →'], ['left', '← perfil']].forEach(([v, name]) => el.append(box(canvasOps(figure(el.dataset.fig, v), W, H, OX, OY, k, bg, ol), name)));
  });
}
const t = document.getElementById('cmp');
const f = p => `${p.strikes} · ${p.ki} · ${p.wear}` + (p.breaks > 0 ? ` <span class="bad">(quebra no ${p.breaks}º)</span>` : '') + (p.finishes ? '' : ' <span class="bad">(não termina)</span>');
M.compare.forEach(a => { const tr = document.createElement('tr'); tr.innerHTML = `<td>${a.name} (${a.dur}/${a.max})</td><td class="num">${f(a.plain)}</td><td class="num">${f(a.rein)}</td><td class="num">${a.kph}${a.cond ? ` <span class="good">(−${Math.round(a.cond * 100)}% jade)</span>` : ''}</td><td>${a.note}</td>`; t.append(tr); });
document.getElementById('scale').onchange = draw; document.getElementById('bg').onchange = draw; draw();
</script>
</body>
</html>
"""

with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
    fh.write(HTML.replace("__MODEL__", json.dumps(MODEL, ensure_ascii=False)).replace("__PINE__", str(PINE)).replace("__KPH__", str(KI_PER_HIT)))
print("ok", OUT)
for a in COMPARE:
    print(a["name"], a["dur"], "plain", a["plain"]["strikes"], a["plain"]["ki"], a["plain"]["wear"], "| rein", a["rein"]["strikes"], a["rein"]["ki"], a["rein"]["wear"], a["rein"]["breaks"], "kph", a["kph"])
