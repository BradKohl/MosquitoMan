const fs=require('fs'),out=[]
let seed=897;const rnd=()=> (seed=seed*16807%2147483647)/2147483647
function part(kind,color,...p){out.push([kind,color,...p.map(v=>+v.toFixed(4))].join(','))}
const pools=[[-173,6],[-200,22],[-226,10],[-244,-17],[-210,-30],[-174,-32],[-241,37],[-175,39]]
for(let [x,y] of pools){
 part('water','388e88',x,y,.02,35,25,.18)
 for(let j=0;j<28;j++){
  const a=j*2.4,X=x+15*Math.cos(a),Y=y+10*Math.sin(a)
  part('leaf','74ae54',X,Y,.12,.54,.5,.034)
  if(j%4===0)part('leaf','ffb4d9',X,Y,.2,.22,.22,.15)
 }
 for(let j=0;j<21;j++){
  const a=j*2.4,X=x+18.6*Math.cos(a),Y=y+13.6*Math.sin(a)
  if(Math.abs(Y-6)<3)continue
  part('leaf','73823c',X,Y,.06,3,2.5,.47)
  for(let k=0;k<14;k++){
   let h=.55+rnd()*1.3
   part('wood',['9aac45','678944','c0b851'][k%3],X+rnd()*1.9-.96,Y+rnd()*1.6-.8,h*.5,.058,.058,h,rnd()*.4-.2,.14,1)
  }
  if(j%5===0){
   let h=4+rnd()*5
   part('wood','704b33',X,Y,h*.5,.6,.6,h,0,0,1)
   for(let k=0;k<6;k++){
    const g=k*1.047,u=Math.cos(g),v=Math.sin(g)
    part('wood','65412f',X+u*.52,Y+v*.52,.72,.21,.21,1.93,-u,-v,1.4)
    part('wood','704b33',X+u*.97,Y+v*.97,h-1,.22,.22,3,u,v,1)
    part('crown',k%2?'477447':'326357',X+u*1.85,Y+v*1.85,h+rnd(),3.6,3.4,2.2)
    part('leaf','83a480',X+u*2.67,Y+v*2.67,h-1.44,.12,.17,2.69)
   }
  }
 }
}
fs.writeFileSync(__dirname+'/glades.csv',out.join('\n'))
