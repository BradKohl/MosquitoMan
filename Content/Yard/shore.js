// Rendering only. Units in metres. Each row describes a tapered segment.
const fs=require('fs'),{cos,sin,PI,hypot}=Math,out=[]
let seed=82371
const rand=()=> (seed=seed*16807%2147483647)/2147483647
const vec=(p,t,d,z)=>[p[0]+d*cos(t),p[1]+d*sin(t),p[2]+z]
function line(tier,c,p,q,r,s,k=0){out.push([tier,c,k,...[...p,...q,r,s].map(x=>x.toFixed(5))].join(','))}
const greens=['648433','8da337','acc449','597c43','d4be57']
for(let i=0;i<1650;i++){
 let a=rand()*6.283,d=1+rand()**1.6*.94
 let p=[-13+2.045*d*cos(a),-1+1.55*d*sin(a),.005]
 if(p[0]>-11.37)continue
 let H=(.11+rand()*.36)*(.79+.28*sin(p[0]*4+p[1]*3))
 for(let j=0;j<6;j++){
  let t=rand()*6.283,h=H*(.44+.66*rand()),r=.005+.011*rand(),tier=j<2?0:j<4?1:2
  let q=vec(p,t,.18*h,.64*h),tip=vec(q,t,h*(.08+rand()*.5),h*.36)
  let c=greens[Math.floor(rand()*5)]
  line(tier,c,p,q,r,r*.58,1);line(tier,c,q,tip,r*.58,0,2)
 }
}
function flower(x,y,h,k,a){
 let p=[x,y,.004],top=vec(p,a,.053,h)
 line(0,'567338',p,top,.006,.003)
 for(let j=0;j<5;j++){
  let q=vec(p,a,.008*j,h*(.14+j*.126))
  line(j%2,'658f3d',q,vec(q,a+j*2.4,.083,.035),.023,.0005,2)
 }
 if(k===0){
  for(let j=0;j<6;j++){
   let t=a+j*2.4,q=vec(top,a,-.008*j,-.044*j),v=vec(q,t,.098,.032)
   line(0,'c92230',q,v,.009,.02)
   for(let n=0;n<5;n++){
    let u=n*PI*.4
    let r=vec(v,t+PI/2,.021*cos(u),.021*sin(u))
    line(n%2,'ff5134',v,vec(r,t,.018,.004),.009,.012)
   }
   line(1,'ffd458',q,vec(v,t,.028,.009),.002,.002)
  }
 }else if(k===1){
  for(let j=0;j<38;j++){
   let q=vec(top,a,-.001*j,-.006*j),t=j*2.399
   let v=vec(q,t,.017+.00062*j,.017)
   line(j%3===0?1:0,j%2?'8341bd':'ad63e6',q,v,.006,.013)
   line(2,'f4b2ff',v,vec(v,t,.008,.008),.006,.002)
  }
 }else{
  for(let j=0;j<10;j++)line(j%2,'ffda2c',top,vec(top,j*.628,.041,.018+.008*sin(j*4)),.007,.013)
  line(0,'ed8c16',top,vec(top,0,0,.019),.018,.012)
 }
}
for(let i=0;i<104;i++){
 let a=1.28+rand()*3.72,d=1.025+rand()*.53,x=-13+2*d*cos(a),y=-1+1.52*d*sin(a)
 if(Math.abs(y+1)<.65||x>-11.7)continue
 let k=i%5>1?2:i%5
 flower(x,y,(k===2?.16:.44)+rand()*.38,k,a)
}
flower(-15.32,-1.44,.56,0,1.84);flower(-15.26,-.54,.647,1,1);flower(-15.41,-.72,.36,2,1.8)
for(let i=0;i<370;i++){
 let a=rand()*6.28,r=rand()**.5*.955,x=-13+2*r*cos(a),y=-1+1.5*r*sin(a)
 let p=[x,y,.1006]
 line(i%3,Math.abs(y+1.48)<.32*rand()?'ffefbd':i%2?'81c8ca':'357d87',p,vec(p,1.26,.028+rand()*.18,.0001),.001+rand()*.004,.0002)
}
for(let i=0;i<155;i++){
 let a=6.283*rand(),d=27+rand()*23,h=5+rand()*10
 let p=[-13+d*cos(a),-1+d*sin(a),0]
 if(require('./river').clear(p[0],p[1]))continue
 if(p[0]>3&&p[0]<23&&p[1]>-9&&p[1]<14)continue
 line(0,'423d30',p,vec(p,0,0,h*.86),.23,.081,3)
 for(let j=0;j<10;j++){
  let q=vec(p,0,0,h*(.18+j*.078))
  line(0,['163c39','235344','38604b'][i%3],q,vec(q,0,0,h*.176),h*(.178-j*.015),0,3)
 }
}
fs.writeFileSync(__dirname+'/shore.csv',out.join('\n'))
console.log(out.length)
