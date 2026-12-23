// Loose pieces and close-ups for the hands-on tasks, cut from our own scene pictures (Assets/Resources/Rooms).
// node Tools/scene-cut/pieces.js            run it after cut.js, it works on what cut.js wrote
// Prints every piece's place in scene units (centre 0,0, y up): TaskActions.cs needs those numbers.
const fs = require('fs'), path = require('path');
const { PNG } = require(path.join(process.env.USERPROFILE, 'kk-tools-backup/kk-slicer/node_modules/pngjs'));
const ROOMS = path.join(__dirname, '../../Assets/Resources/Rooms/'), ICONS = path.join(__dirname, '../../Assets/Resources/Icons/');
const smooth = t => { t = Math.max(0, Math.min(1, t)); return t * t * (3 - 2 * t); };
const load = f => PNG.sync.read(fs.readFileSync(f)), clamp = (v, a, b) => v < a ? a : v > b ? b : v;
const blank = (w, h) => new PNG({ width: w, height: h });
const save = (name, p) => fs.writeFileSync(ROOMS + name + '.png', PNG.sync.write(p));

function over(o, s, x0, y0) {
  for (let y = 0; y < s.height; y++) for (let x = 0; x < s.width; x++) {
    const X = x + x0, Y = y + y0; if (X < 0 || Y < 0 || X >= o.width || Y >= o.height) continue;
    const j = (y * s.width + x) * 4, i = (Y * o.width + X) * 4, a = s.data[j + 3] / 255, b = o.data[i + 3] / 255, t = a + b * (1 - a);
    if (t > 0) for (let c = 0; c < 3; c++) o.data[i + c] = (s.data[j + c] * a + o.data[i + c] * b * (1 - a)) / t;
    o.data[i + 3] = t * 255;
  }
}
// the room as it looks before (add 0) or after (add 1) a task
const cuts = n => JSON.parse(fs.readFileSync(ROOMS + n + '_cuts.json', 'utf8')).patches;
function room(n, id, add) {
  const b = load(ROOMS + n + '_bg.png'), list = cuts(n), k = list.findIndex(p => p.id === id) + add;
  for (const p of list.slice(0, k)) over(b, load(`${ROOMS}${n}_${p.id}.png`), Math.round(p.x + 510 - p.w / 2), Math.round(470 - p.y - p.h / 2));
  return b;
}
// distance to the edge of a shape, positive inside: [x0,y0,x1,y1,...] polygon, {e:[cx,cy,rx,ry]}, {r:[x0,y0,x1,y1]}
function inside(s, x, y) {
  if (s.e) { const [a, b, c, d] = s.e, k = Math.hypot((x - a) / c, (y - b) / d); return (1 - k) * Math.min(c, d); }
  const p = s.r ? [s.r[0], s.r[1], s.r[2], s.r[1], s.r[2], s.r[3], s.r[0], s.r[3]] : s; let d = 1e9, odd = false;
  for (let i = 0, j = p.length - 2; i < p.length; j = i, i += 2) {
    const ax = p[j], ay = p[j + 1], bx = p[i], by = p[i + 1], dx = bx - ax, dy = by - ay, t = clamp(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy || 1), 0, 1);
    d = Math.min(d, Math.hypot(x - ax - t * dx, y - ay - t * dy)); if (ay > y !== by > y && x < (bx - ax) * (y - ay) / (by - ay) + ax) odd = !odd;
  }
  return odd ? d : -d;
}
const cover = (shapes, x, y) => shapes.reduce((m, s) => Math.max(m, clamp(inside(s, x + .5, y + .5) / 1.4 + .5, 0, 1)), 0);
// what is new in the after picture inside a box: the difference, closed, filled, the biggest part
function changed(B, A, [x0, y0, x1, y1], thr = 26) {
  const w = x1 - x0, h = y1 - y0; let m = new Uint8Array(w * h);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const i = ((y + y0) * B.width + x + x0) * 4; m[y * w + x] = Math.max(...[0, 1, 2].map(c => Math.abs(B.data[i + c] - A.data[i + c]))) > thr ? 1 : 0; }
  const grow = (s, v, r) => s.map((q, i) => { if (q === v) return q; const x = i % w, y = i / w | 0; for (let b = -r; b <= r; b++) for (let a = -r; a <= r; a++) { const X = x + a, Y = y + b; if (a * a + b * b <= r * r && X >= 0 && Y >= 0 && X < w && Y < h && s[Y * w + X] === v) return v; } return q; });
  m = grow(grow(m, 1, 2), 0, 2);   // close small gaps
  const parts = v => { const id = new Int32Array(w * h).fill(-1), out = []; for (let i = 0; i < w * h; i++) { if (m[i] !== v || id[i] >= 0) continue; const st = [i], l = []; let edge = false; id[i] = out.length; while (st.length) { const q = st.pop(), x = q % w, y = q / w | 0; l.push(q); if (!x || !y || x === w - 1 || y === h - 1) edge = true; for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { const X = x + a, Y = y + b, n = Y * w + X; if (X >= 0 && Y >= 0 && X < w && Y < h && m[n] === v && id[n] < 0) { id[n] = out.length; st.push(n); } } } out.push({ l, edge }); } return out; };
  for (const p of parts(0)) if (!p.edge) for (const i of p.l) m[i] = 1;
  m = grow(grow(m, 0, 3), 1, 3);     // and lose thin threads
  const most = parts(1).sort((a, b) => b.l.length - a.l.length)[0]; m.fill(0); for (const i of most.l) m[i] = 1;
  return (x, y) => { let s = 0; for (let b = -1; b <= 1; b++) for (let a = -1; a <= 1; a++) { const X = x - x0 + a, Y = y - y0 + b; if (X >= 0 && Y >= 0 && X < w && Y < h) s += m[Y * w + X]; } return clamp((s / 9 - .3) / .5, 0, 1); };
}
function piece(name, A, al, box = [0, 0, A.width, A.height]) {
  let x0 = 1e9, y0 = 1e9, x1 = -1, y1 = -1;
  for (let y = box[1]; y < box[3]; y++) for (let x = box[0]; x < box[2]; x++) if (al(x, y) > .02) { x0 = Math.min(x0, x); x1 = Math.max(x1, x + 1); y0 = Math.min(y0, y); y1 = Math.max(y1, y + 1); }
  const o = blank(x1 - x0, y1 - y0);
  for (let y = y0; y < y1; y++) for (let x = x0; x < x1; x++) { const i = (y * A.width + x) * 4, j = ((y - y0) * o.width + x - x0) * 4; for (let c = 0; c < 3; c++) o.data[j + c] = A.data[i + c]; o.data[j + 3] = al(x, y) * A.data[i + 3]; }
  save(name, o); console.log(`${name}: ${(x0 + x1) / 2 - 510}, ${470 - (y0 + y1) / 2}  size ${o.width}, ${o.height}`);
}
// bigger, with the soft edges of the enlargement drawn tight again; ky(y) may stretch some rows more than others
function big(s, [x, y, w, h], W, H, rowOf) {
  const cu = t => { t = Math.abs(t); return t < 1 ? 1 - 2.5 * t * t + 1.5 * t * t * t : t < 2 ? 2 - 4 * t + 2.5 * t * t - .5 * t * t * t : 0; };
  const g = (X, Y, c) => s.data[(clamp(Y, 0, s.height - 1) * s.width + clamp(X, 0, s.width - 1)) * 4 + c], o = blank(W, H);
  for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) {
    const u = x + (i + .5) * w / W - .5, v = rowOf ? rowOf(j) : y + (j + .5) * h / H - .5, a = Math.floor(u), b = Math.floor(v);
    for (let c = 0; c < 4; c++) { let t = 0; for (let q = -1; q < 3; q++) for (let p = -1; p < 3; p++) t += g(a + p, b + q, c) * cu(u - a - p) * cu(v - b - q); o.data[(j * W + i) * 4 + c] = clamp(t, 0, 255); }
  }
  const z = soft(o, Math.max(1, Math.round(W / w * .7)), 1);
  for (let i = 0; i < W * H * 4; i++) if (i % 4 < 3) o.data[i] = clamp(o.data[i] * 2.1 - z.data[i] * 1.1, 0, 255);
  return o;
}
function soft(s, r, times) {
  let cur = s; const W = s.width, H = s.height;
  for (let n = 0; n < times * 2; n++) {
    const o = blank(W, H), hz = n % 2 === 0;
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const t = [0, 0, 0, 0]; let m = 0; for (let k = -r; k <= r; k++) { const X = hz ? x + k : x, Y = hz ? y : y + k; if (X < 0 || Y < 0 || X >= W || Y >= H) continue; const i = (Y * W + X) * 4; for (let c = 0; c < 4; c++) t[c] += cur.data[i + c]; m++; } for (let c = 0; c < 4; c++) o.data[(y * W + x) * 4 + c] = t[c] / m; }
    cur = o;
  }
  return cur;
}
const round = (o, r) => { for (let y = 0; y < o.height; y++) for (let x = 0; x < o.width; x++) o.data[(y * o.width + x) * 4 + 3] *= clamp(r - Math.hypot(x + .5 - o.width / 2, y + .5 - o.height / 2), 0, 1); return o; };

// ---------------------------------------------------------------- cellar
{
  const A = room('cellar', 'kavanoz', 1);
  const flask = x => [{ r: [x - 14, 158.5, x + 13.5, 176] }, { r: [x - 16, 171, x + 16, 180] }, { e: [x, 198.5, 24.5, 18.5] }, { r: [x - 10, 178, x + 10, 190] }];
  piece('cellar_jar1', A, (x, y) => cover(flask(727.8), x, y));
  piece('cellar_jar3', A, (x, y) => cover(flask(827), x, y));
  piece('cellar_jar5', A, (x, y) => cover([{ r: [760, 264, 803, 283] }, [755.5, 285, 760, 280, 803, 280, 807.5, 285, 807.5, 319, 803, 323.5, 760, 323.5, 755.5, 319]], x, y));
  piece('cellar_jar2', A, (x, y) => cover(flask(777.5), x, y));
  piece('cellar_jar4', A, (x, y) => cover([{ r: [709, 264, 740, 279] }, { r: [713, 275, 736.5, 296] }, { e: [725.2, 307.5, 27.5, 17.5] }], x, y));
  piece('cellar_jar6', A, (x, y) => cover([{ r: [816, 272, 853.5, 287] }, { r: [813, 284, 857, 293] }, { e: [835.3, 307.5, 27, 17.5] }], x, y));
}
{
  const A = room('cellar', 'ayna', 1), glass = { e: [422, 290, 40, 59] };
  const both = p => (x, y) => Math.min(cover([glass], x, y), cover([p], x, y));
  piece('cellar_shard1', A, both([370, 200, 441, 225, 436, 238, 433, 253, 424, 268, 433, 285, 405, 311, 394, 308, 380, 318, 370, 320]), [370, 220, 480, 360]);
  piece('cellar_shard2', A, both([441, 225, 480, 225, 480, 360, 400, 360, 407, 328, 405, 311, 433, 285, 424, 268, 433, 253, 436, 238]), [370, 220, 480, 360]);
  piece('cellar_shard3', A, both([370, 322, 394, 308, 405, 311, 407, 328, 400, 360, 370, 360]), [370, 220, 480, 360]);
}
// ---------------------------------------------------------------- town
{
  const A = room('town', 'k_tezgah', 1);
  piece('town_awning', A, (x, y) => cover([[763, 555, 900, 555, 935.5, 596, 939, 607, 934, 625, 920, 629, 905, 625, 876, 629, 853, 624, 830, 629, 808, 624, 788, 629, 765, 624, 745, 629, 728, 622, 724, 609, 728, 596]], x, y));
  piece('town_cloth', A, (x, y) => cover([[765, 694, 901, 694, 901, 736, 893, 735, 885, 738, 872, 740.5, 860, 738, 850, 734, 842, 738, 830, 741, 818, 738, 809, 734, 803, 737, 789, 740.5, 777, 738, 765, 735]], x, y));
  piece('town_pumpkin', A, (x, y) => cover([{ e: [778, 673.5, 28, 20.5] }, [771, 658, 772, 645, 776, 641, 785, 641, 788, 645, 787, 660]], x, y));
}
// ---------------------------------------------------------------- tower
{
  const A = room('ktower', 't_merdiven', 1);
  [[239, 511.5, 293.5, 535], [266, 541.5, 319.5, 565.5], [290.5, 571, 346.5, 595], [317, 602, 375, 627]].forEach((r, i) => { const c = 5, [a, b, d, e] = r; piece('ktower_step' + (i + 1), A, (x, y) => cover([[a + c, b, d - c, b, d, b + c, d, e - c, d - c, e, a + c, e, a, e - c, a, b + c]], x, y)); });
}
{ // what the telescope shows: the moon, and in it the cage with the witch
  const G = load(ROOMS + 'garden_bg.png'), R = load(ROOMS + 'realm_bg.png'), N = 480, o = blank(N, N), sky = (100 * 1020 + 400) * 4;
  for (let i = 0; i < N * N; i++) { for (let c = 0; c < 3; c++) o.data[i * 4 + c] = G.data[sky + c]; o.data[i * 4 + 3] = 255; }
  const moon = load(ICONS + 'full_moon.png'), m = big(moon, [0, 0, moon.width, moon.height], 590, 590); over(o, m, -55, -55);   // it fills the whole view
  const C = blank(1020, 940); R.data.copy(C.data);
  const dome = [[437, 180, 441, 150, 452, 125, 470, 109, 495, 100, 497, 84, 505, 71, 514, 69, 524, 71, 532, 84, 533, 98, 555, 107, 573, 124, 585, 148, 590, 180, 593, 186, 590, 212, 597, 232, 597, 258, 589, 264, 589, 306, 580, 314, 555, 318, 514, 319, 470, 318, 446, 314, 439, 306, 439, 195, 434, 186]];
  for (let y = 60; y < 325; y++) for (let x = 425; x < 605; x++) { const i = (y * 1020 + x) * 4, k = (Math.min(y, 262) * 1020 + 428) * 4, d = Math.hypot(...[0, 1, 2].map(c => R.data[i + c] - R.data[k + c])); const dark = y > 268 && R.data[i + 2] > 150 && R.data[i] < 160 && R.data[i + 1] < 90; C.data[i + 3] = Math.min(cover(dome, x, y), dark ? 0 : clamp((d - 22) / 26, 0, 1)) * 255; }
  over(o, big(C, [425, 62, 180, 262], 220, 320), 130, 85);
  save('ktower_view', round(o, 238)); save('ktower_viewblur', round(soft(o, 13, 3), 238));
}
// ---------------------------------------------------------------- realm
{
  const A = room('realm', 'd_ayna', 1), cutOf = (g, p) => (x, y) => Math.min(cover([{ e: [g[0], g[1], g[2] - 2, g[3] - 3] }], x, y), cover([p], x, y));
  piece('realm_shard1', A, cutOf([267, 120, 37, 53], [274, 81, 288, 60, 320, 60, 320, 180, 272, 180, 269, 157, 262, 139, 274, 111, 284, 103, 283, 93]), [200, 30, 330, 200]);
  piece('realm_shard2', A, cutOf([233, 343, 32, 43], [214, 312, 260, 280, 262, 330, 247, 342, 240, 355, 226, 353, 225, 336, 216, 329]), [180, 290, 280, 400]);
  piece('realm_shard3', A, cutOf([767, 183, 37, 53], [741, 145, 752, 172, 767, 177, 778, 204, 790, 197, 806, 184, 820, 120, 740, 110]), [700, 100, 830, 260]);
}
{
  const B = room('realm', 'd_yumak', 0), A = room('realm', 'd_yumak', 1); piece('realm_yarn', A, changed(B, A, [565, 710, 680, 790], 62), [565, 710, 680, 790]);
}
// ================================================================ chapters 7-9
// smaller, every new pixel the mean of what lies under it (colour times alpha, so clear pixels add no dark rim)
function fit(s, W, H, crop = [0, 0, s.width, s.height]) {
  const o = blank(W, H), kx = crop[2] / W, ky = crop[3] / H, N = Math.max(2, Math.ceil(Math.max(kx, ky) * 2));
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const v = [0, 0, 0]; let al = 0;
    for (let b = 0; b < N; b++) for (let a = 0; a < N; a++) {
      const X = Math.floor(crop[0] + (x + (a + .5) / N) * kx), Y = Math.floor(crop[1] + (y + (b + .5) / N) * ky); if (X < 0 || Y < 0 || X >= s.width || Y >= s.height) continue;
      const i = (Y * s.width + X) * 4, q = s.data[i + 3] / 255; al += q; for (let c = 0; c < 3; c++) v[c] += s.data[i + c] * q;
    }
    const j = (y * W + x) * 4; if (al > 0) for (let c = 0; c < 3; c++) o.data[j + c] = Math.round(v[c] / al); o.data[j + 3] = Math.round(al / (N * N) * 255);
  }
  return o;
}
const RAW = path.join(__dirname, '../../ArtRaw/scenes/'), FOLK = path.join(__dirname, '../../Assets/Resources/Customers/');
const put = (dir, name, p) => fs.writeFileSync(dir + name + '.png', PNG.sync.write(p));
const tall = (s, h) => fit(s, Math.round(s.width * h / s.height), h), wide = (s, w) => fit(s, w, Math.round(s.height * w / s.width));
// points read off a picture enlarged z times whose corner is (x0, y0)
const at = (x0, y0, z, p) => p.map((v, i) => v / z + (i % 2 ? y0 : x0));
// ---------------------------------------------------------------- harbour
{
  const B = room('harbor', 'l_tabela', 0), A = room('harbor', 'l_tabela', 1);
  const arrow = at(100, 370, 4, [88, 190, 104, 168, 374, 167, 377, 146, 400, 136, 418, 145, 552, 262, 562, 280, 552, 300, 422, 417, 398, 428, 374, 413, 371, 404, 104, 404, 88, 382]);
  const old = at(100, 370, 4, [78, 232, 138, 136, 170, 122, 264, 122, 304, 158, 444, 296, 468, 330, 456, 534, 430, 548, 256, 498, 186, 414, 84, 282]);
  piece('harbor_sign', A, (x, y) => cover([arrow], x, y));
  // the post without a board: from whichever picture shows it there, the rest runs on from above and below
  const P = blank(1020, 940), free = new Uint8Array(1020 * 940), box = [112, 390, 250, 515];
  for (let y = 380; y < 525; y++) for (let x = 105; x < 260; x++) {
    const i = (y * 1020 + x) * 4, s = inside(old, x + .5, y + .5) < -2 ? B : inside(arrow, x + .5, y + .5) < -2 ? A : null; if (!s) continue;
    free[y * 1020 + x] = 1; for (let c = 0; c < 4; c++) P.data[i + c] = s.data[i + c];
  }
  for (let x = 105; x < 260; x++) for (let y = 381; y < 524; y++) {
    if (free[y * 1020 + x]) continue; let a = y, b = y; while (!free[a * 1020 + x]) a--; while (!free[b * 1020 + x]) b++;
    for (let c = 0; c < 4; c++) P.data[(y * 1020 + x) * 4 + c] = P.data[(a * 1020 + x) * 4 + c] + (P.data[(b * 1020 + x) * 4 + c] - P.data[(a * 1020 + x) * 4 + c]) * (y - a) / (b - a);
  }
  piece('harbor_post', P, (x, y) => clamp(inside({ r: box }, x + .5, y + .5) / 4, 0, 1), box);
}
{ // the things for the boat: basket and lantern are drawings of their own, the cushion is in the artist's cut
  const C = load(RAW + 'cut/ch7_l_tekne.png'), k = 1020 / 1180;
  put(ROOMS, 'harbor_basket', wide(load(RAW + 'parts/potion_basket.png'), 136)); put(ROOMS, 'harbor_lantern', wide(load(RAW + 'parts/hand_lantern.png'), 64));
  for (const [n, x0, x1] of [['basket', 800, 886], ['lantern', 886, 940], ['cushion', 980, 1080]]) {
    let a = 1e9, b = -1, c = 1e9, d = -1;
    for (let y = 860; y < 960; y++) for (let x = x0; x < x1; x++) if (C.data[(y * C.width + x) * 4 + 3] > 8) { a = Math.min(a, x); b = Math.max(b, x + 1); c = Math.min(c, y); d = Math.max(d, y + 1); }
    if (n === 'cushion') put(ROOMS, 'harbor_cushion', fit(C, b - a, d - c, [a, c, b - a, d - c]));
    console.log(`harbor_${n}: ${((a + b) / 2 * k - 510).toFixed(1)}, ${(470 - ((c + d) / 2 - 98) * k).toFixed(1)}  size ${((b - a) * k).toFixed(1)}, ${((d - c) * k).toFixed(1)}`);
  }
}
// ---------------------------------------------------------------- wreck
{
  piece('wreck_patch', room('wreck', 'y_yelken', 1), (x, y) => cover([at(860, 600, 4, [66, 245, 68, 230, 90, 226, 86, 205, 94, 188, 130, 170, 128, 145, 139, 130, 157, 130, 168, 146, 172, 160, 224, 140, 226, 110, 235, 96, 250, 94, 264, 108, 266, 122, 300, 116, 320, 129, 338, 139, 346, 158, 332, 176, 344, 224, 362, 231, 366, 250, 353, 264, 340, 264, 332, 290, 328, 331, 303, 336, 290, 320, 240, 336, 236, 365, 218, 372, 203, 361, 194, 348, 144, 362, 142, 381, 124, 388, 111, 377, 103, 348, 87, 337, 82, 322, 96, 306, 90, 271])], x, y));
}
piece('wreck_page', room('wreck', 'y_defter', 1), (x, y) => cover([at(220, 330, 4, [250, 178, 300, 148, 390, 140, 420, 160, 512, 318, 430, 312, 330, 336])], x, y));
piece('wreck_chest', room('wreck', 'y_sandik', 0), (x, y) => cover([at(480, 395, 4, [32, 130, 45, 90, 75, 58, 120, 46, 490, 34, 545, 60, 590, 110, 606, 150, 612, 180, 608, 470, 590, 478, 230, 500, 172, 508, 34, 412])], x, y));
// light has no edge: the ray gets soft sides and loses itself towards its end
function faded(p) {
  for (let x = 0; x < p.width; x++) {
    let a = -1, b = -1; for (let y = 0; y < p.height; y++) if (p.data[(y * p.width + x) * 4 + 3] > 100) { if (a < 0) a = y; b = y + 1; } if (a < 0) continue;
    const far = 1 - smooth((x / p.width - .35) / .65);
    for (let y = 0; y < p.height; y++) { const side = 1 - Math.abs((y + .5 - (a + b) / 2) / ((b - a) / 2)); p.data[(y * p.width + x) * 4 + 3] *= far * smooth(side / .4); }
  }
  return p;
}
// ---------------------------------------------------------------- the two rooms to search, the people, the clues
{
  const k = 1020 / 1254, top = 90, crop = [0, top, 1254, 940 / k], R = f => load(RAW + 'find/' + f + '.png');
  put(ROOMS, 'post_office', fit(R('post_office'), 1020, 940, crop)); put(ROOMS, 'feri_room', fit(R('feri_room'), 1020, 940, crop));
  const all = () => 1;
  for (const f of ['drawer', 'parcel']) { const p = fit(R('post_' + f + '_front'), 1020, 940, crop); piece('post_' + f, p, (x, y) => p.data[(y * 1020 + x) * 4 + 3] > 4 ? 1 : 0); }
  for (const [f, x, y, w] of [['letter_moon', 590, 940, 190], ['letter_shell', 1015, 772, 170], ['letter_soot', 215, 1150, 180], ['lens', 592, 332, 110], ['wick', 725, 752, 110], ['oil', 655, 1200, 120]]) {
    const s = R(f), h = w * s.height / s.width; put(ROOMS, 'find_' + f, wide(s, 168)); console.log(`find_${f}: ${(x * k - 510).toFixed(1)}, ${(470 - (y - top - h / 2) * k).toFixed(1)}  size ${(w * k).toFixed(1)}, ${(h * k).toFixed(1)}`);
  }
  for (const f of ['feri_sad', 'feri_happy', 'crew_1', 'crew_2']) put(FOLK, f, tall(load(RAW + 'char/' + f + '.png'), 256));
  put(ROOMS, 'light_beam', faded(fit(load(RAW + 'parts/light_beam.png'), 1020, 404))); put(ROOMS, 'letter_witch', wide(load(RAW + 'parts/letter_star.png'), 256));
  for (const f of fs.readdirSync(RAW + 'clue')) fs.copyFileSync(RAW + 'clue/' + f, ICONS + f);
}
// ---------------------------------------------------------------- the end of chapter 9: everybody together in front of the lighthouse
{
  const crop = [129, 104, 1053, 971], S = fit(load(RAW + 'reunion_shadows.png'), 1020, 940, crop), a = (x, y) => S.data[(y * 1020 + x) * 4 + 3] > 0 ? 1 : 0;
  put(ROOMS, 'reunion_bg', fit(load(RAW + 'reunion_bg.png'), 1020, 940, crop)); put(ROOMS, 'reunion_pair', wide(load(RAW + 'reunion_pair.png'), 512));
  piece('reunion_shadow1', S, a, [120, 800, 288, 900]); piece('reunion_shadow2', S, a, [288, 800, 524, 900]); piece('reunion_shadow3', S, a, [524, 800, 740, 900]);
}
// ---------------------------------------------------------------- the shop: drawings that took the place of the first ones
{
  const PROPS = RAW + 'props/';
  // specks of the magenta ground are left along the outlines; wood and rug have no such colour, so they take the colour of the clean pixel next to them
  const clean = p => {
    const src = Buffer.from(p.data), w = p.width, bad = i => src[i + 3] > 0 && Math.min(src[i], src[i + 2]) - src[i + 1] > 14 && src[i + 2] > src[i] * 0.45;
    for (let y = 0; y < p.height; y++) for (let x = 0; x < w; x++) {
      const i = (y * w + x) * 4; if (!bad(i)) continue;
      let best = -1, far = 1e9;
      for (let v = -5; v <= 5; v++) for (let u = -5; u <= 5; u++) {
        const X = x + u, Y = y + v, j = (Y * w + X) * 4;
        if (X >= 0 && Y >= 0 && X < w && Y < p.height && src[j + 3] > 200 && !bad(j) && u * u + v * v < far) { far = u * u + v * v; best = j; }
      }
      if (best < 0) p.data[i + 3] = 0; else for (let c = 0; c < 3; c++) p.data[i + c] = src[best + c];
    }
    return p;
  };
  for (const n of ['shop_shelf', 'shop_rug', 'shop_counter']) save(n, clean(load(PROPS + n + '_oneri.png')));
  // the crystal ball stands where the old one stood in its 256 px square
  const b = tall(load(PROPS + 'w_kure_oneri.png'), 238), o = blank(256, 256); over(o, b, Math.round(128 - b.width / 2), 9); put(ICONS, 'witem_w_kure', o);
}
// ---------------------------------------------------------------- small drawings of chapters 2-5 (ArtRaw/scenes/props), as they are or a bit smaller
{
  const PROPS = RAW + 'props/', take = f => load(PROPS + f + '.png');
  for (const [name, file] of [['firefly'], ['garden_valve'], ['cellar_chestclosed', 'chest_closed'], ['cellar_chain', 'chest_chain'], ['note_bottle'], ['cellar_lock'],
    ['town_clock', 'town_clock_big'], ['town_hour', 'town_hand_hour_big'], ['town_minute', 'town_hand_minute_big'], ['town_basin', 'town_basin_big'],
    ['garden_valveplate', 'garden_valve_plate'], ['garden_hat'], ['bubble'], ['cellar_shelfwall', 'cellar_shelf_wall'], ['cellar_shelftop', 'cellar_shelf_top'], ['cellar_shelfbottom', 'cellar_shelf_bottom'],
    ['town_plank1'], ['town_plank2'], ['town_plank3'], ['realm_crystal1'], ['realm_crystal2'], ['realm_crystal3'], ['realm_cushion'], ['harbor_letter1'], ['harbor_letter2'], ['harbor_letter3'],
    ['harbor_boat'], ['harbor_boatempty'], ['harbor_boatfront'], ['harbor_boatrings'], ['lighthouse_step'], ['lighthouse_photo'], ['wreck_needle', 'wreck_compass_needle'],
    ['garden_eyes']]) save(name, take(file || name));
  save('wreck_compass', fit(take('wreck_compass_case'), 516, 560)); save('wreck_view', round(fit(take('wreck_view'), 480, 480), 238)); save('wreck_viewempty', round(fit(take('wreck_view_empty'), 480, 480), 238));
  for (const n of ['ktower_map', 'ktower_mapblank']) save(n, fit(take(n + '_big'), 700, 756));   // sides that can be divided by four compress well
}
// ---------------------------------------------------------------- the loose bridge pieces' places: light inside, a dashed line around, and all of it behind the broken ends (over them only the line, thin)
{
  const Z = 3, old = {   // colours that belong to the bridge as it stands
    town: (r, g, b) => r > 150 && g > 70 && g < 165 && b < 85, realm: (r, g, b) => g > 125 && b > 150 && r < 215 };
  for (const [scene, name, list] of [
    ['town', 'town_plank', [[-293.1, -220.9, 49.7, 63.4], [-250.3, -223.4, 49.7, 67.7], [-207.4, -242.3, 49.7, 74.6]]],
    ['realm', 'realm_crystal', [[-119.8, -52, 43.7, 73.9], [-83.3, -52, 43.7, 73.9], [-46.8, -59.2, 43.7, 81.1]]]]) {
    const B = load(ROOMS + scene + '_bg.png'), W = B.width;
    const bridge = new Uint8Array(W * B.height).map((_, i) => old[scene](B.data[i * 4], B.data[i * 4 + 1], B.data[i * 4 + 2]) ? 1 : 0);
    const taken = (X, Y) => { for (let v = -4; v <= 4; v++) for (let u = -4; u <= 4; u++) if (u * u + v * v <= 18 && bridge[(Y + v) * W + X + u]) return 1; return 0; };
    list.forEach(([x, y, w, h], n) => {
      const P = Math.round(w * Z / 4) * 4, Q = Math.round(h * Z / 4) * 4, s = fit(load(`${ROOMS}${name}${n + 1}.png`), P, Q), o = blank(P, Q), IN = 2.2 * Z, D = 7 * Z;
      const solid = (i, j) => i >= 0 && j >= 0 && i < P && j < Q && s.data[(j * P + i) * 4 + 3] > 128;
      const free = (i, j) => { const X = x + 510 - w / 2 + (i + .5) / Z - .5, Y = 470 - y - h / 2 + (j + .5) / Z - .5, a = Math.floor(X), b = Math.floor(Y), u = X - a, v = Y - b;
        return 1 - (taken(a, b) * (1 - u) + taken(a + 1, b) * u) * (1 - v) - (taken(a, b + 1) * (1 - u) + taken(a + 1, b + 1) * u) * v; };
      for (let j = 0; j < Q; j++) for (let i = 0; i < P; i++) {
        if (!solid(i, j)) continue;
        let near = 1e9; for (let v = -9; v <= 9; v++) for (let u = -9; u <= 9; u++) if (!solid(i + u, j + v)) near = Math.min(near, Math.hypot(u, v));
        const turn = Math.atan2((j - Q / 2) / Q, (i - P / 2) / P) / (2 * Math.PI) + .5, dash = (turn * Math.round((P + Q) * 2 / (2 * D))) % 1 < .6;
        const line = dash ? clamp(IN + 1 - near, 0, 1) : 0, k = (j * P + i) * 4;
        o.data[k] = 255; o.data[k + 1] = 244; o.data[k + 2] = 214; o.data[k + 3] = 255 * Math.max(.34 * smooth(clamp(free(i, j) * 1.6 - .3, 0, 1)), line * (.6 + .4 * clamp(free(i, j), 0, 1))) * clamp(near, 0, 1);
      }
      save(`${name}${n + 1}_slot`, o);
    });
  }
}
// ================================================================ chapters 10-12
{
  const PROPS = RAW + 'props/', take = f => load(PROPS + f + '.png'), R = f => load(RAW + 'find/' + f + '.png'), k = 1020 / 1254;
  // library
  save('library_desk', take('library_desk_front'));
  for (const n of ['library_book_moon', 'library_book_star', 'library_book_leaf', 'library_map_1', 'library_map_2', 'library_map_3']) save(n, wide(take(n), 100));
  for (const n of ['library_dial_ring', 'library_dial_disc']) save(n, take(n));
  // the page seen close up, 860 units high; the wiped line comes in as a strip of its own
  const page = f => load(RAW + 'page/page_' + f + '.png');
  for (const f of ['joined', 'sewn']) save('page_' + f, fit(page(f), 860, 860));
  for (const f of ['torn', 'sewn', 'clean']) save('page_small_' + f, fit(page(f), 160, 160));
  save('page_line', fit(page('clean'), 680, 104, [130, 724, 992, 152])); save('page_stitch', take('../page/page_stitch'));
  // the two rooms to search. "keep" is the part of the drawing that must be seen
  const cuts = (name, top, fronts, items) => {
    const crop = [0, top, 1254, 940 / k], all = f => fit(R(f), 1020, 940, crop);
    put(ROOMS, name, all(name));
    for (const f of fronts) { const p = all(f + '_front'); piece('find_' + f, p, (x, y) => p.data[(y * 1020 + x) * 4 + 3] > 4 ? 1 : 0); }
    for (const [f, x, y, w] of items) {
      const s = R(f), h = w * s.height / s.width; put(ROOMS, 'find_' + f, s.width > s.height ? wide(s, 200) : tall(s, 200));
      console.log(`find_${f}: ${(x * k - 510).toFixed(1)}, ${(470 - (y - top) * k).toFixed(1)}  size ${(w * k).toFixed(1)}, ${(h * k).toFixed(1)}`);
    }
  };
  cuts('spark_corner', 98, ['spark_cushion', 'spark_box', 'spark_book'], [['page_frog', 669, 960, 108], ['page_crown', 986, 830, 96], ['page_clock', 480, 609, 98]]);
  cuts('cloakroom', 47, ['cloak_pocket', 'cloak_hook'], [['cloak_invitation', 226, 616, 74], ['cloak_shoe', 650, 1130, 150], ['cloak_key', 1101, 508, 88]]);
  // pond
  for (const n of ['chubby', 'tall', 'spotted']) for (const m of ['closed', 'open']) put(ROOMS, `pond_frog_${n}_${m}`, tall(load(`${RAW}char/pondfrog_${n}_${m}.png`), n === 'tall' ? 240 : 180));
  save('pond_cauldron', fit(take('pond_cauldron_top'), 820, 692)); save('pond_ladle', fit(take('pond_ladle'), 120, 400));
  // ballroom
  save('ballroom_key', wide(take('ballroom_winding_key'), 220)); save('ballroom_crown', wide(take('ballroom_crown'), 200));
  for (const n of ['ballroom_glass_1', 'ballroom_glass_2', 'ballroom_glass_3', 'ballroom_pendulum']) save(n, take(n));
  const box = load(RAW + 'cut/ch12_clock_empty.png'), E = fit(box, 1020, 940, [0, 30, 1254, 940 / k]); piece('ballroom_clockbox', E, (x, y) => E.data[(y * 1020 + x) * 4 + 3] > 4 ? 1 : 0);
  // the three candles, read off the picture in which they already stand in the chandelier
  const mid = load(RAW + 'ch12_mid.png'), shape = [9.5, 38, 12, 32, 18, 29, 33, 28.5, 33, 23, 35.5, 17, 40, 17, 41, 20, 40, 29, 52, 28.5, 60, 31, 64, 37, 64, 51, 60, 56, 59, 57, 59, 78, 57, 81, 40, 82.5, 20, 81.5, 13, 79, 12.5, 55, 9, 51];
  [[472, 65.5], [591, 54.5], [708, 61.5]].forEach(([x0, h], i) => {
    const p = shape.map((v, j) => j % 2 ? 302.5 - (82.5 - v) * h / 65.5 : v + x0), o = blank(56, Math.round(h) + 2), top = Math.round(302.5 - h) - 1;
    for (let y = 0; y < o.height; y++) for (let x = 0; x < 56; x++) { const X = x + x0 + 9, Y = y + top, q = (Y * mid.width + X) * 4, j = (y * 56 + x) * 4; for (let c = 0; c < 3; c++) o.data[j + c] = mid.data[q + c]; o.data[j + 3] = 255 * cover([p], X, Y); }
    save('ballroom_candle' + (i + 1), o); console.log(`ballroom_candle${i + 1}: ${((x0 + 37) * k - 510).toFixed(1)}, ${(470 - (top + o.height / 2 - 30) * k).toFixed(1)}  size ${(56 * k).toFixed(1)}, ${(o.height * k).toFixed(1)}`);
  });
  // the shop's fire and bubbles, and the outside of the tower
  for (const n of ['shop_fire_1', 'shop_fire_2', 'shop_fire_3']) save(n, fit(take(n), 240, 212));
  save('shop_firestones', wide(take('shop_firestones'), 420)); save('shop_bubble', wide(take('shop_bubble'), 96));
  // the roof's tip is flat, 30 pixels wide; drawn to a point, the pole of star and flag covers it
  const roof = take('tower_roof'); for (let y = 0; y < 24; y++) for (let x = 0; x < roof.width; x++) roof.data[(y * roof.width + x) * 4 + 3] *= clamp(7 + y * 1.3 - Math.abs(x + .5 - 550) + .5, 0, 1);
  save('tower_roof', roof); save('tower_rooftop', take('tower_rooftop')); save('tower_flags', fit(take('tower_flags'), 868, 224));
}
