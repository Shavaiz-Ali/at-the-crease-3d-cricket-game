const fs = require("fs"),
  http = require("http"),
  cp = require("child_process"),
  path = require("path");
let html = fs.readFileSync("WebPreview/index.html", "utf8");
let test = `
try{
const advance=d=>{for(let i=0;i<Math.round(d*100);i++)step(.01)}
let checks=[]
for(let order=0;order<2;order++){
 pick(0);flip(0);advance(1.3);start(order)
 let count=0
 while(phase!=='end'&&count++<60){
 if(phase!=='ready')throw Error(phase)
 act();advance(1);act();advance(.41)
 if(batting){advance(dur-.12);act()}
 for(let i=0;i<3000&&phase!=='ready'&&phase!=='end';i++)step(.01)
 draw()
 }
 if(!inn||phase!=='end'||events.length!==serial||events.at(-1)[4]!=='Result')throw Error('match')
 checks.push([order,prev.score,score,b,serial])
 pick(0);start(order);if(b||score||w||serial||free||events.length)throw Error('reset')
}
draw()
document.body.innerHTML='<pre>SUCCESS '+JSON.stringify(checks)+'</pre>'
}catch(e){document.body.innerHTML='<pre>ERROR '+e.stack+'</pre>'}
`;
let server = http.createServer((req, res) => {
  res.setHeader("Content-Type", "text/html; charset=utf-8");
  res.end(
    req.url === "/test"
      ? html.replace("</script>", () => test + "</script>")
      : html,
  );
});
server.listen(0, "127.0.0.1", async () => {
  try {
    for (let mode of ["test", "menu"]) {
      let args = [
        "--headless",
        "--disable-gpu",
        "--no-first-run",
        "--user-data-dir=" + path.resolve(".test/second"),
        "--autoplay-policy=no-user-gesture-required",
        "--window-size=960,600",
        mode === "test"
          ? "--dump-dom"
          : "--screenshot=" + path.resolve(".test/menu.png"),
        "http://127.0.0.1:" + server.address().port + "/" + mode,
      ];
      await new Promise((resolve) =>
        cp.execFile(
          "C:/Program Files/Google/Chrome/Application/chrome.exe",
          args,
          { windowsHide: true, timeout: 25000, maxBuffer: 4e6 },
          (e, out, err) => {
            console.log(
              e?.message?.slice(0, 100),
              out.match(/<pre>[^<]+/)?.[0],
              err.slice(-350),
            );
            resolve();
          },
        ),
      );
    }
  } finally {
    server.close();
  }
});

