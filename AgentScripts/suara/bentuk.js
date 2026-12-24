// Membuat efek suara seputar tembakan dari potongan rekaman di folder bahan/ (sumber dan lisensi: Docs/Sumber-Audio.md).
//   node AgentScripts/suara/bentuk.js folder_keluaran
// Setiap kelompok disetel ke keras-lembut yang sama (bobot K), jadi pembagian volume cukup diatur di Data/SoundLibrary.asset.
const o = require('./olah.js'), fs = require('fs'), path = require('path');
const B = n => o.muat(path.join(__dirname, 'bahan', n + '.wav')), hasil = {};
const simpan = (nama, x, keras, masuk = 0.2, keluar = 20) => { hasil[nama] = o.pudar(o.setel(x, keras, -1), masuk, keluar); };

// Letusan senapan: letupan tajam + badan rekaman, dentum pendek, klik baut, dan gema ruang terbuka.
const berat = (v, q) => { const a = o.dentum(90, q.f0 * v.d, q.f1 * v.d, 9, q.tau), b = o.norm(o.lp(o.hp(o.lp(o.derau(110, q.tau * 1.1, v.seed + 7), 210), 55), 260)); return o.norm(o.campur(110, [a, 0.55], [b, 0.65])); };
const senapan = (v, q) => {
  const s = o.norm(o.dariSerang(o.muat(path.join(__dirname, 'bahan', v.s + '.wav'), v.nada || 1), 0.10, 0.3));
  const tajam = o.norm(o.env(o.hs(o.hp(s, 1100), 3000, 3), o.luruh(4, q.tc)));
  const badan = o.norm(o.env(o.pk(o.lp(o.hp(s, q.bawah), 2400), 560, 0.9, q.kotak), o.luruh(9, q.tb)));
  const baut = o.norm(o.pudar(o.hp(o.potong(s, 82, 22), 1800), 1, 8));
  const g = o.gema(o.env(o.hp(s, 180).slice(0, o.ms(30)), o.luruh(12, 8)), q.lama, q.tt, 9, q.terang, v.seed);
  let y = o.campur(q.lama, [tajam, q.c], [badan, q.b], [berat(v, q), q.d], [g, q.t], [baut, q.m, 58]);
  y = o.hs(y, 2200, q.hs); y = o.jenuh(o.norm(y), q.sat); return o.lp(o.hp(y, q.hp), q.atas); };
const REX = { c: 1.1, b: 0.62, d: 0.42, t: 0.17, m: 0.05, tc: 14, tb: 24, tau: 20, f0: 190, f1: 62, tt: 70, terang: 5200, lama: 330, bawah: 130, kotak: -4, hs: 4, sat: 1.7, hp: 48, atas: 12500 };
[['ak_1', 11, 1], ['ak_2', 23, 0.96], ['ak_3', 37, 1.04], ['ak_4', 41, 0.98], ['ak_5', 59, 1.02]].forEach(([s, seed, d], i) => simpan(`sfx_rifle_fire_0${i + 1}`, senapan({ s, seed, d }, REX), -11, 0.2, 70));
// Senapan Soldier: senjata lain, lebih ringan dan jauh, supaya tidak tertukar dengan tembakan Rex.
const SOLDIER = { ...REX, c: 1.15, b: 0.55, d: 0.3, t: 0.2, m: 0, tc: 11, tb: 14, tau: 13, f0: 210, f1: 105, tt: 85, terang: 4200, lama: 300, bawah: 170, kotak: -8, hs: 3, sat: 1.5, hp: 95, atas: 9500 };
[['ar_1', 71, 1, 1], ['ar_2', 83, 1.05, 1.04], ['ar_1', 97, 0.95, 0.95]].forEach(([s, seed, d, nada], i) => simpan(`sfx_soldier_fire_0${i + 1}`, senapan({ s, seed, d, nada }, SOLDIER), -13, 0.2, 70));

// Butiran: letupan derau kecil di waktu acak (serpihan beton, basah daging).
const butir = (lama, n, seed, f1, f2, tau, mulai = 4) => { const r = o.acak(seed), bag = []; for (let i = 0; i < n; i++) { const t = mulai + Math.pow(r(), 1.5) * (lama - mulai - 14), f = f1 + r() * (f2 - f1); bag.push([o.norm(o.pk(o.hp(o.lp(o.derau(14, tau, seed * 31 + i), f * 1.6), f * 0.6), f, 2, 6)), (0.3 + 0.7 * r()) * Math.exp(-t / (lama * 0.45)), t]); } return o.campur(lama, ...bag); };
// Peluru mengenai tanah atau dinding: ketukan batu pendek + serpihan. Dentum rendah dan dering beliungnya dibuang.
[1, 2, 4, 5].forEach((k, i) => { const s = o.norm(o.env(o.hp(o.dariSerang(B('batu_' + k), 0.2, 0.3), 330), o.luruh(3, 9))), tuk = o.norm(o.env(o.lp(o.hp(o.derau(40, 7, 200 + i), 260), 1500), o.luruh(1, 9)));
  simpan(`sfx_bullet_hit_0${i + 1}`, o.lp(o.campur(120, [s, 0.7], [tuk, 0.6], [butir(110, 9, 300 + i, 1800, 5200, 3), 0.34]), 9000), -16, 0.2, 30); });

// Peluru mengenai tubuh: pukulan pendek + tamparan basah. Boss lebih berat, Soldier ditambah ketukan rompi.
const daging = (nama, i, q) => { const p = o.dariSerang(B(q.p + '_' + (i + 1)), 0.35, 1), a = o.norm(o.env(o.lp(o.hp(p, q.hp), 1800), o.luruh(q.tahan, q.tau))), t = o.norm(o.env(o.lp(o.hp(o.derau(50, 16, q.seed + i), 700), 3600), o.luruh(2, 10)));
  const bag = [[a, q.a], [t, q.t], [butir(70, 6, q.seed + 40 + i, 900, 2600, 4, 8), q.basah]]; if (q.pelat) bag.push([o.norm(o.env(o.hp(o.dariSerang(B('pelat_' + (i + 1)), 0.2, 0.3), 900), o.luruh(3, 16))), q.pelat]);
  simpan(nama, o.jenuh(o.norm(o.campur(q.lama, ...bag)), 1.4), q.keras || -14, 0.3, 30); };
for (let i = 0; i < 3; i++) {
  daging(`sfx_mutant_hit_0${i + 1}`, i, { p: 'pukul', hp: 130, tahan: 10, tau: 16, a: 0.62, t: 0.85, basah: 0.6, lama: 110, seed: 500 });
  daging(`sfx_soldier_hit_0${i + 1}`, i, { p: 'pukul', hp: 150, tahan: 9, tau: 13, a: 0.6, t: 0.7, basah: 0.2, pelat: 0.7, lama: 110, seed: 600 });
  daging(`sfx_brute_hit_0${i + 1}`, i, { p: 'pukul_berat', hp: 85, tahan: 14, tau: 26, a: 0.72, t: 0.95, basah: 0.5, lama: 140, seed: 700 });
}
// Rex terkena serangan: lebih berat daripada musuh, ditambah bunyi perlengkapan.
daging('sfx_player_hit_01', 0, { p: 'pukul_berat', hp: 85, tahan: 18, tau: 34, a: 0.9, t: 0.75, basah: 0.15, pelat: 0.4, lama: 200, seed: 800, keras: -13 });
// Zombie mengerang kesakitan: rekaman yang sama dengan geraman serangannya, dibunyikan sesekali saja (minInterval).
[['geram_1', 1.06], ['geram_2', 1], ['geram_1', 0.92]].forEach(([s, nada], i) => simpan(`sfx_mutant_pain_0${i + 1}`, o.lp(o.hp(o.muat(path.join(__dirname, 'bahan', s + '.wav'), nada), 120), 7500), -14, 6, 90));

// Bagian senjata: reload tiga tahap, reload batal, magazine kosong, dan kokang Soldier.
const bersih = (n, hp = 260) => o.hp(o.hp(B(n), hp), hp);
simpan('sfx_rifle_reload_start_01', o.campur(300, [bersih('reload_lepas', 420)]), -17, 4, 60);
simpan('sfx_rifle_reload_insert_01', o.campur(190, [o.pudar(o.potong(bersih('reload_pasang'), 0, 150), 0, 25)], [o.env(o.lp(o.hp(o.derau(60, 12, 900), 120), 420), o.luruh(2, 14)), 0.35, 14]), -14, 2, 30);
simpan('sfx_rifle_reload_done_01', o.campur(360, [bersih('reload_kokang', 180)], [o.dentum(60, 170, 95, 8, 14), 0.22, 91]), -13, 2, 90);
simpan('sfx_rifle_reload_cancel_01', o.lp(o.campur(150, [o.potong(bersih('reload_pasang'), 0, 60), 1], [o.env(o.lp(o.hp(o.derau(60, 12, 901), 120), 420), o.luruh(2, 14)), 0.3, 10]), 3200), -17, 2, 40);
const klik = o.dariSerang(bersih('klik_kunci', 200), 0.35, 0.5);
simpan('sfx_gun_empty_01', o.lp(o.campur(90, [o.env(o.hp(klik, 700), o.luruh(5, 9)), 1], [o.dentum(40, 420, 260, 6, 9), 0.18]), 7000), -17, 0.3, 20);
const m = bersih('klik_magazin', 420);
simpan('sfx_soldier_aim_01', o.lp(o.campur(230, [o.norm(o.pudar(o.potong(m, 60, 70), 2, 20)), 0.55], [o.norm(o.env(o.hp(klik, 500), o.luruh(8, 16))), 0.8, 105]), 8500), -14, 2, 50);

Object.assign(exports, { hasil, senapan, REX });
if (require.main === module) { const out = process.argv[2]; fs.mkdirSync(out, { recursive: true }); for (const n in hasil) o.tulis(path.join(out, n + '.wav'), hasil[n]); console.log(Object.keys(hasil).length + ' klip ditulis ke ' + out); }
