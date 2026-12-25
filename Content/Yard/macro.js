// Macro grove asset baker. node Content/Yard/macro.js (no external packages).
// Five meshes per station, metres, indexed T2F_C4UB_V3F. Each has a stable collider.
const fs=require('fs'),zlib=require('zlib'),path=require('path')
const {sin,cos,abs,sqrt,pow,PI,exp,floor,min,max,round,hypot}=Math,T=PI*2
let seed=55,rand=()=> (seed=seed*16807%2147483647)/2147483647
const clamp=(a,b=0,c=1)=>max(b,min(a,c)),mix=(a,b,f)=>a+(b-a)*f
const dot=(a,b)=>a[0]*b[0]+a[1]*b[1]+a[2]*b[2],add=(a,b,k=1)=>[a[0]+k*b[0],a[1]+k*b[1],a[2]+k*b[2]],mul=(a,k)=>a.map(x=>x*k)
const norm=a=>mul(a,1/max(1e-12,sqrt(dot(a,a)))),cross=(a,b)=>[a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0]]
const X=[1,0,0],Y=[0,1,0],Z=[0,0,1],light=norm([-.4,-.24,1])
const rgb=c=>typeof c=='number'?[c>>16,(c>>8)&255,c&255]:c,shade=(c,f)=>mul(rgb(c),f),blend=(a,b,f)=>add(mul(rgb(a),1-f),rgb(b),f)
const file=n=>path.join(__dirname,n),chunks=[],u32=n=>{let b=Buffer.alloc(4);b.writeUInt32LE(n);chunks.push(b)},floats=a=>chunks.push(Buffer.from(new Float32Array(a).buffer))
function bitmap(w,h,p){u32(w);u32(h);chunks.push(p)}
// Read the existing non-interlaced RGBA swat image losslessly.
function palmImage(){
 const data=fs.readFileSync(file('Palm.png')),idat=[]
 if(data.readUInt32BE(16)!=1024||data.readUInt32BE(20)!=1536||data[25]!=6||data[28])throw Error('Palm format')
 for(let i=8;i<data.length;){let n=data.readUInt32BE(i);if(data.toString('ascii',i+4,i+8)=='IDAT')idat.push(data.subarray(i+8,i+8+n));i+=12+n}
 let raw=zlib.inflateSync(Buffer.concat(idat)),w=4096,p=Buffer.alloc(w*2048),n=0
 for(let y=0;y<1536;y++){
  let f=raw[n++]
  for(let j=0;j<w;j++){
   let i=y*w+j,a=j<4?0:p[i-4],b=y?p[i-w]:0,c=y&&j>=4?p[i-w-4]:0
   let pa=abs(b-c),pb=abs(a-c),pc=abs(a+b-2*c)
   p[i]=raw[n++]+[0,a,b,(a+b)>>1,pa<=pb&&pa<=pc?a:pb<=pc?b:c][f]
  }
 }
 bitmap(1024,2048,p)
 const dist=new Float32Array(1024*1536)
 for(let i=0;i<dist.length;i++)if(p[i*4+3]>140)dist[i]=min(dist[i-1]||0,dist[i-1024]||0)+1
 for(let i=dist.length-1;i>=0;i--)dist[i]=min(dist[i],1+(dist[i+1]||0),1+(dist[i+1024]||0))
 return dist
}
const noiseGrid=Float32Array.from({length:512*512},rand)
function noise(x,y,n=512){
 let i=floor(x),j=floor(y),u=x-i,v=y-j
 u=u*u*(3-2*u);v=v*v*(3-2*v)
 const r=(i,j)=>noiseGrid[(i&(n-1))+512*(j&(n-1))]
 return mix(mix(r(i,j),r(i+1,j),u),mix(r(i,j+1),r(i+1,j+1),u),v)
}
u32(0x4d414331);u32(6)
bitmap(1,1,Buffer.from([255,255,255,255]))
const distance=palmImage()
for(let type=2;type<=5;type++){
 let p=Buffer.alloc(512*512*4)
 for(let j=0;j<512;j++)for(let i=0;i<512;i++){
  let x=i/512,y=j/512
  const f=(a,b)=>noise(x*a,y*b,512) // Frequencies below use periodic tile space.
  let broad=noise(x*8,y*8,8),fine=noise(x*128,y*128,128),grit=rand(),k
  if(type==2){ // jointed fissures and lichen on alder bark
   let u=x+(.028*broad+.009*noise(x*32,y*32,32)),v=y+.022*noise(x*16,y*16,16)
   let r=noise(u*32,v*8,32),furrow=noise(u*128,v*32,128),crack=exp(-abs(r-.51)*32)
   k=.65+.22*r+.22*furrow-.42*crack+.16*fine+.14*grit-.18*exp(-abs(furrow-.47)*46)
  }else if(type==3){ // longitudinal petal fibers
   k=.8+.09*grit+.09*broad+.07*noise(x*16,y*256+sin(x*T)*3,256)-.14*pow(.5+.5*cos(T*y*26+sin(x*T)),12)
  }else if(type==4){ // forest floor
   k=.52+.32*broad+.2*noise(x*48,y*48,64)+.19*fine+.14*grit
  }else{ // guard hair undercoat
   k=.64+.3*noise(x*8,y*256+4*sin(T*x),256)+.12*broad+.09*grit+.08*noise(x*32,y*512+sin(4*T*x),512)
  }
  let b=4*(i+512*j)
  for(let q=0;q<3;q++)p[b+q]=round(clamp(k*(q==2?.985:1))*255)
  p[b+3]=255
 }
 bitmap(512,512,p)
}
let tier,verts,indices,tex
function point(p,color,uv=[0,0]){
 let c=rgb(color),id=verts.length/8
 verts.push(uv[0],uv[1],...c,...p);return id
}
function grid(n,m,fn){
 let line=[]
 for(let i=0;i<=n;i++){
  let prev=line;line=[]
  for(let j=0;j<=m;j++){
   let a=fn(i/n,j/m,i,j)
   line.push(a)
   if(!i||!j)continue
   let b=line[j-1],c=prev[j-1],d=prev[j]
   if(min(a,b,c)>=0)indices.push(c,b,a)
   if(min(a,c,d)>=0)indices.push(c,a,d)
  }
 }
}
function orb(p,r,c,n=8,paint=null){
 grid(n,max(3,floor(n/2)),(u,v)=>{
  let a=u*T,b=(v-.5)*PI,s=[cos(b)*cos(a),cos(b)*sin(a),sin(b)]
  let q=add(p,r.map((x,j)=>x*s[j]))
  let col=paint?paint(s,u,v):shade(c,.76+.29*dot(s,light)+.06*s[2])
  return point(q,col,[u*3,v*3])
 })
}
function line(a,b,r,c,n=5,end=r){
 let axis=norm(add(b,a,-1)),u=norm(cross(axis,abs(axis[2])>.92?Y:Z)),v=cross(axis,u)
 grid(n,1,(t,h)=>{
  let d=add(mul(u,cos(t*T)),v,sin(t*T))
  return point(add(h?b:a,d,h?end:r),shade(c,.8+.24*dot(d,light)),[t,h])
 })
}
function bead(p,r){
 orb(p,[r,r,.94*r],0,[4,5,6,10,16][tier],s=>{
  let spec=pow(max(0,dot(s,norm([-.74,-.25,.62]))),48)
  let c=blend(0x244344,0xc2e6ed,clamp(.53+s[2]*2.4))
  return blend(c,0xffffff,clamp(spec*2+.83*exp(-((s[2]+.64)**2)*23)))
 })
}
const proxy=[],stops=[]
function body(k,p,r,extra=[]){proxy.push([k,'805634',p[0]-45,p[1],p[2],...r,...extra].join(','))}
function station(name,center,bounds,texture,build){stops.push({name,center,bounds,texture,build})}
function save(){
 u32(stops.length)
 for(let {name,center,bounds,texture,build} of stops){
  floats([...center,...bounds]);u32(texture)
  let counts=[]
  for(tier=0;tier<5;tier++){
   verts=[];indices=[];seed=951;build()
   let n=verts.length/8,b=Buffer.alloc(n*24)
   for(let i=0;i<n;i++){
    let j=i*8,o=i*24
    for(let k=0;k<8;k++)if(!Number.isFinite(verts[j+k]))throw Error(name+' NaN')
    b.writeFloatLE(verts[j],o);b.writeFloatLE(verts[j+1],o+4)
    for(let k=0;k<3;k++){b[o+8+k]=round(clamp(verts[j+2+k],0,255));b.writeFloatLE(verts[j+5+k],o+12+k*4)}
    b[o+11]=255
   }
   u32(n);u32(indices.length);chunks.push(b,Buffer.from(new Uint32Array(indices).buffer));counts.push(indices.length/3)
  }
  console.log(name,counts.join(' / '))
 }
 fs.writeFileSync(file('macro.bin'),Buffer.concat(chunks))
 fs.writeFileSync(file('macro.csv'),proxy.join('\n'))
}

// A purple coneflower. Each ray has a fold, striations, a notched tip and a distinct droop.
const bloom=[-2,-.74,.73],N=norm([-.78,.16,.6]),U=norm(cross(Z,N)),V=cross(N,U)
body('stem',[-2,-.74,.37],[.012,.012,.73])
body('leaf',bloom,[.079,.079,.071])
station('Coneflower',bloom,[.15,.15,.15],3,()=>{
 let n=[2,4,7,12,23][tier],m=[2,3,6,10,18][tier]
 for(let j=0;j<25;j++){
  let a=j*2.399,d=add(mul(U,cos(a)),V,sin(a)),t=cross(N,d),len=.082+rand()*.045,drop=.03+rand()*.044
  let c=blend(0xcc2877,0x9942c3,rand())
  grid(n,m,(u,w)=>{
   let v=w*2-1,shape=pow(sin(PI*u),.48),r=.022+len*u-.004*exp(-v*v*23)*u**5
   let height=.017*sin(PI*u)-drop*u*u+.005*v*v*shape+.0017*sin(11*u+j+v*4)*shape+.004*cos(j*3.3)
   let q=add(add(add(bloom,d,r),N,height),t,v*.016*shape)
   let col=blend(0x56123e,c,min(1,4*u))
   col=blend(col,0xffb3d9,.56*u+.14*abs(v))
   return point(q,shade(col,.93+.12*v+.09*sin(a)+.056*cos(v*38+u*2)+.07*sin(u*8+j)),[u,w])
  })
 }
 orb(bloom,[.038,.038,.036],0xad4111,10+n)
 for(let i=0;i<[18,58,135,265,428][tier];i++){
  let phi=i*2.39996,h=i/[18,58,135,265,428][tier],s=sqrt(1-h*h),axis=add(mul(N,h),add(mul(U,cos(phi)),V,sin(phi)),s)
  let r=[.005,.0036,.0027,.002,.00154][tier],p=add(bloom,axis,.035),q=add(p,axis,.006+.003*rand())
  line(p,q,r,blend(0xcd4311,0x731934,h),4,r*.52)
  orb(q,[r,r,r*1.3],blend(0xffbe1b,0xffef82,rand()),tier==4?7:4)
  if(tier==4&&i%3==0)bead(add(q,N,.00172),.00068)
 }
})
station('Leaves',[-2,-.74,.35],[.22,.24,.37],3,()=>{
 line([-2,-.74,0],bloom,.008,0x668232,10,.005)
 for(let i=0;i<7;i++){
  let a=2.4*i,d=[cos(a),sin(a),0],t=cross(Z,d),o=[-2,-.74,.12+.076*i]
  const leaf=(u,v)=>add(add(add(o,d,u*.242),t,.044*sin(PI*u)*v),Z,.095*sin(u*2.5)+.013*v*v*sin(PI*u))
  grid(5+5*tier,3+tier*3,(u,v)=>point(leaf(u,v*2-1),blend(0x284926,0xbddb42,.12+.58*u+.15*cos((v-.5)*PI*2)),[u,v]))
  for(let k=0;k<4+tier*3;k++){
   let x=k/(4+tier*3)
   line(leaf(x,0),leaf(x+1/(4+tier*3),0),.0011,0xcad96b,4)
   if(tier>=2&&x<.81)for(let s of [-1,1])line(leaf(x,0),leaf(x+.18,s*.87),.00044,0x99b835,3,.0001)
  }
  if(tier>=2)for(let j=0;j<12;j++)bead(add(leaf(.13+.72*rand(),rand()-.5),Z,.002),.001+.0035*rand())
 }
})
// Bark relief, moss and branching crown.
body('wood',[0,-1.6,2.42],[.76,.76,4.84],[0,0,1])
station('Bole',[0,-1.6,1.4],[.44,.44,1.4],2,()=>{
 let n=[14,26,60,126,252][tier]
 function surface(t,z){
  let a=t*T+.024*sin(2*z),s=.38+.021*cos(a*9+sin(z*4))+.011*sin(22*a+z)+.058*exp(-z*3)
  let r=s+.008*sin(a*44+2*sin(5*z))+.004*sin(a*117+4*z)
  let g=.68+.19*cos(a*9+sin(z*4))+.18*sin(a*44+2*sin(5*z))+.08*cos(a*117+4*z)
  return [[r*cos(t*T),-1.6+r*sin(t*T),z],g]
 }
 grid(n,floor(n*.87),(t,h)=>{
  let z=h*4.84,[p,l]=surface(t,z)
  return point(p,shade(blend(0x9d7660,0x7d8e41,exp(-z*2)),l*(.94-.26*cos(t*T))),[t*3,h*5])
 })
 for(let j=0;j<[0,15,72,335,900][tier];j++){
  let a=rand(),z=rand()**2*1.86+.025,[p]=surface(a,z),s=.003+rand()**3*.021
  let c=blend(0x526133,0xb8c754,rand())
  let angle=j*2.4
  for(let k=0;k<4;k++){
   let tip=add(p,[cos(a*T)*s*1.45,sin(a*T)*s*1.45,(.66+.94*sin(angle+k))*s])
   line(add(p,[0,0,.37*s*cos(k)]),tip,s*.23,c,3,.00014)
  }
 }
})
station('Canopy',[0,-1.6,4.1],[2.2,2.2,1.66],0,()=>{
 for(let i=0;i<15;i++){
  let a=2.4*i,p=[0,-1.6,2.1+i*.15],q=add(p,[1.7*cos(a),1.7*sin(a),1.24])
  line(p,q,.11,0x694337,9,.023)
  orb(q,[1.1,1.08,.79],blend(0x304b37,0x9eaf42,rand()),8+tier*2)
 }
})
// Close the photo-derived palm around its silhouette. Thickness follows distance to the outline.
const palm=[-1.81,1.1,.336],at=(x,y)=>[-1.81+(.5-y)*.284,1.1+(x-.5)*.19]
station('Palm',palm,[.146,.1,.03],1,()=>{
 let w=[26,46,82,136,218][tier],h=round(w*1.5)
 for(let sign of [-1,1])grid(w,h,(u,v)=>{
  let i=min(1023,floor(u*1024)),j=min(1535,floor(v*1536)),d=distance[i+j*1024]
  if(!d)return -1
  let r=.010+.011*clamp((v-.29)*5),s=sqrt(1-exp(-d/(r*1250)))
  let z=palm[2]+sign*(r*s+.0014*cos(v*23+u*5)*s)
  return point([...at(u,v),z],shade(0xffffff,(sign==1?1:.71)*(.72+.28*s)),[u,v*.75])
 })
 for(let j=1;j<h;j++){
  let left=-1
  for(let i=0;i<=w;i++){
   let y=j/h,x=i/w,idx=min(1535,floor(y*1536))*1024+min(1023,floor(x*1024))
   if(distance[idx]&&i<w){if(left<0)left=i;continue}
   if(left>=0){
    if(tier===4&&j%10===4&&i-left>=4)body('host',[...at((left+i-1)/(2*w),y),.336],[(2.84/h)*1.42,(i-left)*.19/w,y<.32?.019:.041])
    left=-1
   }
  }
 }
})
body('box',[-1.98,1.16,.157],[.75,.56,.314])
station('Picnic',[-1.98,1.16,.16],[.38,.28,.16],0,()=>{
 for(let j=0;j<8;j++){
  let y=.915+.07*j
  for(let s of [0,1])grid(1,1,(u,v)=>point([-2.355+.75*u,y+(v-.5)*.0695,.314*s],0x9d6541))
  for(let x of [-2.355,-1.605])grid(1,1,(u,v)=>point([x,y+(v-.5)*.0695,.314*u],0x704732))
 }
 for(let y of [.88,1.44])grid(1,1,(u,v)=>point([-2.355+.75*u,y,.314*v],0x815436))
 // Rolled cardigan cuff and sleeve.
 grid(8+tier*4,18+tier*9,(u,v)=>{
  let r=.06-.014*u+.004*sin(20*u)+.0013*cos(v*T*21)
  return point([-2.36+.439*u,1.1+r*cos(v*T),.345+.84*r*sin(v*T)],shade(0x386370,.77+.26*sin(v*T)+.09*sin(50*u)),[u,v])
 })
 for(let j=0;j<6;j++)grid(3,32,(u,v)=>point([-1.941+j*.005+u*.005,1.1+.05*cos(v*T),.345+.042*sin(v*T)],shade(0xddac61,.75+.22*sin(v*T)+.16*cos(u*T)),[u,v]))
})

// A curled red fox, asleep under the tree. Hair direction follows the local surface.
body('pet',[1.69,-1.2,.199],[.86,.58,.378])
body('pet',[1.44,-.971,.223],[.296,.29,.288])
station('Fox',[1.7,-1.09,.246],[.51,.44,.27],5,()=>{
 const face=[1.44,-.971,.223],nose=[1.302,-.93,.163]
 function fur(p,r,c,num){
  let n=[8,12,20,32,48][tier]
  orb(p,r,c,n,(s,u,v)=>shade(c,.81+.33*s[2]-.18*s[0]+.06*sin(34*u+13*v)))
  for(let i=0;i<floor(num*[0,0,.04,.29,1][tier]);i++){
   let z=rand()*1.55-.55,a=T*rand(),h=sqrt(1-z*z),s=[h*cos(a),h*sin(a),z]
   let base=add(p,s.map((v,k)=>v*r[k]*.988)),dir=norm(add(s,[.6,.06,-.66]))
   let end=add(base,dir,.009+.009*rand()),left=add(base,[-sin(a),cos(a),0],.0012+rand()*.0018)
   let color=shade(c,(.78+z*.34-.18*s[0])*(.83+rand()*.56))
   indices.push(point(base,shade(color,.65)),point(left,color),point(end,blend(color,0xffdaaf,rand()*.31)))
  }
 }
 fur([1.69,-1.2,.199],[.43,.29,.189],0xc95a22,11200)
 for(let j=0;j<15;j++){
  let a=-.26+j*.146
  fur([1.7+.36*cos(a),-1.17+.324*sin(a),.12+.012*cos(2*a)],[.095,.094,.082],j>10?0xffeace:0xb74a1a,520)
 }
 fur(face,[.152,.147,.142],0xe5782e,5000)
 for(let s of [-1,1]){
  let p=add(face,[.017,s*.091,.081])
  grid(8+tier*2,12+tier*3,(u,v)=>{
   let r=.064*(1-u)**.76
   return point(add(p,[r*.58*cos(T*v)+.018*u,s*.055*u+r*sin(T*v),.138*u]),shade(u>.79?0x382327:cos(T*v)<-.5?0x693633:0xb14418,.9-.23*cos(T*v)))
  })
  fur(add(face,[-.08,s*.078,-.035]),[.078,.069,.06],0xffebcb,600)
  for(let k=0;k<9;k++){
   let eye=t=>{
    let y=.038+.064*t,z=.042-.018*sin(t*PI)
    return add(face,[-.153*sqrt(1-(y/.147)**2-(z/.142)**2)-.008,s*y,z])
   }
   line(eye(k/9),eye((k+1)/9),.0044,0x201419,7)
  }
  for(let j=0;j<28;j++){
   let t=j/27,y=.042+.055*t,z=.066+.007*sin(t*PI);
   let b=add(face,[-.153*sqrt(1-(y/.147)**2-(z/.142)**2)-.004,s*y,z])
   line(b,add(b,[-.008,s*.008,.006]),.003,0xffdda2,4,.0001)
  }
  if(tier>1)for(let k=0;k<10;k++)line(add(nose,[.016,s*.034,.006]),add(nose,[-.075+rand()*.07,s*(.116+rand()*.045),-.048+rand()*.067]),.00048,0xffedd8,3,.0001)
 }
 fur(nose,[.074,.056,.048],0xffe1bb,860)
 orb([1.237,-.925,.182],[.023,.032,.021],0x24191c,10+tier*4)
 for(let s of [-1,1])orb([1.217,-.925+s*.011,.184],[.004,.007,.004],0x0f0b13,10)
})
// A silk orb web with sagging spirals, fine anchoring spokes and bead chains.
const hub=[-.19,1.18,.88]
body('spider',hub,[.029,.029,.035])
for(let s of [-1,1])body('wood',[-.19,1.18+.58*s,.79],[.063,.063,1.58],[0,0,1])
station('Orb web',hub,[.03,.61,.64],0,()=>{
 for(let s of [-1,1])line([-.19,1.18+.58*s,0],[-.19,1.18+.58*s,1.58],.032,0x6c532e,9,.024)
 let n=20,m=[5,9,15,25,31][tier]
 let radial=(j,r)=>add(hub,[0,cos(j*T/n)*r,sin(j*T/n)*r])
 for(let j=0;j<n;j++){
  line(hub,radial(j,.548),.00066,0xbfd4dc,3)
  for(let k=1;k<=m;k++){
   let r=.52*(k+j/n)/m,p=radial(j,r),q=radial(j+1,r+.52/(m*n))
   let mid=add(mul(add(p,q),.5),Z,-.012*r)
   for(let end of [p,q])line(mid,end,.00037,0xc4d5d1,3)
   if(tier>1&&rand()<.49)bead(mid,.0018+.0048*rand()**3)
  }
 }
 for(let s of [-1,1])line(radial(s<0?10:0,.54),add(hub,[0,.58*s,.031]),.001,0xe6eff0)
 orb(hub,[.014,.017,.021],0x311e1b,12)
 for(let s of [-1,1])for(let k=0;k<4;k++){
  let q=add(hub,[-.013,.032*s,(k-1.5)*.018])
  line(hub,q,.0017,0x2c1e15);line(q,add(hub,[0,.05*s,(k-1.5)*.027]),.0013,0x926536)
 }
})
const pond=[1.76,1.51,.094]
body('water',[1.76,1.51,.047],[2.46,1.76,.094])
station('Water lilies',pond,[1.27,.94,.23],0,()=>{
 let n=[26,44,70,116,168][tier]
 grid(n,n>>1,(u,v)=>{
  let x=1.23*v*cos(T*u),y=.88*v*sin(T*u),d=hypot(x+.41,y+.35)
  let ripple=sin(d*135)*exp(-3*d)+.28*sin(x*62+5*sin(y*7))+sin(42*y+x*23)*.16
  let c=blend(0x103d41,0x419897,.51+.18*sin(x*7+y*2)+.27*cos(y*13)+.12*ripple)
  return point(add(pond,[x,y,ripple*.00078]),blend(c,0xadeaff,clamp(.12*ripple+.17*sin(y*11+x*4))))
 })
 for(let j=0;j<56;j++){
  let a=T*j/56,p=add(pond,[1.222*cos(a),.869*sin(a),-.038])
  orb(p,[.121,.113,.078+rand()*.058],blend(0x4e6063,0xb8b090,rand()),7+tier*2)
 }
 for(let j=0;j<13;j++){
  let p=add(pond,[.82*cos(2.4*j),.56*sin(2.4*j),.004+j*.00032]),r=.085+.078*rand()
  grid(n>>1,7,(u,v)=>{
   let a=j+.32+u*5.91
   return point(add(p,[r*cos(a)*v,r*sin(a)*v,.006*v**4+.0017*cos(a*11)*v]),shade(0x63932c,.88+.15*cos(11*a)+.16*v))
  })
  if(tier>1)for(let i=0;i<6;i++)bead(add(p,[r*(rand()-.5),r*(rand()-.5),.0035]),.002+.006*rand())
 }
 for(let j=0;j<49;j++){
  let a=j*2.399,r=.023*sqrt(j/49)
  let p=add(pond,[-.41+r*cos(a),-.35+r*sin(a),.047+.012*rand()])
  line(add(p,[0,0,-.042]),p,.0016,0xe9ab3f,4)
  orb(p,[.002,.002,.0035],0xffca44,6)
 }
 for(let j=0;j<19;j++){
  let a=j*2.399,p=add(pond,[-.41,-.35,.009])
  grid(4+tier*3,4+tier*2,(u,v)=>{
   let r=.101*u*(1-.024*j),w=.021*(2*v-1)*sin(PI*u)
   return point(add(p,[cos(a)*r-sin(a)*w,sin(a)*r+cos(a)*w,u*u*(.019+.0022*j)+.008*(2*v-1)**2]),blend(0xf6b242,0xfff5ef,sqrt(u)))
  })
 }
})
station('Meadow', [0,0,.18],[3.65,2.95,.2],4,()=>{
 grid(96,68,(u,v)=>{
  let x=(u-.5)*7.4,y=(v-.5)*6,z=.018+.004*sin(7*x+4*y)*cos(17*y)
  let ao=1-.58*exp(-((x-1.65)**2+(y+1.09)**2)*4)-.44*exp(-((x+1.95)**2+(y-1.1)**2)*4)
  return point([x,y,z],shade(0x828938,ao*(.83+.16*sin(x*3+y*5)+.21*noise(x*6,y*6))),[u*12,v*10])
 })
 for(let i=0;i<[750,2100,4700,8400,13500][tier];i++){
  let x=rand()*7.4-3.7,y=rand()*6-3
  if(abs(y)<.25||hypot((x-1.76)/1.3,(y-1.51)/.95)<1||hypot((x-1.65)/.54,(y+1.1)/.46)<1)continue
  let p=[x,y,.016],h=.04+rand()**2*.24,w=.004+.012*rand(),c=blend(0x739e2a,0xdacc57,rand()),a=rand()*T
  let len=tier>1?3:1
  grid(len,1,(t,v)=>point(add(p,[h*.5*t*t+cos(a)*w*(v-.5)*(1-t),h*.18*t+sin(a)*w*(v-.5)*(1-t),h*t]),blend(0x243b1d,c,sqrt(t))))
 }
})
save()

