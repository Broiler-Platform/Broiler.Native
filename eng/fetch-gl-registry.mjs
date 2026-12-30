// Downloads the Khronos registry of OpenGL commands (gl.xml) at the revision that
// commands.json pins, and refuses anything else. The generator and the check need it.
//
//   node eng/fetch-gl-registry.mjs

import { createHash } from 'node:crypto';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = new URL('../', import.meta.url);
const target = fileURLToPath(new URL('artifacts/registry/gl.xml', root));
const list = new URL('src/generators/Broiler.Native.OpenGLES.Generator/commands.json', root);
const { url, sha256 } = JSON.parse(readFileSync(list, 'utf8')).registry;

const hashOf = data => createHash('sha256').update(data).digest('hex');

function isFetched() {
  try {
    return hashOf(readFileSync(target)) === sha256;
  } catch {
    return false;
  }
}

if (isFetched()) {
  console.log(`${target} is the pinned file already.`);
} else {
  const response = await fetch(url, { signal: AbortSignal.timeout(60_000) });
  if (!response.ok) throw new Error(`HTTP ${response.status} from ${url}`);
  const data = Buffer.from(await response.arrayBuffer());
  if (hashOf(data) !== sha256) throw new Error(`${url} has the hash ${hashOf(data)} and not ${sha256}.`);
  mkdirSync(dirname(target), { recursive: true });
  writeFileSync(target, data);
  console.log(`${target}: ${data.length} bytes, as pinned.`);
}
