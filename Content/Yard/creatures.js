// One breathing source per creature. Coordinates in metres.
// species, eyes, breath origin, aura center, aura radius, second aura endpoint
module.exports=function(put,world){
 const rows=[]
 function add(kind,e,n,p,r,q=p,track=0){rows.push([kind,...[...e,...n,...p,r,...q,track].map(x=>x.toFixed(4))].join(','))}
 function detail(c,...v){put('detail',c,...v)}
 add('sleeper',[11,-.72,1.13],[11,-.68,1.14],[11,-.72,1],.3,[10.64,-.17,.86])
 for(let [x,y] of [[-9,-4],[23,22],[-34,25],[33,-26]]){
  for(let [a,b,z] of [[x-1,y+1.9,1],[x+1,y+.48,.48]]){
   let h=z+.73
   add('awake',[a-.162,b,h+.025],[a-.176,b,h-.054],[a,b,h],.34,[a,b,z-.17])
   detail('a45740',a-.148,b,h-.012,.055,.045,.062)
   detail('703830',a-.143,b,h-.067,.024,.076,.012)
   for(let k of [-1,1]){
    detail('432732',a-.139,b+k*.058,h+.03,.026,.034,.023)
    detail('ffede0',a-.15,b+k*.058,h+.033,.008,.009,.008)
    detail('69372c',a,b+k*.144,h,.047,.036,.078)
    detail('462e26',a-.127,b+k*.06,h+.059,.025,.064,.015)
    detail('c27c5c',a-.05,b+k*.31,z-.226,.126,.119,.17)
    detail('ebbe87',a-.048,b+k*.31,z-.138,.137,.139,.028)
    detail('ede2bc',a-(z==1?.05:.55),b+k*.12,.023,.31,.17,.032)
   }
  }
  for(let [a,b] of [[x,y-1],[x+4,y-1]]){
   add('sleeper',[a-.56,b,.36],[a-.51,b,.358],[a-.56,b,.21],.32,[a+.69,b,.16])
   detail('54352a',a-.648,b,.217,.18,.306,.278)
   for(let k of [-1,1])detail('432732',a-.568,b+.06*k,.343,.016,.055,.013)
  }
  for(let k of [0,1]){
   let a=x-2,b=y-k,h=k?.24:.41
   add(k?'cat':'dog',[a-.41,b,h+.2],[a-.556,b,h+.13],[a-.29,b,h+.14],.248,[a+.2,b,h])
   detail('2c1f31',a-.545,b,h+.156,.044,.083,.044)
   for(let l of [-1,1]){
    detail('fcda9e',a-.427,b+l*.09,h+.204,.011,.017,.014)
    for(let j of [-1,1])detail('f0c891',a+j*.19-.025,b+l*.09,.035,.158,.085,.067)
    if(k)for(let j=-1;j<=1;j++)detail('fff1d8',a-.505,b+l*.109,h+.125+j*.018,.013,.15,.006)
   }
   detail(k?'335572':'c34632',a-.235,b,h+.068,.059,.33,.23)
  }
  add('spider',[x+.94,y+4,1.12],[x+.934,y+4,1.1],[x+1,y+4,1.12],.138)
  add('snake',[x-2,y+3,.15],[x-2.108,y+3,.094],[x-2,y+3,.09],.16,[x-1.2,y+3,.07])
  add('lizard',[x-.14,y-2,.102],[x-.218,y-2,.07],[x-.1,y-2,.07],.127,[x+.14,y-2,.067])
  for(let s of [-1,1]){
   detail('edb134',x-2.063,y+3+s*.052,.122,.038,.025,.027)
   detail('fce06a',x-.146,y-2+s*.045,.094,.034,.019,.024)
   detail('d84a36',x+.957,y+4+s*.018,1.14,.019,.014,.018)
  }
  for(let j=0;j<4;j++){
   let a=x-3+j*2,b=y+1+j*.8,z=3+j*1.2
   add('bird',[a-.207,b,z+.09],[a-.386,b,z+.018],[a,b,z],.345)
   for(let s of [-1,1]){
    put('plume','ffd996',a-.18,b+s*.076,z+.055,.042,.041,.039)
    for(let f=0;f<4;f++)put('plume','4d435a',a+.13+f*.021,b+s*(.29+.073*f),z+.056,.29,.09,.038)
   }
  }
 }
 require('./woodland')(world,put,add)
 require('fs').writeFileSync(__dirname+'/creatures.csv',rows.join('\n'))
}
