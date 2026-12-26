// Build a shared circulation and feeding map on the moving ellipsoids in yard.csv.
const fs=require('fs'),read=name=>fs.readFileSync(__dirname+'/'+name+'.csv','utf8').trim().split(/\r?\n/).map(s=>s.split(','))
const creatures=read('creatures'),spans=new Map(read('encounters').map(a=>[+a[0],+a[1]])),parts=[],paths=[],covered=new Set()
for(const row of read('yard')){
 const [kind,color]=row,track=row.length===9?+row[8]:0
 const [x,y,z,w,d,h]=row.slice(2,8).map(Number)
 const edible=['host','snake','pet'].includes(kind)
 if(!edible&&!['lizard','skink','glider','bird','spider','bat'].includes(kind)&&
    !(track&&kind==='leaf'&&['ecb592','86c8c2','418383','35405c','364260','f49a35','287997','d45556','4e4295'].includes(color))&&
    !(track&&kind==='detail'&&['577537','6e8b37','a6ba46'].includes(color)))continue
 let owner=-1,best=Infinity
 for(let [i,c] of creatures.entries()){
  const base=+c[14]
  if(track){
   let span=c[0]==='awake'?12:spans.get(base)||1
   if(!base||track<base||track>=base+span)continue
  }else if(base||kind!==c[0])continue
  const dist=Math.hypot(x-c[7],y-c[8],z-c[9])
  if(dist<best){best=dist;owner=i}
 }
 if(owner<0&&!edible)continue
 let type=owner<0?'pet':creatures[owner][0]
 if(type==='damselfly')continue
 if(owner>=0)covered.add(owner)
 let rate=({awake:1.23,sleeper:.97,infant:1.9,bear:.91,dog:1.58,cat:2.21,bird:3.4,rabbit:3.1,bee:4.2,crocodile:.68,trout:1.52,ibex:1.19,egret:2.52,frog:1.24,turtle:.53,damselfly:4.6})[type]||1.84
 parts.push([track,0,x,y,z,w/2,d/2,h/2,rate,owner].join(','))
}
for(const [i,c] of creatures.entries())if(c[0]!=='damselfly'&&!covered.has(i))throw Error('missing circulation '+i+' '+c[0])
// Paired curved trunks with alternating tapered forks in normalized ellipsoid space.
const {sin,cos,PI,sqrt}=Math
function point(t,a){
 let r=sqrt(1-t*t)
 return [t,r*cos(a),r*sin(a)]
}
// The final column identifies artery (4), vein (2) or capillary (1).
// Keep trunks first so distant subjects can skip every finer segment.
function segment(a,b,width,lag,type){paths.push([...a,...b,width,lag,type].map(x=>x.toFixed(5)).join(','))}
const az=(t,j)=>j*PI/3+.115*sin(5*t+j)+.054*sin(11*t-j*2)
for(let j=0;j<6;j++){
 const venous=j%2
 for(let i=0;i<24;i++){
  const t=(i-12)*.08,u=t+.08
  segment(point(t,az(t,j)),point(u,az(u,j)),venous?.82:1,venous?.78-.21*Math.abs(t):.21*Math.abs(t),venous?2:4)
 }
}
const beds=[]
for(let j=0;j<6;j++)for(let i=0;i<5;i++){
 const t=(i-2)*.32+(j%2?.08:0),dir=(j+i)%2?1:-1
 const left=az(t,j),right=az(t,(j+1)%6)+(j===5?2*PI:0)
 function tip(side){
  const vein=(j+side)%2
  let x=t,a=side?right:left
  for(let k=1;k<=4;k++){
   const u=k/4,y=t+dir*(.094*u+.026*sin(5*u+side)),b=(side?right:left)+(side?-1:1)*(right-left)*(.36*u+.04*sin(6*u))
   segment(point(x,a),point(y,b),.69-.35*u,vein?.78-.21*Math.abs(t)-u*.12:.21*Math.abs(t)+u*.12,vein?2:4)
   x=y;a=b
  }
  return [x,a]
 }
 beds.push([tip(0),tip(1),j%2])
}
// Two fine winding channels branch and rejoin at each exchange bed.
for(const [a,b,reverse] of beds)for(const sign of [-1,1]){
 let p=point(...a)
 for(let k=1;k<=6;k++){
  const u=k/6,y=a[0]+(b[0]-a[0])*u+sign*.048*sin(PI*u)+.009*sin(4*PI*u)
  const q=point(y,a[1]+(b[1]-a[1])*u)
  segment(p,q,.19,.29+.18*(reverse?1-u:u),1)
  p=q
 }
}
fs.writeFileSync(__dirname+'/vascular.csv',parts.join('\n'))
fs.writeFileSync(__dirname+'/pulse.csv',paths.join('\n'))
console.log(parts.length,'shapes',covered.size,'subjects',paths.length,'segments')
