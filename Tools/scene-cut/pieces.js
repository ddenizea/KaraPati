// Loose pieces and close-ups for the hands-on tasks, cut from our own scene pictures (Assets/Resources/Rooms).
// node Tools/scene-cut/pieces.js            run it after cut.js, it works on what cut.js wrote
// Prints every piece's place in scene units (centre 0,0, y up): TaskActions.cs needs those numbers.
const fs = require('fs'), path = require('path');
const { PNG } = require(path.join(process.env.USERPROFILE, 'kk-tools-backup/kk-slicer/node_modules/pngjs'));
const ROOMS = path.join(__dirname, '../../Assets/Resources/Rooms/'), ICONS = path.join(__dirname, '../../Assets/Resources/Icons/');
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
  const B = room('cellar', 'kavanoz', 0), A = room('cellar', 'kavanoz', 1);
  const jars = { jar1: [702, 155, 751, 216], jar2: [751, 155, 802, 216], jar3: [802, 155, 854, 216], jar4: [696, 262, 755, 324], jar5: [755, 262, 811, 324], jar6: [811, 262, 866, 324] };
  const al = {}; for (const k in jars) al[k] = changed(B, A, jars[k], 34);
  const flask = x => [{ r: [x - 14, 158.5, x + 13.5, 176] }, { r: [x - 16, 171, x + 16, 180] }, { e: [x, 198.5, 24.5, 18.5] }, { r: [x - 10, 178, x + 10, 190] }];
  piece('cellar_jar1', A, (x, y) => cover(flask(727.8), x, y));
  piece('cellar_jar3', A, (x, y) => cover(flask(827), x, y));
  piece('cellar_jar5', A, (x, y) => cover([{ r: [760, 264, 803, 283] }, [755.5, 285, 760, 280, 803, 280, 807.5, 285, 807.5, 319, 803, 323.5, 760, 323.5, 755.5, 319]], x, y));
  piece('cellar_jar2', A, (x, y) => cover(flask(777.5), x, y));
  piece('cellar_jar4', A, (x, y) => cover([{ r: [709, 264, 740, 279] }, { r: [713, 275, 736.5, 296] }, { e: [725.2, 307.5, 27.5, 17.5] }], x, y));
  piece('cellar_jar6', A, (x, y) => cover([{ r: [816, 272, 853.5, 287] }, { r: [813, 284, 857, 293] }, { e: [835.3, 307.5, 27, 17.5] }], x, y));
  // the shelves straight but still empty: where a jar stood the old wall is seen again
  const E = room('cellar', 'kavanoz', 1), any = (x, y) => Math.max(...Object.values(al).map(f => f(x, y)));
  const old = [[684, 230, 880, 208, 892, 214, 890, 262, 684, 280], { r: [800, 240, 850, 276] }, [684, 318, 878, 291, 892, 298, 890, 350, 684, 350]];
  const box = [690, 150, 870, 325], q0 = (245 * 1020 + 780) * 4, wall = [0, 1, 2].map(c => A.data[q0 + c]);
  for (let y = box[1]; y < box[3]; y++) for (let x = box[0]; x < box[2]; x++) { let jar = 0; for (let b = -4; b <= 4; b += 2) for (let a = -4; a <= 4; a += 2) if (y < 218 && y + b < 218 || y > 230) jar = Math.max(jar, any(x + a, y + b)); if (!jar || y > 213 && y < 230 || y > 320) continue;
    const i = (y * 1020 + x) * 4; for (let c = 0; c < 3; c++) E.data[i + c] = cover(old, x, y) > 0 ? wall[c] : B.data[i + c]; }
  const p = cuts('cellar').find(q => q.id === 'kavanoz'), cut = load(ROOMS + 'cellar_kavanoz.png'), px = Math.round(p.x + 510 - p.w / 2), py = Math.round(470 - p.y - p.h / 2);
  piece('cellar_shelves', E, (x, y) => x < px || y < py || x >= px + p.w || y >= py + p.h ? 0 : cut.data[((y - py) * cut.width + x - px) * 4 + 3] / 255);
}
{
  const A = room('cellar', 'ayna', 1), glass = { e: [422, 290, 40, 59] };
  const both = p => (x, y) => Math.min(cover([glass], x, y), cover([p], x, y));
  piece('cellar_shard1', A, both([370, 200, 441, 225, 436, 238, 433, 253, 424, 268, 433, 285, 405, 311, 394, 308, 380, 318, 370, 320]), [370, 220, 480, 360]);
  piece('cellar_shard2', A, both([441, 225, 480, 225, 480, 360, 400, 360, 407, 328, 405, 311, 433, 285, 424, 268, 433, 253, 436, 238]), [370, 220, 480, 360]);
  piece('cellar_shard3', A, both([370, 322, 394, 308, 405, 311, 407, 328, 400, 360, 370, 360]), [370, 220, 480, 360]);
}
{
  const B = room('cellar', 'zincir', 0);
  piece('cellar_chest', B, (x, y) => cover([[185, 590, 192, 581, 205, 577, 225, 577, 240, 578, 305, 574, 318, 575, 330, 580, 340, 590, 347, 610, 349, 625, 347, 640, 345, 662, 347, 680, 346, 692, 342, 699, 330, 706, 225, 712, 217, 709, 194, 692, 188, 684, 187, 645, 184, 630]], x, y));
}
// ---------------------------------------------------------------- garden
{
  const A = room('garden', 'b_korkuluk', 1);
  piece('garden_hat', A, (x, y) => cover([[388, 402, 393, 395, 407, 387, 417, 384, 427, 386, 440, 400, 454, 412, 470, 414, 484, 420, 487, 427, 483, 433, 469, 438, 464, 433, 461, 426, 445, 425, 429, 431, 414, 438, 405, 445, 402, 452, 394, 452, 388, 448, 389, 442, 395, 434, 404, 427, 407, 422, 408, 407, 397, 407]], x, y));
}
// ---------------------------------------------------------------- town
{
  const A = room('town', 'k_kopru', 1), deck = [150, 694, 170, 682, 185, 674, 200, 667.5, 222, 664, 236, 665, 248, 667.5, 262, 671, 276, 677, 288, 684, 299, 692, 299, 737, 288, 730, 268, 722, 248, 716.5, 226, 715, 200, 717, 180, 724, 164, 731, 150, 738];
  [[153, 201], [201, 250], [250, 298]].forEach(([a, b], i) => piece('town_plank' + (i + 1), A, (x, y) => Math.min(cover([deck], x, y), x >= a && x < b ? 1 : 0)));
}
{
  const A = room('town', 'k_tezgah', 1);
  piece('town_awning', A, (x, y) => cover([[763, 555, 900, 555, 935.5, 596, 939, 607, 934, 625, 920, 629, 905, 625, 876, 629, 853, 624, 830, 629, 808, 624, 788, 629, 765, 624, 745, 629, 728, 622, 724, 609, 728, 596]], x, y));
  piece('town_cloth', A, (x, y) => cover([[765, 694, 901, 694, 901, 736, 893, 735, 885, 738, 872, 740.5, 860, 738, 850, 734, 842, 738, 830, 741, 818, 738, 809, 734, 803, 737, 789, 740.5, 777, 738, 765, 735]], x, y));
  piece('town_pumpkin', A, (x, y) => cover([{ e: [778, 673.5, 28, 20.5] }, [771, 658, 772, 645, 776, 641, 785, 641, 788, 645, 787, 660]], x, y));
}
{ // the clock face close up: the hands are taken off with the face's own right-hand side turned round
  const A = room('town', 'k_saat', 1), cx = 513.2, cy = 331.8, F = blank(1020, 940); A.data.copy(F.data);
  const at = (x, y, c) => { const a = Math.floor(x), b = Math.floor(y), u = x - a, v = y - b, q = (X, Y) => A.data[(Y * 1020 + X) * 4 + c]; return (q(a, b) * (1 - u) + q(a + 1, b) * u) * (1 - v) + (q(a, b + 1) * (1 - u) + q(a + 1, b + 1) * u) * v; };
  const hand = [[cx - 9, 282, cx + 9, 282, cx + 9, 325, cx + 8, 340, cx - 8, 340, cx - 9, 325]];
  for (let y = 270; y < 345; y++) for (let x = 495; x < 530; x++) { const k = cover(hand, x, y); if (!k) continue; const dx = x + .5 - cx, dy = y + .5 - cy; const r = Math.hypot(dx, dy); let X = cx - dy, Y = cy + dx; if (r < 12) { X = cx + 24; Y = cy + 14; } for (let c = 0; c < 3; c++) F.data[(y * 1020 + x) * 4 + c] = at(X - .5, Y - .5, c) * k + F.data[(y * 1020 + x) * 4 + c] * (1 - k); }
  const crop = [cx - 53, cy - 53, 106, 106]; save('town_clock', round(big(F, crop, 460, 460), 224));
  const h = big(A, crop, 460, 460), f = big(F, crop, 460, 460), o = blank(84, 240);   // the pin sits 42 from the left, 200 from the top
  for (let y = 0; y < 240; y++) for (let x = 0; x < 84; x++) { const i = ((y + 30) * 460 + x + 188) * 4, j = (y * 84 + x) * 4; const d = f.data[i] + f.data[i + 1] - h.data[i] - h.data[i + 1]; for (let c = 0; c < 3; c++) o.data[j + c] = Math.min(h.data[i + c], [66, 22, 22][c]); o.data[j + 3] = y < 14 ? 0 : clamp((d - 60) / 200, 0, 1) * 255; }
  save('town_hand', o);
}
{ // the drained basin, seen a little more from above: only the rows of the hollow are stretched
  const B = room('town', 'k_cesme', 0), x0 = 399, w = 226, W = 1020, rate = y => 4.5 + 10.5 * Math.exp(-(((y - 661) / 9) ** 2)), rows = [];
  let v = 586; while (v < 757) { rows.push(v - .5); v += 1 / rate(v); }
  const o = big(B, [x0, 0, w, 1], W, rows.length, j => rows[j]); save('town_basin', o); console.log('town_basin', W, rows.length);
}
// ---------------------------------------------------------------- tower
{
  const A = room('ktower', 't_merdiven', 1);
  [[239, 511.5, 293.5, 535], [266, 541.5, 319.5, 565.5], [290.5, 571, 346.5, 595], [317, 602, 375, 627]].forEach((r, i) => { const c = 5, [a, b, d, e] = r; piece('ktower_step' + (i + 1), A, (x, y) => cover([[a + c, b, d - c, b, d, b + c, d, e - c, d - c, e, a + c, e, a, e - c, a, b + c]], x, y)); });
}
{ // the star map close up, with and without the cat
  const A = room('ktower', 't_harita', 1), crop = [264, 238, 134, 145], M = big(A, crop, 670, 725), E = blank(670, 725); M.data.copy(E.data);
  const gold = new Uint8Array(670 * 725);
  const sky = [140, 114, 522, 114, 550, 140, 550, 570, 522, 594, 145, 594, 112, 568, 112, 140], rim = [52, 28, 620, 28, 636, 50, 636, 660, 620, 682, 50, 682, 32, 660, 32, 50];
  for (let y = 80; y < 650; y++) for (let x = 75; x < 595; x++) { const i = (y * 670 + x) * 4; if (inside(sky, x, y) > 12 && M.data[i] + M.data[i + 1] > 150) for (let b = -7; b <= 7; b++) for (let a = -7; a <= 7; a++) if (inside(sky, x + a, y + b) > 4) gold[(y + b) * 670 + x + a] = 1; }
  const near = (x, y) => { let s = [0, 0, 0], n = 0; for (let r = 4; r < 60 && n < 40; r += 4) for (let a = 0; a < 16; a++) { const X = Math.round(x + Math.cos(a * .393) * r), Y = Math.round(y + Math.sin(a * .393) * r); if (inside(sky, X, Y) < 6 || gold[Y * 670 + X]) continue; const i = (Y * 670 + X) * 4; for (let c = 0; c < 3; c++) s[c] += M.data[i + c]; n++; } return s.map(v => v / n); };
  for (let y = 80; y < 650; y++) for (let x = 75; x < 595; x++) if (gold[y * 670 + x]) { const s = near(x, y); for (let c = 0; c < 3; c++) E.data[(y * 670 + x) * 4 + c] = s[c]; }
  for (const m of [M, E]) for (let y = 0; y < 725; y++) for (let x = 0; x < 670; x++) m.data[(y * 670 + x) * 4 + 3] = cover([rim], x, y) * 255;
  save('ktower_map', M); save('ktower_mapblank', E);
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
  const A = room('realm', 'd_kopru', 1), arch = [340, 503, 353, 498.5, 366, 495, 378, 491.5, 392, 489.5, 408, 488.5, 424, 489.5, 440, 492, 452, 495, 466, 499, 478, 504, 478, 567, 466, 561.5, 452, 557.5, 440, 555.5, 424, 553, 408, 552.5, 392, 553, 378, 555.5, 366, 558.5, 353, 563, 340, 568];
  [[351, 391], [391, 431], [431, 471]].forEach(([a, b], i) => piece('realm_crystal' + (i + 1), A, (x, y) => Math.min(cover([arch], x, y), x >= a && x < b ? 1 : 0)));
}
{
  const A = room('realm', 'd_ayna', 1), cutOf = (g, p) => (x, y) => Math.min(cover([{ e: [g[0], g[1], g[2] - 2, g[3] - 3] }], x, y), cover([p], x, y));
  piece('realm_shard1', A, cutOf([267, 120, 37, 53], [274, 81, 288, 60, 320, 60, 320, 180, 272, 180, 269, 157, 262, 139, 274, 111, 284, 103, 283, 93]), [200, 30, 330, 200]);
  piece('realm_shard2', A, cutOf([233, 343, 32, 43], [214, 312, 260, 280, 262, 330, 247, 342, 240, 355, 226, 353, 225, 336, 216, 329]), [180, 290, 280, 400]);
  piece('realm_shard3', A, cutOf([767, 183, 37, 53], [741, 145, 752, 172, 767, 177, 778, 204, 790, 197, 806, 184, 820, 120, 740, 110]), [700, 100, 830, 260]);
}
{
  const B = room('realm', 'd_yastik', 0), A = room('realm', 'd_yastik', 1); piece('realm_cushion', A, changed(B, A, [682, 590, 848, 654], 40), [682, 590, 848, 654]);
}
{
  const B = room('realm', 'd_yumak', 0), A = room('realm', 'd_yumak', 1); piece('realm_yarn', A, changed(B, A, [565, 710, 680, 790], 62), [565, 710, 680, 790]);
}
