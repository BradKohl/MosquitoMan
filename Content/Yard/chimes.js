// One stereo second per gate, 24 kHz PCM like the existing score mixer.
const fs=require('fs'), rate=24000, notes=[60,62,64,65,67,69,71,72,74,76,77,79,81,83,84,86,88]
const wav=Buffer.alloc(44+rate*4*notes.length)
fs.readFileSync(__dirname+'/Arrival.wav').copy(wav,0,0,44)
wav.writeUInt32LE(wav.length-8,4);wav.writeUInt32LE(wav.length-44,40)
function bell(f,t,ear,decay){
 if(t<=0)return 0
 const p=t*f*Math.PI*2
 const attack=1-Math.exp(-t*940)
 return attack*(Math.sin(p)*Math.exp(-decay*t)+
  .23*Math.sin(2.003*p+ear*t*9)*Math.exp(-12*t)+
  .13*Math.sin(3.98*p)*Math.exp(-26*t)+
  .14*Math.sin(p*1.004+ear*t*6)*Math.exp(-5*t))
}
for(let j=0;j<notes.length;j++){
 const f=440*2**((notes[j]-69)/12),last=j===16
 for(let i=0;i<rate;i++)for(let c=0;c<2;c++){
  const t=i/rate,ear=c*2-1
  let v=bell(f,t,ear,last?4.4:7.7)+.14*bell(f,t-.081-.012*ear,ear,9)
  if(last)v+=.55*bell(f*.5,t-.048,ear,4.8)+.42*bell(f*.75,t-.098,ear,5.1)
  wav.writeInt16LE(Math.round(v*(6800-132*j)*Math.min(1,(1-t)*16)),44+4*(j*rate+i)+2*c)
 }
}
fs.writeFileSync(__dirname+'/Chimes.wav',wav)
