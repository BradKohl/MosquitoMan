// The yard becomes one corner of an open meadow. Keep the starting route.
module.exports=function(a,put,box,orb,r){
 a.splice(0,a.findIndex(row=>row.startsWith("box,664634,")))
 box('739447',0,0,-.12,240,180,.24)
 for(let i=0;i<150;i++){
 let x=r()*234-117,y=(r()*64+21)*(i%2?1:-1),h=2+r()*6
 if(Math.abs(x)<44&&Math.abs(y)<42)continue
 box('77482e',x,y,h/2,.42,.46,h);orb('416740',x,y,h,5,5,5);orb('829449',x+.8,y,h+1,4,4,4)
 }
 let skin=['b67352','e3a576','804638','fcc495'],shirt=['f49a35','287997','d45556','4e4295']
 function camper(x,y,i,pose){
 let c=skin[i%4],s=shirt[i%4],z=pose===1?.48:1
 let flesh=(...v)=>put('host',c,...v)
 if(pose===2){
 orb(s,x,y,.17,.83,.51,.32);flesh(x-.56,y,.2,.3,.31,.31)
 for(let k of [-1,1]){orb('364260',x+.74,y+k*.13,.12,.97,.2,.22);flesh(x,y+k*.29,.13,.8,.126,.15)}
 return}
 orb(s,x,y,z+.22,.36,.53,.72);flesh(x,y,z+.73,.29,.29,.34);orb('493129',x,y,z+.84,.32,.32,.19)
 for(let k of [-1,1]){
 flesh(x-.05,y+k*.31,z+.15,.14,.14,.75)
 if(pose===1){orb('2d3f58',x-.23,y+k*.13,.46,.62,.22,.2);flesh(x-.46,y+k*.13,.24,.15,.16,.5)}
 else{orb('32415e',x,y+k*.12,.79,.25,.22,.54);flesh(x,y+k*.12,.29,.16,.17,.59)}
 orb('402e35',x-(pose===1?.55:.05),y+k*.12,.065,.31,.17,.13)
 }}
 function tent(x,y,c){
 box('9b7149',x,y,.03,3,3,.06);box(c,x+1.48,y,.72,.06,2.3,1.44)
 for(let k of [-1,1])for(let j=0;j<9;j++)box(c,x,y+k*(1.46-.163*j),.11+.19*j,3,.23,.25)
 }
 function web(x,y,z){
 for(let i=0;i<12;i++){
 let t=i*Math.PI/6
 for(let j=1;j<=6;j++)put('web','e4edf2',x,y+Math.cos(t)*j*.09,z+Math.sin(t)*j*.09,.012,.014,.014)
 }
 put('spider','362036',x,y,z,.1,.095,.16)
 for(let k of [-1,1])for(let j=-1.5;j<2;j++)orb('251932',x,y+k*.065,z+j*.029,.018,.101,.012)
 }
 function pet(x,y,cat){
 let c=cat?'df8942':'855436',h=cat?.24:.41
 let fur=(...p)=>put('pet',c,...p)
 fur(x,y,h,.66,.26,.31);fur(x-.32,y,h+.16,.27,.29,.28)
 orb('f7dec1',x-.46,y,h+.12,.18,.15,.12)
 for(let k of [-1,1]){
 orb('3a2725',x-.41,y+k*.09,h+.2,.04,.035,.045)
 orb(c,x-.29,y+k*.11,h+(cat?.3:.12),.08,.072,.18)
 for(let j of [-1,1])fur(x+j*.19,y+k*.09,h/2,.093,.08,h)
 }
 fur(x+.32,y,h+.14,.08,.08,.39)
 }
 for(let n=0;n<4;n++){
 let x=[-9,23,-34,33][n],y=[-4,22,25,-26][n]
 box('bb4241',x,y,.012,3.8,2.6,.024)
 for(let j=0;j<9;j++)box('ffce97',x-1.8+j*.44,y,.026,.035,2.6,.004)
 camper(x,y-1,n,2);camper(x+1,y+.48,n+1,1);box('603d31',x+1,y+.48,.2,.36,.47,.4)
 camper(x-1,y+1.9,n+2,0)
 tent(x+4,y-1,shirt[n]);camper(x+4,y-1,n+3,2)
 pet(x-2,y,false);pet(x-2,y-1,true)
 put('water','409fae',x-4,y+3,.05,4,3,.1)
 for(let k of [-1,1])box('634537',x+1,y+4+k*.56,.9,.08,.08,1.8)
 web(x+1,y+4,1.12)
 let sx=x-2,sy=y+3
 for(let i=0;i<20;i++)put('snake','766b37',sx+i*.064,sy+.12*Math.sin(i*.58),.059,.15,.112,.11)
 put('snake','463d27',sx,sy,.08,.21,.16,.16)
 put('lizard','589643',x,y-2,.065,.4,.14,.12)
 for(let k of [-1,1])for(let j of [-1,1])orb('477736',x+j*.11,y-2+k*.09,.04,.06,.18,.05)
 orb('487538',x+.26,y-2,.04,.31,.052,.055)
 for(let j=0;j<4;j++){
 let bx=x-3+j*2,bz=3+j*1.2
 put('bird','433743',bx,y+1+j*.8,bz,.51,.25,.27)
 for(let k of [-1,1])put('bird','695659',bx,y+1+j*.8+k*.32,bz+.06,.33,.58,.084)
 put('bird','e49d37',bx-.29,y+1+j*.8,bz,.18,.103,.116)
 }}
}


