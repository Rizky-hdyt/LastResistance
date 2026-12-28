// Gambar suasana map Level 1-3 (25 Desember 2026, permintaan tim: perbagus map). Jalankan dari akar proyek: node AgentScripts/map_hidup/gambar.js
// Selalu mulai dari gambar asli di commit 8a8bcd3. Hasil: frame kipas, bendera, neon, dan cahaya alarm di Maps/<map>/ObjekHidup/Suasana,
// latar mall yang digelapkan, dan suasana.json (dipakai AgentScripts/PasangMapHidup.cs). Bendera di gambar kota dihapus oleh
// AgentScripts/tangga/gambar.js, karena berkas itu ditulis di sana.
const fs = require('fs'), path = require('path'), { execSync } = require('child_process');
const P = require('../pembuka/png.js');
const MAPS = 'Assets/_Project/Art/Environment/Maps/', ASAL = '8a8bcd3';
const cache = {};
const asli = f => { if (cache[f]) return cache[f]; const t = path.join('_TinjauMap', 'asal_' + process.pid + '.png'); fs.writeFileSync(t, execSync(`git show "${ASAL}:${MAPS}${f}"`, { maxBuffer: 1 << 28 })); const im = P.read(t); fs.unlinkSync(t); return cache[f] = im; };
const simpan = (f, im) => { fs.mkdirSync(path.dirname(MAPS + f), { recursive: true }); P.write(MAPS + f, im); };
const at = (im, x, y) => { x = Math.round(x); y = Math.round(y); if (x < 0 || y < 0 || x >= im.w || y >= im.h) return [0, 0, 0, 0]; const i = (y * im.w + x) * 4; return [im.d[i], im.d[i + 1], im.d[i + 2], im.d[i + 3]]; };
const set = (im, x, y, c) => { if (x < 0 || y < 0 || x >= im.w || y >= im.h) return; const i = (y * im.w + x) * 4; for (let q = 0; q < 4; q++) im.d[i + q] = c[q]; };
const median = a => { a.sort((p, q) => p - q); return a[a.length >> 1]; };
const daftar = [];
const nn = i => String(i).padStart(2, '0');

/** Kipas: pola baling-baling = median dari n putaran (kisi dan noda yang diam ikut hilang), lalu diputar per frame. Poros, lingkaran, dan
 *  kisi yang diam digambar lagi di atasnya. g = besar piksel gambar map (1 atau 2). (cx, cy) titik pusat, r jari-jari baling-baling. */
const kipas = (nama, layer, g, cx, cy, r, n, frame, kisi, lubang) => {
  const im = asli(layer), R = Math.ceil(r / g) * g, w = 2 * R + (g === 1 ? 1 : 2), x0 = Math.round(cx) - R, y0 = Math.round(cy) - R, langkah = 2 * Math.PI / n / frame, files = [];
  const pola = (dx, dy, putar) => { const ro = Math.hypot(dx, dy), a = Math.atan2(dy, dx) - putar, c = [[], [], []]; for (let k = 0; k < n; k++) { const b = a + 2 * Math.PI * k / n, p = at(im, cx + ro * Math.cos(b) - 0.5 * (g - 1), cy + ro * Math.sin(b) - 0.5 * (g - 1)); for (let q = 0; q < 3; q++) c[q].push(p[q]); } return c.map(median); };
  for (let f = 0; f < frame; f++) {
    const o = P.make(w, w);
    for (let y = 0; y < w; y += g) for (let x = 0; x < w; x += g) {
      const X = x0 + x + (g - 1) / 2, Y = y0 + y + (g - 1) / 2, dx = X - cx, dy = Y - cy, ro = Math.hypot(dx, dy); if (ro > r) continue;
      if (lubang && lubang(at(im, x0 + x + lubang.dx, y0 + y))) continue;
      let c = pola(dx, dy, f * langkah); if (kisi) c = kisi(c, x0 + x, y0 + y, dx, dy, ro);
      for (let v = 0; v < g; v++) for (let u = 0; u < g; u++) set(o, x + u, y + v, [...c, 255]);
    }
    const file = `${nama}_${nn(f)}.png`; simpan(file, o); files.push(file);
  }
  return { files, x: x0, y: y0 };
};
const pasang = (layer, nama, x, y, isi) => daftar.push({ layer: path.basename(layer, '.png'), folder: layer.split('/').slice(0, -1).join('/'), nama, x, y, ...isi });

// ---- Kipas
{
  const L = 'Pabrik/Arena/arena_0_dinding.png', gelap = [9, 9, 14], KX = 186, KY = 184; // kisi: silang dan lingkaran berpusat di (KX, KY)
  const k = kipas('Pabrik/ObjekHidup/Suasana/kipas_arena', L, 1, 186.5, 185, 54.5, 5, 6, (c, x, y, dx, dy, ro) => (ro > 11 && (x === KX || y === KY || Math.abs(Math.hypot(x - KX, y - KY) - 37) < 0.55)) ? gelap : c);
  pasang(L, 'Kipas_kiri', k.x, k.y, { jenis: 'urutan', frame: k.files, fps: 12 }); pasang(L, 'Kipas_kanan', k.x + 588, k.y, { jenis: 'urutan', frame: k.files, fps: 12 });
}
{
  const L = 'Pabrik/Rahasia/rr_1_mesin.png', k = kipas('Pabrik/ObjekHidup/Suasana/kipas_ruang_pompa', L, 1, 646, 122, 26, 5, 6);
  pasang(L, 'Kipas', k.x, k.y, { jenis: 'urutan', frame: k.files, fps: 12 });
}
const bilah = (c, x) => (Math.floor(x / 2) % 3 === 0 ? c.map(v => Math.round(v * 0.86)) : c); // kisi tegak kipas lab
{
  const L = 'Lab/layer1_peralatan_lab.png', k = kipas('Lab/ObjekHidup/Suasana/kipas_lab', L, 2, 810, 294, 31, 4, 6, bilah);
  pasang(L, 'Kipas', k.x, k.y, { jenis: 'urutan', frame: k.files, fps: 12 });
}
{
  const L = 'Lab/Boss/layer0_dinding.png', k = kipas('Lab/ObjekHidup/Suasana/kipas_ruang_boss', L, 2, 74, 122, 27, 4, 6, bilah);
  const sulur = c => c[1] > c[0] + 14 && c[1] > c[2] + 10; sulur.dx = 812; // sulur menjuntai di depan kipas kanan
  const n = kipas('Lab/ObjekHidup/Suasana/kipas_ruang_boss_kanan', L, 2, 74, 122, 27, 4, 6, bilah, sulur);
  pasang(L, 'Kipas_kiri', k.x, k.y, { jenis: 'urutan', frame: k.files, fps: 12 }); pasang(L, 'Kipas_kanan', n.x + 812, n.y, { jenis: 'urutan', frame: n.files, fps: 12 });
}
{
  const L = 'Lab/Rahasia/layer0_dinding.png', k = kipas('Lab/ObjekHidup/Suasana/kipas_ruang_rahasia', L, 2, 240, 128, 18, 4, 6);
  pasang(L, 'Kipas', k.x, k.y, { jenis: 'urutan', frame: k.files, fps: 10 });
}

// ---- Bendera di menara jaga: kain bergelombang, makin jauh dari tiang makin lebar geraknya (kisi 2 px)
{
  const L = 'Kota/3_level_main_3840x540.png', im = asli(L), X = 3402, Y = 210, W = 30, H = 16, files = [];
  for (let f = 0; f < 6; f++) {
    const o = P.make(W, H + 12);
    for (let x = 0; x < W; x++) { const k = x >> 1, a = 2 * Math.PI * (f / 6 - k / 9), dy = 2 * Math.round(Math.sin(a) * Math.min(1, k / 5) * 1.4), terang = Math.cos(a) * Math.min(1, k / 4); for (let y = 0; y < H; y++) { const c = at(im, X + x, Y + y); if (c[3] < 128) continue; const m = 1 + 0.12 * terang; set(o, x, y + 6 + dy, [...c.slice(0, 3).map(v => Math.min(255, Math.round(v * m))), 255]); } }
    const file = `Kota/ObjekHidup/Suasana/bendera_${nn(f)}.png`; simpan(file, o); files.push(file);
  }
  pasang(L, 'Bendera', X, Y - 6, { jenis: 'urutan', frame: files, fps: 9 });
}

// ---- Neon korslet: huruf yang menyala ditutup warna padam saat mati, dan cahayanya hilang
const neon = (nama, L, kotak, nyala, padam, warna, jauh) => {
  const im = asli(L), [x0, y0, x1, y1] = kotak, w = x1 - x0, h = y1 - y0, off = P.make(w, h), titik = [];
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const c = at(im, x0 + x, y0 + y); if (c[3] > 128 && nyala(c)) { set(off, x, y, [...padam, 255]); titik.push([x, y]); } }
  const gl = P.make(w + 2 * jauh, h + 2 * jauh);
  for (let y = 0; y < gl.h; y += 2) for (let x = 0; x < gl.w; x += 2) { let d = 1e9; for (const [a, b] of titik) d = Math.min(d, Math.hypot(a - (x + 1 - jauh), b - (y + 1 - jauh))); if (d > jauh) continue; const t = 1 - d / jauh, al = [0, 0.08, 0.15, 0.24, 0.34][Math.min(4, Math.ceil(t * 4))]; for (let v = 0; v < 2; v++) for (let u = 0; u < 2; u++) set(gl, x + u, y + v, [...warna, Math.round(al * 255)]); }
  simpan(`${nama}_padam.png`, off); simpan(`${nama}_cahaya.png`, gl); console.log(nama, titik.length, 'piksel menyala');
  return { off: `${nama}_padam.png`, cahaya: `${nama}_cahaya.png`, dx: -jauh, dy: -jauh };
};
{
  const L = 'Kota/3_level_main_3840x540.png';
  const h = neon('Kota/ObjekHidup/Suasana/neon_hotel', L, [2502, 256, 2518, 326], c => c[0] > 220 && c[1] > 140, [112, 48, 34], [255, 176, 64], 14);
  pasang(L, 'Neon_hotel', 2502, 256, { jenis: 'neon', ...h });
  const p = neon('Kota/ObjekHidup/Suasana/neon_plaza', L, [3632, 226, 3860 - 20, 250], c => c[0] > 235 && c[1] > 95 && c[1] < 150, [146, 50, 42], [255, 120, 92], 16);
  pasang(L, 'Neon_plaza', 3632, 226, { jenis: 'neon', ...p });
}

// ---- Cahaya lampu alarm: lingkaran bertingkat, satu untuk kisi 1 px dan satu untuk kisi 2 px
for (const [nama, g, r] of [['alarm_halus', 1, 22], ['alarm', 2, 24], ['alarm_kecil', 2, 12]]) {
  const o = P.make(2 * r, 2 * r); const tk = [[0.18, 0.62], [0.36, 0.36], [0.58, 0.2], [0.8, 0.1], [1, 0.05]];
  for (let y = 0; y < 2 * r; y += g) for (let x = 0; x < 2 * r; x += g) { const d = Math.hypot(x + g / 2 - r, y + g / 2 - r) / r, t = tk.find(q => d <= q[0]); if (t) for (let v = 0; v < g; v++) for (let u = 0; u < g; u++) set(o, x + u, y + v, [255, 74, 58, Math.round(t[1] * 255)]); }
  simpan(`Bersama/${nama}.png`, o);
}
const lampu = (L, sprite, r, titik, isi = {}) => titik.forEach(([x, y], i) => pasang(L, `Alarm_${i + 1}`, x - r, y - r, { jenis: 'denyut', frame: [`Bersama/${sprite}.png`], fase: (i * 0.37) % 1, ...isi }));
lampu('Pabrik/Arena/arena_0_dinding.png', 'alarm_halus', 22, [[104.5, 123.5], [304.5, 123.5], [656.5, 123.5], [856.5, 123.5]], { periode: 1.6 });
lampu('Pabrik/Arena/arena_3_platform.png', 'alarm_halus', 22, [[60.5, 299.5], [900.5, 299.5], [32.5, 375.5], [928.5, 375.5]], { periode: 1.6 });
lampu('Pabrik/Rahasia/rr_0_dinding.png', 'alarm_halus', 22, [[244, 130], [496, 130], [712, 130]], { periode: 2.2 });
lampu('Lab/layer1_peralatan_lab.png', 'alarm', 24, [[745, 305], [2021, 305], [2853, 305]], { periode: 1.8 });
lampu('Lab/layer2_platform_gameplay.png', 'alarm', 24, [[2863, 333], [2690, 407]], { periode: 1.8 });
lampu('Lab/Boss/layer0_dinding.png', 'alarm', 24, [[208, 204], [752, 204]], { periode: 1.2 });
lampu('Lab/Boss/layer1_peralatan_eksperimen.png', 'alarm_kecil', 12, [[444, 156], [516, 156]], { periode: 1.2, kedip: true });
lampu('Lab/Rahasia/layer1_peralatan_rahasia.png', 'alarm_kecil', 12, [[83, 170], [343, 170], [603, 170]], { periode: 2.4 });
lampu('Kota/Boss/0_latar_960x540.png', 'alarm_kecil', 12, [[121, 67], [841, 67], [481, 271]], { periode: 2, kedip: true });

// ---- Gelembung di tabung dan bara di atas api: butiran (AmbientMotes) di area tetap
const butir = (L, nama, [x0, y0, x1, y1], gaya, n) => pasang(L, nama, x0, y0, { jenis: 'butir', gaya, jumlah: n, w: x1 - x0, h: y1 - y0 });
[[322, 318, 358, 434], [434, 318, 470, 436], [1580, 362, 1614, 446], [2202, 316, 2238, 434]].forEach((k, i) => butir('Lab/layer1_peralatan_lab.png', `Gelembung_${i + 1}`, k, 'gelembung', 9));
[[606, 348, 634, 454], [702, 348, 730, 454], [750, 424, 778, 454]].forEach((k, i) => butir('Lab/Rahasia/layer1_peralatan_rahasia.png', `Gelembung_${i + 1}`, k, 'gelembung', i < 2 ? 8 : 4));
butir('Pabrik/Arena/arena_1_mesin.png', 'Gelembung', [388, 296, 572, 398], 'gelembung_halus', 26);

// ---- Latar ruang boss mall: toko dan eskalator di belakang digelapkan, jadi hanya pijakan asli yang tampak bisa diinjak
{
  const L = 'Kota/Boss/0_latar_960x540.png', im = asli(L), o = P.make(im.w, im.h), ungu = [22, 17, 32];
  // Pita eskalator (kiri dan kanan): garis tengah dan setengah lebar, piksel.
  const pita = (x, y) => { for (const [ax, ay, bx, by] of [[222, 484, 392, 244], [738, 484, 566, 244]]) { const vx = bx - ax, vy = by - ay, t = ((x - ax) * vx + (y - ay) * vy) / (vx * vx + vy * vy); if (t < -0.06 || t > 1.04) continue; if (Math.abs((x - ax) * vy - (y - ay) * vx) / Math.hypot(vx, vy) < 24) return true; } return false; };
  for (let y = 0; y < im.h; y++) for (let x = 0; x < im.w; x++) {
    const c = at(im, x, y); if (c[3] < 8) continue; const [r, g, b] = c, hijau = g > r + 30 && g > b + 30, lampuMerah = r > 170 && g < 90, langit = y < 50 && r > 120;
    let k = hijau || lampuMerah || langit ? 0 : 0.2; if (!hijau && r + g + b > 150 && pita(x, y)) { const abu = Math.abs(r - g) < 26 && Math.abs(g - b) < 34; if (abu) k = 0.62; }
    set(o, x, y, [0, 1, 2].map(q => Math.round(c[q] * (1 - k) + ungu[q] * k)).concat(c[3]));
  }
  simpan(L, o);
}
fs.writeFileSync('AgentScripts/map_hidup/suasana.json', JSON.stringify(daftar, null, 1)); console.log(daftar.length, 'objek suasana');
