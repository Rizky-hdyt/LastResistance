// Gambar tangga panjat dan tangga miring (25 Desember 2026). Dipakai gambar.js. Semua koordinat piksel gambar, y ke bawah.
// Lebar tangga panjat 32 px (1 tile) supaya kedua tangan Rex benar-benar memegang tiangnya (tiang di ±13 px dari tengah).
const H = s => [parseInt(s.slice(1, 3), 16), parseInt(s.slice(3, 5), 16), parseInt(s.slice(5, 7), 16), 255];
const px = (im, x, y, c) => { if (!c || x < 0 || y < 0 || x >= im.w || y >= im.h) return; const i = (y * im.w + x) * 4; for (let q = 0; q < 4; q++) im.d[i + q] = c[q]; };
const kotak = (im, x, y, w, h, c) => { for (let b = 0; b < h; b++) for (let a = 0; a < w; a++) px(im, x + a, y + b, c); };
exports.H = H; exports.px = px; exports.kotak = kotak;

// Kuning tua berkarat (tiang) dan baja (anak tangga) per level. garis = tepi gelap.
exports.gaya = {
  kota: { g: 2, garis: H('#2b1c14'), terang: H('#e8b64a'), tengah: H('#c98f2c'), gelap: H('#8a5a1e'), anakT: H('#dba63c'), anakG: H('#6b4219'), karat: H('#a34a24') },
  pabrik: { g: 1, garis: H('#14141c'), terang: H('#e0b040'), tengah: H('#b98426'), gelap: H('#7a5320'), anakT: H('#9aa3b5'), anakG: H('#4a5062'), karat: H('#8f4326') },
  lab: { g: 2, garis: H('#1a1c22'), terang: H('#f2cf5c'), tengah: H('#d0a032'), gelap: H('#8c6420'), anakT: H('#e3bd4c'), anakG: H('#6e4f1c'), karat: H('#7d3a20') },
};

/** Tangga panjat: cx tengah, atas = permukaan pijakan puncak, bawah = permukaan lantai, naik = tinggi tiang di atas pijakan. */
exports.panjat = (im, cx, atas, bawah, s, naik = 32, jarak = 16) => {
  const g = s.g, y0 = atas - naik, tiang = (x, arah) => {
    // tepi luar, terang, tengah, gelap, tepi dalam
    const w = g === 1 ? [s.garis, s.terang, s.tengah, s.gelap, s.garis] : [s.garis, arah < 0 ? s.terang : s.tengah, arah < 0 ? s.tengah : s.gelap];
    for (let y = y0; y < bawah; y++) w.forEach((c, i) => { for (let k = 0; k < g; k++) px(im, x + i * g + k, y, c); });
    kotak(im, x, y0, w.length * g, g, s.garis);                 // ujung atas tertutup
    kotak(im, x + g, y0 + g, g * (w.length - (g === 1 ? 2 : 1)), g, s.terang);
  };
  // anak tangga di antara tiang; di atas pijakan tidak ada supaya bisa dilewati
  for (let y = bawah - jarak + 2 * g; y > atas; y -= jarak) { kotak(im, cx - 11, y, 22, g, s.anakT); if (g === 1) { kotak(im, cx - 11, y + 1, 22, 1, s.anakT); kotak(im, cx - 11, y + 2, 22, 1, s.anakG); kotak(im, cx - 11, y + 3, 22, 1, s.garis); } else { kotak(im, cx - 10, y + 2, 20, 2, s.anakG); } }
  if (g === 1) { tiang(cx - 16, -1); tiang(cx + 11, 1); } else { tiang(cx - 16, -1); for (let y = y0; y < bawah; y++) { kotak(im, cx + 10, y, 2, 1, s.tengah); kotak(im, cx + 12, y, 2, 1, s.gelap); kotak(im, cx + 14, y, 2, 1, s.garis); } kotak(im, cx + 10, y0, 6, 2, s.garis); kotak(im, cx + 10, y0 + 2, 4, 2, s.terang); }
};

exports.gayaMiring = {
  pabrik: { g: 1, garis: H('#0c0c12'), balokT: H('#5b6377'), balok: H('#3f4659'), balokG: H('#2a2f3e'), pijakT: H('#b3bccb'), pijak: H('#7d879a'), pijakG: H('#454c5e'), ujung: H('#d9a93a'), relT: H('#e0b040'), rel: H('#a97824'), relG: H('#14141c') },
  lab: { g: 2, garis: H('#10161c'), balokT: H('#56687c'), balok: H('#33424f'), balokG: H('#222d37'), pijakT: H('#a9bccb'), pijak: H('#6d8297'), pijakG: H('#2c3946'), ujung: H('#e2b73e'), relT: H('#f0cc58'), rel: H('#b98a2c'), relG: H('#1a1c22') },
};

/** Tangga miring 45 derajat: anak tangga 8 x 8 px, balok utuh di bawahnya. (fx, fy) kaki di lantai, (tx, ty) ujung di lantai atas; garis
 *  jalan pemain (StairSlope) lewat tengah setiap anak tangga. Pegangan digambar di gambar kedua (rel) supaya bisa tampil di depan pemain. */
exports.miring = (im, rel, fx, fy, tx, ty, s, tinggiRel = 28, lantai = fy) => {
  const g = s.g, d = Math.sign(tx - fx), n = Math.abs(tx - fx) / 8, kol = i => d > 0 ? fx + i : fx - 1 - i; // kolom ke-i dari kaki
  const L = Math.abs(tx - fx), tebal = g === 1 ? 13 : 14;
  // Balok penyangga.
  for (let i = 0; i < L; i++) {
    const y = fy - (g === 2 ? 2 * Math.floor(i / 2) : i) - g, x = kol(i);
    for (let k = 0; k < tebal; k++) { const yy = y + k; if (yy >= lantai) break; px(im, x, yy, k < 5 ? s.balokG : k < 7 ? s.balokT : k < tebal - (g === 1 ? 3 : 4) ? s.balok : k < tebal - g ? s.balokG : s.garis); }
  }
  // Anak tangga; ujung luarnya bergaris kuning yang sudah pudar.
  for (let k = 1; k < n; k++) {
    const y = fy - 8 * k, a = 8 * k - 6, b = 8 * k + 5; // kolom a..b
    for (let i = a; i < b + 1; i++) {
      const x = kol(i), luar = i < a + 2 * g;
      if (g === 1) { px(im, x, y - 1, null); px(im, x, y, luar ? s.ujung : s.pijakT); px(im, x, y + 1, luar ? s.ujung : s.pijak); px(im, x, y + 2, s.pijakG); px(im, x, y + 3, s.garis); }
      else { for (let q = 0; q < 2; q++) { px(im, x, y + q, luar ? s.ujung : s.pijakT); px(im, x, y + 2 + q, s.pijakG); } }
    }
    if (g === 1) { px(im, kol(a - 1), y, s.garis); px(im, kol(a - 1), y + 1, s.garis); px(im, kol(a - 1), y + 2, s.garis); }
  }
  // Pegangan: tiang tiap 4 anak tangga, batang atas mengikuti kemiringan.
  const tiang = (i, y0, y1) => { if (g === 1) for (let y = y0; y < y1; y++) { px(rel, kol(i) - 2, y, s.relG); px(rel, kol(i) - 1, y, s.relT); px(rel, kol(i), y, s.rel); px(rel, kol(i) + 1, y, s.relG); } else for (let y = y0; y < y1; y++) { const x = 2 * Math.floor(kol(i) / 2); kotak(rel, x - 2, y, 2, 1, s.relT); kotak(rel, x, y, 2, 1, s.rel); kotak(rel, x + 2, y, 2, 1, s.relG); } };
  const y = i => fy - (g === 2 ? 2 * Math.floor(i / 2) : i), awal = 4, akhir = L + 4;
  for (let i = 8; i < L; i += 32) tiang(i, y(i) - tinggiRel, i === 8 ? y(i) : y(i));
  tiang(akhir, ty - tinggiRel, ty);
  for (let i = awal; i <= akhir; i++) { const yy = Math.max(y(i) - tinggiRel, ty - tinggiRel); if (g === 1) { px(rel, kol(i), yy - 1, s.relG); px(rel, kol(i), yy, s.relT); px(rel, kol(i), yy + 1, s.relT); px(rel, kol(i), yy + 2, s.rel); px(rel, kol(i), yy + 3, s.relG); } else { px(rel, kol(i), yy, s.relT); px(rel, kol(i), yy + 1, s.relT); px(rel, kol(i), yy + 2, s.rel); px(rel, kol(i), yy + 3, s.rel); px(rel, kol(i), yy + 4, s.relG); px(rel, kol(i), yy + 5, s.relG); } }
};
