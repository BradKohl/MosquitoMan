// Rebuild only the trees, preserving the gameplay seed and the meadow flight lanes.
module.exports=function(rows,emit,add,people){
 const motion=require('./motion')()
 let id=0,windIndex=0,animal=0,bearIndex=0
 function put(kind,c,...v){
  let key=id
  if(kind==='crown')key=motion.wind[windIndex][1]
  if(kind==='wood'&&v[2]>2.7&&v[3]<.3)key=motion.wind[windIndex][0]
  emit(kind,c,...v)
  if(key)rows[rows.length-1]+=','+key
 }
 const trees=[],keep=[]
 for(let i=0;i<rows.length;i++){
  const [kind,c,x,y,z]=rows[i].split(',')
  if(kind==='box'&&(c==='664634'||c==='77482e')){
   trees.push([+x,+y,Math.max(4.25,+z*(c==='664634'?2.84:2))])
   i+=c==='664634'?5:2
  }else keep.push(rows[i])
 }
 rows.length=0;rows.push(...keep)
 let seed=503,r=()=> (seed=seed*16807%2147483647)/2147483647
 const bark=['583729','684331','815139','906245']
 function limb(a,b,d,i){
  let v=a.map((x,k)=>b[k]-x),p=a.map((x,k)=>x+v[k]/2)
  put('wood',bark[i],...p,d,d,Math.hypot(...v)+d*.38,...v)
 }
 const palettes=[['315a40','477440','76963e','a3b744'],['425e37','718439','a4a435','d1b543'],['315946','53784a','709642','98ad48'],['77412c','a95829','dc8434','f3b542']]
 function tree([x,y,h],index,home=false){
  windIndex=index%4;const at=(a,b,z)=>[x+a,y+b,z],leaf=(...v)=>put('crown',...v)
  const colors=palettes[home?1:index%11===0?3:index%3]
  const w=home?.52:.32+h*.032
  limb(at(0,0,0),at(0,0,h*.59),w,1)
  limb(at(0,0,h*.54),at(.16,-.09,h*.86),w*.7,2)
  if(home){
   for(let j=0;j<23;j++){
    const t=j*2.4,dx=.246*Math.cos(t),dy=.246*Math.sin(t),z=.19+(j*1.451)%2.9
    limb(at(dx,dy,z),at(dx*.94,dy*1.03,z+.36+.23*Math.sin(t)),.041+j%3*.006,j%3)
   }
   limb(at(0,0,1.21),at(0,.82,1.82),.137,2)
   for(let k=0;k<6;k++){
    const t=k*1.047
    leaf(colors[k%4],x+.39*Math.sin(t),y+2.42+.42*Math.cos(t),2.35+.24*Math.sin(2*t),.58,.53,.45)
   }
  }
  for(let j=0;j<4;j++){
   const t=j*1.571+index
   limb(at(0,0,.46),at(.78*Math.cos(t),.78*Math.sin(t),.025),w*.42,0)
  }
  for(let j=0;j<5;j++){
   const t=index*1.16+j*2.4+r()*.35,L=j===4?.3:1.6+r()*.92
   const dx=L*Math.cos(t),dy=L*Math.sin(t),z=h*(.84+j*.055)
   const elbow=at(dx*.56,dy*.56,h*(.58+.063*j)),tip=at(dx,dy,z)
   limb(at(j>2?.09:0,0,h*(.4+j*.081)),elbow,w*(.49-.034*j),1)
   limb(elbow,tip,w*.25,2)
   leaf(colors[j%3],...tip,2.8,2.65,1.94)
   const fork=at(dx*.77-.82*Math.sin(t),dy*.77+.82*Math.cos(t),z+.62)
   limb(elbow,fork,w*.14,3)
   leaf(colors[2+(j%2)],...fork,1.96,2.13,1.49)
   if(home||index%3===0){
    const twig=at(dx*.71+.78*Math.sin(t),dy*.71-.78*Math.cos(t),z-.68)
    limb(elbow,twig,w*.105,3)
    leaf(colors[1],...twig,1.28,1.34,.96)
    if(home)for(let k=0;k<7;k++){
     let a=.898*k+t
     leaf(colors[(k+j)%4],twig[0]+.57*Math.cos(a),twig[1]+.57*Math.sin(a),twig[2]+.32*Math.sin(2*a),.63,.59,.49)
    }
   }
   if(home||index<58)leaf(colors[1],dx+x+.52*Math.cos(t),dy+y+.58*Math.sin(t),z-.36,1.42,1.27,.96)
  }
 }
 const river=require('./river')
 trees.forEach((t,i)=>{
  if(t[0]>5&&t[0]<21&&t[1]>-7&&t[1]<12)t=[t[0],t[1]+20,t[2]]
  const mark=rows.length
  tree(t,i)
  // Consume the same random samples so unrelated trees keep their shape.
  if(river.clear(t[0],t[1]))rows.length=mark
 })
 const dark='241c23',cream='ffe1a5',eye='151720'
 function model(x,y,z){
  return (c,a,b,h,w,l,d,k='detail')=>put(k,c,x+a,y+b,z+h,w,l,d)
 }
 function squirrel(x,y,z){
  const group=motion.leap(animal,x,y,false);id=group;const m=model(x,y,z)
  m('ba5725',0,0,.183,.216,.244,.33,'pet')
  m('e99548',0,-.087,.19,.161,.11,.232)
  m(cream,-.016,-.128,.204,.112,.052,.184)
  m('d2692d',0,-.109,.367,.196,.197,.187,'pet')
  m('efaf67',0,-.192,.337,.123,.117,.081)
  m(dark,0,-.247,.35,.059,.04,.04)
  for(let s of [-1,1]){
   m('a34322',s*.063,-.073,.45,.063,.066,.116)
   m('f5a36a',s*.067,-.094,.46,.042,.039,.068)
   m(eye,s*.083,-.158,.383,.039,.042,.045)
   m('ffffff',s*.099,-.166,.391,.011,.012,.012)
   m('a5451d',s*.074,.023,.123,.128,.203,.197)
   m('713524',s*.083,-.067,.047,.085,.193,.066)
   m('ac4721',s*.073,-.137,.237,.063,.156,.069)
   m('e99146',s*.043,-.195,.235,.063,.06,.049)
  }
  m('744025',0,-.206,.239,.079,.08,.105)
  m('503326',0,-.206,.28,.093,.088,.044)
  id=motion.leap(animal,x,y,true);for(let j=0;j<19;j++){
   let t=j/18,u=.087+.27*Math.sin(t*2.96),v=.105+.495*t+.057*Math.sin(t*5),d=.095+.105*Math.sin(t*2.6)
   m(j>15?'ffbe74':j%3?'c65b24':'a44723',0,u,v,d,d*1.08,d*1.23)
   m('ed8d38',-.029,u+.032,v+.02,d*.82,d*.95,d)
  }
  id=0;add('squirrel',[x,y-.16,z+.38],[x,y-.245,z+.35],[x,y,z+.22],.19,[x,y+.21,z+.39],group)
 }
 function pecker(x,y,z){
  const head=motion.peck(animal++),body=model(x,y,z),m=(c,a,b,h,w,l,d,k)=>{
   id=h>.1?head:0;body(c,b,a,h,l,w,d,k);id=0
  }
  m('212437',0,0,0,.183,.142,.351,'pet')
  m('eee0bf',.051,0,.025,.121,.146,.25)
  m('202331',.046,0,.175,.175,.153,.167,'pet')
  m('e73420',.017,0,.25,.153,.131,.068)
  m('b6221e',-.045,0,.269,.106,.082,.044)
  for(let j=0;j<6;j++)m('473e39',.135+.014*j,0,.18,.047,.047-.006*j,.054-.008*j)
  for(let s of [-1,1]){
   m('faf0ce',.058,s*.068,.161,.119,.032,.052)
   m(eye,.083,s*.078,.185,.031,.019,.031)
   m('ffffff',.088,s*.088,.191,.007,.007,.007)
   m('303248',-.034,s*.054,-.029,.129,.054,.253)
   for(let i=0;i<5;i++)m('ebe5d3',-.05,s*.079,.024-.032*i,.083-i*.007,.009,.011)
   m('786040',.118,s*.048,-.072,.198,.029,.033)
  }
  m('b21f27',.016,0,-.134,.12,.109,.102)
  m('1b2333',-.044,0,-.198,.084,.099,.235)
  add('woodpecker',[x,y+.08,z+.18],[x,y+.19,z+.18],[x,y,z],.16,[x,y+.04,z+.18],head)
 }
 for(let [i,[x,y]] of [[-56,6],[-31,-14],[26,11],[44,-16],[72,13],[-89,-15],[14,-32],[7,35]].entries()){
  tree([x,y,6.7],i,true)
  limb([x,y,1.82],[x,y+1.58,1.82],.2,1)

  tree([x,y+5.04,6.2],i+1,false)
  limb([x,y+5.04,1.82],[x,y+3.66,1.82],.2,1)
  limb([x,y+5.04,1.12],[x,y+4.19,1.82],.12,2)
  squirrel(x,y+.96,1.92);pecker(x-.145,y-.385,2.40)
 }
 function bear(x,y){
  const base=motion.walk(bearIndex,x,y,0),left=motion.walk(bearIndex,x,y,-1),right=motion.walk(bearIndex++,x,y,1)
  id=base;const m=model(x,y,0)
  m('51382d',0,.22,.93,1.03,1.73,1.14,'pet')
  m('604233',-.03,-.19,1.14,1.02,1.07,.93,'pet')
  m('664333',-.19,-.68,1.19,.86,.82,.804,'pet')
  m('ae7950',-.395,-.946,1.08,.542,.483,.389,'pet')
  m('251f21',-.516,-1.081,1.143,.294,.243,.185)
  m('392426',-.495,-1.047,1.014,.257,.226,.048)
  for(let s of [-1,1]){
   m('54372e',-.14+s*.305,-.634-s*.155,1.491,.224,.223,.253)
   m('322424',-.193+s*.305,-.697-s*.155,1.49,.15,.123,.164)
   m('936344',-.379+s*.177,-.951-s*.103,1.328,.18,.117,.081)
   m(eye,-.392+s*.174,-.972-s*.1,1.277,.089,.083,.089)
   m('ffdeac',-.419+s*.174,-1.001-s*.1,1.294,.021,.022,.024)
   for(let j of [-1,1]){
    id=s*j>0?left:right;let b=.145+j*.526+s*.085
    m('483028',s*.308,b,.56,.427,.518,1.04,'pet')
    m('382827',s*.308,b-.096,.143,.437,.617,.27,'pet')
    for(let i=-1;i<=1;i++)m('bd9f79',s*.308+i*.092,b-.388,.102,.046,.091,.052)
   }
   id=base
  }
  id=0;add('bear',[x-.41,y-.98,1.27],[x-.57,y-1.17,1.14],[x-.17,y-.59,1.13],.76,[x,y+.46,.95],base)
 }
 for(let p of [[-110,18],[-104,-53],[108,26],[105,-42],[23,81],[-27,-82]])bear(...p)
 require('./quiet')((track,...args)=>{id=track;put(...args);id=0},add,motion)
 require('./people')(rows,people,emit,motion)
 require('./canopy')(rows,emit,add,motion)
 require('./pets')(rows,people,motion)
 require('./cabin')(rows,emit,add,motion,Number(people[0].split(',')[14]))
 require('./coast')(rows,emit,add,motion)
 river.build(rows,emit,add,motion)
 require('./aviary')(rows,emit,add,motion)
 require('./encounters')(rows,people,motion)
 const prior=people.length
 require('./divide')(rows,emit,add,motion)
 require('./encounters')([],people.slice(prior),motion,true)
 require('./school')(rows,emit,add,motion)
 const sea=people.length
 require('./offshore')(rows,emit,add,motion)
 require('./encounters')([],people.slice(sea),motion,true)
 motion.save()
}

