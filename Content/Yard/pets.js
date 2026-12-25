// Bake obstacle-aware trips into the existing 24 Hz forest tracks.
module.exports=function(rows,life,motion){
 const {PI,sin,cos,atan2,min,max,hypot,round}=Math
 const camps=[[-11,-4],[21,22],[-36,25],[31,-26]]
 const blocked=new Set(),key=(x,y)=>x*1000+y
 function avoid(x,y,w,h){
  for(let i=Math.ceil(2*(x-w));i<=2*(x+w);i++)for(let j=Math.ceil(2*(y-h));j<=2*(y+h);j++)blocked.add(key(i,j))
 }
 for(let r of rows){
  let [k,c,...n]=r.split(','),[x,y,z,w,h,l]=n.map(Number)
  if(k==='wood'&&z-l*.5<.45&&w>.3)avoid(x,y,w*.5+.53,w*.5+.53)
 }
 avoid(13,0,5.8,4.65);avoid(11.5,6.5,4.1,3.21)
 for(let [x,y] of camps){
  avoid(x+6,y-1,2.05,2.1);avoid(x-2,y+3,2.47,2.07);avoid(x+2,y,1.85,1.4)
 }
 function route(a,b){
  let [X,Y]=b.map(x=>x*2),q=[[a[0]*2,a[1]*2,null]],seen=new Set()
  for(let j=0;j<q.length;j++){
   let [x,y]=q[j]
   if(x===X&&y===Y){
    const path=[]
    for(let p=q[j];p;p=p[2])path.unshift([p[0]/2,p[1]/2])
    return path
   }
   for(let [u,v] of [[1,0],[-1,0],[0,1],[0,-1],[1,1],[1,-1],[-1,1],[-1,-1]].sort((a,b)=>hypot(x+a[0]-X,y+a[1]-Y)-hypot(x+b[0]-X,y+b[1]-Y))){
    let id=key(x+u,y+v)
    if(seen.has(id)||blocked.has(id)||Math.abs(x+u)>100||Math.abs(y+v)>86)continue
    seen.add(id);q.push([x+u,y+v,q[j]])
   }
  }
  throw Error('unreachable camp')
 }
 const ease=x=>(x=max(0,min(1,x)),x*x*(3-2*x))
 for(let [i,[x,y0]] of camps.entries())for(let cat of [false,true]){
  const y=y0-(cat?1:0),who=life.findIndex(s=>s.startsWith(cat?'cat,':'dog,')&&Math.abs(+s.split(',')[1]-x)<.5)
  let other=camps[[2,3,0,1][i]],path=route([x,y],[other[0]-1,other[1]])
  function point(f){
   let a=max(0,min(path.length-1.001,f*(path.length-1))),j=Math.floor(a)
   return path[j].map((v,n)=>v+(path[j+1][n]-v)*(a-j))
  }
  function dog(t){
   let u=(t+i*13)%60
   if(u<6||u>=54)return [0,0,0,0,0,0]
   if(u<18||u>=42){
    let a=(u<18?u-6:u-42)/12,b=2*PI*a
    return [-1.54*(1-cos(b)),.93*sin(b),0,atan2(-.93*cos(b),1.54*sin(b))*min(1,a*9,(1-a)*9),0,.7]
   }
   let k=(u-18)/24,f=min(1,2.32*min(k,1-k)),dir=k>.5?-1:1,[p,q]=point(f)
   let a=point(f-.021),b=point(f+.021),angle=atan2(dir*(a[1]-b[1]),dir*(a[0]-b[0]))
   return [p-x,q-y,0,angle*min(1,f*15,max(0,(.5-Math.min(k,1-k))*18)),0,f<1?1:0]
  }
  function kitten(t){
   let u=(t+i*8)%36
   if(u<7)return [0,0,-.092*ease(7-u)+.004*sin(4*u),0,0,0]
   if(u<14){
    let k=ease((u-7)/7)
    return [4.07*k,-.61*sin(PI*k),-.025*sin(PI*k),PI*ease((u-7)/.75),0,sin(PI*k)]
   }
   if(u<16){let k=(u-14)/2;return [4.07+1.93*k,0,1.755*k+3.4*k*(1-k),PI,0,.14]}
   if(u<23)return [6,0,1.755+.009*sin(3*u),PI+PI*ease((u-20)/1.6),0,0]
   if(u<24.4){let k=(u-23)/1.4;return [6-2.32*k,0,1.755*(1-k)+2.45*k*(1-k),0,0,.17]}
   if(u<29){let k=ease((u-24.4)/4.6);return [3.68*(1-k),-.65*sin(PI*k),0,0,0,sin(PI*k)]}
   let k=ease(u-29)*ease(35-u)
   return [0,0,-.092*ease(u-35)+.015*k,0,k*(PI+.24*sin(7*u)),k]
  }
  const tracks=[]
  for(let joint=0;joint<4;joint++){
   tracks.push(motion.loop(x,y,cat?36:60,t=>{
    let [dx,dy,dz,yaw,roll,speed]=(cat?kitten:dog)(t)
    let step=t*(cat?8:14),leg=joint===1?1:joint===2?-1:0
    let stride=speed*leg*(cat?.062:.104)*sin(step),tail=joint===3?.1*sin(t*(cat?4:10)):0
    let lift=speed*(leg?.085*max(0,leg*cos(step)):.039*sin(step)**2)
    let h=.24
    return [dx+stride*cos(yaw)-(tail+h*sin(roll))*sin(yaw),dy+stride*sin(yaw)+(tail+h*sin(roll))*cos(yaw),dz+lift+h*(1-cos(roll)),yaw,...(cat?[roll]:[])]
   }))
  }
  for(let n=0;n<rows.length;n++){
   let v=rows[n].split(','),[a,b,z]=v.slice(2,5).map(Number)
   if(v.length!==8||Math.abs(a-x)>.59||Math.abs(b-y)>.26||z>.82||!['pet','leaf','detail'].includes(v[0]))continue
   if(v[0]!=='pet'&&!['f7dec1','3a2725','df8942','855436','2c1f31','fcda9e','f0c891','fff1d8','335572','c34632'].includes(v[1]))continue
   let joint=a>x+.29?3:z<.22&&Math.abs(a-x)<.24?((a-x)*(b-y)>0?1:2):0
   rows[n]+=','+tracks[joint]
  }
  let c=life[who].split(',');c[14]=tracks[0];life[who]=c.join(',')
 }
}
