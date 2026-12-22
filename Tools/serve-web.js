// Serves Builds/Web for a browser test. Only this computer by default; "--lan" also lets phones on the same Wi-Fi in.
//   node Tools/serve-web.js [--lan] [port]
const http = require('http'), fs = require('fs'), path = require('path'), zlib = require('zlib'), os = require('os');
const root = path.resolve(__dirname, '../Builds/Web');
const lan = process.argv.includes('--lan');
const port = Number(process.argv.find(a => /^\d+$/.test(a))) || 8080;
const types = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript', '.wasm': 'application/wasm', '.data': 'application/octet-stream', '.json': 'application/json' };
const cache = new Map();

http.createServer((req, res) => {
  let file;
  try { file = path.join(root, decodeURIComponent(req.url.split('?')[0])); } catch { res.writeHead(400).end(); return; }
  if (file.endsWith(path.sep) || file === root) file = path.join(root, 'index.html');
  if (req.method !== 'GET' || !file.startsWith(root + path.sep) || !fs.existsSync(file) || !fs.statSync(file).isFile()) {
    res.writeHead(404).end();
    return;
  }
  const key = file + fs.statSync(file).mtimeMs;
  if (!cache.has(key)) cache.set(key, zlib.gzipSync(fs.readFileSync(file), { level: 6 }));
  res.writeHead(200, { 'Content-Type': types[path.extname(file)] || 'application/octet-stream', 'Content-Encoding': 'gzip', 'Cache-Control': 'no-cache' });
  res.end(cache.get(key));
}).listen(port, lan ? '0.0.0.0' : '127.0.0.1', () => {
  console.log(`http://localhost:${port}`);
  if (lan) for (const list of Object.values(os.networkInterfaces())) for (const a of list) if (a.family === 'IPv4' && !a.internal) console.log(`http://${a.address}:${port}`);
});
