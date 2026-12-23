// Packs the web build into ONE html file that can be sent as a document and opened with a double click: Builds/KaraPati.html.
// Run after pack-web.js (reads Builds/WebPacked). node Tools/pack-html.js
const fs = require('fs');
const path = require('path');

const from = path.resolve(__dirname, '../Builds/WebPacked');
const to = path.resolve(__dirname, '../Builds/KaraPati.html');
const once = (text, find, put) => {
  if (text.split(find).length !== 2) throw new Error('expected exactly once: ' + find);
  return text.split(find).join(put);
};

// Base64 in pieces (a multiple of 3 bytes each), so that no phone has to decode one huge string.
const PIECE = 3 * 1024 * 1024;
const embed = name => {
  const bytes = fs.readFileSync(`${from}/${name}`), out = [];
  for (let i = 0; i < bytes.length; i += PIECE)
    out.push(`<script type="text/plain" data-file="${name}">${bytes.subarray(i, i + PIECE).toString('base64')}</script>`);
  return out.join('\n');
};
const files = ['Web.framework.js', 'Web.wasm.bin', 'Web.data.bin', 'Web.data.2.bin'];

let html = fs.readFileSync(`${from}/index.html`, 'utf8');
html = once(html, 'var plainFetch = window.fetch.bind(window);', `var realFetch = window.fetch.bind(window);
    var plainFetch = function (request, options) { return /^Web\\..*\\.bin$/.test(request) ? Promise.resolve(new Response(embedded(request))) : realFetch(request, options); };`);
html = once(html, 'var packed = ', `// A file opened from a chat app may have no storage at all: then the game runs without saving instead of stopping.
    ["caches", "indexedDB", "localStorage"].forEach(function (name) {
      try { window[name]; } catch (e) { Object.defineProperty(window, name, { value: undefined, configurable: true }); }
    });
    // Everything is inside this file: a page opened from disk may not fetch its neighbours.
    var embedded = function (name) {
      var parts = [];
      document.querySelectorAll('script[data-file="' + name + '"]').forEach(function (piece) {
        var text = atob(piece.textContent), bytes = new Uint8Array(text.length);
        for (var i = 0; i < text.length; i++) bytes[i] = text.charCodeAt(i);
        parts.push(bytes);
        piece.remove();
      });
      return new Blob(parts, { type: name.endsWith(".js") ? "text/javascript" : "application/octet-stream" });
    };
    var packed = `);
html = once(html, 'frameworkUrl: "Web.framework.js"', 'frameworkUrl: URL.createObjectURL(embedded("Web.framework.js"))');
const loader = fs.readFileSync(`${from}/Web.loader.js`, 'utf8').replace(/<\/script/gi, '<\\/script');
html = once(html, '<script src="Web.loader.js"></script>', `${files.map(embed).join('\n')}\n  <script>${loader}</script>`);
fs.writeFileSync(to, html);
console.log(`Builds/KaraPati.html ${(fs.statSync(to).size / 1e6).toFixed(1)} MB`);
