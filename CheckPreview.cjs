const vm=require('vm'),fs=require('fs')
const stub=new Proxy(()=>stub,{get:(o,k)=>k==="length"||k==="currentTime"?0:stub})
const code=fs.readFileSync('WebPreview/index.html','utf8').split('<script>')[1].split('</script>')[0]
const test=fs.readFileSync('TestPreview.cjs','utf8').split('`')[1]
const document={body:{},getElementById:()=>({getContext:()=>stub,innerHTML:''})}
for(let i=0;i<10;i++){
vm.runInNewContext(code+'\n'+test,{document,window:{},performance,innerWidth:960,innerHeight:600,requestAnimationFrame:stub,Audio:class{constructor(){return stub}},AudioContext:class{constructor(){return stub}}})
console.log(document.body.innerHTML)
if(!document.body.innerHTML.includes('SUCCESS'))process.exit(1)
}

