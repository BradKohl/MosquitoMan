// East expansion in metres. Preserve the open connections to the coastal road.
const shops=[76,56,35,12,-6,-24,-53,-64]
const streets=[67,47,24,-14.5,-45,-72.5]
const towerY=[34,13,-6,-25,-40,-57,-68]
const labels=['CAFE','BAKERY','BOOKS','MARKET','BLOOM','BIKES','RX','TOYS']
const paints=['24645c','ba4a45','344e79','ed983c','a44877','19798e','418044','6853ab']
const ink='223445',milk='fff3d5',stone='e5d4b7',road='505868',gold='ffd671'
const glyphs={A:'25755',B:'65656',C:'34443',D:'65556',E:'74747',F:'74744',I:'72227',K:'55655',L:'44447',M:'57755',O:'75557',R:'65655',S:'74717',T:'72222',X:'55255',Y:'55222'}
function buildTown(yard,fs,path){
 const box=(c,...a)=>yard.push(['box',c,...a.map(v=>+v.toFixed(4))].join(','))
 const ball=(c,...a)=>yard.push(['leaf',c,...a.map(v=>+v.toFixed(4))].join(','))
 // Extend solid terrain beyond the original 120 m grass apron.
 box('879556',139.5,-1,-.12,39,178,.24)
 const cuts=[]
 for(let i=-155;i<=169;i++){
  const y=i/2,link=streets.some(v=>Math.abs(v-y)<3.1)
  cuts.push([i,link?177:220,y>46?266:310])
 }
 fs.appendFileSync(path,'\n'+cuts.join('\n'))
 function letters(text,x,y,z,s){
  for(let j=0;j<text.length;j++){
   let a=glyphs[text[j]]
   for(let k=0;k<5;k++)for(let b=0;b<3;b++)if(a[k]&(4>>b))
    box(milk,x,y+(j*4+b-(text.length*4-2)/2)*s,z+(2-k)*s,.08,s*1.025,s*1.025)
  }
 }
 // Two avenues, six cross streets, raised pavements and marked crossings.
 for(let x of [114,135]){
  let end=x===114?81:48
  box(road,x,(end-75)/2,.031,5,end+75,.062)
  for(let y=-74;y<end;y+=2.6)if(streets.every(v=>Math.abs(v-y)>2.8))box(gold,x,y,.071,.098,1.37,.013)
  for(let side of [-1,1])for(let y=-73;y<=end;y+=4){
   if(streets.some(t=>Math.abs(y-t)<3.9))continue
   box('cebeaa',x+side*3.38,y,.061,1.76,3.98,.122)
   if(side<0&&(y+73)%16===0){
    box(ink,x-2.81,y,1.91,.11,.11,3.82);box(ink,x-2.4,y,3.86,.97,.21,.16);box(gold,x-2.14,y,3.75,.48,.18,.09)
   }
  }
 }
 for(let y of streets){
  let end=y>50?114:135
  box(road,(86+end)/2,y,.029,end-86,4,.058)
  for(let s of [-1,1])for(let x=90;x<end-2;x+=2)if(Math.abs(x-114)>3)box(stone,x,y+s*2.55,.056,2,1.1,.112)
  for(let x=90;x<end-2;x+=2.6)if(Math.abs(x-114)>3)box(gold,x,y,.065,1.32,.09,.01)
  for(let x of [114,135])if(x<=end)for(let j=-2;j<=2;j++)box(milk,x+j*.86,y+(y===-72.5?2.55:-2.55),.075,.43,1.13,.01)
 }
 for(let i=0;i<shops.length;i++){
  const y=shops[i],c=paints[i],h=3.9+.38*(i%3),w=4.38
  const B=(t,x,v,z,...a)=>box(t,x,y+v,z,...a),O=(t,x,v,z,...a)=>ball(t,x,y+v,z,...a)
  B(stone,119,0,.06,5,8.86,.12)
  B('bb956e',125.5,0,.083,9,8.8,.166)
  B('e8cfa9',130,0,h/2,.19,8.8,h)
  B(ink,125.5,0,h,9.36,9.18,.24)
  B(stone,125.5,0,h+.15,9.58,9.35,.11)
  B(c,120.83,0,h-.55,.38,8.97,1.15)
  letters(labels[i],120.6,y,h-.55,.15)
  B(ink,120.91,0,(h-1.1+2.51)/2,.25,8.9,h-3.61)
  for(let j=-8;j<=8;j++){
   let hue=j%2?milk:c
   B(hue,120.23,j*.516,2.63,1.59,.515,.12)
   B(hue,119.47,j*.516,2.51,.1,.515,.21)
  }
  for(let s of [-1,1]){
   B(i%2?'b67459':'e7cfab',125.5,s*w,h/2,9,.22,h)
   B(c,121,s*2.65,.47,.26,3.55,.76)
   B(milk,121,s*2.65,.9,.54,3.51,.12)
   for(let u of [.91,2.69,4.27])B(ink,121,s*u,1.39,.21,.13,2.46)
   B(ink,126,s*2.2,h-.27,3.4,.44,.15)
   B('fff2ad',126,s*2.2,h-.37,3.18,.32,.08)
   for(let j=0;j<3;j++)B('8c553e',124,s*3.92,.44+j*.55,4.6,.86,.091)
   for(let j=0;j<9;j++){
    let color=paints[(j+i+(s+1)*2)%8],x=122.15+.457*j
    for(let tier=0;tier<3;tier++){
     let z=.64+tier*.55
     if(i===1||i===3||i===7)O(i===1?'e4af61':color,x,s*3.83,z,.39,.48,.29)
     else B(color,x,s*3.83,z,.33,.37,.3)
    }
   }
  }
  B(c,125,0,.64,.77,2.74,.94);B(milk,125,0,1.14,.96,2.96,.11)
  B(ink,125,.81,1.35,.21,.48,.31);B('7bc4a7',124.88,.81,1.38,.03,.35,.16)
  for(let j=-2;j<=2;j++){
   let v=j<0?-2.72+j*.48:2+j*.46
   if(i===4){
    B('a35d46',120.97,v,1.11,.31,.31,.32);B('37784b',120.97,v,1.45,.045,.044,.41)
    for(let p=0;p<6;p++)O(paints[(j+8)%8],120.95,v+.12*Math.cos(p),1.68+.12*Math.sin(p),.14,.15,.15)
    O(gold,120.87,v,1.68,.11,.16,.16)
   }else if(i===6){
    B(milk,120.96,v,1.23,.22,.19,.5);B(c,120.96,v,1.24,.24,.21,.17)
   }else if(i!==5)O(i===1?'efc582':paints[(i+j+8)%8],120.98,v,1.14,.41,.41,.37)
  }
  if(i===5)for(let side of [-1,1]){
   for(let j of [-1,1]){
    let v=2.65*side+j*.63
    for(let q=0;q<16;q++)O(ink,120.79,v+.37*Math.cos(q*Math.PI/8),1.36+.37*Math.sin(q*Math.PI/8),.081,.16,.16)
    B('de5040',120.78,v,1.72,.08,.08,.74)
   }
   B(c,120.77,2.65*side,1.61,.081,1.35,.08);B(ink,120.78,2.65*side-.63,2.06,.17,.38,.08)
  }
  if(i===0||i===1)for(let s of [-1,1]){
   B(ink,119.17,s*2.8,.46,.12,.12,.8);B('975a39',119.17,s*2.8,.89,.9,.9,.11)
   for(let j of [-1,1])B(c,119.17,s*2.8+j*.82,.27,.47,.48,.42)
   B(milk,119.17,s*2.8,1.04,.17,.15,.21)
  }
 }
 // Open lobbies, fly-through windows, apartment balconies and furnished floors.
 for(let i=0;i<towerY.length;i++){
  const y=towerY[i],office=i%2===0,floors=[7,5,10,4,8,6,5][i],width=10
  const B=(c,x,v,z,...a)=>box(c,x,y+v,z,...a)
  const wall=office?'507187':i===3?'ba6954':'d7a87c',frame=office?'223d53':'744337'
  B(stone,138.8,0,.063,2.65,width,.126)
  B(ink,140.12,0,2.62,2.14,5,.21);B(gold,139.04,0,2.61,.086,4.92,.116)
  for(let k=0;k<=floors;k++){
   let z=k*3.24
   B(office?'8799a2':'d5b794',146,0,z+.092,12,width,.184)
   B(frame,146,0,z+.055,12.39,width+.33,.11)
   if(k===floors){
    for(let v of [-2,2]){B('8a9a9e',149,v,z+.62,2.5,2,.96);B(ink,149,v,z+1.14,2,1.6,.09)}
    B(ink,145,1,z+1.9,.14,.14,3.7);B('ff543b',145,1,z+3.85,.24,.24,.27);break
   }
   for(let s of [-1,1]){
    B(wall,146,s*4.93,z+1.62,12,.18,3.24)
    for(let j of [-1,0,1])B(frame,146+j*5.78,s*5,z+1.62,.43,.26,3.25)
    let x=s===1?152:140
    B(frame,x,0,z+3,.22,10,.41)
    for(let j=-2;j<=2;j++)if(j||k||s>0)B(frame,x,j*2.37,z+1.55,.29,.2,3)
    if(k||s>0)B(wall,x,0,z+.56,.3,9.81,.78)
    else for(let j of [-1,1])B(wall,x,j*3.6,z+.56,.3,2.5,.78)
    B('ffefb8',146,2.48*s,z+3.051,3,.51,.062)
    if(office){
     B('8c644d',145,2.83*s,z+.91,2.24,1.2,.112)
     for(let j of [-1,1])B(ink,145+j*.88,2.83*s,z+.53,.14,.96,.74)
     B(ink,145,2.83*s,z+1.3,.19,1.03,.66);B('659fbc',144.89,2.83*s,z+1.3,.04,.93,.55)
     B('283343',146.14,2.83*s,z+.49,.56,.66,.62)
    }else{
     B(paints[(i+k)%8],144,s*3.8,z+.49,2.49,1.42,.62)
     B(milk,144.87,s*3.8,z+.86,.67,1.21,.18)
     B(ink,147,s*4.78,z+1.42,2.03,.12,1.14)
    }
   }
   if(!office&&k){
    B(stone,139.15,0,z+.106,1.81,8,.18)
    B(frame,138.29,0,z+1.12,.12,8,.13)
    for(let j=-4;j<=4;j++)B(frame,138.29,j,z+.66,.07,.079,.97)
    for(let j of [-1,1])ball('56834d',139,y+j*3.37,z+.61,.76,.73,.92)
   }
  }
 }
}
// Keep a clear central aisle on each shop floor. Walkers use the crossings, not the car lanes.
function trip(r,from,porch,door,entry,idx,start,until,staff=false,office=false){
 const y=(office?towerY:shops)[idx],x=office?140:121,homeY=entry[1]
 let best=Infinity,cross
 for(let t of streets){
  if(office&&t>50)continue
  let c=Math.abs(homeY-t)+Math.abs(y-t)
  if(c<best){cross=t;best=c}
 }
 const lane=cross+(cross===67||cross===47||cross===24||cross===-14.5||cross===-45?-2.55:2.55)
 const way=[porch,door,entry,[89.37,lane,.12],[110.6,lane,.12],[117.43,lane,.12]]
 if(office)way.push([132,lane,.12],[138.24,lane,.12])
 way.push([office?138.24:117.43,y,.12],[x+.61,y,.177])
 r.hold(start).path(way,1.72)
 if(staff){
  r.path([[x+2,1.96+y,.17],[x+5.38,y+1.96,.17],[x+5.38,y,.17]])
  while(r.t+40<until){
   r.hold(r.t+22).to([x+6.27,y-2.51,.17]).hold(r.t+8,0,Math.PI/2).to([x+5.38,y,.17])
  }
  r.hold(until).path([[x+5.38,y+1.96,.17],[x+2,y+1.96,.17]])
 }else{
  r.to([x+1.85,y-2.7,.17]);r.hold(r.t+9,0,Math.PI/2)
  r.to([x+2.9,y+2.7,.17]);r.hold(r.t+8,0,-Math.PI/2)
  r.to([x+2.96,y,.17]);r.hold(until||r.t+9,0,Math.PI)
 }
 r.path(way.slice().reverse(),1.67).to(from)
}
module.exports={buildTown,trip,streets}

