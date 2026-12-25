// Original one-shots for the adaptive score. Pulse occupies the first half-second.
const fs=require("fs"), rate=24000, tau=Math.PI*2
const b=Buffer.alloc(44+36000*4)
b.write("RIFF");b.writeUInt32LE(b.length-8,4);b.write("WAVEfmt ",8)
;[16,131073,rate,rate*4,1048580].forEach((x,k)=>b.writeUInt32LE(x,16+k*4))
b.write("data",36);b.writeUInt32LE(b.length-44,40)
const {sin,exp,tanh}=Math
for(let side of [-1,1]){
 let phase=0,sub=0,mod=0,seed=39+side
 for(let i=0;i<36000;i++){
  let hit=i<12000,t=(hit?i:i-12000)/rate
  seed=(Math.imul(1664525,seed)+1013904223)>>>0
  let air=seed/2147483648-1,x
  if(hit){
   let p=t*tau*73.416
   x=sin(p+9*(1-exp(-t*62)))*exp(-t*14)+.37*sin(3*p+.11*side+2*sin(p*2))*exp(-t*20)+.31*air*exp(-t*72)
  }else{
   let bend=exp(-t*3.8),gate=.67+.33*sin(tau*(6*t+8*t*t))
   sub+=tau*(44+95*exp(-t*29))/rate
   phase+=tau*(115+side*2+520*bend+215*sin(20*t)*bend)/rate
   mod+=tau*(148+745*bend+116*sin(39*t))/rate
   let rasp=sin(phase+gate*3.7*sin(mod+.6*sin(sub*2)))
   x=(.48*tanh(2.2*rasp)*gate+.41*sin(sub)+.15*air*exp(-t*7))*Math.min(1,1.6*(1-t))
  }
  b.writeInt16LE(Math.round(23300*tanh(x)*Math.min(1,t*450,((hit?.5:1)-t)*60)),44+i*4+1+side)
 }
}
fs.writeFileSync(__dirname+"/Panic.wav",b)
