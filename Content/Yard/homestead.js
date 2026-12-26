// Offline extension. Rebuild static scenery and append linked character tracks after gladeFauna.
const fs=require('fs'),file=k=>__dirname+'/'+k+'.csv',read=k=>fs.readFileSync(file(k),'utf8').trim().split(/\r?\n/)
const {sin,cos,hypot,PI}=Math,fmt=x=>+x.toFixed(5)
const rows=[]
function part(k,c,...p){rows.push([k,c,...p.map(fmt)].join(','))}
const box=(...p)=>part('box',...p),leaf=(...p)=>part('leaf',...p)
function beam(c,a,b,r){
 let d=b.map((v,i)=>v-a[i])
 part('wood',c,...a.map((v,i)=>v+d[i]/2),r,r,hypot(...d),...d)
}
function strip(k,c,a,b,w,h,overlap=0){
 const d=b.map((v,i)=>v-a[i])
 part(k,c,...a.map((v,i)=>v+d[i]/2),hypot(...d)+overlap,w,h,...d)
}
// Branch from the campsite dirt road at its western bend.
const road=[[-12,24,.026],[-25,21,.018],[-39,9,.018],[-43,-7,.018],[-50,-24,.018],[-54,-37,.018],[-64,-50,.018],[-76,-55,.018],[-83,-55,.018]]
for(let i=1;i<road.length;i++){
 const a=road[i-1],b=road[i],dx=b[0]-a[0],dy=b[1]-a[1],l=hypot(dx,dy)
 strip('run','b78350',a,b,3.24,.052,.69)
 for(let s of [-.85,.85]){
  let shift=([x,y,z])=>[x+s*dy/l,y-s*dx/l,z+.028]
  strip('trim','97623f',shift(a),shift(b),.24,.005)
 }
}
function fence(a,b){
 let n=Math.ceil(hypot(a[0]-b[0],a[1]-b[1])/2.1)
 for(let i=0;i<=n;i++)box('896041',a[0]+(b[0]-a[0])*i/n,a[1]+(b[1]-a[1])*i/n,.56,.135,.135,1.12)
 for(let h of [.47,.9])beam('d3ab73',[...a,h],[...b,h],.11)
}
for(let [a,b] of [[[-80,-59],[-80,-68]],[[-80,-68],[-68,-68]],[[-68,-68],[-68,-59]],[[-68,-59],[-74,-59]],[[-77,-59],[-80,-59]]])fence(a,b)
// Open hay barn, loft, divided lights and gable trim.
for(let s of [-1,1]){
 box('a73428',-88,-55+4*s,2,10,.16,4)
 for(let i=0;i<11;i++)box('c84b34',-93+i,-55+4*s,2,.09,.25,4)
 for(let x of [-93,-83]){
  box('b73929',x,-55+2.95*s,2,.17,2.1,4)
  box('fff0ce',x,-55+1.94*s,2,.24,.15,4)
  box('fff0ce',x,-55+3.96*s,2,.24,.15,4)
  beam('efd9b1',[x+.12,-55+2.1*s,.16],[x+.12,-55+3.8*s,3.75],.12)
  beam('efd9b1',[x+.12,-55+3.8*s,.16],[x+.12,-55+2.1*s,3.75],.12)
  strip('run','fff0ce',[x,-55+4.32*s,3.93],[x,-55,6.37],.31,.19)
 }
 strip('run','394356',[-88,-55+4.36*s,3.93],[-88,-55,6.37],10.65,.17,.06)
}
for(let x of [-93,-83]){
 box('fff0ce',x,-55,3.94,.3,8,.19)
 for(let i=0;i<12;i++)for(let s of [-1,1]){
  let w=(12-i)*.33
  if(i<7)w-=.85
  box('b73929',x,-55+s*(w*.5+(i<7?.85:0)),4.1+i*.19,.18,w,.2)
 }
}
box('825036',-90,-55,3.76,5.7,8,.15)
for(let i=0;i<15;i++){
 let x=-92+1.32*(i%4),y=-58.16+Math.floor(i/4)%2,z=i>=8?4.21:.39
 box('dfae46',x,y,z,1.25,.9,.76)
 for(let s of [-1,1])box('976131',x+s*.41,y,z,.036,.92,.78)
}
beam('a5b3b4',[-89,-48,0],[-89,-48,7],3.35)
leaf('99332a',-89,-48,7,3.44,3.44,2.2)
for(let i=1;i<9;i++)beam('677779',[-89,-48,i*.8],[-89,-48,i*.8+.065],3.43)
for(let i=0;i<8;i++){
 let x=-80+i*1.6
 box('855535',x,-47,.039,1.19,8.4,.078)
 for(let j=0;j<10;j++){
  let y=-50.75+j*.83,h=1.25+.31*sin(i*5+j*1.5)
  beam('739538',[x,y,.05],[x,y,h],.044)
  for(let s of [-1,1])beam('98b53d',[x,y,h*.32],[x+s*.39,y+.1,h*.76],.1)
  leaf('ffd04a',x+.073,y,.8*h,.126,.145,.32)
  leaf('d3a25a',x,y,h,.06,.06,.28)
 }
}
box('756556',-78,-66,.26,3,1.45,.52)
part('water','53a6b2',-78,-66,.52,2.84,1.32,.09)
for(let i=0;i<4;i++)beam('cfa151',[-89+2.1*i,-64,.83],[-89+2.1*i,-62.2,.83],1.65)
// Fan palms, cattails and violet pickerelweed on the shallow pool margins.
const pools=[[-173,6],[-200,22],[-226,10],[-244,-17],[-210,-30],[-174,-32],[-241,37],[-175,39]]
for(const [i,[x,y]] of pools.entries()){
 let X=x+10,Y=y-11
 beam('846440',[X,Y,0],[X-.38,Y,4.6],.32)
 for(let j=0;j<11;j++){
  let a=j*2.4,u=cos(a),v=sin(a)
  beam('5e963f',[X-.38,Y,4.6],[X+u*1.5-.38,Y+v*1.5,5+.4*sin(j)],.159)
  for(let k=-2;k<=2;k++)beam(k%2?'799f3e':'487c39',[X+u*1.2-.38,Y+v*1.2,4.91+.34*sin(j)],[X+u*2.17-v*k*.24-.38,Y+v*2.17+u*k*.24,4.65+.55*sin(j)],.17)
 }
 for(let j=0;j<58;j++){
  let a=(j%10)*.021+Math.floor(j/10)*1.09+i*.44,X1=x+(16+.33*sin(j))*cos(a),Y1=y+(11+.5*cos(j*4))*sin(a)
  let h=.75+.37*sin(j*4.17)
  beam('71923f',[X1,Y1,.05],[X1,Y1,h],.024)
  if(j%4)beam('833f22',[X1,Y1,h-.04],[X1,Y1,h+.19],.058)
  else for(let k=0;k<5;k++)leaf(k%2?'cb9bff':'8871de',X1+.026*cos(k*2),Y1+.026*sin(k*2),h+.047*k,.11-.012*k,.09,.068)
 }
}
fs.writeFileSync(file('homestead'),rows.join('\n'))
const data=Object.fromEntries(['yard','motion','creatures','encounters','ecology'].map(k=>[k,read(k)]))
if(data.motion.length!==1485)throw Error('Expected the original six glade crocodiles. Run once after gladeFauna.js.')
const shapes=data.yard.map(l=>l.split(',')).filter(a=>a.length===9)
function append(a){data.yard.push(a.join(','))}
function transplant(src,x,y,z,name){
 const id=data.motion.length+1
 const act=data.encounters.find(l=>l.startsWith(src+',')).split(',')
 const dx=x-act[2],dy=y-act[3],dz=z-act[4],count=+act[1]
 function move(a,j){a[j]=fmt(+a[j]+dx);a[j+1]=fmt(+a[j+1]+dy);if(j)a[j+2]=fmt(+a[j+2]+dz)}
 for(let j=0;j<count;j++){
  const a=data.motion[src-1+j].split(',').map(Number),n=(a.length-2)/4
  if(!Number.isInteger(n))throw Error('Invalid track')
  move(a,0)
  const cut=2+4*((id*37)%n)
  data.motion.push([...a.slice(0,2),...a.slice(cut),...a.slice(2,cut)].join(','))
 }
 for(const r of shapes)if(+r[8]>=src&&+r[8]<src+count){
  const a=r.slice();move(a,2);a[8]=id+Number(r[8])-src
  if(src===403){
   if(a[1]==='ffac26'){
    a[1]=name==='ibis'?'ef6845':'626070'
    append(['grain',a[1],fmt(+a[2]+.128),a[3],fmt(+a[4]-.027),.102,name==='ibis'?.032:.124,.037,a[8]])
   }else if(name==='spoonbill'&&['fff6e0','fffcee','e4e7db'].includes(a[1]))a[1]=a[1]==='e4e7db'?'db4d79':'ff9fab'
  }
  append(a)
 }
 const c=data.creatures.find(l=>+l.split(',')[14]===src).split(',')
 for(let j of [1,4,7,11])move(c,j)
 c[0]=name;c[14]=id;data.creatures.push(c.join(','))
 act[0]=id;move(act,2);data.encounters.push(act.join(','))
 const eco=data.ecology.find(l=>l.startsWith(src+',')).split(',')
 eco[0]=id;eco[1]=name;data.ecology.push(eco.join(','))
}
for(let i=0;i<8;i++){
 let [x,y]=pools[i],s=i%2?-1:1
 if(i>=2)transplant(395,x+7*s,y-4,.228,'crocodile')
 transplant(364,x-11*s,y+5,.209,'frog')
 if(i%2)transplant(374,x+10,y+6,.2,'turtle')
 transplant(403,x+12*s,y+3,.773,i%2?'ibis':'spoonbill')
}
// Dairy cows and chickens use rigid local poses, keeping the head and wings attached.
function track(seconds,sample){
 let a=['R',0,0]
 for(let i=0;i<seconds*24;i++)a.push(...sample(i*2*PI/(seconds*24)).map(fmt))
 data.motion.push(a.join(','));return data.motion.length
}
for(let i=0;i<3;i++){
 const x=-78+i*3.74,y=-61.5-i%2*3.6,coat=['f1e5d3','a55632','eae3d9'][i]
 const id=track(20,t=>[x,y,1.07+.009*sin(t*7),.18+2.45*i+.04*sin(t),0])
 const head=track(20,t=>{
  let yaw=.18+2.45*i+.04*sin(t),bite=(1+cos(3*t+i))*.39
  return [x+1.08*cos(yaw),y+1.08*sin(yaw),1.18-bite,yaw,0]
 })
 const p=(c,a,b,z,w,d,h,j=id,k='pet')=>append([k,c,a,b,z,w,d,h,j])
 p(coat,0,0,0,1.99,.79,.93)
 p(coat,.8,0,-.108,.56,.59,.74)
 p(coat,.014,0,0,.59,.45,.51,head)
 p('ee9e90',.254,0,-.109,.3,.41,.23,head)
 for(let s of [-1,1]){
  for(let q of [-1,1]){
   p(coat,.645*q,.233*s,-.51,.21,.21,1.075)
   p('332d28',.65*q,.233*s,-.982,.21,.19,.18,id,'grain')
  }
  p('252124',.13,.181*s,.078,.072,.072,.072,head,'grain')
  p('52423a',.385,.094*s,-.073,.034,.05,.045,head,'grain')
  p(coat,-.14,.263*s,.15,.16,.29,.09,head)
  p('352e29',s*.34,.338*s,.058,.54,.112,.49,id,'grain')
 }
 data.creatures.push(['cow',.135,.18,.078,.38,0,-.073,0,0,0,.51,-.63,0,0,id].join(','))
 const a=data.encounters.find(v=>v.startsWith('332,')).split(',');a.splice(0,5,id,2,0,0,0);data.encounters.push(a.join(','))
 data.ecology.push([id,'cow',0,0,0,.4,1,0].join(','))
}
for(let i=0;i<4;i++){
 const id=data.motion.length+1
 for(let j=0;j<3;j++)track(14+i,t=>{
  let u=t+i*1.57
  return [-80+1.35*cos(u),-55.35+1.6*sin(u),.23+.018*sin(18*t),Math.atan2(1.6*cos(u),-1.35*sin(u)),[0,1,-1][j]*(1.29-.15*sin(13*t))]
 })
 for(let a of shapes)if(+a[8]>=523&&+a[8]<526)append([...a.slice(0,8),id+(+a[8]-523)])
 for(let k of ['creatures','encounters','ecology'])data[k].push(data[k].find(l=>k==='creatures'?+l.split(',')[14]===523:l.startsWith('523,')).replace(k==='creatures'?/523\.0000$/:/^523/,id))
}
for(const [k,v] of Object.entries(data))fs.writeFileSync(file(k),v.join('\n'))
console.log(data.motion.length,data.creatures.length,data.encounters.length,data.ecology.length)
