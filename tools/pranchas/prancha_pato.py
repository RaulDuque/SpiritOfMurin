"""Prancha do pato (T08h), feita direto das definições de arte do jogo.

Lê os mapas de pixels e as paletas de src/Elements/Fauna/PatoArt.cs, a linha d'água de
assets/data/plains/plains_pato.json, as cores do junco de src/Plains/Ambient.cs (GrassSway) e o faisão já
desenhado pelo jogo na prancha da T08a, e escreve uma página HTML que desenha tudo em canvas, pixel a pixel.
Mude o desenho em PatoArt.cs e rode de novo:

    python tools/pranchas/prancha_pato.py

Saída: user-docs/relatorios/2026-11-30-t08h-prancha-patos.html
"""
import json
import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ART = os.path.join(ROOT, "src", "Elements", "Fauna", "PatoArt.cs")
DATA = os.path.join(ROOT, "assets", "data", "plains", "plains_pato.json")
AMBIENT = os.path.join(ROOT, "src", "Plains", "Ambient.cs")
FAISAO = os.path.join(ROOT, "user-docs", "relatorios", "2026-11-28-t08a-prancha-faisao.html")
OUT = os.path.join(ROOT, "user-docs", "relatorios", "2026-11-30-t08h-prancha-patos.html")


def read(p):
    with open(p, encoding="utf-8") as f:
        return f.read()


def forms(src):
    out = {}
    for m in re.finditer(r"internal static readonly PixelForma (\w+) = new\((-?\d+), (-?\d+),\s*((?:\"[^\"]*\",?\s*)+)\);", src):
        rows = re.findall(r"\"([^\"]*)\"", m.group(4))
        out[m.group(1)] = {"x": int(m.group(2)), "y": int(m.group(3)), "rows": rows}
    return out


def palette(src, name):
    m = re.search(r"public static readonly Color\[\] " + name + r" =\s*\{(.*?)\};", src, re.S)
    return re.findall(r"#[0-9a-fA-F]{6}", m.group(1))


def color(src, name):
    m = re.search(name + r" = new\(\"(#[0-9a-fA-F]{6})\"\)", src)
    return m.group(1) if m else "#ffffff"


art = read(ART)
data = json.loads(read(DATA))
amb = read(AMBIENT)
faisao = re.search(r'"comum": "(data:image/png;base64,[^"]+)"', read(FAISAO)).group(1)
model = {
    "forms": forms(art),
    "pal": palette(art, "Paleta"),
    "jade": palette(art, "PaletaJade"),
    "linha": color(art, "LinhaDagua"),
    "esteira": color(art, "Esteira"),
    "shallow": data["shallow_sink_px"],
    "deep": data["deep_sink_px"],
    "reed": [color(amb, "Reed"), color(amb, "ReedDark"), color(amb, "ReedHead")],
    "faisao": faisao,
    "hear": [data["hear_walk"], data["hear_sneak"]], "alarm": [data["alarm_walk"], data["alarm_sneak"]], "dive": data["dive_seconds"],
}

HTML = r"""<!doctype html>
<html lang="pt-BR"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>T08h — prancha dos patos</title>
<style>
:root{--bg:#1b1914;--ink:#ece5d0;--dim:#a39e8c;--jade:#6fd8d2;--card:#26231c;--line:#3a3528;--gold:#ffd166}
*{box-sizing:border-box} html,body{overflow-x:hidden}
body{margin:0;background:var(--bg);color:var(--ink);font:15px/1.5 system-ui,"Segoe UI",sans-serif}
header{padding:14px 16px;border-bottom:1px solid var(--line)}
h1{font-size:20px;margin:0 0 6px} h2{font-size:18px;margin:24px 16px 6px;color:var(--jade)}
p,li{color:var(--dim);max-width:1100px} p{margin:4px 16px} ul{margin:4px 16px;padding-left:20px}
b{color:var(--ink)} code{color:var(--gold)}
.bar{display:flex;gap:10px 16px;flex-wrap:wrap;align-items:center;margin-top:8px}
select,button{background:#3a3528;color:var(--ink);border:1px solid #5a5240;padding:3px 8px;font:inherit;border-radius:4px}
.grid{display:flex;flex-wrap:wrap;gap:12px;padding:10px 16px}
.cell{background:var(--card);border:1px solid var(--line);border-radius:6px;padding:8px;max-width:100%}
.scroll{overflow:auto;max-width:100%}
.cap{font-size:12px;color:var(--dim);text-align:center;margin-top:4px}
canvas{image-rendering:pixelated;image-rendering:crisp-edges;display:block;border:1px solid #000}
</style></head><body>
<header><h1>T08h — patos no lago</h1>
<p>Desenhado direto dos mapas de pixels de <code>src/Elements/Fauna/PatoArt.cs</code> (uma letra por pixel) e da linha d'água de
<code>plains_pato.json</code>. O junco usa as cores do capim de <code>Ambient.cs</code>; o faisão é o desenho do jogo, tirado da prancha da T08a.
Para refazer depois de mexer no desenho: <code>python tools/pranchas/prancha_pato.py</code>.</p>
<div class="bar"><label>Ampliação das poses <select id="zoom"><option>4</option><option selected>6</option><option>8</option></select></label>
<button id="play">pausar</button></div></header>

<h2>1. No tamanho do jogo: o instante em que ele ouve você</h2>
<p>A cena alterna a cada 1,5 s: o pato da direita está <b>comendo</b> junto aos juncos e, de repente, <b>ergue a cabeça</b> (pescoço reto, cabeça
alta). Os outros dois seguem como estavam: é assim que você percebe <b>qual</b> pato te viu primeiro. Em cima, 1×; embaixo, a mesma cena 3×.</p>
<div class="grid"><div class="cell scroll"><canvas id="cena1"></canvas><div class="cap">1× (tamanho do jogo) — junco, pato em repouso, pato comendo → alerta, faisão</div></div>
<div class="cell scroll"><canvas id="cena3"></canvas><div class="cap">3×</div></div></div>

<h2>2. As poses, ampliadas</h2>
<p>Em terra aparecem as patas; no raso a água corta as patas (linha d'água de <b id="sh"></b> px); nadando o peito desce até a linha
(<b id="dp"></b> px) e deixa uma esteira curta; no mergulho só a cauda fica de fora; submerso, só as bolhas (tempo submerso: <b id="dv"></b> s).</p>
<div class="grid" id="poses"></div>
<h2>3. Pato-de-Jade (raro: 3% dos bandos)</h2>
<p>Cabeça verde-jade com brilho claro e o espelho da asa em jade. O resto é o pato comum.</p>
<div class="grid" id="jade"></div>

<h2>4. Onde mexer à mão</h2>
<ul>
<li><b>Bico:</b> as letras <code>d</code> nos mapas de <code>PatoArt.cs</code> (<code>Repouso</code>, <code>Alerta</code>, <code>Andar1</code>, <code>Andar2</code>, <code>Comendo</code>, <code>Nado</code>, <code>Voo1</code>, <code>Voo2</code>); a cor é a 4ª da <code>Paleta</code>.</li>
<li><b>Asas:</b> dobradas, as letras <code>j</code> (o espelho) e <code>i</code> (o dorso) dos mapas do corpo; abertas, <code>Voo1</code> (para cima) e <code>Voo2</code> (para baixo).</li>
<li><b>A cabeça que sobe:</b> o mapa <code>Alerta</code>.</li>
<li><b>Linha d'água:</b> <code>shallow_sink_px</code> e <code>deep_sink_px</code> em <code>assets/data/plains/plains_pato.json</code>; a cor em <code>LinhaDagua</code> e a esteira em <code>Esteira</code> (<code>PatoArt.cs</code>).</li>
<li><b>Distância de alerta:</b> <code>hear_*</code> (ergue a cabeça; andando <b id="hw"></b> px, agachado <b id="hs"></b> px) e <code>alarm_*</code> (vai para a água; andando <b id="aw"></b> px, agachado <b id="as"></b> px) em <code>plains_pato.json</code>.</li>
<li><b>Tempo submerso:</b> <code>dive_seconds</code> em <code>plains_pato.json</code>.</li>
</ul>
<p>Letras: a contorno · b cabeça · c brilho da cabeça · d bico · e colar · f peito · g corpo · h corpo claro · i dorso · j espelho da asa · k cauda · l patas · m olho · n barriga.</p>

<script>
const M=__MODEL__;
const GROUND="#56703f", WATER="#3b6a73", DEEP="#22434e";
let playing=true, t0=performance.now();
sh.textContent=M.shallow; dp.textContent=M.deep; dv.textContent=M.dive; hw.textContent=M.hear[0]; hs.textContent=M.hear[1]; aw.textContent=M.alarm[0]; as.textContent=M.alarm[1];
function cv(w,h){const c=document.createElement("canvas");c.width=w;c.height=h;return c}
// the same as PixelForma.Pintar: one rect per run of a letter; lado mirrors around the feet; corte cuts at the water
function paint(g,form,pal,ox,oy,lado,dy,corte){
 form.rows.forEach((row,j)=>{for(let a=0;a<row.length;){let b=a+1;while(b<row.length&&row[b]===row[a])b++;
  if(row[a]!=='.'){const x=form.x+a,w=b-a,y=form.y+j;let top=dy+y,bot=dy+y+1;
   if(top<corte){if(bot>corte)bot=corte;g.fillStyle=pal[row.charCodeAt(a)-97];g.fillRect(ox+(lado>0?x:-(x+w)),oy+top,w,bot-top)}}a=b}})}
function formOf(f,t){return {Repouso:M.forms.Repouso,Comendo:M.forms.Comendo,Alerta:M.forms.Alerta,Andando:(Math.floor(t*6)%2?M.forms.Andar2:M.forms.Andar1),
 Nadando:M.forms.Nado,Mergulho:M.forms.Mergulho,Voando:(Math.floor(t*9)%2?M.forms.Voo2:M.forms.Voo1)}[f]}
// the same as PatoArt.Draw
function duck(g,x,y,fase,jade,sink,t,alt,wake){const pal=jade?M.jade:M.pal;
 if(fase==="Submerso"){[[2,-1,.9],[-3,0,.6],[-8,1,.35]].forEach(([bx,by,a])=>{g.fillStyle=`rgba(207,233,242,${.55*a})`;g.fillRect(x+bx-1,y+by-1,2,2);g.fillStyle=`rgba(255,255,255,${.8*a})`;g.fillRect(x+bx-1,y+by-1,1,1)});return}
 const f=formOf(fase,t);
 if(sink<=0){const k=Math.max(.35,Math.min(1,1-alt/60)),w=Math.round(12*k);g.fillStyle=`rgba(8,10,8,${.35*k})`;g.fillRect(x-w/2,y-1,w,3);
  const bob=fase==="Andando"?Math.round(Math.abs(Math.sin(t*12))):0;paint(g,f,pal,x,y,1,-Math.round(alt)-bob,1e9);return}
 paint(g,f,pal,x,y,1,Math.round(sink),0);
 const w=fase==="Mergulho"?8:12;g.fillStyle=M.linha;g.globalAlpha=.75;g.fillRect(x-w/2-1,y,w,1);g.globalAlpha=1;
 if(wake){g.fillStyle=M.esteira;for(let i=1;i<=3;i++){g.globalAlpha=.55-i*.15;g.fillRect(x-(7+i*2)-2,y-1+i*.5-1,2,1);g.fillRect(x-(7+i*2)-2,y+1+i,2,1)}g.globalAlpha=1}}
// a reed as GrassSway.DrawReed: two thin stems and a brown head
function reed(g,x,y,h){for(let s=0;s<2;s++){const sh=h-s*3,sx=x+s*3-1;g.fillStyle=s?M.reed[1]:M.reed[0];g.fillRect(sx,y-sh,1,sh);g.fillStyle=M.reed[2];g.fillRect(sx,y-sh-2,2,3)}}
let pheasant=null;{const i=new Image();i.onload=()=>{const c=cv(48,100),g=c.getContext("2d");g.drawImage(i,16,10,48,100,0,0,48,100);
 const d=g.getImageData(0,0,48,100).data;let minx=48,maxx=0,miny=100,maxy=0;for(let yy=0;yy<100;yy++)for(let xx=0;xx<48;xx++){const k=(yy*48+xx)*4;
 if(Math.abs(d[k]-0x56)>3||Math.abs(d[k+1]-0x70)>3||Math.abs(d[k+2]-0x3f)>3){minx=Math.min(minx,xx);maxx=Math.max(maxx,xx);miny=Math.min(miny,yy);maxy=Math.max(maxy,yy)}}
 pheasant={c,minx,maxx,miny,maxy}};i.src=M.faisao}
function scene(g,t){g.fillStyle=GROUND;g.fillRect(0,0,200,44);g.fillStyle=WATER;g.fillRect(0,34,200,10);g.fillStyle=DEEP;g.fillRect(0,40,200,4);
 reed(g,14,30,16);reed(g,22,31,13);
 duck(g,44,30,"Repouso",false,0,t,0);
 const up=(t%3)>1.5;duck(g,72,30,up?"Alerta":"Comendo",false,0,t,0);
 duck(g,104,39,"Nadando",false,M.deep,t,0,true);
 if(pheasant){g.drawImage(pheasant.c,pheasant.minx,pheasant.miny,pheasant.maxx-pheasant.minx+1,pheasant.maxy-pheasant.miny+1,150,30-(pheasant.maxy-pheasant.miny),pheasant.maxx-pheasant.minx+1,pheasant.maxy-pheasant.miny+1)}
 g.fillStyle=up?"#ffd166":"#a39e8c";g.font="8px system-ui";g.fillText(up?"ouviu!":"comendo",64,8)}
const POSES=[["Repouso",0,0,0,"repouso"],["Comendo",0,0,0,"comendo"],["Alerta",0,0,0,"alerta (ouviu)"],["Andando",0,0,0,"andando"],["Andando",1,0,0,"no raso"],
 ["Nadando",2,0,1,"nadando (esteira)"],["Mergulho",2,0,0,"mergulho"],["Submerso",2,0,0,"submerso (bolhas)"],["Voando",0,8,0,"voando"]];
function grid(host,jade){host.innerHTML="";const z=+zoom.value;const cells=[];
 for(const p of POSES){const d=document.createElement("div");d.className="cell";const c=cv(28*z,30*z);d.appendChild(c);const cap=document.createElement("div");cap.className="cap";cap.textContent=p[4];d.appendChild(cap);host.appendChild(d);cells.push([c,p])}
 return cells}
let cellsC=grid(poses,false), cellsJ=grid(jade,true);
zoom.onchange=()=>{cellsC=grid(poses,false);cellsJ=grid(jade,true)};
play.onclick=()=>{playing=!playing;play.textContent=playing?"pausar":"animar"};
const c1=document.getElementById("cena1"),c3=document.getElementById("cena3");c1.width=200;c1.height=44;c3.width=600;c3.height=132;
const off=cv(200,44);
let tt=0;
function frame(now){if(playing)tt=(now-t0)/1000;
 const g=off.getContext("2d");scene(g,tt);
 const g1=c1.getContext("2d");g1.imageSmoothingEnabled=false;g1.drawImage(off,0,0);
 const g3=c3.getContext("2d");g3.imageSmoothingEnabled=false;g3.drawImage(off,0,0,200,44,0,0,600,132);
 for(const [cells,j] of [[cellsC,false],[cellsJ,true]])for(const [c,p] of cells){const z=c.width/28,o=cv(28,30),g=o.getContext("2d");
  const sink=p[1]===1?M.shallow:p[1]===2?M.deep:0;g.fillStyle=GROUND;g.fillRect(0,0,28,30);if(sink){g.fillStyle=sink>=M.deep?DEEP:WATER;g.fillRect(0,22,28,8)}
  duck(g,14,22,p[0],j,sink,tt,p[2],!!p[3]);const gc=c.getContext("2d");gc.imageSmoothingEnabled=false;gc.drawImage(o,0,0,28,30,0,0,c.width,c.height)}
 requestAnimationFrame(frame)}
requestAnimationFrame(frame);
</script></body></html>
"""

with open(OUT, "w", encoding="utf-8") as f:
    f.write(HTML.replace("__MODEL__", json.dumps(model, ensure_ascii=False)))
print("prancha:", os.path.relpath(OUT, ROOT), "-", len(model["forms"]), "mapas de pixels")
