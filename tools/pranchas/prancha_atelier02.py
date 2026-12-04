"""Prancha do Atelier 02: itens que se reconhecem pelo desenho e a entrada da Gruta do Eco, feita direto do código do jogo.

Lê src/Elements/Itens/IconesCarneArt.cs, IconesPeleArt.cs e IconesErvaArt.cs (as mesmas grades que o jogo desenha),
o antes (as grades da origin/main em src/Game/ItemIcons.cs, quando o item já tinha grade) e os nomes em
assets/data/plains/plains_items.json. Reproduz o contorno de tinta do ItemIcons (8 vizinhos, sem contorno no vapor) e o
espaço da bolsa (BagPanel: casa de 40 px, ícone ×2 centrado 2 px acima, quantidade embaixo à direita, atalho em cima à
direita) e confere se algum pixel do desenho fica sob as etiquetas. Desenha também a boca da caverna das tabelas de
src/Elements/Rocks/BocaCavernaArt.cs (antes: a origin/main) e confere que os polígonos são válidos, que o recesso da colisão
cabe na abertura e que o ponto de interação fica na soleira.

    python tools/pranchas/prancha_atelier02.py [--png <arquivo.png>]

Saída: user-docs/relatorios/2026-12-03-atelier02-prancha.html (e, com --png, uma imagem ampliada dos ícones).
"""
import json
import os
import re
import subprocess
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "user-docs", "relatorios", "2026-12-03-atelier02-prancha.html")
INK = "#2a2118"
FILES = ["src/Elements/Itens/IconesCarneArt.cs", "src/Elements/Itens/IconesPeleArt.cs", "src/Elements/Itens/IconesErvaArt.cs"]


def read(p):
    with open(os.path.join(ROOT, p), encoding="utf-8") as f:
        return f.read()


def parse_pal(text):
    cores, brilho = {}, ""
    for par in text.split():
        if len(par) < 4 or par[1] != "=":
            continue
        cor = par[2:]
        if cor.startswith("*"):
            brilho += par[0]
            cor = cor[1:]
        cores[par[0]] = cor
    return cores, brilho


def parse_file(src):
    consts = {}
    for name, val in re.findall(r'const string (\w+) = ((?:"[^"]*"\s*\+?\s*|\w+\s*\+?\s*)+);', src):
        parts = re.findall(r'"([^"]*)"|(\w+)', val)
        consts[name] = "".join(s if s else consts.get(w, "") for s, w in parts)
    arrays = {n: re.findall(r'"([^"]*)"', body) for n, body in re.findall(r"string\[\] (\w+) = \{(.*?)\};", src, re.S)}
    out = {}
    for m in re.finditer(r'\["(\w+)"\] = new\((new\[\] \{.*?\}|\w+),\s*("[^"]*"|\w+)\)', src, re.S):
        iid, first, tail = m.group(1), m.group(2), m.group(3)
        rows = re.findall(r'"([^"]*)"', first) if first.startswith("new[]") else arrays[first]
        pal = tail.strip('"') if tail.startswith('"') else consts[tail]
        cores, brilho = parse_pal(pal)
        out[iid] = {"rows": rows, "pal": cores, "glow": brilho}
    return out


def parse_old_grids():
    """The drawings before (only those that were grids in ItemIcons.cs on origin/main)."""
    try:
        src = subprocess.run(["git", "show", "origin/main:src/Game/ItemIcons.cs"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8").stdout
    except Exception:
        return {}
    named = {}
    for name, body in re.findall(r"private static readonly Dictionary<char, string> (\w+) = Pal\((.*?)\);", src):
        named[name] = dict(re.findall(r"\('(.)', \"(#[0-9a-fA-F]{6})\"\)", body))
    old = {}
    for iid, rows, pal in re.findall(r'\["(\w+)"\] = new\(new\[\] \{(.*?)\}, (Pal\(.*?\)\)|\w+)\),', src):
        cores = dict(re.findall(r"\('(.)', \"(#[0-9a-fA-F]{6})\"\)", pal)) if pal.startswith("Pal(") else named.get(pal, {})
        old[iid] = {"rows": re.findall(r'"([^"]*)"', rows), "pal": cores, "glow": ""}
    return old


def cells(g):
    """Same as ItemIcons.Build: {(x, y): colour}, centred on (0, 0), outline first."""
    rows, pal, glow = g["rows"], g["pal"], g["glow"]
    h, w = len(rows), max(len(r) for r in rows)
    ox, oy = -(w // 2), -(h // 2)

    def at(x, y):
        return "." if y < 0 or y >= h or x < 0 or x >= len(rows[y]) else rows[y][x]

    def solid(x, y):
        c = at(x, y)
        return c != "." and c not in glow

    out = {}
    for y in range(-1, h + 1):
        for x in range(-1, w + 1):
            if at(x, y) != ".":
                continue
            if any(solid(x + dx, y + dy) for dy in (-1, 0, 1) for dx in (-1, 0, 1)):
                out[(ox + x, oy + y)] = INK
    for y in range(h):
        for x, ch in enumerate(rows[y]):
            if ch != ".":
                out[(ox + x, oy + y)] = pal.get(ch, "#ff00ff")
    return out


# ---- the Gruta do Eco's mouth (src/Elements/Rocks/BocaCavernaArt.cs) ---------------------------------------------------

def cave_colors(src):
    cols = dict(re.findall(r'(\w+) = new\("(#[0-9a-fA-F]{6})"\)', src))
    for name, r, g, b, a in re.findall(r'(\w+) = new\(([\d.]+)f, ([\d.]+)f, ([\d.]+)f, ([\d.]+)f\)', src):
        cols[name] = "rgba(%d,%d,%d,%s)" % (float(r) * 255, float(g) * 255, float(b) * 255, a)
    return cols


def nums(t):
    return [float(x) for x in re.findall(r"-?\d+(?:\.\d+)?", t)]


def pairs(v):
    return [[v[i], v[i + 1]] for i in range(0, len(v) - 1, 2)]


def parse_cave_new(src):
    cols = cave_colors(src)
    faces_body = src[src.index("Faces ="):src.index("Linhas =")]
    faces = [{"c": cols[c], "p": pairs(nums(xy))} for c, xy in re.findall(r"F\((\w+), ([-\d., ]+)\)", faces_body)]
    lines_body = src[src.index("Linhas ="):src.index("Cascalho =")]
    lines = [{"c": cols[c], "w": float(w), "p": pairs(nums(xy))} for c, w, xy in re.findall(r"L\((\w+), ([\d.]+), ([-\d., ]+)\)", lines_body)]
    gravel = nums(src[src.index("Cascalho ="):src.index("};", src.index("Cascalho ="))])
    marco = marco_faces(src, cols)
    opening = pairs(nums(re.search(r"Abertura = F\(BocaBorda, ([-\d., ]+)\)", src).group(1)))
    consts = dict((k, float(v)) for k, v in re.findall(r"(LarguraMeia|Altura|BocaMeia|BocaAltura) = (\d+)", src))
    return {"faces": faces, "lines": lines, "gravel": [gravel[i:i + 4] for i in range(0, len(gravel), 4)], "marco": marco,
            "opening": opening, "consts": consts, "contorno": cols["Contorno"], "seixo": cols.get("Seixo"), "seixoLuz": cols.get("SeixoLuz")}


def marco_faces(src, cols):
    body = src[src.index("public static void Marco"):]
    body = body[: body.index("DrawSetTransform(Vector2.Zero)")]
    return [{"c": cols[c], "p": pairs(nums(pts))} for c, pts in re.findall(r"Face\(c, (\w+), ((?:new\([-\d., ]+\),? ?)+)\)", body)]


def parse_cave_old():
    try:
        src = subprocess.run(["git", "show", "origin/main:src/Elements/Rocks/BocaCavernaArt.cs"], cwd=ROOT, capture_output=True, text=True, encoding="utf-8").stdout
    except Exception:
        return None
    cols = cave_colors(src)
    draw = src[src.index("public static void Draw"):src.index("public static void Marco")]
    faces = [{"c": cols[c], "p": pairs(nums(pts))} for c, pts in re.findall(r"Face\(c, (\w+), ((?:new\([-\d., ]+\),? ?)+)\)", draw)]
    apron = []
    for i in range(6):  # the old apron of flat stones (v = 0)
        x, y = -18 + (i * 13) % 34, 4 + (i * 7) % 18
        apron.append([x, y])
    return {"faces": faces, "apron": apron, "marco": marco_faces(src, cols), "contorno": cols["Contorno"], "laje": cols["Laje"], "luz": cols["Luz"]}


def seg_cross(a, b, c, d):
    def o(p, q, r):
        v = (q[0] - p[0]) * (r[1] - p[1]) - (q[1] - p[1]) * (r[0] - p[0])
        return (v > 1e-9) - (v < -1e-9)
    return o(a, b, c) * o(a, b, d) < 0 and o(c, d, a) * o(c, d, b) < 0


def self_intersects(p):
    n = len(p)
    for i in range(n):
        for j in range(i + 1, n):
            if abs(i - j) <= 1 or (i == 0 and j == n - 1):
                continue
            if seg_cross(p[i], p[(i + 1) % n], p[j], p[(j + 1) % n]):
                return True
    return False


def inside(pt, poly):
    x, y, c = pt[0], pt[1], False
    for i in range(len(poly)):
        (x1, y1), (x2, y2) = poly[i], poly[(i + 1) % len(poly)]
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1) + x1:
            c = not c
    return c


def cave_checks(cave):
    out = []
    bad = [i for i, f in enumerate(cave["faces"]) if self_intersects(f["p"])]
    out.append(("Polígonos sem cruzamento (o Godot não desenha um polígono que se cruza)", not bad, "todos válidos" if not bad else f"faces {bad} se cruzam"))
    k = cave["consts"]
    b, top = k["BocaMeia"], 18 - k["BocaAltura"]
    corners = [[-b + 0.5, -0.5], [b - 0.5, -0.5], [-b + 0.5, top], [b - 0.5, top]]
    ok = all(inside(c, cave["opening"]) for c in corners)
    out.append((f"O recesso onde se anda (|x| < {b:g}, de y = 0 até y = {top:g}, CaveMouthNode) cabe na abertura desenhada", ok,
                "cabe" if ok else "sai da abertura"))
    ok2 = inside([0, -1], cave["opening"])
    out.append(("O ponto de interação (a origem do nó = CaveMouth.Threshold, E a até InteractRadius + 10 px) fica na soleira, no meio da abertura", ok2, "sim" if ok2 else "não"))
    return out


# the bag's slot (BagPanel.DrawSlot): 40 px cell, 38 px square, icon ×2 at the centre 2 px up; tags 9 px tall
SLOT = 38
COUNT_W = {1: 9, 2: 14}   # ink tag width for "5" and "12" (Silkscreen 8 px: ~5 px per digit + 4)
KEY_W = 8                 # jade tag for "1"


def corner_hits(c):
    cx, cy = SLOT / 2, SLOT / 2 - 2
    hits = []
    for (x, y) in c:
        x0, y0 = cx + x * 2, cy + y * 2
        if x0 + 2 > SLOT - KEY_W and y0 < 9:
            hits.append("atalho")
        if x0 + 2 > SLOT - COUNT_W[2] and y0 + 2 > SLOT - 9:
            hits.append("quantidade")
    return sorted(set(hits))


GROUPS = [
    ("Carnes: crua e assada", ["carne_macia", "carne_macia_assada", "carne_rija", "carne_rija_assada", "carne_ave", "carne_ave_assada",
                               "carne_tartaruga", "carne_tartaruga_assada", "carne_raposa", "carne_raposa_assada", "carne_cervo",
                               "carne_cervo_assada", "carne_lobo", "carne_lobo_assada"]),
    ("Peles e couros dobrados", ["pele_rasgada", "pele_comum", "pele_fina", "pele_raposa_rasgada", "pele_raposa", "pele_raposa_fina",
                                 "pele_prateada_rasgada", "pele_prateada", "couro_resistente_rasgado", "couro_resistente",
                                 "couro_resistente_intacto", "couro_runico", "couro_rasgado", "couro_comum", "couro_grosso",
                                 "couro_macio_rasgado", "couro_macio", "couro_macio_intacto", "couro_casca_ferro"]),
    ("Raízes, cascas e preparos da fogueira", ["raiz_amarga", "casca_salgueiro", "broto_bambu", "caldo_ossos", "cha_erva_agua", "infusao_amarga"]),
]


def main():
    grids = {}
    for f in FILES:
        grids.update(parse_file(read(f)))
    old = parse_old_grids()
    items = json.loads(read("assets/data/plains/plains_items.json"))["items"]
    names = {k: v.get("name", k) for k, v in (items.items() if isinstance(items, dict) else [(i["id"], i) for i in items])}
    data = {}
    report = []
    for _, ids in GROUPS:
        for iid in ids:
            g = grids[iid]
            c = cells(g)
            hits = corner_hits(c)
            data[iid] = {"name": names.get(iid, iid), "px": [[x, y, col] for (x, y), col in c.items()], "hits": hits,
                         "old": [[x, y, col] for (x, y), col in cells(old[iid]).items()] if iid in old else None}
            if hits:
                report.append(f"{iid}: pixel sob {', '.join(hits)}")
    missing = [i for i in grids if i not in data]
    if missing:
        print("grades fora da prancha:", missing)
    print("cantos:", "todos livres" if not report else "; ".join(report))

    if "--png" in sys.argv:
        from PIL import Image
        png = sys.argv[sys.argv.index("--png") + 1]
        k, cell = 6, 18
        allids = [i for _, ids in GROUPS for i in ids]
        cols = 10
        img = Image.new("RGB", (cols * cell * k, ((len(allids) + cols - 1) // cols) * cell * k), "#c9b68d")
        for n, iid in enumerate(allids):
            bx, by = (n % cols) * cell * k + cell * k // 2, (n // cols) * cell * k + cell * k // 2
            for x, y, col in data[iid]["px"]:
                for yy in range(k):
                    for xx in range(k):
                        img.putpixel((bx + x * k + xx, by + y * k + yy), tuple(int(col[i:i + 2], 16) for i in (1, 3, 5)))
        img.save(png)

    cave = parse_cave_new(read("src/Elements/Rocks/BocaCavernaArt.cs"))
    checks = cave_checks(cave)
    for t, ok, msg in checks:
        print(("OK " if ok else "FALHA ") + t + ": " + msg)
    cave_data = {"new": cave, "old": parse_cave_old(), "checks": checks}
    html = (HTML.replace("__DATA__", json.dumps(data, ensure_ascii=False)).replace("__GROUPS__", json.dumps(GROUPS, ensure_ascii=False))
            .replace("__CAVE__", json.dumps(cave_data, ensure_ascii=False)))
    with open(OUT, "w", encoding="utf-8") as f:
        f.write(html)
    print("prancha:", os.path.relpath(OUT, ROOT))


HTML = r"""<!DOCTYPE html>
<html lang="pt-BR"><head><meta charset="utf-8"><title>Atelier 02 — itens pelo desenho e a Gruta do Eco</title>
<style>
 body{background:#2a2420;color:#ece5d0;font:14px/1.45 system-ui,sans-serif;margin:24px;max-width:1100px}
 h1{font-size:20px;margin:0 0 4px} h2{font-size:16px;margin:28px 0 6px;color:#e6c86a}
 p.note{color:#bfb59c;margin:4px 0 10px}
 canvas{image-rendering:pixelated;display:block}
 .strip{display:flex;flex-wrap:wrap;gap:0;background:#c9b68d;padding:6px;border:2px solid #5a4a36;width:max-content}
 .cell{width:44px;display:flex;flex-direction:column;align-items:center}
 .names{display:flex;flex-wrap:wrap;background:#d8c7a0;padding:2px 6px 6px;border:2px solid #5a4a36;border-top:0;width:max-content}
 .names .cell{font:9px/1.15 system-ui;color:#2a2118;text-align:center;height:36px;overflow:hidden}
 .reveal{margin:6px 0 0} button{background:#1d5e57;color:#fff;border:0;padding:5px 10px;cursor:pointer}
 .bag{background:#d8c7a0;padding:10px;border:2px solid #5a4a36;width:max-content}
 table{border-collapse:collapse;margin-top:6px} td,th{border:1px solid #5a4a36;padding:3px 8px;font-size:12px}
 .ok{color:#8fd08a} .warn{color:#e0503a}
</style></head><body>
<h1>Atelier 02 — itens que se reconhecem pelo desenho e a entrada da Gruta do Eco</h1>
<p class="note">Tudo em 1× de tela, sem zoom do navegador: na bolsa cada pixel do desenho ocupa 2 px de tela (como o
BagPanel desenha); na barra de atalhos e no chão, 1 px. Gerada de <code>src/Elements/Itens/*.cs</code> por
<code>tools/pranchas/prancha_atelier02.py</code>. Os minerais não foram tocados.</p>
<p class="note"><b>Para tentar reconhecer:</b> a primeira faixa de cada família não tem legenda; os nomes ficam na segunda
faixa, escondidos até você clicar em “mostrar nomes”.</p>
<div id="groups"></div>
<h2>Na bolsa: quantidade e atalho nos cantos</h2>
<p class="note">Casas de 40 px como no jogo (fundo de pergaminho, quantidade na etiqueta escura embaixo à direita, atalho na
etiqueta jade em cima à direita, canto jade = na mão). Ao lado, a barra de atalhos (casas de 22 px, ícone 1×).</p>
<div class="bag"><canvas id="bag"></canvas></div>
<div style="margin-top:10px"><canvas id="quick"></canvas></div>
<h2>Antes e depois (os que já eram grade na main)</h2>
<div class="bag"><canvas id="before"></canvas></div>
<h2>Entrada da Gruta do Eco: antes e depois</h2>
<p class="note">Desenhada das mesmas tabelas do jogo (<code>BocaCavernaArt.Faces</code>, <code>Linhas</code>, <code>Cascalho</code>),
em 1× e em 3×, sobre a relva. A linha tracejada verde é o recesso onde o corpo pode entrar (a colisão do
<code>CaveMouthNode</code>); o ponto vermelho é o ponto de interação (a origem do nó, na soleira).</p>
<div class="bag"><canvas id="cave"></canvas></div>
<div id="cavecheck"></div>
<h2>Conferência dos cantos</h2>
<p class="note">Algum pixel do desenho (ou do contorno) cai sob a etiqueta de quantidade (largura de “12”) ou de atalho?</p>
<div id="check"></div>
<script>
const D=__DATA__, G=__GROUPS__;
function icon(ctx,id,cx,cy,s,old){const px=old?D[id].old:D[id].px;for(const [x,y,c] of px){ctx.fillStyle=c;ctx.fillRect(cx+x*s,cy+y*s,s,s);}}
const host=document.getElementById('groups');
G.forEach(([title,ids],gi)=>{
  const h=document.createElement('h2');h.textContent=title;host.appendChild(h);
  for(const s of [2,1]){
    const p=document.createElement('p');p.className='note';p.textContent=s==2?'Tamanho da bolsa (2 px por pixel do desenho)':'Tamanho da barra de atalhos e do chão (1 px)';host.appendChild(p);
    const strip=document.createElement('div');strip.className='strip';
    ids.forEach(id=>{const d=document.createElement('div');d.className='cell';const c=document.createElement('canvas');c.width=44;c.height=s==2?40:24;icon(c.getContext('2d'),id,22,s==2?18:12,s);d.appendChild(c);strip.appendChild(d);});
    host.appendChild(strip);
    if(s==2){const names=document.createElement('div');names.className='names';names.id='n'+gi;names.style.visibility='hidden';
      ids.forEach(id=>{const d=document.createElement('div');d.className='cell';d.textContent=D[id].name;names.appendChild(d);});host.appendChild(names);
      const b=document.createElement('button');b.textContent='mostrar nomes';b.className='reveal';b.onclick=()=>{const n=document.getElementById('n'+gi);const v=n.style.visibility=='hidden';n.style.visibility=v?'visible':'hidden';b.textContent=v?'esconder nomes':'mostrar nomes';};host.appendChild(b);}
  }
});
// the bag
const ids=G.flatMap(g=>g[1]);const cols=10,sz=40,bag=document.getElementById('bag');bag.width=cols*sz;bag.height=Math.ceil(ids.length/cols)*sz;
const b=bag.getContext('2d');b.font='8px monospace';b.textBaseline='alphabetic';
ids.forEach((id,i)=>{const x=(i%cols)*sz,y=Math.floor(i/cols)*sz,r=38;
  b.fillStyle='#5a4a36';b.fillRect(x,y,r,r);b.fillStyle='#c9b68d';b.fillRect(x+2,y+2,r-4,r-4);
  icon(b,id,x+r/2,y+r/2-2,2);
  const n=String([1,3,5,12,2,7,4,9,12,6][i%10]);const w=n.length*5;b.fillStyle='#2a2118';b.fillRect(x+r-w-4,y+r-9,w+4,9);b.fillStyle='#d8c7a0';b.fillText(n,x+r-w-2,y+r-2);
  if(i%3==0){const k=String(1+(i/3)%6|0);b.fillStyle='#1d5e57';b.fillRect(x+r-8,y,8,9);b.fillStyle='#fff';b.fillText(k,x+r-6,y+7);}
  if(i==1){b.fillStyle='#1d5e57';for(let k=0;k<7;k++)b.fillRect(x,y+k,7-k,1);}
});
// the quick bar
const q=document.getElementById('quick'),qi=['carne_macia_assada','carne_cervo','pele_comum','caldo_ossos','cha_erva_agua','infusao_amarga','raiz_amarga','carne_lobo_assada'];q.width=qi.length*25;q.height=22;
const qc=q.getContext('2d');qc.font='7px monospace';
qi.forEach((id,i)=>{const x=i*25;qc.fillStyle='#6a5e46';qc.fillRect(x,0,22,22);qc.fillStyle='rgba(18,19,15,.85)';qc.fillRect(x+1,1,20,20);icon(qc,id,x+11,10,1);
  qc.fillStyle='#e6c86a';qc.fillText(['1','2','3','4','5','6','Q','R'][i],x+2,8);const n=String([3,1,2,1,4,2,1,5][i]);qc.fillStyle='#ece5d0';qc.fillText(n,x+22-n.length*4-2,20);});
// before and after
const old=ids.filter(id=>D[id].old);const bf=document.getElementById('before');bf.width=old.length*44;bf.height=84;const bc=bf.getContext('2d');bc.font='9px system-ui';
old.forEach((id,i)=>{icon(bc,id,i*44+22,18,2,true);icon(bc,id,i*44+22,58,2,false);});
bc.fillStyle='#2a2118';
// the cave
const C=__CAVE__;
(function(){const cv=document.getElementById('cave');const S=[1,3];const w=170,h=130;cv.width=w*(1+3)*2+40;cv.height=h*3+30;const x=cv.getContext('2d');x.imageSmoothingEnabled=false;
 x.fillStyle='#d8c7a0';x.fillRect(0,0,cv.width,cv.height);
 function poly(p,c,ox,oy,s){x.fillStyle=c;x.beginPath();p.forEach(([a,b],i)=>i?x.lineTo(ox+a*s,oy+b*s):x.moveTo(ox+a*s,oy+b*s));x.closePath();x.fill();}
 function line(p,c,wd,ox,oy,s){x.strokeStyle=c;x.lineWidth=wd*s;x.beginPath();p.forEach(([a,b],i)=>i?x.lineTo(ox+a*s+.5*s,oy+b*s+.5*s):x.moveTo(ox+a*s+.5*s,oy+b*s+.5*s));x.stroke();}
 function rect(a,b,c,d,col,ox,oy,s){x.fillStyle=col;x.fillRect(ox+a*s,oy+b*s,c*s,d*s);}
 function ground(ox,oy,s){x.fillStyle='#6f8a4e';x.fillRect(ox-85*s,oy-95*s,170*s,130*s);}
 function marco(m,ox,oy,s){m.forEach(f=>poly(f.p.map(([a,b])=>[a+68,b]),f.c,ox,oy,s));}
 function drawNew(ox,oy,s){ground(ox,oy,s);const n=C.new;n.gravel.forEach((g,i)=>{if(i>8&&i%4==0)return;rect(g[0]-1,g[1]-1,g[2]+2,g[3]+2,n.contorno,ox,oy,s);rect(g[0],g[1],g[2],g[3],n.seixo,ox,oy,s);rect(g[0],g[1],g[2],1,n.seixoLuz,ox,oy,s);});
   n.faces.forEach(f=>poly(f.p,f.c,ox,oy,s));n.lines.forEach(l=>line(l.p,l.c,l.w,ox,oy,s));marco(n.marco,ox,oy,s);}
 function drawOld(ox,oy,s){ground(ox,oy,s);const o=C.old;if(!o)return;o.apron.forEach(([a,b])=>{rect(a-1,b-1,10,6,o.contorno,ox,oy,s);rect(a,b,8,4,o.laje,ox,oy,s);rect(a,b,8,1,o.luz,ox,oy,s);});o.faces.forEach(f=>poly(f.p,f.c,ox,oy,s));marco(o.marco,ox,oy,s);}
 function guides(ox,oy,s){const k=C.new.consts;x.setLineDash([3,2]);x.strokeStyle='#7fff7f';x.lineWidth=1;x.strokeRect(ox-k.BocaMeia*s,oy+(18-k.BocaAltura)*s,2*k.BocaMeia*s,(k.BocaAltura-18)*s);x.setLineDash([]);x.fillStyle='#ff4040';x.fillRect(ox-1,oy-1,3,3);}
 x.fillStyle='#2a2118';x.font='12px system-ui';
 drawOld(90,100,1);x.fillText('antes, 1×',60,125);drawNew(260,100,1);x.fillText('depois, 1×',230,125);
 drawOld(90*3+300,100*3-40,3);x.fillText('antes, 3×',560,cv.height-6);
 drawNew(90*3+300+510,100*3-40,3);guides(90*3+300+510,100*3-40,3);x.fillText('depois, 3×',1080,cv.height-6);
 document.getElementById('cavecheck').innerHTML='<table><tr><th>Conferido no código</th><th>resultado</th></tr>'+C.checks.map(([t,ok,m])=>`<tr><td>${t}</td><td class="${ok?'ok':'warn'}">${m}</td></tr>`).join('')+'</table>';
})();
// the check
const rows=ids.map(id=>`<tr><td>${D[id].name}</td><td>${id}</td><td class="${D[id].hits.length?'warn':'ok'}">${D[id].hits.length?'pixel sob '+D[id].hits.join(' e '):'livres'}</td></tr>`).join('');
document.getElementById('check').innerHTML=`<table><tr><th>Item</th><th>id</th><th>cantos</th></tr>${rows}</table>`;
</script></body></html>
"""

if __name__ == "__main__":
    main()
