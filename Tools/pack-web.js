// Packs the web build (Builds/Web) small enough for a private claude.ai page: Builds/WebPacked.
// The two large files are gzipped, and the page unpacks them itself, because the host sends no Content-Encoding.
// node Tools/pack-web.js
const fs = require('fs');
const path = require('path');
const zlib = require('zlib');

const from = path.resolve(__dirname, '../Builds/Web');
const to = path.resolve(__dirname, '../Builds/WebPacked');
fs.mkdirSync(to, { recursive: true });
const packed = {};

for (const name of ['Web.data', 'Web.wasm']) {
  const bytes = zlib.gzipSync(fs.readFileSync(`${from}/Build/${name}`), { level: 9 });
  packed[name] = bytes.length;
  // the page host takes files up to 32 MB, so the data lies in two halves
  const half = name === 'Web.data' ? Math.ceil(bytes.length / 2) : bytes.length;
  fs.writeFileSync(`${to}/${name}.bin`, bytes.subarray(0, half));
  if (half < bytes.length) fs.writeFileSync(`${to}/${name}.2.bin`, bytes.subarray(half));
}

for (const name of ['Web.framework.js', 'Web.loader.js']) fs.copyFileSync(`${from}/Build/${name}`, `${to}/${name}`);

const unpack = `<script>
    // Unity asks for Web.data and Web.wasm; they come from the gzipped .bin files, with real download progress.
    var packed = ${JSON.stringify(packed)}, received = 0, total = ${Object.values(packed).reduce((a, b) => a + b)};
    var plainFetch = window.fetch.bind(window);
    var showProgress = function (share) { document.getElementById("fill").style.width = (100 * share) + "%"; };
    window.fetch = function (request, options) {
      var url = String(request && request.url || request), name = Object.keys(packed).find(function (n) { return url.split("?")[0].endsWith(n); });
      if (!name) return plainFetch(request, options);
      // The data lies in two halves, read one after the other as one stream.
      var whole = name !== "Web.data" ? plainFetch(name + ".bin") : Promise.all([plainFetch("Web.data.bin"), plainFetch("Web.data.2.bin")]).then(function (halves) {
        if (!halves[0].ok || !halves[1].ok) throw new Error("Web.data: " + halves[0].status + " " + halves[1].status);
        var readers = halves.map(function (half) { return half.body.getReader(); });
        return new Response(new ReadableStream({ pull: async function (out) {
          while (readers.length) { var step = await readers[0].read(); if (!step.done) { out.enqueue(step.value); return; } readers.shift(); }
          out.close();
        } }));
      });
      return whole.then(async function (reply) {
        if (!reply.ok) throw new Error(name + ": " + reply.status);
        var parts = [], reader = reply.body.getReader();
        for (;;) {
          var step = await reader.read();
          if (step.done) break;
          parts.push(step.value);
          received += step.value.length;
          showProgress(Math.min(1, received / total) * 0.9);
        }
        var body = new Blob(parts), head = new Uint8Array(await body.slice(0, 2).arrayBuffer());
        var stream = head[0] === 0x1f && head[1] === 0x8b ? body.stream().pipeThrough(new DecompressionStream("gzip")) : body.stream();
        return new Response(await new Response(stream).arrayBuffer(), { headers: { "Content-Type": name.endsWith("wasm") ? "application/wasm" : "application/octet-stream" } });
      });
    };
  </script>
  <script src="Web.loader.js">`;

const html = fs.readFileSync(`${from}/index.html`, 'utf8')
  .replace('<title>Kara Pati</title>', `<title>Kara Pati</title>
  <meta name="claude:search" content="Kara Pati, a cozy cat merge and story game to play in the browser. Merge witchy items, serve ghost customers, brew potions and repair the old shop by hand: rub, drag, turn, trace and find.">`)
  .replace('<script src="Build/Web.loader.js">', () => unpack)
  .replace(/"Build\//g, '"')
  .replace(/function \(progress\) \{[^}]*\}/, 'function (progress) { if (progress >= 0.9) showProgress(progress); }');
fs.writeFileSync(`${to}/index.html`, html);
console.log(`Builds/WebPacked: ${fs.readdirSync(to).map(f => `${f} ${(fs.statSync(`${to}/${f}`).size / 1e6).toFixed(1)} MB`).join(', ')}`);
