// Build a visual-only circulation layer on the moving ellipsoids in yard.csv.
const fs=require('fs'),read=name=>fs.readFileSync(__dirname+'/'+name+'.csv','utf8').trim().split(/\r?\n/).map(s=>s.split(','))
const creatures=read('creatures'),parts=[],paths=[],covered=new Set()
for(const row of read('yard')){
 const [kind,color]=row,track=row.length===9?+row[8]:0
 const [x,y,z,w,d,h]=row.slice(2,8).map(Number)
 const bee=color==='302528'&&track&&w>.05
 if(!bee&&!['pet','host','snake','lizard','skink','glider','bird','spider'].includes(kind)&&
    !(track&&kind==='leaf'&&['ecb592','86c8c2','418383','35405c','364260','f49a35','287997','d45556','4e4295'].includes(color))&&
    !(track&&kind==='detail'&&['577537','6e8b37','a6ba46'].includes(color)))continue
 let owner=-1,best=Infinity
 for(let [i,c] of creatures.entries()){
  const base=+c[14]
  if(track){
   let span=({awake:12,dog:4,cat:4,glider:3,bear:3})[c[0]]||1
   if(!base||track<base||track>=base+span)continue
  }else if(base||kind!==c[0])continue
  const dist=Math.hypot(x-c[7],y-c[8],z-c[9])
  if(dist<best){best=dist;owner=i}
 }
 if(owner<0&&!bee)continue
 covered.add(owner)
 let type=bee?'bee':creatures[owner][0]
 let rate=({awake:1.23,sleeper:.97,infant:1.9,bear:.91,dog:1.58,cat:2.21,bird:3.4,rabbit:3.1,bee:4.2})[type]||1.84
 parts.push([track,kind==='bird'?(color==='695659'?2:1):0,x,y,z,w/2,d/2,h/2,rate,owner].join(','))
}
for(const [i,c] of creatures.entries())if(!covered.has(i))throw Error('missing circulation '+i+' '+c[0])
// Paired curved trunks with alternating tapered forks in normalized ellipsoid space.
const {sin,cos,PI,sqrt}=Math
function point(t,a){
 let r=sqrt(1-t*t)
 return [t,r*cos(a),r*sin(a)]
}
function segment(a,b,width,lag){paths.push([...a,...b,width,lag].map(x=>x.toFixed(5)).join(','))}
for(let j=0;j<5;j++){
 let angle=t=>j*2*PI/5+.13*sin(5*t+j)+.075*sin(11*t-j*2)
 for(let i=0;i<16;i++){
  let t=-.96+.12*i
  segment(point(t,angle(t)),point(t+.12,angle(t+.12)),j%2?.82:1,Math.abs(t)*.21)
  if(i%3===2&&i<15){
   let a=angle(t),p=point(t,a),sign=i%2?1:-1
   for(let k=1;k<=4;k++){
    let u=k/4,s=t+.21*u,az=a+sign*(.58*u+.06*sin(5*u+j))
    let q=point(s,az)
    segment(p,q,.73-.36*u,.21*Math.abs(t)+u*.1)
    if(k===2)segment(q,point(s-.11,az+.18*sign),.33,.28)
    p=q
   }
  }
 }
}
fs.writeFileSync(__dirname+'/vascular.csv',parts.join('\n'))
fs.writeFileSync(__dirname+'/pulse.csv',paths.join('\n'))
console.log(parts.length,'shapes',covered.size,'subjects',paths.length,'segments')
