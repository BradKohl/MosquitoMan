// After fen.js. Transplant the delta rig with all eight linked tracks.
const fs=require('fs'),file=k=>__dirname+'/'+k+'.csv',read=k=>fs.readFileSync(file(k),'utf8').trim().split(/\r?\n/)
const d=Object.fromEntries(['yard','motion','creatures','encounters','ecology'].map(k=>[k,read(k)]))
if(d.motion.length!==1341)throw Error('Expected unexpanded fen')
const rows=d.yard.map(l=>l.split(',')).filter(a=>a.length===9&&+a[8]>=395&&+a[8]<403)
const fmt=x=>+x.toFixed(5)
// Leave the centre of each pool and the approaches to the boardwalk open.
const homes=[[-108,39],[-98,31],[-119,28],[-127,18],[-117,5],[-106,-5],[-138,-10],[-128,-18],[-116,-30],[-105,-32],[-131,-42],[-124,-49]]
for(const [i,[x,y]] of homes.entries()){
 const id=d.motion.length+1
 function move(a,k){a[k]=fmt(+a[k]+x-44.9);a[k+1]=fmt(+a[k+1]+y-89)}
 for(let j=0;j<8;j++){
  const a=d.motion[394+j].split(',').map(Number),n=(a.length-2)/4
  if(!Number.isInteger(n))throw Error('Invalid track')
  move(a,0)
  const shift=2+4*((i*37+17)%n)
  d.motion.push([...a.slice(0,2),...a.slice(shift),...a.slice(2,shift)].join(','))
 }
 for(const r of rows){
  const a=r.slice();move(a,2);a[8]=id+Number(r[8])-395;d.yard.push(a.join(','))
 }
 const c=d.creatures.find(l=>l.startsWith('crocodile,')).split(',')
 for(const k of [1,4,7,11])move(c,k)
 c[14]=id;d.creatures.push(c.join(','))
 const actor=d.encounters.find(l=>l.startsWith('395,')).split(',')
 actor[0]=id;move(actor,2);d.encounters.push(actor.join(','))
 d.ecology.push(d.ecology.find(l=>l.startsWith('395,')).replace(/^395,/,id+','))
}
for(const [k,v] of Object.entries(d))fs.writeFileSync(file(k),v.join('\n'))
console.log(homes.length,'new crocodiles')
