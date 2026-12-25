// Rigid tracks share the flight clock. Each animal's head, breath, danger and body follow the same pose.
module.exports=function(emit,add,motion,bed,fork){
 const {PI,sin,cos,abs,max,atan2}=Math,tau=PI*2
 function animal(kind,x,y,z,length,radius,duration,pose,draw){
  const base=motion.loop(x,y,duration,pose)
  function part(c,dx,dy,dz,w,d,h,type='grain',id=base){
   emit(id,type,c,x+dx,y+dy,z+dz,w,d,h)
  }
  function joint(offset){
   return motion.loop(x,y,duration,t=>{
    const [a,b,c,yaw]=pose(t),[dx,dy,dz]=offset(t)
    return [a+dx*cos(yaw)-dy*sin(yaw),b+dx*sin(yaw)+dy*cos(yaw),c+dz,yaw]
   })
  }
  draw(part,joint)
  add(kind,[x+length*.75,y,z+.32*radius],[x+length,y,z],[x,y,z],radius,[x-length*.64,y,z],base)
 }
 // Trout turn upstream, breach briefly, then slide back below the surface.
 for(let [i,x] of [-68,-67,-65.8,-57,-52,-35,-18,-6,4,14,24,34].entries()){
  let spring=i<3,y=spring?51+i*.88:bed(x)+sin(i),z=spring?9.115:.084
  animal('trout',x,y,z,.213,.096,6,t=>{
   let a=t*PI/3+i*1.8,j=max(0,sin(3*a))**6
   return [1.13*cos(a),.43*sin(a),-.046+.24*j,atan2(.43*cos(a),-1.13*sin(a))]
  },p=>{
   p('548787',0,0,0,.432,.118,.15,'pet')
   p('e9896a',-.012,0,.008,.334,.127,.048)
   p('2c616e',-.232,0,.013,.122,.039,.153)
   p('ddae6e',-.029,0,.081,.116,.028,.07)
   for(let s of [-1,1])p('162731',.151,s*.044,.024,.023,.018,.022)
  })
 }
 // Cliff goats on the high shelves. Each lifts its head between grazing cycles.
 for(let [j,x,y] of [[0,-69,57.1],[1,-70.4,46.7]]){
  emit(0,'leaf','736959',x,y,8.39,3.56,2.9,2.36)
  animal('ibex',x,y,10.21,.77,.395,8,t=>[.16*sin(t*PI/4),0,.012*cos(t*PI),j?-.28:.27],(p,joint)=>{
   let head=joint(t=>[.034*cos(t*PI/2),0,-.27*(.5+.5*cos(t*PI/2))**3])
   p('c59a69',0,0,0,1.02,.462,.556,'pet')
   p('e7ceb0',.421,0,.235,.377,.366,.53,'pet')
   p('996c47',.585,0,.418,.396,.288,.355,'pet',head)
   p('50382b',.783,0,.354,.17,.21,.155,'grain',head)
   for(let s of [-1,1]){
    for(let k=0;k<8;k++)p('533627',.548-.029*k,s*(.086+.009*k),.564+.063*k-.005*k*k,.094-k*.006,.073,.092,'grain',head)
    p('181e20',.663,s*.129,.451,.038,.038,.044,'grain',head)
    for(let a of [-1,1])p('725139',a*.315,s*.135,-.339,.124,.113,.698,'pet')
   }
  })
 }
 // Darting damselflies and hopping frogs share the shallows.
 for(let i=0;i<14;i++){
  let x=i<10?-57+9.3*i:35+(i-10)*5,y=i<10?bed(x)+1.7*sin(i):88+i%4
  animal('damselfly',x,y,.54,.09,.073,4,t=>{
   let a=t*PI/2+i
   return [1.37*sin(a),.64*sin(2*a),.22*cos(3*a),atan2(1.28*cos(2*a),1.37*cos(a))]
  },(p,joint)=>{
   p('148f9c',-.041,0,0,.267,.032,.03,'pet')
   p('25e7dd',.069,0,0,.067,.069,.061)
   const wings=joint(t=>[0,0,.026*sin(10*PI*t)])
   for(let k of [-1,1])for(let s of [-1,1])p('a9efe4',k*.034,s*.093,.01,.057,.177,.009,'grain',wings)
  })
 }
 for(let i=0;i<10;i++){
  let x=i<7?-54+i*14.8:39+(i-7)*5,y=i<7?bed(x)-2.34:86+i%3
  animal('frog',x,y,.178,.172,.133,6,t=>{
   const a=t*PI/3+i,j=max(0,1-abs(cos(a))*.999)**8
   return [.47*cos(a),.14*sin(a),.404*j,atan2(.14*cos(a),-.47*sin(a))]
  },p=>{
   p('699737',0,0,0,.276,.213,.152,'pet')
   p('88b340',.109,0,.033,.171,.22,.136,'pet')
   for(let s of [-1,1]){
    p('467538',-.079,s*.113,-.029,.207,.083,.078)
    p('ffcf5e',.116,s*.062,.104,.058,.058,.062)
    p('181921',.138,s*.066,.111,.022,.04,.031)
   }
  })
 }
 for(let i=0;i<7;i++){
  let x=i<4?-42+i*21:39+(i-4)*6,y=i<4?bed(x)+1.49:92+i%2
  animal('turtle',x,y,.173,.364,.236,12,t=>[1.4*cos(t*PI/6),.48*sin(t*PI/6),.011*sin(t*PI),atan2(.48*cos(t*PI/6),-1.4*sin(t*PI/6))],(p,joint)=>{
   p('584c2b',0,0,0,.506,.431,.245,'pet')
   for(let k=0;k<7;k++)p('91863e',.126*sin(k),.107*cos(k),.084,.14,.138,.074)
   p('849e4a',.273,0,.07,.219,.129,.136,'pet')
   for(let s of [-1,1]){
    p('171a21',.31,.055*s,.088,.027,.021,.025)
    let feet=joint(t=>[s*.044*sin(t*PI*2),0,0])
    for(let a of [-1,1])p('758b3c',a*.144,s*.198,-.045,.116,.167,.08,'grain',feet)
   }
  })
 }
 // The crocodile swims an oval, turns broadside and lunges once per circuit.
 const x=44.9,y=89
 animal('crocodile',x,y,.228,1.91,.483,18,t=>{
  const a=t*PI/9,h=atan2(4.65*cos(a),-1.14*sin(a)),l=.68*max(0,cos(a*2))**22
  return [1.14*cos(a)+l*cos(h),4.65*sin(a)+l*sin(h),.041*sin(4*a)+.16*l,h]
 },(p,joint)=>{
  p('485839',0,0,0,2.31,.843,.534,'pet')
  p('617143',1.016,0,.034,1.163,.678,.434,'pet')
  p('7b8647',1.569,0,.011,1.028,.514,.25,'pet')
  const jaw=joint(t=>[0,0,-.117*max(0,cos(t*tau/9+.58))**8])
  p('b39860',1.567,0,-.12,1.019,.51,.155,'grain',jaw)
  for(let s of [-1,1]){
   for(let k=0;k<12;k++)p('fff3c5',1.23+.062*k,s*(.236-.00095*(k-4)**2),-.062,.04,.035,k%3?.058:.101)
   p('55603b',1.172,s*.228,.204,.286,.186,.218)
   p('ffb624',1.221,s*.287,.244,.095,.08,.079)
   p('151712',1.24,s*.319,.251,.027,.031,.062)
   p('242d23',1.928,s*.102,.088,.089,.066,.037)
   for(let a of [-1,1])p('505e38',a*.643,s*.441,-.073,.472,.41,.187)
  }
  for(let k=0;k<12;k++)for(let s of [-1,0,1]){
   const a=(k-5.5)*.158,b=.18*s
   p(k%2?'394832':'697b46',a,b,.264*Math.sqrt(1-(a/1.2)**2-(b/.44)**2),.179,.144,.137)
  }
  for(let i=0;i<6;i++){
   let tail=joint(t=>[0,.019*i*i*sin(t*tau/3-i*.44),0])
   p('4f613a',-.993-i*.235,0,-.035,.619,.611-i*.097,.38-i*.055,'pet',tail)
   p('37442b',-.993-i*.235,0,.133-i*.025,.177,.127,.127,'grain',tail)
  }
 })
 for(let [i,[x,y]] of [[-9,bed(-9)+2.52],[25,bed(25)-2.55],[35,94],[48,86],[54,98]].entries()){
  animal('egret',x,y,.734,.7,.271,8,t=>[.178*cos(t*PI/4),0,0,.38*sin(t*PI/4)+i],(p,joint)=>{
   p('fff6e0',0,0,0,.66,.278,.343,'pet')
   for(let s of [-1,1]){
    p('384241',s*.064,s*.044,-.322,.023,.023,.761)
    p('e4e7db',-.04,s*.096,.026,.572,.144,.251)
   }
   for(let k=0;k<8;k++){
    let head=joint(t=>[.15*k/7*max(0,sin(t*PI/2))**8,0,-.96*k/7*max(0,sin(t*PI/2))**8])
    p('fffcee',.19+.022*k,0,.05+.063*k,.12,.122,.196,'grain',head)
    if(k===7){
     p('fff7df',.398,0,.536,.224,.163,.164,'grain',head)
     p('ffac26',.569,0,.523,.27,.048,.049,'grain',head)
     for(let s of [-1,1])p('151618',.43,s*.07,.56,.039,.03,.035,'grain',head)
    }
   }
  })
 }
}

