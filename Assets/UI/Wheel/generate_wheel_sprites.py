"""Günlük çark görselleri. Kullanım: python3 generate_wheel_sprites.py [çıktı klasörü]
Dilim sırası WheelPanel'deki ödül listesiyle aynıdır: 0 tepede (Dondur), sonra saat yönünde Bomba, Kalkan, Can.
İkonlar oyundaki güçlendirici ikonlarından (UI/GameHUD) ve menü kalbinden (UI/MainMenu) alınır."""
import math, os, sys
from PIL import Image, ImageDraw, ImageFilter, ImageChops

HERE = os.path.dirname(os.path.abspath(__file__))
UI = os.path.abspath(os.path.join(HERE, ".."))
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, "Sprites")
os.makedirs(OUT, exist_ok=True)

SS = 3
OUTLINE = (20, 14, 50, 255)


def hexc(h, a=255):
    h = h.lstrip('#')
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)


def paint(img, mask, color):
    layer = Image.new("RGBA", img.size, color)
    r, g, b, a = layer.split()
    img.alpha_composite(Image.merge("RGBA", (r, g, b, ImageChops.multiply(a, mask))))


def disc_mask(W, r):
    m = Image.new("L", (W, W), 0)
    ImageDraw.Draw(m).ellipse((W / 2 - r, W / 2 - r, W / 2 + r, W / 2 + r), fill=255)
    return m


def icon(path, size, angle):
    im = Image.open(os.path.join(UI, path)).convert("RGBA")
    im = im.resize((size, size), Image.LANCZOS)
    return im.rotate(-angle, resample=Image.BICUBIC, expand=True)   # ikonun tepesi dışa baksın


# (renk açık, renk koyu, ikon dosyası, ikon ölçeği)
SLICES = [
    ('#7fdcff', '#2f9fd6', "GameHUD/Sprites/icon_freeze.png", 1.0),
    ('#ffd76a', '#f29a1c', "GameHUD/Sprites/icon_bomb.png", 1.0),
    ('#c7aef9', '#7d5fe0', "GameHUD/Sprites/icon_shield.png", 1.0),
    ('#8ff0c4', '#26b07c', "MainMenu/Sprites/icon_heart.png", 1.1),
]


def wheel_disc(size=640):
    W = size * SS
    c = W / 2
    R = W / 2 - 4 * SS
    img = Image.new("RGBA", (W, W), (0, 0, 0, 0))

    # dış kontur + altın kasnak
    paint(img, disc_mask(W, R), OUTLINE)
    rim = Image.new("RGBA", (W, W))
    rd = ImageDraw.Draw(rim)
    for y in range(W):
        t = y / W
        col = tuple(int(a + (b - a) * t) for a, b in zip(hexc('#ffe58a'), hexc('#e08a12')))
        rd.line([(0, y), (W, y)], fill=col)
    r, g, b, _ = rim.split()
    img.alpha_composite(Image.merge("RGBA", (r, g, b, disc_mask(W, R - 6 * SS))))

    # dilimler
    inner = R - 40 * SS
    paint(img, disc_mask(W, inner + 5 * SS), OUTLINE)
    n = len(SLICES)
    step = 360 / n
    for i, (light, dark, _, _) in enumerate(SLICES):
        a0 = -90 + i * step - step / 2
        wedge = Image.new("L", (W, W), 0)
        ImageDraw.Draw(wedge).pieslice((c - inner, c - inner, c + inner, c + inner), a0, a0 + step, fill=255)
        # merkezden dışa açılan radyal ton: içte açık, kenarda koyu
        for k in range(24, 0, -1):
            t = k / 24
            col = tuple(int(x + (y - x) * t) for x, y in zip(hexc(light), hexc(dark)))
            paint(img, ImageChops.multiply(wedge, disc_mask(W, inner * t)), col)

    # dilim ayraçları
    d = ImageDraw.Draw(img)
    for i in range(n):
        a = math.radians(-90 + i * step - step / 2)
        d.line([(c, c), (c + inner * math.cos(a), c + inner * math.sin(a))], fill=OUTLINE, width=7 * SS)

    # kasnak ampulleri
    for i in range(16):
        a = math.radians(i * 360 / 16)
        br = (R + inner) / 2 + 2 * SS
        x, y = c + br * math.cos(a), c + br * math.sin(a)
        rr = 9 * SS
        d.ellipse((x - rr - 2 * SS, y - rr - 2 * SS, x + rr + 2 * SS, y + rr + 2 * SS), fill=OUTLINE)
        d.ellipse((x - rr, y - rr, x + rr, y + rr), fill=hexc('#fff6c8') if i % 2 == 0 else hexc('#ff8fb0'))

    # ikonlar
    for i, (_, _, path, scale) in enumerate(SLICES):
        a = i * step
        px = int(150 * SS * scale)
        im = icon(path, px, a)
        rad = inner * 0.6
        x = c + rad * math.sin(math.radians(a))
        y = c - rad * math.cos(math.radians(a))
        shadow = Image.new("RGBA", im.size, (0, 0, 0, 0))
        shadow.putalpha(im.split()[3].point(lambda v: int(v * 0.35)))
        img.alpha_composite(shadow.filter(ImageFilter.GaussianBlur(4 * SS)), (int(x - im.width / 2), int(y - im.height / 2 + 6 * SS)))
        img.alpha_composite(im, (int(x - im.width / 2), int(y - im.height / 2)))

    img.resize((size, size), Image.LANCZOS).save(os.path.join(OUT, "wheel_disc.png"))


def wheel_hub(size=150):
    W = size * SS
    c = W / 2
    img = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    paint(img, disc_mask(W, W / 2 - 2 * SS), OUTLINE)
    grad = Image.new("RGBA", (W, W))
    gd = ImageDraw.Draw(grad)
    for y in range(W):
        t = y / W
        gd.line([(0, y), (W, y)], fill=tuple(int(a + (b - a) * t) for a, b in zip(hexc('#fff0a8'), hexc('#f0a020'))))
    r, g, b, _ = grad.split()
    img.alpha_composite(Image.merge("RGBA", (r, g, b, disc_mask(W, W / 2 - 9 * SS))))
    # yıldız
    d = ImageDraw.Draw(img)
    pts = []
    for k in range(10):
        rr = (W * 0.27) if k % 2 == 0 else (W * 0.12)
        a = math.radians(-90 + k * 36)
        pts.append((c + rr * math.cos(a), c + rr * math.sin(a)))
    d.polygon(pts, fill=(255, 255, 255, 255), outline=OUTLINE, width=4 * SS)
    img.resize((size, size), Image.LANCZOS).save(os.path.join(OUT, "wheel_hub.png"))


def wheel_pointer(w=120, h=150):
    W, H = w * SS, h * SS
    img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # aşağı bakan damla: üstte yuvarlak, altta sivri uç
    def shape(inset, fill):
        r = W / 2 - inset
        d.ellipse((W / 2 - r, inset, W / 2 + r, inset + 2 * r), fill=fill)
        d.polygon([(W / 2 - r * 0.86, inset + r * 1.5), (W / 2 + r * 0.86, inset + r * 1.5), (W / 2, H - inset * 1.6)], fill=fill)
    shape(2 * SS, OUTLINE)
    shape(9 * SS, hexc('#ff5f7e'))
    shape(18 * SS, hexc('#ff8ea3'))
    rr = W * 0.13
    d.ellipse((W / 2 - rr, W * 0.36 - rr, W / 2 + rr, W * 0.36 + rr), fill=(255, 255, 255, 230))
    img.resize((w, h), Image.LANCZOS).save(os.path.join(OUT, "wheel_pointer.png"))


wheel_disc()
wheel_hub()
wheel_pointer()
print("done")
