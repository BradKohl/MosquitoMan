// Paired solids define the actual clearances. All gaps use world metres.
module.exports=function(rows,box){
 function split(x,y,z,width,height,depth,gap,color,trim){
  for(const side of [-1,1]){
   const w=(width-gap)/2
   box(color,x,y+side*(w+gap)/2,z,depth,w,height)
   for(const face of [-1,1])box(trim,x+face*(depth+.004)/2,y+side*(gap+.008)/2,z,.004,.008,height)
  }
 }
 // Screen over the right half of the bedroom window, clear central route.
 split(8,.52,1.68,.82,1.44,.016,.021,'3b6666','80edcf')
 for(let i=0;i<26;i++)for(let side of [-1,1])
  box('5b9191',7.989,.52+side*.215,1+i*.054,.004,.388,.004)
 // Split the back seam of the nearest tent.
 const tent=rows.findIndex(s=>s.startsWith('box,bb4241,-3.5200,-5.0000,'))
 const seam=tent<0?rows.findIndex(s=>s.includes(',-3.5200,-5.0000,0.7200,0.0600,2.3000,1.4400')):tent
 if(seam<0)throw Error('missing tent seam')
 rows.splice(seam,1)
 split(-3.52,-5,.72,2.3,1.44,.06,.016,'f49a35','ffe095')
 const wall=rows.findIndex(s=>s.startsWith('box,dbad80,14.0000,0.0000,1.7000,'))
 if(wall<0)throw Error('missing bedroom wall')
 rows.splice(wall,1)
 for(const d of [-1,1])box('dbad80',14,1.98*d,1.7,.12,3.04,3.4)
 // Bedroom floor ends at x=14, 14 cm above the grass.
 box('764531',14,0,1.778,.12,.92,3.244)
 box('f1c97e',14.064,0,.162,.008,.92,.012)
 box('966143',14.04,0,.07,.08,.92,.14)
}
