// Complementary loops, stereo PCM16. Wrap tails and echoes across the seam.
const fs=require('fs'),path=require('path'), rate=24000, tau=2*Math.PI
const names=['Glide','Dew','Watch','Dilate','Stars','Timber','Tide','Cascade','Summit','Mirage','Porch','Fen','Arrival']
for(let k=process.argv.includes('--discovery')?11:process.argv.includes('--regions')?5:0;k<names.length;k++){
 const bars=[20,13,7,4,17,12,12,12,12,12,12,12,2][k], n=rate*bars*3, mix=new Float32Array(n*2)
 function voice(beat,midi,duration,level,pan,type){
  const f=440*2**((midi-69)/12), start=Math.round(beat*.75*rate)
  const attack=[.012,1.4,.018,.32][type]
  for(let i=0;i<duration*rate;i++){
   const t=i/rate,p=t*tau*f,u=t/duration
   const env=Math.min(1,t/attack)**2*Math.cos(u*Math.PI/2)**2
   const y=level*env*(type===0?Math.exp(-3*u)*(Math.sin(p)+.31*Math.sin(2.002*p)*Math.exp(-3*t)+.16*Math.sin(3.01*p)*Math.exp(-6*t)):
    type===1?.44*(Math.sin(p)+Math.sin(p*1.003)+.4*Math.sin(p*.499)):
    type===2?Math.sin(p+.55*Math.sin(p*2))*Math.exp(-6*u):
    Math.tanh(1.6*Math.sin(p+Math.sin(t*3)*2)+.25*Math.sin(p*3))*(.67+.33*Math.cos(t*4)))
   const j=(start+i)%n*2
   mix[j]+=y*(1-pan);mix[j+1]+=y*(1+pan)
  }
 }
 for(let b=0;b<bars;b++){
  const a=b*4, root=[50,47,43,45,50,54,47,43][b%8]
  const notes=[62,66,69,71,76,78,81,83]
  if(k===5){ // Wooden mallets trading phrases across the trees
   for(let j=0;j<5;j++)voice(a+[0,.75,1.5,2.25,3.5][j],notes[(b+j*2)%5]-12,.96,j===0?.24:.14,.45*Math.cos(j+b),2)
   if(b%2===0)voice(a,59,5,.13,-.2,3)
  }else if(k===6){ // Rolling, syncopated chords
   voice(a,57,6,.17,.25,1)
   for(let j=0;j<3;j++)for(let i=0;i<2;i++)voice(a+[.5,1.75,3][j]+i*.045,notes[(b+j)%3+i*2],2.2,.105,i?.35:-.35,0)
  }else if(k===7){ // Descending cascades
   for(let j=0;j<10;j++)voice(a+j/3,notes[(17-j+b%3)%8],1.28,.115-.005*j,.6*Math.sin(.76*j),0)
  }else if(k===8){ // High glass and broad suspended fifths
   voice(a,[50,57,62,69][b%4],8,.19,.32*Math.sin(b),1)
   voice(a+1.5,notes[4+b%4]+12,5,.095,-.42,0)
  }else if(k===9){ // Low reed and uneven drum accents
   voice(a,[57,59,54,52,50,54][b%6],3.6,.16,.26,3)
   for(let j=0;j<4;j++)voice(a+[0,1.5,2,3.25][j],[38,50,45,57][j],.75,.24-j*.032,-.23,2)
  }else if(k===10){ // Light swinging keys
   voice(a,root,1.9,.2,0,0)
   for(let j=0;j<4;j++)for(let i=0;i<2;i++)voice(a+[.66,1,2.66,3.66][j]+i*.022,notes[(b+j)%3+2*i],1.25,.11,i?.28:-.28,2)
  }else if(k===11){
   voice(a,[38,45,47,42][b%4],4.3,.21,-.14,3)
   for(let j=0;j<4;j++)voice(a+[0,.75,2.25,3.5][j],notes[(b+2*j)%6]-12,1.65,.15,.52*Math.sin(j+b),2)
   if(b%2)voice(a+1.35,notes[3+b%4],4,.11,.38,1)
  }else if(k===12){
   if(!b){
    for(let i=0;i<n;i++){
     let t=i/rate,f=1-Math.exp(-12*t),v=.59*Math.sin(tau*(42*t+6*f))*Math.exp(-3.2*t)*f
     mix[2*i]=mix[2*i+1]=v
    }
    for(let j=0;j<5;j++)voice([0,.055,.14,.36,.72][j],[38,50,57,66,76][j],3.4-j*.15,.35-j*.036,.36*Math.sin(j*2),0)
    voice(.24,62,3.7,.19,-.3,3);voice(.47,69,3.6,.21,.38,1)
   }
  }else if(k===0){
   voice(a,root,5.8,.19,0,1);voice(a,notes[(b*3)%4],5,.11,.32,1)
   for(let i=0;i<8;i++)if((i+b)%5!==3)voice(a+i/2,notes[([0,2,1,4,2,5,3,1][i]+b%3)%7],2.9,.056+.021*Math.cos(i*1.6),.45*Math.sin(i*3+b),0)
  }else if(k===1){
   voice(a,root,4.8,.15,-.15,0)
   for(let j=0;j<3;j++)if((b+j)%4!==1)voice(a+[.02,1.55,2.5][j],notes[(b*5+j*2)%6],4,.14,.35*Math.cos(b+j),0)
  }else if(k===2){
   for(let j=0;j<8;j++)voice(a+j*.5,[38,50,45,62,38,50,57,45][j],.65,[.26,.075,.14][j%3],.2*Math.sin(j),2)
   voice(a,57,5,.12,.2,1)
  }else if(k===3){
   voice(a,38,4.9,.24,0,3);voice(a+1,45,3.7,.14,-.25,3);voice(a+2,69,3,.08,.5,1)
  }else{
   voice(a,[47,50,54,45][b%4],6,.2,.1,1);voice(a,69,5,.1,-.4,1)
   for(let i=0;i<3;i++)voice(a+i*1.25,notes[3+(b*2+i*3)%5]+(i===1?12:0),4,.075,.55*Math.cos(b+i),0)
  }
 }
 const buf=Buffer.alloc(44+n*4)
 buf.write('RIFF');buf.writeUInt32LE(buf.length-8,4);buf.write('WAVEfmt ',8);buf.writeUInt32LE(16,16)
 buf.writeUInt16LE(1,20);buf.writeUInt16LE(2,22);buf.writeUInt32LE(rate,24);buf.writeUInt32LE(rate*4,28);buf.writeUInt16LE(4,32);buf.writeUInt16LE(16,34)
 buf.write('data',36);buf.writeUInt32LE(n*4,40)
 for(let i=0;i<2*n;i++){
  let y=mix[i]
  for(let j=1;j<=6;j++)y+=mix[((i+2*n-j*27000)%(2*n))^(j%2)]*.34**j
  buf.writeInt16LE(Math.round(23500*Math.tanh(y)*(k===12?Math.min(1,i/240,(2*n-i)/36000):1)),44+2*i)
 }
 fs.writeFileSync(path.join(__dirname,names[k]+'.wav'),buf)
}
