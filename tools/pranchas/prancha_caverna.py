"""Prancha da caverna (T11), feita direto das definições de arte do jogo.

Lê os mapas de pixels e as paletas dos bichos de src/Elements/Fauna/ (TexugoArt, AranhaArt, UrsoArt, LoboCavernaArt,
MorcegoArt), os números de assets/data/caverna/caverna.json (distância do ataque, tempo de aviso, luz), as cores do chão
de src/Elements/Solo/CavernaArt.cs e as medidas e cores da boca de src/Elements/Rocks/BocaCavernaArt.cs, e escreve uma
página HTML que desenha tudo em canvas, pixel a pixel, com a escuridão e a luz do personagem por cima.
Mude o desenho e rode de novo:

    python tools/pranchas/prancha_caverna.py

Saída: user-docs/relatorios/2026-12-01-t11-prancha-caverna.html
"""
import json
import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FAUNA = os.path.join(ROOT, "src", "Elements", "Fauna")
SOLO = os.path.join(ROOT, "src", "Elements", "Solo", "CavernaArt.cs")
BOCA = os.path.join(ROOT, "src", "Elements", "Rocks", "BocaCavernaArt.cs")
DATA = os.path.join(ROOT, "assets", "data", "caverna", "caverna.json")
OUT = os.path.join(ROOT, "user-docs", "relatorios", "2026-12-01-t11-prancha-caverna.html")
SPECIES = [("texugo", "TexugoArt"), ("aranha", "AranhaArt"), ("urso", "UrsoArt"), ("lobo_caverna", "LoboCavernaArt"), ("morcego", "MorcegoArt")]


def read(p):
    with open(p, encoding="utf-8") as f:
        return f.read()


def art(cls):
    src = read(os.path.join(FAUNA, cls + ".cs"))
    pal = re.findall(r"#[0-9a-fA-F]{6}", re.search(r"Paleta \{ get; \} = \{(.*?)\};", src, re.S).group(1))
    forms = {}
    for m in re.finditer(r"internal static readonly PixelForma (\w+) = new\((-?\d+), (-?\d+),\s*((?:\"[^\"]*\",?\s*)+)\);", src):
        forms[m.group(1)] = {"x": int(m.group(2)), "y": int(m.group(3)), "rows": re.findall(r"\"([^\"]*)\"", m.group(4))}
    eye = re.search(r"Olho => (\d+)", src)
    lit = re.search(r"OlhoAceso => \"(#[0-9a-fA-F]{6})\"", src)
    return {"pal": pal, "forms": forms, "eye": int(eye.group(1)) if eye else 6, "lit": lit.group(1) if lit else "#fff2a0"}


def colors(path):
    return dict(re.findall(r"(\w+) = new\(\"(#[0-9a-fA-F]{6})\"\)", read(path)))


boca_src = read(BOCA)
consts = dict((k, float(v)) for k, v in re.findall(r"(LarguraMeia|Altura|BocaMeia|BocaAltura) = (\d+)", boca_src))
data = {
    "arts": {sid: art(cls) for sid, cls in SPECIES},
    "species": json.load(open(DATA, encoding="utf-8"))["species"],
    "light": json.load(open(DATA, encoding="utf-8"))["light"],
    "solo": colors(SOLO), "boca": colors(BOCA), "bocaK": consts,
}

HTML = r"""<!doctype html>
<html lang="pt-BR"><head><meta charset="utf-8"><title>Prancha da caverna</title>
<style>
body{background:#141317;color:#ece5d0;font:14px/1.5 system-ui,sans-serif;margin:0;padding:16px}
h1{font-size:20px;margin:0 0 4px}h2{font-size:16px;margin:22px 0 6px;color:#a6f2e2}
p{max-width:900px;margin:4px 0}.row{display:flex;flex-wrap:wrap;gap:12px;align-items:flex-start}
figure{margin:0;background:#1f1d22;border:1px solid #3a352c;border-radius:6px;padding:8px}
figcaption{font-size:12px;color:#c9bfa6;max-width:300px}canvas{image-rendering:pixelated;display:block}
code{color:#ffd166}label{font-size:13px}
</style></head><body>
<h1>Prancha da caverna (T11)</h1>
<p>Feita pixel a pixel a partir das classes de arte em <code>src/Elements/Fauna/</code> e dos números de
<code>assets/data/caverna/caverna.json</code>. Gerada por <code>python tools/pranchas/prancha_caverna.py</code>; não abre o jogo.
O fundo é o chão da caverna, com a escuridão da caverna (<code>light.tint</code>) e a luz do personagem
(<code>light.player_radius</code>) vinda da esquerda, como na hora em que você se aproxima.</p>
<p><label><input type="checkbox" id="escuro" checked> escuridão e luz do personagem</label> ·
<label><input type="checkbox" id="assist" checked> assistência de combate (faixa de ameaça e anel da abertura)</label></p>

<h2>1. "Vai atacar" × "agora posso entrar" — cada bicho nas cinco fases (1× e 4×)</h2>
<p>Repouso · percepção · <b>aviso</b> (o corpo avisa, os olhos acendem, a faixa vermelha cresce, o "!") · ataque ·
<b>recuperação</b> (de costas ou recuando, poeira; o anel verde-jade da abertura).</p>
<div id="bichos"></div>

<h2>2. A boca na Planície (1× e 2×)</h2>
<p>Rocha cinzenta com musgo, o rebaixo escuro no meio, as lajes até a soleira e a pedra alta e clara com a faixa ocre,
que se vê de longe. Desenho: <code>src/Elements/Rocks/BocaCavernaArt.cs</code>.</p>
<div class="row"><figure><canvas id="boca1"></canvas><figcaption>1×</figcaption></figure><figure><canvas id="boca2"></canvas><figcaption>2×</figcaption></figure></div>

<script>
const D = __DATA__;
const S = D.solo;
const FASES = [["Repouso","repouso"],["Percepcao","percepção"],["Aviso","aviso"],["Ataque","ataque"],["Recuperacao","recuperação"]];
function px(c, s, x, y, w, h, col, a){ c.globalAlpha = a ?? 1; c.fillStyle = col; c.fillRect(Math.round(x)*s, Math.round(y)*s, w*s, h*s); c.globalAlpha = 1; }
function hash(x, y){ let h = (Math.imul(x, 73856093) ^ Math.imul(y, 19349663)) >>> 0; return h; }
function floor(c, s, w, h){ for (let y = 0; y < h; y += 8) for (let x = 0; x < w; x += 8){ const hh = hash(x/8|0, y/8|0); px(c, s, x, y, 8, 8, (hh & 3) === 0 ? S.Pedra2 : S.Pedra); if (((hh>>>3) % 5) === 0) px(c, s, x + (hh>>>5)%7, y + (hh>>>9)%7, 1, 1, S.Pinta); if (((hh>>>12) % 11) === 0) px(c, s, x + (hh>>>14)%5, y + (hh>>>17)%7, 3, 1, S.Fenda); } }
function forma(c, s, ox, oy, f, pal, lado){ f.rows.forEach((row, j) => { for (let i = 0; i < row.length; i++){ const ch = row[i]; if (ch === '.') continue; const x = f.x + i; const dx = lado > 0 ? x : -x - 1; px(c, s, ox + dx, oy + f.y + j, 1, 1, pal[ch.charCodeAt(0) - 97]); } }); }
function pick(a, fase, t){ if (a.forms[fase]) return a.forms[fase]; if (a.forms.Pendurado) return (fase === 'Repouso' || fase === 'Percepcao') ? a.forms.Pendurado : ((t|0) % 2 ? a.forms.Asa2 : a.forms.Asa1); return a.forms.Repouso; }
function dark(c, s, w, h, lx, ly){
  if (!document.getElementById('escuro').checked) return;
  const L = D.light, r = L.player_radius;
  // the tint over everything, lifted by the light (a radial gradient), as the CanvasModulate × PointLight do in the game
  const img = c.getImageData(0, 0, w*s, h*s), d = img.data;
  const t = [parseInt(L.tint.slice(1,3),16)/255, parseInt(L.tint.slice(3,5),16)/255, parseInt(L.tint.slice(5,7),16)/255];
  for (let y = 0; y < h*s; y++) for (let x = 0; x < w*s; x++){
    const dx = x/s - lx, dy = y/s - ly, k = Math.max(0, 1 - Math.hypot(dx, dy) / r) * L.player_energy;
    const i = (y*w*s + x)*4; for (let ch = 0; ch < 3; ch++) d[i+ch] = Math.min(255, d[i+ch] * (t[ch] + k));
  }
  c.putImageData(img, 0, 0);
}
function bang(c, s, x, y){ px(c,s,x-2,y-9,4,7,'#16140f'); px(c,s,x-2,y-1,4,3,'#16140f'); px(c,s,x-1,y-8,2,5,'#e0402e'); px(c,s,x-1,y,2,1,'#e0402e'); }
function scene(id, sp, s){
  const a = D.arts[sp], d = D.species[sp], W = 360, H = d.attack === 'revoada' ? 70 : 74;
  const cv = document.createElement('canvas'); cv.width = W*s; cv.height = H*s; const c = cv.getContext('2d');
  floor(c, s, W, H);
  const assist = document.getElementById('assist').checked;
  FASES.forEach(([f, nome], k) => {
    const x = 36 + k*70, y = H - 14, lit = f === 'Aviso' || f === 'Ataque';
    const pal = a.pal.slice(); if (lit) pal[a.eye] = a.lit;
    const alt = d.attack === 'revoada' ? 26 : 0;
    if (assist && f === 'Aviso' && d.damage > 0){ c.globalAlpha = 0.36; c.fillStyle = '#e0503a'; c.fillRect((x)*s, (y - d.body_radius)*s, Math.min(60, d.attack_distance*0.75)*s, d.body_radius*2*s); c.globalAlpha = 1; }
    px(c, s, x - 8, y - 1, 16, 3, '#000', 0.3);
    forma(c, s, x, y - alt, pick(a, f, k), pal, f === 'Recuperacao' && d.attack !== 'bote' ? -1 : 1);
    if (f === 'Aviso' && d.damage > 0) bang(c, s, x, y - alt - (sp === 'urso' ? 24 : 14));
    if (assist && f === 'Recuperacao' && d.damage > 0){ c.strokeStyle = 'rgba(111,216,210,0.8)'; c.lineWidth = s; c.beginPath(); c.arc(x*s, y*s, (d.body_radius + 4)*s, 0, Math.PI*2); c.stroke(); }
    if (f === 'Recuperacao' && d.attack !== 'revoada') for (let i = 0; i < 4; i++) px(c, s, x + 6 + i*4, y - 2 - (i%2)*2, 2, 2, '#9a958a', 0.5);
  });
  dark(c, s, W, H, 8, H - 20);
  return cv;
}
function draw(){
  const host = document.getElementById('bichos'); host.innerHTML = '';
  Object.keys(D.arts).forEach(sp => {
    const d = D.species[sp], row = document.createElement('div'); row.className = 'row';
    [1, 4].forEach(s => { const f = document.createElement('figure'); f.appendChild(scene('c'+sp+s, sp, s)); const cap = document.createElement('figcaption');
      cap.textContent = s === 1 ? `${d.name} — ${s}×` : `${d.name} — ${s}× · aviso ${d.warn_seconds}s · alcance ${d.reach}px · ataque ${d.attack_distance}px · abertura ${d.recover_seconds}s`; f.appendChild(cap); row.appendChild(f); });
    host.appendChild(row);
  });
}
function boca(id, s){
  const B = D.boca, K = D.bocaK, W = K.LarguraMeia, H = K.Altura, cw = 260, ch = 130, ox = 120, oy = 100;
  const c = document.getElementById(id); c.width = cw*s; c.height = ch*s; const g = c.getContext('2d');
  px(g, s, 0, 0, cw, ch, '#4c5a3e');
  for (let i = 0; i < 120; i++){ const h = hash(i, 7); px(g, s, h % cw, (h>>>8) % ch, 2, 1, (h&1) ? '#526142' : '#65774c'); }
  const R = (x, y, w, hh, col) => px(g, s, ox + x, oy + y, w, hh, col);
  for (let i = 0; i < 6; i++){ const x = -18 + (i*13) % 34, y = 4 + (i*7) % 18; R(x-1, y-1, 10, 6, B.Contorno); R(x, y, 8, 4, B.Laje); R(x, y, 8, 1, B.Luz); }
  R(-W-1, -H*0.62-1, W*2+2, H*0.62+2, B.Contorno); R(-W, -H*0.62, W*2, H*0.62, B.Rocha);
  R(-W*0.78-1, -H-1, W*1.56+2, H*0.42+2, B.Contorno); R(-W*0.78, -H, W*1.56, H*0.42, B.Rocha);
  R(-W*0.78, -H, W*1.56, 2, B.Luz); R(-W, -H*0.62, W*2, 2, B.Luz);
  for (let i = 0; i < 5; i++) R(-W + 6 + (i*131) % (W*2-16), -H*0.62 + 1, 5 + i%3, 2, B.Musgo);
  R(-W, -4, W*2, 4, B.Sombra);
  const M = K.BocaMeia, MA = K.BocaAltura;
  R(-M-2, -MA-2, M*2+4, MA+2, B.Contorno); R(-M, -MA, M*2, MA, B.BocaBorda); R(-M+4, -MA+6, M*2-8, MA-6, B.BocaFundo);
  R(-M+2, -MA-4, M*2-4, 3, B.Contorno); R(-M-3, -2, M*2+6, 3, B.Laje);
  const mx = W - 6; R(mx-1, -88, 14, 88, B.Contorno); R(mx, -87, 12, 87, B.MarcoC); R(mx+8, -87, 4, 87, B.Luz); R(mx, -87, 12, 2, '#ffffff'); R(mx, -64, 12, 5, B.Ocre);
}
document.getElementById('escuro').onchange = draw; document.getElementById('assist').onchange = draw;
draw(); boca('boca1', 1); boca('boca2', 2);
</script>
<h2>3. Onde mudar</h2>
<p>Silhueta e cores: os mapas de letras e a <code>Paleta</code> de cada classe em <code>src/Elements/Fauna/</code>
(<code>TexugoArt</code>, <code>AranhaArt</code>, <code>UrsoArt</code>, <code>LoboCavernaArt</code>, <code>MorcegoArt</code>).
Alcance, tempo de aviso, distância do ataque e recuperação: <code>caverna.json → species.&lt;id&gt;</code>
(<code>reach</code>, <code>warn_seconds</code>, <code>attack_distance</code>, <code>recover_seconds</code>). A luz: <code>caverna.json → light</code>.</p>
</body></html>
"""

with open(OUT, "w", encoding="utf-8") as f:
    f.write(HTML.replace("__DATA__", json.dumps(data, ensure_ascii=False)))
print("ok:", OUT)
