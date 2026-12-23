// Gölge's drawings (ArtRaw/scenes/cut/golge_sit.png, golge_happy.png, golge_sleep.png, transparent) -> Assets/Resources/Cats/,
// 256 px squares like the other cats: standing on the bottom edge, centred.   node golge.js
const fs = require('fs'), path = require('path');
let PNG; for (const p of ['pngjs', path.join(process.env.USERPROFILE || '', 'kk-tools-backup/kk-slicer/node_modules/pngjs')]) try { PNG = require(p).PNG; break; } catch (e) { }
const ROOT = path.resolve(__dirname, '../..'), N = 256, SUB = 6;
for (const pose of ['sit', 'happy', 'sleep']) {
  const s = PNG.sync.read(fs.readFileSync(path.join(ROOT, 'ArtRaw/scenes/cut/golge_' + pose + '.png'))), { width: w, height: h, data: d } = s;
  const side = Math.max(w, h), k = side / N, ox = (side - w) / 2, oy = side - h, o = new PNG({ width: N, height: N });
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
    const r = [0, 0, 0]; let al = 0;
    for (let v = 0; v < SUB; v++) for (let u = 0; u < SUB; u++) {
      const X = Math.floor((x + (u + .5) / SUB) * k - ox), Y = Math.floor((y + (v + .5) / SUB) * k - oy);
      if (X < 0 || Y < 0 || X >= w || Y >= h) continue;
      const i = (Y * w + X) * 4, q = d[i + 3] / 255; al += q; for (let c = 0; c < 3; c++) r[c] += d[i + c] * q;
    }
    const i = (y * N + x) * 4; if (al > 0) for (let c = 0; c < 3; c++) o.data[i + c] = Math.round(r[c] / al);
    o.data[i + 3] = Math.round(al / (SUB * SUB) * 255);
  }
  fs.writeFileSync(path.join(ROOT, 'Assets/Resources/Cats/golge_' + pose + '.png'), PNG.sync.write(o)); console.log('golge_' + pose + ' ok');
}
