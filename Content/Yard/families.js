// Bake the east-side neighborhood from the 0.26 yard. One day lasts 2160 seconds.
const fs=require('fs'),file=k=>__dirname+'/'+k+'.csv',read=k=>fs.readFileSync(file(k),'utf8').trim().split(/\r?\n/)
let yard=read('yard'),motion=read('motion'),creatures=read('creatures')
if(motion.length!==1062)throw Error('Build families only once, after suburbs')
const {PI,sin,cos,atan2,hypot}=Math,round=x=>+x.toFixed(5),daily=[],extra=[]
const base=read('gestures').map(r=>r.split(',').map(Number))
const track=()=>motion.push('0,0,0,0,0,0')
const lots=[77,57,37,12,-6,-23,-38,-52,-66,-79]
const people=yard.map(r=>r.split(',')).filter(a=>a.length===9&&+a[8]>=60&&+a[8]<=71)
const tones=['995642','edb088','804638','c18165'],shirts=['d45556','007e86','d29940','6560ae','c86631','426fab','498467']
function part(id,k,c,...a){yard.push([k,c,...a.map(round),id].join(','))}
function parent(i){
 const id=track();for(let j=1;j<12;j++)track()
 for(let [kind,c,...v] of people){
  const bone=+v.pop()-60
  if(c==='995642')c=tones[(i+(i>>1))%4]
  if(c==='d45556')c=shirts[(i*3)%shirts.length]
  if(c==='463238')c=['342633','a3754d','534334','29232b'][i%4]
  part(id+bone,kind,c,...v.map(Number))
 }
 creatures.push('awake,-.162,0,1.755,-.176,0,1.676,0,0,1.73,.34,0,0,.83,'+id)
 return id
}
// Pose slots 14 to 17 are freestyle, pushing a mower, lying down and driving.
for(let mode=14;mode<=17;mode++)for(let frame=0;frame<32;frame++){
 const t=frame*PI/16,v=base[(mode===17?224:mode===15||mode===14?32:0)+frame].slice()
 for(let b=0;b<12;b++){
  const j=b*6,[x,y,z,r,p,q]=v.slice(j,j+6)
  if(mode===16)v.splice(j,6,z-.95,y,-x+.15,0,p+PI/2,q)
  if(mode===14){
   v.splice(j,6,1-z,y,x*.21+.045+.02*sin(t),0,p-PI/2,q)
   if(b===1)v.splice(j,6,-.73,0,.126+.027*sin(t),0,-.46+.14*sin(t),.2*cos(t))
   if(b===8||b===10||b===9||b===11){
    const s=b>=10?1:-1,a=t+s*PI/2,fore=b%2
    v.splice(j,6,-.43+.326*fore*sin(a),s*.29,.071+.326*fore*cos(a),0,-a,0)
   }
   if(b===4||b===7)v[j+2]=.048+.08*sin(2*t+b)
  }
  if((mode===15||mode===17)&&b>=8){
   const fore=b%2
   v.splice(j,6,fore?-.22:0,(b<10?-1:1)*.27,(mode===15?1.43:.92)-(fore?.24:0),0,fore?1.1:.74,0)
  }
 }
 extra.push(v.map(round).join(','))
}
class Route{
 constructor(id,p,mode=0){this.id=id;this.keys=[];this.weather=null;this.at(0,p,mode)}
 at(t,p,mode=0,yaw=0){
  if(this.keys.length&&t<this.t-.001)throw Error('overlap '+[this.id,t,this.t])
  this.keys.push([t,...p,yaw,mode,...(this.weather||[0,0,0,0,0])]);this.t=t;this.p=p;return this
 }
 hold(t,m=0,yaw=0){return this.at(t,this.p,m,yaw)}
 to(p,speed=1.44,mode=1){
  const [x,y,z]=p.map((v,i)=>v-this.p[i]),duration=hypot(x,y,z)/speed
  if(duration<.001)return this
  this.hold(this.t,mode,atan2(-y,-x));return this.at(this.t+duration,p)
 }
 path(points,speed,mode){for(const p of points)this.to(p,speed,mode);return this}
 // Mark a whole optional outing so a storm cancels it without mid-route warps.
 fair(t,end){this.weather=[t,end,...this.p];this.hold(t);return this}
 finish(){
  let out=[]
  for(let k of this.keys){
   let prev=out.at(-1)
   if(prev&&Math.abs(prev[0]-k[0])<.0001)out.pop()
   out.push(k)
  }
  for(let j=0;j<out.length;j++){
   const k=out[j],next=out[j+1]
   daily.push([this.id,...k.map(round)].join(','))
   if(next&&next[0]-k[0]>.48&&Math.abs(next[4]-k[4])>.01){
    let u=1-.21/(next[0]-k[0])
    daily.push([this.id,...k.map((x,i)=>round(i<4?x+u*(next[i]-x):x))].join(','))
   }
  }
 }
}
function endFair(a,end){a.hold(end);a.weather=null;a.hold(end)}
function evening(a,p){
 a.hold(1870).to(p);a.hold(a.t,16);a.hold(2160,16);a.finish()
}
const {buildTown,trip,streets}=require('./town')
yard=yard.filter(row=>{
 const [kind,color,x,y]=row.split(',')
 if(kind!=='wood'&&kind!=='crown')return true
 return !(+x>109&&+x<156&&+y<85&&+y>-78||+x>88&&+x<=109&&streets.some(v=>Math.abs(v-y)<3.3))
})
buildTown(yard,fs,file('corridor'))
let remove=0,cars=0
yard=yard.filter(line=>{
 if(line.includes(',3.31,1.51,0.56')){remove=7;cars++}
 if(remove>0){remove--;return false}return true
})
if(cars!==6)throw Error('parked car count')
for(let i=0;i<10;i++){
 const y=lots[i],front=92+(i%2)*1.3,depth=12-i*.67,cx=front+depth/2,r=(13.1-i*.69)/2
 const door=[front-.45,y,.1],porch=[front+1.14,y,.2],entry=[89.36,y,.12],childBed=[cx-1.2,y+1.06,.51]
 part(0,'box','ac885e',cx-1.2,y+1.06,.344,1.62,.72,.31)
 part(0,'box',shirts[i%7],cx-1.2,y+1.06,.512,1.58,.7,.07)
 const seats=[[53,10.76],[53,2.24],[61,10.76],[61,2.24],[55,4.06],[55,8.94],[63,4.06],[63,8.94],[55,10.76],[63,2.24]]
 const [sx,sy]=seats[i],seat=[sx,sy,.08]
 const walk=[porch,door,entry,[89.36,15+.12*i,.12],[82,15+.12*i,.08],[69,16,.035],[48,16,.035],[48,6.5,.1],[51,6.5,.08],[sx,6.5,.08],seat]
 const student=new Route(620+i*12,childBed,16)
 student.hold(554+i*2).to(porch).hold(605+i*3).path(walk,1.44)
 student.hold(student.t,7,PI)
 for(let recess of [924,1126]){
  const start=recess+1.77*i,end=start+78
  student.fair(start,end).path([[sx,6.5,.08],[58,6.5,.08],[58,-1,.06]],1.65)
  for(let j=0;j<4;j++)student.to([56+(i%5)*1.19,-3.1-(j%2)*3.2-(i%2)*.8,.05],2.5)
  student.hold(start+54).path([[58,-1,.06],[58,6.5,.08],[sx,6.5,.08],seat],1.7)
  endFair(student,end);student.hold(end,7,PI)
 }
 student.hold(1355+i*2.32).path(walk.slice(0,-1).reverse(),1.38)
 student.hold(1580).to([cx-.47,y+.3,.19]).hold(1690).to(childBed)
 student.hold(student.t,16).hold(2160,16);student.finish()
 const idA=parent(2*i),idB=parent(2*i+1)
 const sofa=[cx+.8,y-.68,.626],bed=[cx+.45,y-2.05,.55]
 part(0,'box','935840',...bed.slice(0,2),.364,2.07,.94,.39)
 part(0,'box','d3d8ca',...bed.slice(0,2),.566,2.06,.96,.08)
 const a=new Route(idA,sofa,16),b=new Route(idB,bed,16)
 const home=[cx-1.51,y-.34,.2],kitchen=[cx-.57,y+.25,.2]
 a.hold(542+2*i).to(home);b.hold(570+i*1.7).to(kitchen)
 const outing=(r,idx,t,end,staff=false,office=false)=>trip(r,r===a?home:kitchen,porch,door,entry,idx,t,end,staff,office)
 if(i<6){
  const car=track(),color=shirts[(i+1)%7],pad=[front-1.99,y-r*.59,.09]
  part(car,'box',color,0,0,.52,3.37,1.52,.48)
  part(car,'box','232837',0,0,.8,1.98,1.31,.12)
  part(car,'box',color,.06,0,1.65,1.98,1.49,.08)
  for(let side of [-1,1]){
   for(let s of [-1,1]){
    part(car,'box',color,s*.96,side*.677,1.21,.093,.087,.93)
    part(car,'leaf','202432',s*1.08,side*.731,.33,.632,.24,.632)
    part(car,'grain','b5c4cd',s*1.08,side*.86,.33,.337,.032,.337)
   }
   part(car,'grain','fff3be',-1.685,side*.525,.554,.073,.31,.18)
   part(car,'grain','ec3636',1.685,side*.51,.56,.073,.32,.21)
  }
  const vehicle=new Route(car,pad)
  for(let start of [636+63*i,1304+63*i]){
   if(start>=1304){
    if(i===0)outing(a,0,758,1236,true)
    else outing(a,[0,0,1,2,3,4][i],965+24*i)
   }
   const handle=[pad[0],pad[1]+1.05,.12]
   a.hold(start-9).path([porch,door,handle],1.75).to([pad[0],pad[1],.406],1.6).hold(start,17)
   const lane=[[87.24,pad[1],.06],[87.24,80,.06],[86.85,81,.06],[86,81.26,.06],[85.12,80.92,.06],[84.76,80,.06],[84.76,-79,.06],[85.1,-80,.06],[86,-80.25,.06],[86.9,-80,.06],[87.24,-79,.06],[87.24,pad[1],.06],pad]
   // Outbound traffic uses both commercial avenues before returning by the houses.
   if(i%2===0)lane.splice(6,0,...[[84.76,68],[85.8,67],[111.9,67],[112.76,66],[112.76,48],[113.76,47],[132.8,47],[133.76,46],[133.76,-71.5],[132.76,-72.5],[85.76,-72.5],[84.76,-73.5]].map(p=>[...p,.06]))
   vehicle.hold(start)
   lane.forEach((p,j)=>{
    const speed=j===0||j===lane.length-1?2.56:hypot(...p.map((x,k)=>x-vehicle.p[k]))>6?7.5:2.9
    vehicle.to(p,speed);a.to([p[0],p[1],p[2]+.316],speed,17)
   })
   a.hold(a.t+.44).path([handle,door,porch,home],1.56)
  }
  vehicle.hold(2160).finish()
 }
 if(i<3){
  const poolX=front+depth+2.87
  for(let t of [985+i*14,1414+i*9]){
   if(t>1400)outing(b,i,1092+i*14)
   b.fair(t,t+64).path([[front+depth+.5,y,.18],[poolX,y,.233]])
   for(let lap=0;lap<7;lap++)b.to([poolX,y+(lap%2?2.43:-2.43),.226],.83,14)
   b.path([[poolX,y,.225],[front+depth+.5,y,.18],kitchen],1.66)
   endFair(b,t+64)
  }
 }
 if(i>=3&&i<=6){
  const dog=track(),hue=['aa6638','3a2b28','deb273','8f7150'][i-3]
  part(dog,'pet',hue,0,0,.385,.62,.24,.301)
  part(dog,'pet',hue,-.296,0,.545,.26,.265,.269)
  part(dog,'detail','f4e4c7',-.432,0,.512,.18,.158,.126)
  part(dog,'detail','241927',-.522,0,.521,.055,.092,.057)
  for(let s of [-1,1]){
   part(dog,'detail','201c29',-.39,s*.083,.58,.048,.038,.039)
   part(dog,'pet',hue,-.25,s*.105,.52,.087,.082,.19)
   for(let j of [-1,1])part(dog,'pet',hue,.18*j,s*.09,.186,.093,.08,.374)
  }
  part(dog,'detail','c63442',-.22,0,.453,.064,.293,.221)
  creatures.push('dog,-.39,0,.58,-.52,0,.52,0,0,.38,.27,.31,0,.38,'+dog)
  const kennel=[front-.65,y+1.02,.04],pet=new Route(dog,kennel)
  for(let t of [740+i*6,1394+(i-3)*7,1642+i*5]){
   if(t>1300&&t<1500)outing(b,i-2,851+(i-3)*8,1260+i*3,true)
   let sign=i===3||i===5?1:-1
   let route=[entry,[89.32,y+sign*24,.12],[89.36,y,.12]]
   b.fair(t,t+69).path([porch,door],1.55).hold(t+8)
   pet.fair(t,t+69).hold(t+8)
   for(const p of route){
    b.to(p,1.11)
    let next=[p[0]+.43,p[1]+sign*.63,.12]
    pet.to(next,hypot(...next.map((x,j)=>x-pet.p[j]))/(b.t-pet.t))
   }
   b.path([door,porch,kitchen]);pet.to(kennel)
   endFair(pet,t+69);endFair(b,t+69)
  }
  pet.hold(2160).finish()
 }
 if(i>=6){
  if(i===6||i===8)outing(a,i===6?4:6,693,810,false,true)
  const mower=track(),px=front+depth+1.35
  const garage=[px,y-r+.94,.035],tool=new Route(mower,garage)
  part(mower,'box','dc4327',-.81,0,.17,.71,.54,.19)
  part(mower,'box','303e42',-.8,0,.337,.41,.34,.19)
  for(let s of [-1,1]){
   for(let j of [-1,1])part(mower,'leaf','212129',-.82+j*.23,.28*s,.112,.213,.105,.213)
   part(mower,'box','465054',-.555,.22*s,.57,.043,.044,.68)
  }
  part(mower,'box','2c3335',-.555,0,.94,.065,.58,.065)
  for(let t of [886+(i-6)*12,1414+(i-6)*6]){
   if(t>1400)outing(a,i-2,1020+8*i)
   a.fair(t,t+75).path([[front+depth+.48,y,.04],garage],1.7).hold(t+9)
   tool.fair(t,t+75).hold(t+9)
   for(let j=0;j<6;j++){
    let p=[px+.56*j,y+(j%2?-1:1)*(r-.94),.035]
    a.to(p,.94,15);tool.to(p,.94)
   }
   a.to(garage);tool.to(garage);a.path([[front+depth+.48,y,.04],home],1.6)
   endFair(a,t+75);endFair(tool,t+75)
  }
  tool.hold(2160).finish()
 }
 if(i>=7)outing(b,i-2,740+5*i,1320,true)
 if(i===7||i===9)outing(a,i===7?4:6,1530,1700,false,true)
 if(i===0||i===3)outing(a,i===0?0:3,1570,1710,true)
 if(i===2)outing(b,3,1510)

 evening(a,sofa);evening(b,bed)
}
for(let [name,rows] of Object.entries({yard,motion,creatures,daily,houseposes:extra}))fs.writeFileSync(file(name),rows.join('\n'))
console.log('Baked',motion.length,'tracks',daily.length,'keyframes')

