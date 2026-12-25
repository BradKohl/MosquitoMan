// 24 Hz looping rigid poses shared across both renderers. Metres and unwrapped radians.
module.exports=function(){
 const tracks=[],sin=Math.sin,cos=Math.cos,pi=Math.PI
 function loop(x,y,duration,sample){
  const values=[x,y]
  for(let i=0;i<duration*24;i++)values.push(...sample(i/24))
  tracks.push((values.length===2+duration*24*5?'R,':'')+values.map(n=>n.toFixed(5)).join(','))
  return tracks.length
 }
 function breeze(j,leaf){
  return loop(0,0,16,t=>{
   let q=t*pi/8,g=sin(3*q+j)+.39*sin(5*q+j*.4),shake=leaf?sin(29*q+j)*.016:0
   let a=leaf?.076:.027
   return [a*.43*g+shake,a*g,.25*a*sin(q*7+j)+shake,0]
  })
 }
 const wind=[0,1,2,3].map(i=>[breeze(i,false),breeze(i,true)])
 function leap(i,x,y,tail){
  return loop(x,y,12,t=>{
   let q=(t+i*1.47)%12,k=q%6,back=q>=6,u=Math.max(0,Math.min(1,(k-3.5)/.84))
   let turn=Math.min(1,Math.max(0,(k-3)/.48))
   let angle=pi*((back?1:0)+turn*turn*(3-2*turn))
   let lift=4*u*(1-u),reach=tail?.115*lift:0
   return [-reach*sin(angle),3.12*(back?1-u:u)+reach*cos(angle),1.02*lift+(tail?.021*sin(6*q)-.18*lift:0),angle]
  })
 }
 function peck(i){
  return loop(0,0,5,t=>{
   let u=(t+i*.71)%5,beat=Math.min(1,Math.max(0,(u-.45)*6))*Math.min(1,Math.max(0,(2-u)*6))
   let strike=beat*Math.pow(.5+.5*cos(u*pi*8),3)
   return [0,-.042+.051*strike+.012*sin(u*pi*2),.01-.02*strike,0]
  })
 }
 function walk(i,x,y,leg){
  const duration=48,phase=[5.58505,2.35619,3.75246,1.13446,4.01426,.61087][i]
  return loop(x,y,duration,t=>{
   let q=t*pi/24+phase,step=q*40,angle=q+.21*sin(3*q)
   let stride=leg*.158*sin(step)
   return [5*(cos(phase)-cos(q))-stride*sin(angle),5*(sin(phase)-sin(q))+stride*cos(angle),
    leg?.096*Math.max(0,leg*cos(step)):.032*sin(step*2),angle]
  })
 }
 return {loop,wind,leap,peck,walk,save:()=>require('fs').writeFileSync(__dirname+'/motion.csv',tracks.join('\n'))}
}
