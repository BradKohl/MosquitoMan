// Meadow school. West doors face the road. South doors lead to recess.
module.exports=function(rows,put,add,motion){
 const box=(...args)=>put('box',...args),oval=(...args)=>put('leaf',...args)
 const cream='ffdfaa',red='bc5943',blue='246a87',gold='ffb532',ink='293953',mint='3fbba0'
 function beam(c,a,b,d){
  const v=b.map((x,i)=>x-a[i])
  put('wood',c,...a.map((x,i)=>x+v[i]/2),d,d,Math.hypot(...v),...v)
 }
 // Connect to the garage apron, then turn past the crosswalk.
 function street(x,y,w,h){
  box('505969',x,y,.033,w,h,.06)
  const flat=w>h
  for(let i=1;i<(flat?w:h)-.5;i+=2)box(gold,x+(flat?i-w/2:0),y+(flat?0:i-h/2),.067,flat?1:.09,flat?.09:1,.007)
  for(let s of [-1,1])box('cbbea6',x+(flat?0:s*w/2),y+(flat?s*h/2:0),.06,flat?w:.22,flat?.22:h,.115)
 }
 street(5,9.1,3.8,5.2);street(12.9,10.45,12,3.8);street(20.8,6.47,3.8,11.76);street(32.9,2.5,20.4,3.8);street(45,4.5,3.8,7.8)
 for(let i=0;i<7;i++)box('fff3d2',41,1+i*.5,.077,1.68,.28,.012)
 for(let x of [24,33,39])for(let s of [-1,1]){
  box(ink,x,2.5+s*2.42,1.49,.085,.085,2.98);box(ink,x,2.5+s*2.1,3,.12,.75,.09);box('fff2af',x,2.5+s*1.9,2.92,.28,.53,.1)
 }
 box('d3c6ac',48.5,6.5,.055,3,5,.11)
 box('b88253',58,6.5,.035,16,13,.07)
 for(let i=0;i<26;i++)box('cf9e67',58,i*.5+.24,.072,16,.465,.008)
 for(let x of [50,66]){
  for(let y of [1,4,9,12])box(red,x,y,1.95,.26,1.95,3.9)
  for(let y of [2.5,10.5]){
   box(red,x,y,.48,.26,1.2,.96);box(cream,x,y,3.46,.3,1.2,.88)
   box(cream,x,y,.99,.5,1.45,.1)
  }
  if(x===66)box(red,x,6.5,1.92,.26,3.1,3.84)
 }
 for(let y of [0,13]){
  for(let s of [-1,1]){
   let x=58+5*s
   box(red,x,y,.49,6,.25,.98);box(cream,x,y,3.44,6,.27,.92)
   box(cream,x,y,1,6.2,.46,.1)
   for(let k=-1;k<=1;k++)box(red,x+k*2.85,y,2,.36,.3,2.15)
  }
  if(y)box(red,58,y,1.95,4,.26,3.9)
 }
 box(ink,58,6.5,4,16.92,13.86,.33)
 for(let j=0;j<12;j++)box(j%2?'447788':'39667b',58,6.5,4.2+.15*j,16.9,13.9-j*1.12,.17)
 box(cream,49.5,6.5,3.44,.48,6.1,1.28)
 box(blue,49.2,6.5,2.79,2.35,5.46,.18)
 for(let y of [4.1,8.9])box(gold,48.32,y,1.42,.19,.19,2.84)
 const letters=['111100111001111','111100100100111','101101111101101','111101101101111','111101101101111','100100100100111']
 letters.forEach((l,i)=>[...l].forEach((p,j)=>{if(+p)box(ink,49.24,4.54+.69*i+.16*(j%3),3.69-.155*Math.floor(j/3),.064,.166,.165)}))
 // Clock tower, bell, flag.
 box(cream,52,6.5,6.3,2.3,2.3,2.18);box(blue,52,6.5,7.5,2.75,2.75,.28)
 oval(ink,50.8,6.5,6.42,.14,1.7,1.7);oval('fff6d8',50.745,6.5,6.42,.09,1.48,1.48)
 beam(ink,[50.68,6.5,6.42],[50.68,6.5,7],.07);beam(ink,[50.68,6.5,6.42],[50.68,6.15,6.28],.07)
 box(ink,52,6.5,8.41,.055,.055,1.8);box(red,52,6,8.95,.05,1,.58)
 for(let y of [3.15,9.85]){
  box('194c48',65.76,y,1.72,.14,4.8,1.5)
  for(let j=0;j<7;j++)box(cream,65.68,y+.5,2.21-j*.14,.024,1.2+Math.sin(j),.033)
  for(let x of [53,55,61,63])for(let dy of [-.91,.91]){
   let b=y+dy
   box('eeb467',x+.44,b,.59,.55,1.06,.08)
   for(let q of [-1,1])box(ink,x+.44,b+.41*q,.31,.08,.08,.54)
   box(blue,x,b,.355,.46,.48,.08);box(ink,x,b,.2,.12,.12,.31)
   box('fff6da',x+.43,b,.65,.29,.38,.03);box(red,x+.42,b+.24,.66,.25,.03,.03)
  }
 }
 // Recess lawn, safety mat, two towers, rope bridge, slide and climbing wall.
 box('cbac78',57,-7,.018,21,13,.036)
 box('40988b',51,-6,.045,7.8,10,.054)
 for(let y of [-3,-9]){
  for(let x of [50,52])for(let s of [-1,1])box(blue,x,y+s,1.59,.14,.14,3.18)
  box(gold,51,y,1.54,2.2,2.16,.14)
  for(let k=0;k<7;k++)box(red,51,y,3.15+k*.145,2.85-k*.37,2.85-k*.37,.16)
 }
 for(let j=0;j<=15;j++){
  let y=-4-j*4/15,z=1.56-.44*Math.sin(j*Math.PI/15)
  box(j%2?gold:'ef8256',51,y,z,1.24,.22,.08)
  for(let s of [-1,1]){box(cream,51+.61*s,y,z+.38,.04,.04,.76);box(ink,51+.61*s,y,z+.76,.065,.28,.065)}
 }
 for(let i=0;i<22;i++){
  let t=i/21,x=52.16+3*t,z=.22+1.33*(1-t*t*(3-2*t))
  box('ec4a3c',x,-9,z,.18,.94,.12)
  for(let s of [-1,1])box(gold,x,-9+s*.47,z+.11,.18,.09,.24)
 }
 for(let j=0;j<7;j++)box(gold,49.9,-3,.25+j*.2,.12,1,.09)
 box(blue,51,-1.91,.85,2,.15,1.6)
 for(let j=0;j<17;j++)oval([gold,red,mint][j%3],50.25+(j*7%13)*.12,-1.8,.23+j*.078,.21,.14,.14)
 // Swing set, monkey bars, sandpit with bucket and a basketball hoop.
 for(let x of [61,66]){
  for(let s of [-1,1])beam(blue,[x,-4+s*1.16,.06],[x,-4,2.98],.13)
  for(let y of [-9,-10])box(red,x,y,1.22,.11,.11,2.44)
 }
 box(gold,63.5,-4,3,5.18,.16,.16)
 for(let j=0;j<3;j++){
  let x=62+j*1.5
  for(let s of [-1,1])box(ink,x+s*.31,-4,1.79,.034,.034,2.38)
  box([red,mint,blue][j],x,-4,.61,.78,.45,.1)
 }
 for(let y of [-9,-10])box(blue,63.5,y,2.4,5,.12,.12)
 for(let j=0;j<13;j++)box(gold,61+j*.415,-9.5,2.4,.085,1,.085)
 box('ffe199',63,-12,.1,4,2,.16)
 for(let y of [-13,-11])box('965538',63,y,.2,4,.14,.33)
 box(red,62,-12,.32,.32,.32,.32);oval('f6c15f',64,-12,.19,1.15,1.28,.48)
 box(ink,57.8,-13,1.63,.12,.12,3.26);box(cream,57.8,-12.9,3.01,1.73,.1,1.1)
 for(let j=0;j<20;j++)box(red,57.8+.26*Math.cos(j*.314),-12.56+.26*Math.sin(j*.314),2.75,.095,.095,.05)
 // A low picket fence, flower beds and painted hopscotch.
 for(let j=0;j<60;j++){
  let x=46.4+.36*j;if(x>55&&x<60)continue
  box(cream,x,-13.8,.49,.205,.09,.98)
  oval(cream,x,-13.8,.97,.205,.09,.17)
 }
 for(let x of [50.6,64.1])for(let z of [.23,.76])box('ad6340',x,-13.74,z,8,.1,.11)
 for(let y of [2,11]){
  box('965538',49,y,.22,1,3,.42)
  for(let i=0;i<28;i++){
   let x=49+.26*Math.sin(i*2),b=y-1.36+.1*i
   box('628149',x,b,.56,.04,.04,.31);oval([red,gold,'d88aca'][i%3],x,b,.74+.065*Math.sin(i),.18,.19,.22)
  }
 }
 for(let i=0;i<7;i++)for(let k of (i%3===1?[-.29,.29]:[0])){
  box(cream,55.9+k,-1.6-i*.58,.047,.56,.56,.012)
  box([blue,red,mint,gold][i%4],55.9+k,-1.6-i*.58,.059,.49,.49,.012)
 }
 // Build child-sized articulated rigs from the existing clothed campers.
 const parts=rows.map(s=>s.split(',')).filter(a=>a.length===9&&+a[8]>=60&&+a[8]<72)
 for(let i=0;i<10;i++){
  let inside=i<4,x=inside?(i<2?53:61):58,y=inside?(i%2?10.76:2.24):-6
  let id=motion.loop(x,y,12,t=>{
   let a=t*Math.PI/6+i*1.0472
   return inside?[0,0,.074,Math.PI]:[1.52*Math.cos(a),3.52*Math.sin(a),.048+.066*Math.abs(Math.sin(t*6)),Math.atan2(-3.52*Math.cos(a),1.52*Math.sin(a))]
  })
  for(let k=1;k<12;k++)motion.loop(0,0,1,()=>[0,0,0,0])
  for(let [kind,c,...v] of parts){
   let part=+v.pop()-60
   if(c==='d45556')c=[red,blue,gold,mint,'b578bb'][i%5]
   if(c==='995642')c=['995642','edb088','804638','c18165'][i%4]
   put(kind,c,...v.map(a=>.71*a));rows[rows.length-1]+=','+(id+part)
  }
  let z=inside?.86:1.23
  add('awake',[x-.115,y,z+.018],[x-.125,y,z-.038],[x,y,z],.24,[x,y,z-.63],id)
 }
 let ball=motion.loop(58,-6,12,t=>[1.05*Math.cos(t*Math.PI/6),2.95*Math.sin(t*Math.PI/6),.67*Math.abs(Math.sin(t*5*Math.PI/6)),0])
 oval('ed7333',58,-6,.195,.3,.3,.3);rows[rows.length-1]+=','+ball
}
