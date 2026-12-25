// Append after the coastal animals. Keep all previous track numbers and saved relationships.
const fs=require('fs'),file=n=>__dirname+'/'+n+'.csv',read=n=>fs.readFileSync(file(n),'utf8').trim().split(/\r?\n/)
const motion=read('motion'),yard=read('yard'),actors=read('encounters'),life=read('creatures')
const extend=process.argv.includes("--extend")
if(extend?motion.length!==962:motion.length!==812||actors.length!==201||life.length!==223)throw Error('Run once on the original 812-track yard')
const {PI,sin,cos,atan2,max}=Math,round=n=>+n.toFixed(5)
const old=new Set(read('ecology').filter(v=>v.includes(',damselfly,')).map(v=>+v.split(',')[0]))
for(let i=0;i<yard.length;i++){
 const c=yard[i].split(',')
 if(c.length===9&&old.has(+c[8])&&c[0]==='pet')yard[i]=yard[i].replace(/^pet,/,'grain,')
}
const roster=extend?read('understory'):[]
function spawn(k,x,y,z,phase){
 const id=motion.length+1,insect=!['bat','mouse','worm'].includes(k),fly=['bat','bee','fly','dragonfly'].includes(k),bat=k==='bat'
 roster.push(id+','+k)
 const paths={worm:[.12,.046,15],mouse:[1.25,.55,8],ant:[.56,.14,15],grasshopper:[.42,.27,6],fly:[.84,.52,4],bee:[.91,.64,6],dragonfly:[1.74,.64,5],bat:[3.6,2.4,7]}
 const [a,b,period]=paths[k]
 const count=fly?3:1
 for(let part=0;part<count;part++){
  let values=['R',0,0]
  for(let j=0;j<period*24;j++){
   let t=j/24,u=2*PI*t/period+phase
   if(k==='grasshopper')u=phase+2*PI*(Math.floor(t)+Math.min(1,t%1*3))/period
   let rise=fly?(bat?.62:.16)*sin(u*3):k==='grasshopper'?.3*Math.max(0,sin(Math.PI*Math.min(1,t%1*3))):0
   values.push(...[x+a*cos(u),y+b*sin(u),z+rise,atan2(b*cos(u),-a*sin(u)),part?(part===1?-1:1)*(.32+.65*sin(2*PI*t*(bat?4:9))):0].map(round))
  }
  motion.push(values.join(','))
 }
 const radius=bat?.124:k==='mouse'?.073:k==='worm'?.052:.032
 const record=[id,count,0,0,0,bat?3.3:insect?.24:.58,1.7,.2]
 for(let m=0;m<3;m++)for(let j=0;j<33;j++){
  let f=sin(PI*j/32)**2
  record.push(0,0,fly?round(f*.025):0,round(f*.21*sin(j*.6)))
 }
 actors.push([...record,fly?6:0].join(','))
 if(!insect)life.push([k,radius*.54,0,.004,radius*.8,0,0,0,0,0,radius,-radius*.6,0,0,id].map(n=>typeof n==='number'?round(n):n).join(','))
 function p(c,x,y,z,w,d,h,kind='grain',part=0){yard.push([kind,c,...[x,y,z,w,d,h].map(round),id+part].join(','))}
 const dark='271a23'
 if(k==='worm'){
  for(let i=-8;i<=8;i++)p(i>=2&&i<=4?'e58977':i%2?'b74d54':'c65c61',i*.009,.011*sin(i*.49),0,.016,.029,.027,'pet')
  return
 }
 if(k==='mouse'){
  p('8f7766',0,0,0,.14,.078,.076,'pet');p('a68b78',.069,0,.015,.074,.06,.058,'pet')
  p('ec918e',.105,0,.016,.014,.018,.013)
  for(let s of [-1,1]){
   p('c38c85',.05,.028*s,.042,.018,.028,.036)
   p(dark,.083,.025*s,.026,.012,.011,.011)
   for(let i of [-1,1])p('c88e83',i*.037,.026*s,-.033,.047,.019,.019)
  }
  for(let i=0;i<16;i++)p('ce9484',-.062-i*.008,.021*sin(i*.23),-.016-.001*i,.014,.008,.009)
  return
 }
 if(bat){
  p('443339',0,0,0,.163,.091,.087,'bat')
  p('574146',.072,0,.012,.073,.083,.068)
  for(let s of [-1,1]){
   p('6d4c50',.066,s*.03,.044,.024,.021,.064)
   p('f9c171',.101,s*.02,.019,.012,.01,.014)
   for(let j=0;j<7;j++)p(j%2?'3e2a38':'49313f',.014*j-.037,s*(.095+.014*j),0,.042,.205+.013*j,.017,'grain',s<0?1:2)
  }
  return
 }
 const hopper=k==='grasshopper',dragon=k==='dragonfly',bee=k==='bee',ant=k==='ant'
 const body=hopper?'70aa39':dragon?'03878c':ant?'733224':bee?'faaa19':'303c48'
 let l=dragon?.134:hopper?.089:ant?.045:.057
 p(body,0,0,0,l,dragon?.014:.026,dragon?.016:.026)
 p(hopper?'b6cf58':dark,l*.46,0,.004,.025,.026,.024)
 if(ant)p('53201a',-.021,0,0,.025,.023,.022)
 if(bee||dragon)for(let i=-2;i<=1;i++)p(dark,i*l*.15,0,0,.005,dragon?.015:.027,dragon?.017:.027)
 for(let s of [-1,1]){
  p(dragon?'3ce8bf':k==='fly'?'d23736':dark,l*.52,.011*s,.009,.012,.011,.014)
  for(let j=-1;j<=1;j++)p(dark,j*l*.22,.017*s,-.009,.004,.024,.005)
  if(hopper){p('486623',-.021,.017*s,.015,.051,.009,.015);p('799f39',-.047,.019*s,.004,.009,.009,.042)}
  if(fly)for(let j=0;j<(dragon?2:1);j++)p(j?'90ced5':'cbe8e6',.006-.023*j,s*(dragon?.048:.027),.006,.019,dragon?.098:.056,.003,'grain',s<0?1:2)
 }
}
let serial=0
if(!extend)for(let [x,y] of [[-13,-3.75],[78,15],[21,25],[-44,1],[32,-27]]){
 const add=(k,u,v,z)=>spawn(k,x+u,y+v,z,serial++*2.399)
 for(let j=0;j<2;j++){
  add('worm',.45+j*.26,.55,.016);add('grasshopper',.7+j*.8,-.6,.018)
  add('bee',-.67+j,.18,.58);add('fly',j*.38,.9,.84);add('dragonfly',.6,-.4,1.28+j*.28)
 }
 for(let j=0;j<4;j++)add('ant',j*.064,.08,.014)
 add('mouse',1.8,1.1,.043);add('bat',.7,.6,1.84)
}
function pack(kind,x,y,phase){
 const hive=kind==='honey',bear=kind==='bear',wolf=kind==='wolf',id=motion.length+1
 const size=bear?1.55:wolf?1:.7,z=hive?1.49:.54*size
 const values=['R',0,0]
 for(let j=0;j<(hive?1:384);j++){
  let u=j*PI/192+phase
  values.push(...[x+(hive?0:2.1*cos(u)),y+(hive?0:1.52*sin(u)),z,hive?0:atan2(1.52*cos(u),-2.1*sin(u)),0].map(round))
 }
 motion.push(values.join(','));roster.push(id+','+kind)
 let rec=[id,1,0,0,0,1.1,1.4,hive?0:.8]
 for(let i=0;i<99;i++)rec.push(0,0,hive?0:round(.02*sin(i*.19)**2),0)
 actors.push([...rec,0].join(','))
 function draw(c,u,v,w,a,b,d,part='grain'){
  yard.push([part,c,...[u,v,w,a,b,d].map(n=>round(n*(hive?1:size))),id].join(','))
 }
 if(hive){
  for(let j=-4;j<=4;j++)for(let i=-3;i<=3;i++){
   if((i*i*.75+j*j)>17)continue
   let a=(i+.5*(j&1))*.052,b=j*.046
   draw('e19a23',0,a,b,.118,.063,.06)
   draw((i+j)%3?'a55313':'ffca41',.055,a,b,.017,.042,.041)
  }
  for(let i=0;i<6;i++)spawn('bee',x+.19,y,z+.06*sin(i),i*1.04)
  return
 }
 life.push([kind,...[.56,0,.29,.68,0,.23,0,0,0,.44,-.43,0,.04].map(n=>round(n*size)),id].join(','))
 const coat=bear?'593729':wolf?'6c7379':'c15b26',pale=bear?'986746':'ecdac0'
 draw(coat,0,0,0,1.05,bear?.64:.37,bear?.69:.41,'pet')
 draw(coat,.43,0,.19,.44,.35,.4,'pet')
 draw(pale,.61,0,.135,.36,.216,.166,'pet')
 draw('271e20',.789,0,.162,.068,.096,.072)
 for(let s of [-1,1]){
  draw(coat,.405,s*.121,.38,.098,.083,bear?.13:.227,'pet')
  draw('1d1619',.585,s*.106,.244,.048,.045,.052)
  draw('eda033',.604,s*.114,.25,.019,.021,.024)
  for(let side of [-1,1]){
   draw(coat,.33*side,s*.136,-.235,.153,.121,.56,'pet')
   draw('332823',.33*side+.027,s*.136,-.49,.205,.135,.101,'pet')
  }
 }
 if(!bear){draw(coat,-.59,0,.02,.62,.145,.17,'pet');draw(pale,-.874,0,.02,.199,.109,.13,'pet')}
}
for(let [i,[x,y]] of [[62,42],[-30,74],[-70,-80],[72,-10]].entries())pack(i%2?'fox':'wolf',x+3,y+1,i)
pack('bear',-18,53.5,.5)
for(let [x,y] of [[-98.0,-49.8075],[103.76,24.09],[112.91,-39.4793],[14.29,77.0867],[3.46,-11.7363]])pack('honey',x,y,0)
for(let [k,rows] of Object.entries({yard,motion,encounters:actors,creatures:life,understory:roster}))fs.writeFileSync(file(k),rows.join('\n'))
console.log(motion.length,actors.length,life.length)
