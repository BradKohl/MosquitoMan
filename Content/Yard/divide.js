// Shared 4 m triangular grid. d increases inland, away from the beach.
module.exports=function(rows,emit,add,motion){
 const {sin,cos,abs,max,min,hypot,PI}=Math
 let seed=1771
 const r=()=> (seed=seed*16807%2147483647)/2147483647
 const blend=(a,b,u)=>a+(b-a)*max(0,min(1,u))
 const peaks=[[-151,156,102],[-117,178,137],[-87,146,88],[-56,164,146],[-29,137,76],[29,153,109],[63,174,155],[96,139,92],[129,165,125],[153,190,89]]
 const flats=[[0,150,29,13],[-32,122,40,10],[24,302,2,22],[-54,382,4,12],[78,450,6,12]]
 function height(x,d){
  const q=sin(x*.071+d*.16+sin(x*.141)*1.4)+.5*cos(x*.13-d*.29)
  let h=0
  if(d<238){
   let ridge=max(0,1-abs(d-157-9*sin(x*.13))/77)
   h=30*ridge
   for(let [a,b,z] of peaks){
    const u=x-a+.16*(d-b),v=d-b
    h=max(h,z-2.19*hypot(u*1.15,v)-.27*abs(u-v))
   }
   h=max(0,(h+ridge*(q*4+10*(r()-.5)+4*sin(d*.47+x*.43))))*min(1,(d-90)/14,(238-d)/14)
  }else{
   let fold=sin(.106*x+.15*d+sin(.05*x+d*.035)*2.8)
   h=(1.3+7*(1-abs(fold))**2+.92*q+2.9*sin(.036*x-.042*d)**2)*min(1,(d-238)/32)
  }
  for(let [a,b,z,w] of flats)h=blend(z,h,(hypot(x-a,d-b)-w)/10)
  return max(0,h)
 }
 let grid=[],lines=[]
 for(let j=0;j<=110;j++){
  grid[j]=[]
  for(let i=0;i<=80;i++){
   let x=i*4-160,d=90+j*4,z=grid[j][i]=+height(x,d).toFixed(3)
   let c=d>=238?['d47b47','e69854','f5b968','ffcf86'][min(3,Math.floor(z*.28+r()*.9))]:
   z>53+8*sin(x*.23)+8*r()?['d3e9ff','f7ffff','e4efff'][i%3]:z>23?['586585','707d98','949bb4'][j%3]:d>198?'ab7364':z>8?'57766e':'738557'
   lines.push([x,-d,z,c].join(','))
  }
 }
 require('fs').writeFileSync(__dirname+'/divide.csv',lines.join('\n'))
 function ground(x,d){
  let a=(x+160)/4,b=(d-90)/4,i=Math.floor(a),j=Math.floor(b),u=a-i,v=b-j
  return u+v<1?grid[j][i]*(1-u-v)+grid[j][i+1]*u+grid[j+1][i]*v:
   grid[j+1][i+1]*(u+v-1)+grid[j][i+1]*(1-v)+grid[j+1][i]*(1-u)
 }
 function limb(c,x,y,z,a,b,h,w){emit('wood',c,x+a/2,y+b/2,z+h/2,w,w,hypot(a,b,h),a,b,h)}
 const dot=(c,...p)=>emit('grain',c,...p)
 // Above the tree line, shards of glacier ice. Below it, tapered subalpine firs.
 for(let i=0;i<285;i++){
  let x=r()*284-142,d=94+r()*108,z=ground(x,d),y=-d
  if(abs(x)<13||hypot(x+32,d-122)<10)continue
  let h=1.6+r()*5
  if(z>42){limb('a1dbe8',x,y,z-1,r()-.5,r()-.5,h,h*.19);continue}
  limb('573a38',x,y,z-.45,0,0,h,.11*h)
  for(let k=0;k<4;k++){
   let w=h*(.58-.104*k)
   emit('crown',k===3?'d0ebed':k%2?'225353':'326763',x,y,z+h*(.31+k*.2),w,w,h*.39)
  }
 }
 for(let i=0;i<122;i++){
  let x=r()*300-150,y=-123-r()*67,z=46+r()*15
  if(abs(x)>13)emit('mistbank','e9f4ff',x,y,z,15+r()*31,8+r()*14,2+r()*5)
 }
 // Sun-baked stacks of red sandstone.
 for(let i=0;i<64;i++){
  let x=r()*286-143,d=250+r()*265,z=ground(x,d)
  if(flats.some(([a,b,,w])=>hypot(x-a,d-b)<w+12))continue
  let h=5+r()*27,w=4+r()*11
  for(let j=0;j<6;j++)emit('box',['9c4d42','b25138','cd6a44','bc5a39','8d4238','f39c60'][j],x+.3*j,-d,z+h*(j-.3)/6,w*(1.4-.12*j+(j===5?.19:0)),w*(1.18-.08*j),h*.185)
 }
 function cactus(x,d,h){
  let z=ground(x,d),y=-d
  limb('397c59',x,y,z-.24,0,0,h+.24,.14*h)
  for(let s of [-1,1]){
   let k=h*(.34+r()*.3)
   limb('469661',x,y,z+k,.24*h*s,0,.08*h,.105*h)
   limb('51985c',x+.24*h*s,y,z+k+.07*h,0,0,.26*h,.11*h)
   dot('fc5270',x+.24*h*s,y,z+k+.34*h,.13*h,.12*h,.1*h)
  }
 }
 for(let i=0;i<218;i++){
  let x=r()*286-143,d=245+r()*274
  if(hypot(x-24,d-302)>15)cactus(x,d,.68+r()*3.4)
 }
 for(let [x,d,z,w] of [[0,150,29,3.6],[24,302,2,8]]){
  emit('water','3cdadf',x,-d,z+.04,w*2,w*1.5,.12)
  for(let i=0;i<76;i++){
   let a=i*2.4,R=w+.31+r()*2.9,X=x+R*cos(a),Y=-d+.75*R*sin(a)
   if(i%3===0)emit('leaf',d===150?'bce3f4':'af6348',X,Y,z+.14,.88,.73,.53)
   if(d===302&&i%8===0){
    let h=4+r()*4
    limb('965738',X,Y,z,.67,0,h,.35)
    for(let k=0;k<9;k++){
     let u=cos(k*.698),v=sin(k*.698),col=k%2?'388056':'69a043'
     for(let j=0;j<5;j++){
      let t=j*.54,level=z+h+.76*t-.39*t*t+.22*sin(k*4)*t
      limb(col,X+.67+u*t,Y+v*t,level,.54*u,.54*v,.3-.42*t,.136)
      for(let side of [-1,1]){
       let dx=side*.33*sin(.6+j*.55)
       limb(col,X+.67+u*t,Y+v*t,level,.48*u-v*dx,.48*v+u*dx,.14-.42*t,.186)
      }
     }
    }
   }else{
    for(let k=0;k<4;k++){
     let q=k*PI*.5
     dot('65935d',X+.085*cos(q),Y+.085*sin(q),z+.09,.16,.13,.22)
     dot(d===150?'ba98ff':'ffe35c',X+.052*cos(q),Y+.052*sin(q),z+.24,.1,.1,.08)
    }
   }
  }
 }
 // Rock ledges on the east banks leave room to land and recover beneath them.
 for(let [x,y,z,c] of [[6,-150,29,'8499b4'],[36,-302,2,'b85c3e']]){
  emit('box',c,x+1.71,y,z+1,.85,4,2.1)
  emit('box',c,x,y,z+2.2,4.75,4.4,.57)
  emit('leaf',c,x+.46,y,z+2.49,3.6,3.4,.82)
 }
 // Shared rigs for four species. Circular patrol with intermittent hops, scent and vascular targets.
 function mammal(name,x,d,z,s,coat,ears,hunter,index){
  let span=hunter?1.82:.98,h=.32*s,period=hunter?14:9
  let id=motion.loop(x,-d,period,t=>{
   let a=2*PI*t/period+index
   return [span*cos(a),span*sin(a),s*(hunter?.036:.17)*max(0,sin(a*(hunter?14:9)))**2,a+PI/2]
  })
  function part(c,a,b,u,l,w,h,k='grain'){
   emit(k,c,x+a*s,-d+b*s,z+u*s,l*s,w*s,h*s);rows[rows.length-1]+=','+id
  }
  part(coat,0,0,.33,.84,.39,.41,'pet');part(coat,.391,0,.51,.42,.38,.41,'pet')
  part('fff0da',.56,0,.454,.238,.23,.147);part('322431',.679,0,.47,.08,.1,.08)
  for(let j of [-1,1]){
   part(coat,.32,j*.125,.675+ears*.28,.14,.14,ears)
   part('e39987',.362,j*.125,.69+ears*.28,.075,.095,ears*.75)
   part('21192b',.515,j*.136,.564,.079,.079,.071)
   for(let k of [-1,1])part(coat,.242*k,j*.117,.128,.125,.13,.29)
  }
  part(coat,-.48,0,.333,hunter?.64:.2,.2,.21)
  if(hunter)part('fff3db',-.734,0,.347,.195,.178,.19)
  add(name,[x+.51*s,-d,z+.56*s],[x+.68*s,-d,z+.47*s],[x+.24*s,-d,z+.39*s],s*.231,[x-.32*s,-d,z+h],id)
 }
 for(let [i,[x,d,z]] of flats.entries()){
  let cold=d<220
  for(let k=0;k<4;k++){
   let X=x+(k%2?1:-1)*2.3,Y=d+(k<2?1:-1)*(i===2?13:6.25)
   mammal(k?cold?'pika':'jerboa':cold?'snowfox':'fennec',X,Y,z,k?.47:1.06,k?cold?'987660':'ddb171':cold?'edf8ff':'eda456',k?cold?.18:.33:cold?.29:.53,!k,k)
  }
 }
}
