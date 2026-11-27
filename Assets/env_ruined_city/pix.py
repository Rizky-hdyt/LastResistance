"""Helper pixel art bersama: palet Ruined City senja + fungsi gambar."""
import random
from PIL import Image

def hx(h, a=255):
    h = h.lstrip('#'); return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)

T = (0, 0, 0, 0)
P = dict(
    out=hx('0e0c18'),
    # beton / aspal (abu keunguan, cocok dengan gedung di background)
    c0=hx('1c1b2e'), c1=hx('2a2940'), c2=hx('3a3954'), c3=hx('4e4b66'), c4=hx('6a6480'), c5=hx('8a8098'),
    # tanah & puing
    d0=hx('1e1824'), d1=hx('2a2130'), d2=hx('3a2c38'), d3=hx('4d3a40'), d4=hx('64494a'),
    # karat & aksen hangat (cahaya senja dari kanan)
    r0=hx('5a3a26'), r1=hx('7a4a2c'), r2=hx('9c5d33'), r3=hx('c8642a'), r4=hx('e08a4a'),
    rim=hx('c38374'), rim2=hx('905f64'),
    y0=hx('8a6a2a'), y1=hx('e9b44c'), y2=hx('ffd36b'),
    g0=hx('2a3324'), g1=hx('3b4a30'), g2=hx('55663f'), g3=hx('76884f'),   # hijau militer
    w0=hx('fff0c0'), w1=hx('ffd36b'),
)
BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]

def new(w, h): return Image.new('RGBA', (w, h), T)

def rect(px, x0, y0, x1, y1, c):
    for y in range(y0, y1):
        for x in range(x0, x1): px[x, y] = c

def outline(im, c=None, diag=False):
    c = c or P['out']; w, h = im.size; px = im.load(); src = im.copy().load()
    nb = [(1, 0), (-1, 0), (0, 1), (0, -1)] + ([(1, 1), (-1, -1), (1, -1), (-1, 1)] if diag else [])
    for y in range(h):
        for x in range(w):
            if src[x, y][3] == 0:
                for dx, dy in nb:
                    X, Y = x + dx, y + dy
                    if 0 <= X < w and 0 <= Y < h and src[X, Y][3] > 0 and src[X, Y] != c:
                        px[x, y] = c; break
    return im

def blob(px, cx, cy, r, base, hi, lo, wrap=None, ry=None):
    """batu bulat kecil, terang di kanan atas (cahaya senja), gelap di kiri bawah"""
    ry = ry or r
    for y in range(-ry, ry + 1):
        for x in range(-r, r + 1):
            if (x / max(r, .5)) ** 2 + (y / max(ry, .5)) ** 2 <= 1.05:
                X, Y = cx + x, cy + y
                if wrap: X %= wrap[0]; Y %= wrap[1]
                c = base
                if x - y > r * .6: c = hi
                elif y - x > r * .6: c = lo
                try:
                    if X >= 0 and Y >= 0: px[X, Y] = c
                except IndexError: pass

def nudge(c, k):
    return tuple(max(0, min(255, v + k)) for v in c[:3]) + (c[3],)

def px_size(px):
    try: return px.size
    except AttributeError: return (10**6, 10**6)
