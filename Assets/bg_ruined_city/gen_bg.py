"""Parallax background Ruined City (senja) – pixel art 640x360, bisa diulang kiri-kanan.
Palet diambil dari sheet Ruined City di Koleksi Aset."""
import random, math
from PIL import Image

W, H = 640, 360
def hx(h, a=255):
    h = h.lstrip('#'); return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)

# ---------------- palet ----------------
SKY = [hx('0b1b31'), hx('1a2140'), hx('2b2a4d'), hx('45345a'), hx('5b3f50'),
       hx('784e59'), hx('905f64'), hx('b06a5c'), hx('c8642a'), hx('e08a4a'), hx('f0b066')]
FAR = dict(body=hx('4a4566'), dark=hx('413d5c'), rim=hx('8a5c68'), win=hx('c38374'), winoff=hx('453f60'))
MID = dict(body=hx('2a2c48'), dark=hx('22243e'), rim=hx('905f64'), win=hx('e08a4a'), winoff=hx('30324f'))
NEAR = dict(body=hx('141428'), dark=hx('0e0e1e'), rim=hx('5b3f50'), win=hx('e9a24c'), winoff=hx('1b1b30'))

BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]

def new(): return Image.new('RGBA', (W, H), (0, 0, 0, 0))

def put(px, x, y, c):
    if 0 <= y < H: px[x % W, y] = c

# ---------------- langit ----------------
def sky(seed=3):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (W, H)); px = im.load()
    horizon = 235
    stops = len(SKY) - 1
    for y in range(H):
        t = min(1.0, max(0.0, (y-10) / horizon)) ** 1.1 * stops
        for x in range(W):
            i = int(t); f = t - i
            j = i + (1 if f * 16 > BAYER[y % 4][x % 4] else 0)
            px[x, y] = SKY[min(j, stops)]
    # matahari di kanan bawah
    sx, sy, r = 520, 188, 14
    for y in range(sy - r - 6, sy + r + 6):
        for x in range(sx - r - 6, sx + r + 6):
            d = math.hypot(x - sx, y - sy)
            if d <= r - 4: px[x, y] = hx('ffe0a0')
            elif d <= r: px[x, y] = hx('f6c070')
            elif d <= r + 5 and BAYER[y % 4][x % 4] < (r + 5 - d) * 3: px[x, y] = hx('f0b066')
    # awan: pita-pita panjang
    for _ in range(9):
        cy = rnd.randint(25, 160); cx = rnd.randint(0, W); ln = rnd.randint(120, 260); th = rnd.randint(6, 14)
        dark = hx('2b2a4d') if cy < 110 else hx('5b3f50')
        lite = hx('784e59') if cy < 110 else hx('c38374')
        for dx in range(ln):
            x = cx + dx
            prof = math.sin(math.pi * dx / ln)
            h = max(1, int(th * prof + rnd.random()))
            top = cy - h // 2 + int(2 * math.sin(dx / 17))
            for k in range(h):
                put(px, x, top + k, dark)
            put(px, x, top + h, lite)  # tepi bawah kena cahaya
    return im

# ---------------- gedung ----------------
def building(px, x0, w, top, base, pal, rnd, holes=False, rim_right=True, windows=0.5):
    # siluet dengan atap rusak
    tops = []
    t = top
    broken = rnd.random() < 0.6
    for i in range(w):
        if broken and rnd.random() < 0.18: t = min(base - 8, max(top - 2, t + rnd.choice([-3, -2, 2, 3, 4])))
        tops.append(t)
    if rnd.random() < 0.5:  # runtuh miring di satu sisi
        side = rnd.choice([0, 1]); cut = rnd.randint(w // 4, w // 2)
        for i in range(cut):
            k = i if side == 0 else w - 1 - i
            tops[k] = max(tops[k], top + (cut - i) * rnd.randint(1, 3))
    for i in range(w):
        for y in range(tops[i], base):
            put(px, x0 + i, y, pal['body'])
        put(px, x0 + i, tops[i], pal['rim'] if rnd.random() < 0.5 else pal['body'])
    # rim light di sisi kanan (menghadap matahari)
    for y in range(min(tops), base):
        i = w - 1
        if y >= tops[i]: put(px, x0 + i + (0 if rim_right else -w + 1), y, pal['rim'])
    # sisi kiri lebih gelap
    for y in range(tops[0], base): put(px, x0, y, pal['dark'])
    # jendela
    ww, wh, gx, gy = rnd.choice([(1, 2, 3, 4), (2, 2, 4, 5), (2, 3, 4, 6), (1, 1, 2, 3)])
    for yy in range(min(tops) + 4, base - 4, gy):
        for xx in range(2, w - 2, gx):
            if yy < tops[min(xx, w - 1)] + 3: continue
            r = rnd.random()
            if holes and r < 0.22: col = (0, 0, 0, 0)          # lubang, langit tembus
            elif r < windows * 0.12: col = pal['win']          # jendela menyala
            else: col = pal['winoff']
            for a in range(ww):
                for b in range(wh):
                    put(px, x0 + xx + a, yy + b, col)
    # antena / rangka besi
    if rnd.random() < 0.35:
        ax = x0 + rnd.randint(2, max(2, w - 3)); ah = rnd.randint(6, 16)
        for y in range(min(tops) - ah, min(tops) + 1): put(px, ax, y, pal['body'])
    if holes and rnd.random() < 0.5:  # rangka besi mencuat
        for k in range(rnd.randint(2, 4)):
            bx = x0 + rnd.randint(1, w - 2); bh = rnd.randint(4, 10)
            for y in range(tops[bx - x0] - bh, tops[bx - x0]): put(px, bx, y, pal['body'])

def city(seed, pal, top_rng, w_rng, base, holes=False, windows=0.5, gap=(0, 4)):
    rnd = random.Random(seed); im = new(); px = im.load()
    x = 0
    while x < W:
        w = rnd.randint(*w_rng)
        top = rnd.randint(*top_rng)
        building(px, x, w, top, base, pal, rnd, holes=holes, windows=windows)
        x += w + rnd.randint(*gap)
    # alas padat sampai bawah layar
    for y in range(base, H):
        for x in range(W): px[x, y] = pal['body']
    return im, px, rnd

def smoke(px, sx, sy, rnd):
    cols = [hx('3b3249'), hx('4e4b62'), hx('5b3f50')]
    x, y = sx, sy
    for i in range(26):
        r = 3 + i // 2
        for yy in range(-r, r + 1):
            for xx in range(-r, r + 1):
                d = (xx * xx + yy * yy) ** .5
                if d <= r and BAYER[(y + yy) % 4][(x + xx) % 4] < (11 if d < r - 2 else 5) - i // 5:
                    if px[(x + xx) % W, min(H-1,max(0,y + yy))][3] == 0 or True:
                        put(px, x + xx, y + yy, cols[min(2, i // 10)])
        x -= rnd.randint(3, 5); y -= rnd.randint(2, 3)

def wires(px, pal, rnd, base, poles):
    # tiang listrik + kabel melengkung
    for i, p in enumerate(poles):
        top = base - rnd.randint(70, 90)
        for y in range(top, base): put(px, p, y, pal['body']); put(px, p + 1, y, pal['body'])
        for xx in range(-5, 7): put(px, p + xx, top + 4, pal['body'])
        for xx in range(-3, 5): put(px, p + xx, top + 9, pal['body'])
        q = poles[(i + 1) % len(poles)] + (W if i + 1 == len(poles) else 0)
        for k, ly in enumerate((top + 4, top + 9)):
            span = q - p
            for xx in range(span):
                sag = int(10 * math.sin(math.pi * xx / span)) + k
                put(px, p + xx, ly + sag, pal['dark'])

def near_layer(seed):
    rnd = random.Random(seed); im = new(); px = im.load(); pal = NEAR; base = 300
    x = 0
    while x < W:
        kind = rnd.random() if x > 260 else 0.1; w = rnd.randint(30, 70)
        if kind < 0.45:  # kerangka gedung (skeleton)
            top = rnd.randint(150, 220)
            for y in range(top, base):
                put(px, x, y, pal['body']); put(px, x + 1, y, pal['body'])
                put(px, x + w, y, pal['body']); put(px, x + w - 1, y, pal['body'])
                put(px, x + w, y, pal['rim'])
            for y in range(top, base, rnd.choice([12, 14, 16])):
                for xx in range(w + 1):
                    if rnd.random() < 0.93: put(px, x + xx, y, pal['body']); put(px, x + xx, y + 1, pal['body'])
            # balok miring yang patah
            for d in range(0, min(w, 30)):
                put(px, x + d, top + d // 2, pal['body'])
        elif kind < 0.75:  # puing rendah
            top = rnd.randint(250, 275)
            building(px, x, w, top, base, pal, rnd, windows=0.2)
        x += w + rnd.randint(40, 110)
    wires(px, pal, rnd, base, sorted(rnd.sample(range(0, W, 8), 4)))
    # papan reklame
    bx = rnd.randint(60, 500); by = 205
    for y in range(by, by + 22):
        for xx in range(44): put(px, bx + xx, y, pal['body'])
    for xx in range(44): put(px, bx + xx, by, pal['rim'])
    for y in range(by + 22, base): put(px, bx + 8, y, pal['body']); put(px, bx + 34, y, pal['body'])
    for y in range(base, H):
        for xx in range(W): px[xx, y] = pal['body']
    return im

sky_im = sky()
far_im, far_px, rnd = city(11, FAR, (175, 235), (12, 30), 285, windows=0.5, gap=(1, 9))
rr = random.Random(99); x = 0
while x < W:
    w = rr.randint(10, 26); building(far_px, x, w, rr.randint(248, 268), 285, dict(FAR, body=hx('3f3a5a'), dark=hx('38344f')), rr, windows=0.3); x += w + rr.randint(0, 2)
smoke(far_px, 300, 205, rnd)
mid_im, _, _ = city(23, MID, (150, 240), (22, 46), 295, holes=True, windows=0.8, gap=(14, 46))
near_im = near_layer(37)

for name, im in (('bg_rc_0_sky', sky_im), ('bg_rc_1_far', far_im), ('bg_rc_2_mid', mid_im), ('bg_rc_3_near', near_im)):
    im.save(name + '.png')

def comp(off=(0, 0, 0, 0), width=W):
    out = Image.new('RGBA', (width, H))
    for im, o in zip((sky_im, far_im, mid_im, near_im), off):
        for k in range(-1, width // W + 2):
            out.alpha_composite(im, (k * W - o % W, 0)) if 0 <= k * W - o % W < width or k * W - o % W < 0 else None
    return out

comp().save('preview_640x360.png')
comp().resize((W * 2, H * 2), Image.NEAREST).save('preview_x2.png')
# tes sambungan: 2x lebar
wide = Image.new('RGBA', (W * 2, H))
for im in (sky_im, far_im, mid_im, near_im):
    wide.alpha_composite(im, (0, 0)); wide.alpha_composite(im, (W, 0))
wide.save('preview_tile_2x.png')
