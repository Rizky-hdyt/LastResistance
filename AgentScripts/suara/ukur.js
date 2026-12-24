// Ukur klip efek suara: lama, puncak, RMS, waktu serang, waktu luruh, jumlah letusan, dan sebaran energi per pita. Pakai:
//   node AgentScripts/suara/ukur.js file.wav ...            (tabel)
//   node AgentScripts/suara/ukur.js --gambar keluar.png file.wav ...  (spektrogram berdampingan)
const W = require('./wav.js'), path = require('path');
const db = v => v <= 1e-9 ? -99 : 20 * Math.log10(v);
const fft = (re, im) => { const n = re.length; for (let i = 1, j = 0; i < n; i++) { let b = n >> 1; for (; j & b; b >>= 1) j ^= b; j ^= b; if (i < j) { [re[i], re[j]] = [re[j], re[i]]; [im[i], im[j]] = [im[j], im[i]]; } }
  for (let l = 2; l <= n; l <<= 1) { const a = -2 * Math.PI / l, wr = Math.cos(a), wi = Math.sin(a); for (let i = 0; i < n; i += l) { let r = 1, m = 0; for (let k = 0; k < l / 2; k++) { const u = i + k, v = u + l / 2, xr = re[v] * r - im[v] * m, xi = re[v] * m + im[v] * r; re[v] = re[u] - xr; im[v] = im[u] - xi; re[u] += xr; im[u] += xi; const t = r * wr - m * wi; m = r * wi + m * wr; r = t; } } } };
const BANDS = [[20, 120], [120, 400], [400, 1200], [1200, 3500], [3500, 8000], [8000, 20000]];
const spectrum = (x, sr, a, b) => { let n = 1024; while (n < b - a) n <<= 1; const re = new Float64Array(n), im = new Float64Array(n); for (let i = a; i < b && i < x.length; i++) re[i - a] = x[i]; fft(re, im); const p = new Float64Array(n / 2); for (let i = 0; i < n / 2; i++) p[i] = re[i] * re[i] + im[i] * im[i]; return { p, hz: sr / n }; };
const stats = (x, sr) => {
  let pk = 0, pi = 0, e = 0; for (let i = 0; i < x.length; i++) { const v = Math.abs(x[i]); e += v * v; if (v > pk) { pk = v; pi = i; } }
  const w = Math.max(1, Math.round(sr * 0.004)), env = []; for (let i = 0; i < x.length; i += w) { let s = 0, m = Math.min(x.length, i + w); for (let k = i; k < m; k++) s += x[k] * x[k]; env.push(Math.sqrt(s / (m - i))); }
  const em = Math.max(...env), ei = env.indexOf(em); let on = 0; while (on < x.length && Math.abs(x[on]) < pk * 0.05) on++;
  const fall = d => { const t = em * Math.pow(10, -d / 20); for (let i = env.length - 1; i >= ei; i--) if (env[i] >= t) return (i + 1 - ei) * w / sr * 1000; return 0; };
  let shots = 0, armed = true; for (let i = 0; i < env.length; i++) { if (armed && env[i] > em * 0.5) { shots++; armed = false; } else if (env[i] < em * 0.15) armed = true; }
  const { p, hz } = spectrum(x, sr, 0, x.length); let tot = 0, cen = 0; const band = BANDS.map(() => 0); for (let i = 1; i < p.length; i++) { const f = i * hz; tot += p[i]; cen += p[i] * f; const k = BANDS.findIndex(b => f >= b[0] && f < b[1]); if (k >= 0) band[k] += p[i]; }
  return { dur: x.length / sr, pk: db(pk), rms: db(Math.sqrt(e / x.length)), loud: db(em), attack: (pi - on) / sr * 1000, on: on / sr * 1000, d20: fall(20), d40: fall(40), shots, cen: cen / tot, band: band.map(b => 100 * b / tot), endDb: db(Math.max(...env.slice(-3))) - db(em) };
};
Object.assign(exports, { stats, fft, db, spectrum, BANDS });
if (require.main === module) {
  let a = process.argv.slice(2); if (a[0] === '--gambar') {
    const P = require('../pembuka/png.js'), out = a[1]; a = a.slice(2); const H = 200, GW = 6, S = +(process.env.LEBAR || 0) || 0; const cs = a.map(f => ({ f, ...W.read(f) })); const T = S || Math.max(...cs.map(c => c.x.length / c.sr)), PW = Math.max(120, Math.round(T * 700));
    const im = P.make((PW + GW) * cs.length, H + 60), put = (x, y, r, g, b) => { const k = (y * im.w + x) * 4; im.d[k] = r; im.d[k + 1] = g; im.d[k + 2] = b; im.d[k + 3] = 255; }; for (let i = 0; i < im.w * im.h; i++) im.d[i * 4 + 3] = 255;
    cs.forEach((c, ci) => { const N = 1024, ox = ci * (PW + GW); for (let px = 0; px < PW; px++) { const s = Math.round(px / PW * T * c.sr) - N / 2, re = new Float64Array(N), im2 = new Float64Array(N); for (let i = 0; i < N; i++) { const v = s + i >= 0 && s + i < c.x.length ? c.x[s + i] : 0; re[i] = v * (0.5 - 0.5 * Math.cos(2 * Math.PI * i / N)); } fft(re, im2);
        for (let y = 0; y < H; y++) { const f = 40 * Math.pow(16000 / 40, 1 - y / H), k = f / (c.sr / N), i = Math.floor(k), m = j => Math.hypot(re[j] || 0, im2[j] || 0), v = db((m(i) * (1 - (k - i)) + m(i + 1) * (k - i)) / (N / 4)); const t = Math.max(0, Math.min(1, (v + 72) / 66)); put(ox + px, y, Math.round(255 * Math.min(1, t * 1.7)), Math.round(255 * Math.max(0, t * 1.6 - 0.45)), Math.round(255 * (t < 0.4 ? t * 1.1 : Math.max(0, 0.44 - (t - 0.4)) + Math.max(0, (t - 0.85) * 5)))); }
        const a0 = Math.round(px / PW * T * c.sr), a1 = Math.round((px + 1) / PW * T * c.sr); let mx = 0, mn = 0; for (let i = a0; i < a1 && i < c.x.length; i++) { mx = Math.max(mx, c.x[i]); mn = Math.min(mn, c.x[i]); } for (let y = Math.round(H + 30 - mx * 28); y <= Math.round(H + 30 - mn * 28); y++) put(ox + px, y, 246, 174, 60); }
      for (const f of [100, 1000, 10000]) { const y = Math.round(H * (1 - Math.log(f / 40) / Math.log(400))); for (let px = 0; px < PW; px += 6) put(ox + px, y, 120, 120, 120); } for (let t = 0; t < T; t += 0.1) for (let y = H; y < H + 4; y++) put(ox + Math.min(PW - 1, Math.round(t / T * PW)), y, 255, 255, 255); });
    P.write(out, im); console.log(out, im.w + 'x' + im.h, 'lama', T.toFixed(2) + 's'); process.exit(); }
  console.log('klip'.padEnd(34), 'lama  puncak  rms  keras serang  -20dB  -40dB ujung letus pusat |', BANDS.map(b => b[0]).join('/'), '% energi');
  for (const f of a) { const c = W.read(f), s = stats(c.x, c.sr); console.log(path.basename(f).slice(-34).padEnd(34), s.dur.toFixed(2), s.pk.toFixed(1).padStart(6), s.rms.toFixed(1).padStart(6), s.loud.toFixed(1).padStart(6), s.attack.toFixed(1).padStart(5) + 'ms', s.d20.toFixed(0).padStart(5), s.d40.toFixed(0).padStart(6), s.endDb.toFixed(0).padStart(5), String(s.shots).padStart(4), s.cen.toFixed(0).padStart(6), '|', s.band.map(b => b.toFixed(0).padStart(3)).join(' ')); }
}
