// Huruf pixel Last Resistance (23 Desember 2026): tebal, tipis, dan judul, digambar per piksel.
// Pakai: node AgentScripts/huruf/huruf.js            -> menulis huruf.json (dibaca AgentScripts/BuatHuruf.cs)
//        node AgentScripts/huruf/huruf.js contoh.png -> juga menggambar contoh tulisan
// Semua huruf kecil memakai gambar huruf besar, jadi seluruh tulisan di game seragam (gaya HUD kit tim).
const fs = require('fs'), path = require('path'), zlib = require('zlib');

const pecah = s => { // "A|baris/baris/..." per baris teks
  const o = {}; for (const l of s.trim().split('\n')) { const k = l.indexOf(' '); o[l.slice(0, k)] = l.slice(k + 1).trim().split('/'); } return o; };

// ===== TEBAL: tinggi 7, batang tegak 2 piksel, celah dalam 2 piksel =====
const tebal = pecah(`
A .####./##..##/##..##/######/##..##/##..##/##..##
B #####./##..##/##..##/#####./##..##/##..##/#####.
C .####./##..##/##..../##..../##..../##..##/.####.
D #####./##..##/##..##/##..##/##..##/##..##/#####.
E #####/##.../##.../####./##.../##.../#####
F #####/##.../##.../####./##.../##.../##...
G .####./##..##/##..../##.###/##..##/##..##/.####.
H ##..##/##..##/##..##/######/##..##/##..##/##..##
I ##/##/##/##/##/##/##
J ....##/....##/....##/....##/....##/##..##/.####.
← ...#../..##../.#####/######/.#####/..##../...#..
→ ..#.../..##../#####./######/#####./..##../..#...
↑ ..##../.####./######/..##../..##../..##../..##..
↓ ..##../..##../..##../..##../######/.####./..##..
K ##..##/##.##./####../###.../####../##.##./##..##
L ##.../##.../##.../##.../##.../##.../#####
M ##...##/###.###/#######/##.#.##/##...##/##...##/##...##
N ##..##/###.##/###.##/######/##.###/##.###/##..##
O .####./##..##/##..##/##..##/##..##/##..##/.####.
P #####./##..##/##..##/#####./##..../##..../##....
Q .####./##..##/##..##/##..##/##..##/##.##./.##.##
R #####./##..##/##..##/#####./##.##./##..##/##..##
S .####./##..##/##..../.####./....##/##..##/.####.
T ######/..##../..##../..##../..##../..##../..##..
U ##..##/##..##/##..##/##..##/##..##/##..##/.####.
V ##..##/##..##/##..##/##..##/##..##/.####./..##..
W ##...##/##...##/##...##/##.#.##/#######/###.###/##...##
X ##..##/##..##/.####./..##../.####./##..##/##..##
Y ##..##/##..##/##..##/.####./..##../..##../..##..
Z ######/....##/...##./..##../.##.../##..../######
0 .####./##..##/##..##/##..##/##..##/##..##/.####.
1 ..##../.###../..##../..##../..##../..##../.####.
2 .####./##..##/....##/...##./..##../.##.../######
3 .####./##..##/....##/..###./....##/##..##/.####.
4 ...##./..###./.####./##.##./######/...##./...##.
5 ######/##..../#####./....##/....##/##..##/.####.
6 .####./##..../##..../#####./##..##/##..##/.####.
7 ######/....##/...##./...##./..##../..##../..##..
8 .####./##..##/##..##/.####./##..##/##..##/.####.
9 .####./##..##/##..##/.#####/....##/....##/.####.
. ../../../../../##/##
, ../../../../../##/##/.#
: ../##/##/../##/##/..
; ../##/##/../##/##/.#
! ##/##/##/##/##/../##
? .####./##..##/....##/...##./..##../....../..##..
- ..../..../..../####/..../..../....
+ ....../..##../..##../######/..##../..##../......
= ...../...../#####/...../#####/...../.....
/ ....##/...##./...##./..##../.##.../.##.../##....
\\ ##..../.##.../.##.../..##../...##./...##./....##
( .##/##./##./##./##./##./.##
) ##./.##/.##/.##/.##/.##/##.
[ ####/##../##../##../##../##../####
] ####/..##/..##/..##/..##/..##/####
' ##/##/../../../../..
" ##.##/##.##/...../...../...../...../.....
% ##..##/##..##/...##./..##../.##.../##..##/##..##
& .###../##.##./.###../.##.../##.##./##.##./.##.##
* ....../##..##/.####./######/.####./##..##/......
< ...##/..##./.##../##.../.##../..##./...##
> ##.../.##../..##./...##/..##./.##../##...
# .##.##./.##.##./#######/.##.##./#######/.##.##./.##.##.
@ .#####./##...##/##.#.##/##.####/##...../##...##/.#####.
_ ....../....../....../....../....../....../....../######
| ##/##/##/##/##/##/##`);

// ===== TIPIS: tinggi 7, garis 1 piksel, untuk keterangan =====
const tipis = pecah(`
A .###./#...#/#...#/#####/#...#/#...#/#...#
B ####./#...#/#...#/####./#...#/#...#/####.
C .###./#...#/#..../#..../#..../#...#/.###.
D ####./#...#/#...#/#...#/#...#/#...#/####.
E ####/#.../#.../###./#.../#.../####
F ####/#.../#.../###./#.../#.../#...
G .###./#...#/#..../#.###/#...#/#...#/.###.
H #...#/#...#/#...#/#####/#...#/#...#/#...#
I .#./.#./.#./.#./.#./.#./.#.
J ...#/...#/...#/...#/...#/#..#/.##.
K #...#/#..#./#.#../##.../#.#../#..#./#...#
L #.../#.../#.../#.../#.../#.../####
M #...#/##.##/#.#.#/#.#.#/#...#/#...#/#...#
N #...#/##..#/##..#/#.#.#/#..##/#..##/#...#
O .###./#...#/#...#/#...#/#...#/#...#/.###.
P ####./#...#/#...#/####./#..../#..../#....
Q .###./#...#/#...#/#...#/#.#.#/#..#./.##.#
R ####./#...#/#...#/####./#.#../#..#./#...#
S .###./#...#/#..../.###./....#/#...#/.###.
T #####/..#../..#../..#../..#../..#../..#..
U #...#/#...#/#...#/#...#/#...#/#...#/.###.
V #...#/#...#/#...#/#...#/#...#/.#.#./..#..
W #...#/#...#/#...#/#.#.#/#.#.#/##.##/#...#
X #...#/#...#/.#.#./..#../.#.#./#...#/#...#
Y #...#/#...#/.#.#./..#../..#../..#../..#..
Z #####/....#/...#./..#../.#.../#..../#####
0 .###./#...#/#...#/#...#/#...#/#...#/.###.
1 ..#../.##../..#../..#../..#../..#../.###.
2 .###./#...#/....#/...#./..#../.#.../#####
3 .###./#...#/....#/..##./....#/#...#/.###.
4 ...#./..##./.#.#./#..#./#####/...#./...#.
5 #####/#..../####./....#/....#/#...#/.###.
6 .###./#..../#..../####./#...#/#...#/.###.
7 #####/....#/...#./...#./..#../..#../..#..
8 .###./#...#/#...#/.###./#...#/#...#/.###.
9 .###./#...#/#...#/.####/....#/....#/.###.
. ././././././#
, ../../../../../.#/.#/#.
: ./././#/./././#
; ../../.#/../../.#/.#/#.
! #/#/#/#/#/./#
? .###./#...#/....#/...#./..#../...../..#..
- .../.../.../###/.../.../...
+ ...../..#../..#../#####/..#../..#../.....
= ..../..../####/..../####/..../....
/ ....#/...#./...#./..#../.#.../.#.../#....
\\ #..../.#.../.#.../..#../...#./...#./....#
( .#/#./#./#./#./#./.#
) #./.#/.#/.#/.#/.#/#.
[ ##/#./#./#./#./#./##
] ##/.#/.#/.#/.#/.#/##
' #/#/././././.
" #.#/#.#/.../.../.../.../...
% ##..#/##..#/...#./..#../.#.../#..##/#..##
& .##../#..#./#.#../.#.../#.#.#/#..#./.##.#
* ...../#.#.#/.###./#####/.###./#.#.#/.....
< ...#/..#./.#../#.../.#../..#./...#
> #.../.#../..#./...#/..#./.#../#...
# .#.#./.#.#./#####/.#.#./#####/.#.#./.#.#.
@ .###./#...#/#.###/#.#.#/#.###/#..../.###.
_ ...../...../...../...../...../...../...../#####
| #/#/#/#/#/#/#`);
tipis[':'] = ['.', '.', '#', '.', '.', '#', '.']; tebal[':'] = ['..', '##', '##', '..', '##', '##', '..'];

// ===== JUDUL: tinggi 15, batang tegak 4, palang 3, sudut dipotong seperti huruf logo =====
const H = 15, S = 4, B = 3;
const kanvas = w => Array.from({ length: H }, () => Array(w).fill(0));
const isi = (g, x, y, w, h, v = 1) => { for (let j = y; j < y + h; j++) for (let i = x; i < x + w; i++) if (g[j] && i >= 0 && i < g[0].length) g[j][i] = v; };
const potong = (g, sudut, x, y, n) => { // hilangkan segitiga n piksel di sudut (x,y)
  for (let j = 0; j < n; j++) for (let i = 0; i < n - j; i++) { const X = sudut[1] === 'l' ? x + i : x - i, Y = sudut[0] === 't' ? y + j : y - j; if (g[Y] && X >= 0 && X < g[0].length) g[Y][X] = 0; } };
const poli = (g, p, v = 1) => { for (let y = 0; y < H; y++) for (let x = 0; x < g[0].length; x++) { let c = false; const X = x + 0.5, Y = y + 0.5; for (let i = 0, j = p.length - 1; i < p.length; j = i++) { const [xi, yi] = p[i], [xj, yj] = p[j]; if ((yi > Y) !== (yj > Y) && X < (xj - xi) * (Y - yi) / (yj - yi) + xi) c = !c; } if (c) g[y][x] = v; } };
const J = {}, W = 12;
const huruf = (k, w, f) => { const g = kanvas(w); f(g, w); J[k] = g.map(r => r.map(v => v ? '#' : '.').join('')); };
const semua = (g, w, n, s = 'tl tr bl br') => s.split(' ').forEach(c => potong(g, c, c[1] === 'l' ? 0 : w - 1, c[0] === 't' ? 0 : H - 1, n));
huruf('A', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, B, w - 2 * S, 4, 0); isi(g, S, 10, w - 2 * S, 5, 0); semua(g, w, 3, 'tl tr'); });
huruf('B', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, B, 4, 3, 0); isi(g, S, 9, 4, 3, 0); semua(g, w, 2, 'tr br'); g[7][w - 1] = 0; });
huruf('C', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, B, w - 2 * S, 9, 0); isi(g, S, 5, w - S, 5, 0); semua(g, w, 2); });
huruf('D', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, B, w - 2 * S, 9, 0); semua(g, w, 3, 'tr br'); });
huruf('E', 10, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, 3, w, 3, 0); isi(g, S, 9, w, 3, 0); isi(g, w - 1, 6, 1, 3, 0); });
huruf('F', 10, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, 3, w, 3, 0); isi(g, S, 9, w, 6, 0); isi(g, w - 1, 6, 1, 3, 0); });
huruf('G', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, B, w - 2 * S, 9, 0); isi(g, S, 5, w - S, 2, 0); isi(g, S + 2, 7, w - S - 2, 3); isi(g, w - S, 7, S, 8); semua(g, w, 2); });
huruf('H', W, (g, w) => { isi(g, 0, 0, S, H); isi(g, w - S, 0, S, H); isi(g, 0, 6, w, B); });
huruf('I', 4, (g, w) => isi(g, 0, 0, w, H));
huruf('J', 11, (g, w) => { isi(g, w - S, 0, S, H); isi(g, 0, 12, w, B); isi(g, 0, 9, S, 6); semua(g, w, 2, 'bl br'); });
huruf('K', W, (g, w) => { isi(g, 0, 0, S, H); poli(g, [[4, 6], [8, 0], [12.4, 0], [8, 7.5], [12.4, 15], [8, 15], [4, 9]]); });
huruf('L', 10, (g, w) => { isi(g, 0, 0, S, H); isi(g, 0, 12, w, B); });
huruf('M', 15, (g, w) => { isi(g, 0, 0, S, H); isi(g, w - S, 0, S, H); poli(g, [[3, 0], [7.5, 5.5], [12, 0], [12, 5.5], [7.5, 11], [3, 5.5]]); });
huruf('N', 13, (g, w) => { isi(g, 0, 0, S, H); isi(g, w - S, 0, S, H); poli(g, [[3, 0], [4.4, 0], [10, 8.5], [10, 15], [8.6, 15], [3, 6.5]]); });
huruf('O', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, B, w - 2 * S, 9, 0); semua(g, w, 2); });
huruf('P', W, (g, w) => { isi(g, 0, 0, w, 10); isi(g, 0, 0, S, H); isi(g, S, B, w - 2 * S, 4, 0); potong(g, 'tr', w - 1, 0, 2); potong(g, 'br', w - 1, 9, 2); });
huruf('Q', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, B, w - 2 * S, 9, 0); semua(g, w, 2, 'tl tr bl'); poli(g, [[6, 9], [8.5, 9], [12, 13], [12, 15], [9, 15], [6, 11.5]]); });
huruf('R', W, (g, w) => { isi(g, 0, 0, w, 10); isi(g, 0, 0, S, H); isi(g, S, B, w - 2 * S, 4, 0); potong(g, 'tr', w - 1, 0, 2); poli(g, [[4, 9], [9, 9], [12.4, 15], [8, 15], [5, 10]]); g[9][w - 1] = 0; });
huruf('S', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, 3, w - S, 3, 0); isi(g, w - S, 3, S, 1); isi(g, 0, 9, w - S, 3, 0); isi(g, 0, 11, S, 1); semua(g, w, 2); potong(g, 'bl', 0, 8, 2); potong(g, 'tr', w - 1, 6, 2); });
huruf('T', W, (g, w) => { isi(g, 0, 0, w, B); isi(g, 4, 0, S, H); isi(g, 0, 3, 2, 1); isi(g, w - 2, 3, 2, 1); });
huruf('U', W, (g, w) => { isi(g, 0, 0, S, H); isi(g, w - S, 0, S, H); isi(g, 0, 12, w, B); semua(g, w, 2, 'bl br'); });
huruf('V', W, (g, w) => { isi(g, 0, 0, S, 8); isi(g, w - S, 0, S, 8); poli(g, [[0, 8], [4, 8], [6, 11.5], [8, 8], [12, 8], [8, 15], [4, 15]]); });
huruf('W', 16, (g, w) => { isi(g, 0, 0, S, H); isi(g, w - S, 0, S, H); isi(g, 6, 5, 4, 10); isi(g, 0, 12, w, B); potong(g, 'bl', 0, 14, 2); potong(g, 'br', w - 1, 14, 2); g[14][7] = g[14][8] = 0; });
huruf('X', W, (g, w) => poli(g, [[0, 0], [4.3, 0], [6, 3.6], [7.7, 0], [12, 0], [8.4, 7.5], [12, 15], [7.7, 15], [6, 11.4], [4.3, 15], [0, 15], [3.6, 7.5]]));
huruf('Y', W, (g, w) => { poli(g, [[0, 0], [4.2, 0], [6, 4.4], [7.8, 0], [12, 0], [8, 9], [4, 9]]); isi(g, 4, 8, S, 7); });
huruf('Z', W, (g, w) => { isi(g, 0, 0, w, B); isi(g, 0, 12, w, B); poli(g, [[7, 3], [12, 3], [5, 12], [0, 12]]); });
huruf('0', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, B, w - 2 * S, 9, 0); semua(g, w, 2); });
huruf('1', 8, (g, w) => { isi(g, 2, 0, S, H); isi(g, 0, 12, 8, B); isi(g, 0, 2, 3, 3); g[0][2] = 0; });
huruf('2', W, (g, w) => { isi(g, 0, 0, w, 7); isi(g, 0, 3, w - S, 5, 0); isi(g, 0, 3, S, 1); isi(g, 0, 12, w, B); poli(g, [[8, 5], [12, 6], [12, 7.4], [5, 12], [0, 12], [0, 11]]); semua(g, w, 2, 'tl tr'); });
huruf('3', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, 0, 3, w - S, 3, 0); isi(g, 0, 3, S, 1); isi(g, 0, 9, w - S, 3, 0); isi(g, 0, 11, S, 1); isi(g, 0, 6, 3, 3, 0); semua(g, w, 2); g[7][w - 1] = 0; });
huruf('4', W, (g, w) => { isi(g, w - S - 1, 0, S, H); isi(g, 0, 8, w, B); poli(g, [[5, 0], [9, 0], [4.4, 8], [0, 8], [0, 7.6]]); });
huruf('5', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, 3, w, 2, 0); isi(g, 0, 8, w - S, 4, 0); isi(g, 0, 11, S, 1); potong(g, 'tr', w - 1, 5, 2); semua(g, w, 2, 'bl br'); });
huruf('6', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, 3, w, 3, 0); isi(g, S, 9, w - 2 * S, 3, 0); isi(g, w - S, 3, S, 1); semua(g, w, 2); potong(g, 'tr', w - 1, 6, 2); });
huruf('7', W, (g, w) => { isi(g, 0, 0, w, B); poli(g, [[7.6, 3], [12, 3], [12, 4], [7, 15], [2.6, 15]]); });
huruf('8', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, 3, w - 2 * S, 3, 0); isi(g, S, 9, w - 2 * S, 3, 0); semua(g, w, 2); g[7][0] = g[7][w - 1] = 0; });
huruf('9', W, (g, w) => { isi(g, 0, 0, w, H); isi(g, S, 3, w - 2 * S, 3, 0); isi(g, 0, 9, w - S, 3, 0); isi(g, 0, 11, S, 1); semua(g, w, 2); potong(g, 'bl', 0, 8, 2); });
huruf('.', 4, g => isi(g, 0, 11, 4, 4)); huruf(':', 4, g => { isi(g, 0, 3, 4, 4); isi(g, 0, 9, 4, 4); });
huruf('!', 4, g => { isi(g, 0, 0, 4, 9); isi(g, 0, 11, 4, 4); }); huruf('-', 7, g => isi(g, 0, 6, 7, 3));
huruf('?', W, (g, w) => { isi(g, 0, 0, w, 7); isi(g, 0, 3, w - S, 5, 0); isi(g, 0, 3, S, 1); isi(g, 4, 6, 6, 3); isi(g, 4, 11, 4, 4); semua(g, w, 2, 'tl tr'); potong(g, 'br', w - 1, 8, 3); isi(g, 4, 7, 4, 3); });
huruf('/', 10, g => poli(g, [[6, 0], [10, 0], [4, 15], [0, 15]])); huruf(',', 4, g => { isi(g, 0, 11, 4, 4); potong(g, 'bl', 0, 14, 2); });
huruf("'", 4, g => isi(g, 0, 0, 4, 5)); huruf('(', 6, g => { isi(g, 0, 0, 6, H); isi(g, S, 3, 2, 9, 0); potong(g, 'tl', 0, 0, 3); potong(g, 'bl', 0, 14, 3); }); huruf(')', 6, g => { isi(g, 0, 0, 6, H); isi(g, 0, 3, 2, 9, 0); potong(g, 'tr', 5, 0, 3); potong(g, 'br', 5, 14, 3); });

// Baris terang di atas dan gelap di bawah huruf judul (dikalikan warna tulisan): 1 = penuh.
const terang = y => y < 1 ? 1 : y < 6 ? 0.96 : y < 11 ? 0.9 : 0.8;
const jenis = {
  tebal: { tinggi: 7, turun: 2, jarak: 1, spasi: 4, baris: 12, g: tebal },
  tipis: { tinggi: 7, turun: 2, jarak: 1, spasi: 3, baris: 12, g: tipis },
  judul: { tinggi: 15, turun: 1, jarak: 2, spasi: 6, baris: 20, g: J, terang: Array.from({ length: 16 }, (_, y) => terang(y)) },
};
for (const [n, f] of Object.entries(jenis)) for (const [k, r] of Object.entries(f.g)) if (new Set(r.map(x => x.length)).size !== 1) throw new Error(`${n} ${k}: lebar baris tidak sama (${r.map(x => x.length)})`);
const lebar = (f, s) => { let w = 0; for (const c of s.toUpperCase()) { const g = f.g[c]; w += (c === ' ' ? f.spasi : (g ? g[0].length : 6)) + (c === ' ' ? 0 : f.jarak); } return w - f.jarak; };
module.exports = { jenis, lebar };

if (require.main === module) {
  fs.writeFileSync(path.join(__dirname, 'huruf.json'), JSON.stringify({ jenis: Object.entries(jenis).map(([nama, f]) => ({ nama, tinggi: f.tinggi, turun: f.turun, jarak: f.jarak, spasi: f.spasi, baris: f.baris, terang: f.terang || [], huruf: Object.entries(f.g).map(([k, r]) => ({ k, r })) })) }));
  console.log(Object.entries(jenis).map(([n, f]) => n + ' ' + Object.keys(f.g).length).join(', '));
  if (process.argv[2]) {
    const Z = 3, Wd = 460, baris = [
      ['judul', 'PILIH MAP', '#F5B041'], ['judul', 'PENGATURAN', '#F4E9D8'], ['judul', 'AREA 1 SELESAI', '#F4E9D8'], ['judul', 'GAME OVER', '#FF5A5A'], ['judul', 'CORE SYSTEM HANCUR', '#F5B041'], ['judul', 'CONTAMINATED FACTORY', '#F4E9D8'], ['judul', 'BDJQVWXYZ 0123456789 ?!:.-/', '#F4E9D8'],
      ['tebal', 'MULAI  RANKING  PENGATURAN  KELUAR  LANJUTKAN  ULANGI AREA', '#F4E9D8'], ['tebal', 'TEMBAK CADANGAN  KLIK KANAN  RUINED CITY  00:01.41  30 / 30', '#F5B041'], ['tebal', 'ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789 .,:;!?-+=/()[]%&', '#F4E9D8'],
      ['tipis', 'KEMAJUAN DI AREA INI AKAN HILANG. ARENA YANG TERBUKA TETAP TERSIMPAN.', '#F4E9D8'], ['tipis', 'KLIK TOMBOL, LALU TEKAN TOMBOL BARU. MAP 03 - LAB TERBENGKALAI', '#B8A9D9'], ['tipis', 'ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789 .,:;!?-+=/()[]%&', '#F4E9D8']];
    const Ht = baris.reduce((a, [n]) => a + jenis[n].tinggi + 9, 10), px = Buffer.alloc(Wd * Z * Ht * Z * 3); for (let i = 0; i < px.length; i += 3) { px[i] = 0x16; px[i + 1] = 0x10; px[i + 2] = 0x24; }
    let y = 8; for (const [n, s, w] of baris) { const f = jenis[n], c = [1, 3, 5].map(i => parseInt(w.slice(i, i + 2), 16)); let x = 8; for (const ch of s) { if (ch === ' ') { x += f.spasi; continue; } const g = f.g[ch]; if (!g) continue; for (let r = 0; r < g.length; r++) for (let i = 0; i < g[r].length; i++) if (g[r][i] === '#') for (let a = 0; a < Z; a++) for (let b = 0; b < Z; b++) { const X = (x + i) * Z + b, Y = (y + r) * Z + a; if (X < Wd * Z && Y < Ht * Z) { const o = (Y * Wd * Z + X) * 3, k = f.terang ? f.terang[r] : 1; px[o] = c[0] * k; px[o + 1] = c[1] * k; px[o + 2] = c[2] * k; } } x += g[0].length + f.jarak; } y += f.tinggi + 9; }
    const crcT = Array.from({ length: 256 }, (_, n) => { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xEDB88320 ^ (c >>> 1) : c >>> 1; return c >>> 0; }), crc = b => { let c = 0xFFFFFFFF; for (const v of b) c = crcT[(c ^ v) & 255] ^ (c >>> 8); return (c ^ 0xFFFFFFFF) >>> 0; };
    const ch = (t, d) => { const l = Buffer.alloc(4); l.writeUInt32BE(d.length); const b = Buffer.concat([Buffer.from(t), d]), c = Buffer.alloc(4); c.writeUInt32BE(crc(b)); return Buffer.concat([l, b, c]); };
    const ih = Buffer.alloc(13); ih.writeUInt32BE(Wd * Z, 0); ih.writeUInt32BE(Ht * Z, 4); ih[8] = 8; ih[9] = 2; const raw = Buffer.alloc((Wd * Z * 3 + 1) * Ht * Z); for (let r = 0; r < Ht * Z; r++) px.copy(raw, r * (Wd * Z * 3 + 1) + 1, r * Wd * Z * 3, (r + 1) * Wd * Z * 3);
    fs.writeFileSync(process.argv[2], Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), ch('IHDR', ih), ch('IDAT', zlib.deflateSync(raw)), ch('IEND', Buffer.alloc(0))]));
  }
}
