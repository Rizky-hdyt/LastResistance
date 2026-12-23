// PNG kecil tanpa pustaka luar: baca (8-bit RGB/RGBA/palet/abu) dan tulis RGBA. Dipakai gambar.js.
const fs = require('fs'), zlib = require('zlib');
exports.read = f => {
  const b = fs.readFileSync(f); let p = 8, w, h, bd, ct, pal, trns; const idat = [];
  while (p < b.length) { const n = b.readUInt32BE(p), t = b.toString('latin1', p + 4, p + 8), d = b.subarray(p + 8, p + 8 + n);
    if (t === 'IHDR') { w = d.readUInt32BE(0); h = d.readUInt32BE(4); bd = d[8]; ct = d[9]; if (d[12]) throw 'interlaced'; }
    if (t === 'PLTE') pal = d; if (t === 'tRNS') trns = d; if (t === 'IDAT') idat.push(d); p += 12 + n; }
  const ch = { 0: 1, 2: 3, 3: 1, 4: 2, 6: 4 }[ct], bpp = Math.max(1, ch * bd >> 3), st = Math.ceil(w * ch * bd / 8), raw = zlib.inflateSync(Buffer.concat(idat));
  const o = Buffer.alloc(w * h * 4); let prev = Buffer.alloc(st);
  for (let y = 0; y < h; y++) { const f = raw[y * (st + 1)], l = Buffer.from(raw.subarray(y * (st + 1) + 1, (y + 1) * (st + 1)));
    for (let i = 0; i < st; i++) { const a = i >= bpp ? l[i - bpp] : 0, u = prev[i], c = i >= bpp ? prev[i - bpp] : 0; let v = 0;
      if (f === 1) v = a; else if (f === 2) v = u; else if (f === 3) v = (a + u) >> 1; else if (f === 4) { const q = a + u - c, pa = Math.abs(q - a), pb = Math.abs(q - u), pc = Math.abs(q - c); v = pa <= pb && pa <= pc ? a : pb <= pc ? u : c; }
      l[i] = l[i] + v & 255; }
    for (let x = 0; x < w; x++) { const k = (y * w + x) * 4; let r, g, bl, al = 255;
      if (ct === 3) { const ix = bd === 8 ? l[x] : l[x * bd >> 3] >> (8 - bd - (x * bd & 7)) & (1 << bd) - 1; r = pal[ix * 3]; g = pal[ix * 3 + 1]; bl = pal[ix * 3 + 2]; al = trns && ix < trns.length ? trns[ix] : 255; }
      else if (ct === 0) r = g = bl = l[x]; else if (ct === 4) { r = g = bl = l[x * 2]; al = l[x * 2 + 1]; }
      else { r = l[x * ch]; g = l[x * ch + 1]; bl = l[x * ch + 2]; if (ch === 4) al = l[x * 4 + 3]; }
      o[k] = r; o[k + 1] = g; o[k + 2] = bl; o[k + 3] = al; }
    prev = l; }
  return { w, h, d: o };
};
const T = new Int32Array(256).map((_, n) => { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xEDB88320 ^ c >>> 1 : c >>> 1; return c; });
const crc = b => { let c = -1; for (const x of b) c = T[(c ^ x) & 255] ^ c >>> 8; return (c ^ -1) >>> 0; };
exports.write = (f, im) => {
  const chunk = (t, d) => { const o = Buffer.alloc(12 + d.length); o.writeUInt32BE(d.length, 0); o.write(t, 4, 'latin1'); d.copy(o, 8); o.writeUInt32BE(crc(o.subarray(4, 8 + d.length)), 8 + d.length); return o; };
  const h = Buffer.alloc(13); h.writeUInt32BE(im.w, 0); h.writeUInt32BE(im.h, 4); h[8] = 8; h[9] = 6;
  const raw = Buffer.alloc((im.w * 4 + 1) * im.h); for (let y = 0; y < im.h; y++) im.d.copy(raw, y * (im.w * 4 + 1) + 1, y * im.w * 4, (y + 1) * im.w * 4);
  fs.writeFileSync(f, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', h), chunk('IDAT', zlib.deflateSync(raw, { level: 9 })), chunk('IEND', Buffer.alloc(0))]));
};
exports.make = (w, h) => ({ w, h, d: Buffer.alloc(w * h * 4) });
