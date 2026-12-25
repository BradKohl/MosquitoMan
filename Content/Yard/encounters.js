// Shared gesture clips for both games. Runtime chooses partners from actual world poses.
module.exports=function(rows,people,motion,append=false){
 const {PI,sin,cos,max}=Math
 // Body tracks, notice radius, rhythm, beats, lift, twist, travel, food-chain rank.
 const style={
  whale:[3,15,6,1,.16,.035,0,3],dolphin:[2,8,2.7,2,.19,.065,0,2],shark:[2,9,3,2,.05,.07,0,3],
  octopus:[9,3,3,2,.055,.26,.03,1],squid:[9,4,2,2,.11,.12,.11,1],
  snowfox:[1,6,1.87,2,.1,.25,.22,2],fennec:[1,6,1.4,2,.12,.3,.21,2],
  pika:[1,5,1.2,2,.096,.24,.08,0],jerboa:[1,5,1.38,3,.14,.2,.09,0],
  dog:[4,5,1.65,2,.102,.21,.38,2],cat:[4,4,2.15,1,.075,.36,.26,2],
  squirrel:[2,4,1.16,3,.088,.31,.065,0],woodpecker:[1,4,1.4,4,.032,.17,.018,1],
  bear:[3,10,3.65,2,.025,.21,.14,4],deer:[1,11,2.3,1,.083,.24,.19,1],
  rabbit:[1,6,1.32,2,.152,.25,.18,0],spider:[1,3.5,1.35,4,.056,.1,0,1],
  snake:[1,4,2.16,2,.009,.086,.087,2],lizard:[1,4,1.1,3,.027,.19,.112,0],
  skink:[1,4,1.6,4,.045,.13,.02,0],glider:[3,5,1.45,2,.081,.146,.05,1],
  bee:[3,4,1.9,2,.072,.41,.114,0],crab:[1,6,1.75,3,.088,.25,0,0],
  trout:[1,4,1.62,2,.086,.26,.18,1],ibex:[2,9,2.32,2,.071,.24,.14,2],
  damselfly:[2,4,1.26,3,.13,.32,.22,0],frog:[1,4,1.36,2,.155,.15,.175,1],
  turtle:[3,5,3.8,1,.029,.23,.091,1],crocodile:[8,6,3.46,1,.014,.124,.21,4],
  egret:[9,6,2.3,2,.029,.29,.083,2],
  gull:[3,9,2.1,2,.28,.085,0,2],pigeon:[3,6,1.36,3,.104,.128,0,0],
  owl:[3,10,2.72,1,.155,.19,0,3],hawk:[3,12,3.1,1,.49,.082,0,3],
  swift:[3,7,1.22,2,.232,.08,0,1],bluejay:[3,6,1.51,2,.155,.13,0,1],
  cardinal:[3,6,1.45,3,.115,.123,0,0],peacock:[3,7,3.2,4,.071,.243,0,1],
  chicken:[3,5,1.46,3,.075,.162,0,0],swan:[3,7,3.6,1,.056,.139,0,2],
  blackswan:[3,7,4.15,2,.063,.175,0,2],goose:[3,7,2.57,2,.16,.112,0,2],
  heron:[3,8,3.35,1,.175,.096,0,2],pelican:[3,8,2.65,1,.312,.124,0,2],
  vulture:[3,14,4.6,1,.57,.084,0,3]
 }
 const actors=[],used=new Set()
 function actor(kind,id,x,y,z){
  const [count,range,time,n,h,yaw,reach,rank]=style[kind]
  for(let j=id;j<id+count;j++){if(!id||used.has(j))throw Error(kind+' '+j);used.add(j)}
  const data=[id,count,x,y,z,range,time,rank]
  // Optional joint accents, applied in addition to the whole-body gesture.
  let accent=({dog:1,cat:1,squirrel:2,ibex:3,crocodile:4,egret:5})[kind]||0
  if(rows.some(v=>v.startsWith('bird,')&&v.endsWith(','+id)))accent=6
  // Solo, approach, evade. Smooth endpoints and delayed answers avoid lockstep.
  for(let mode=0;mode<3;mode++)for(let i=0;i<=32;i++){
   let t=i/32,e=sin(PI*t)**2,a=2*PI*t*n,w=sin(a),bounce=(1-cos(a))/2
   let f=mode===2?-1:mode===1?1:.14
   let along=f*reach,side=.32*reach*w,lift=h*bounce,turn=yaw*w
   switch(kind){
    case 'dog': // Crouch, spring forward and shake.
     along*=.42+.58*bounce;lift=h*(t<.4?-.34:bounce);turn*=t<.5?.38:1.4;break
    case 'cat': // Creep, hold, pounce.
     let pop=max(0,1-((t-.62)*6)**2)
     along*=.3+.84*pop;lift=h*(pop*2-.16);turn=yaw*(t<.4?sin(a*2):.44);break
    case 'rabbit':case 'frog':case 'squirrel':case 'ibex':
     lift=h*bounce*(mode===2?1.48:1);along*=.48+.52*bounce;turn*=.52;break
    case 'bear':case 'peacock':case 'woodpecker':
     turn=yaw*sin(a*2);lift*=.64;break
    case 'trout':case 'bee':case 'damselfly':
     side=reach*sin(a);along+=reach*.65*sin(a*2);break
    case 'snake':case 'crocodile':case 'turtle':
     along*=.6+.4*sin(PI*t);turn=yaw*sin(a*.5);break
    case 'spider':lift=h*(mode===1?-2*bounce:w);break
    case 'hawk':case 'pelican':case 'swift':case 'vulture':
     lift=h*(mode===1?-.6:1)*bounce;break
    case 'crab':lift=h*(.34+.66*bounce);break
   }
   if(mode===2)turn*=-1
   data.push(...[along,side,lift,turn].map(v=>(v*e).toFixed(5)))
  }
  data.push(accent);actors.push(data.join(','))
 }
 for(let [i,line] of people.entries()){
  let c=line.split(','),kind=c[0],id=+c[14],x=+c[7],y=+c[8],z=+c[9]
  if(['awake','sleeper','infant'].includes(kind))continue
  if(!id){
   id=motion.loop(x,y,1,()=>[0,0,0,0])
   c[14]=id;people[i]=c.join(',')
   let colors={lizard:['589643','477736','487538','fce06a'],snake:['766b37','463d27','edb134'],spider:['362036','251932','d84a36']}[kind]
   rows.forEach((row,j)=>{
    let v=row.split(',')
    if(v.length===8&&colors.includes(v[1])&&Math.hypot(x-v[2],y-v[3],z-v[4])<1.5)rows[j]+=','+id
   })
  }
  actor(kind,id,x,y,z)
 }
 for(let [i,row] of rows.entries()){
  let [k,c,x,y,z,w,,,id]=row.split(',')
  if(c==='302528'&&+w>.05&&id)actor('bee',+id,+x,+y,+z)
  if(k==='crab'){
   let claw=motion.loop(+x,+y,1,()=>[0,0,0,0])
   for(let j of [i+1,i+6]){
    if(!rows[j].startsWith('leaf,f5581e'))throw Error('crab')
    rows[j]+=','+claw
   }
   actor('crab',claw,+x,+y,+z)
  }
 }
 require('fs').writeFileSync(__dirname+'/encounters.csv',(append?'\n':'')+actors.join('\n'),{flag:append?'a':'w'})
 console.log(actors.length,'wildlife performers')
}
