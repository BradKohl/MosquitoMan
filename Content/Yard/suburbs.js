// East side of the forest. Coordinates in metres. Run after understory.
const fs=require('fs'),path=__dirname+'/yard.csv'
let rows=fs.readFileSync(path,'utf8').trim().split(/\r?\n/)
if(rows.includes('box,505868,86,4,0.031,5,174,0.062'))throw Error('Already built')
const lots=[77,57,37,12,-6,-23,-38,-52,-66,-79]
const abs=Math.abs
// Open the right of way and yards, retaining the grove with the hive between lots.
function clear(x,y){
 return x>82&&x<90&&y>=-85&&y<90||abs(y-19)<3.1&&x>42&&x<87||x>42&&x<48&&y>8&&y<=20||
  x>89&&x<109&&lots.some((v,i)=>abs(y-v)<(i<3?9.1:i<6?7.3:5.7))
}

rows=rows.filter(line=>{
 const [k,c,u,v,w,d,h,l]=line.split(','),x=+u,y=+v
 if((k==='wood'||k==='crown')&&clear(x,y))return false
 return true
})
function put(k,c,...a){rows.push([k,c,...a.map(x=>+x.toFixed(4))].join(','))}
const box=(...a)=>put('box',...a),leaf=(...a)=>put('leaf',...a)
const ink='293440',pale='f4ead2',timber='985c39',pave='505868',mint='589797',steel='506275'
box(pave,86,4,.031,5,174,.062)
box(pave,45,13,.03,3.8,12,.06);box(pave,65.5,19,.029,44.8,4,.058)
for(let x=46;x<84;x+=2.4)box('fdd773',x,19,.067,1.26,.095,.009)
for(let y=-81;y<91;y+=2.5)box('fbd785',86,y,.067,.102,1.27,.009)
for(let y=-78;y<=86;y+=4){
 box('d4c7ad',89.23,y,.06,1.42,3.97,.12)
 if(abs(y-19)>3)box('e3dfbb',83.72,y,.064,.09,4,.008)
}
for(let t=-2;t<=2;t++)box(pale,86+t*.88,15,.073,.48,2,.01)
for(let y=-80;y<=90;y+=14){
 if(abs(y-19)<4)continue
 box(ink,83.1,y,1.67,.09,.09,3.34);box(ink,83.45,y,3.3,.81,.14,.13)
 box('ffde88',83.77,y,3.19,.39,.22,.105)
}
box('c59b65',86,93,.07,2.45,4,.14)
for(let j=0;j<8;j++)box('c09c6b',85, -83+j*.34,.06,5,.32,.12)
const walls=['f2e6cb','e8e2d2','e8cfaa','8caea4','e8bc87','c2b9a5','c47253','86a4b0','d29e63','91aa86']
const roof=['414958','76554c','913f32','48465a','924331']
for(let i=0;i<lots.length;i++){
 const y=lots[i],lux=i<3,stories=i<5?2:1,depth=12-i*.67,width=13.1-i*.69
 const front=92+(i%2)*1.3,x=front+depth/2,d=depth/2,r=width/2,c=walls[i],top=stories*3.1
 function B(color,a,b,z,l,w,h){box(color,x+a,y+b,z,l,w,h)}
 function O(color,a,b,z,l,w,h){leaf(color,x+a,y+b,z,l,w,h)}
 const garage=-r*.59
 box('beb5a5',(88.5+front)/2,y+garage,.079,front-88.48,2.7,.08)
 box('d4c5b0',(90+front)/2,y,.093,front-90,1.02,.09)
 box(steel,90.27,y+1.18,.43,.071,.075,.86);box(roof[i%5],90.27,y+1.18,.93,.42,.28,.26)
 B('c5986d',0,0,.085,depth,width,.17)
 for(let level=0;level<stories;level++){
  let z=level*3.1
  B(timber,0,0,z+.145,depth,width,.1)
  for(let s of [-1,1]){
   const a=s*d
   B(c,a,0,z+2.71,.2,width,.78)
   for(let side of [-1,1]){
    let b=side*r*.57
    B(c,a,b,z+.52,.19,r-.66,.96)
    B(c,a,side*(r-.34),z+1.62,.21,.68,1.6)
    B(c,a,side*.94,z+1.62,.21,.56,1.6)
    B(ink,a,b,z+1.63,.21,.068,1.45)
    B(pale,a,b,z+1,.32,r-.56,.08)
   }
   B(c,0,s*r,z+2.74,depth,.18,.72)
   B(c,0,s*r,z+.53,depth,.18,1.06)
   for(let f of [-1,0,1])B(c,f*(d-.33),s*r,z+1.68,.64,.18,1.55)
   B(ink,0,s*r,z+1,depth,.25,.086)
  }
  // Lounges, kitchen islands, beds and framed art.
  B(ink,1.22,-r+.52,z+1.65,1.65,.1,.94)
  B('395970',1.22,-r+.58,z+1.65,1.49,.05,.81)
  B(level?'e6d7bd':mint,.8,-.61,z+.39,2.25,level?1.85:.85,.42)
  B(level?'a0b9b0':'276769',.8,-.18,z+.7,2.24,.18,.71)
  for(let j=0;j<2;j++)B(pale,.31+j,-.48,z+.67,.76,.4,.16)
  if(width>8){
   B(timber,.32,2,z+.56,2.65,.85,.85);B(pale,.32,2,z+1.02,2.82,.91,.09)
   O('82a944',-.54,2,z+1.18,.3,.32,.27);O('e26832',-.2,2,z+1.19,.28,.27,.27)
  }
 }
 if(lux){
  B(ink,0,0,top+.04,depth+1.3,width+1.14,.21)
  B(pale,0,0,top+.2,depth+1.41,width+1.23,.16)
  B('dfbc86',-d-.88,0,3.18,2.14,width+.4,.21)
  for(let j=0;j<10;j++)B(pale,-d-1.87,-r+j*width/9,3.69,.076,.076,1.06)
  B(ink,-d-1.87,0,4.22,.092,width,.082)
  for(let s of [-1,1])B(pale,-d-1.79,s*(r-.28),1.6,.2,.2,3.2)
  for(let j=0;j<4;j++)B('284765',.2,-3.4+j*1.34,top+.35,4.14,1.25,.11)
  B('d6c4a1',d+2.9,0,.077,5.6,10,.154)
  put('water','52b2c5',x+d+2.87,y,.181,4.12,7.81,.058)
  for(let j=0;j<2;j++){B(pale,d+1+j*1.97,4.42,.35,1.74,.69,.25);B(mint,d+1+j*1.97,4.42,.5,1.6,.62,.096)}
 }else{
  const rise=1.6,run=d+.56
  for(let s of [-1,1])put('run',roof[i%5],x+s*run*.5,y,top+rise*.5,Math.hypot(run,rise)+.12,width+.96,.19,s*run,0,-rise)
  for(let side of [-1,1])for(let j=0;j<8;j++)B(c,0,side*r,top+.096+j*.181,depth*(1-j/8),.19,.19)
  B('8e5140',d*.51,r*.58,top+.76,.64,.63,2.54)
  B('6f4536',d*.51,r*.58,top+2.06,.79,.78,.17)
 }
 // Front beds and a low garden fence, with a gate beside the porch.
 for(let j=0;j<5;j++){
  let v=1.6+(r-1.96)*j/4
  O(j%2?'497747':'7b9b45',-d-.65,v,.33,.89,.85,.67)
  O(j%2?'f7b94f':'de607e',-d-.81,v,.64,.26,.36,.33)
 }
 for(let side of [-1,1]){
  B(pale,.43,side*(r+.72),.54,depth+3,.084,.12)
  for(let j=0;j<=8;j++)B(pale,-d-.99+j*(depth+2.91)/8,side*(r+.72),.39,.094,.11,.78)
 }
 if(i<6){
  let a=-d-1.99
  B(roof[(i+1)%5],a,garage,.55,3.31,1.51,.56)
  B('2b4556',a+.18,garage,1,1.78,1.39,.63)
  B(roof[(i+1)%5],a+.18,garage,1.33,1.66,1.39,.077)
  for(let s of [-1,1])for(let f of [-1,1])O(ink,a+1.03*s,garage+.72*f,.36,.63,.24,.63)
 }
}
const cuts=[]
for(let j=-171;j<=182;j++){
 cuts.push([j,164,182])
 if(lots.some((v,i)=>abs(j/2-v)<(i<3?9.1:i<6?7.3:5.7)))cuts.push([j,180,221])
 if(abs(j/2-19)<3.1)cuts.push([j,84,172])
 if(j>=16&&j<40)cuts.push([j,84,97])
 if(abs(j/2-15)<1.4)cuts.push([j,154,160])
}
fs.appendFileSync(__dirname+'/corridor.csv','\n'+cuts.join('\n'))
fs.writeFileSync(path,rows.join('\n'));console.log('East shore',rows.length,'objects')
