// Double-time companion to score.js, 24 kHz stereo. Eight 160 BPM bars.
const fs=require('fs'),rate=24000,beat=9000,n=beat*32,tau=Math.PI*2
const {sin,cos,tanh,exp,min,max}=Math
let seed=54321,noise=()=>((seed=seed*16807%2147483647)/1073741824-1)
const mix=new Float32Array(2*n)
function play(start,duration,pan,level,voice){
 for(let i=0;i<duration*rate;i++){
  const t=i/rate,u=t/duration,j=2*((Math.round(start*beat)+i)%n)
  let a=voice(t,u)*level*min(1,t*550,(duration-t)*100)
  mix[j]+=a*(1-pan);mix[j+1]+=a*(1+pan)
 }
}
function synth(k,note,level,pan,bass){
 let freq=440*2**((note-69)/12)
 play(k,bass?.181:.225,pan,level,(t,u)=>{
  const p=t*tau*freq,env=exp(-u*3.4),shimmer=.008*sin(k*1.3)
  return (.6*sin(p)+.4*sin(p*(1.009+shimmer))+.22*sin(p*2)+env*(.31*sin(3*p)+.16*sin(4*p)+.11*sin(5*p)))*min(1,t*190)*(bass?exp(-u*1.4):env)
 })
}
for(let b=0;b<8;b++){
 const chord=[[38,62,66,69],[35,59,62,66],[31,59,62,67],[33,57,62,69]][b>>1]
 for(let i=0;i<4;i++){
  const k=b*4+i
  play(k,.28,0,.63,t=>sin(tau*(52*t+2.85*(1-exp(-t*42))))*exp(-t*13)+noise()*.19*exp(-t*250))
  if(i%2){
   play(k,.235,0,.34,(t,u)=>(noise()*(.49+.29*sin(910*t))+.56*sin(tau*186*t)*exp(-t*25))*exp(-t*9)*min(1,(1-u)*8))
   for(let j=0;j<3;j++)play(k+.03*j,.08,.3*(j-1),.105,t=>noise()*exp(-t*26))
  }
  for(let j=0;j<2;j++){
   let prev=0
   play(k+.25+.5*j,j?.11:.061,j?.32:-.29,.062,t=>{let a=noise(),high=a-prev;prev=a;return high*exp(-t*39)})
   synth(k+j*.5,chord[0]+(j&&i%2?12:0),j?.36:.24,0,true)
  }
 }
 for(let j=0;j<16;j++){
  if((j+b)%5===0)continue
  let note=chord[[1,2,3,2,1,3,2,3][j%8]]+(j%7===6?12:0)
  synth(4*b+j*.25,note,.145,.48*sin(j*2.15),false)
 }
 for(let j=1;j<=3;j++)play(4*b,1.5,.24*(j-2),.067,(t,u)=>{
  let p=t*tau*440*2**((chord[j]-69)/12)
  return (sin(p)+sin(p*1.005)+.32*sin(2*p))*sin(Math.PI*u)**.45*(1-.42*exp(-(t%.375)*13))
 })
}
let out=Buffer.alloc(44+n*4)
out.write('RIFF');out.writeUInt32LE(out.length-8,4);out.write('WAVEfmt ',8)
;[16,131073,rate,rate*4,1048580].forEach((x,k)=>out.writeUInt32LE(x,16+k*4))
out.write('data',36);out.writeUInt32LE(out.length-44,40)
for(let i=0;i<n*2;i++)out.writeInt16LE(Math.round(24400*tanh(mix[i]+.15*mix[((i+n*2-13500)%(n*2))^1])),44+i*2)
fs.writeFileSync(__dirname+'/Surge.wav',out)
