// The 7 of Sour Gummy has an upright stem and reads like a 1 ("70/70" looked like "10/10"). This gives it a slanted leg:
// the points under the top bar are moved to the left, the further down the more; nothing else in the font changes.
// The font is under the SIL Open Font License without a reserved name, so a changed copy may keep it (see SourGummy-OFL.txt).
//   node Tools/font_seven.js <original folder>      reads SourGummy-Bold.ttf and SourGummy-Medium.ttf there, writes Assets/Resources/Fonts
const fs = require('fs'), path = require('path');
const OUT = path.join(__dirname, '../Assets/Resources/Fonts/'), SLANT = 0.36;

function change(file, out) {
  const b = fs.readFileSync(file), n = b.readUInt16BE(4), tables = [];
  for (let i = 0; i < n; i++) { const o = 12 + i * 16, off = b.readUInt32BE(o + 8); tables.push({ tag: b.toString('latin1', o, o + 4), data: Buffer.from(b.subarray(off, off + b.readUInt32BE(o + 12))) }); }
  const T = tag => tables.find(t => t.tag === tag);
  const long = T('head').data.readInt16BE(50) === 1, count = T('maxp').data.readUInt16BE(4), loca = [];
  for (let i = 0; i <= count; i++) loca.push(long ? T('loca').data.readUInt32BE(i * 4) : T('loca').data.readUInt16BE(i * 2) * 2);

  // which glyph is "7": the format 4 part of cmap
  const cm = T('cmap').data; let seven = 0;
  for (let i = 0; i < cm.readUInt16BE(2) && !seven; i++) {
    const o = cm.readUInt32BE(8 + i * 8); if (cm.readUInt16BE(o) !== 4) continue;
    const sc = cm.readUInt16BE(o + 6) / 2;
    for (let s = 0; s < sc; s++) {
      const end = cm.readUInt16BE(o + 14 + s * 2), start = cm.readUInt16BE(o + 16 + sc * 2 + s * 2), delta = cm.readUInt16BE(o + 16 + sc * 4 + s * 2), ro = o + 16 + sc * 6 + s * 2, r = cm.readUInt16BE(ro);
      if (start <= 55 && 55 <= end) { seven = ((r ? cm.readUInt16BE(ro + r + (55 - start) * 2) : 55) + delta) & 65535; break; }
    }
  }
  const glyf = T('glyf').data, d = glyf.subarray(loca[seven], loca[seven + 1]), rings = d.readInt16BE(0);
  let p = 10; const ends = []; for (let i = 0; i < rings; i++, p += 2) ends.push(d.readUInt16BE(p));
  p += 2 + d.readUInt16BE(p);
  const N = ends[rings - 1] + 1, flags = [], X = [], Y = [];
  while (flags.length < N) { const f = d[p++]; flags.push(f); if (f & 8) for (let r = d[p++]; r > 0; r--) flags.push(f); }
  const read = (to, short, same) => { let v = 0; for (const f of flags) { if (f & short) { const q = d[p++]; v += f & same ? q : -q; } else if (!(f & same)) { v += d.readInt16BE(p); p += 2; } to.push(v); } };
  read(X, 2, 16); read(Y, 4, 32);

  const bar = Math.max(...Y) - 118;   // the under side of the top bar
  for (let i = 0; i < N; i++) if (Y[i] < bar) X[i] = Math.round(X[i] - (bar - Y[i]) * SLANT);
  const mid = (Math.max(...X) + Math.min(...X)) / 2, hh = T('hhea').data.readUInt16BE(34), hm = T('hmtx').data, wide = hm.readUInt16BE(Math.min(seven, hh - 1) * 4);
  const shift = Math.round(wide / 2 - mid); for (let i = 0; i < N; i++) X[i] += shift;

  const g = Buffer.alloc(10 + rings * 2 + 2 + N * 5); let q = 10;
  g.writeInt16BE(rings, 0); g.writeInt16BE(Math.min(...X), 2); g.writeInt16BE(Math.min(...Y), 4); g.writeInt16BE(Math.max(...X), 6); g.writeInt16BE(Math.max(...Y), 8);
  for (const e of ends) { g.writeUInt16BE(e, q); q += 2; } q += 2;   // no hinting for this one
  for (const f of flags) g[q++] = f & 1;
  for (const V of [X, Y]) { let v = 0; for (const c of V) { g.writeInt16BE(c - v, q); q += 2; v = c; } }
  hm.writeInt16BE(Math.min(...X), seven * 4 + 2);

  const parts = [], places = []; let at = 0;
  for (let i = 0; i < count; i++) { let s = i === seven ? g : glyf.subarray(loca[i], loca[i + 1]); if (s.length % 4) s = Buffer.concat([s, Buffer.alloc(4 - s.length % 4)]); places.push(at); parts.push(s); at += s.length; }
  places.push(at); T('glyf').data = Buffer.concat(parts);
  const L = Buffer.alloc((count + 1) * 4); places.forEach((v, i) => L.writeUInt32BE(v, i * 4)); T('loca').data = L; T('head').data.writeInt16BE(1, 50);

  const sum = s => { let t = 0; const pad = Buffer.concat([s, Buffer.alloc((4 - s.length % 4) % 4)]); for (let i = 0; i < pad.length; i += 4) t = (t + pad.readUInt32BE(i)) >>> 0; return t; };
  T('head').data.writeUInt32BE(0, 8);
  const dir = Buffer.alloc(12 + n * 16); b.copy(dir, 0, 0, 12); let off = dir.length; const body = [];
  tables.forEach((t, i) => { const o = 12 + i * 16; dir.write(t.tag, o, 'latin1'); dir.writeUInt32BE(sum(t.data), o + 4); dir.writeUInt32BE(off, o + 8); dir.writeUInt32BE(t.data.length, o + 12); const s = Buffer.concat([t.data, Buffer.alloc((4 - t.data.length % 4) % 4)]); t.at = off; body.push(s); off += s.length; });
  const all = Buffer.concat([dir, ...body]); all.writeUInt32BE((0xB1B0AFBA - sum(all)) >>> 0, T('head').at + 8);
  fs.writeFileSync(out, all); console.log(path.basename(out), 'glyph', seven, 'width', wide, 'x', Math.min(...X), Math.max(...X));
}
for (const f of ['SourGummy-Bold.ttf', 'SourGummy-Medium.ttf']) change(path.join(process.argv[2], f), OUT + f);
