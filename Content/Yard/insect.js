// Millimetres in the flight test, Unreal units in the scaled world.
// Each ellipsoid has a group, colour, centre, radii and longitudinal axis.
const rows=[]
function oval(group,color,p,r,axis=[1,0,0]){
 rows.push([group,color,...[...p,...r,...axis].map(x=>+x.toFixed(4))].join(','))
}
function limb(g,c,a,b,r){
 let v=b.map((x,i)=>x-a[i])
 oval(g,c,a.map((x,i)=>(x+b[i])/2),[Math.hypot(...v)*.54,r,r],v)
}
const black='252134',ivory='fff1ba'
oval(0,black,[0,0,0],[5,3.6,3.8])
oval(0,'474054',[1,0,1.4],[3.6,3.2,2.7])
oval(0,black,[5.9,0,.5],[2.8,2.7,2.6])
limb(0,black,[7,0,0],[25,0,-1],.38)
for(let i=0;i<8;i++){
 let x=-4.5-i*1.95,z=-i*.43,r=2.25-.053*i*i/2
 oval(0,black,[x,0,z],[1.85,r,r])
 oval(0,i%2?'ba6941':ivory,[x-.52,0,z],[.49,r+.1,r+.1])
}
for(let s of [-1,1]){
 oval(0,'305c68',[6.5,1.9*s,1],[1.95,1.47,1.94])
 oval(0,ivory,[6.1,2.82*s,2.2],[.48,.39,.36])
 limb(0,ivory,[3,s,3.65],[-2,s,3.64],.23)
 limb(0,black,[7,s,1.6],[12,4*s,5],.17)
 limb(0,black,[12,4*s,5],[16,6*s,5.8],.12)
 for(let i=-1;i<=1;i++){
  let a=[2.2*i,s,-1],b=[9*i-2,10*s,1],c=[15*i-4,14*s,-8],d=[19*i-6,17*s,-11]
  limb(2,black,a,b,.52);limb(2,black,b,c,.4);limb(2,black,c,d,.28)
  oval(2,ivory,b,[.64,.64,.64]);oval(2,ivory,c,[.48,.48,.48])
 }
 for(let i=0;i<6;i++)limb(s,'7aafbd',[-2-i*1.5,(4+i*2.7)*s,.21],[-1-i*2,(9+i*2.7)*s,.21],.095)
 for(let i=0;i<5;i++)limb(0,black,[9+i*.62,s*(2+i*.44),3+i*.44],[9+i*.74,s*(3.3+i*.44),4.1+i*.45],.075)
 oval(s,'b2e5ef',[-7,13*s,0],[14,3.8,.19],[-8,12*s,0])
 limb(s,'476979',[0,2*s,.18],[-14,24*s,.18],.19)
 limb(s,'6c899a',[0,2*s,.18],[-12,15*s,.18],.13)
 limb(s,'6c899a',[-6,11*s,.18],[-6,17*s,.18],.12)
}
// Four inherited cuticle patterns. Each has its own motionless body group.
// Jade chevrons, bronze scales, violet eyespots and turquoise longitudinal lines.
for(let s of [-1,1])for(let i=0;i<8;i++){
 let x=-4.5-i*1.95,z=-i*.43,r=2.25-.053*i*i/2
 let at=(angle,dx=0)=>[x+dx,s*(r+.065)*Math.sin(angle),z+(r+.065)*Math.cos(angle)]
 limb(10,'ffeeaa',at(.08,.52),at(.78,-.23),.195)
 oval(11,'ffeeaa',at(.65),[.75,.58,.32],[1,0,.21])
 if(!(i%2)){
  oval(12,'ffeeaa',at(.94),[.76,.46,.6])
  oval(12,'35263e',at(.94,.1),[.45,.5,.36])
 }
 if(i<7)limb(13,'ffeeaa',at(.46,.57),at(.46,-1.64),.18)
}
for(let s of [-1,1]){
 for(let i=0;i<3;i++){
  let x=-1+i*1.4
  let top=1.4+2.7*Math.sqrt(1-((x-1)/3.6)**2-.125)
  oval(10,'ffeeaa',[x,1.14*s,top],[.75,.26,.16],[1,-.6*s,.12])
  oval(11,'ffeeaa',[x,1.14*s,top],[.67,.66,.22])
  oval(12,'ffeeaa',[x,1.14*s,top],[.38,.38,.26])
  limb(13,'ffeeaa',[x-.72,1.14*s,top],[x+.72,1.14*s,top],.17)
 }
}
require('fs').writeFileSync(__dirname+'/insect.csv',rows.join('\n'))

