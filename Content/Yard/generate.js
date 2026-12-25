// Metres. +X forward, +Y right, +Z up. Dimensions are full extents.
let seed=901, r=()=> (seed=seed*16807%2147483647)/2147483647, a=[]
function put(k,c,...v){a.push([k,c,...v.map(n=>n.toFixed(4))].join(','))}
let box=(...v)=>put('box',...v), orb=(...v)=>put('leaf',...v)
box('668342',0,0,-.1,36,26,.2)
for(let s of [-1,1]){
 for(let i=-18;i<18;i+=.32)box(i%1>.5?'a87851':'956343',i,s*12,1,.30,.09,2+r()*.1)
 box('845237',s*17,0,1,.12,24,2)
}
for(let i=0;i<58;i++){
 let x=r()*40-20,y=(i%2?1:-1)*(7+r()*9),h=3+r()*6
 box('664634',x,y,h*.35,.46,.48,h*.7)
 for(let j=0;j<5;j++)orb(['385935','577332','829334','abb345','436538'][j],x+r()*3-1.5,y+r()*3-1.5,h+r()*2,4,4,3)
}
for(let i=0;i<160;i++){
 let x=r()*18-11,y=(r()-.5)*15,h=.22+r()*.94
 if(Math.abs(y)<.72||Math.hypot(x-2,y-2)<1.65)continue
 put('stem','507532',x,y,h/2,.025,.025,h)
 orb('82a440',x,y+.066,h*.59,.09,.19,.04)
 let c=['fffdec','f58346','ce75ab','ffcf54','e7bdff'][i%5]
 for(let j=0;j<7;j++)orb(c,x+.084*Math.cos(j*.898),y+.084*Math.sin(j*.898),h,.101,.101,.046)
 orb('e89b23',x,y,h+.02,.093,.093,.066)
}
put('water','399aab',2,2,.062,2.4,2.4,.12)
for(let i=0;i<28;i++)orb('858378',2+1.26*Math.cos(i*.2244),2+1.26*Math.sin(i*.2244),.08,.34,.34,.22+r()*.16)
// Window and sleeping alcove
box('ac553b',8,0,.48,.18,7,.96)
box('ac553b',8,0,2.9,.18,7,1)
for(let s of [-1,1]){
 box('bb6642',8,s*2.25,1.68,.18,2.5,1.44)
 box('ffdea0',7.87,s,1.68,.22,.09,1.65)
 box('dbad80',11,s*3.5,1.7,6,.15,3.4)
}
for(let z of [.96,2.4])box('fff1bd',7.85,0,z,.46,2.2,.09)
box('604039',11,0,3.45,7.2,8,.18)
box('dbad80',14,0,1.7,.12,7,3.4)
box('966143',11,0,.07,6,7,.14)
box('493634',11,0,.38,1.85,2.45,.5)
box('fff1db',11,0,.69,1.82,2.4,.18)
orb('fff2da',11,-.8,.84,.81,.51,.21)
put('host','ce8864',11,-.72,1,.26,.32,.265)
orb('593531',11,-.82,1,.266,.21,.27)
put('host','e9a17b',10.64,-.17,.859,.15,.68,.145)
orb('418383',11,.32,.82,.96,1.55,.425)
require('./camp')(a,put,box,orb,r);require('./creatures')(put,a);require('./passages')(a,box);require('fs').writeFileSync(__dirname+'/yard.csv',a.join('\n'))


