// Shared mesh, contact and motion data. All dimensions in metres.
module.exports=function(rows,put,add,motion){
 const {sin,cos,PI,hypot}=Math, tau=2*PI
 let seed=4713
 const rand=()=> (seed=seed*16807%2147483647)/2147483647
 function emit(track,kind,color,...values){
  put(kind,color,...values)
  if(track)rows[rows.length-1]+=','+track
 }
 const box=(...v)=>put('box',...v),grain=(...v)=>put('grain',...v),stone=(...v)=>put('leaf',...v)
 function pole(c,x,y,z,X,Y,Z,r){
  put('wood',c,(x+X)/2,(y+Y)/2,(z+Z)/2,2*r,2*r,hypot(X-x,Y-y,Z-z),X-x,Y-y,Z-z)
 }
 // A real opening in the ground. The continuous shaft backing stops high-speed tunnelling.
 const index=rows.findIndex(r=>r.startsWith('box,739447,'))
 if(index<0)throw Error('Meadow slab missing')
 rows.splice(index,1)
 const floor=(x,y,X,Y)=>box('739447',(x+X)/2,(y+Y)/2,-.12,X-x,Y-y,.24)
 floor(-120,-90,120,7);floor(-120,9,120,88);floor(-120,7,35,9);floor(37,7,120,9)
 const slate=['706862','91887a','797773','898778','625f59']
 for(let s of [-1,1]){
  box('41434a',36+s*1.17,8,-6,.34,2.68,12.6)
  box('41434a',36,8+s*1.17,-6,2,.34,12.6)
  for(let j=0;j<44;j++)for(let k=0;k<5;k++){
   let z=.81-.297*j,d=1.136-rand()*.025,u=(k-2)*.48
   let c=j===0?'beab89':j>35&&rand()<.3?'366563':slate[Math.floor(5*rand())]
   box(c,36+s*d,8+u,z,.355,.47,.286)
   box(c,36+u,8+s*d,z,.47,.355,.286)
  }
  box('77422c',36+s*1.16,8.52,1.58,.17,.18,2.24)
  pole('503128',36+s*1.16,8.52,1.72,36+s*.48,8.52,2.4,.042)
 }
 pole('a47443',34.51,8.52,2.3,37.5,8.52,2.3,.081)
 pole('493536',35.83,8.52,2.3,36.17,8.52,2.3,.135)
 pole('ad864d',36,8.52,2.3,36,8.52,-5.16,.018)
 pole('854829',37.46,8.52,2.3,37.46,8.53,1.93,.045)
 pole('453028',37.46,8.53,1.93,37.7,8.53,1.93,.043)
 for(let k=0;k<16;k++){
  let a=k*tau/16
  pole(k%2?'9d6232':'bd854e',36+.17*cos(a),8.52+.17*sin(a),-5.5,36+.22*cos(a),8.52+.22*sin(a),-5.14,.043)
 }
 stone('57392a',36,8.52,-5.51,.41,.41,.06)
 put('water','207c8e',36,8,-12.1,2.98,2.98,.2)
 for(let i=0;i<85;i++){
  let h=rand()*9
  grain('60ddd1',36+(i%2?-.93:.93),7.1+rand()*1.8,-2.9-h,.07,.05,.04)
 }
 put('relic','50f8fd',36,8.52,-5.35,.093,.093,.093)
 // Shoreline with dry sand, tide line, shallows and the deep sea.
 const band=(y,Y,c)=>box(c,0,(y+Y)/2,-.15,240,Y-y,.3)
 band(88,100,'edc58a');band(100,103,'d6a46e');band(103,105,'b88e69')
 band(105,107,'74dbcb');band(107,112,'37bbbc');band(112,122,'198fa7');band(122,145,'146c90')
 box('174d71',0,227.5,-.15,560,165,.3)
 for(let i=0;i<14;i++){
  let y=105.25+i*.49+i*i*.134
  let track=motion.loop(0,y,6,t=>[.14*sin(t*tau/6+i),(.31+i*.025)*sin(t*tau/6+i*1.8),.009*sin(t*tau/3+i),0])
  for(let x=-120;x<120;x+=1.1+rand()*1.8){
   let ry=y+.16*cos(x*1.45+i)+.08*rand()
   emit(track,'grain',i<2?'fffbd6':i%2?'91ece3':'53baca',x,ry,.017,1.1+rand()*2,.05+rand()*.23,.024+rand()*.032)
   if(i<3)emit(track,'grain','fef9da',x+.3,ry-.21,.015,.14+rand()*.55,.06,.02)
  }
 }
 for(let i=0;i<970;i++){
  let x=(rand()-.5)*(i<460?36:236),y=88+rand()*17
  grain(['c5986d','ffe6b5','d9b383','fbe1a1'][i%4],x,y,.003,.03+rand()*.22,.013+rand()*.12,.009)
 }
 for(let j=0;j<45;j++){
  let x=rand()*234-117
  if(Math.abs(x)<4)continue
  stone('dbb675',x,88.5,0,2+rand()*4,2.5,.45+rand()*.74)
  for(let k=0;k<11;k++)grain(k%2?'749445':'b9b052',x+rand()-.5,88.5+rand(),.38,.073,.069,.35+rand()*.71)
 }
 // Beach umbrellas, towels and sleeping sunbathers.
 for(let [i,x] of [-91,-54,-23,-5,5,26,63,98].entries()){
  let y=93+i%3*2,c=['e53c31','13a3a1','ff9a19','e63952'][i%4]
  pole('ab693b',x,y,0,x,y,2.15,.038)
  for(let k=0;k<16;k++){
   let a=k*tau/16
   for(let n=1;n<=5;n++){
    let r=.235*n
    grain(k%2?'fff0ce':c,x+r*cos(a),y+r*sin(a),2.24-.31*r*r,.43+.18*r,.43+.18*r,.124)
   }
   pole('805039',x,y,2.08,x+1.2*cos(a),y+1.2*sin(a),1.78,.013)
  }
  stone(c,x,y,2.25,.48,.48,.18)
  box(c,x,y-1,.013,2.36,.94,.026)
  for(let k=-5;k<=5;k++)box('fff2d0',x+.204*k,y-1,.028,.061,.94,.006)
  const id=motion.loop(x,y-1,1,()=>[0,0,0,0])
  const part=(kind,col,dx,dy,z,...s)=>emit(id,kind,col,x+dx,y-1+dy,z,...s)
  let skin=i%2?'c58057':'f5b083'
  part('host',skin,-.69,0,.198,.34,.3,.32)
  part('leaf','502d23',-.79,0,.17,.24,.34,.3)
  part('host',skin,-.18,0,.174,.74,.427,.292)
  part('leaf','254963',.223,0,.17,.42,.442,.311)
  for(let s of [-1,1]){
   part('host',skin,-.172,s*.274,.123,.736,.12,.138)
   part('host',skin,.67,s*.118,.12,.77,.183,.18)
   part('host',skin,1.03,s*.118,.162,.132,.14,.251)
   part('leaf','252136',-.69,s*.069,.354,.08,.113,.032)
  }
  add('sleeper',[x-.69,y-1,.35],[x-.61,y-1,.342],[x-.69,y-1,.19],.29,[x+.8,y-1,.12],id)
 }
 // Windblown balls with curved painted panels, paired sandals and a trail of footprints.
 for(let [x,y] of [[.85,92.85],[-6.83,97.1],[21,100],[-51,91],[65,93]]){
  stone('fff4ca',x,y,.319,.64,.64,.64)
  for(let k=0;k<6;k++)for(let j=-5;j<=5;j++){
   let a=tau*k/6+.035*j,t=.255*j
   grain(['ff4929','fff6d9','18b9c8','fff6d9','ffd036','fff6d9'][k],x+.286*cos(a)*cos(t),y+.286*sin(a)*cos(t),.319+.286*sin(t),.139*cos(t)+.023,.139*cos(t)+.023,.125)
  }
  for(let s of [-1,1]){
   let a=x+.58+.102*s
   stone('13617a',a,y+.32,.019,.145,.316,.038)
   for(let b of [-1,1])pole('24d2c4',a+b*.054,y+.29,.035,a,y+.424,.078,.011)
  }
 }
 for(let k=0;k<21;k++){
  let y=89+k*.694,x=-1.6+.7*cos(k*.4)+(k%2?.124:-.124)
  grain('bf905f',x,y,.004,.118,.21,.009)
  grain('c5986d',x,y-.117,.004,.084,.09,.01)
  for(let t=0;t<5;t++)grain('b88856',x+(.02*t-.041)*(k%2?1:-1),y+.123-.002*t*t,.006,.031-.003*t,.039-.004*t,.009)
 }
 // A tipped red pail beside the tunnel. Its interior is open from the beach.
 for(let k=0;k<24;k++){
  let t=tau*k/24
  pole(k%3?'e22e18':'f5472b',2.42+.19*cos(t),98.33,.212+.19*sin(t),2.42+.144*cos(t),98.73,.212+.144*sin(t),.026)
 }
 stone('942631',2.42,98.73,.212,.325,.041,.325)
 pole('ffbf32',2.77,98.37,.024,2.92,98.79,.04,.024)
 stone('ffbc14',2.75,98.29,.023,.162,.208,.042)
 // Weathered fishing pier. Cross timbers leave flight lanes under the deck.
 for(let k=0;k<83;k++)box(['ac7042','98603e','b78151'][k%3],-9,99+k*.225,1.24,2.5,.213,.102)
 for(let s of [-1,1]){
  box('5e4533',-9+s*.93,108.2,1.107,.16,18.7,.17)
  for(let k=0;k<10;k++){
   const y=99.1+k*2.02
   pole('68412f',-9+s*1.12,y,0,-9+s*1.12,y,1.68,.127)
   pole('d5b578',-9+s*1.12,y,1.45,-9+s*1.12,y,1.56,.14)
  }
 }
 for(let i=0;i<8;i++)box('996d47',-9,96.7+i*.29,.078*(i+1),2.21,.3,.156*(i+1))
 // A miniature keep with a passable vaulted entry and a hidden amber.
 for(let [x,y] of [[1,99],[-37,101],[45,97]]){
  for(let s of [-1,1]){
   box('d59954',x+s*.49,y,.29,.47,1.36,.58)
   for(let q of [-1,1]){
    let a=x+s*.62,b=y+q*.6
    pole('e1aa66',a,b,0,a,b,.85,.244)
    for(let k=0;k<8;k++)box('f3bd78',a+.19*cos(k*PI/4),b+.19*sin(k*PI/4),.89,.085,.085,.12)
   }
  }
  box('e6af6b',x,y,.55,.6,1.38,.21)
  pole('714222',x,y,.6,x,y,1.38,.014)
  box('fb322b',x+.17,y,1.276,.34,.018,.18)
 }
 put('relic','ffae16',1,99,.144,.123,.123,.123)
 // Sand crabs, five-armed stars, spiral shells and wrack.
 for(let i=0;i<46;i++){
  let x=i<10?i*2.2-10:rand()*235-117,y=100.8+rand()*3.9
  if(Math.abs(x+9)<1.3)continue
  if(i%3===0){
   put('crab','cb3222',x,y,.092,.289,.217,.15)
   for(let s of [-1,1]){
    stone('f5581e',x+s*.159,y-.14,.119,.134,.123,.115)
    grain('281828',x+s*.064,y-.058,.172,.04,.04,.052)
    for(let n=0;n<3;n++)pole('e85026',x+s*.11,y+n*.052-.05,.082,x+s*.237,y+n*.079-.07,.008,.016)
   }
  }else if(i%3===1){
   for(let k=0;k<5;k++)for(let n=0;n<4;n++)grain('ff633c',x+n*.048*cos(k*tau/5),y+n*.048*sin(k*tau/5),.019,.093-n*.016,.093-n*.016,.044)
  }else for(let k=0;k<17;k++)grain(k%2?'fff6dc':'e8b38c',x+.006*k*cos(k*.54),y+.006*k*sin(k*.54),.072-k*.003,.069,.069,.068)
 }
 for(let i=0;i<20;i++){
  const x=rand()*216-108,y=103+rand()*1.4
  pole('916347',x,y,.106,x+1.44,y+.5,.095,.114)
  for(let k=0;k<6;k++)grain(k%2?'507342':'779748',x+k*.23,y+k*.06-.09,.03,.41,.11,.058)
 }
 // Open oyster on the seaward side of a piling.
 stone('695568',-8.46,110,.115,.69,.55,.2)
 stone('ffe3cd',-8.46,110,.194,.58,.43,.07)
 stone('957686',-8.46,110.21,.348,.64,.09,.51)
 put('relic','ffcaff',-8.46,110,.306,.142,.142,.142)
 for(let [x,y,z] of [[0,102,1.16],[-7,113,2.21],[31,98,1.61],[-57,100,1.55],[84,100,1.09]]){
  put('bird','fff9e6',x,y,z,.55,.221,.22)
  put('bird','fff5eb',x-.2,y,z+.109,.226,.195,.192)
  put('bird','ffaf34',x-.367,y,z+.092,.192,.071,.063)
  for(let s of [-1,1]){
   put('bird','695659',x,y+s*.331,z+.055,.278,.561,.064)
   put('plume','4d435a',x+.083,y+s*.629,z+.079,.19,.25,.04)
   put('plume','252333',x-.237,y+s*.09,z+.14,.029,.024,.03)
  }
  add('bird',[x-.237,y,z+.14],[x-.367,y,z+.092],[x,y,z],.32)
 }
 for(let [x,y] of [[5,114],[-25,121],[35,125],[78,116],[-64,117]]){
  const id=motion.loop(x,y,6,t=>[.11*sin(t*PI/3),0,.045*sin(t*tau/3),.04*sin(t*PI/3)])
  emit(id,'leaf','b4462a',x,y,.246,4.1,1.72,.65)
  emit(id,'leaf','fff1ce',x,y,.457,4,1.56,.39)
  emit(id,'box','604633',x,y,2.47,.065,.065,4.05)
  for(let i=0;i<26;i++){
   const w=1.69-i*.061
   emit(id,'box',i%12<4?'ff6741':'fff8da',x-w/2,y,.89+i*.134,w,.049,.139)
   emit(id,'box','fde2a0',x+w*.31+.07,y,.92+i*.11,w*.62,.035,.117)
  }
 }
}
