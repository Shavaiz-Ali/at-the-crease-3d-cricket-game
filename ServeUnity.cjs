const fs=require("node:fs"),http=require("node:http"),path=require("node:path");
const types={".html":"text/html; charset=utf-8",".js":"application/javascript",".wasm":"application/wasm",".data":"application/octet-stream",".json":"application/json",".css":"text/css",".png":"image/png",".ico":"image/x-icon"};
function serve(root){
  return http.createServer((req,res)=>{
    let name;
    try{name=decodeURIComponent(req.url.split("?")[0])}catch{return res.writeHead(400).end()}
    if(name==="/")name="/index.html";
    if(!/^\/[\w. /-]+$/.test(name)||name.includes(".."))return res.writeHead(400).end();
    const file=path.join(root,name);
    fs.stat(file,(err,info)=>{
      if(err||!info.isFile())return res.writeHead(404).end();
      const gzip=name.endsWith(".gz");
      const ext=path.extname(gzip?name.slice(0,-3):name);
      res.setHeader("Content-Type",types[ext]||"application/octet-stream");
      if(gzip)res.setHeader("Content-Encoding","gzip");
      res.setHeader("Content-Length",info.size);
      res.setHeader("Cache-Control","no-cache");
      if(req.method==="HEAD")return res.end();
      fs.createReadStream(file).on("error",()=>res.destroy()).pipe(res);
    })
  })
}
module.exports=serve;
if(require.main===module){
 const root=fs.existsSync(path.join(__dirname,"index.html"))?__dirname:path.join(__dirname,"Builds","UnityWeb");
 if(!fs.existsSync(path.join(root,"index.html")))throw Error("Unity export missing. Run BuildUnity.ps1 first.");
 serve(root).listen(8180,"127.0.0.1",()=>console.log("http://127.0.0.1:8180/"));
}
