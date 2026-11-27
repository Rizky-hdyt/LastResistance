"""Tileset Ruined City (F1) 32x32, palet cocok dengan background senja."""
import random, math
from PIL import Image
from pix import P, T, hx, new, rect, outline, blob, nudge, BAYER

S = 32

def fill_tex(seed, cracked=False):
    rnd = random.Random(seed); im = new(S, S); px = im.load()
    for y in range(S):
        for x in range(S):
            r = rnd.random()
            px[x, y] = P['d1'] if r < .86 else (P['d0'] if r < .95 else P['d2'])
    # bongkah beton dan batu
    for _ in range(5):
        r = rnd.randint(2, 4)
        blob(px, rnd.randrange(S), rnd.randrange(S), r, P['c2'], P['c3'], P['c1'], wrap=(S, S), ry=max(1, r - rnd.randint(0, 1)))
    for _ in range(5):
        blob(px, rnd.randrange(S), rnd.randrange(S), 1, P['d3'], P['d4'], P['d2'], wrap=(S, S))
    for _ in range(4):
        px[rnd.randrange(S), rnd.randrange(S)] = P['r1']
    if cracked:
        for _ in range(2):
            x, y = rnd.randrange(S), rnd.randrange(S)
            for i in range(rnd.randint(10, 18)):
                px[x % S, y % S] = P['d0']
                x += rnd.choice([1, 1, 0]); y += rnd.choice([1, 0, 0, -1])
        # besi beton bengkok
        x, y = rnd.randint(4, 24), rnd.randint(6, 24)
        for i in range(9):
            px[(x + i) % S, (y - i // 3) % S] = P['r2']
            px[(x + i) % S, (y - i // 3 + 1) % S] = P['r0']
    return im

def crust(px, seed, x0=0, x1=S):
    """lapisan aspal retak di atas tanah; tebalnya periodik supaya tile tersambung"""
    rnd = random.Random(seed)
    for x in range(x0, x1):
        th = 8 + round(1.2 * math.sin(2 * math.pi * x / S) + .8 * math.sin(4 * math.pi * x / S + 1))
        px[x, 0] = P['rim'] if (x * 7 + 3) % 5 else P['c4']          # tepi atas kena cahaya senja
        px[x, 1] = P['c4'] if (x * 3) % 7 else P['c5']
        for y in range(2, th):
            r = rnd.random()
            px[x, y] = P['c2'] if r < .7 else (P['c3'] if r < .85 else P['c1'])
        px[x, th] = P['c0']
        if rnd.random() < .25: px[x, th + 1] = P['c0']
    # retakan kecil di aspal
    for cx in (3, 13, 24):                       # sambungan lempeng aspal yang retak
        for y in range(1, 9): px[(cx + (y // 3)) % S, y] = P['c0']
        px[(cx + 1) % S, 1] = P['c3']
    for cx in (8, 19, 29):                       # gompal kecil di permukaan
        px[cx, 1] = P['c2']; px[cx + 1, 1] = P['c2']; px[cx, 2] = P['c1']

def ground_top(seed=5):
    im = fill_tex(101); px = im.load(); crust(px, seed); return im

def edge(top_img, side, face_light):
    im = top_img.copy(); px = im.load()
    # batas tepi bergerigi, periodik ke bawah supaya cocok dengan tile isi tepi
    bound = [3 + (1 if (y // 4) % 2 else 0) + (1 if y % 7 == 3 else 0) for y in range(S)]
    for y in range(S):
        b = bound[y] + (2 if y < 2 else (1 if y < 4 else 0))   # sudut atas sedikit gompal
        for x in range(b):
            X = x if side == 'L' else S - 1 - x
            px[X, y] = T
        X = b if side == 'L' else S - 1 - b
        px[X, y] = P['out']
        Xf = b + 1 if side == 'L' else S - 2 - b
        if px[Xf, y][3]:
            px[Xf, y] = face_light if y > 6 else P['c3']
    return im

def platform(kind):
    im = new(S, S); px = im.load()
    for x in range(S):
        px[x, 0] = P['out']
        px[x, 1] = P['rim'] if x % 6 else P['c5']
        px[x, 2] = P['c4']
        for y in range(3, 7):
            px[x, y] = P['y1'] if ((x + y) // 3) % 2 == 0 else P['c0']
        px[x, 7] = P['c1']; px[x, 8] = P['c0']; px[x, 9] = P['out']
    for x in (5, 17, 28):                                         # karat di garis kuning
        px[x, 4] = P['r2']; px[x + 1, 5] = P['r1']
    if kind in ('L', 'R'):
        xs = range(0, 4) if kind == 'L' else range(S - 4, S)
        for x in xs:
            for y in range(0, 10): px[x, y] = P['c1']
        for y in range(10): px[xs[0] if kind == 'L' else xs[-1], y] = P['out']
        bx = xs[1] if kind == 'L' else xs[2]
        px[bx, 3] = P['c5']; px[bx, 6] = P['c5']                 # baut
        for y in range(1, 9): px[xs[-1] if kind == 'L' else xs[0], y] = P['c0']
        px[xs[0] if kind == 'L' else xs[-1], 0] = T; px[xs[0] if kind == 'L' else xs[-1], 9] = T
    return im

def wall(seed, damaged=False):
    rnd = random.Random(seed); im = new(S, S); px = im.load()
    for y in range(S):
        for x in range(S):
            v = P['c1'] if (y % 16) > 2 else P['c2']
            if rnd.random() < .12: v = P['c0'] if rnd.random() < .5 else P['c2']
            px[x, y] = v
    tones = [0, 6, -4, 3]
    for py in (0, 16):
        for pxx in (0, 16):
            k = tones[(py // 16) * 2 + pxx // 16]
            for y in range(py, py + 16):
                for x in range(pxx, pxx + 16):
                    px[x, y] = nudge(px[x, y], k)
            for i in range(16):
                px[pxx + i, py] = P['c0']; px[pxx, py + i] = P['c0']
                px[pxx + i, py + 1] = nudge(P['c2'], 8); px[pxx + 1, py + i] = nudge(P['c2'], 4)
                px[pxx + i, py + 15] = nudge(P['c1'], -8); px[pxx + 15, py + i] = nudge(P['c1'], -6)
    for x0 in (6, 22):                                             # noda karat menetes
        for y in range(2, 2 + rnd.randint(5, 11)):
            if BAYER[y % 4][x0 % 4] < 11: px[x0, y] = hx('3a2a3a')
    if damaged:
        cx, cy = 14, 17
        for y in range(-9, 10):
            for x in range(-11, 12):
                if (x / 10.5) ** 2 + (y / 8.5) ** 2 < 1 + .3 * math.sin(x * 1.7 + y):
                    px[cx + x, cy + y] = P['d0']
        for y in range(-9, 10):                                    # tepi lubang terkena cahaya
            for x in range(-11, 12):
                X, Y = cx + x, cy + y
                if 0 <= X < S and 0 <= Y < S and px[X, Y] == P['d0'] and px[min(S - 1, X + 1), Y] != P['d0']:
                    px[X, Y] = P['c3']
        for i in range(8):                                         # besi beton mencuat
            px[cx - 6 + i, cy - 2 - i // 3] = P['r2']; px[cx + 2 + i // 2, cy + 3 + i // 2] = P['r1']
        x, y = 26, 2
        for i in range(14):
            px[x % S, y] = P["c0"]; x += rnd.choice([0, -1, 1]); y += 1
    return im

def floor(seed=9):
    im = wall(21); px = im.load()
    for x in range(S):
        px[x, 0] = P['rim'] if x % 5 else P['c5']
        px[x, 1] = P['c4']; px[x, 2] = P['c3']; px[x, 3] = P['c3']; px[x, 4] = P['c2']; px[x, 5] = P['c0']
        if x % 11 == 4: px[x, 2] = P['c2']
    return im

def rubble(seed=31):
    rnd = random.Random(seed); im = new(S, S); px = im.load()
    for x in range(S):
        top = int(9 + 22 * (x / S) ** 1.4 + 1.2 * math.sin(x * .8))
        for y in range(top, S): px[x, y] = P['d1'] if rnd.random() < .8 else P['d2']
    for _ in range(12):
        cx = rnd.randint(2, 28); top = int(9 + 22 * (cx / S) ** 1.4)
        r = rnd.randint(2, 4)
        if top + r < S - 1: blob(px, cx, rnd.randint(top + r, S - 2), r, P['c2'], P['c4'], P['c1'])
    for i in range(10): px[4 + i, 14 - i // 2] = P['r2']        # besi beton
    im2 = new(S, S); im2.alpha_composite(im); outline(im2)
    for x in range(S): im2.load()[x, S - 1] = im.load()[x, S - 1] if im.load()[x, S - 1][3] else T
    return im2

def edge_fill(side):
    # tile isi bagian tepi (dibutuhkan Rule Tile untuk dinding samping tanah) – usulan tambahan
    f = fill_tex(101); px = f.load()
    bound = [3 + (1 if (y // 4) % 2 else 0) + (1 if y % 7 == 3 else 0) for y in range(S)]
    for y in range(S):
        b = bound[y]
        for x in range(b):
            px[x if side == 'L' else S - 1 - x, y] = T
        px[b if side == 'L' else S - 1 - b, y] = P['out']
        X = b + 1 if side == 'L' else S - 2 - b
        px[X, y] = P['d0'] if side == 'L' else P['rim2']
    return f

top = ground_top()
tiles = [
    edge(top, 'L', P['d0']), top, edge(top, 'R', P['rim2']), fill_tex(101),
    fill_tex(101, cracked=True), platform('L'), platform('M'), platform('R'),
    wall(21), wall(21, damaged=True), floor(), rubble(),
    edge_fill('L'), edge_fill('R'),
]
names = ['ground_top_left', 'ground_top', 'ground_top_right', 'ground_fill',
         'ground_fill_cracked', 'platform_left', 'platform_mid', 'platform_right',
         'wall', 'wall_damaged', 'floor', 'rubble_edge', 'ground_side_left_usulan', 'ground_side_right_usulan']

sheet = new(S * 4, S * 4)
for i, t in enumerate(tiles):
    sheet.alpha_composite(t, ((i % 4) * S, (i // 4) * S))
    t.save(f'tiles/tile_rc_{names[i]}.png')
sheet.save('tileset_ruined_city.png')
