// Synthetic wing noise. The integer modulation periods keep loop boundaries continuous.
const fs=require('fs')
for (const [name,hz,volume] of [['hover',412,800],['cruise',515,1080],['dash',675,1500],['feeding',238,380],['slow',109,980]]){
 const rate=24000,N=rate*2,buf=Buffer.alloc(44+2*N)
 buf.write('RIFF');buf.writeUInt32LE(buf.length-8,4);buf.write('WAVEfmt ',8);buf.writeUInt32LE(16,16)
 buf.writeUInt16LE(1,20);buf.writeUInt16LE(1,22);buf.writeUInt32LE(rate,24);buf.writeUInt32LE(rate*2,28);buf.writeUInt16LE(2,32);buf.writeUInt16LE(16,34)
 buf.write('data',36);buf.writeUInt32LE(N*2,40)
 for(let i=0;i<N;i++){
 let t=i/rate*2*Math.PI,s=Math.sin,p=hz*t+2.4*s(3*t)+.35*s(17*t)+.23*s(23.5*t)
 buf.writeInt16LE(volume*(.77+.11*s(4*t)+.095*s(29*t))*(s(p)+.53*s(2*p)+.22*s(3*p)+.12*s(5*p)),44+i*2)
 }
 fs.writeFileSync(__dirname+'/'+name+'.wav',buf)
}
