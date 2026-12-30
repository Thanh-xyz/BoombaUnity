#!/usr/bin/env python3
"""Sinh toàn bộ hình và âm thanh của game Đom Đóm Nổ (tự vẽ, tự soạn, không dùng asset ngoài).

Chạy:  python3 Tools/domdom_assets.py
"""
import math
import random
import wave
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = Path(__file__).resolve().parent.parent / "Assets/DomDomNo/Resources/DomDomNo"
S = 4            # vẽ lớn gấp 4 rồi thu nhỏ để khử răng cưa
SIZE = 192       # 192 px = 1 ô
INK = (34, 30, 52, 255)


def draw_on(img):
    d = ImageDraw.Draw(img)
    d._image = img
    return d


def canvas(w=SIZE, h=SIZE):
    img = Image.new("RGBA", (w * S, h * S), (0, 0, 0, 0))
    return img, draw_on(img)


def B(*v):
    return [x * S for x in v]


def save(img, name):
    img.resize((img.width // S, img.height // S), Image.LANCZOS).save(OUT / f"{name}.png")


def shade(d, mask, fill):
    """Tô hình theo mask: vùng sáng trên-trái, bóng dưới-phải."""
    img = d._image
    x0, y0, x1, y1 = mask.getbbox() or (0, 0, 1, 1)
    w, h = x1 - x0, y1 - y0
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    dist = np.sqrt(((xx - w * 0.34) / w) ** 2 + ((yy - h * 0.26) / h) ** 2)
    base = np.array(fill[:3], np.float32)
    light = base + (255 - base) * 0.42
    dark = base * np.array([0.58, 0.54, 0.68], np.float32)
    k1 = np.clip(dist / 0.36, 0, 1)[..., None]
    k2 = np.clip((dist - 0.36) / 0.50, 0, 1)[..., None]
    rgb = light + (base - light) * k1
    rgb = rgb + (dark - rgb) * k2
    out = np.zeros((h, w, 4), np.uint8)
    out[..., :3] = rgb.clip(0, 255)
    out[..., 3] = np.asarray(mask.crop((x0, y0, x1, y1)), np.float32) * (fill[3] / 255)
    img.alpha_composite(Image.fromarray(out, "RGBA"), (x0, y0))


def shape(d, paint, stroke, fill, outline, w):
    if outline and fill[3] > 180:
        mask = Image.new("L", d._image.size, 0)
        paint(ImageDraw.Draw(mask))
        shade(d, mask, fill)
        stroke(d, None)
    else:
        stroke(d, fill)


def oval(d, box, fill, outline=INK, w=5):
    shape(d, lambda m: m.ellipse(B(*box), fill=255),
          lambda t, f: t.ellipse(B(*box), fill=f, outline=outline, width=w * S if outline else 0), fill, outline, w)


def rrect(d, box, r, fill, outline=INK, w=5):
    shape(d, lambda m: m.rounded_rectangle(B(*box), radius=r * S, fill=255),
          lambda t, f: t.rounded_rectangle(B(*box), radius=r * S, fill=f, outline=outline,
                                           width=w * S if outline else 0), fill, outline, w)


def poly(d, pts, fill, outline=INK, w=5):
    p = [(x * S, y * S) for x, y in pts]

    def stroke(t, f):
        if f:
            t.polygon(p, fill=f)
        if outline:
            t.line(p + [p[0], p[1]], fill=outline, width=w * S, joint="curve")

    shape(d, lambda m: m.polygon(p, fill=255), stroke, fill, outline, w)


def glow(img, cx, cy, r, color, alpha=255):
    """Quầng sáng tròn mờ dần, cộng phía sau nội dung đã vẽ."""
    w, h = img.size
    y, x = np.ogrid[0:h, 0:w]
    dist = np.sqrt((x - cx * S) ** 2 + (y - cy * S) ** 2) / (r * S)
    a = (np.clip(1 - dist, 0, 1) ** 1.6 * alpha).astype(np.uint8)
    layer = np.zeros((h, w, 4), np.uint8)
    layer[..., :3] = color
    layer[..., 3] = a
    img.alpha_composite(Image.fromarray(layer, "RGBA"))


# ---------------------------------------------------------------- nền và vật cản
def ground(name, base, seed):
    rnd = random.Random(seed)
    img, d = canvas()
    edge = tuple(int(c * 0.86) for c in base[:3]) + (255,)
    lite = tuple(min(255, int(c * 1.10)) for c in base[:3]) + (255,)
    d.rectangle(B(0, 0, SIZE, SIZE), fill=edge)
    d.rounded_rectangle(B(3, 3, 189, 189), radius=26 * S, fill=lite)
    d.rounded_rectangle(B(5, 9, 189, 189), radius=24 * S, fill=base)
    for _ in range(9):
        x, y = rnd.randint(22, SIZE - 22), rnd.randint(26, SIZE - 22)
        tone = rnd.choice([18, 26, -16])
        col = tuple(max(0, min(255, c + tone)) for c in base[:3]) + (255,)
        for dx in (-8, 0, 8):
            d.line(B(x, y + 8, x + dx, y - 7), fill=col, width=4 * S)
    for _ in range(2):
        x, y = rnd.randint(30, SIZE - 30), rnd.randint(30, SIZE - 30)
        petal = rnd.choice([(196, 222, 255, 235), (255, 214, 232, 235), (255, 240, 170, 235)])
        for i in range(5):
            a = i * 2 * math.pi / 5
            d.ellipse(B(x + 6 * math.cos(a) - 4, y + 6 * math.sin(a) - 4,
                        x + 6 * math.cos(a) + 4, y + 6 * math.sin(a) + 4), fill=petal)
        d.ellipse(B(x - 3, y - 3, x + 3, y + 3), fill=(240, 170, 60, 255))
    save(img, name)


def rock():
    """Khối đá 2.5D: mặt trên sáng, mặt trước tối, phủ rêu."""
    img, d = canvas()
    rrect(d, (3, 8, 189, 189), 28, (88, 90, 122, 255), w=5)
    rrect(d, (3, 3, 189, 140), 28, (146, 154, 184, 255), w=5)
    rrect(d, (20, 18, 172, 122), 20, (162, 172, 200, 255), None)
    for x in (66, 126):
        d.line(B(x, 144, x - 4, 184), fill=(52, 52, 82, 255), width=5 * S)
    d.line(B(108, 34, 92, 62, 104, 86), fill=(108, 114, 148, 255), width=6 * S, joint="curve")
    for x, y, rx, ry in [(36, 24, 30, 18), (62, 18, 22, 14), (26, 44, 18, 16), (152, 118, 26, 17), (170, 102, 14, 14)]:
        oval(d, (x - rx, y - ry, x + rx, y + ry), (108, 176, 104, 255), None)
        d.ellipse(B(x - rx * 0.5, y - ry * 0.7, x + rx * 0.2, y - ry * 0.1), fill=(160, 214, 130, 255))
    save(img, "rock")


def mushroom():
    img, d = canvas()
    oval(d, (28, 146, 164, 186), (0, 0, 0, 70), None)
    rrect(d, (66, 100, 126, 172), 26, (246, 232, 208, 255))
    d.chord(B(12, 24, 180, 190), 180, 360, fill=(226, 92, 96, 255), outline=INK, width=6 * S)
    for x, y, r in [(58, 70, 15), (104, 46, 12), (138, 82, 17), (88, 88, 9)]:
        oval(d, (x - r, y - r, x + r, y + r), (255, 240, 226, 255), None)
    for x in (82, 110):
        oval(d, (x - 6, 128, x + 6, 144), INK, None)
    save(img, "crate_mushroom")


def pot():
    img, d = canvas()
    oval(d, (28, 146, 164, 186), (0, 0, 0, 70), None)
    for x, y, a in [(58, 62, -1), (96, 40, 0), (134, 62, 1)]:
        d.line(B(96, 110, x, y), fill=(78, 140, 86, 255), width=9 * S)
        oval(d, (x - 24, y - 16, x + 24, y + 16), (124, 196, 108, 255), w=4)
    poly(d, [(42, 98), (150, 98), (134, 174), (58, 174)], (204, 118, 78, 255), w=6)
    rrect(d, (34, 86, 158, 112), 10, (232, 146, 98, 255), w=5)
    save(img, "crate_pot")


# ---------------------------------------------------------------- nhân vật
def frog(name, hopping=False):
    img, d = canvas()
    green, belly, dark = (112, 206, 96, 255), (222, 244, 170, 255), (78, 164, 76, 255)
    if hopping:
        oval(d, (16, 128, 74, 190), dark)
        oval(d, (118, 128, 176, 190), dark)
    else:
        oval(d, (20, 140, 82, 182), dark)
        oval(d, (110, 140, 172, 182), dark)
    oval(d, (30, 62, 162, 170), green, w=6)
    oval(d, (60, 108, 132, 164), belly, None)
    for x in (64, 128):
        oval(d, (x - 30, 26, x + 30, 88), green, w=6)
        oval(d, (x - 19, 37, x + 19, 77), (255, 255, 255, 255), None)
        oval(d, (x - 10, 46, x + 10, 72), INK, None)
        oval(d, (x - 2, 50, x + 6, 58), (255, 255, 255, 255), None)
    for x in (52, 140):
        oval(d, (x - 12, 94, x + 12, 110), (255, 140, 140, 200), None)
    if hopping:
        oval(d, (80, 94, 112, 122), (150, 60, 80, 255), w=4)
    else:
        d.arc(B(72, 76, 120, 114), 25, 155, fill=INK, width=6 * S)
    # mũ lá
    poly(d, [(96, 16), (122, 4), (138, 22), (112, 34)], (72, 150, 74, 255), w=4)
    d.line(B(96, 40, 112, 24), fill=INK, width=5 * S)
    save(img, name)


def crab():
    img, d = canvas()
    red, lite, dark = (232, 94, 76, 255), (255, 150, 112, 255), (176, 60, 62, 255)
    for x0, x1, y in [(58, 20, 138), (58, 30, 160), (134, 172, 138), (134, 162, 160)]:
        d.line(B(x0, 128, x1, y), fill=INK, width=17 * S)
        d.line(B(x0, 128, x1, y), fill=dark, width=9 * S)
    for x, flip in [(34, 1), (158, -1)]:
        d.line(B(96 - 40 * flip, 112, x, 82), fill=INK, width=20 * S)
        d.line(B(96 - 40 * flip, 112, x, 82), fill=dark, width=11 * S)
        oval(d, (x - 28, 40, x + 28, 94), red, w=6)
        poly(d, [(x - 8 * flip, 38), (x + 16 * flip, 38), (x + 2 * flip, 68)], (0, 0, 0, 0), None)
        d.line(B(x + 4 * flip, 40, x + 2 * flip, 66), fill=INK, width=7 * S)
    for x in (74, 118):
        d.line(B(x, 100, x, 64), fill=INK, width=14 * S)
        oval(d, (x - 17, 42, x + 17, 76), (255, 255, 255, 255))
        oval(d, (x - 7, 54, x + 7, 70), INK, None)
    oval(d, (42, 84, 150, 172), red, w=6)
    oval(d, (62, 94, 130, 122), lite, None)
    d.line(B(60, 36, 90, 48), fill=INK, width=8 * S)
    d.line(B(132, 36, 102, 48), fill=INK, width=8 * S)
    d.arc(B(78, 134, 114, 166), 200, 340, fill=INK, width=6 * S)
    save(img, "crab")


def shadow():
    img, d = canvas()
    oval(d, (36, 80, 156, 116), (0, 0, 0, 100), None)
    save(img.filter(ImageFilter.GaussianBlur(3 * S)), "shadow")


# ---------------------------------------------------------------- bom, lửa, vật phẩm
def draw_jar(img, d, k=1.0, ox=0.0, oy=0.0):
    def box(a, b, c, e):
        return (ox + a * k, oy + b * k, ox + c * k, oy + e * k)

    glow(img, ox + 96 * k, oy + 112 * k, 92 * k, (255, 226, 110), 170)
    d = draw_on(img)
    rrect(d, box(42, 54, 150, 176), 36 * k, (176, 226, 240, 215), w=max(3, int(6 * k)))
    rrect(d, box(58, 30, 134, 60), 8 * k, (190, 128, 84, 255), w=max(3, int(5 * k)))
    for x, y, r in [(78, 100, 12), (116, 126, 15), (84, 146, 9), (118, 90, 8)]:
        glow(img, ox + x * k, oy + y * k, r * 2.6 * k, (255, 236, 96), 255)
        ImageDraw.Draw(img).ellipse(
            B(*box(x - r * 0.55, y - r * 0.55, x + r * 0.55, y + r * 0.55)), fill=(255, 252, 200, 255))
    ImageDraw.Draw(img).line(B(*box(58, 84, 58, 142)), fill=(255, 255, 255, 220), width=max(2, int(9 * k)) * S)


def jar():
    img, d = canvas()
    draw_jar(img, d)
    save(img, "jar")


def sparks():
    """Lửa đom đóm: tâm, thân (nằm ngang) và đầu mút (hướng sang phải)."""
    rnd = random.Random(7)
    layers = [(76, (255, 150, 60, 210)), (52, (255, 214, 82, 240)), (28, (255, 250, 214, 255))]

    def dots(d, x0, x1):
        for _ in range(16):
            x, y, r = rnd.uniform(x0, x1), rnd.uniform(18, 174), rnd.uniform(3, 7)
            d.ellipse(B(x - r, y - r, x + r, y + r), fill=(255, 246, 150, 230))

    img, d = canvas()
    for half, col in layers:
        d.rectangle(B(0, 96 - half, SIZE, 96 + half), fill=col)
    dots(d, 12, 180)
    save(img, "spark_beam")

    img, d = canvas()
    for half, col in layers:
        d.rounded_rectangle(B(-60, 96 - half, 96 + half * 1.15, 96 + half), radius=half * S, fill=col)
    dots(d, 12, 150)
    save(img, "spark_tip")

    img, d = canvas()
    for half, col in layers:
        d.rectangle(B(0, 96 - half, SIZE, 96 + half), fill=col)
        d.rectangle(B(96 - half, 0, 96 + half, SIZE), fill=col)
    for r, col in [(70, (255, 214, 82, 255)), (44, (255, 253, 232, 255))]:
        d.ellipse(B(96 - r, 96 - r, 96 + r, 96 + r), fill=col)
    save(img, "spark_center")


def items():
    def badge(color):
        img, d = canvas()
        glow(img, 96, 96, 94, color, 190)
        d = draw_on(img)
        oval(d, (32, 32, 160, 160), (250, 246, 230, 255), w=6)
        oval(d, (42, 42, 150, 150), color + (90,), None)
        return img, d

    img, d = badge((110, 196, 255))
    draw_jar(img, d, 0.56, 36, 36)
    d = draw_on(img)
    rrect(d, (118, 118, 172, 172), 14, (66, 140, 232, 255), w=5)
    d.line(B(132, 145, 158, 145), fill=(255, 255, 255, 255), width=8 * S)
    d.line(B(145, 132, 145, 158), fill=(255, 255, 255, 255), width=8 * S)
    save(img, "item_jar")

    img, d = badge((255, 150, 70))
    pts = []
    for i in range(16):
        a, r = i * math.pi / 8, 56 if i % 2 == 0 else 24
        pts.append((96 + r * math.cos(a), 96 + r * math.sin(a)))
    poly(d, pts, (255, 170, 52, 255), w=5)
    oval(d, (78, 78, 114, 114), (255, 244, 170, 255), None)
    save(img, "item_spark")

    img, d = badge((140, 220, 120))
    poly(d, [(72, 52), (110, 52), (110, 104), (142, 112), (144, 138), (72, 138)], (108, 190, 92, 255), w=6)
    rrect(d, (68, 132, 148, 148), 6, (120, 84, 60, 255), w=4)
    for y in (70, 92, 114):
        d.line(B(40, y, 62, y), fill=INK, width=6 * S)
    save(img, "item_speed")

    img, d = badge((255, 130, 170))
    poly(d, [(96, 48), (130, 104), (132, 122), (118, 142), (96, 148), (74, 142), (60, 122), (62, 104)],
         (86, 190, 244, 255), w=6)
    oval(d, (76, 104, 92, 126), (235, 250, 255, 255), None)
    save(img, "item_dew")


# ---------------------------------------------------------------- giao diện
def ui():
    def heart(name, fill):
        img, d = canvas()
        pts = []
        for i in range(60):
            t = i / 60 * 2 * math.pi
            x = 16 * math.sin(t) ** 3
            y = 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)
            pts.append((96 + x * 5.2, 90 - y * 5.2))
        poly(d, pts, fill, w=9)
        oval(d, (48, 50, 78, 76), (255, 255, 255, 150), None)
        save(img, name)

    heart("heart", (240, 86, 110, 255))
    heart("heart_empty", (80, 76, 104, 255))

    img, d = canvas()
    rrect(d, (4, 4, 188, 188), 40, (255, 255, 255, 255), (255, 214, 120, 255), 8)
    save(img, "panel")

    img, d = canvas()
    oval(d, (6, 6, 186, 186), (255, 255, 255, 255), (255, 214, 120, 255), 8)
    save(img, "circle")

    img, d = canvas()
    poly(d, [(36, 150), (34, 84), (80, 40), (160, 30), (152, 108), (108, 152)], (130, 214, 104, 255), w=8)
    d.line(B(30, 164, 130, 62), fill=INK, width=8 * S)
    save(img, "icon_hop")

    img, d = canvas()
    poly(d, [(46, 96), (130, 40), (130, 152)], INK, None)
    save(img, "arrow")


def background():
    w, h = 1920, 1080
    y = np.linspace(0, 1, h)[:, None, None]
    top, bottom = np.array([20, 24, 58]), np.array([30, 66, 74])
    arr = (top * (1 - y) + bottom * y).repeat(w, axis=1).astype(np.uint8)
    img = Image.fromarray(arr, "RGB").convert("RGBA")
    rnd = random.Random(11)
    d = ImageDraw.Draw(img)
    for _ in range(140):
        x, yy, r = rnd.randint(0, w), rnd.randint(0, h // 2), rnd.choice([1, 1, 2])
        d.ellipse([x - r, yy - r, x + r, yy + r], fill=(220, 226, 255, 180))
    d.ellipse([1640, 80, 1780, 220], fill=(252, 240, 196, 255))
    d.ellipse([1600, 60, 1724, 184], fill=(24, 30, 64, 255))
    for x in range(-40, w + 80, 46):
        hh = rnd.randint(60, 230)
        d.polygon([(x - 34, h), (x + rnd.randint(-30, 30), h - hh), (x + 34, h)], fill=(18, 46, 48, 255))
    for _ in range(60):
        x, yy, r = rnd.randint(0, w), rnd.randint(h // 3, h), rnd.randint(8, 22)
        layer = Image.new("RGBA", (r * 2, r * 2), (0, 0, 0, 0))
        ld = ImageDraw.Draw(layer)
        ld.ellipse([r - 3, r - 3, r + 3, r + 3], fill=(255, 240, 140, 255))
        halo = layer.filter(ImageFilter.GaussianBlur(r / 3))
        halo.alpha_composite(layer)
        img.alpha_composite(halo, (max(0, x - r), max(0, yy - r)))
    d = ImageDraw.Draw(img)
    for x0, x1, sag in [(-20, 420, 90), (1500, 1940, 90)]:
        pts = [(x0 + (x1 - x0) * t / 40, 150 + sag * 4 * (t / 40) * (1 - t / 40)) for t in range(41)]
        d.line(pts, fill=(90, 80, 110, 255), width=4)
        for i in range(4, 40, 8):
            x, yy = pts[i]
            col = rnd.choice([(255, 150, 80), (255, 100, 120), (255, 208, 90)])
            halo = Image.new("RGBA", (160, 160), (0, 0, 0, 0))
            ImageDraw.Draw(halo).ellipse([50, 50, 110, 110], fill=col + (150,))
            img.alpha_composite(halo.filter(ImageFilter.GaussianBlur(22)), (max(0, int(x) - 80), max(0, int(yy) - 50)))
            d = ImageDraw.Draw(img)
            d.ellipse([x - 22, yy + 8, x + 22, yy + 60], fill=col + (255,), outline=(60, 30, 50, 255), width=3)
            d.ellipse([x - 12, yy + 16, x + 4, yy + 40], fill=(255, 244, 200, 255))
            d.rectangle([x - 10, yy + 2, x + 10, yy + 10], fill=(70, 46, 60, 255))
    img.convert("RGB").save(OUT / "background.png")


# ---------------------------------------------------------------- âm thanh
RATE = 22050


def write_wav(name, data):
    data = np.clip(data, -1, 1)
    with wave.open(str(OUT / f"{name}.wav"), "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(RATE)
        f.writeframes((data * 32767).astype(np.int16).tobytes())


def tone(freq, dur, vol=0.5, shape="sine", decay=6.0, end=None):
    n = int(RATE * dur)
    t = np.arange(n) / RATE
    f = np.full(n, float(freq)) if end is None else np.linspace(freq, end, n)
    ph = 2 * np.pi * np.cumsum(f) / RATE
    if shape == "tri":
        s = 2 / np.pi * np.arcsin(np.sin(ph))
    elif shape == "square":
        s = np.sign(np.sin(ph)) * 0.6
    else:
        s = np.sin(ph)
    env = np.exp(-decay * t) * np.minimum(1, t / 0.008) * np.minimum(1, (dur - t) / 0.012)
    return s * env * vol


def midi(n):
    return 440 * 2 ** ((n - 69) / 12)


def seq(notes, step, **kw):
    return np.concatenate([tone(midi(n), step, **kw) if n else np.zeros(int(RATE * step)) for n in notes])


def sounds():
    rng = np.random.default_rng(3)
    write_wav("sfx_place", tone(300, 0.14, 0.6, end=170, decay=14))
    n = int(RATE * 0.55)
    t = np.arange(n) / RATE
    noise = np.convolve(rng.uniform(-1, 1, n), np.ones(9) / 9, mode="same")
    boom = noise * np.exp(-7 * t) * 1.6 + tone(130, 0.55, 0.7, end=45, decay=6)[:n]
    write_wav("sfx_boom", boom * 0.8)
    write_wav("sfx_item", seq([76, 81, 88], 0.07, vol=0.45, shape="tri", decay=10))
    write_wav("sfx_hop", tone(240, 0.22, 0.45, "square", decay=8, end=720))
    write_wav("sfx_hurt", tone(520, 0.3, 0.5, "square", decay=7, end=150))
    write_wav("sfx_win", seq([72, 76, 79, 0, 79, 84], 0.13, vol=0.45, shape="tri", decay=5))
    write_wav("sfx_lose", seq([67, 63, 60, 55], 0.22, vol=0.45, shape="tri", decay=4))
    write_wav("sfx_click", tone(880, 0.06, 0.35, decay=30))

    # Nhạc nền tự soạn: 8 ô nhịp 4/4, ngũ cung, 112 BPM, lặp liền mạch.
    step = 60 / 112 / 2  # móc đơn
    melody = [
        74, 0, 77, 79, 81, 0, 79, 0, 77, 74, 0, 72, 74, 0, 0, 0,
        81, 0, 84, 81, 79, 0, 77, 0, 79, 81, 0, 77, 74, 0, 0, 0,
        86, 0, 84, 0, 81, 79, 81, 0, 77, 0, 79, 77, 74, 0, 72, 0,
        74, 77, 79, 0, 81, 0, 84, 0, 81, 79, 77, 72, 74, 0, 0, 0,
    ]
    roots = [50, 48, 53, 50, 46, 48, 50, 45]
    bass = []
    for r in roots:
        bass += [r, 0, r + 7, 0, r, 0, r + 7, r + 12]
    lead = seq(melody, step, vol=0.20, shape="tri", decay=7)
    low = seq(bass, step, vol=0.22, decay=5)
    tick = np.zeros_like(lead)
    hat = rng.uniform(-1, 1, 500) * np.exp(-np.arange(500) / 70) * 0.07
    for i in range(1, len(melody), 2):
        p = int(i * int(RATE * step))
        tick[p:p + 500] += hat
    write_wav("bgm", lead + low + tick)


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    ground("ground_a", (58, 108, 92, 255), 1)
    ground("ground_b", (52, 98, 86, 255), 2)
    rock()
    mushroom()
    pot()
    frog("frog")
    frog("frog_hop", hopping=True)
    crab()
    shadow()
    jar()
    sparks()
    items()
    ui()
    background()
    sounds()
    print(f"Đã sinh {len(list(OUT.glob('*.png')))} hình, {len(list(OUT.glob('*.wav')))} âm thanh vào {OUT}")
