const fs=require('fs'),z=require('zlib')
let clips={}
for(let key of ['Four','Six','Toss','Wicket','Result']){
 let base='Assets/Resources/Calls/'+key
 clips[key]=fs.readdirSync(base).filter(f=>f.endsWith('.wav')).map(f=>'data:audio/wav;base64,'+fs.readFileSync(base+'/'+f).toString('base64'))
}
let html=fs.readFileSync('WebPreview/template.html','utf8').replace(/clips\s*=\s*\{\}/,()=> 'clips='+JSON.stringify(clips))
fs.writeFileSync('WebPreview/index.html',html)
console.log(html.length,z.gzipSync(html).length)
new Function(html.split('<script>')[1].split('</script>')[0])

