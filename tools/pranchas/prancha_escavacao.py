"""Prancha da escavação (T10), feita direto das definições de arte do jogo.

Lê os mapas de pixels e a paleta de src/Elements/Solo/EscavacaoArt.cs (pistas e buracos), o veio de cobre pequeno e
médio de src/Elements/Minerios/cobre/, a cor do veio de cada minério em assets/data/elements/minerios/, as cores do
chão de src/Plains/ChunkGround.cs (relva, lama, o chão remexido do javali e seus cascos) e o ícone do sílex e da raiz de
src/Game/ItemIcons.cs, e escreve uma página HTML que desenha tudo em canvas, pixel a pixel. O chão do javali e as
pegadas seguem o mesmo código do jogo (ChunkGround.DrawRooted, PegadaArt). A pá na bolsa copia PaArt.Icon.
Mude o desenho e rode de novo:

    python tools/pranchas/prancha_escavacao.py

Saída: user-docs/relatorios/2026-11-30-t10-prancha-escavacao.html
"""
import glob
import json
import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ART = os.path.join(ROOT, "src", "Elements", "Solo", "EscavacaoArt.cs")
GROUND = os.path.join(ROOT, "src", "Plains", "ChunkGround.cs")
ICONS = os.path.join(ROOT, "src", "Game", "ItemIcons.cs")
ORES = os.path.join(ROOT, "assets", "data", "elements", "minerios")
VEINS = os.path.join(ROOT, "src", "Elements", "Minerios")
OUT = os.path.join(ROOT, "user-docs", "relatorios", "2026-11-30-t10-prancha-escavacao.html")


def read(p):
    with open(p, encoding="utf-8") as f:
        return f.read()


def forms(src):
    out = {}
    for m in re.finditer(r"internal static readonly PixelForma (\w+) = new\((-?\d+), (-?\d+),\s*((?:\"[^\"]*\",?\s*)+)\);", src):
        out[m.group(1)] = {"x": int(m.group(2)), "y": int(m.group(3)), "rows": re.findall(r"\"([^\"]*)\"", m.group(4))}
    return out


def vein_art(path):
    src = read(path)
    m = re.search(r"new string\[\] \{(.*?)\},(.*?)\)\s*\{", src, re.S)
    pal = re.findall(r"#[0-9a-fA-F]{6}", m.group(1))
    rows = re.findall(r"\"([^\"]*)\"", m.group(2))
    name = re.search(r"<summary>(.*?)</summary>", src).group(1)
    return {"pal": pal, "rows": rows, "name": name}


def icon_ops(src, case):
    m = re.search(r'case "' + case + r'":[^\n]*\n(.*?)break;', src, re.S)
    ops = []
    for k, args in re.findall(r"\b([OR])\(([^()]*)\)", m.group(1)):
        parts = [a.strip() for a in args.split(",")]
        nums = [float(x) for x in parts[:4]]
        col = parts[4].strip('"') if k == "R" else "#2a2118"
        ops.append([k] + nums + [col])
    return ops


art = read(ART)
F = forms(art)
pal = re.findall(r"#[0-9a-fA-F]{6}", re.search(r"Paleta =\s*\{(.*?)\};", art, re.S).group(1))
ground = read(GROUND)
gc = dict(re.findall(r"(\w+) = new\(\"(#[0-9a-fA-F]{6})\"\)", ground))
icons = read(ICONS)
veins = {}
for f in sorted(glob.glob(os.path.join(ORES, "*", "*.json"))):
    d = json.load(open(f, encoding="utf-8"))
    if "grande" not in d["id"]:
        veins[d["id"]] = {"name": d["name"], "vein": d.get("look", {}).get("vein", "#b0a07a")}
data = {
    "forms": F, "pal": pal, "ground": gc,
    "cobreP": vein_art(os.path.join(VEINS, "cobre", "VeioCobrePequenaArt.cs")),
    "cobreM": vein_art(os.path.join(VEINS, "cobre", "VeioCobreMediaArt.cs")),
    "silex": icon_ops(icons, "silex"), "raiz": icon_ops(icons, "raiz_amarga"),
    "veins": veins,
}

HTML = r"""<!doctype html>
<html lang="pt-BR"><head><meta charset="utf-8"><title>Prancha da escavação</title>
<style>
body{background:#1c1a16;color:#ece5d0;font:14px/1.5 system-ui,sans-serif;margin:0;padding:16px}
h1{font-size:20px;margin:0 0 4px}h2{font-size:16px;margin:22px 0 6px;color:#a6f2e2}
p{max-width:880px;margin:4px 0}.row{display:flex;flex-wrap:wrap;gap:14px;align-items:flex-start}
figure{margin:0;background:#26231d;border:1px solid #3a352c;border-radius:6px;padding:8px}
figcaption{font-size:12px;color:#c9bfa6;max-width:260px}canvas{image-rendering:pixelated;display:block}
code{color:#ffd166}table{border-collapse:collapse;font-size:12px}td,th{border:1px solid #3a352c;padding:3px 6px;text-align:left}
</style></head><body>
<h1>Prancha da escavação (T10)</h1>
<p>Desenhada pixel a pixel a partir de <code>src/Elements/Solo/EscavacaoArt.cs</code> (pistas e buracos), dos veios de cobre de
<code>src/Elements/Minerios/cobre/</code> e das cores do chão de <code>src/Plains/ChunkGround.cs</code>. O chão do javali e as
pegadas seguem o código do jogo. Gerada por <code>python tools/pranchas/prancha_escavacao.py</code>; não abre o jogo.</p>

<h2>1. No tamanho do jogo (1 pixel do jogo = 1 pixel aqui, e o mesmo a 3×)</h2>
<p>Da esquerda para a direita, na relva: terra fofa com raiz (pista vegetal) · pedrinhas na falha com o cobre embaixo (verde-água) ·
pedrinhas comuns (pedra solta) · o chão que o javali fuçou, com os cascos · uma pegada de javali · uma pegada de coelho.</p>
<div class="row"><figure><canvas id="cena1"></canvas><figcaption>1×</figcaption></figure>
<figure><canvas id="cena3"></canvas><figcaption>3×</figcaption></figure></div>

<h2>2. O buraco, do primeiro golpe ao esgotado (3×)</h2>
<p>Raspado (golpe começado) · aberto com o veio de cobre em pé dentro (a pá só limpa; a picareta minera) · aberto com sílex no fundo
(algo para recolher com E, com brilho) · aberto com raiz · vazio (já recolhido) · assentado (um buraco vazio sem veio, depois de
<code>close_after_days</code> dias).</p>
<div class="row"><figure><canvas id="buracos"></canvas></figure></div>

<h2>3. Ampliado (8×)</h2>
<div class="row" id="zoom"></div>

<h2>4. A cor das pedrinhas por minério</h2>
<p>As pedrinhas da pista mineral tomam a cor do veio que está embaixo (<code>look.vein</code> de cada jazida). Quem conhece o desenho
do minério reconhece o cobre antes de cavar; o Rastreamento confirma ao examinar.</p>
<div class="row" id="cores"></div>

<h2>5. A pá na bolsa (8×)</h2>
<div class="row"><figure><canvas id="pas"></canvas><figcaption>Pá Velha (bronze com azinhavre, cabo rachado) · Pá Lapidada (pedra polida, cabo de bambu). Desenho: <code>src/Elements/Tools/PaArt.cs</code>.</figcaption></figure></div>

<script>
const D = __DATA__;
const P = D.pal, G = D.ground;
function hash(seed, x, y, salt){ // PlainsGenerator.Hash
  let h = (Math.imul(seed>>>0, 0x9E3779B1) ^ Math.imul(x>>>0, 0x85EBCA77) ^ Math.imul(y>>>0, 0xC2B2AE3D) ^ Math.imul(salt>>>0, 0x27D4EB2F))>>>0;
  h ^= h>>>15; h = Math.imul(h, 0x2C1B3C6D)>>>0; h ^= h>>>12; h = Math.imul(h, 0x297A2D39)>>>0; h ^= h>>>15; return h>>>0;
}
function px(ctx, s, x, y, w, h, c, a){ ctx.globalAlpha = a ?? 1; ctx.fillStyle = c; ctx.fillRect(Math.round(x)*s, Math.round(y)*s, w*s, h*s); ctx.globalAlpha = 1; }
function lighten(hex, k){ const n = parseInt(hex.slice(1),16); let r=n>>16,g=(n>>8)&255,b=n&255; r+= (255-r)*k; g+=(255-g)*k; b+=(255-b)*k; return `rgb(${r|0},${g|0},${b|0})`; }
function form(ctx, s, ox, oy, f, pal, side, alpha){
  f.rows.forEach((row, j) => { for (let i = 0; i < row.length; i++) { const ch = row[i]; if (ch === '.') continue;
    const x = f.x + i; const dx = side > 0 ? x : -x - 1; px(ctx, s, ox + dx, oy + f.y + j, 1, 1, pal[ch.charCodeAt(0) - 97], alpha); } });
}
function pebbles(vein){ const p = P.slice(); if (vein) { p[9] = vein; p[10] = lighten(vein, 0.45); } return p; }
function grass(ctx, s, w, h){ px(ctx, s, 0, 0, w, h, G.Ground); for (let i = 0; i < w*h/40; i++){ const g = hash(7, i, 3, 11); px(ctx, s, g % w, (g>>8) % h, 2, 1, (g&1)? G.Ground2 : G.Tuft); } }
function rooted(ctx, s, x, y, v){ px(ctx, s, x-11, y-6, 22, 11, G.Rooted); for (let i=0;i<6;i++){ const g=hash(v,i,0,904); px(ctx, s, x-10+g%18, y-5+(g>>>8)%9, 3+(g>>>4)%3, 2, (g&1)===0? G.RootedDark : G.MudWet); }
  for (let i=0;i<5;i++){ const g=hash(v,i,1,905); const xx=x-24+i*11+g%4, yy=y+6+(g>>>6)%8-(i%2)*5; px(ctx,s,xx,yy,2,2,G.RootedDark); px(ctx,s,xx+3,yy,2,2,G.RootedDark); } }
function hoof(ctx, s, x, y){ const c="#2a2219", l="#5e4a34"; px(ctx,s,x-1+3,y-1-2,2,3,c); px(ctx,s,x-1+3,y-1+2,2,3,c); px(ctx,s,x-1-3,y-1-2,2,2,l); px(ctx,s,x-1-3,y-1+2,2,2,l); }
function paw(ctx, s, x, y){ const c="#2a2219", l="#5e4a34"; px(ctx,s,x-1,y-1-2,2,2,c); px(ctx,s,x-1+3,y-1+2,2,2,c); px(ctx,s,x+6,y,1,1,l); }
function vein(ctx, s, x, y, art){ const w = art.rows[0].length, h = art.rows.length; px(ctx, s, x - Math.max(4, w>>1), y-2, Math.max(4, w>>1)*2, 3, 'rgba(0,0,0,0.25)');
  art.rows.forEach((row, j) => { for (let i = 0; i < row.length; i++){ const ch=row[i]; if (ch==='.') continue; px(ctx, s, x - (w>>1) + i, y - h + j, 1, 1, art.pal[ch.charCodeAt(0)-97]); } }); }
function icon(ctx, s, x, y, ops){ ops.forEach(o => { if (o[0]==='O') px(ctx, s, x+o[1]-1, y+o[2]-1, o[3]+2, o[4]+2, o[5]); else px(ctx, s, x+o[1], y+o[2], o[3], o[4], o[5]); }); }

function scene(id, s){
  const W = 230, H = 50, c = document.getElementById(id); c.width = W*s; c.height = H*s; const x = c.getContext('2d');
  grass(x, s, W, H);
  form(x, s, 18, 30, D.forms.SinalVegetal, P, 1);
  form(x, s, 52, 30, D.forms.SinalMineral, pebbles(D.veins.minerio_cobre_pequena.vein), 1);
  form(x, s, 86, 30, D.forms.SinalMineral, pebbles(null), -1);
  rooted(x, s, 140, 24, 3);
  hoof(x, s, 190, 30); paw(x, s, 212, 30);
}
scene('cena1', 1); scene('cena3', 3);

(function(){ const s = 3, W = 250, H = 46, c = document.getElementById('buracos'); c.width = W*s; c.height = H*s; const x = c.getContext('2d'); grass(x, s, W, H);
  form(x, s, 16, 30, D.forms.Raspado, P, 1);
  form(x, s, 56, 30, D.forms.Aberto, P, 1); vein(x, s, 56, 31, D.cobreP);
  form(x, s, 98, 30, D.forms.Aberto, P, -1); icon(x, s, 98, 28, D.silex);
  form(x, s, 140, 30, D.forms.Aberto, P, 1); icon(x, s, 140, 28, D.raiz);
  form(x, s, 182, 30, D.forms.Vazio, P, 1);
  form(x, s, 224, 30, D.forms.Assentado, P, 1, 0.55);
})();

const zoom = document.getElementById('zoom');
function tile(label, draw, w, h){ const s = 8, f = document.createElement('figure'), c = document.createElement('canvas'); c.width = w*s; c.height = h*s; const x = c.getContext('2d'); grass(x, s, w, h); draw(x, s); f.appendChild(c); const cap = document.createElement('figcaption'); cap.textContent = label; f.appendChild(cap); zoom.appendChild(f); }
tile('Terra fofa com raiz (SinalVegetal)', (x,s) => form(x, s, 10, 14, D.forms.SinalVegetal, P, 1), 20, 18);
tile('Pedrinhas na falha, cobre embaixo (SinalMineral)', (x,s) => form(x, s, 12, 12, D.forms.SinalMineral, pebbles(D.veins.minerio_cobre_pequena.vein), 1), 24, 16);
tile('Raspado', (x,s) => form(x, s, 10, 10, D.forms.Raspado, P, 1), 20, 14);
tile('Aberto com o cobre (' + D.cobreP.name + ')', (x,s) => { form(x, s, 16, 24, D.forms.Aberto, P, 1); vein(x, s, 16, 25, D.cobreP); }, 32, 30);
tile('Aberto com o cobre médio (' + D.cobreM.name + ')', (x,s) => { form(x, s, 18, 26, D.forms.Aberto, P, 1); vein(x, s, 18, 27, D.cobreM); }, 36, 32);
tile('Vazio', (x,s) => form(x, s, 16, 10, D.forms.Vazio, P, 1), 32, 14);
tile('Assentado (meio transparente)', (x,s) => form(x, s, 10, 8, D.forms.Assentado, P, 1, 0.55), 22, 12);
tile('Chão do javali (comparação)', (x,s) => rooted(x, s, 26, 10, 3), 52, 24);

const cores = document.getElementById('cores');
Object.entries(D.veins).forEach(([id, v]) => { if (!id.endsWith('_pequena')) return; const s = 6, f = document.createElement('figure'), c = document.createElement('canvas'); c.width = 22*s; c.height = 10*s; const x = c.getContext('2d'); grass(x, s, 22, 10); form(x, s, 11, 7, D.forms.SinalMineral, pebbles(v.vein), 1); f.appendChild(c); const cap = document.createElement('figcaption'); cap.textContent = id.replace('minerio_','').replace('_pequena','') + ' · ' + v.vein; f.appendChild(cap); cores.appendChild(f); });

(function(){ const s = 8, c = document.getElementById('pas'); c.width = 34*s; c.height = 20*s; const x = c.getContext('2d'); x.fillStyle = '#26231d'; x.fillRect(0,0,c.width,c.height);
  function pa(cx, cy, old){ const hd = old? '#6a4e34':'#7fae5d', bl = old? '#9a7448':'#b8b6ac', li = old? '#d8c49a':'#e6e4da', ink='#2a2118';
    [[-3,-8,6,1],[-1,-7,2,8],[-3,1,6,6]].forEach(o => px(x, s, cx+o[0]-1, cy+o[1]-1, o[2]+2, o[3]+2, ink));
    px(x,s,cx-3,cy-8,6,1,'#4e3824'); px(x,s,cx-1,cy-7,2,8,hd); px(x,s,cx,cy-7,1,8, old?'#5a3e28':'#5f8f4a');
    px(x,s,cx-3,cy+1,6,5,bl); px(x,s,cx-2,cy+6,4,1,bl); px(x,s,cx-3,cy+1,1,5,li);
    if (old){ px(x,s,cx+1,cy+3,1,1,'#5f8f72'); px(x,s,cx-1,cy+5,1,1,'#5f8f72'); px(x,s,cx,cy-3,1,1,ink); } else px(x,s,cx+1,cy+2,1,1,'#ffffff'); }
  pa(9, 10, true); pa(25, 10, false); })();
</script>
<h2>6. Onde mudar</h2>
<table><tr><th>O quê</th><th>Onde</th></tr>
<tr><td>Pista vegetal, pista mineral, buraco (raspado, aberto, vazio, assentado), cores</td><td><code>src/Elements/Solo/EscavacaoArt.cs</code> (um mapa de letras por desenho; a paleta em <code>Paleta</code>)</td></tr>
<tr><td>Cor das pedrinhas de cada minério</td><td><code>look.vein</code> em <code>assets/data/elements/minerios/&lt;material&gt;/*.json</code></td></tr>
<tr><td>Pá na mão e na bolsa</td><td><code>src/Elements/Tools/PaArt.cs</code>; a Pá Velha caída: <code>src/Plains/Pickup.cs</code> (caso <code>OldShovel</code>)</td></tr>
<tr><td>Solo, pistas por habitat, achados e pesos, veios por habitat, buracos que fecham</td><td><code>assets/data/plains/plains_escavacao.json</code></td></tr>
</table>
</body></html>
"""

with open(OUT, "w", encoding="utf-8") as f:
    f.write(HTML.replace("__DATA__", json.dumps(data, ensure_ascii=False)))
print("ok:", OUT)
