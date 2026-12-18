const serve=require("../ServeUnity.cjs"),fs=require("node:fs"),z=require("node:zlib"),assert=require("node:assert/strict")
const dir=fs.mkdtempSync(require("node:path").join(require("node:os").tmpdir(),"crease-headers-"))
const server=serve(dir).listen(0,"127.0.0.1",async()=>{
 try{
 for(let [ext,mime] of [["js","application/javascript"],["wasm","application/wasm"],["data","application/octet-stream"]]){
  let key="sample."+ext+".gz"
  fs.writeFileSync(dir+"/"+key,z.gzipSync("fixture"))
  let r=await fetch("http://127.0.0.1:"+server.address().port+"/"+key)
  assert.equal(r.headers.get("content-type"),mime)
  assert.equal(r.headers.get("content-encoding"),"gzip")
  assert.equal(await r.text(),"fixture")
  console.log("PASS fixture",key,mime,"gzip")
  fs.unlinkSync(dir+"/"+key)
 }
 }finally{server.close();fs.rmdirSync(dir)}
})
