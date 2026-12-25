// Surface wildlife uses the same 24 Hz motion tracks as the rest of the coast.
// Z=0 is the opaque ocean surface. Everything below it is naturally hidden.
module.exports=function(rows,put,add,motion){
 const {sin,cos,PI,max}=Math,tau=2*PI
 function part(track,color,x,y,z,w,d,h,kind='detail'){
  put(kind,color,x,y,z,w,d,h);rows[rows.length-1]+=','+track
 }
 function swimmer(kind,x,y,rx,ry,period,offset){
  const whale=kind==='whale',shark=kind==='shark'
  const L=whale?11.4:shark?3.9:2.48,D=L*(whale?.255:.204),c=whale?'34516c':shark?'566579':'5398ae'
  const path=(t,tail=0)=>{
   const a=(t+offset)*tau/period,beat=a*(whale?8:shark?15:12)
   const z=whale?-.86+1.03*cos(3*a):shark?-.215+.19*cos(5*a):-.32+1.93*max(0,sin(a*5))**2
   return [x+rx*cos(a),y+ry*sin(a),z+(shark?0:tail*D*.21*sin(beat)),Math.atan2(ry*cos(a),-rx*sin(a))+(shark?tail*.19*sin(beat):0)]
  }
  const id=motion.loop(0,0,period,t=>path(t))
  const tail=motion.loop(0,0,period,t=>path(t,1))
  const p=(...args)=>part(id,...args)
  p(c,.07*L,0,0,.76*L,D,.94*D,'pet')
  p(c,-.22*L,0,0,.53*L,D*.63,D*.67)
  p('bfdad9',.104*L,0,-.22*D,.68*L,.91*D,.58*D)
  p(c,.32*L,0,.04*D,.31*L,D*.7,D*.74)
  if(!whale&&!shark)p(c,L*.47,0,-D*.07,L*.22,.35*D,.28*D)
  for(let s of [-1,1]){
   p('0b2032',.349*L,s*.355*D,.12*D,.057*D,.1*D,.065*D)
   for(let j=0;j<6;j++)p(c,L*(.08-j*.026),s*D*(.4+.078*j),-.1*D-j*.018*D,L*(.176-j*.023),D*.28,D*.109)
   if(!shark)part(tail,c,-.5*L,s*.39*D,0,L*.166,D*.98,D*.128)
   if(whale)for(let j=0;j<7;j++)p('80a4ae',(.15+.037*j)*L,s*(.446-.016*j)*D,.121*D,.022*L,.07*D,.042*D)
  }
  for(let j=0;j<10;j++){
   p(c,-.01*L-j*L*.007,0,D*(.34+j*(whale?.023:.052)),L*(.163-.014*j),.085*D,.16*D)
   if(shark)for(let s of [-1,1])part(tail,c,-L*(.41+j*.011),0,s*D*.064*j,L*(.15-j*.012),.091*D,.24*D)
  }
  if(whale){
   const spray=motion.loop(0,0,period,t=>{
    let a=(t+offset)*tau/period,v=path(t)
    v[2]+=4.6*(max(0,cos(3*a))**10-1);return v
   })
   for(let j=0;j<105;j++){
    let f=j/105;part(spray,j%3?'eaffff':'8ae3ea',2+1.25*f*f*cos(j*2.4),1.25*f*f*sin(j*2.4),1.29+f*2.9,.075+.054*f,.073+.053*f,.26-.135*f)
   }
  }
  add(kind,[.35*L,0,.13*D],[whale?2:.44*L,0,(whale?.47:.18)*D],[.08*L,0,0],.54*D,[-.27*L,0,0],id)
 }
 swimmer('whale',-13,133,14,6,44,0);swimmer('whale',22,137,10,5,52,16)
 for(let i=0;i<4;i++)swimmer('dolphin',2+i*2,119+i*1.37,8,2.4,18,.73+i*.31)
 swimmer('shark',-23,116,6,4,21,4);swimmer('shark',19,119,7,4,25,10)
 for(let i=0;i<6;i++){
  const squid=i>=3,c=squid?'f28795':'de694e',x=[-14,5,15,-4,1,10][i],y=109+i%3*1.2
  function path(t,j=0){
   let a=t*tau/12+i,w=a+.32*sin(3*a)
   return [x+(squid?2.5:.46)*cos(w),y+(squid?1:.4)*sin(w),.13+.08*sin(4*a+j)+(squid?.54*max(0,sin(3*a))**6:0),w+PI/2+.21*j*sin(5*a)]
  }
  const id=motion.loop(0,0,12,t=>path(t))
  part(id,c,.11,0,.1,squid?.81:.54,.5,.57,'pet')
  for(let s of [-1,1]){
   part(id,'ffe9a0',.017,s*.217,.16,.135,.114,.124)
   part(id,'382741',.018,s*.269,.16,.092,.037,.039)
   if(squid)part(id,'e05e91',.28,s*.19,.1,.31,.26,.1)
  }
  for(let j=0;j<8;j++){
   const limb=motion.loop(0,0,12,t=>path(t,j%2?1:-1))
   for(let k=1;k<=11;k++){
    let a=squid?PI+(j-3.5)*.145:tau*j/8+.034*k
    part(limb,k>6?'ffac70':c,.074*k*cos(a),.074*k*sin(a),-.046+.061*sin(k*.77+j),.211-k*.011,.185-k*.009,.155-k*.007)
   }
  }
  if(!squid)for(let j=0;j<7;j++){
   let a=j*tau/7;put('leaf',j%2?'50848b':'526878',x+1.36*cos(a),y+1.32*sin(a),-.08,.82,.54,.53)
  }
  add(squid?'squid':'octopus',[.02,0,.16],[.21,0,.13],[.11,0,.1],.32,[0,0,0],id)
 }
}
