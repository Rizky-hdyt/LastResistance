"""Objek lingkungan Ruined City (F3–F8), palet sama dengan tileset dan background."""
import random, math
from PIL import Image
from pix import P, T, hx, new, rect, outline, blob, nudge, BAYER

def circle(px, cx, cy, r, c, w=None, h=None):
    for y in range(-r, r + 1):
        for x in range(-r, r + 1):
            if x * x + y * y <= r * r + r * .6:
                try: px[cx + x, cy + y] = c
                except IndexError: pass

def noise_fill(px, x0, y0, x1, y1, base, alt, p, rnd):
    for y in range(y0, y1):
        for x in range(x0, x1):
            px[x, y] = alt if rnd.random() < p else base

def rust_patch(px, cx, cy, r, rnd, ok=lambda c: True):
    for y in range(-r, r + 1):
        for x in range(-r - 1, r + 2):
            if x * x / 1.4 + y * y <= r * r and rnd.random() < .55:
                try:
                    if px[cx + x, cy + y][3] and ok(px[cx + x, cy + y]):
                        px[cx + x, cy + y] = P['r0'] if rnd.random() < .6 else P['r1']
                except IndexError: pass

# ---------- 1. mobil terbalik (pijakan, tinggi < 2 tile) ----------
def car():
    rnd = random.Random(1); W, H = 84, 44; im = new(W, H); px = im.load()
    body, lite, dark = hx('5b3f50'), hx('784e59'), hx('3b2a3a')
    # atap (di bawah, penyok rata ke tanah)
    for y in range(32, 43):
        inset = (y - 32) // 2
        for x in range(16 + inset, 66 - inset // 2): px[x, y] = dark if y > 39 else body
    # kaca jendela pecah
    for y in range(23, 32):
        for x in range(14, 70):
            if x < 14 + (32 - y) // 2 or x > 70 - (32 - y) // 3: continue
            px[x, y] = hx('22243e') if (x // 9) % 2 == 0 else hx('2a2c48')
    for x in (30, 31, 48, 49):
        for y in range(23, 32): px[x, y] = body                       # tiang pintu
    for s in ((20, 25), (55, 27), (40, 24)):                          # pecahan kaca terkena cahaya
        px[s[0], s[1]] = P['c5']; px[s[0] + 1, s[1] + 1] = P['c4']
    # bodi
    for y in range(12, 23):
        for x in range(3, 81):
            px[x, y] = lite if y == 12 else (body if y < 20 else dark)
    for x in range(3, 81): px[x, 17] = dark if x % 24 else body       # garis pintu
    px[80, 14] = P['y1']; px[80, 15] = P['r3']                         # lampu belakang
    px[3, 14] = P['w1']
    # kolong mobil (atas, jadi pijakan datar)
    for y in range(8, 12):
        for x in range(6, 78): px[x, y] = P['c1'] if y > 8 else P['c2']
    for x in range(6, 78): px[x, 8] = P['rim'] if x % 7 else P['c3']
    for x in range(24, 60): px[x, 10] = P['c0']                       # knalpot / poros
    # roda di atas
    for cx in (17, 66):
        circle(px, cx, 6, 6, P['d0']); circle(px, cx, 6, 3, P['c3']); px[cx, 6] = P['c1']
        px[cx + 2, 2] = P['c4']
    for c in ((25, 15, 3), (60, 19, 3), (45, 21, 2), (72, 13, 2)):
        rust_patch(px, c[0], c[1], c[2], rnd, ok=lambda c: c in (body, lite, dark))
    return outline(im)

# ---------- 2. bus rongsok ----------
def bus():
    rnd = random.Random(2); W, H = 180, 76; im = new(W, H); px = im.load()
    body, lite, dark = hx('6a573e'), hx('82694a'), hx('4a3b2e')
    for y in range(6, 62):
        for x in range(2, 178):
            sag = 0 if x < 120 else (x - 120) // 12                      # roda kanan hilang, bodi melorot
            if y < 6 + sag: continue
            px[x, y] = lite if y < 9 + sag else (body if y < 46 else dark)
    for x in range(2, 178): px[x, 46] = hx('3b2a24')                    # garis bawah jendela
    # jendela pecah
    for i in range(9):
        x0 = 10 + i * 18
        for y in range(14, 34):
            for x in range(x0, x0 + 13):
                sag = 0 if x < 120 else (x - 120) // 12
                if i == 3 and y > 24: continue
                px[x, y + sag] = hx('22243e') if rnd.random() < .85 else hx('30324f')
        px[x0 + 2, 15] = P['c5']; px[x0 + 3, 16] = P['c4']
    # pintu
    for y in range(14, 60):
        for x in range(150, 164): px[x, y + 4] = dark if x in (150, 157, 163) else hx('22243e') if y < 40 else body
    # roda kiri
    circle(px, 30, 64, 10, P['d0']); circle(px, 30, 64, 5, P['c3']); circle(px, 30, 64, 2, P['c1'])
    # karat
    for _ in range(9):
        rust_patch(px, rnd.randint(6, 174), rnd.randint(38, 58), rnd.randint(2, 4), rnd, ok=lambda c: c in (body, lite, dark))
    for _ in range(5):
        rust_patch(px, rnd.randint(6, 174), rnd.randint(8, 12), 2, rnd, ok=lambda c: c in (body, lite, dark))
    # rak atap rusak
    for x in range(20, 120, 2): px[x, 4] = P['c1']
    for x in (20, 60, 100): px[x, 5] = P['c1']
    for y in range(6, 62):                                             # sisi kanan kena cahaya senja
        if px[177, y][3]: px[177, y] = P['rim']
    return outline(im)

# ---------- 3. tumpukan puing ----------
def rubble_pile():
    rnd = random.Random(3); W, H = 66, 30; im = new(W, H); px = im.load()
    for x in range(W):
        top = int(H - 2 - 24 * math.sin(math.pi * (x + 1) / (W + 1)) ** 1.3)
        for y in range(top, H): px[x, y] = P['d1'] if rnd.random() < .85 else P['d2']
    for _ in range(16):
        x = rnd.randint(4, W - 5); top = int(H - 2 - 24 * math.sin(math.pi * x / W) ** 1.3)
        blob(px, x, rnd.randint(top + 2, H - 3), rnd.randint(2, 4), P['c2'], P['c4'], P['c1'])
    for i in range(12): px[20 + i, 8 - i // 3 + 6] = P['r2']
    for i in range(9): px[44 - i // 3, 6 + i] = P['r1']
    return outline(im)

# ---------- 4. pagar kawat ----------
def fence():
    W, H = 64, 50; im = new(W, H); px = im.load()
    for x in range(W):                                                 # kawat anyaman wajik
        for y in range(10, 48):
            if (x + y) % 6 == 0 or (x - y) % 6 == 0:
                if not ((40 < x < 54) and (22 < y < 40)): px[x, y] = P['c3']   # sobekan
    for x in (1, 33):
        for y in range(4, 50): px[x, y] = P['c2']; px[x + 1, y] = P['c1']
        px[x, 4] = P['rim']
    for x in range(W): px[x, 10] = P['c2']; px[x, 47] = P['c1']        # palang atas & bawah
    for x in range(W):                                                 # kawat berduri
        y = 6 + round(2 * math.sin(x * .8))
        px[x, y] = P['c4']
        if x % 5 == 0: px[x, y - 1] = P['c4']; px[x, y + 1] = P['c4']
    for x in range(38, 56):                                            # kawat sobek menggantung
        px[x, 22 + (x - 38) // 3] = P['c4']
    return outline(im)

# ---------- 5. papan reklame rusak ----------
def billboard():
    rnd = random.Random(5); W, H = 76, 66; im = new(W, H); px = im.load()
    for x in (14, 58):
        for y in range(30, 66): px[x, y] = P['c2']; px[x + 1, y] = P['c1']
    for y in (40, 52):
        for x in range(14, 60): px[x, y] = P['c1']
    # panel poster pudar
    for y in range(2, 32):
        for x in range(2, 74):
            if x > 58 and y > 32 - (x - 58) * 1.6: continue                    # sudut sobek
            band = (y // 6) % 3
            c = [hx('4e3e4e'), hx('3e4656'), hx('5a4640')][band]
            px[x, y] = c if rnd.random() < .9 else nudge(c, -18)
    for x in range(2, 74): px[x, 1] = P['c2']; px[x, 2] = P['rim']
    for y in range(2, 32): px[1, y] = P['c2']
    # kertas poster terkelupas
    for i in range(10):
        for j in range(6 - i // 2): px[20 + i, 32 + j] = hx('6a4a5a')
    for _ in range(5): rust_patch(px, rnd.randint(4, 70), rnd.randint(4, 28), 2, rnd)
    # lampu sorot di atas
    for x in (24, 50): px[x, 0] = P['c1']; px[x + 1, 0] = P['c1']
    return outline(im)

# ---------- 6. potongan gedung runtuh ----------
def wall_chunk():
    rnd = random.Random(6); W, H = 66, 74; im = new(W, H); px = im.load()
    for x in range(W):
        top = int(6 + 18 * abs(math.sin(x * .09 + .5)) + rnd.randint(0, 3))
        for y in range(top, H):
            px[x, y] = P['c1'] if (y // 16) % 2 else nudge(P['c1'], 6)
            if (y % 16) == 0 or x % 22 == 0: px[x, y] = P['c0']
        px[x, top] = P['rim'] if x > W // 2 else P['c3']
    # lubang jendela
    for y in range(34, 56):
        for x in range(18, 42): px[x, y] = P['d0']
    for x in range(18, 42): px[x, 56] = P['c3']                         # ambang jendela
    for y in range(34, 56): px[41, y] = P['c3']
    for i in range(14):                                                # besi beton mencuat
        px[10 + i // 4, 22 - i] = P['r2']; px[50 + i // 5, 26 - i] = P['r1']
    for _ in range(3): rust_patch(px, rnd.randint(4, 62), rnd.randint(40, 70), 2, rnd)
    return outline(im)

# ---------- 7. lampu jalan (nyala / mati) ----------
def lamp(on):
    W, H = 40, 100; im = new(W, H); px = im.load()
    for y in range(8, 98): px[8, y] = P['c2']; px[9, y] = P['c1']
    for x in range(5, 13): px[x, 96] = P['c2']; px[x, 97] = P['c1']; px[x, 98] = P['c1']
    for y in range(80, 96): px[7, y] = P['c2']; px[10, y] = P['c1']
    for i in range(18):                                                # lengan melengkung ke kanan
        x = 9 + i; y = 8 + round(6 * (1 - math.cos(math.pi * i / 36)) - 2 * math.sin(math.pi * i / 18))
        px[x, y] = P['c2']; px[x, y + 1] = P['c1']
    for x in range(22, 34):                                            # kap lampu
        px[x, 9] = P['c2']; px[x, 10] = P['c1']; px[x, 11] = P['c1']
    bulb = P['w0'] if on else P['c0']
    for x in range(24, 32): px[x, 12] = bulb
    for x in range(25, 31): px[x, 13] = P['w1'] if on else P['c1']
    outline(im)
    if on:                                                             # cahaya kerucut (semi transparan)
        for y in range(14, 60):
            half = 3 + (y - 14) // 3
            for x in range(28 - half, 28 + half + 1):
                if 0 <= x < W and px[x, y][3] == 0 and BAYER[y % 4][x % 4] < 9 - (y - 14) // 6:
                    px[x, y] = (255, 211, 107, 70)
    return im

# ---------- 8. peti biasa (kotak amunisi militer hijau) ----------
def crate(open_):
    W, H = 32, 28; im = new(W, H); px = im.load()
    y0 = 10
    for y in range(y0, 27):
        for x in range(2, 30):
            px[x, y] = P['g2'] if y < y0 + 2 else (P['g1'] if y < 24 else P['g0'])
    for y in range(y0, 27): px[29, y] = P['g3']                          # sisi kanan kena cahaya
    for x in range(2, 30): px[x, 18] = P['g0']                           # sabuk
    for x in (8, 23):
        for y in range(y0 + 1, 26): px[x, y] = P['g0']
    for x in range(12, 20): px[x, 21] = hx('c9c09a')                     # stensil pudar
    for x in (13, 15, 17): px[x, 21] = P['g1']
    for x in (4, 27): px[x, 15] = P['c4']; px[x, 16] = P['c3']           # gerendel
    if not open_:
        for y in range(6, 10):
            for x in range(1, 31): px[x, y] = P['g2'] if y > 6 else P['g3']
        px[15, 7] = P['c4']; px[16, 7] = P['c4']
    else:
        for y in range(y0, y0 + 3):
            for x in range(4, 28): px[x, y] = P['d0']                    # isi gelap (kosong)
        for y in range(0, 10):                                           # tutup terbuka ke belakang
            for x in range(3, 29): px[x, y] = P['g1'] if y > 1 else P['g2']
        for y in range(0, 10): px[28, y] = P['g3']
    return outline(im)

# ---------- 9. peti senjata (koper baja panjang) ----------
def weapon_case(open_):
    W, H = 58, 26; im = new(W, H); px = im.load()
    y0 = 12
    for y in range(y0, 25):
        for x in range(2, 56): px[x, y] = P['c2'] if y < y0 + 2 else (P['c1'] if y < 23 else P['c0'])
    for y in range(y0, 25): px[55, y] = P['rim']
    for x in range(2, 56):
        for y in (17, 18):
            px[x, y] = P['y1'] if ((x + y) // 3) % 2 == 0 else P['c0']      # garis hazard
    for x in (12, 44):                                                   # 2 gerendel
        for y in range(15, 21): px[x, y] = P['c4']; px[x + 1, y] = P['c3']
    for c in ((25, 22), (36, 14), (50, 21)): px[c[0], c[1]] = P['r2']; px[c[0] + 1, c[1]] = P['r1']
    if not open_:
        for y in range(8, 12):
            for x in range(1, 57): px[x, y] = P['c3'] if y == 8 else P['c2']
        for x in range(24, 34): px[x, 6] = P['c2']; px[x, 7] = P['c2']   # pegangan
        px[24, 7] = T; px[33, 7] = T
    else:
        for y in range(y0, y0 + 3):
            for x in range(4, 54): px[x, y] = hx('241c2a')               # busa dalam kosong
        for y in range(0, 12):                                           # tutup terbuka
            for x in range(3, 55): px[x, y] = P['c2'] if y > 1 else P['c3']
        for y in range(0, 12): px[54, y] = P['rim']
        for x in range(3, 55):
            for y in (5, 6): px[x, y] = P['y1'] if ((x + y) // 3) % 2 == 0 else P['c0']
    return outline(im)

# ---------- 10. checkpoint (suar di tiang) ----------
def checkpoint(on):
    W, H = 32, 64; im = new(W, H); px = im.load()
    for x in range(9, 23): px[x, 61] = P['c2']; px[x, 62] = P['c1']; px[x, 63] = P['c1']
    for y in range(20, 61): px[15, y] = P['c2']; px[16, y] = P['c1']
    for y in (30, 46):                                                   # garis hazard di tiang
        for k in range(3): px[15, y + k] = P['y1']; px[16, y + k] = P['y0']
    for y in range(8, 20):                                               # rumah lampu
        for x in range(11, 21):
            px[x, y] = P['c2'] if x in (11, 20) or y in (8, 19) else ((P['y2'] if y < 12 else P['y1']) if on else P['c1'])
    if on:
        for y in range(10, 18): px[13, y] = P['w0']
    for x in range(10, 22): px[x, 7] = P['c3']; px[x, 20] = P['c3']
    px[15, 5] = P['c2']; px[16, 5] = P['c2']; px[15, 6] = P['c2']; px[16, 6] = P['c2']
    outline(im)
    if on:                                                               # pendar (semi transparan)
        for y in range(0, 30):
            for x in range(W):
                d = math.hypot(x - 15.5, y - 13.5)
                if px[x, y][3] == 0 and 7 < d < 15 and BAYER[y % 4][x % 4] < (15 - d) * 1.4:
                    px[x, y] = (255, 211, 107, 90)
    return im

import os
os.makedirs('props', exist_ok=True)
items = {
    'prop_rc_car_flipped': car(), 'prop_rc_bus_wreck': bus(), 'prop_rc_rubble_pile': rubble_pile(),
    'prop_rc_fence': fence(), 'prop_rc_billboard': billboard(), 'prop_rc_wall_chunk': wall_chunk(),
}
for k, v in items.items(): v.save(f'props/{k}.png')

def strip(frames, name):
    w = max(f.width for f in frames); h = max(f.height for f in frames)
    s = new(w * len(frames), h)
    for i, f in enumerate(frames): s.alpha_composite(f, (i * w + (w - f.width) // 2, h - f.height))
    s.save(f'props/{name}.png'); return s

strip([lamp(True), lamp(False)], 'spr_rc_lamp')
strip([crate(False), crate(True)], 'spr_chest_normal')
strip([weapon_case(False), weapon_case(True)], 'spr_chest_weapon')
strip([checkpoint(False), checkpoint(True)], 'spr_checkpoint')
