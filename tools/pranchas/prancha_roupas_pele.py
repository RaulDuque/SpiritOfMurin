"""Prancha do gorro e do colete de pele (T19), feita direto das definições de arte do jogo.

Lê a cabeça (src/Elements/Corpo/CabecaArt.cs), a túnica verde (src/Elements/Roupas/TunicaVerdeArt.cs), o chapéu de
bambu (src/Elements/Capacetes/ChapeuBambuArt.cs) e, quando já existem, o gorro e o colete
(src/Elements/Capacetes/GorroPeleArt.cs, src/Elements/Roupas/ColetePeleArt.cs). Os rascunhos das opções ficam aqui
embaixo (OPCOES). Monta o espadachim parado nas 4 vistas na mesma ordem de camadas do jogo (Player.DrawFighter: pernas,
roupa, cabeça, chapéu, braços, contorno de 1 px) e escreve uma página HTML que desenha tudo em canvas, pixel a pixel.

    python tools/pranchas/prancha_roupas_pele.py

Saída: user-docs/relatorios/2026-12-02-t19-prancha-roupas-pele.html
"""
import json
import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "user-docs", "relatorios", "2026-12-02-t19-prancha-roupas-pele.html")


def read(p):
    with open(os.path.join(ROOT, p), encoding="utf-8") as f:
        return f.read()


def rows(src, name):
    m = re.search(r"(?:string\[\] " + name + r"\s*=|" + name + r" =>)\s*\{(.*?)\};", src, re.S)
    return re.findall(r"\"([^\"]*)\"", m.group(1))


def pal(src, name="Colors"):
    m = re.search(name + r" = new\([^)]*\)\s*\{(.*?)\};", src, re.S)
    return {k: v for k, v in re.findall(r"\['(.)'\] = new\(\"(#[0-9a-fA-F]{6})\"\)", m.group(1))}


head_src = read("src/Elements/Corpo/CabecaArt.cs")
HEAD = {"front": rows(head_src, "Front"), "back": rows(head_src, "BackRows"), "side": rows(head_src, "Side"),
        "pal": pal(head_src, "Palette")}
tv = read("src/Elements/Roupas/TunicaVerdeArt.cs")
TUNICA = {"front": rows(tv, "FrontRows"), "back": rows(tv, "BackRowsM"), "side": rows(tv, "SideRows"), "pal": pal(tv),
          "cloth": pal(tv)["r"], "shade": pal(tv)["m"], "cuff": pal(tv)["t"], "cuffside": pal(tv)["d"], "cuffline": "#d49b27"}
cb = read("src/Elements/Capacetes/ChapeuBambuArt.cs")
CHAPEU = {"front": rows(cb, "Front"), "back": rows(cb, "BackRows"), "side": rows(cb, "Side"), "pal": pal(cb), "cover": 4}


def overlay(base, patch):
    """The tunic with the vest painted over it: '_' in the patch keeps the tunic's pixel."""
    out = []
    for i, b in enumerate(base):
        p = patch[i] if i < len(patch) else "_" * len(b)
        out.append("".join(b[j] if p[j] == "_" else p[j] for j in range(len(b))))
    return out


# ---- the drafts -------------------------------------------------------------------------------------------------
# Gorro de pele (Pele Comum do coelho): copa de couro e pelo pardo, aba virada de pelo creme.
GORRO_PAL = {
    "k": "#4f3d2c",  # sombra da copa
    "m": "#7d6247",  # pelo pardo
    "l": "#a08263",  # luz do pelo
    "x": "#2e2219",  # costura (linha da agulha de osso)
    "g": "#a8977a",  # sombra da aba de pelo
    "f": "#cdbd9e",  # aba de pelo creme
    "F": "#e8dcc2",  # luz da aba
}
GORRO_A = {
    "front": ["......kmmk......",
              ".....kmllmk.....",
              "....kmmllmmk....",
              "...kmmmxmmmmk...",
              "..gfFffFffFffg..",
              "..gggggggggggg.."],
    "back": ["......kmmk......",
             ".....kmmmmk.....",
             "....kmmxmmmk....",
             "...kmmmxmmmmk...",
             "..gffffffffffg..",
             "..gggggggggggg.."],
    "side": [".....kmmk.......",
             "....kmllmk......",
             "...kmmllmmk.....",
             "...kmmmxmmmk....",
             "..gfFffFffFg....",
             "..ggggggggggg..."],
}
# B: o mesmo gorro com orelheiras de pelo que descem dos lados (cobrem o cabelo da lateral)
GORRO_B = {k: v + ext for k, v, ext in [
    ("front", GORRO_A["front"], ["..gf........fg..", "..gf........fg..", "..gf........fg..", "...g........g..."]),
    ("back", GORRO_A["back"], ["..gf........fg..", "..gf........fg..", "..gf........fg..", "...g........g..."]),
    ("side", GORRO_A["side"], ["...gfg..........", "...gfg..........", "...gfg..........", "....g..........."]),
]}

# Colete de couro de lobo (Couro Resistente): couro pardo-acinzentado sem mangas sobre a túnica, gola de pelo cinza do
# lobo e um cordão de tiras na frente. A faixa jade da túnica fica por cima (o colete é cintado).
COLETE_PAL = {
    "b": "#3b2f26",  # sombra funda do couro
    "c": "#5f4c3d",  # couro de lobo
    "e": "#7d6752",  # luz do couro
    "f": "#8a857b",  # pelo cinza do lobo
    "F": "#b4ae9f",  # luz do pelo
    "x": "#c9b48a",  # tira de amarração (cordão)
}
COLETE_A_PATCH = {
    "front": ["....fFFf____fFFf....",
              "...bffcc____ccffe...",
              "...bccce____xceee...",
              "...bcccx____ccceee..",
              "...bccce____xceee...",
              "...bcccx____ccceee..",
              "...bccce____xceee...",
              "....bccc____ccee....",
              "____________________",
              "____________________",
              "____________________",
              "....bccc____ccee....",
              "...bbccc____cceee..."],
    "back": ["....fFFFFFFFFFFf....",
             "...bffccccccccffe...",
             "...bccccccccccceee..",
             "...bcccccbbccccee...",
             "...bcccccbbccccee...",
             "...bccccccccccceee..",
             "...bcccccccccccee...",
             "....bccccccccccc....",
             "____________________",
             "____________________",
             "____________________",
             "....bcccccccccce....",
             "...bbcccccccccce...."],
    "side": ["....fFFFFf______",
             "...bffccce______",
             "...bccccce______",
             "...bccccccx_____",
             "...bccccce______",
             "...bccccccx_____",
             "...bccccce______",
             "________________",
             "________________",
             "________________",
             "....bcccce______",
             "...bbccccce_____"],
}
# B: o mesmo colete fechado na frente (sem a túnica aparecendo no meio), com a gola de pelo mais larga
COLETE_B_PATCH = {
    "front": ["...fFFFFffffFFFFf...",
              "...fffccxccxccfff...",
              "...bccceeccceeee....",
              "...bcccxeeccxeee....",
              "...bccceeccceeee....",
              "...bcccxeeccxeee....",
              "...bccceeccceeee....",
              "....bcccceecceee....",
              "____________________",
              "____________________",
              "____________________",
              "....bcccc__cceee....",
              "...bbcccc__cceee...."],
    "back": COLETE_A_PATCH["back"],
    "side": ["...fFFFFFfF_____",
             "...fffcccce_____",
             "...bccccceex____",
             "...bcccccce_____",
             "...bccccceex____",
             "...bcccccce_____",
             "...bccccceex____",
             "________________",
             "________________",
             "________________",
             "....bcccce______",
             "...bbccccce_____"],
}


def colete(patch):
    return {"front": overlay(TUNICA["front"], patch["front"]), "back": overlay(TUNICA["back"], patch["back"]),
            "side": overlay(TUNICA["side"], patch["side"]), "pal": {**TUNICA["pal"], **COLETE_PAL},
            "cloth": TUNICA["cloth"], "shade": TUNICA["shade"], "cuff": TUNICA["cuff"], "cuffside": TUNICA["cuffside"],
            "cuffline": TUNICA["cuffline"]}


# the pieces as the game draws them, once the files exist (the creator chose A and A on 2026-12-02): the board then shows
# the real rows of GorroPeleArt.cs and ColetePeleArt.cs in the "escolhido" strip
REAL = {}
if os.path.exists(os.path.join(ROOT, "src/Elements/Capacetes/GorroPeleArt.cs")):
    g = read("src/Elements/Capacetes/GorroPeleArt.cs")
    REAL["gorro_jogo"] = {"front": rows(g, "Front"), "back": rows(g, "BackRows"), "side": rows(g, "Side"), "pal": pal(g), "cover": 4}
if os.path.exists(os.path.join(ROOT, "src/Elements/Roupas/ColetePeleArt.cs")):
    c = read("src/Elements/Roupas/ColetePeleArt.cs")
    REAL["colete_jogo"] = {**TUNICA, "front": rows(c, "FrontRows"), "back": rows(c, "BackRowsM"), "side": rows(c, "SideRows"),
                           "pal": {**TUNICA["pal"], **pal(c)}}

OPCOES = {
    "gorro_a": {**GORRO_A, "pal": GORRO_PAL, "cover": 4},
    "gorro_b": {**GORRO_B, "pal": GORRO_PAL, "cover": 4},
    "colete_a": colete(COLETE_A_PATCH),
    "colete_b": colete(COLETE_B_PATCH),
    "tunica": TUNICA,
    "chapeu": CHAPEU,
    **REAL,
}
MODEL = {"head": HEAD, "opts": OPCOES,
         "body": {"pants": "#3b352c", "shade": "#cbb37c", "boots": "#1c1915", "gold": "#d49b27", "skin": "#e2b58e",
                  "skinshade": "#c48b6c", "outline": "#17130e"}}

HTML = r"""<!doctype html>
<html lang="pt-BR">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Gorro e colete de pele</title>
<style>
  :root { --bg:#1b1914; --ink:#ece5d0; --dim:#a39e8c; --jade:#6fd8d2; --card:#26231c; --rec:#ffd166; --line:#3a3528; }
  @media (prefers-color-scheme: light) { :root:not([data-theme="dark"]) { --bg:#f4efe2; --ink:#2a251c; --dim:#5f584a; --jade:#1d7a6e; --card:#fffaf0; --rec:#9a6a00; --line:#d8cfb8; } }
  :root[data-theme="dark"] { --bg:#1b1914; --ink:#ece5d0; --dim:#a39e8c; --jade:#6fd8d2; --card:#26231c; --rec:#ffd166; --line:#3a3528; }
  body { margin:0; background:var(--bg); color:var(--ink); font:15px/1.5 system-ui, "Segoe UI", sans-serif; }
  header { padding:16px; border-bottom:1px solid var(--line); }
  h1 { font-size:20px; margin:0 0 6px; } h2 { font-size:18px; margin:26px 16px 6px; color:var(--jade); }
  p { color:var(--dim); max-width:1000px; margin:4px 16px; }
  .bar { display:flex; gap:14px; flex-wrap:wrap; margin-top:8px; }
  select { background:var(--card); color:var(--ink); border:1px solid var(--line); padding:4px 8px; font:inherit; border-radius:4px; }
  .opts { display:flex; flex-direction:column; gap:18px; padding:8px 16px 24px; }
  .opt { background:var(--card); border:1px solid var(--line); border-radius:6px; padding:12px; overflow-x:auto; }
  .opt h3 { margin:0 0 4px; font-size:16px; } .why { color:var(--dim); margin:0 0 8px; }
  .rec { color:var(--rec); font-weight:600; }
  canvas { image-rendering:pixelated; display:block; }
  .row { display:flex; gap:10px; flex-wrap:wrap; align-items:flex-end; }
  .cap { font-size:12px; color:var(--dim); text-align:center; }
  table { border-collapse:collapse; margin:6px 16px; } td, th { border:1px solid var(--line); padding:4px 8px; font-size:14px; text-align:left; }
  .sw { display:inline-block; width:14px; height:14px; border:1px solid #000; vertical-align:middle; margin-right:4px; }
</style>
</head>
<body>
<header>
  <h1>T19 · Prancha do gorro e do colete de pele</h1>
  <div>Desenhos montados a partir das matrizes do jogo: a sua cabeça, a túnica verde e as camadas na ordem de <code>Player.DrawFighter</code>, com o contorno de 1 px. O espadachim aparece parado e sem arma, nas 4 vistas: frente, costas, perfil à direita e perfil à esquerda. Nada disto foi capturado do jogo, porque nesta rodada o jogo não foi aberto.</div>
  <div class="bar">
    <label>Tamanho: <select id="scale"><option value="1">real ×1</option><option value="2">janela 1280×720 ×2</option><option value="4" selected>ampliado ×4</option><option value="6">ampliado ×6</option></select></label>
    <label>Fundo: <select id="bg"><option value="#4a5a3a" selected>relva</option><option value="#6b5a40">terra</option><option value="#23262b">caverna</option></select></label>
  </div>
</header>

<h2>Escolha do criador (2026-12-02): gorro A e colete A</h2>
<p>Esta faixa é desenhada com as matrizes que ficaram no jogo (<code>GorroPeleArt.cs</code> e <code>ColetePeleArt.cs</code>). As opções abaixo ficam como registro.</p>
<div class="opts"><div class="opt"><h3>No jogo: Colete de Couro de Lobo + Gorro de Pele</h3><div class="row" data-fig="__REALFIG__"></div></div></div>

<h2>Gorro de Pele · espaço cabeça</h2>
<p>A peça é costurada com 1 Pele Comum (coelho), 1 Tira de Amarração e 1 Agulha de Osso, que se gasta (sua decisão 6). A copa é de pelo pardo e a aba virada é de pelo creme. Cobre o coque e a faixa, como o chapéu de bambu, então a fita some enquanto você usa o gorro.</p>
<div class="opts">
  <div class="opt"><h3>A · Gorro redondo com aba de pelo <span class="rec">(recomendado)</span></h3><p class="why">Silhueta curta. A franja e os olhos ficam à mostra, e o cabelo das laterais aparece abaixo da aba.</p><div class="row" data-fig="tunica|gorro_a"></div></div>
  <div class="opt"><h3>B · O mesmo gorro com orelheiras</h3><p class="why">Duas abas de pelo descem pelos lados e cobrem o cabelo da lateral. Fica mais "inverno", mas esconde mais o rosto no perfil.</p><div class="row" data-fig="tunica|gorro_b"></div></div>
  <div class="opt"><h3>Para comparar: chapéu de bambu (T18)</h3><div class="row" data-fig="tunica|chapeu"></div></div>
</div>

<h2>Colete de Couro de Lobo · espaço corpo</h2>
<p>A peça é costurada com 1 Couro Resistente (lobo), 2 Tiras de Amarração e 1 Agulha de Osso, que se gasta. O colete fica por cima da túnica verde, então as mangas, a saia e a faixa jade continuam as da sua túnica. O couro é pardo-acinzentado e a gola tem pelo cinza de lobo. Como o espaço do corpo comporta uma peça só, o desenho do colete já traz a túnica por baixo.</p>
<div class="opts">
  <div class="opt"><h3>A · Colete aberto na frente, com cordão de tiras <span class="rec">(recomendado)</span></h3><p class="why">A gola e o centro marfim da túnica continuam visíveis, então a silhueta aprovada do protagonista se mantém. As tiras em creme amarram a frente.</p><div class="row" data-fig="colete_a|"></div></div>
  <div class="opt"><h3>B · Colete fechado, com a gola de pelo larga</h3><p class="why">O couro cobre o peito inteiro e a túnica aparece só nas mangas e na saia. A peça parece mais armadura, e o espadachim fica mais escuro.</p><div class="row" data-fig="colete_b|"></div></div>
  <div class="opt"><h3>Conjunto: colete A + gorro A</h3><div class="row" data-fig="colete_a|gorro_a"></div></div>
  <div class="opt"><h3>Para comparar: só a túnica verde</h3><div class="row" data-fig="tunica|"></div></div>
</div>

<h2>Cores</h2>
<table id="pal"><tr><th>Peça</th><th>Cores (letra da matriz)</th></tr></table>
<p>Para mudar uma cor depois: <code>GorroPeleArt.Colors</code> e <code>ColetePeleArt.Colors</code> (os arquivos são criados na escolha). Para refazer esta prancha: <code>python tools/pranchas/prancha_roupas_pele.py</code>.</p>

<script>
const M = __MODEL__;
const W = 48, H = 60, OX = 24, OY = 52; // canvas cell and the figure's feet
function figure(robeId, hatId, view) {
  // view: front | back | right | left
  const ops = [];
  const R = (x, y, w, h, c) => ops.push([Math.round(x), Math.round(y), w, h, c]);
  const line = (x0f, y0f, x1f, y1f, c, w) => {
    let x0 = Math.round(x0f), y0 = Math.round(y0f), x1 = Math.round(x1f), y1 = Math.round(y1f);
    const dx = Math.abs(x1 - x0), dy = -Math.abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1; let err = dx + dy;
    for (let n = 0; n < 200; n++) { R(x0 - (w >> 1), y0 - (w >> 1), w, w, c); if (x0 === x1 && y0 === y1) break; const e2 = 2 * err; if (e2 >= dy) { err += dy; x0 += sx; } if (e2 <= dx) { err += dx; y0 += sy; } }
  };
  const paint = (rows, left, top, mirror, pal, skip) => {
    for (let y = skip || 0; y < rows.length; y++) { const row = rows[y];
      for (let s = 0; s < row.length;) { const ch = row[s]; let e = s + 1; while (e < row.length && row[e] === ch) e++;
        if (ch !== '.') { const off = mirror ? row.length - e : s; R(left + off, top + y, e - s, 1, pal[ch]); } s = e; } }
  };
  const robe = M.opts[robeId], hat = hatId ? M.opts[hatId] : null, B = M.body;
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
  const frontArm = () => {
    const hand = side ? [-s, sy + 9] : [nx * 7 + fx * 3, sy + 9];
    sleeve(true, [side ? -s : nx * 6, sy + 2], hand); R(hand[0], hand[1], 2, 2, B.skin);
  };
  const boot = left => { const top = -8; R(left, top, 4, 7, B.pants); R(left, top + 3, 4, 1, B.shade); R(left - 1, top + 6, 6, 2, B.boots); R(left + 1, top + 6, 2, 1, B.gold); };
  if (side || back) backArm();
  if (back) frontArm();
  if (side) { boot(-4); boot(-2); } else { boot(-6); boot(2); }
  paint(robe[key], side ? -8 : -10, -27, mirror, robe.pal);
  const hd = M.head; paint(hd[key], -6, headY, mirror, hd.pal, hat ? hat.cover : 0);
  if (!hat) { const tail = side ? -s * 9 : back ? 8 : -8; line(0, headY + 3, tail / 2, headY + 4, hd.pal.t, 1); line(tail / 2, headY + 4, tail, headY + 7, hd.pal.j, 1); }
  if (hat) paint(hat[key], -8, headY, mirror, hat.pal);
  if (!back) { if (!side) backArm(); frontArm(); }
  return ops;
}
function draw() {
  const k = +document.getElementById('scale').value, bg = document.getElementById('bg').value;
  document.querySelectorAll('[data-fig]').forEach(el => {
    const [robe, hat] = el.dataset.fig.split('|'); el.innerHTML = '';
    [['front', 'frente'], ['back', 'costas'], ['right', 'perfil →'], ['left', '← perfil']].forEach(([v, name]) => {
      const box = document.createElement('div'); const c = document.createElement('canvas');
      c.width = W * k; c.height = H * k; c.style.width = W * k + 'px'; c.style.height = H * k + 'px';
      const g = c.getContext('2d'); g.fillStyle = bg; g.fillRect(0, 0, c.width, c.height);
      const ops = figure(robe || 'tunica', hat, v);
      g.fillStyle = M.body.outline; ops.forEach(([x, y, w, h]) => g.fillRect((OX + x - 1) * k, (OY + y - 1) * k, (w + 2) * k, (h + 2) * k));
      ops.forEach(([x, y, w, h, col]) => { g.fillStyle = col; g.fillRect((OX + x) * k, (OY + y) * k, w * k, h * k); });
      const cap = document.createElement('div'); cap.className = 'cap'; cap.textContent = name;
      box.append(c, cap); el.append(box);
    });
  });
}
const names = { gorro_a: 'Gorro de Pele', colete_a: 'Colete de Couro de Lobo (só as cores novas)' };
const tb = document.getElementById('pal');
[['gorro_a', null], ['colete_a', ['b', 'c', 'e', 'f', 'F', 'x']]].forEach(([id, only]) => {
  const p = M.opts[id].pal, tr = document.createElement('tr');
  tr.innerHTML = '<td>' + names[id] + '</td><td>' + Object.entries(p).filter(([l]) => !only || only.includes(l)).map(([l, c]) => '<span class="sw" style="background:' + c + '"></span>' + l + ' ' + c).join(' · ') + '</td>';
  tb.append(tr);
});
document.getElementById('scale').onchange = draw; document.getElementById('bg').onchange = draw; draw();
</script>
</body>
</html>
"""

with open(OUT, "w", encoding="utf-8", newline="\n") as f:
    real = ("colete_jogo" if "colete_jogo" in REAL else "colete_a") + "|" + ("gorro_jogo" if "gorro_jogo" in REAL else "gorro_a")
    f.write(HTML.replace("__MODEL__", json.dumps(MODEL, ensure_ascii=False)).replace("__REALFIG__", real))
print("ok", OUT)
