// Generate the shared food web from the same rig identities used by both clients.
// prey group, diet mask, travel radius, speed, contact range, vertical freedom.
const fs=require('fs'),read=file=>fs.readFileSync(__dirname+'/'+file+'.csv','utf8').trim().split(/\r?\n/).map(r=>r.split(','))
const bug=1,fish=2,frog=4,small=8,bird=16,water=32,rodent=64,arachnid=256,serpent=512,mouse=1024
const species={
 wolf:[0,rodent,7,4.1,.59,0],fox:[0,rodent|mouse,6,3.5,.46,0],honey:[2048,0,0,0,0,0],
 ant:[bug,0,.035,.09,.01,0],grasshopper:[bug,0,.4,.9,.02,.06],fly:[bug,0,.63,1.8,.03,.28],
 dragonfly:[bug,0,1.1,2.4,.05,.37],bat:[0,bug,4.5,4.4,.22,2.4],mouse:[mouse,0,1.25,1.7,.1,0],worm:[bug,0,.035,.04,.01,0],
 whale:[0,0,.24,1.3,1.2,.12],dolphin:[0,2,.3,2,.51,.22],shark:[0,130,1.1,2.1,.54,.1],
 octopus:[128,0,.21,.6,.14,.08],squid:[128,0,.35,1.5,.14,.12],
 snowfox:[0,small,3,2.4,.49,0],fennec:[0,small,3,2.7,.45,0],pika:[small,0,1.48,1.7,.14,0],jerboa:[small,0,1.63,2.1,.12,0],
 bee:[bug,0,.48,1.5,.04,.32],damselfly:[bug,0,1.3,2.1,.05,.42],
 spider:[arachnid,bug,.05,.35,.15,.22],skink:[0,bug,.05,.48,.13,.15],glider:[0,bug,.2,1,.17,.2],
 lizard:[small,bug,1.55,1.6,.23,0],snake:[serpent,small|frog|mouse,2.8,1.37,.25,0],
 dog:[0,0,.73,2,.42,0],cat:[0,small|rodent|bug|mouse|bird,3.4,3.1,.4,.65],
 bear:[0,fish|2048,9,2.3,1.42,0],rabbit:[rodent,0,3.7,2.52,.24,0],deer:[0,0,4.4,2.8,.56,0],
 squirrel:[rodent,0,.09,.5,.17,.09],woodpecker:[0,bug,.03,.25,.17,.14],
 trout:[fish,bug,1.21,1.5,.23,.065],frog:[frog,bug,1.65,1.83,.32,.22],
 turtle:[water,0,1.4,.55,.26,0],crocodile:[0,4095,4.5,3.7,1.35,0],
 egret:[0,fish|frog|bug,2.27,1.38,.88,0],ibex:[0,0,.52,.76,.46,0],crab:[0,0,0,0,.17,0]
}
const flyers={owl:rodent|bird|small|mouse,hawk:rodent|bird|serpent|mouse,swift:bug|arachnid,pelican:fish,heron:fish|frog|serpent,gull:fish,bluejay:bug|arachnid,chicken:bug,cardinal:bug|arachnid,pigeon:0,swan:0,blackswan:0,goose:0,vulture:0,peacock:bug}
for(let [k,food] of Object.entries(flyers))species[k]=[['cardinal','bluejay','pigeon'].includes(k)?bird:0,food,0,2.4,.43,k==='chicken'?.14:k==='hawk'||k==='owl'?7.5:food?3.6:1.55]
const ids=Object.fromEntries(read('creatures').map(c=>[+c[14],c[0]]))
if(fs.existsSync(__dirname+'/understory.csv'))for(let [id,k] of read('understory'))ids[id]=k
const ecology=read('encounters').map(a=>{
 let k=ids[a[0]]||(+a[1]===3?'bee':'crab')
 if(!species[k])throw Error(k)
 return [a[0],k,...species[k]].join(',')
})
fs.writeFileSync(__dirname+'/ecology.csv',ecology.join('\n'))
