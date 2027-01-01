// Compares the generated OpenGL ES bindings with the Khronos registry. It shares nothing with the
// generator, so a mistake there does not go unnoticed here. It also makes sure that the tests call every
// method.
//
//   node eng/fetch-gl-registry.mjs
//   node eng/check-gl-bindings.mjs

import { readFileSync, readdirSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('../', import.meta.url));
const bindings = `${root}src/Broiler.Native.OpenGLES/`;
const tests = `${root}src/tests/Broiler.Native.OpenGLES.Tests/`;
const read = path => readFileSync(path, 'utf8').replaceAll('\r\n', '\n');
const problems = [];

// ---- the registry ------------------------------------------------------------------------------------

const xml = read(`${root}artifacts/registry/gl.xml`);
const list = JSON.parse(read(`${root}src/generators/Broiler.Native.OpenGLES.Generator/commands.json`));
const plain = text => text.replace(/<[^>]*>/g, '').replace(/\s+/g, ' ').trim();
const attribute = (text, name) => new RegExp(`\\b${name}="([^"]*)"`).exec(text)?.[1];
const all = (text, pattern) => [...text.matchAll(pattern)];

/** Every command: what it returns, and the type, name and length of each parameter. */
const commands = new Map(all(xml, /<command>\s*<proto[^>]*>(.*?)<\/proto>(.*?)<\/command>/gs).map(([, proto, rest]) => {
  const [type, name] = split(proto);
  return [name, {
    returns: type,
    parameters: all(rest, /<param([^>]*)>(.*?)<\/param>/gs).map(([, attributes, text]) => {
      const [parameterType, parameterName] = split(text);
      return { type: parameterType, name: parameterName, length: attribute(attributes, 'len') };
    }),
  }];
}));

function split(declaration) {
  const name = /<name>(.*?)<\/name>/.exec(declaration)[1];
  const text = plain(declaration);
  return [text.slice(0, text.lastIndexOf(name)).trim(), name];
}

const constants = new Map();
for (const [, attributes] of all(xml, /<enum ([^>]*value=[^>]*)\/>/g)) {
  const api = attribute(attributes, 'api');
  const name = attribute(attributes, 'name');
  if (!constants.has(name) || api === 'gles2') {
    constants.set(name, { value: BigInt(attribute(attributes, 'value')), isLong: attribute(attributes, 'type') === 'ull' });
  }
}

const features = all(xml, /<feature ([^>]*)>(.*?)<\/feature>/gs).map(([, attributes, body]) => ({
  api: attribute(attributes, 'api'), name: attribute(attributes, 'name'), version: Number(attribute(attributes, 'number').replace('.', '')), body,
}));
const extensions = new Map(all(xml, /<extension ([^>]*[^/])>(.*?)<\/extension>/gs).map(([, attributes, body]) =>
  [attribute(attributes, 'name'), { supported: attribute(attributes, 'supported').split('|'), body }]));

/** The commands or constants that a piece of the registry adds for one kind of OpenGL. */
const added = (body, kind, api) => all(body, /<require([^>]*)>(.*?)<\/require>/gs)
  .filter(([, attributes]) => (attribute(attributes, 'api') ?? api) === api && attribute(attributes, 'profile') !== 'compatibility')
  .flatMap(([, , inside]) => all(inside, new RegExp(`<${kind} [^>]*?name="([^"]*)"`, 'g')).map(match => match[1]));

// ---- types -------------------------------------------------------------------------------------------

const numbers = {
  GLboolean: 'byte', GLenum: 'uint', GLbitfield: 'uint', GLuint: 'uint', GLint: 'int', GLsizei: 'int', GLfloat: 'float', GLint64: 'long', GLuint64: 'ulong',
  GLintptr: 'nint', GLsizeiptr: 'nint', GLsync: 'nint', GLeglImageOES: 'nint', GLDEBUGPROC: 'nint', GLDEBUGPROCKHR: 'nint',
  GLchar: 'byte', GLubyte: 'byte', void: 'void',
};

/** A type as the driver sees it. */
function nativeType(type) {
  const base = type.replace(/\bconst\b|\*/g, '').trim();
  if (!numbers[base]) throw new Error(`There is no C# type for ${type}.`);
  return numbers[base] + '*'.repeat(type.split('*').length - 1);
}

const pointerType = command => `delegate* unmanaged<${[...command.parameters.map(parameter => parameter.type), command.returns].map(nativeType).join(', ')}>`;

// ---- the table ---------------------------------------------------------------------------------------

const generated = read(`${bindings}Generated/GlesFunctions.g.cs`);
const byHand = read(`${bindings}GlesFunctions.Special.cs`);
const core = features.filter(feature => list.core.features.includes(feature.name)).flatMap(feature => added(feature.body, 'command', 'gles2'));
const wanted = [...new Set([...core, ...list.groups.flatMap(group => group.commands)])];
const fields = new Map(all(generated, /^ {4}private readonly (delegate\* unmanaged<.*>) _(gl\w+);$/gm).map(match => [match[2], match[1]]));
expectSame('The commands in the table', [...fields.keys()].sort(), wanted.toSorted());
if (new Set(core).size !== 246) problems.push(`OpenGL ES 3.0 has 246 commands, and this found ${new Set(core).size}.`);

for (const name of wanted) {
  const expected = pointerType(commands.get(name));
  if (fields.get(name) !== expected) problems.push(`${name} is a ${fields.get(name)}, not a ${expected}.`);
}

// Desktop OpenGL has to have all of them from the version on that the list names.
const oldest = [list.core.features.at(-1), `GL_VERSION_${list.core.desktopVersion.replace('.', '_')}`].map(name => features.find(feature => feature.name === name).version);
if (!generated.includes(`loader.RequireVersion(es: ${oldest[0]}, desktop: ${oldest[1]});`)) problems.push(`The table does not ask for the versions ${oldest.join(' and ')}.`);
const desktop = features.filter(feature => feature.api === 'gl' && feature.version <= oldest[1]);
const removed = desktop.flatMap(feature => all(feature.body, /<remove[^>]*>(.*?)<\/remove>/gs)).flatMap(([, inside]) => all(inside, /<command name="([^"]*)"/g)).map(match => match[1]);
const onDesktop = desktop.flatMap(feature => added(feature.body, 'command', 'gl')).filter(name => !removed.includes(name));
expectSame('The commands that desktop OpenGL lacks', core.filter(name => !onDesktop.includes(name)), []);

for (const name of core) {
  if (!generated.includes(`        _${name} = (${fields.get(name)})loader.Find("${name}");\n`)) problems.push(`${name} is not loaded under its own name.`);
}

// ---- the groups --------------------------------------------------------------------------------------

const vendors = ['KHR', 'EXT', 'OES', 'ARB'];
const stemOf = name => vendors.reduce((stem, vendor) => stem.endsWith(vendor) ? stem.slice(0, -3) : stem, name);
for (const group of list.groups) {
  const variable = group.name[0].toLowerCase() + group.name.slice(1);
  const block = new RegExp(`nint\\[\\] ${variable} = loader\\.FindGroup\\(\\n(.*?)\\);\\n(.*?)Has${group.name} = ${variable}\\[0\\] != 0;`, 's').exec(generated);
  if (!block) {
    problems.push(`The group ${group.name} is not loaded.`);
    continue;
  }

  const stems = all(/^\s*\[(.*?)\]/s.exec(block[1])[1], /"(\w+)"/g).map(match => match[1]);
  expectSame(`The names in ${group.name}`, stems, group.commands.map(stemOf));
  group.commands.forEach((name, index) => {
    if (!block[2].includes(`_${name} = (${fields.get(name)})${variable}[${index}];`)) problems.push(`${name} does not get address ${index} of ${group.name}.`);
  });

  const version = /GlesProvider\.Version\(es: (\d+), desktop: (\d+)\)/.exec(block[1]);
  expectSame(`The first versions with ${group.name}`, version ? [Number(version[1]), Number(version[2])] : [0, 0],
    ['gles2', 'gl'].map(api => Math.max(...group.commands.map(name =>
      Math.min(...features.filter(feature => feature.api === api && added(feature.body, 'command', api).includes(name)).map(feature => feature.version)))))
      .map(number => Number.isFinite(number) ? number : 0));

  const providers = all(block[1], /GlesProvider\.Extension\("(\w+)", es: (null|"\w*"), desktop: (null|"\w*")\)/g);
  expectSame(`The extensions of ${group.name}`, providers.map(match => match[1]), group.extensions);
  for (const [, extension, es, desktop] of providers) {
    for (const [api, ending] of [['gles2', JSON.parse(es)], ['gl', JSON.parse(desktop)]]) {
      const { supported, body } = extensions.get(extension);
      const brought = supported.includes(api) ? added(body, 'command', api) : [];
      const fitting = ['', ...vendors].filter(variant => stems.every(stem => brought.includes(stem + variant)));
      expectSame(`What ${extension} puts behind the names of ${group.name} for ${api}`, ending === null ? [] : [ending], fitting);
      for (const stem of fitting.length ? stems : []) {
        const variant = pointerType(commands.get(stem + ending));
        const plainName = group.commands.find(name => stemOf(name) === stem);
        if (variant !== fields.get(plainName)) problems.push(`${stem + ending} does not have the types of ${plainName}.`);
      }
    }
  }
}

// ---- the methods -------------------------------------------------------------------------------------

/**
 * How a method has to declare a parameter if it hands over this argument. Nothing if the argument is wrong,
 * or if a pointer does not have the room that the driver takes for granted.
 */
function declarationFor(command, { name, type, length }, argument, method) {
  const own = ['params', 'ref', 'string'].includes(name) ? `@${name}` : name;
  if (!type.includes('*')) {
    if (type === 'GLboolean') return argument === `ToByte(${own})` ? `bool ${own}` : undefined;
    if (argument === own) return `${nativeType(type)} ${own}`;
    // A count is not declared. The span that it belongs to knows it.
    return spansCountedBy(command, name).some(span =>
      argument.replace('(uint)', '') === (span.factor > 1 ? `${span.own}.Length / ${span.factor}` : `${span.own}.Length`)) ? '' : undefined;
  }

  const isRead = type.startsWith('const ');
  if (argument === '(void*)offset') return type === 'const void *' ? 'nint offset' : undefined;
  if (argument === `(void*)${own}`) return type === 'const void *' ? `nint ${own}` : undefined;
  const pointer = `p${name[0].toUpperCase()}${name.slice(1)}`;
  const element = type === 'void **' ? 'nint' : nativeType(type).slice(0, -1).replace('void', 'byte');
  if (argument !== (type === 'void **' ? `(void**)${pointer}` : pointer)) return undefined;
  const span = `${isRead ? 'ReadOnlySpan' : 'Span'}<${element}> ${own}`;
  const has = (...lines) => lines.every(line => method.includes(line));
  switch (new RegExp(`^ +fixed \\(${element}\\* ${pointer} = (.*)\\)$`, 'm').exec(method)?.[1]) {
    // The driver writes one number.
    case `&${own}`:
      return !isRead && length === '1' ? `out ${element} ${own}` : undefined;

    // A string that ends with a zero.
    case `NativeText.Encode(${own}, stackalloc byte[NativeText.ShortLength])`:
      return type === 'const GLchar *' ? `string ${own}` : undefined;

    // A copy that is large enough for whatever the driver does.
    case 'room':
      return (isRead
        ? has(`Guard.AtLeast(${own}.Length, 1, nameof(${own}));`, `Span<${element}> room = stackalloc ${element}[4];`, `${own}[..Math.Min(${own}.Length, 4)].CopyTo(room);`)
        : has(`Span<${element}> room = ${own}.Length >= LargestState ? ${own} : stackalloc ${element}[LargestState];`, `${own}.CopyTo(room);`, `room[..${own}.Length].CopyTo(${own});`)
          && has('RequireRoomForList(pname, ') === list.pointers.state.withLists.includes(`${command.name}.${name}`))
        ? span : undefined;

    // The span itself. Then the driver learns its length, or it was compared, or it is marked.
    case own: {
      if (/^\d+$/.test(length)) return has(`Guard.AtLeast(${own}.Length, ${length}, nameof(${own}));`) ? span : undefined;
      const counter = command.parameters.find(other => spansCountedBy(command, other.name).some(counted => counted.own === own));
      if (!counter) return type === 'const void *' ? `[UncheckedLength] ${span}` : undefined;
      const spans = spansCountedBy(command, counter.name);
      const { factor } = spans.find(counted => counted.own === own);
      return (factor === 1 || has(`Guard.Whole(${own}.Length, ${factor}, nameof(${own}));`))
        && (own === spans[0].own || has(`Guard.Same(${spans[0].own}.Length, ${own}.Length, nameof(${own}));`)) ? span : undefined;
    }

    default:
      return undefined;
  }
}

/** The pointers whose length is this parameter, or a multiple of it. */
function spansCountedBy(command, counter) {
  return command.parameters.filter(parameter => parameter.type.includes('*')).map(parameter => {
    const [name, factor] = (list.pointers.length[`${command.name}.${parameter.name}`] ?? parameter.length ?? '').split('*');
    return { own: parameter.name === 'params' ? '@params' : parameter.name, name, factor: Number(factor ?? 1) };
  }).filter(span => span.name === counter);
}

/** The arguments of the first call that a piece of code makes to the driver. */
function callIn(code) {
  const start = /_(gl\w+)\(/.exec(code);
  if (!start) return undefined;
  const values = [''];
  for (let i = start.index + start[0].length, depth = 0; depth >= 0; i++) {
    if (code[i] === '(') depth++;
    if (code[i] === ')') depth--;
    if (code[i] === ',' && depth === 0) values.push('');
    else if (depth >= 0) values[values.length - 1] += code[i];
  }

  return { name: start[1], values: values.map(value => value.trim()).filter(value => value !== '') };
}

const methods = all(generated, /^ {4}\/\/\/ <summary><c>(.*?)<\/c><\/summary>\n(?: {4}\/\/\/.*\n)* {4}public ([\w?]+) (\w+)\((.*?)\)(?: => .*;\n|\n {4}\{\n(?:.*\n)*? {4}\}\n)/gm);
for (const [text, declaration, returns, method, parameters] of methods) {
  const call = callIn(text);
  if (!call || (`gl${method}` !== call.name && `gl${method}` !== `${call.name}FromBuffer`)) {
    problems.push(`${method} does not call the command of its name.`);
    continue;
  }

  const command = { name: call.name, ...commands.get(call.name) };
  if (call.values.length !== command.parameters.length) problems.push(`${method} hands over ${call.values.length} values.`);
  const declared = command.parameters.map((parameter, index) => {
    const result = declarationFor(command, parameter, call.values[index], text);
    if (result === undefined) problems.push(`${method} does not treat ${parameter.type} ${parameter.name} right.`);
    return result;
  });
  if (declared.filter(parameter => parameter !== '').join(', ') !== parameters) problems.push(`${method} declares (${parameters}).`);
  const expected = { 'const GLubyte *': 'string?', 'void *': 'nint', GLboolean: 'bool' }[command.returns] ?? nativeType(command.returns);
  if (returns !== expected) problems.push(`${method} returns ${returns}, not ${expected}.`);
  if (declaration !== prototype(command)) problems.push(`${method} is described as ${declaration}.`);
  const group = list.groups.find(candidate => candidate.commands.includes(call.name));
  if (group && !text.includes(`Guard.Has(Has${group.name}, nameof(Has${group.name}));`)) problems.push(`${method} does not ask whether the driver has it.`);
}

function prototype({ returns, name, parameters }) {
  const glue = (type, word) => type.endsWith('*') ? type + word : `${type} ${word}`;
  return `${glue(returns, name)}(${parameters.map(parameter => glue(parameter.type, parameter.name)).join(', ') || 'void'})`;
}

// Whatever takes pixels has a second method that takes them from a buffer.
const withoutMethod = Object.keys({ ...list.byHand, ...list.hidden }).filter(name => name !== '$comment');
const withPixels = list.pointers.pixels.parameters.map(parameter => parameter.split('.')[0]);
expectSame('The generated methods', methods.map(match => `gl${match[3]}`).sort(),
  wanted.filter(name => !withoutMethod.includes(name)).flatMap(name => withPixels.includes(name) ? [name, `${name}FromBuffer`] : [name]).sort());
for (const name of withoutMethod) {
  if (!byHand.includes(`_${name}(`)) problems.push(`Nothing calls ${name}.`);
}

// ---- the constants -----------------------------------------------------------------------------------

const written = new Map(all(read(`${bindings}Generated/GlesConstants.g.cs`), /^ {4}public const (uint|ulong) (\w+) = (\w+);$/gm).map(match => [match[2], match]));
const wantedConstants = new Set([
  ...features.filter(feature => list.core.features.includes(feature.name)).flatMap(feature => added(feature.body, 'enum', 'gles2')),
  ...list.groups.flatMap(group => group.constantsOf).flatMap(name => ['gl', 'gles2'].map(api => extensions.get(name).supported.includes(api) ? added(extensions.get(name).body, 'enum', api) : []).find(names => names.length)),
  ...Object.keys(list.constants).filter(name => name !== '$comment'),
]);
expectSame('The constants', [...written.keys()].sort(), [...wantedConstants].sort());
for (const [name, [, type, , value]] of written) {
  const constant = constants.get(name);
  if (constant?.value !== BigInt(value) || constant.isLong !== (type === 'ulong')) problems.push(`${name} is ${type} ${value}, and the registry says ${constant?.value}.`);
}

// ---- the tests ---------------------------------------------------------------------------------------

const calls = readdirSync(tests).filter(name => name.endsWith('.cs')).map(name => read(tests + name)).join('\n');
const callable = [...methods.map(match => match[3]), ...all(byHand, /^ {4}public \w+ (\w+)\(/gm).map(match => match[1])];
for (const method of new Set(callable)) {
  if (!new RegExp(`\\b[gG]l\\.${method}\\b`).test(calls)) problems.push(`No test calls ${method}.`);
}

// ---- the result --------------------------------------------------------------------------------------

function expectSame(what, actual, expected) {
  if (JSON.stringify(actual) === JSON.stringify(expected)) return;
  const extra = actual.filter(item => !expected.includes(item));
  const missing = expected.filter(item => !actual.includes(item));
  problems.push(`${what}: ${JSON.stringify({ missing, extra })}${extra.length + missing.length === 0 ? ' (in another order)' : ''}`);
}

for (const problem of problems) console.error(problem);
console.log(`${wanted.length} commands, ${methods.length} generated methods and ${written.size} constants: ${problems.length} problems.`);
process.exitCode = problems.length === 0 ? 0 : 1;
