// Tracks share the same sampling clock as the wind and forest animals.
module.exports=function(rows,emit,add,motion){
 const {PI,sin,cos,min,max,hypot}=Math
 let id
 function part(c,x,y,z,w,d,h,k='detail'){
  emit(k,c,x,y,z,w,d,h);rows[rows.length-1]+=','+id
 }
 const trees=rows.filter(s=>s.startsWith('wood,')).map(s=>s.split(',').slice(2,8).map(Number)).filter(a=>a[3]>.4&&a[5]>a[2]*2)
 function near(x,y){return trees.slice().sort((a,b)=>hypot(a[0]-x,a[1]-y)-hypot(b[0]-x,b[1]-y))[0]}
 for(let [a,b] of [[-16,-8],[-7,-7],[24,15],[-33,35],[37,-31]]){
  let [x,y,z,w]=near(a,b);y+=w/2+.026
  id=motion.loop(x,y,4,t=>[.017*sin(26*t),0, min(1,t*4)*min(1,4-t)*.95,0])
  part('69a757',x,y,1.08,.082,.06,.193,'skink')
  part('a6ba46',x,y,1.193,.077,.059,.075)
  for(let i=0;i<10;i++)part('486838',x+.035*sin(i*.32),y,1-i*.018,.046-i*.004,.035-i*.003,.043)
  for(let s of [-1,1]){
   part('182820',x+s*.029,y+.017,1.204,.015,.014,.016)
   for(let j of [-1,1])part('88ab3d',x+s*.052,y-.01,1.08+j*.054,.083,.026,.029)
  }
  add('skink',[x,y,1.2],[x,y,1.21],[x,y,1.09],.068,[x,y,.96],id)
 }
 for(let [i,[a,b]] of [[-14,-8],[24,16],[-34,31],[30,-31]].entries()){
  const [x,y,z,w]=near(a,b)
  const other=trees.filter(v=>v[0]>x+3&&v[0]<x+7).sort((l,r)=>Math.abs(l[1]-y)-Math.abs(r[1]-y))[0]
  if(!other)continue
  const dx=other[0]-x-w*.5-other[3]*.5-.39,dy=other[1]-y,angle=Math.atan2(dy,dx)
  const X=x+w*.5+.195,Y=y,Z=1.95
  function track(side){return motion.loop(X,Y,14,t=>{
   let p=(t+i*2.45)%14,q=p%7,back=p>=7,k=max(0,min(1,(q-2)/1.65)),u=back?1-k:k
   let yaw=angle+(back?PI:0)+PI*max(0,min(1,(q-5.6)/1.4))
   let wing=side*.102*min(1,k*8,(1-k)*8)
   return [dx*u-wing*sin(yaw),dy*u+wing*cos(yaw),.68*sin(PI*k)-.78*k+.78*max(0,min(1,(q-4)/1.45))-.082*max(0,1-Math.abs(q-1.96)*5),yaw]
  })}
  id=track(0)
  part('577537',X,Y,Z,.256,.095,.075)
  part('84aa3a',X+.129,Y,Z,.111,.102,.091,'glider')
  for(let j=0;j<13;j++)part('6e8b37',X-.1-j*.021,Y+.022*sin(j*.38),Z,.062,.056-j*.004,.05-j*.003)
  for(let s of [-1,1]){
   part('151c20',X+.154,Y+.042*s,Z+.02,.028,.023,.027)
   for(let j of [-1,1])part('89a743',X+j*.082,Y+.059*s,Z-.023,.039,.095,.027)
  }
  add('glider',[X+.154,Y,Z+.02],[X+.173,Y,Z],[X,Y,Z],.088,[X-.18,Y,Z],id)
  for(let s of [-1,1]){
   id=track(s);part('e38b30',X,Y+s*.029,Z-.003,.191,.16,.018)
   for(let j=-1;j<=1;j++)part('753d28',X+j*.047,Y+s*.028,Z+.003,.009,.142,.009)
  }
 }
 // A solitary pollinator circling the red flower at the western lip.
 for(let s of [0,-1,1]){
  id=motion.loop(-15.36,-1.23,6,t=>{
   let a=t*PI/3
   return [.082*sin(a),.073*cos(a),.03*sin(3*a)+s*s*.011*sin(14*a),1.18+.44*sin(a)]
  })
  if(s)part('cee8dd',-15.352,-1.23+s*.029,.593,.037,.057,.004)
  else{
   part('302528',-15.36,-1.23,.58,.082,.044,.046)
   for(let j of [-1,0,1])part('f6a522',-15.357+j*.019,-1.23,.58,.012,.05-j*j*.004,.052-j*j*.005)
   part('201821',-15.403,-1.23,.582,.027,.032,.031)
   for(let j of [-1,1])for(let n of [-1,0,1])part('302528',-15.36+n*.017,-1.23+j*.016,.563,.005,.021,.022)
  }
 }
}
