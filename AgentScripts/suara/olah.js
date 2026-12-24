// Alat olah suara 44,1 kHz mono untuk bentuk.js: filter, dentum, gema, saturasi, dan penyetaraan keras-lembut (bobot K, ITU-R BS.1770).
const W = require('./wav.js'); const SR = 44100; exports.SR = SR;
const ms = t => Math.round(t * SR / 1000); exports.ms = ms;
exports.buat = t => new Float32Array(ms(t));
// Biquad (RBJ). jenis: lp, hp, pk, ls, hs
const biquad = (x, type, f, q = 0.707, g = 0, sr = SR) => { const w = 2 * Math.PI * Math.min(f, sr * 0.45) / sr, c = Math.cos(w), s = Math.sin(w), al = s / (2 * q), A = Math.pow(10, g / 40), r = 2 * Math.sqrt(A) * al; let b0, b1, b2, a0, a1, a2;
  if (type === 'lp') [b0, b1, b2, a0, a1, a2] = [(1 - c) / 2, 1 - c, (1 - c) / 2, 1 + al, -2 * c, 1 - al];
  else if (type === 'hp') [b0, b1, b2, a0, a1, a2] = [(1 + c) / 2, -(1 + c), (1 + c) / 2, 1 + al, -2 * c, 1 - al];
  else if (type === 'pk') [b0, b1, b2, a0, a1, a2] = [1 + al * A, -2 * c, 1 - al * A, 1 + al / A, -2 * c, 1 - al / A];
  else if (type === 'ls') [b0, b1, b2, a0, a1, a2] = [A * (A + 1 - (A - 1) * c + r), 2 * A * (A - 1 - (A + 1) * c), A * (A + 1 - (A - 1) * c - r), A + 1 + (A - 1) * c + r, -2 * (A - 1 + (A + 1) * c), A + 1 + (A - 1) * c - r];
  else [b0, b1, b2, a0, a1, a2] = [A * (A + 1 + (A - 1) * c + r), -2 * A * (A - 1 + (A + 1) * c), A * (A + 1 + (A - 1) * c - r), A + 1 - (A - 1) * c + r, 2 * (A - 1 - (A + 1) * c), A + 1 - (A - 1) * c - r];
  const y = new Float32Array(x.length); let x1 = 0, x2 = 0, y1 = 0, y2 = 0; for (let i = 0; i < x.length; i++) { const v = (b0 * x[i] + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2) / a0; x2 = x1; x1 = x[i]; y2 = y1; y1 = v; y[i] = v; } return y; };
Object.assign(exports, { lp: (x, f, q) => biquad(x, 'lp', f, q), hp: (x, f, q) => biquad(x, 'hp', f, q), pk: (x, f, q, g) => biquad(x, 'pk', f, q, g), ls: (x, f, g) => biquad(x, 'ls', f, 0.707, g), hs: (x, f, g) => biquad(x, 'hs', f, 0.707, g) });
// Baca berkas dan ubah ke 44,1 kHz. nada > 1 = lebih tinggi dan lebih pendek.
exports.muat = (file, nada = 1) => { const { x, sr } = W.read(file); let s = x; const r = sr / SR * nada; if (r > 1.01) { s = biquad(s, 'lp', SR * 0.44 / nada, 0.54, 0, sr); s = biquad(s, 'lp', SR * 0.44 / nada, 1.3, 0, sr); }
  const n = Math.floor(s.length / r), y = new Float32Array(n); for (let i = 0; i < n; i++) { const p = i * r, k = Math.floor(p), f = p - k; const a = s[k - 1] || 0, b = s[k] || 0, c = s[k + 1] || 0, d = s[k + 2] || 0; y[i] = b + 0.5 * f * (c - a + f * (2 * a - 5 * b + 4 * c - d + f * (3 * (b - c) + d - a))); } return y; };
exports.potong = (x, dari, lama) => x.slice(ms(dari), ms(dari) + ms(lama));
// Mulai tepat di awal letusan (batas = bagian dari puncak), supaya bunyi keluar bersamaan dengan kilatan moncong.
exports.dariSerang = (x, batas = 0.12, mundur = 0.4) => { let pk = 0; for (const v of x) pk = Math.max(pk, Math.abs(v)); let i = 0; while (Math.abs(x[i]) < pk * batas) i++; return x.slice(Math.max(0, i - ms(mundur))); };
exports.kali = (x, g) => x.map(v => v * g);
exports.env = (x, f) => { const y = new Float32Array(x.length); for (let i = 0; i < x.length; i++) y[i] = x[i] * f(i / SR * 1000); return y; };
exports.luruh = (tahan, tau) => t => t < tahan ? 1 : Math.exp(-(t - tahan) / tau);
exports.campur = (lama, ...bag) => { const y = new Float32Array(ms(lama)); for (const [x, g = 1, geser = 0] of bag) { const o = ms(geser); for (let i = 0; i < x.length && i + o < y.length; i++) y[i + o] += x[i] * g; } return y; };
exports.acak = s => () => { s = s + 0x6D2B79F5 | 0; let t = Math.imul(s ^ s >>> 15, 1 | s); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; };
// Dentum: sinus yang turun dari f0 ke f1.
exports.dentum = (lama, f0, f1, turun, tau) => { const y = new Float32Array(ms(lama)); let ph = 0; for (let i = 0; i < y.length; i++) { const t = i / SR * 1000, f = f1 + (f0 - f1) * Math.exp(-t / turun); ph += 2 * Math.PI * f / SR; y[i] = Math.sin(ph) * Math.exp(-t / tau) * Math.min(1, t / 0.6); } return y; };
exports.derau = (lama, tau, seed) => { const r = exports.acak(seed), y = new Float32Array(ms(lama)); for (let i = 0; i < y.length; i++) y[i] = (r() * 2 - 1) * Math.exp(-i / SR * 1000 / tau); return y; };
// Gema ruang terbuka pendek: x dilipat dengan derau yang meluruh dan makin gelap.
exports.gema = (x, lama, tau, jeda, terang, seed) => { const n = exports.derau(lama, tau, seed), a = exports.lp(n, terang), b = exports.lp(n, terang * 0.35), ir = new Float32Array(n.length); for (let i = 0; i < ir.length; i++) { const k = Math.min(1, i / ir.length * 2.2); ir[i] = (a[i] * (1 - k) + b[i] * k * 1.8) * Math.min(1, i / ms(6)); }
  const d = ms(jeda), y = new Float32Array(x.length + ir.length + d); for (let i = 0; i < x.length; i++) { if (Math.abs(x[i]) < 1e-5) continue; for (let k = 0; k < ir.length; k++) y[i + k + d] += x[i] * ir[k]; } let e = 0; for (const v of y) e = Math.max(e, Math.abs(v)); return y.map(v => v / (e || 1)); };
exports.jenuh = (x, g) => { const k = Math.tanh(g); return x.map(v => Math.tanh(v * g) / k); };
exports.puncak = x => { let p = 0; for (const v of x) p = Math.max(p, Math.abs(v)); return p; };
exports.norm = (x, p = 1) => { const m = exports.puncak(x) || 1; return x.map(v => v * p / m); };
exports.pudar = (x, masuk, keluar) => { const a = ms(masuk), b = ms(keluar), y = x.slice(); for (let i = 0; i < a && i < y.length; i++) y[i] *= i / a; for (let i = 0; i < b && i < y.length; i++) y[y.length - 1 - i] *= 0.5 - 0.5 * Math.cos(Math.PI * i / b); return y; };
// Keras yang terdengar: RMS berbobot K dalam jendela 100 ms terkeras, dB.
exports.keras = (x, sr = SR, jendela = 100) => { let y = biquad(x, 'hs', 1500, 0.707, 4, sr); y = biquad(y, 'hp', 38, 0.5, 0, sr); const w = Math.round(sr * jendela / 1000); let s = 0, m = 0; for (let i = 0; i < y.length; i++) { s += y[i] * y[i]; if (i >= w) s -= y[i - w] * y[i - w]; m = Math.max(m, s); } return 10 * Math.log10(m / w + 1e-12); };
// Setel ke keras tertentu tanpa melewati puncak batas (dB): dipadatkan sedikit demi sedikit bila puncaknya terlalu tinggi.
exports.setel = (x, target, batas = -1) => { const lim = Math.pow(10, batas / 20); let y = x; for (let i = 0; i < 40; i++) { const g = Math.pow(10, (target - exports.keras(y)) / 20); y = y.map(v => v * g); const p = exports.puncak(y); if (p <= lim) return y; const d = 1 + Math.min(0.6, (p / lim - 1) * 0.8); y = exports.norm(exports.jenuh(exports.norm(y), d), lim); if (Math.abs(exports.keras(y) - target) < 0.1) return y; } return exports.norm(y, lim); };
exports.tulis = (f, x) => W.write(f, x, SR);
