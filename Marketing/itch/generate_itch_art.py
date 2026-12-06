"""itch.io sayfa görselleri. Kullanım: python3 generate_itch_art.py [çıktı klasörü]
- background_tile.png : sayfa arka planı, kenarları sarmalı (tekrarlanınca ek yeri görünmez)
- cover.png / cover@2x.png : kapak (630x500, itch önerisi)
- banner.png : 2560x320 başlık bandı (arka plan döşemesiyle aynı desen, logo ortada)
Kaynaklar: oyundaki logo ve gezegen top görselleri (Assets/...)."""
import math, os, sys
import numpy as np
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
OUT = sys.argv[1] if len(sys.argv) > 1 else HERE
os.makedirs(OUT, exist_ok=True)

LOGO = os.path.join(ROOT, "Assets/Resources/Loading/BlastBallLogo.png")
PLANETS = [os.path.join(ROOT, "Assets/UI/Shared/Planets", n) for n in
           ("earth-512.png", "venus-512.png", "exoplanet-2-512.png", "sun-512.png")]

BASE = np.array([27, 19, 64], np.float32)        # #1b1340 (oyun arka planı)
NEBULA_A = np.array([74, 46, 150], np.float32)    # mor bulut
NEBULA_B = np.array([118, 52, 140], np.float32)   # pembe-mor bulut


def planet(index, size):
    im = Image.open(PLANETS[index]).convert("RGBA")
    if index != 3:                                 # güneşin ışınları dışında gezegenler 50px kenar boşluklu
        im = im.crop((50, 50, 462, 462))
    return im.resize((size, size), Image.LANCZOS)


def periodic_noise(w, h, rng, octaves):
    """Döşenebilir yumuşak bulut gürültüsü: rastgele ızgara 3x3 sarmalanıp büyütülür, ortası alınır.
    Böylece kenarlar birebir eşleşir ve yönlü şerit oluşmaz. octaves: (hücre sayısı, ağırlık)."""
    out = np.zeros((h, w), np.float32)
    for cells, weight in octaves:
        grid = rng.random((cells, cells)).astype(np.float32)
        big = Image.fromarray(np.tile(grid, (3, 3)), "F").resize((w * 3, h * 3), Image.BICUBIC)
        out += np.asarray(big, np.float32)[h:2 * h, w:2 * w] * weight
    out -= out.min()
    return out / out.max()


def paste_wrapped(canvas, im, x, y, tile):
    """Tile modunda kenardan taşan parça karşı kenardan devam eder."""
    w, h = canvas.size
    offsets = [(dx, dy) for dx in (-w, 0, w) for dy in (-h, 0, h)] if tile else [(0, 0)]
    for dx, dy in offsets:
        px, py = int(x - im.width / 2 + dx), int(y - im.height / 2 + dy)
        if px < w and py < h and px + im.width > 0 and py + im.height > 0:
            canvas.alpha_composite(im, (px, py)) if px >= 0 and py >= 0 else _composite_clipped(canvas, im, px, py)


def _composite_clipped(canvas, im, px, py):
    sx, sy = max(0, -px), max(0, -py)
    canvas.alpha_composite(im.crop((sx, sy, im.width, im.height)), (px + sx, py + sy))


def sparkle(size, alpha):
    """Menüdeki gibi dört köşeli parıltı."""
    s = size * 4
    im = Image.new("L", (s, s), 0)
    a = np.zeros((s, s), np.float32)
    y, x = np.mgrid[0:s, 0:s].astype(np.float32) - s / 2
    a = np.clip(1 - (np.abs(x) * np.abs(y)) ** 0.5 / (s * 0.09), 0, 1) * np.clip(1 - np.hypot(x, y) / (s / 2), 0, 1)
    im = Image.fromarray((a * 255 * alpha).astype(np.uint8))
    rgba = Image.new("RGBA", (s, s), (255, 255, 255, 0))
    rgba.putalpha(im)
    return rgba.resize((size, size), Image.LANCZOS)


def space(w, h, seed, tile=True, planets=0, planet_alpha=0.85, planet_sizes=(46, 96), keep_clear=None):
    rng = np.random.default_rng(seed)
    n1 = periodic_noise(w, h, rng, [(3, 1.0), (6, 0.5), (12, 0.22)])
    n2 = periodic_noise(w, h, rng, [(4, 1.0), (8, 0.45), (16, 0.2)])
    a = np.clip((n1 - 0.45) * 1.9, 0, 1)[..., None] ** 1.6 * 0.55
    b = np.clip((n2 - 0.55) * 2.2, 0, 1)[..., None] ** 1.6 * 0.4
    rgb = BASE + (NEBULA_A - BASE) * a
    rgb = rgb + (NEBULA_B - rgb) * b
    img = Image.fromarray(np.clip(rgb, 0, 255).astype(np.uint8)).convert("RGBA")

    # yıldızlar (küçük noktalar) + birkaç parıltı
    dots = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    area = w * h
    for _ in range(int(area / 1400)):
        x, y = rng.uniform(0, w), rng.uniform(0, h)
        r = rng.choice([1, 1, 1, 2, 2, 3])
        al = int(rng.uniform(90, 230))
        star = Image.new("RGBA", (r * 2 + 2, r * 2 + 2), (255, 255, 255, 0))
        sa = np.zeros((r * 2 + 2, r * 2 + 2), np.float32)
        yy, xx = np.mgrid[0:r * 2 + 2, 0:r * 2 + 2].astype(np.float32) - (r + 0.5)
        sa = np.clip(1 - np.hypot(xx, yy) / (r + 0.5), 0, 1) * al
        star.putalpha(Image.fromarray(sa.astype(np.uint8)))
        paste_wrapped(dots, star, x, y, tile)
    for _ in range(int(area / 60000)):
        x, y = rng.uniform(0, w), rng.uniform(0, h)
        paste_wrapped(dots, sparkle(int(rng.uniform(16, 30)), rng.uniform(0.6, 0.95)), x, y, tile)
    img.alpha_composite(dots)

    # gezegen toplar. Döşemede jitter'lı ızgara: her hücreye en fazla bir top, böylece tekrarda boşluk/küme oluşmaz.
    placed = []
    if tile and planets > 0:
        cols = rows = int(math.ceil(math.sqrt(planets)))
        cells = [(c, r) for c in range(cols) for r in range(rows)]
        rng.shuffle(cells)
        for c, r in cells[:planets]:
            size = int(rng.uniform(*planet_sizes))
            x = (c + rng.uniform(0.2, 0.8)) * w / cols
            y = (r + rng.uniform(0.2, 0.8)) * h / rows
            placed.append((x, y, size))
    tries = 0
    while not tile and len(placed) < planets and tries < 4000:
        tries += 1
        size = int(rng.uniform(*planet_sizes))
        x, y = rng.uniform(0, w), rng.uniform(0, h)
        if x < size * 0.6 or x > w - size * 0.6 or y < size * 0.6 or y > h - size * 0.6:
            continue
        if keep_clear and keep_clear[0] - size < x < keep_clear[2] + size and keep_clear[1] - size < y < keep_clear[3] + size:
            continue
        if all(math.hypot(px - x, py - y) >= (ps + size) * 0.75 for (px, py, ps) in placed):
            placed.append((x, y, size))

    for i, (x, y, size) in enumerate(placed):
        p = planet(i % 4, size)
        glow = Image.new("RGBA", (int(size * 1.8),) * 2, (0, 0, 0, 0))
        ga = np.zeros(glow.size[::-1], np.float32)
        yy, xx = np.mgrid[0:glow.height, 0:glow.width].astype(np.float32) - glow.width / 2
        ga = np.clip(1 - np.hypot(xx, yy) / (glow.width / 2), 0, 1) ** 2 * 70
        glow = Image.new("RGBA", glow.size, (150, 110, 255, 0))
        glow.putalpha(Image.fromarray(ga.astype(np.uint8)))
        paste_wrapped(img, glow, x, y, tile)
        if planet_alpha < 1:
            p.putalpha(p.split()[3].point(lambda v: int(v * planet_alpha)))
        rot = p.rotate(rng.uniform(0, 360), resample=Image.BICUBIC) if i % 4 != 3 else p
        paste_wrapped(img, rot, x, y, tile)
    return img


def logo_image(height):
    im = Image.open(LOGO).convert("RGBA")
    im = im.crop(im.getbbox())
    return im.resize((int(im.width * height / im.height), height), Image.LANCZOS)


def glow_behind(canvas, cx, cy, rx, ry, color, strength):
    w, h = canvas.size
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    d = np.hypot((x - cx) / rx, (y - cy) / ry)
    a = np.clip(1 - d, 0, 1) ** 2 * strength
    layer = Image.new("RGBA", (w, h), color)
    layer.putalpha(Image.fromarray((a * 255).astype(np.uint8)))
    canvas.alpha_composite(layer)


# ------------------------------------------------------------------ arka plan döşemesi
TILE = 800
tile = space(TILE, TILE, seed=11, tile=True, planets=9, planet_alpha=0.55, planet_sizes=(38, 70))
# banner için aynı bulut ve yıldızlar, gezegensiz (bannerın kendi topları karışmasın)
tile_plain = space(TILE, TILE, seed=11, tile=True, planets=0)
tile.convert("RGB").save(os.path.join(OUT, "background_tile.png"), optimize=True)

# ------------------------------------------------------------------ kapak (2x çizilip küçültülür)
CW, CH = 1260, 1000
cover = space(CW, CH, seed=5, tile=False, planets=9, planet_alpha=1.0, planet_sizes=(80, 150),
              keep_clear=(260, 120, 1000, 880))
glow_behind(cover, CW / 2, CH * 0.48, 520, 420, (150, 90, 255, 255), 0.55)
logo = logo_image(int(CH * 0.86))
cover.alpha_composite(logo, ((CW - logo.width) // 2, int(CH * 0.05)))
cover.convert("RGB").save(os.path.join(OUT, "cover@2x.png"), optimize=True)
cover.convert("RGB").resize((630, 500), Image.LANCZOS).save(os.path.join(OUT, "cover.png"), optimize=True)

# ------------------------------------------------------------------ banner: döşemenin aynısı üstüne logo ve toplar
BW, BH = 2560, 320
banner = Image.new("RGBA", (BW, BH))
for x in range(0, BW, TILE):
    banner.alpha_composite(tile_plain, (x, 0))                # sayfa arka planıyla aynı bulut ve yıldızlar
# alt ve üst kenarda sayfa arka planına yumuşak geçiş: döşemenin devamı zaten aynı desen
glow_behind(banner, BW / 2, BH / 2, 520, 230, (150, 90, 255, 255), 0.5)
rng = np.random.default_rng(3)
for side in (-1, 1):                                        # logonun iki yanında zıplayan top dizisi
    for k in range(7):
        size = int(110 - k * 9)
        x = BW / 2 + side * (300 + k * 150)
        y = BH / 2 + math.sin(k * 1.3 + (0 if side < 0 else 1.7)) * 55
        p = planet((k + (2 if side > 0 else 0)) % 4, size)
        if k > 3:
            p.putalpha(p.split()[3].point(lambda v, f=1 - (k - 3) * 0.18: int(v * f)))
        rot = p.rotate(rng.uniform(0, 360), resample=Image.BICUBIC) if (k + (2 if side > 0 else 0)) % 4 != 3 else p
        banner.alpha_composite(rot, (int(x - size / 2), int(y - size / 2)))
logo = logo_image(300)
banner.alpha_composite(logo, ((BW - logo.width) // 2, (BH - logo.height) // 2))
banner.convert("RGB").save(os.path.join(OUT, "banner.png"), optimize=True)

print("done")
