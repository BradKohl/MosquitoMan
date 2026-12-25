// Generate the shared food web from the same rig identities used by both clients.
// prey group, diet mask, travel radius, speed, contact range, vertical freedom.
const fs=require('fs'),read=file=>fs.readFileSync(__dirname+'/'+file+'.csv','utf8').trim().split(/\r?\n/).map(r=>r.split(','))
const bug=1,fish=2,frog=4,small=8,bird=16,water=32,rodent=64
const species={
 whale:[0,0,.24,1.3,1.2,.12],dolphin:[0,2,.3,2,.51,.22],shark:[0,130,1.1,2.1,.54,.1],
 octopus:[128,0,.21,.6,.14,.08],squid:[128,0,.35,1.5,.14,.12],
 snowfox:[0,small,3,2.4,.49,0],fennec:[0,small,3,2.7,.45,0],pika:[small,0,1.48,1.7,.14,0],jerboa:[small,0,1.63,2.1,.12,0],
 bee:[bug,0,.48,1.5,.04,.32],damselfly:[bug,0,1.3,2.1,.05,.42],
 spider:[0,bug,.05,.35,.15,.22],skink:[0,bug,.05,.48,.13,.15],glider:[0,bug,.2,1,.17,.2],
 lizard:[small,bug,1.55,1.6,.23,0],snake:[0,small|frog,2.8,1.37,.25,0],
 dog:[0,0,.73,2,.42,0],cat:[0,small|rodent|bug,1.75,2.4,.38,0],
 bear:[0,fish,3,2,.9,0],rabbit:[rodent,0,3.7,2.52,.24,0],deer:[0,0,4.4,2.8,.56,0],
 squirrel:[rodent,0,.09,.5,.17,.09],woodpecker:[0,bug,.03,.25,.17,.14],
 trout:[fish,bug,1.21,1.5,.23,.065],frog:[frog,bug,1.65,1.83,.32,.22],
 turtle:[water,0,1.4,.55,.26,0],crocodile:[0,water|fish|frog,3.68,2.86,1.35,0],
 egret:[0,fish|frog|bug,2.27,1.38,.88,0],ibex:[0,0,.52,.76,.46,0],crab:[0,0,0,0,.17,0]
}
const flyers={owl:rodent|bird,hawk:rodent|bird,swift:bug,pelican:fish,heron:fish|frog,gull:fish,bluejay:bug,chicken:bug,cardinal:bug,pigeon:0,swan:0,blackswan:0,goose:0,vulture:0,peacock:bug}
for(let [k,food] of Object.entries(flyers))species[k]=[['cardinal','bluejay','pigeon'].includes(k)?bird:0,food,0,2.4,.43,k==='chicken'?.14:1.55]
const ids=Object.fromEntries(read('creatures').map(c=>[+c[14],c[0]]))
const ecology=read('encounters').map(a=>{
 let k=ids[a[0]]||(+a[1]===3?'bee':'crab')
 if(!species[k])throw Error(k)
 return [a[0],k,...species[k]].join(',')
})
fs.writeFileSync(__dirname+'/ecology.csv',ecology.join('\n'))
