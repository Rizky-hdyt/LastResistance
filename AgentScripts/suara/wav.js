// WAV kecil tanpa pustaka luar: baca PCM 8/16/24/32-bit dan float (mono-kan), tulis PCM 16-bit mono. Dipakai bentuk.js dan ukur.js.
const fs = require('fs');
exports.read = f => {
  const b = fs.readFileSync(f); if (b.toString('latin1', 0, 4) !== 'RIFF') throw new Error('bukan WAV: ' + f);
  let p = 12, fmt, d; while (p + 8 <= b.length) { const id = b.toString('latin1', p, p + 4), n = b.readUInt32LE(p + 4);
    if (id === 'fmt ') fmt = b.subarray(p + 8, p + 8 + n); if (id === 'data') { d = b.subarray(p + 8, Math.min(b.length, p + 8 + n)); break; } p += 8 + n + (n & 1); }
  let tag = fmt.readUInt16LE(0); const ch = fmt.readUInt16LE(2), sr = fmt.readUInt32LE(4), bits = fmt.readUInt16LE(14), by = bits >> 3;
  if (tag === 0xFFFE) tag = fmt.readUInt16LE(24);
  const n = Math.floor(d.length / (by * ch)), x = new Float32Array(n);
  const get = tag === 3 ? (bits === 64 ? o => d.readDoubleLE(o) : o => d.readFloatLE(o)) : bits === 8 ? o => (d[o] - 128) / 128 : bits === 16 ? o => d.readInt16LE(o) / 32768 : bits === 24 ? o => d.readIntLE(o, 3) / 8388608 : o => d.readInt32LE(o) / 2147483648;
  for (let i = 0; i < n; i++) { let s = 0; for (let c = 0; c < ch; c++) s += get((i * ch + c) * by); x[i] = s / ch; }
  return { x, sr, ch, bits };
};
exports.write = (f, x, sr = 44100) => {
  const o = Buffer.alloc(44 + x.length * 2); o.write('RIFF', 0, 'latin1'); o.writeUInt32LE(36 + x.length * 2, 4); o.write('WAVEfmt ', 8, 'latin1'); o.writeUInt32LE(16, 16);
  o.writeUInt16LE(1, 20); o.writeUInt16LE(1, 22); o.writeUInt32LE(sr, 24); o.writeUInt32LE(sr * 2, 28); o.writeUInt16LE(2, 32); o.writeUInt16LE(16, 34); o.write('data', 36, 'latin1'); o.writeUInt32LE(x.length * 2, 40);
  for (let i = 0; i < x.length; i++) o.writeInt16LE(Math.max(-32768, Math.min(32767, Math.round(x[i] * 32767))), 44 + i * 2);
  fs.writeFileSync(f, o);
};
