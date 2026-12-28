// Gambar ulang semua tangga map Level 1-3 (25 Desember 2026, permintaan tim). Jalankan dari akar proyek: node AgentScripts/tangga/gambar.js
// Selalu mulai dari gambar asli di commit 8a8bcd3, jadi hasilnya sama walau dijalankan berkali-kali. Hanya menimpa PNG map (ukuran dan
// tata letak tetap). Argumen: folder keluaran (kosong = langsung ke Assets).
const fs = require('fs'), os = require('os'), path = require('path'), { execSync } = require('child_process');
const P = require('../pembuka/png.js'), T = require('./tangga.js');
const MAPS = 'Assets/_Project/Art/Environment/Maps/', ASAL = '8a8bcd3', KELUAR = process.argv[2] || '';
const asli = f => { const t = path.join('_TinjauMap', 'asal_' + process.pid + '.png'); fs.writeFileSync(t, execSync(`git show "${ASAL}:${MAPS}${f}"`, { maxBuffer: 1 << 28 })); const im = P.read(t); fs.unlinkSync(t); return im; };
const simpan = (f, im) => { const o = KELUAR ? path.join(KELUAR, f.replace(/\//g, '_')) : MAPS + f; if (KELUAR) fs.mkdirSync(KELUAR, { recursive: true }); P.write(o, im); console.log('tulis', o); };
const beda = (im, a, b, x, y) => { const i = (y * im.w + a) * 4, j = (y * im.w + b) * 4, d = im.d; if (d[i + 3] < 128 && d[j + 3] < 128) return 0; if ((d[i + 3] < 128) !== (d[j + 3] < 128)) return 260; return Math.abs(d[i] - d[j]) + Math.abs(d[i + 1] - d[j + 1]) + Math.abs(d[i + 2] - d[j + 2]); };
/** Pulihkan latar di x a..b (tidak termasuk b), baris y0..y1: salin dari samping, digeser sejauh yang paling menyambung di tepinya. */
const pulih = (im, a, b, y0, y1, opsi = {}) => {
  const w = b - a, tepi = opsi.tepi || 8, langkah = opsi.langkah || 2, balok = opsi.balok || 24, awal = Buffer.from(im.d), src = { w: im.w, h: im.h, d: awal };
  for (let t = y0; t < y1; t += balok) {
    const u = Math.min(y1, t + balok); let best = null;
    for (const arah of [-1, 1]) for (let s = w + (opsi.jauh || 0); s <= w + (opsi.maks || 64); s += langkah) {
      const d = arah * s; if (a + d - tepi < 0 || b + d + tepi > im.w) continue;
      if (opsi.hindari && opsi.hindari.some(([p, q]) => a + d < q && b + d > p)) continue;
      let c = 0; for (let y = t; y < u; y++) for (let k = 1; k <= tepi; k++) { c += beda(src, a - k, a - k + d, 0, y); c += beda(src, b - 1 + k, b - 1 + k + d, 0, y); }
      c += s * 0.5; if (!best || c < best.c) best = { c, d };
    }
    for (let y = t; y < u; y++) for (let x = a; x < b; x++) { const i = (y * im.w + x) * 4, j = (y * im.w + x + best.d) * 4; for (let q = 0; q < 4; q++) im.d[i + q] = awal[j + q]; }
  }
};
const kosong = (im, a, b, y0, y1) => { for (let y = y0; y < y1; y++) for (let x = a; x < b; x++) im.d.fill(0, (y * im.w + x) * 4, (y * im.w + x) * 4 + 4); };
/** Tarik warna tepi kiri dan kanan ke tengah, baris per baris (untuk permukaan mendatar: balok, tiang, rangka). */
const rentang = (im, a, b, y0, y1, o = {}) => { const kiri = o.kiri === undefined ? a - 1 : o.kiri, kanan = o.kanan === undefined ? b : o.kanan, m = (a + b) >> 1; for (let y = y0; y < y1; y++) for (let x = a; x < b; x++) im.d.copy(im.d, (y * im.w + x) * 4, (y * im.w + (x < m ? kiri : kanan)) * 4, (y * im.w + (x < m ? kiri : kanan)) * 4 + 4); };
/** Salin dari tempat lain di gambar yang sama. */
const salin = (im, a, b, y0, y1, o) => { const src = Buffer.from(im.d); for (let y = y0; y < y1; y++) for (let x = a; x < b; x++) { const j = ((y + (o.dy || 0)) * im.w + x + (o.dx || 0)) * 4; src.copy(im.d, (y * im.w + x) * 4, j, j + 4); } };
/** Pindahkan benda di atas latar tembus pandang sejauh dx. */
const pindah = (im, a, b, y0, y1, dx) => { const src = Buffer.from(im.d); kosong(im, a, b, y0, y1); for (let y = y0; y < y1; y++) src.copy(im.d, (y * im.w + a + dx) * 4, (y * im.w + a) * 4, (y * im.w + b) * 4); };
/** Batang serong: ulangi penampang satu kolom contoh sepanjang garis (kemiringan = baris per piksel). */
const serong = (im, xs, ys, miring, a, b, tebal = 5) => { const src = Buffer.from(im.d); for (let x = a; x < b; x++) { const d = Math.round((x - xs) * miring); for (let k = -tebal; k <= tebal; k++) { const j = ((ys + k) * im.w + xs) * 4, i = ((ys + k + d) * im.w + x) * 4; if (src[j + 3] > 0) src.copy(im.d, i, j, j + 4); } } };
module.exports = { asli, simpan, pulih, kosong, rentang, salin, serong, P, T };
if (require.main !== module) return;
const CARA = { pulih, kosong, rentang, salin };

/** Setiap tangga: x tengah, p pijakan puncak (y), l lantai (y), naik = tinggi tiang di atas pijakan (32), isi = cara memulihkan latar
 *  di antara kedua tiang per rentang baris. Tanpa isi: tembus pandang di atas pijakan, disalin dari samping di pelat pijakan
 *  (tebal `pelat` px), lalu tembus pandang sampai lantai. */
const kerja = (f, gaya, daftar, sebelum) => {
  const im = asli(f), s = T.gaya[gaya];
  if (sebelum) sebelum(im);
  for (const t of daftar) {
    const r = s.g === 1 ? 11 : 10, a = t.x - r, b = t.x + r, isi = t.isi || [['kosong', t.p - 24, t.p], ['pulih', t.p, t.p + (t.pelat || 12)], ['kosong', t.p + (t.pelat || 12), t.l]];
    for (const [cara, y0, y1, o] of isi) CARA[cara](im, a, b, y0, y1, o || {});
  }
  if (daftar.akhir) daftar.akhir(im);
  for (const t of daftar) T.panjat(im, t.x, t.p, t.l, s, t.naik === undefined ? 32 : t.naik, 16);
  return im;
};
// Pijakan yang berakhir tepat di tangga: pelatnya diteruskan dari satu sisi.
const ujung = (p, l, dx) => [['kosong', p - 24, p], ['salin', p, p + 10, { dx }], ['kosong', p + 10, l]];
/** Tangga miring: yang lama dihapus (rumput dan puing cokelat dibiarkan), yang baru digambar, pegangannya disimpan sebagai sprite terpisah
 *  (Rel_<nama>.png, titik pusat = kaki tangga) supaya bisa tampil di depan Rex saat ia di tangga. */
const miring = (im, nama, gaya, fx, fy, tx, ty, buang, puing = false) => {
  for (const [x0, x1, y0, y1] of buang) for (let y = y0; y < y1; y++) for (let x = x0; x < x1; x++) {
    const i = (y * im.w + x) * 4, [r, h, b] = im.d.subarray(i, i + 3); if (h > r + 8 && h > b + 8 || puing && r > b + 10 && r < 170 && x < 1556) continue; im.d.fill(0, i, i + 4);
  }
  const d = Math.sign(tx - fx), w = Math.abs(tx - fx) + 24, h = fy - ty + 40, rel = P.make(w, h), ox = d > 0 ? 8 : w - 8;
  const besar = P.make(im.w, im.h); T.miring(im, besar, fx, fy, tx, ty, T.gayaMiring[gaya], 28, d < 0 ? fy + 9 : fy);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const X = fx - ox + x, Y = fy - h + y; if (X >= 0 && Y >= 0 && X < im.w && Y < im.h) besar.d.copy(rel.d, (y * w + x) * 4, (Y * im.w + X) * 4, (Y * im.w + X) * 4 + 4); }
  simpan(nama, rel); console.log(`   pusat rel ${nama}: x ${ox}/${w}, y 0/${h}`);
};
const akhir = (d, f) => { d.akhir = f; return d; };

// ---- Level 1 ----
{
  const f = 'Kota/3_level_main_3840x540.png', im = kerja(f, 'kota', akhir([
    { x: 300, p: 240, l: 400, isi: [['kosong', 216, 240], ['pulih', 240, 374], ['salin', 374, 400, { dy: -26 }]] },
    { x: 380, p: 400, l: 480, isi: [['salin', 382, 400, { dy: -18 }], ['pulih', 400, 412], ['salin', 412, 420, { dx: -24 }], ['salin', 420, 446, { dx: -22, dy: 26 }], ['salin', 446, 480, { dx: -24 }]] },
    { x: 748, p: 100, l: 184 },
    { x: 1124, p: 388, l: 480, isi: [['rentang', 396, 400], ['kosong', 400, 480]] },
    { x: 1824, p: 240, l: 320, pelat: 8 }, { x: 1824, p: 400, l: 480, isi: [['kosong', 376, 400], ['pulih', 400, 408], ['kosong', 408, 462], ['rentang', 462, 480, { kiri: 1836, kanan: 1836 }]] },
    { x: 1884, p: 160, l: 240, pelat: 8 }, { x: 1884, p: 320, l: 400, pelat: 8 },
    { x: 2336, p: 240, l: 338, isi: [['pulih', 240, 252], ['salin', 252, 318, { dx: 42 }], ['salin', 318, 338, { dx: -20 }]] },
    { x: 2400, p: 338, l: 480, isi: [['salin', 322, 338, { dy: -16 }], ['pulih', 338, 350], ['salin', 350, 390, { dx: -40, dy: 40 }], ['salin', 390, 480, { dx: -40 }]] },
    { x: 2656, p: 272, l: 480, isi: [['kosong', 248, 272], ['rentang', 272, 480]] },
    { x: 3192, p: 144, l: 216, isi: [['kosong', 124, 144], ['pulih', 144, 152], ['rentang', 152, 216]] },
    { x: 3280, p: 216, l: 480, isi: [['kosong', 196, 216], ['rentang', 216, 404], ['pulih', 404, 480, { hindari: [[3190, 3236], [3288, 3400]] }]] },
    { x: 3428, p: 336, l: 480 },
  ], im => {
    // Papan BAHAYA tertutup checkpoint CP3, jadi digeser 64 px ke kiri. Kain bendera dihapus: sekarang objek yang berkibar (map_hidup).
    pindah(im, 2232, 2294, 426, 480, -64); kosong(im, 3402, 3432, 210, 226);
    // Jemuran: dua helai yang tertutup tangga dihapus, talinya tetap.
    kosong(im, 2318, 2356, 220, 240); kosong(im, 2324, 2336, 217, 220);
    // Ujung panah grafiti yang tertutup tiang tangga; kabel di atap diteruskan sampai lantainya.
    salin(im, 358, 366, 418, 444, { dy: 28 });
    for (let y = 196; y < 216; y++) { const x = 3276 + 2 * Math.round((y - 196) * 0.34); T.kotak(im, x, y, 2, 1, T.H('#2a2533')); }
    // Tiang jembatan dilebarkan 6 px ke tiap sisi supaya tangganya menempel di tiang, bukan menutupinya.
    const src = Buffer.from(im.d), ambil = (x, y) => src.subarray((y * im.w + x) * 4, (y * im.w + x) * 4 + 4);
    for (let y = 326; y < 480; y++) for (let k = 0; k < 6; k++) { ambil(2640 + k, y).copy(im.d, (y * im.w + 2634 + k) * 4); ambil(2666 + k, y).copy(im.d, (y * im.w + 2672 + k) * 4); ambil(2646, y).copy(im.d, (y * im.w + 2640 + k) * 4); ambil(2665, y).copy(im.d, (y * im.w + 2666 + k) * 4); }
  }));
  simpan(f, im);
}
simpan('Kota/Rahasia/1_main_960x540.png', kerja('Kota/Rahasia/1_main_960x540.png', 'kota', [
  { x: 140, p: 28, l: 216, naik: 0, isi: [['kosong', 28, 216]] },
  { x: 892, p: 216, l: 480, isi: [['kosong', 192, 216], ['pulih', 216, 246], ['kosong', 246, 480]] }]));

// ---- Level 2 ----
{
  const f = 'Pabrik/layer_4_platform.png';
  simpan(f, kerja(f, 'pabrik', akhir([{ x: 400, p: 237, l: 318, pelat: 10 }, { x: 755, p: 166, l: 318, pelat: 10 }, { x: 1233, p: 206, l: 318, isi: [['kosong', 180, 205], ['pulih', 205, 216], ['kosong', 216, 318]] }],
    im => { kosong(im, 1244, 1254, 186, 197); kosong(im, 1244, 1254, 312, 318); miring(im, 'Pabrik/Rel_tangga_besi_S.png', 'pabrik', 1550, 318, 1630, 238, [[1550, 1630, 212, 318], [1630, 1637, 212, 238], [1546, 1550, 310, 317]], true);
      serong(im, 1220, 236, 1.36, 1222, 1245); serong(im, 1220, 301, -0.95, 1222, 1245); })));
  const g = 'Pabrik/Arena/arena_3_platform.png';
  simpan(g, kerja(g, 'pabrik', [{ x: 79, p: 336, l: 417, pelat: 10 }, { x: 165, p: 417, l: 498, isi: ujung(417, 498, -24) }, { x: 795, p: 417, l: 498, isi: ujung(417, 498, 24) }, { x: 881, p: 336, l: 417, pelat: 10 }]));
  const r = 'Pabrik/Rahasia/rr_3_platform.png';
  simpan(r, kerja(r, 'pabrik', akhir([{ x: 452, p: 332, l: 498, isi: ujung(332, 498, -24) }, { x: 700, p: 378, l: 498, isi: [['kosong', 346, 498]] }],
    im => miring(im, 'Pabrik/Rahasia/Rel_rr_tangga_besi.png', 'pabrik', 352, 332, 208, 188, [[208, 352, 160, 346], [200, 208, 160, 188], [352, 358, 296, 328], [346, 368, 328, 332], [340, 352, 341, 354]]))));
}

// ---- Level 3 ----
{
  const f = 'Lab/layer2_platform_gameplay.png';
  simpan(f, kerja(f, 'lab', [{ x: 670, p: 304, l: 480, isi: [] }, { x: 1250, p: 208, l: 480, isi: [] }, { x: 2718, p: 160, l: 272, isi: [] }], im => {
    // Tangga lama pernah dirampingkan dengan dihapus sebagian: sisa karat melayang, pagar bolong, dan ventilasi terpotong dibereskan.
    kosong(im, 652, 680, 270, 302); kosong(im, 680, 690, 270, 286); kosong(im, 640, 699, 332, 474); kosong(im, 656, 684, 474, 480); pulih(im, 652, 690, 302, 332, { balok: 30, maks: 100 });
    kosong(im, 1222, 1274, 170, 208); kosong(im, 1222, 1274, 222, 292); kosong(im, 1222, 1274, 306, 396); kosong(im, 1222, 1274, 410, 474); kosong(im, 1236, 1264, 474, 480);
    for (const [y0, y1] of [[208, 222], [292, 306], [396, 410]]) pulih(im, 1236, 1264, y0, y1, { balok: 14, maks: 90 });
    miring(im, 'Lab/Rel_tangga_besi.png', 'lab', 2304, 480, 2512, 272, [[2300, 2512, 232, 480], [2512, 2520, 232, 272]].flatMap(([a, b, c, e]) => a === 2300 ? Array.from({ length: 106 }, (_, k) => [2300 + 2 * k, 2302 + 2 * k, Math.max(228, 440 - 2 * k), Math.min(488, 498 - 2 * k)]) : [[a, b, c, e]]));
    salin(im, 2296, 2326, 480, 494, { dx: 32 }); // ujung balok lama menembus lantai
    const kuning = T.H('#d0a428'), hitam = T.H('#0c0d10'); // pita kuning-hitam yang terputus di balik tangga
    for (let x = 1222, n = 0; x < 1272; x += 8, n++) T.kotak(im, x, x < 1240 ? 442 : x < 1264 ? 444 : 440, 8, 2, n % 2 ? kuning : hitam);
    // Batang silang tipis perancah diteruskan sampai tiang tangga.
    for (const [x0, y0, m, a, b] of [[1220, 256, -0.454, 1220, 1236], [1220, 356, -0.65, 1220, 1236], [1220, 448, -0.47, 1220, 1236], [1276, 320, -0.55, 1264, 1276], [1276, 426, -0.45, 1264, 1276]])
      for (let x = a; x < b; x += 2) T.kotak(im, x, 2 * Math.round((y0 + m * (x - x0)) / 2), 2, 2, T.H('#28323d'));
    kosong(im, 2690, 2760, 120, 158); kosong(im, 2690, 2760, 196, 272);
    for (let y = 156; y < 196; y++) { for (let x = 2700; x < 2760; x++) im.d.fill(0, (y * im.w + x) * 4, (y * im.w + x) * 4 + 4); for (let x = y < 168 ? 2688 : 2700; x < 2732; x++) im.d.copy(im.d, (y * im.w + x) * 4, (y * im.w + 2676) * 4, (y * im.w + 2676) * 4 + 4); for (let k = 0; k < 6; k++) im.d.copy(im.d, (y * im.w + 2737 - k) * 4, (y * im.w + 2570 + k) * 4, (y * im.w + 2570 + k) * 4 + 4); }
  }));
  const r = 'Lab/Rahasia/layer2_platform_gameplay.png';
  simpan(r, kerja(r, 'lab', [{ x: 340, p: 336, l: 480 }, { x: 576, p: 272, l: 480 }]));
}
