import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { spawn } from 'node:child_process';

const preferredPort = Number(process.argv[2] || 18888);
const root = path.resolve(process.argv[3] || '.');

const chromePaths = [
  process.env['ProgramFiles'] + '\\Google\\Chrome\\Application\\chrome.exe',
  process.env['ProgramFiles(x86)'] + '\\Google\\Chrome\\Application\\chrome.exe',
  process.env.LOCALAPPDATA + '\\Google\\Chrome\\Application\\chrome.exe',
].filter((p) => p && fs.existsSync(p));

function headersFor(filePath) {
  const name = path.basename(filePath).toLowerCase();
  if (name.endsWith('.unityweb')) {
    const h = { 'Content-Encoding': 'br', 'Cache-Control': 'no-cache' };
    if (name.includes('.wasm.')) h['Content-Type'] = 'application/wasm';
    else if (name.includes('.framework.js.')) h['Content-Type'] = 'application/javascript; charset=utf-8';
    else h['Content-Type'] = 'application/octet-stream';
    return h;
  }
  const ext = path.extname(filePath).toLowerCase();
  const map = {
    '.html': 'text/html; charset=utf-8',
    '.js': 'application/javascript; charset=utf-8',
    '.wasm': 'application/wasm',
    '.css': 'text/css; charset=utf-8',
    '.ico': 'image/x-icon',
    '.png': 'image/png',
    '.json': 'application/json',
  };
  return { 'Content-Type': map[ext] || 'application/octet-stream', 'Cache-Control': 'no-cache' };
}

function resolveWebGlRoot(base) {
  const nested = path.join(base, 'index.html', 'index.html');
  if (fs.existsSync(nested)) return path.join(base, 'index.html');
  return base;
}

const serveRoot = resolveWebGlRoot(root);

const server = http.createServer((req, res) => {
  try {
    let urlPath = decodeURIComponent(req.url.split('?')[0]);
    if (urlPath === '/') urlPath = '/index.html';
    const rel = urlPath.replace(/^\/+/, '').split('/').join(path.sep);
    const file = path.resolve(serveRoot, rel);
    if (!file.startsWith(serveRoot) || !fs.existsSync(file) || fs.statSync(file).isDirectory()) {
      res.writeHead(404);
      res.end();
      return;
    }
    const body = fs.readFileSync(file);
    res.writeHead(200, headersFor(file));
    res.end(body);
  } catch {
    res.writeHead(500);
    res.end();
  }
});

function listen(port) {
  server.listen(port, '127.0.0.1', () => {
    const url = `http://127.0.0.1:${port}/`;
    console.log(`Scarline WebGL: ${url}`);
    console.log(`Root: ${serveRoot}`);
    if (chromePaths[0]) {
      spawn(chromePaths[0], ['--new-window', url], { detached: true, stdio: 'ignore' }).unref();
    } else {
      console.warn('Chrome no encontrado; abre la URL manualmente.');
    }
  });
}

server.on('error', (err) => {
  if (err.code === 'EADDRINUSE' && preferredPort < 18910) {
    listen(preferredPort + 1);
    return;
  }
  throw err;
});

listen(preferredPort);