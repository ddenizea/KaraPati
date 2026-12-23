// Cuts the story scenes (chapters 2-12) out of their before / after drawings.
//
//   node cut.js <scene|all> [--preview <folder>] [--dry] [--force]
//
// Reads  <scene>.json next to this file and ArtRaw/scenes/chN_before.png + chN_after.png.
// Writes Assets/Resources/Rooms/<scene>_bg.png        the before picture, cropped to the scene card
//        Assets/Resources/Rooms/<scene>_<task>.png    what a finished task changes, with soft edges
//        Assets/Resources/Rooms/<scene>_cuts.json     where every piece goes (scene units, centre 0,0, y up)
// --preview also writes <scene>_preview.png (every step of the chapter) and <scene>_diff.png; --dry writes only those.
// A pair that does not match outside the task shapes is not written (one of the two is an older version) unless --force.
//
// All config coordinates are pixels of the raw drawing. A shape is [x0,y0,x1,y1] (box), {"e":[cx,cy,rx,ry]} (ellipse)
// or {"p":[x,y, x,y, ...]} (polygon). The soft edge always lies INSIDE a shape, so a patch never leaks out of it.
// A ready cut from the artist (ArtRaw/scenes/cut/chN_<task>.png, same canvas, transparent) wins over the task's shape;
// the shapes are for tasks without one. "at" is the point of the object where the game bursts its stars.
// "own" prefers the shape over a ready cut; "move" [dx, dy] of a shape says how much further the after picture shows the thing.
// "erase" lists shapes where a patch lets the picture below through (also in a ready cut).
// Tasks are finished in a fixed order: a later patch may cover an earlier task's object, never the other way round.
const fs = require('fs'), path = require('path');
let PNG;
for (const p of ['pngjs', path.join(process.env.USERPROFILE || '', 'kk-tools-backup/kk-slicer/node_modules/pngjs')])
  try { PNG = require(p).PNG; break; } catch (e) { }
if (!PNG) { console.error('pngjs not found'); process.exit(1); }

const ROOT = path.resolve(__dirname, '../..'), OUT = path.join(ROOT, 'Assets/Resources/Rooms');
const SW = 1020, SH = 940;   // scene card in units; the pictures are written one pixel per unit
const args = process.argv.slice(2), dry = args.includes('--dry');
const pi = args.indexOf('--preview'), prevDir = pi >= 0 ? args[pi + 1] : null;
const RAW = path.join(ROOT, 'ArtRaw/scenes');
const which = args[0] === 'all' ? ['cellar', 'garden', 'town', 'ktower', 'realm', 'harbor', 'wreck', 'lighthouse', 'library', 'pond', 'ballroom'] : [args[0]];

const clamp = (v, a, b) => v < a ? a : v > b ? b : v;
const smooth = t => { t = clamp(t, 0, 1); return t * t * (3 - 2 * t); };

function load(file) {
  const p = PNG.sync.read(fs.readFileSync(file)), n = p.width * p.height, d = new Float32Array(n * 3);
  for (let i = 0; i < n; i++) for (let c = 0; c < 3; c++) d[i * 3 + c] = p.data[i * 4 + c];
  return { w: p.width, h: p.height, d };
}

// ---------- shapes ----------
function toPoly(s) {
  if (Array.isArray(s)) return [[s[0], s[1]], [s[2], s[1]], [s[2], s[3]], [s[0], s[3]]];
  if (s.e) { const o = []; for (let i = 0; i < 64; i++) { const a = i / 64 * Math.PI * 2; o.push([s.e[0] + Math.cos(a) * s.e[2], s.e[1] + Math.sin(a) * s.e[3]]); } return o; }
  const o = []; for (let i = 0; i < s.p.length; i += 2) o.push([s.p[i], s.p[i + 1]]); return o;
}
function inside(P, x, y) {   // signed distance, positive inside
  let d = 1e9, w = false;
  for (let i = 0, j = P.length - 1; i < P.length; j = i++) {
    const [ax, ay] = P[i], [bx, by] = P[j], ex = bx - ax, ey = by - ay;
    const t = clamp(((x - ax) * ex + (y - ay) * ey) / (ex * ex + ey * ey || 1), 0, 1);
    d = Math.min(d, Math.hypot(ax + ex * t - x, ay + ey * t - y));
    if ((ay > y) !== (by > y) && x < (bx - ax) * (y - ay) / (by - ay) + ax) w = !w;
  }
  return w ? d : -d;
}
function mask(w, h, shapes, minus, feather) {
  const m = new Float32Array(w * h);
  const each = (s, f) => {
    const P = toPoly(s), pad = 40, xs = P.map(p => p[0]), ys = P.map(p => p[1]);
    for (let y = Math.max(0, Math.floor(Math.min(...ys)) - pad); y < Math.min(h, Math.max(...ys) + pad); y++)
      for (let x = Math.max(0, Math.floor(Math.min(...xs)) - pad); x < Math.min(w, Math.max(...xs) + pad); x++) f(y * w + x, inside(P, x + .5, y + .5));
  };
  for (const s of shapes) { const fe = s.f || feather; each(s, (i, d) => { if (d > 0) m[i] = Math.max(m[i], smooth(d / fe)); }); }
  for (const s of minus || []) { const fe = s.f || feather; each(s, (i, d) => { m[i] *= d >= 0 ? 0 : smooth(-d / fe); }); }
  return m;
}

// ---------- making the two drawings match ----------
function sample(img, x, y, c) {
  x = clamp(x, 0, img.w - 1.001); y = clamp(y, 0, img.h - 1.001);
  const x0 = x | 0, y0 = y | 0, fx = x - x0, fy = y - y0, i = (y0 * img.w + x0) * 3 + c, d = img.d, r = img.w * 3;
  return (d[i] * (1 - fx) + d[i + 3] * fx) * (1 - fy) + (d[i + r] * (1 - fx) + d[i + r + 3] * fx) * fy;
}
function score(B, A, free, dx, dy) {
  let s = 0, n = 0;
  for (let y = 12; y < B.h - 12; y += 3) for (let x = 12; x < B.w - 12; x += 3) {
    const i = y * B.w + x; if (!free[i]) continue;
    s += Math.min(40, Math.abs(B.d[i * 3 + 1] - sample(A, x + dx, y + dy, 1))); n++;
  }
  return s / n;
}
function align(B, A, free) {
  let best = [0, 0, score(B, A, free, 0, 0)];
  const zero = best[2];
  for (const step of [3, 1, .5, .25]) for (let again = true; again;) {
    again = false;
    for (const [sx, sy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
      const x = best[0] + sx * step, y = best[1] + sy * step; if (Math.abs(x) > 12 || Math.abs(y) > 12) continue;
      const s = score(B, A, free, x, y); if (s < best[2] - 1e-4) { best = [x, y, s]; again = true; break; }
    }
  }
  return { dx: best[0], dy: best[1], before: zero, after: best[2] };
}
function shift(A, dx, dy) {
  if (!dx && !dy) return A;
  const o = new Float32Array(A.d.length);
  for (let y = 0; y < A.h; y++) for (let x = 0; x < A.w; x++) for (let c = 0; c < 3; c++) o[(y * A.w + x) * 3 + c] = sample(A, x + dx, y + dy, c);
  return { w: A.w, h: A.h, d: o };
}
// colour: a small affine colour change learned from everything no task touches (ridge: stays close to "no change")
function fitColour(B, A, free) {
  const M = [0, 1, 2, 3].map(() => [0, 0, 0, 0]), R = [0, 1, 2].map(() => [0, 0, 0, 0]); let n = 0;
  for (let i = 0; i < free.length; i += 7) {
    if (!free[i]) continue;
    const a = [A.d[i * 3] / 255, A.d[i * 3 + 1] / 255, A.d[i * 3 + 2] / 255, 1], b = [B.d[i * 3] / 255, B.d[i * 3 + 1] / 255, B.d[i * 3 + 2] / 255];
    if (Math.abs(a[0] - b[0]) + Math.abs(a[1] - b[1]) + Math.abs(a[2] - b[2]) > .35) continue;   // a shifted line, not a tint
    n++; for (let r = 0; r < 4; r++) { for (let c = 0; c < 4; c++) M[r][c] += a[r] * a[c]; for (let k = 0; k < 3; k++) R[k][r] += a[r] * (b[k] - a[k]); }
  }
  const ridge = n * .004; for (let r = 0; r < 3; r++) M[r][r] += ridge;
  const solve = v => { const m = M.map((r, i) => [...r, v[i]]);
    for (let i = 0; i < 4; i++) { let p = i; for (let r = i; r < 4; r++) if (Math.abs(m[r][i]) > Math.abs(m[p][i])) p = r;[m[i], m[p]] = [m[p], m[i]];
      for (let r = 0; r < 4; r++) if (r !== i) { const f = m[r][i] / m[i][i]; for (let c = i; c < 5; c++) m[r][c] -= f * m[i][c]; } }
    return m.map((r, i) => r[4] / r[i]); };
  return R.map(solve);
}
function recolour(A, K) {
  const o = new Float32Array(A.d.length);
  for (let i = 0; i < o.length; i += 3) { const a = [A.d[i] / 255, A.d[i + 1] / 255, A.d[i + 2] / 255];
    for (let c = 0; c < 3; c++) o[i + c] = clamp(A.d[i + c] + 255 * (K[c][0] * a[0] + K[c][1] * a[1] + K[c][2] * a[2] + K[c][3]), 0, 255); }
  return { w: A.w, h: A.h, d: o };
}
// what is left after that varies slowly over the picture (one corner a little warmer...): a blurred difference map
function residual(B, A, free) {
  const G = 24, gw = Math.ceil(B.w / G) + 1, gh = Math.ceil(B.h / G) + 1, S = new Float32Array(gw * gh * 3), N = new Float32Array(gw * gh);
  for (let y = 0; y < B.h; y += 2) for (let x = 0; x < B.w; x += 2) {
    const i = y * B.w + x; if (!free[i]) continue;
    const d = [0, 1, 2].map(c => B.d[i * 3 + c] - A.d[i * 3 + c]); if (Math.abs(d[0]) + Math.abs(d[1]) + Math.abs(d[2]) > 45) continue;
    const g = Math.round(y / G) * gw + Math.round(x / G); N[g]++; for (let c = 0; c < 3; c++) S[g * 3 + c] += d[c];
  }
  const F = new Float32Array(gw * gh * 3), R = 4;
  for (let y = 0; y < gh; y++) for (let x = 0; x < gw; x++) {
    let n = 30, s = [0, 0, 0];
    for (let v = Math.max(0, y - R); v <= Math.min(gh - 1, y + R); v++) for (let u = Math.max(0, x - R); u <= Math.min(gw - 1, x + R); u++) {
      const w = Math.exp(-((u - x) ** 2 + (v - y) ** 2) / 5), g = v * gw + u; n += N[g] * w; for (let c = 0; c < 3; c++) s[c] += S[g * 3 + c] * w; }
    for (let c = 0; c < 3; c++) F[(y * gw + x) * 3 + c] = s[c] / n;
  }
  const f = { w: gw, h: gh, d: F }, o = new Float32Array(A.d.length);
  for (let y = 0; y < A.h; y++) for (let x = 0; x < A.w; x++) for (let c = 0; c < 3; c++) { const i = (y * A.w + x) * 3 + c; o[i] = clamp(A.d[i] + sample(f, x / G, y / G, c), 0, 255); }
  return { w: A.w, h: A.h, d: o };
}

// ---------- output ----------
const mirror = (i, n) => i < 0 ? -1 - i : i >= n ? 2 * n - 1 - i : i;   // past the edge the drawing goes on mirrored
const lz = x => { x = Math.abs(x); if (x < 1e-6) return 1; if (x >= 3) return 0; const p = Math.PI * x; return 3 * Math.sin(p) * Math.sin(p / 3) / (p * p); };
function resize(d, w, h, ch, crop) {   // Lanczos, crop = [x, y, w, h] -> SW x SH
  const pass = (src, sw, sh, n, off, len) => { const k = len / n, f = Math.max(1, k), o = new Float32Array(n * sh * ch);
    for (let x = 0; x < n; x++) { const c = off + (x + .5) * k - .5, a = Math.ceil(c - 3 * f), b = Math.floor(c + 3 * f), W = []; let s = 0;
      for (let i = a; i <= b; i++) { const v = lz((i - c) / f); W.push(v); s += v; }
      for (let y = 0; y < sh; y++) for (let q = 0; q < ch; q++) { let v = 0; for (let i = a; i <= b; i++) v += src[(y * sw + mirror(i, sw)) * ch + q] * W[i - a]; o[(y * n + x) * ch + q] = v / s; } }
    return o; };
  const flip = (s, w, h) => { const o = new Float32Array(s.length); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) for (let q = 0; q < ch; q++) o[(x * h + y) * ch + q] = s[(y * w + x) * ch + q]; return o; };
  let r = pass(d, w, h, SW, crop[0], crop[2]); r = flip(r, SW, h); r = pass(r, h, SW, SH, crop[1], crop[3]); return flip(r, SH, SW);
}
function save(file, w, h, px) { const p = new PNG({ width: w, height: h }); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const c = px(x, y), i = (y * w + x) * 4; for (let k = 0; k < 4; k++) p.data[i + k] = clamp(Math.round(c[k]), 0, 255); } fs.writeFileSync(file, PNG.sync.write(p)); }

function cut(name) {
  const cfg = JSON.parse(fs.readFileSync(path.join(__dirname, name + '.json'), 'utf8'));
  const fb = path.join(RAW, cfg.raw + '_before.png'), fa = path.join(RAW, cfg.raw + '_after.png');
  if (!fs.existsSync(fb) || !fs.existsSync(fa)) { console.log(`${name}: ${cfg.raw} pictures missing, skipped`); return; }
  const B = load(fb); let A = load(fa); const { w, h } = B, ids = Object.keys(cfg.tasks);
  if (A.w !== w || A.h !== h) { console.log(`WARNING ${name}: before and after have different sizes`); return; }
  const cw = cfg.crop.w, ch = cw * SH / SW, crop = [cfg.crop.x, cfg.crop.y, cw, ch];
  if (!cfg.crop.mirror && (crop[0] < 0 || crop[1] < 0 || crop[0] + cw > w || crop[1] + ch > h)) console.log(`WARNING ${name}: the crop leaves the picture`);

  const M = {}, free = new Uint8Array(w * h).fill(1);
  for (const id of ids) { const t = cfg.tasks[id]; M[id] = mask(w, h, t.in, t.not, t.feather || cfg.feather || 10); for (let i = 0; i < free.length; i++) if (M[id][i] > 0) free[i] = 0; }

  const a = align(B, A, free); A = shift(A, a.dx, a.dy);
  console.log(`${name}: shift ${a.dx},${a.dy} px, difference outside the tasks ${a.before.toFixed(2)} -> ${a.after.toFixed(2)}`);
  if (Math.hypot(a.dx, a.dy) > 4) console.log(`WARNING ${name}: the after picture is shifted a lot`);
  A = residual(B, recolour(A, fitColour(B, A, free)), free);
  let far = 0, sum = 0, n = 0; const off = new Float32Array(w * h);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const i = y * w + x, d = (Math.abs(B.d[i * 3] - A.d[i * 3]) + Math.abs(B.d[i * 3 + 1] - A.d[i * 3 + 1]) + Math.abs(B.d[i * 3 + 2] - A.d[i * 3 + 2])) / 3; off[i] = d;
    if (free[i] && x > crop[0] && x < crop[0] + cw && y > crop[1] && y < crop[1] + ch) { n++; sum += d; if (d > 30) far++; } }
  console.log(`  after colour matching ${(sum / n).toFixed(2)}, ${(far / n * 100).toFixed(2)}% of the untouched picture still differs`);
  const bad = sum / n > 7 || far / n > .06, write = !dry && (!bad || args.includes('--force'));
  if (bad) console.log(`WARNING ${name}: the pictures do not match outside the task boxes${write ? '' : ', nothing written'}; look at the preview`);

  const k = SW / cw, ux = x => (x - crop[0]) * k - SW / 2, uy = y => SH / 2 - (y - crop[1]) * k, r1 = v => Math.round(v * 10) / 10;
  const base = resize(B.d, w, h, 3, crop), pieces = []; let done = 0; const info = { patches: [], spots: [] };
  for (const id of ids) {
    const t = cfg.tasks[id], ready = path.join(RAW, 'cut', cfg.raw + '_' + id + '.png');
    let rgb, al;
    if (!t.own && fs.existsSync(ready)) {
      const p = PNG.sync.read(fs.readFileSync(ready)), pm = new Float32Array(w * h * 4);   // colour times alpha, so clear pixels add no dark rim
      if (p.width !== w || p.height !== h) throw new Error(ready + ' has another size than the scene');
      for (let i = 0; i < w * h; i++) { const q = p.data[i * 4 + 3] / 255; for (let c = 0; c < 3; c++) pm[i * 4 + c] = p.data[i * 4 + c] * q; pm[i * 4 + 3] = q; }
      const o = resize(pm, w, h, 4, crop); rgb = new Float32Array(SW * SH * 3); al = new Float32Array(SW * SH);
      for (let i = 0; i < SW * SH; i++) { const q = o[i * 4 + 3]; al[i] = clamp(q, 0, 1); if (q > .002) for (let c = 0; c < 3; c++) rgb[i * 3 + c] = clamp(o[i * 4 + c] / q, 0, 255); }
      done++;
    } else {
      let src = A.d;
      for (const s of t.in) if (s.move) {
        if (src === A.d) src = A.d.slice();
        const P = toPoly(s), xs = P.map(p => p[0]), ys = P.map(p => p[1]);
        for (let y = Math.floor(Math.min(...ys)) - 9; y < Math.max(...ys) + 9; y++) for (let x = Math.floor(Math.min(...xs)) - 9; x < Math.max(...xs) + 9; x++)
          for (let c = 0; c < 3; c++) src[(y * w + x) * 3 + c] = sample(A, x + s.move[0], y + s.move[1], c);
      }
      rgb = resize(src, w, h, 3, crop); al = resize(M[id], w, h, 1, crop); }
    if (t.erase) { const e = resize(mask(w, h, t.erase, null, 9), w, h, 1, crop); for (let i = 0; i < SW * SH; i++) al[i] *= 1 - clamp(e[i], 0, 1); }
    let x0 = SW, y0 = SH, x1 = -1, y1 = -1;
    for (let y = 0; y < SH; y++) for (let x = 0; x < SW; x++) if (al[y * SW + x] > .004) { x0 = Math.min(x0, x); x1 = Math.max(x1, x); y0 = Math.min(y0, y); y1 = Math.max(y1, y); }
    x1++; y1++;
    pieces.push({ id, rgb, al });
    const at = t.at || (() => { const P = toPoly(t.in[0]); return [(Math.min(...P.map(p => p[0])) + Math.max(...P.map(p => p[0]))) / 2, (Math.min(...P.map(p => p[1])) + Math.max(...P.map(p => p[1]))) / 2]; })();
    info.patches.push({ id, x: (x0 + x1) / 2 - SW / 2, y: SH / 2 - (y0 + y1) / 2, w: x1 - x0, h: y1 - y0, tx: r1(ux(at[0])), ty: r1(uy(at[1])) });
    if (write) save(path.join(OUT, `${name}_${id}.png`), x1 - x0, y1 - y0, (x, y) => { const i = (y + y0) * SW + x + x0; if (al[i] < .002) return [0, 0, 0, 0]; return [rgb[i * 3], rgb[i * 3 + 1], rgb[i * 3 + 2], al[i] * 255]; });
  }
  console.log(`  ${done} of ${ids.length} tasks from ready cuts`);
  for (const s of cfg.spots || []) info.spots.push({ id: s[0], x: r1(ux(s[1])), y: r1(uy(s[2])), w: r1((s[3] || 0) * k), h: r1((s[4] || s[3] || 0) * k) });
  if (write) {
    save(path.join(OUT, name + '_bg.png'), SW, SH, (x, y) => { const i = (y * SW + x) * 3; return [base[i], base[i + 1], base[i + 2], 255]; });
    const line = o => '    ' + JSON.stringify(o);
    fs.writeFileSync(path.join(OUT, name + '_cuts.json'), `{\n  "patches": [\n${info.patches.map(line).join(',\n')}\n  ],\n  "spots": [\n${info.spots.map(line).join(',\n')}\n  ]\n}\n`);
  }
  if (prevDir) {
    const st = [new Float32Array(base)];
    for (const p of pieces) { const s = new Float32Array(st[st.length - 1]); for (let i = 0; i < SW * SH; i++) { const q = clamp(p.al[i], 0, 1); for (let c = 0; c < 3; c++) s[i * 3 + c] += (p.rgb[i * 3 + c] - s[i * 3 + c]) * q; } st.push(s); }
    // round buttons as seen on the home screen
    const btn = [[100, 76], [100, 200], [100, 324], [100, 448], [100, 572], [920, 76], [920, 200], [920, 324], [920, 448]];
    const put = (file, list, cols, f) => save(path.join(prevDir, file), cols * SW / f, Math.ceil(list.length / cols) * SH / f, (x, y) => {
      const c = Math.floor(x / (SW / f)), r = Math.floor(y / (SH / f)), s = st[list[r * cols + c]]; if (!s) return [0, 0, 0, 255];
      const X = (x - c * SW / f) * f, Y = (y - r * SH / f) * f, o = [0, 0, 0, 255]; for (let q = 0; q < 3; q++) { for (let v = 0; v < f; v++) for (let u = 0; u < f; u++) o[q] += s[((Y + v) * SW + X + u) * 3 + q]; o[q] /= f * f; }
      if (btn.some(b => Math.abs(Math.hypot(X - b[0], Y - b[1]) - 52) < 2)) return [255, 255, 255, 255];
      return o; });
    put(name + '_steps.png', st.map((_, i) => i), 3, 2);
    for (const [q, i] of [['start', 0], ['half', 4], ['done', 8]]) put(`${name}_${q}.png`, [Math.min(i, st.length - 1)], 1, 1);
    save(path.join(prevDir, name + '_diff.png'), w, h, (x, y) => { const i = y * w + x, v = Math.min(255, off[i] * 5); return [v, free[i] ? v : 90, free[i] ? v : v * .3, 255]; });
  }
}
for (const n of which) cut(n);
