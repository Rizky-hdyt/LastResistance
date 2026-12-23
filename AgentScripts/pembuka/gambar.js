// Gambar layar pembuka (GDD 6.14, revisi 23 Desember 2026): logo, bar loading, dan latar depan.
// Jalankan dari folder proyek:  node AgentScripts/pembuka/gambar.js [tinjau]
// Hasil di Assets/_Project/Art/UI/Pembuka. "tinjau" juga membuat Screenshots/_tinjau_pembuka.png (susunan kasar, x2).
// Logo dan bar digambar oleh kode ini; latar depan disusun dari potongan map Ruined City milik tim.
const P = require('./png.js'), fs = require('fs');
const OUT = 'Assets/_Project/Art/UI/Pembuka/', KOTA = 'Assets/_Project/Art/Environment/Maps/Kota/';
fs.mkdirSync(OUT, { recursive: true });
let seed = 7; const rnd = () => { seed = seed * 1664525 + 1013904223 >>> 0; return seed / 4294967296; };
const hex = h => [0, 2, 4].map(i => parseInt(h.substr(i, 2), 16));
const mix = (a, b, t) => a.map((v, i) => v + (b[i] - v) * t);
const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
const put = (im, x, y, c, a = 255) => { if (x < 0 || y < 0 || x >= im.w || y >= im.h) return; const k = (y * im.w + x) * 4; im.d[k] = c[0]; im.d[k + 1] = c[1]; im.d[k + 2] = c[2]; im.d[k + 3] = a; };
const over = (im, x, y, c, al) => { if (x < 0 || y < 0 || x >= im.w || y >= im.h || al <= 0) return; const k = (y * im.w + x) * 4, b = im.d[k + 3] / 255, o = al + b * (1 - al); for (let i = 0; i < 3; i++) im.d[k + i] = (c[i] * al + im.d[k + i] * b * (1 - al)) / o; im.d[k + 3] = o * 255; };

// ---------- Huruf: bentuk tebal dengan sudut terpotong ----------
const inside = (p, x, y) => { let r = false; for (let i = 0, j = p.length - 1; i < p.length; j = i++) if ((p[i][1] > y) !== (p[j][1] > y) && x < (p[j][0] - p[i][0]) * (y - p[i][1]) / (p[j][1] - p[i][1]) + p[i][0]) r = !r; return r; };
const box = (x0, y0, x1, y1, [a = 0, b = 0, c = 0, d = 0] = []) => [[x0 + a, y0], [x1 - b, y0], [x1, y0 + b], [x1, y1 - c], [x1 - c, y1], [x0 + d, y1], [x0, y1 - d], [x0, y0 + a]];
function glyph(ch, W, H, T, B) {
  const C = Math.round(T * 0.62), c = Math.round(T * 0.3), m1 = (H - B) / 2, m2 = (H + B) / 2;
  switch (ch) {
    case 'L': return { w: W * .88, p: [box(0, 0, T, H, [c, 0, 0, c]), [[0, H - B], [W * .88 - c, H - B], [W * .88, H - B + c], [W * .88, H], [c, H], [0, H - c]]], n: [] };
    case 'A': return { w: W * 1.06, p: [box(0, 0, W * 1.06, H, [C * 1.7, C * 1.7, 0, 0])], n: [box(T, B, W * 1.06 - T, m2 - 1, [c, c, 0, 0]), box(T, m2 - 1 + B * .85, W * 1.06 - T, H + 1)] };
    case 'S': return { w: W, p: [box(0, 0, W, H, [C, c, C, c])], n: [box(T, B, W + 1, m1, [0, 0, 0, c]), box(-1, m2, W - T, H - B, [0, c, 0, 0]), [[-1, m2 - C * .8], [-1, m2 + 1], [C * .8, m2 + 1]], [[W + 1, m1 + C * .8], [W + 1, m1 - 1], [W - C * .8, m1 - 1]]] };
    case 'T': return { w: W, p: [[[c, 0], [W - c, 0], [W, c], [W, B + c], [W - c, B], [c, B], [0, B + c], [0, c]], box((W - T) / 2, 0, (W + T) / 2, H, [0, 0, c, c])], n: [] };
    case 'R': return { w: W, p: [box(0, 0, W, m2 + 1, [c, C, C, 0]), box(0, 0, T, H, [c, 0, 0, 0]), [[W * .36, m2 - 1], [W * .36 + T * 1.15, m2 - 1], [W, H], [W - T * 1.15, H]]], n: [box(T, B, W - T, m1 + 1, [0, c, c, 0])] };
    case 'E': return { w: W * .9, p: [box(0, 0, T, H, [c, 0, 0, c]), [[0, 0], [W * .9, 0], [W * .9 - c, B], [0, B]].map(q => [Math.max(q[0], q[1] === 0 && q[0] === 0 ? c : 0), q[1]]), [[0, m1], [W * .78, m1], [W * .78 - c, m2], [0, m2]], [[c, H], [0, H - c], [0, H - B], [W * .9 - c, H - B], [W * .9, H]]], n: [] };
    case 'I': return { w: T, p: [box(0, 0, T, H, [c, 0, c, 0])], n: [] };
    case 'N': return { w: W * 1.04, p: [box(0, 0, T, H, [c, 0, 0, 0]), box(W * 1.04 - T, 0, W * 1.04, H, [0, 0, c, 0]), [[c, 0], [T * 1.1, 0], [W * 1.04 - c, H], [W * 1.04 - T * 1.1, H]]], n: [] };
    case 'C': return { w: W, p: [box(0, 0, W, H, [C, C, C, C])], n: [box(T, B, W - T, H - B, [c, c, c, c]), box(W - T - 1, B * 1.45, W + 1, H - B * 1.45)] };
  }
}
function kata(text, W, H, T, B, gap, pad, wings) {
  const g = [...text].map(ch => glyph(ch, W, H, T, B)); let x = 0; g.forEach(q => { q.x = Math.round(x); x += Math.round(q.w) + gap; });
  const w = x - gap, m = { w, h: H, on: new Uint8Array(w * H) };
  g.forEach(q => { for (let yy = 0; yy < H; yy++) for (let xx = 0; xx < Math.ceil(q.w); xx++) if (q.p.some(p => inside(p, xx + .5, yy + .5)) && !q.n.some(p => inside(p, xx + .5, yy + .5)) && q.x + xx < w) m.on[yy * w + q.x + xx] = 1; });
  return m;
}
function logo(file, m, grad, side, opt) {
  const pad = 6, ex = opt.extrude, W = m.w + pad * 2, H = m.h + pad * 2 + ex, im = P.make(W, H), face = P.make(W, H);
  const on = (x, y) => x >= 0 && y >= 0 && x < m.w && y < m.h && m.on[y * m.w + x];
  // tepi gompal: titik di pinggir huruf dihapus berbentuk wajik kecil
  const edge = []; for (let y = 0; y < m.h; y++) for (let x = 0; x < m.w; x++) if (on(x, y) && (!on(x - 1, y) || !on(x + 1, y) || !on(x, y - 1) || !on(x, y + 1))) edge.push([x, y]);
  for (let i = 0; i < opt.chips; i++) { const [cx, cy] = edge[Math.floor(rnd() * edge.length)], r = 1 + Math.floor(rnd() * opt.chipSize); for (let y = -r; y <= r; y++) for (let x = -r; x <= r; x++) if (Math.abs(x) + Math.abs(y) <= r - (rnd() < .3 ? 1 : 0) && on(cx + x, cy + y)) m.on[(cy + y) * m.w + cx + x] = 0; }
  const all = new Uint8Array(W * H);
  for (let y = 0; y < m.h; y++) for (let x = 0; x < m.w; x++) if (on(x, y)) for (let e = 0; e <= ex; e++) all[(y + pad + e) * W + x + pad] = Math.max(all[(y + pad + e) * W + x + pad], e ? 1 : 2);
  // garis luar gelap 3 px, sudut dibulatkan
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (!all[y * W + x]) { let d = 99; for (let j = -3; j <= 3; j++) for (let i = -3; i <= 3; i++) if (x + i >= 0 && y + j >= 0 && x + i < W && y + j < H && all[(y + j) * W + x + i]) d = Math.min(d, i * i + j * j); if (d <= 10) put(im, x, y, hex('0D0916')); }
  // sisi tebal di bawah huruf
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (all[y * W + x] === 1) { let e = 0; while (e < ex && all[(y - e) * W + x] === 1) e++; put(im, x, y, hex(side[Math.min(side.length - 1, Math.floor((e - 1) * side.length / ex))])); }
  // muka huruf: gradasi berpita dengan dither, tepi atas terang, tepi bawah gelap
  for (let y = 0; y < m.h; y++) for (let x = 0; x < m.w; x++) if (on(x, y)) {
    const t = y / (m.h - 1) * (grad.length - 1), k = Math.min(grad.length - 2, Math.floor(t)), f = t - k;
    let c = hex(grad[f * 1.6 - .3 > (BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16 ? k + 1 : k]);
    if (!on(x, y - 1)) c = hex(opt.hi); else if (!on(x, y - 2)) c = mix(c, hex(opt.hi), .45); else if (!on(x - 1, y)) c = mix(c, hex(opt.hi), .35);
    else if (!on(x, y + 1)) c = mix(c, hex(opt.lo), .6); else if (!on(x + 1, y)) c = mix(c, hex(opt.lo), .4);
    put(im, x + pad, y + pad, c); put(face, x + pad, y + pad, [255, 255, 255]);
  }
  // retakan: jalur acak dari tepi, gelap dengan satu sisi terang
  for (let i = 0; i < opt.cracks; i++) { let [x, y] = edge[Math.floor(rnd() * edge.length)]; const dx = x < m.w / 2 ? 1 : -1, dy = y < m.h / 2 ? 1 : -1; for (let s = 0; s < opt.crackLen; s++) { if (on(x, y)) { put(im, x + pad, y + pad, hex(opt.crack)); if (on(x + 1, y + 1)) over(im, x + pad + 1, y + pad + 1, hex(opt.hi), .35); } if (rnd() < .62) y += dy; if (rnd() < .55) x += rnd() < .75 ? dx : -dx; } }
  for (const [hx, hy, r] of opt.holes || []) { // lubang peluru
    for (let y = -r - 2; y <= r + 2; y++) for (let x = -r - 2; x <= r + 2; x++) { const d = Math.hypot(x, y); if (!on(hx + x, hy + y)) continue; if (d <= r - .2) put(im, hx + x + pad, hy + y + pad, hex(y < 0 ? '0D0916' : '241026')); else if (d <= r + 1) put(im, hx + x + pad, hy + y + pad, y > 0 ? hex(opt.hi) : hex(opt.crack)); }
    for (const [ax, ay] of [[1, .4], [-1, .7], [.3, -1], [-.8, -.6]]) for (let s = r + 1; s < r + 4 + rnd() * 4; s++) { const x = Math.round(hx + ax * s), y = Math.round(hy + ay * s); if (on(x, y)) put(im, x + pad, y + pad, hex(opt.crack)); } }
  P.write(OUT + file + '.png', im); P.write(OUT + file + '_Muka.png', face); return im;
}
const last = kata('LAST', 50, 58, 17, 14, 5);
{ // sayap di kiri dan kanan LAST: tiga garis miring yang memendek, menyambung lebar RESISTANCE
  const s = 60, w = last.w + s * 2, on = new Uint8Array(w * last.h);
  for (let y = 0; y < last.h; y++) for (let x = 0; x < last.w; x++) on[y * w + x + s] = last.on[y * last.w + x];
  [[30, 50, 8], [42, 36, 5], [50, 22, 4]].forEach(([y0, len, t]) => { for (let j = 0; j < t; j++) for (let i = 0; i < len - j; i++) { const a = s - 9 - i; on[(y0 + j) * w + a] = 1; on[(y0 + j) * w + w - 1 - a] = 1; } });
  last.w = w; last.on = on;
}
const imLast = logo('Logo_Last', last, ['FFE9A0', 'FBC04F', 'F09030', 'D8532B', 'A8322C'], ['7A2430', '55182E', '3A1230'], { extrude: 6, chips: 34, chipSize: 2, cracks: 9, crackLen: 22, hi: 'FFF8D8', lo: '6E1E2A', crack: '5A1A28', holes: [[69, 20, 3], [230, 36, 3], [235, 8, 2]] });
const imRes = logo('Logo_Resistance', kata('RESISTANCE', 32, 34, 11, 9, 4), ['FFFFFF', 'F4E9D8', 'D9C4BE', 'A58BA8'], ['5B4378', '3A2A56'], { extrude: 4, chips: 30, chipSize: 1, cracks: 9, crackLen: 12, hi: 'FFFFFF', lo: '6B5488', crack: '5B4378', holes: [[148, 12, 2]] });

// ---------- Bar loading: batang bulat, gradasi mulus, ujung menyala ----------
const BW = 440, BH = 14, IW = BW - 8, IH = 6;
const pil = (w, h) => (x, y) => { const r = h / 2, cx = Math.max(r, Math.min(w - r, x + .5)); return Math.hypot(x + .5 - cx, y + .5 - r) <= r; };
const bingkai = P.make(BW, BH), a = pil(BW, BH), b = pil(BW - 2, BH - 2), c = pil(BW - 4, BH - 4), f = pil(IW, IH);
for (let y = 0; y < BH; y++) for (let x = 0; x < BW; x++) { if (!a(x, y)) continue; put(bingkai, x, y, hex('0D0916')); if (y >= 1 && x >= 1 && y < BH - 1 && x < BW - 1 && b(x - 1, y - 1)) put(bingkai, x, y, hex(y < BH / 2 ? '6A548F' : '43335F')); if (y >= 2 && x >= 2 && y < BH - 2 && x < BW - 2 && c(x - 2, y - 2)) put(bingkai, x, y, hex(y < 4 ? '0A0712' : y > BH - 5 ? '241A38' : '171026')); }
P.write(OUT + 'Bar_Bingkai.png', bingkai);
const isi = P.make(IW, IH), G = ['8E2434', 'D3412C', 'EE7A2C', 'F9B53F', 'FFE27A'];
for (let y = 0; y < IH; y++) for (let x = 0; x < IW; x++) if (f(x, y)) { const t = x / (IW - 1) * (G.length - 1), k = Math.min(G.length - 2, Math.floor(t)); let q = mix(hex(G[k]), hex(G[k + 1]), t - k); q = y === 0 ? mix(q, [255, 255, 255], .3) : y === 1 ? mix(q, [255, 255, 255], .5) : y === IH - 1 ? mix(q, hex('3A1230'), .5) : y === IH - 2 ? mix(q, hex('3A1230'), .22) : q; put(isi, x, y, q); }
P.write(OUT + 'Bar_Isi.png', isi);
const glow = (file, w, h, stops, pow) => { const im = P.make(w, h); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const d = Math.hypot((x + .5 - w / 2) / (w / 2), (y + .5 - h / 2) / (h / 2)); if (d < 1) { const t = 1 - d; put(im, x, y, mix(hex(stops[1]), hex(stops[0]), t), Math.pow(t, pow) * 255); } } P.write(OUT + file + '.png', im); return im; };
const ujung = glow('Bar_Ujung', 40, 28, ['FFF2C0', 'F08030'], 1.7);
for (let y = 11; y < 17; y++) for (let x = 17; x < 23; x++) if (Math.hypot(x - 19.5, y - 13.5) <= 3) put(ujung, x, y, hex('FFFBE8')); P.write(OUT + 'Bar_Ujung.png', ujung);
const kilau = P.make(36, 6); for (let y = 0; y < 6; y++) for (let x = 0; x < 36; x++) { const d = Math.abs(x - 18 + (y - 3)) / 16; if (d < 1) put(kilau, x, y, [255, 255, 255], (1 - d) * (1 - d) * 190); } P.write(OUT + 'Bar_Kilau.png', kilau);
const kl = P.make(64, 80); for (let y = 0; y < 80; y++) for (let x = 0; x < 64; x++) { const q = x + (y - 40) * .35; if (q > 22 && q < 36 || q > 40 && q < 44) put(kl, x, y, [255, 255, 255], 200); } P.write(OUT + 'Logo_Kilau.png', kl);
const sinar = glow('Logo_Sinar', 480, 200, ['F08030', '8E2434'], 2);

// ---------- Latar depan: jalan, kontainer, bus, tong, dari map Ruined City ----------
const map = P.read(KOTA + '3_level_main_3840x540.png'), GY = 110, dep = P.make(640, 170); // sprite 640x170, permukaan jalan di baris 110 (y layar 300)
const px = (x, y) => { const k = (y * map.w + x) * 4; return [map.d[k], map.d[k + 1], map.d[k + 2], map.d[k + 3]]; };
const dusk = (q, k = .74) => { const l = (q[0] * .4 + q[1] * .4 + q[2] * .2) / 255, s = k + .26 * Math.max(0, l - .45) / .55; return [q[0] * s, q[1] * s * .86, q[2] * s * 1.02 + 6]; };
const cut = (sx, sy, w, h, dx, skip) => { for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const q = px(sx + x, sy + y); if (q[3] < 128 || skip && skip(x, y)) continue; put(dep, dx + x, GY - (480 - sy) + y, dusk(q)); } };
cut(1168, 371, 241, 109, -88, (x, y) => y < 52 && x < 132); // kontainer, tanpa derek
cut(1917, 408, 172, 72, 512); // bus kota
cut(2235, 428, 58, 52, 168); // papan BAHAYA
cut(2703, 449, 22, 31, 478); // tong api
cut(2742, 460, 30, 20, 258); // ban
for (let x = 0; x < 640; x++) for (let y = 0; y < 60; y++) { const sx = y < 12 ? 1000 + x : 762 + (Math.floor(x / 68) & 1 ? 67 - x % 68 : x % 68); const q = px(y < 12 ? (sx < 1088 || true ? sx + 170 : sx) : sx, 480 + y); if (q[3] < 128) continue; put(dep, x, GY + y, mix(dusk(q), hex('0D0916'), Math.min(.82, Math.max(0, (y - 6) / 30)))); }
P.write(OUT + 'Latar_Depan.png', dep);

// ---------- Susunan kasar untuk ditinjau ----------
if (process.argv[2] === 'tinjau') {
  const v = P.make(640, 360), draw = (im, dx, dy, o = {}) => { const sw = o.sw || im.w, sh = o.sh || im.h; for (let y = 0; y < sh; y++) for (let x = 0; x < sw; x++) { const xx = o.flip ? sw - 1 - x : x, k = (((o.sy || 0) + y) * im.w + (o.sx || 0) + xx) * 4; if ((o.sy || 0) + y < 0 || (o.sy || 0) + y >= im.h) continue; over(v, dx + x, dy + y, [im.d[k], im.d[k + 1], im.d[k + 2]], im.d[k + 3] / 255 * (o.a || 1)); } };
  const wrap = (im, sx, dy, a) => { for (let y = 0; y < im.h; y++) for (let x = 0; x < 640; x++) { const k = (y * im.w + (x + sx) % im.w) * 4; over(v, x, dy + y, [im.d[k], im.d[k + 1], im.d[k + 2]], im.d[k + 3] / 255); } };
  const SKY = [320, 110], JAUH = [330, -85], TENGAH = [1230, -150];
  draw(P.read(KOTA + '0_langit_960x540_diam.png'), -SKY[0], -SKY[1]);
  wrap(P.read(KOTA + '1_kota_jauh_1920x540_tileable.png'), JAUH[0], JAUH[1]);
  wrap(P.read(KOTA + '2_kota_tengah_1920x540_tileable.png'), TENGAH[0], TENGAH[1]);
  const fog = P.read('Assets/_Project/Art/UI/Prototype/Menu_Fog.png'); draw(fog, -90, 190, { a: .4 });
  draw(sinar, 80, 0, { a: .45 }); draw(dep, 0, 190);
  const R = 'Assets/_Project/Art/Characters/Rex/Ronde2/', Z = 'Assets/_Project/Art/Enemies/Zombies/Ronde2/';
  const zj = P.read(Z + 'zombie_jalan_96x96_8frame.png'), zm = P.read(Z + 'zombie_kena_mati_96x96_8frame.png'), rt = P.read(R + 'rex_tembak_96x96_4frame.png');
  [[210, zm, 1], [150, zj, 1], [92, zj, 3], [40, zj, 5]].forEach(([x, s, n]) => draw(s, x, 204, { sx: n * 96, sw: 96 }));
  draw(rt, 372, 204, { sx: 96, sw: 96, flip: true });
  const tong = P.read(KOTA + 'ObjekHidup/Level/api_tong_00.png'), ct = P.read(KOTA + 'ObjekHidup/Level/cahaya_api_tong_00.png'); draw(ct, 489 - (ct.w >> 1), 262 - (ct.h >> 1)); draw(tong, 477, 270 - tong.h + 6);
  draw(imLast, 320 - (imLast.w >> 1), 22); draw(imRes, 320 - (imRes.w >> 1), 90);
  draw(bingkai, 100, 322); const F = 300; draw(isi, 104, 326, { sw: F }); draw(ujung, 104 + F - 20, 315);
  const z = P.make(1280, 720); for (let y = 0; y < 720; y++) for (let x = 0; x < 1280; x++) v.d.copy(z.d, (y * 1280 + x) * 4, ((y >> 1) * 640 + (x >> 1)) * 4, ((y >> 1) * 640 + (x >> 1)) * 4 + 4);
  P.write('Screenshots/_tinjau_pembuka.png', z);
}
console.log('logo', imLast.w, imLast.h, imRes.w, imRes.h);
