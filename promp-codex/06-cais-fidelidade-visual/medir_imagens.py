#!/usr/bin/env python3
"""Mede duas capturas locais do Cais. Requer Python e Pillow. Não envia imagens."""
import argparse
import hashlib
from collections import Counter
from pathlib import Path
from PIL import Image, ImageStat

# Coordenadas da referência 2688×1512 e da captura nativa 768×432.
# Os recortes são selecionados por elemento, não por projeção global.
REGIONS = {
    "ardósia do portão": ((781, 197, 844, 215), (245, 15, 265, 21)),
    "telha da forja": ((349, 296, 502, 352), (152, 73, 184, 83)),
    "pátio da forja": ((343, 546, 365, 572), (158, 116, 170, 131)),
    "palha da casa de chá": ((982, 379, 1146, 420), (279, 88, 301, 93)),
    "rua principal": ((884, 642, 918, 665), (379, 148, 397, 161)),
    "água do canal": ((2428, 531, 2450, 551), (620, 190, 646, 215)),
    "areia da margem": ((2357, 799, 2375, 815), (569, 198, 578, 219)),
    "grama da praça": ((1492, 962, 1512, 985), (373, 254, 388, 265)),
    "toldo da peixaria": ((1779, 747, 1850, 773), (452, 177, 470, 182)),
    "copa sombreada": ((38, 173, 64, 192), (62, 119, 72, 135)),
}
SIZES = ((2688, 1512), (768, 432))
# Marcos manuais da referência e coordenadas projetadas do jogo.
FENCES = ((185, 301, 1996, 1445), (125.9392, 40.74658, 513.2495, 413.1604))

def rgb_mean(image, rect):
    return "#" + "".join(f"{round(channel):02X}" for channel in ImageStat.Stat(image.crop(rect)).mean)

def color_histogram(image):
    data = image.tobytes()
    pixels = zip(data[0::3], data[1::3], data[2::3])
    return Counter(tuple(channel & 0xF0 for channel in rgb) for rgb in pixels)

def top_color_groups(image, rect):
    histogram = color_histogram(image.crop(rect))
    return ", ".join("#" + "".join(f"{channel:02X}" for channel in rgb) for rgb, _ in histogram.most_common(3))

def file_sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("reference", type=Path)
    parser.add_argument("capture", type=Path)
    args = parser.parse_args()
    images = [Image.open(path).convert("RGB") for path in (args.reference, args.capture)]
    for label, path, image, size, points in zip(
        ("Referência", "Captura"), (args.reference, args.capture), images, SIZES, FENCES
    ):
        if image.size != size:
            parser.error(f"{label} precisa medir {size[0]} × {size[1]}; recebido {image.size}")
        x0, y0, x1, y1 = points
        print(f"- {label}: {size[0]} × {size[1]} ({size[0] * size[1]:,} pixels), "
              f"SHA-256 `{file_sha256(path)}`. Proporção da cerca no quadro: {(x1-x0)/(y1-y0):.3f}.")
        full_histogram = color_histogram(image)
        dominant = ", ".join(
            "#" + "".join(f"{channel:02X}" for channel in rgb) + f" ({count/(size[0]*size[1]):.1%})"
            for rgb, count in full_histogram.most_common(4)
        )
        print(f"  Grupos dominantes no quadro inteiro: {dominant}.")


    print("\n| Material | Recorte referência | Média sRGB | Recorte jogo | Média sRGB | Grupos dominantes referência → jogo |")
    print("| --- | --- | --- | --- | --- | --- |")
    for name, (a, b) in REGIONS.items():
        ref, game = images
        print(f"| {name} | `{a}` | `{rgb_mean(ref, a)}` | `{b}` | `{rgb_mean(game, b)}` | "
              f"`{top_color_groups(ref, a)}` → `{top_color_groups(game, b)}` |")

if __name__ == "__main__":
    main()
