// Bake continuous tangent-facing flights into the same 24 Hz tracks used by the forest.
module.exports=function(rows,emit,add,motion){
 const {PI,sin,cos,abs,min,max,hypot,atan2}=Math,tau=2*PI
 // Body length, full span, wing beats/sec, breast, mantle, primaries, head, bill.
 const species={
  gull:[.49,1.34,2.8,'fff9e9','abbacb','313643','fffbee','f9a91c'],
  pigeon:[.31,.67,4.4,'9c9ba6','727c99','333349','487f76','404156'],
  owl:[.47,1.19,2.6,'eddec2','785640','5c3e31','f4dcb1','d9a447'],
  hawk:[.53,1.26,2.7,'e4c398','995231','5f382c','744333','ffb525'],
  swift:[.17,.43,6,'373945','333342','241f2c','453e48','282432'],
  bluejay:[.26,.48,4.9,'e1e9f4','378ce8','202f66','408ce2','1e2837'],
  cardinal:[.21,.33,5.6,'f03e23','b7291b','812337','dc2717','ff8921'],
  peacock:[.66,1.53,3.2,'096197','138e76','b46d40','168bcb','c6b99b'],
  chicken:[.46,.92,4.1,'bc5731','793322','234338','da692d','f4b441'],
  swan:[.83,2.21,2.1,'fffefa','f2eddd','ded9ce','fffefa','f26c21'],
  blackswan:[.81,2.06,2.1,'20202c','323441','171820','191822','fb352a'],
  goose:[.67,1.68,2.8,'dcc9a1','847661','473d35','17191f','23222b'],
  heron:[.59,1.79,2.4,'d3e1e2','778fa6','364254','ecf3f1','ffaf29'],
  pelican:[.81,2.27,1.94,'ffefd2','f0dfca','38343b','fff4cf','f6a440'],
  vulture:[.73,2.04,1.88,'2f2c30','403530','726965','a63331','e3ceaf']
 }
 // Cubic B splines have matching velocity at every join, including the end of a tour.
 function curve(knots,u){
  const i=Math.floor(u),f=u-i,v=1-f,p=[0,0,0],d=[0,0,0]
  const w=[v*v*v,4-6*f*f+3*f*f*f,1+3*f+3*f*f-3*f*f*f,f*f*f]
  const dw=[-3*v*v,-12*f+9*f*f,3+6*f-9*f*f,3*f*f]
  for(let k=0;k<4;k++){
   const q=knots[(i+k+knots.length)%knots.length]
   for(let j=0;j<3;j++){p[j]+=q[j]*w[k]/6;d[j]+=q[j]*dw[k]/6}
  }
  return [...p,atan2(d[1],d[0])]
 }
 // Sample canopy tops once. Raise the approach ahead of obstacles, not just at their centres.
 const tops=new Map()
 for(let line of rows){
  const [kind,,...v]=line.split(','),[x,y,z,w,d,h]=v.map(Number)
  if(z+h/2<.6||!['box','crown','leaf','wood','stem','run'].includes(kind))continue
  for(let i=Math.floor(x-w/2);i<=Math.ceil(x+w/2);i++)for(let j=Math.floor(y-d/2);j<=Math.ceil(y+d/2);j++){
   let key=i*512+j
   tops.set(key,max(tops.get(key)||0,z+h*.5))
  }
 }
 let serial=0
 function bird(name,points,duration,phase=0,shift=[0,0,0]){
  let [l,span,hz,breast,back,tip,head,bill]=species[name]
  const id=serial++,water=['goose','swan','blackswan','pelican','heron'].includes(name)
  const ground=name==='chicken'||name==='peacock',long=water||name==='peacock',soar=['vulture','hawk','gull','pelican','owl','heron'].includes(name)
  // Fly a longer excursion between home patrols. Keep formation mates on one course.
  const home=points.length,homeSeconds=duration
  let legs=0
  if(name!=='gull'){
   const squad=name==='goose'?16:id
   const dx=4*sin(squad*1.74),dy=3*cos(squad*.97),h=3*sin(squad*2.39)
   const flyway=[[-39,-10,17],[-63,12,20],[-67,50,30],[-51,57,23],[-20,53,14],[-3,53,11],[22,82,13],[29,105,8],[45,103,6],[46,86,9],[52,53,16],[35,17,17],[5,1,16]]
   if(squad%2)flyway.reverse()
   let tour,cost=Infinity
   // Choose the nearest entry that doesn't force a hairpin on exit or re-entry.
   for(let route of [flyway,[...flyway].reverse()])for(let i=0;i<route.length;i++){
    const candidate=route.slice(i).concat(route.slice(0,i)).map(([x,y,z])=>[x+dx,y+dy,z+h])
    const join=[points[1],points[2],...candidate,points[0],points[1]]
    let score=0
    for(let j of [1,2,join.length-3,join.length-2]){
     const [a,b,c]=join.slice(j-1,j+2)
     const x=b[0]-a[0],y=b[1]-a[1],u=c[0]-b[0],v=c[1]-b[1]
     const dot=(x*u+y*v)/max(.001,hypot(x,y)*hypot(u,v))
     score+=120*max(0,.18-dot)**2+hypot(x,y)
    }
    const joined=points.concat(points.slice(0,3),candidate)
    let prior
    for(let q=home;q<joined.length+.01;q+=.025){
     const a=curve(joined,q)[3]
     if(prior!==undefined)score+=1e5*max(0,.96-cos(a-prior))
     prior=a
    }
    if(score<cost){cost=score;tour=candidate}
   }
   // Rejoin through the first three knots to keep the local loop's tangent intact.
   points=points.concat(points.slice(0,3),tour)
   legs=points.length-home
   duration+=ground?76:water?54:soar?49:42
  }
  const N=duration*24
  const base=[],lift=new Float32Array(N)
  for(let i=0;i<N;i++){
   const elapsed=(i/24+phase*homeSeconds)%duration
   const u=elapsed<homeSeconds?elapsed*home/homeSeconds:home+(elapsed-homeSeconds)*legs/(duration-homeSeconds)
   let p=curve(points,u)
   for(let j=0;j<3;j++)p[j]+=shift[j]
   const [x,y,z]=p
   if(z>.54||!ground&&!water){
    const height=tops.get(Math.round(x)*512+Math.round(y))||0
    if(height>0)for(let j=-45;j<=45;j++){
     const k=(i+j+N)%N
     lift[k]=max(lift[k],(height+.66*span+.38-z)*(.5+.5*cos(j*PI/46)))
    }
   }
   base.push(p)
  }
  let minDot=1,minY=200,maxY=-200
  for(let i=0;i<N;i++){
   let p=base[i],q=base[(i+1)%N],dx=q[0]-p[0],dy=q[1]-p[1]
   minDot=min(minDot,(dx*cos(p[3])+dy*sin(p[3]))/max(1e-9,hypot(dx,dy)))
   minY=min(minY,p[1]);maxY=max(maxY,p[1])
   if(hypot(p[0],p[1],p[2]+lift[i])>158)throw Error(name+' outside flight bounds')
  }
  if(minDot<.8||name==='gull'&&(minY<91||maxY>134))throw Error(name+' failed flight check '+minDot)
  function sample(t,side){
   let i=Math.round(t*24)%N,[x,y,z,yaw]=base[i],a=t*tau/duration
   let turn=base[(i+5)%N][3]-base[(i-5+N)%N][3]
   const bank=-.54*Math.tanh(2.2*atan2(sin(turn),cos(turn)))
   const glide=.5+.5*cos(a*(soar?6:9)+id)
   const amp=soar?max(0,1-2.4*glide):.52+.38*glide
   const flight=min(1,max(0,(z+lift[i]-.46)*1.7))
   const beat=sin(a*Math.round(hz*duration)+id)
   const wing=.105+.61*amp*beat
   return [x,y,z+lift[i]+.031*l*amp*beat*flight,yaw,bank*flight+side*(wing*flight-1.29*(1-flight))]
  }
  const body=motion.loop(0,0,duration,t=>sample(t,0))
  function part(c,x,y,z,w,d,h,track=body,k='grain'){
   emit(k,c,x,y,z,w,d,h);rows[rows.length-1]+=','+track
  }
  part(breast,0,0,0,l,l*.54,l*.51,body,'bird')
  part(back,-.05*l,0,.106*l,.93*l,l*.49,l*.36)
  const hx=l*(long?.65:.454),hz0=l*(long?.85:.213)
  if(long)for(let j=0;j<10;j++){
   let u=j/9
   part(j>6?head:breast,l*(.24+.33*u+.084*sin(tau*u)),0,l*(.12+.716*u),l*.202,l*.176,l*.225)
  }
  part(head,hx,0,hz0,l*.422,l*.398,l*.414)
  const beak=l*(name==='pelican'?.91:name==='heron'?.7:water?.353:name==='gull'?.3:.186)
  part(bill,hx+l*.143+beak*.41,0,hz0-.043*l,beak,l*(water?.145:.113),l*(name==='pelican'?.19:.098))
  if(name==='pelican')part('e49d49',hx+.52*l,0,hz0-.129*l,.727*l,.16*l,.2*l)
  if(name==='cardinal'||name==='bluejay'||name==='chicken'||name==='peacock'){
   for(let j=0;j<4;j++)part(name==='chicken'?'ee2525':head,hx-l*j*.046,0,hz0+l*(.179+.035*j),l*.135,l*.117,l*.154)
  }
  if(name==='peacock')for(let j=-6;j<=6;j++){
   const b=j/6
   part(j%2?'328e58':'107256',-.97*l,b*l*.36,.112*l,1.67*l,.118*l,.14*l)
   part('d6b845',-1.61*l,b*l*.36,.177*l,.173*l,.119*l,.049*l)
   part('13449a',-1.61*l,b*l*.36,.202*l,.103*l,.073*l,.032*l)
  }
  for(let s of [-1,1]){
   part(name==='owl'?'f2ab24':'191822',hx+l*.126,s*l*.139,hz0+.034*l,l*.074,l*.064,l*.081)
   if(name==='owl')part('201820',hx+.162*l,s*.113*l,hz0+.033*l,.052*l,.062*l,.063*l)
   part(tip,-.516*l,s*.081*l,.076*l,.534*l,.154*l,.086*l)
   if(ground||name==='heron')part('a78036',0,s*.111*l,-.31*l,.038*l,.035*l,.38*l)
   const wing=motion.loop(0,0,duration,t=>sample(t,s))
   part(back,-.045*l,s*span*.21,0,.566*l,span*.439,.115*l,wing)
   for(let j=0;j<7;j++){
    const sweep=name==='swift'?.23:.079
    part(j>3?tip:back,l*(.155-.063*j)-j*sweep*l*.24,s*span*(.397-.014*j),0,l*.114,span*(.212-.009*j),l*.049,wing)
   }
  }
  add(name,[hx,0,hz0],[hx+beak*.74,0,hz0],[0,0,0],l*.55,[-.37*l,0,.06*l],body)
 }
 // Gulls never leave sand and salt water.
 for(let j=0;j<5;j++){
  let x=(j-2)*35
  bird('gull',[[x-23,99,2],[x-7,95,2.8],[x+13,100,1],[x+24,107,4],[x+8,118,6],[x-11,112,1.5]],16+j,j*.151)
 }
 // Low passes at home, rising into connecting flights over other habitats.
 function circuit(name,x,y,width,height,z,away,duration,phase){
  const pts=[[x-width,y,z+1],[x-.35*width,y-height,z],[x+.42*width,y-height,z],[x+width,y,z+1],[x+.33*width,y+height,z+2],[x-width*.4,y+height,z+1],[x-width,y,z],[x-width*.45,y-height,z+1],...away]
  bird(name,pts,duration,phase)
 }
 for(let i=0;i<3;i++)circuit('pigeon',4,8,12,6,1.35,[[20,20,8],[17,52,12],[0,68,8],[-12,41,10],[-21,12,7]],35,.012*i)
 for(let i=0;i<2;i++)circuit('owl',-53+i*87,-13,13,11,5,[[-11,7,14],[-18,48,12],[-42,39,10]],47,.15+i*.34)
 for(let i=0;i<2;i++)circuit('hawk',-22+i*69,15,34,26,10,[[57,50,22],[38,98,14],[-16,68,18],[-49,35,26]],54,i*.33)
 for(let i=0;i<5;i++)circuit('swift',-30+14*i,52,9,2.46,.54,[[12,42,9],[3,16,8],[-19,11,6],[-35,36,14]],20+i,.06*i)
 for(let i=0;i<3;i++){
  circuit('bluejay',-17-i*17,7,8,6,2,[[12,32,10],[2,54,8],[-24,44,12]],32,.217*i)
  circuit('cardinal',18+i*11,19,8,5,2,[[40,44,8],[28,72,12],[-6,51,10]],39,.19*i)
 }
 for(let i=0;i<2;i++)circuit('vulture',-65,41,22,14,22,[[4,20,25],[42,49,22],[-2,82,24]],56,.4*i)
 const backyard=[[20,-1,.23],[22,-1,.23],[23,1,.23],[21,3,.23],[19,1,.23],[20,-2,.23],[25,-4,1.1],[31,6,6],[22,19,7],[19,9,4],[18,3,.7]]
 for(let i=0;i<3;i++)bird('chicken',backyard,48,.09*i,[i*.48,i*.25,0])
 bird('peacock',[[4,12,.34],[2,16,.34],[1,21,.34],[-2,22,.34],[-4,18,.34],[-2,14,.34],[4,23,6],[8,37,9],[-6,51,8],[-11,24,7],[-5,11,3]],64)
 const lake=[[42,84,.29],[44,88,.29],[45,92,.29],[44,96,.29],[42,93,.29],[43,87,.29],[48,78,3],[53,59,10],[26,54,12],[1,51,8],[9,64,11],[35,74,6]]
 bird('swan',lake,74,.082)
 bird('swan',lake,74,.098,[.91,-.28,0])
 bird('blackswan',[[-19,51,.29],[-16,52,.29],[-13,53,.29],[-10,52,.29],[-14,51,.29],[-24,52,1],[-37,53,6],[-53,52,12],[-68,54,16],[-70,50,16],[-53,43,12],[-34,47,6]],81,.074)
 for(let i=-2;i<=2;i++)bird('goose',lake,58,.58+abs(i)*.005,[i*1.35,-abs(i)*1.08,1.4])
 for(let i=0;i<3;i++)bird('pelican',[[31,104,2],[54,102,1.1],[66,121,2],[49,127,4],[29,114,1],[8,110,3],[-4,96,10],[8,62,13],[32,55,9],[52,76,12]],42,.082*i)
 for(let i=0;i<2;i++)bird('heron',[[36,88,1],[39,95,.36],[42,98,.36],[43,96,.36],[44,86,2],[45,63,6],[27,54,9],[-8,52,10],[-1,70,9]],55,.36*i)
 console.log(serial,'individual bird routes checked for forward motion and range')
}

