const fs = require('node:fs'), path = require('node:path'), zlib = require('node:zlib')
const assert = require('node:assert/strict')
const root = process.argv[2] || 'Builds/UnityWeb'
const build = path.join(root,'Build')
assert.match(fs.readFileSync(path.join(root,'index.html'),'utf8'),/createUnityInstance/)
assert.equal(fs.readFileSync(path.join(root,'unity-version.txt'),'utf8').trim(),'6000.0.38f1')
for (const suffix of ['.loader.js','.framework.js.gz','.wasm.gz','.data.gz']) {
  const files = fs.readdirSync(build).filter(file=>file.endsWith(suffix))
  assert.equal(files.length,1,'Expected one '+suffix)
  const file = files[0]
  const raw = fs.readFileSync(path.join(build,file))
  const bytes = suffix.endsWith('.gz') ? zlib.gunzipSync(raw) : raw
  assert(bytes.length > 0, 'Empty '+file)
  if (suffix === '.wasm.gz') assert.equal(bytes.subarray(0,8).toString('hex'),'0061736d01000000')
  if (suffix === '.loader.js') assert(bytes.includes('createUnityInstance'))
  console.log(file,raw.length,'bytes on disk,',bytes.length,'decoded')
}
