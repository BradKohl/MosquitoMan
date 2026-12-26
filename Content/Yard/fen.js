// West fen, baked after families. The roster is appended so old relationship IDs stay stable.
const fs=require('fs'),file=k=>__dirname+'/'+k+'.csv',read=k=>fs.readFileSync(file(k),'utf8').trim().split(/\r?\n/)
let motion=read('motion'),creatures=read('creatures'),encounters=read('encounters'),ecology=read('ecology'),corridor=read('corridor')
if(motion.length!==1316||ecology.length!==321)throw Error('Unexpected base set')
let yard=read('yard').filter(l=>{
 const [k,c,x,y]=l.split(',')
 return !((k==='wood'||k==='crown')&&x<-89&&x>-151&&y<54&&y>-61)
})
const {sin,cos,PI,hypot,atan2}=Math,tau=2*PI,fmt=v=>typeof v==='number'?+v.toFixed(5):v
let seed=8341
const rand=()=>((seed=seed*16807%2147483647)/2147483647)
const add=(...v)=>yard.push(v.map(fmt).join(',')),leaf=(...v)=>add('leaf',...v),box=(...v)=>add('box',...v)
function limb(c,x,y,z,dx,dy,dz,d){add('wood',c,x+dx/2,y+dy/2,z+dz/2,d,d,hypot(dx,dy,dz),dx,dy,dz)}
box('516338',-139.5,-1,-.12,39,178,.24)
const pools=[[-103,35,13,15],[-122,22,15,17],[-112,2,19,14],[-133,-13,14,18],[-111,-30,19,15],[-128,-46,17,12]]
for(let j=-118;j<105;j++)corridor.push(j+',-298,-178')
// A chain of backwaters below the rocky headwaters.
for(let i=0;i<7;i++)add('water','578985',-69-5.06*i,51-2.29*i,.057,8.16,6.07,.116)
for(const [x,y,a,b] of pools){
 add('water','497573',x,y,.061,2*a,2*b,.123)
 for(let j=0;j<35;j++){
  let t=tau*j/35,X=x+a*.94*cos(t),Y=y+b*.94*sin(t)
  for(let d=0;d<3;d++){
   let h=.45+rand()*.83,u=X+rand()*.48,v=Y+rand()*.42
   limb(d?'719147':'527441',u,v,.09,.07,-.06,h,.034)
   if(d===0)leaf('8e4e2c',u+.07,v-.06,.09+h,.073,.073,.32)
  }
  let u=x+(X-x)*(.48+.46*rand()),v=y+(Y-y)*(.54+.43*rand())
  leaf(j%2?'71954f':'3b794f',u,v,.135,.73,.66,.042)
  if(j%4===0){
   for(let q=0;q<7;q++)leaf(j%8?'ffb4cb':'eee5e2',u+.067*cos(q*tau/7),v+.067*sin(q*tau/7),.19,.115,.106,.096)
   leaf('ffc249',u,v,.23,.11,.11,.09)
  }
 }
 for(let j=0;j<8;j++){
  let t=tau*(j+.5)/8,u=x+cos(t)*a*.91,v=y+sin(t)*b*.91,h=5+rand()*7
  limb('604437',u,v,.01,.1,.1,h,.68)
  for(let k=0;k<6;k++){
   let C=cos(k*tau/6),S=sin(k*tau/6)
   limb('795337',u,v,1.59,C*1.24,S*1.24,-1.48,.35)
   limb('594335',u+1.69*C,v+1.69*S,.05,.05,0,.28+rand()*.75,.18)
   limb('584037',u,v,h*.57,C*2,S*2,h*.31,.22)
   add('crown',k%2?'355c42':'4b7242',u+2*C,v+2*S,h*.89,3.8,3.26,2.34)
   for(let d=0;d<2;d++)leaf('889872',u+(2+d*.23)*C,v+(2+d*.23)*S,h*.89-1.41,.14,.17,1.7+rand()*2.2)
  }
 }
}
// Broken boardwalk and a hidden amber relic in a ring of roots.
for(let j=0;j<46;j++){
 const x=-90-j*.51
 if(j===21||j===22)continue
 box(j%3?'956b4a':'785039',x,2,.86,.49,1.85,.116)
 for(let s of [-1,1])if(j%5===0)limb('523d34',x,2+s*.85,.04,0,0,1.38,.16)
}
add('relic','ffc452',-111.7,2,.47,.095,.095,.13)
for(let k=0;k<6;k++)limb('63412b',-111.7+.58*cos(k),2+.58*sin(k),.12,-.2*cos(k),-.2*sin(k),.65,.115)
const specs={bullfrog:[4,1,1.5,1.8,.34,.22],terrapin:[32,1,1.56,.56,.24,0],spoonbill:[0,12,2.2,1.3,.75,0],firefly:[1,0,1.32,1.7,.045,.35]}
function spawn(k,x,y,z,phase){
 const id=motion.length+1,fly=k==='firefly',bird=k==='spoonbill',frog=k==='bullfrog',radius=fly?.02:bird?.29:frog?.168:.255
 const path=['R',0,0],period=fly?5:bird?18:12
 for(let j=0;j<24*period;j++){
  const t=j/24,u=tau*t/period+phase,a=fly?1.36:bird?1.83:.83,b=fly?.82:.58
  path.push(...[x+a*cos(u),y+b*sin(u),z+(fly?.28*sin(u*3):frog?.021*sin(u*5):.009*sin(u*6)),atan2(b*cos(u),-a*sin(u)),0].map(fmt))
 }
 motion.push(path.join(','))
 const record=[id,1,0,0,0,fly?.26:bird?2.3:.85,1.6,.19]
 for(let i=0;i<99;i++)record.push(0,0,fmt((fly?.05:.023)*sin(PI*(i%33)/32)**2),fmt(.13*sin(tau*(i%33)/32)))
 encounters.push([...record,0].join(','));ecology.push([id,k,...specs[k]].join(','))
 function p(c,a,b,d,w,h,l,kind='grain'){add(kind,c,a,b,d,w,h,l,id)}
 if(fly){
  p('413733',0,0,0,.038,.019,.018);p('ecff4e',-.02,0,0,.027,.024,.024)
  for(let s of [-1,1])p('b3ded7',0,s*.015,.009,.032,.019,.01)
  return
 }
 const nose=bird?[.57,0,.21]:frog?[.19,0,.017]:[.34,0,.04]
 creatures.push([k,bird?.32:nose[0]-.051,0,bird?.23:.084,...nose,0,0,0,radius,-radius*.7,0,0,id].map(fmt).join(','))
 if(bird){
  p('ef8b9a',0,0,0,.62,.29,.37,'pet');p('ffe2ce',.21,0,.14,.16,.14,.37,'pet')
  p('fff1dc',.31,0,.26,.22,.18,.19,'pet');p('804c48',.5,0,.216,.34,.049,.051);p('664645',.67,0,.209,.122,.111,.04)
  for(let s of [-1,1]){
   p('241a29',.338,s*.087,.284,.028,.024,.025);p('bc345b',-.09,s*.122,.03,.52,.117,.211,'pet')
   p('87454c',0,.084*s,-.284,.038,.04,.58,'pet')
  }
 }else{
  p(frog?'678634':'485636',0,0,0,frog?.335:.52,frog?.251:.398,.206,'pet')
  p(frog?'85a142':'679162',frog?.106:.26,0,.034,.188,.175,.122,'pet')
  if(!frog)for(let j=-1;j<=1;j++)p('9e7b3b',j*.115,0,.082,.114,.24,.059)
  for(let s of [-1,1]){
   p('201824',frog?.146:.293,.058*s,.084,.031,.034,.034)
   p(frog?'48682a':'5e813d',-.086,s*.13,0,.189,.1,.089,'pet')
   p('91a555',.098,s*.12,-.05,.068,.135,.074,'pet')
  }
 }
}
for(let i=0;i<5;i++){
 const [x,y]=pools[i]
 spawn('bullfrog',x,y,.191,i)
 if(i%2===0)spawn('terrapin',x-3,y+2,.166,i)
 if(i<3)spawn('spoonbill',x+3,y-.66,.615,i)
}
for(let j=0;j<14;j++){
 const [x,y]=pools[j%5];spawn('firefly',x+.37*sin(j),y+.38*cos(j),.64+.084*(j%4),j*.9)
}
for(const [key,rows] of Object.entries({motion,creatures,encounters,ecology,corridor,yard}))fs.writeFileSync(file(key),rows.join('\n'))
console.log('West fen',motion.length,ecology.length,yard.length)
