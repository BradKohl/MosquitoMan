// Twelve rigid groups per upright person. Each clip stores local joint origins
// and yaw, pitch, roll (radians). Body movement follows a separate world path.
const fs=require('fs'),{PI,sin,cos}=Math
const flat=xs=>xs.map(x=>x.toFixed(5)).join(',')
const mix=(a,b,t)=>a+(b-a)*t
const ease=x=>(x=Math.min(1,Math.max(0,x)),x*x*(3-2*x))
const frame=(chair,mode,t)=>{
 const walk=mode===1,check=mode===2,drink=mode===3,scratch=mode===4,cough=mode===5,doze=mode===6
 const k=t*2*PI,pulse=(.5+.5*cos(2*k))**4
 const lift=walk?.022*sin(k)**2:0
 const hip=chair?.485:1-lift,lean=doze?.16:cough?.12+.15*pulse:chair?.04:0
 const joints=[],joint=(x,y,z,p=0,r=0,a=0)=>joints.push(x,y,z,a,p,r)
 const bow=sin(lean),h=hip+.735-.72*(1-cos(lean))
 joint(0,0,hip,-lean)
 joint(-.72*bow,0,h,doze?-.48:cough?-.18-.26*pulse:scratch?-.21:.023*sin(k),0,
   check?.94*sin(k):scratch?-.43:drink?.14:.14*sin(k))
 for(const side of [-1,1]){
  const a=chair?1.58:walk?.38*sin(k)*side:0
  const b=chair?0:walk?.355*sin(k)*side-.52*Math.max(0,side*cos(k))**2:0
  let x=0,z=hip
  joint(x,side*.126,z,a)
  x-=.46*sin(a);z-=.46*cos(a)
  joint(x,side*.126,z,b)
  joint(x-.447*sin(b),side*.126,z-.447*cos(b))
 }
 for(const side of [-1,1]){
  let p=walk?-.31*side*sin(k):chair?.28:.05,b=p+(chair?.77:.12),r=side*.06,v=0
  if((drink||cough)&&side===-1){p=.49;b=2.54+(cough?.08*pulse:0);v=.69;r=-.03}
  if(scratch&&side===-1){p=1.23+.16*sin(k*3);b=1.35+.19*sin(k*3);r=.66;v=1.17}
  if(scratch&&side===1){p=.7;b=1.23;r=-.19}
  if(check&&side===1){p=.92;b=2.43;r=.42;v=-.7}
  let x=-.43*bow,y=.279*side,z=hip+.43*cos(lean)
  joint(x,y,z,p,r)
  joint(x-.327*sin(p)*cos(r),y+.327*sin(r),z-.327*cos(p)*cos(r),b,v)
 }
 return joints
}
function makeClips(){
 const frames=[]
 for(let chair of [false,true])for(let mode=0;mode<7;mode++)for(let i=0;i<32;i++)frames.push(flat(frame(chair,mode,i/32)))
 fs.writeFileSync(__dirname+'/gestures.csv',frames.join('\n'))
}
function path(i,chair,t){
 if(chair)return [0,0,0,.13*sin(t*.54)]
 // Walk the open strip between the blanket and web, pause and retrace.
 const phase=(t+i*7)%36
 const u=phase<18?phase:phase-18
 let dir=phase>=18?1:0
 const a=PI*(dir+ease((u-3)/2))
 const travel=Math.min(1,Math.max(0,(u-5)/7))
 let d=dir?1-travel:travel
 return [d*(4.8+.3*i),.21*sin(PI*d),0,a]
}
module.exports=function(world,people,emit,motion){
 makeClips()
 const skin=['b67352','e3a576','995642','fcc495'],shirts=['f49a35','287997','d45556','4e4295']
 let awake=0
 const input=world.length
 for(let index=0;index<people.length;index++){
  let row=people[index].split(','),kind=row[0],x=+row[7],y=+row[8],z=+row[9]
  if(!['awake','sleeper'].includes(kind))continue
  const idle=()=>motion.loop(0,0,1,()=>[0,0,0,0])
  if(kind==='sleeper'){
   const base=idle()
   for(let i=0;i<input;i++){
    const [k,c,a,b,h]=world[i].split(',')
    if(!['host','leaf','detail'].includes(k))continue
    if(index===0?['ce8864','593531','e9a17b','418383'].includes(c)&&+a>10&&+a<12:
      Math.abs(+a-x-.56)<.84&&Math.abs(+b-y)<.31&&+h>.08&&+h<.35&&
      (k==='host'||['364260','54352a','432732',...shirts].includes(c)))world[i]+=','+base
   }
   row[14]=base;people[index]=row.join(',');continue
  }
  let i=Math.floor(awake++/2),chair=z<1.5,n=(i+(chair?1:2))%4
  let root=motion.loop(x,y,36,t=>i===4?[0,0,.14,1.03+.12*sin(.52*t)]:path(i,chair,t))
  for(let j=1;j<12;j++)idle()
  row[14]=root;people[index]=row.join(',')
  const dot=(part,col,a,b,h,w,d,l,k='detail')=>{emit(k,col,a,b,h,w,d,l);world[world.length-1]+=','+(root+part)}
  const flesh=(part,...v)=>dot(part,skin[n],...v,'host')
  dot(0,shirts[n],0,0,.223,.37,.55,.648,'leaf')
  dot(0,'364260',0,0,.022,.335,.442,.231,'leaf')
  flesh(0,0,0,.55,.157,.175,.23)
  flesh(1,0,0,0,.29,.297,.349)
  dot(1,['463238','703f2d','302433','b46539'][i%4],.016,0,.101,.307,.32,.19)
  dot(1,'683d37',-.138,0,-.064,.023,.076,.012)
  dot(1,skin[n],-.15,0,-.011,.056,.047,.06)
  for(let j=0;j<2;j++){
   const s=2*j-1
   dot(1,'392331',-.138,.057*s,.028,.025,.031,.022)
   dot(1,'fff3da',-.151,.057*s,.032,.008,.009,.008)
   dot(1,skin[n],0,.142*s,0,.056,.042,.08)
   dot(1,'533330',-.132,.059*s,.056,.018,.065,.015)
   let leg=2+3*j,arm=8+2*j
   dot(leg,'35405c',0,0,-.195,.256,.211,.554,'leaf')
   flesh(leg+1,0,0,-.18,.153,.152,.544)
   dot(leg+2,'51393c',-.06,0,-.025,.312,.17,.129,'leaf')
   dot(leg+2,'f2e5c8',-.06,0,-.072,.32,.18,.045)
   dot(arm,shirts[n],0,0,-.047,.193,.166,.26,'leaf')
   flesh(arm,0,0,-.208,.142,.141,.368)
   flesh(arm+1,0,0,-.138,.126,.128,.378)
   flesh(arm+1,0,0,-.36,.113,.09,.169)
   dot(arm+1,'ffc65c',0,0,-.281,.134,.127,.036)
   for(let f=0;f<4;f++)dot(arm+1,skin[n],.023*(f-1.5),0,-.44,.024,.044,.103-.01*Math.abs(1-f))
   if(chair&&!j){
    dot(arm+1,'217779',-.076,.038,-.373,.119,.105,.159)
    dot(arm+1,'f1d69e',-.076,.038,-.447,.12,.11,.022)
   }
  }
 }
}
