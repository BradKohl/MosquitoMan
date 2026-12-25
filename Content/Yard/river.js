// Shared river and roads. The centre lines are also used to reserve corridors in the forest.
const {PI,sin,cos,hypot,abs,min,max}=Math, tau=2*PI
const bed=x=>52+min(1,abs(x)/14)*(2.4*sin(.16*x)+1.45*sin(.32*x))
const paved=y=>y<12||y>34&&y<70?0:y<34?2*sin((y-12)*PI/22)**2:2.8*sin((y-70)*PI/19)**2
const dirt=y=>y<39?-12*sin(PI*(y-9)/30)**2:y>65?-9*(1-cos(PI*(y-65)/23))/2:0
const bend=y=>44+2*sin(.18*(y-60))
const fork=(y,s)=>bend(y)+s*max(0,y-76)*.39+sin(.38*y+s)*min(1,max(0,(y-76)/6))
function clear(x,y){
 return (y>3&&y<90&&(abs(x-paved(y))<4||abs(x-dirt(y))<3))||
  (x>-1&&x<8&&abs(y-6.5)<3)||(x>=-76&&x<=46&&abs(y-bed(x))<7)||
  (y>=49&&y<90&&abs(x-bend(y))<7+max(0,y-76)*.42)||hypot(x+68,y-52)<15
}
function build(rows,put,add,motion){
 let seed=13971
 const r=()=> (seed=seed*16807%2147483647)/2147483647
 const choose=a=>a[Math.floor(r()*a.length)]
 const rock=['59616a','727678','887f72','796d65','afa68b'],green=['457540','638b3b','96ae45','375d39']
 const box=(...p)=>put('box',...p),orb=(...p)=>put('leaf',...p),g=(...p)=>put('grain',...p)
 function tracked(id,k,c,...args){put(k,c,...args);rows[rows.length-1]+=','+id}
 function log(c,a,b,w){
  let d=b.map((v,i)=>v-a[i])
  put('wood',c,...a.map((v,i)=>v+d[i]/2),w,w,hypot(...d),...d)
 }
 function strip(kind,c,a,b,width,h,pad=.02){
  const d=b.map((v,i)=>v-a[i])
  put(kind,c,(a[0]+b[0])/2,(a[1]+b[1])/2,(a[2]+b[2]-h)/2,hypot(...d)+pad,width,h,...d)
 }
 function path(point,a,b,step,paint){
  for(let t=a;t<b-.0001;t+=step)paint(point(t),point(min(b,t+step)),t)
 }
 function offset(a,b,t,d,h){
  const dx=b[0]-a[0],dy=b[1]-a[1],l=hypot(dx,dy)
  return [a[0]+t*dx-d*dy/l,a[1]+t*dy+d*dx/l,a[2]+t*(b[2]-a[2])+h]
 }
 function stripe(a,b,d,w,c,h,t=0,u=1){
  strip('trim',c,offset(a,b,t,d,h),offset(a,b,u,d,h),w,.004,0)
 }
 function road(a,b,t,sand){
  const w=sand?2.15:3.8
  strip('run',sand?'c18a52':'51545b',a,b,w,.06,.23)
  for(let s of [-1,1]){
   stripe(a,b,s*(w/2-.126),sand?.31:.062,sand?'986438':'fef0cb',.006)
   stripe(a,b,s*(w/2+.106),.34,sand?'a17345':'948271',-.009)
  }
  if(!sand&&Math.round(t*2)%6<3)stripe(a,b,0,.071,'ffc748',.007)
  if(sand)for(let k=0;k<4;k++)g('dfb778',...offset(a,b,r(),(r()-.5)*w,.008),.06,.043,.022)
 }
 path(x=>[x,6.5,.045],0,8,.5,(a,b,t)=>road(a,b,t,false))
 for(let [lo,hi] of [[6.5,38],[66,89]]){
  path(y=>[paved(y),y,.046],lo,hi,.5,(a,b,t)=>road(a,b,t,false))
  path(y=>[dirt(y),y,.034],max(lo,9),hi,.5,(a,b,t)=>road(a,b,t,true))
 }
 // Raised two-lane bridge, guardrails, stone piers, timber cross braces.
 const z=y=>.046+1.88*min(1,(y-38)/7,(66-y)/7)
 for(let [a,b] of [[38,45],[45,59],[59,66]]){
  let p=[0,a,z(a)],q=[0,b,z(b)]
  strip('run','555363',p,q,4.38,.18,.055)
  for(let s of [-1,1]){
   stripe(p,q,s*1.8,.072,'fff4c5',.009)
   log('713729',[s*2.08,a,z(a)+.65],[s*2.08,b,z(b)+.65],.111)
   log('bf6031',[s*2.08,a,z(a)+.33],[s*2.08,b,z(b)+.33],.066)
   log('58372c',[s*2.07,a,z(a)-.18],[s*2.07,b,z(b)-.18],.21)
  }
  for(let y=a;y<b;y+=1.4)stripe(p,q,0,.091,'ffc449',.009,(y-a)/(b-a),min(1,(y-a+.83)/(b-a)))
 }
 for(let s of [-1,1]){
  for(let i=0;i<=20;i++){
   let y=38+1.4*i
   box('9b452b',2.08*s,y,z(y)+.29,.15,.15,.89)
   box('ebaa48',2.08*s,y,z(y)+.76,.19,.19,.067)
  }
  for(let j of [-1,1]){
   const y=52+4.4*j
   for(let k=0;k<6;k++)box(rock[k%3],s*1.74,y,.154+k*.3,.786-k*.024,.917,.296)
   log('6c432a',[s*1.74,y,.8],[s*1.74,y-j*1.64,1.74],.19)
   log('6c432a',[s*1.74,y,.8],[s*1.74,y+j*1.64,1.74],.19)
  }
 }
 // Water is a continuous non-nesting surface. Animated streaks follow the local tangent.
 const drift=Array.from({length:12},(_,k)=>{
  const a=k*PI/6
  return motion.loop(0,0,3,t=>{
   const u=t/3
   return [(u-.5)*1.21*cos(a),(u-.5)*1.21*sin(a),-.062*(2*u-1)**8,0]
  })
 })
 function reed(x,y,h,salt){
  for(let k=0;k<6;k++){
   let t=k*2.4,a=x+.1*cos(t),b=y+.1*sin(t),l=h*(.54+.53*r())
   g(choose(green),a,b,l*.47,.042,.048,l)
   if(k===1||k===4)g(salt?'efceb0':'8c4326',a,b,l,.051,.051,.19*l)
  }
 }
 function flow(a,b,t,w,delta=false){
  const c=delta?(t>100?'42b7af':t>94?'409e96':t>87?'398884':'31797d'):'23788a'
  const id=drift[(Math.round(Math.atan2(b[1]-a[1],b[0]-a[0])*6/PI)+12)%12]
  strip('flow',c,a,b,w,.12,.45)
  for(let s of [-1,1]){
   stripe(a,b,s*w*.419,w*.16,delta?'61b7a2':'40acac',.004)
   stripe(a,b,s*(w*.5+.108),.29,delta?'a38c56':'877a56',-.029)
   let [x,y]=offset(a,b,r(),s*(w/2+.03+r()*.38),0)
   if(abs(x)>2.7&&y<104){
    if(r()<.58)reed(x,y,.25+r()*.51,delta)
    else orb(choose(rock),x,y,.064,.36+r()*.56,.34+r()*.36,.15+r()*.35)
   }
  }
  for(let i=0;i<5;i++){
   const u=.5+.45*sin(i*44+t*21)
   const d=(.76*sin(i*7+t*5)+.12*cos(t))*w*.48
   stripe(a,b,d,.022+.042*u,i%2?'5fb7ab':'37959c',.009,u*.52,u*.52+.42)
   let p=offset(a,b,r(),(r()-.5)*w*.9,.013),along=abs(b[0]-a[0])>abs(b[1]-a[1])
   tracked(id,'grain',i===0?'cef7e6':delta?'65c9b3':'53bbbc',...p,along?.38:.057,along?.057:.38,.023)
  }
 }
 path(x=>[x,bed(x),.089],-63,39,.75,(a,b,t)=>flow(a,b,t,6+.58*sin(.36*t)))
 const start=bed(39)
 path(t=>[39+(bend(60)-39)*sin(t*PI/2),start+(60-start)*(1-cos(t*PI/2)),.089],0,1,1/16,(a,b,t)=>flow(a,b,t,6))
 path(y=>[bend(y),y,.089],60,76,.75,(a,b,t)=>flow(a,b,t,6.3,true))
 for(let s of [-1,0,1])path(y=>[fork(y,s),y,.089+.006*s],76,107,.65,(a,b,t)=>flow(a,b,t,(s===0?5.2:3.1)+max(0,t-96)*.33,true))
 // Golden rushes and wild irises cluster along the damp margins.
 for(let i=0;i<90;i++){
  const x=-58+r()*95,y=bed(x)+(i%2?1:-1)*(3.27+r()*.96)
  if(abs(x)<3.3)continue
  for(let k=0;k<4;k++){
   const X=x+.25*sin(k*2.3),Y=y+.22*cos(k*2.3),h=.19+r()*.39
   g('729240',X,Y,h*.51,.033,.035,h)
   g(i%3?'9564ce':'ffb11c',X,Y,h,.105,.094,.15)
   g(i%3?'e6bdff':'ffe7a2',X,Y,h+.06,.064,.055,.092)
  }
 }
 // Pools and a boulder amphitheatre. Keep an open flight slot behind the falls.
 function fir(x,y,z,h){
  log('604631',[x,y,z],[x,y,z+h*.83],h*.055)
  for(let k=0;k<6;k++)put('crown',k%2?'336455':'235049',x,y,z+h*(.35+k*.114),h*(.5-k*.073),h*(.5-k*.073),h*.35)
 }
 for(let k=0;k<45;k++){
  const t=.56+5.14*k/44,d=10+5*r(),x=-67+cos(t)*d,y=52+sin(t)*d,h=6+12*r()+6*max(0,-cos(t))
  orb(choose(rock),x,y,0,6+r()*6,5+r()*5,h*2)
  if(k%3===0)fir(x,y,h-.45,2+r()*4)
  if(h>18)orb('e2e2d9',x,y,h*.923,4.4,3.9,h*.19)
 }
 orb('5b655f',-69.1,52,0,13.5,15,17.8)
 put('water','4cbaba',-68,52,9,9.4,9.4,.24)
 for(let k=0;k<32;k++){
  let t=.59+k*.165,x=-68+4.46*cos(t),y=52+4.46*sin(t)
  orb(choose(rock),x,y,8.7,1.7,1.72,1.1+r()*1.9)
  if(k%4===0)fir(x,y,9.32,2+r()*3)
 }
 for(let s of [-1,1])for(let k=0;k<12;k++){
  let x=-65+r()*5,y=52+s*(3.28+r()*3.8),h=2+r()*7
  orb(choose(rock),x,y,h*.28,3.8,3.1,h*1.55)
  if(k%3===0)fir(x,y,h,2+r()*2.6)
 }
 // Cascading water sheets and accelerating foam. Reset each stream below the splash line.
 strip('flow','43bbbf',[-66,52,9.1],[-62.3,52,9.1],4.14,.21)
 for(let i=0;i<39;i++){
  let y=49.998+.105*i,x=-62.36+.137*sin(i*.49)+.042*cos(i*3.8)
  let w=.123+.045*abs(sin(i*1.7))
  const c=choose(['83d8dd','63c1cf','b5ebeb','59aabc','99dbda'])
  // Upright spray ribbons, with a flared base and an uneven overhanging lip.
  boxFall(x,y,.25,9.01,w,c)
  g('cdfaf8',x-.19,y,9.057,.76,.27,.12+r()*.14)
  g('effdfb',x+.065,y,8.91,.16,.124,.22+r()*.65)
 }
 function boxFall(x,y,lo,hi,w,c){
  put('trim',c,x,y,(lo+hi)*.5,.186,w,hi-lo,1,0,0)
  g('85d7db',x+.059,y,.53,.292,w*2.15,2.2+1.42*r())
 }
 for(let i=0;i<13;i++){
  let id=motion.loop(0,0,1.5,t=>{
   let f=(t/1.5+i/13)%1
   return [f*.64,0,-9.13*f*f,0]
  })
  for(let j=0;j<9;j++)tracked(id,'grain',j%3?'d7fffa':'76dbef',-62.13+r()*.16,50.04+r()*3.97,8.72,.082,.094,.18+r()*.99)
 }
 for(let j=0;j<9;j++){
  let id=motion.loop(0,0,1,t=>[.12*sin(t*tau+j),.06*cos(t*tau),.183*sin(t*tau+j),0])
  for(let i=0;i<17;i++)tracked(id,'grain',i%2?'dbf9f3':'9cdae4',-62+r()*1.92,49.68+r()*4.78,.14+r()*.42,.22+r()*.56,.36,.3)
 }
 for(let s of [-1,1])for(let i=0;i<12;i++){
  let x=-61.7+5.25*r(),y=52+s*(2.33+r()*2.05)
  orb(choose(rock),x,y,.22,.74+r()*1.4,1+r(),.52+r()*1.9)
  orb('6c9842',x,y,.92,.92,.81,.49)
 }
 // Quiet side pool off the main current. Lily pads leave the centre open for eggs.
 put('water','398c90',-16,bed(-16)-4.64,.066,5.1,4.6,.14)
 for(let i=0;i<100;i++){
  const x=-56+r()*91,y=bed(x)+(i%2?1:-1)*(2+r()*.77)
  if(abs(x)<3)continue
  orb('579537',x,y,.109,.31,.27,.038)
  if(i%4===0)for(let k=0;k<7;k++)g(k%2?'ff94ab':'ffeedb',x+.06*cos(k*.9),y+.06*sin(k*.9),.174,.088,.082,.122)
 }
 for(let i=0;i<18;i++){
  const x=-57+i*5.4,y=bed(x)+(i%2?1:-1)*(5.35+r()*1.4)
  if(abs(x)<6)continue
  if(i<5){fir(x,y,0,4+r()*3);continue}
  log('6d462f',[x,y,0],[x,y,3.26],.37)
  for(let k=0;k<9;k++){
   const a=k*tau/9,X=x+1.43*cos(a),Y=y+1.43*sin(a)
   log('674531',[x,y,2.21],[X,Y,3.43],.126)
   put('crown',choose(green),X,Y,3.53,2.3,2.12,1.73)
   for(let j=0;j<4;j++)g('80a848',X+.89*cos(a+j*.21),Y+.89*sin(a+j*.21),2.49,.231,.23,1.44+r())
  }
 }
 // Mangrove islands, exposed stilt roots and sheltered lagoons.
 for(let [x,y] of [[39,80],[50,81],[42,89],[48,92],[39,98],[51,99],[57,88],[32,91]]){
  orb('978457',x,y,.045,2.96,2.44,.44)
  for(let k=0;k<8;k++){
   let t=k*PI/4,X=x+1.74*cos(t),Y=y+1.74*sin(t)
   log('674130',[X,Y,.04],[x+.73*cos(t),y+.73*sin(t),1.13],.117)
   log('815338',[x+.73*cos(t),y+.73*sin(t),1.13],[x,y,1.66],.13)
   put('crown',choose(green),x+.93*cos(t),y+.93*sin(t),2.32+.25*cos(3*t),2.16,1.97,1.48)
   reed(X,Y,.42,true)
  }
 }
 // Bake grass exclusions as runs of half-metre cells for both clients.
 const cuts=[]
 for(let j=0;j<180;j++){
  let start=null
  for(let i=-180;i<=160;i++){
   if(clear(i*.5,j*.5)){
    if(start===null)start=i
   }else if(start!==null){
    cuts.push([j,start,i].join(','));start=null
   }
  }
 }
 require('fs').writeFileSync(__dirname+'/corridor.csv',cuts.join('\n'))
 require('./riverlife')(tracked,add,motion,bed,fork)
}
module.exports={clear,build}

