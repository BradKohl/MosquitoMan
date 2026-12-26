using System;
using System.IO;
using System.Collections.Generic;
partial class Flight {
 readonly WeatherModel sky=new WeatherModel();
 double hourOffset=1440,nextRoof=-1,windSound,bass;
 V roofPoint;
 bool roof,stormWarn;
 int lastRegion=-1;
 uint staticSeed=794347;
 readonly List<Body> shelters=new List<Body>();
 void LoadShelters(){
  foreach(var b in yard)if(b.grid==null&&b.kind!="water"&&b.kind!="flow"&&b.kind!="grain"&&b.kind!="trim"&&b.kind!="detail"&&b.kind!="web"&&b.kind!="bird"&&b.kind!="host"&&b.kind!="pet"&&b.bounds.x+b.bounds.y>.22)shelters.Add(b);
 }
 bool UnderCover(V point){
  return Blocked(point,shelters);
 }
 bool Blocked(V point,List<Body> candidates){
  foreach(var b in candidates){
   if(Math.Abs(point.x-b.p.x)>b.bounds.x||Math.Abs(point.y-b.p.y)>b.bounds.y||b.p.z+b.bounds.z<point.z+.018||b.p.z-b.bounds.z>point.z+12)continue;
   if(Entry(b,point+Z*.018,Z*12)<1)return true;
  }
  return false;
 }
 V Wind{get{return new V(sky.windX,sky.windY,sky.windZ);}}
 void WeatherTick(){
  if(flightClock>=nextRoof||flightClock<nextRoof-.2||(roofPoint-pos).Len>.22){
   roofPoint=pos;nextRoof=flightClock+.12;roof=UnderCover(pos);
  }
  sky.Update(flightClock,hourOffset,pos.x,pos.y,roof);LeanPines();
  if(lastRegion!=sky.region||sky.front<.025)stormWarn=false;
  if(!stormWarn&&sky.front>.08){
   stormWarn=true;
   if(messageTime<=0)ShowNote((sky.region==0?"Thunderstorm":sky.region==1?"Blizzard":"Sandstorm")+(roof?"  /  Sheltered":"  /  Seek cover"),3);
  }else if(lastRegion==sky.region&&sky.front>.2&&roof&&!wasCovered&&messageTime<=0)ShowNote("Sheltered",1.3);
  wasCovered=roof;lastRegion=sky.region;
 }
 bool wasCovered;
 double NatureTime,Grain;
 double WeatherSound(){
  staticSeed=unchecked(1664525*staticSeed+1013904223);
  double noise=(staticSeed>>8)/8388608.0-1;
  windSound+=(noise-windSound)*(sky.region==0?.31:.065);
  bass+=(windSound-bass)*.016;
  // 24 kHz environmental bed. Filtered hiss, individual drops and grains, distant calls.
  NatureTime+=1.0/24000;
  double dusk=1-sky.daylight,open=sky.sheltered?.22:1;
  double breeze=windSound*(56+26*Math.Sin(NatureTime*1.67));
  double phase=NatureTime-6.8*Math.Floor(NatureTime/6.8);
  double trill=Math.Sin(26400*NatureTime)*Math.Max(0,Math.Sin(148*NatureTime))*Math.Max(0,Math.Sin(4.1*NatureTime));
  double call=phase<1.3?Math.Sin(2380*NatureTime+12*Math.Sin(phase*6))*Math.Pow(Math.Sin(phase*7.25),4):0;
  double wild=dusk*(trill*136+call*143);
  if(noise>.996)Grain=1;
  Grain*=sky.region==0?.978:.87;
  double gust=1+.32*Math.Sin(NatureTime*2.3)+.16*Math.Sin(NatureTime*.57);
  double storm=sky.region==0?windSound*1270+Grain*noise*2400:
   sky.region==1?bass*6400+windSound*1320+Math.Sin(NatureTime*1330+22*Math.Sin(NatureTime*1.4))*103:
   windSound*2230+noise*Grain*3520;
  return open*(breeze+wild*(1-sky.front))+storm*gust*(sky.front*(sky.sheltered?.36:1.09))+bass*sky.rumble*25400;
 }
 void Celestial(V side,V above){
  double sign=sky.altitude<0?-1:1;
  V center=pos+new V(sky.sunX,sky.sunY,sky.altitude)*(sign*25);
  if(sign<0)return;
  for(int i=0;i<48;i++){
   ColorOf(0xfffada,1);Tri(center,center+side*Math.Cos(i*Pi/24)+above*Math.Sin(i*Pi/24),center+side*Math.Cos((i+1)*Pi/24)+above*Math.Sin((i+1)*Pi/24));
  }
 }
 void Stars(V side,V above){
  if(sky.altitude>=0)return;
  double alpha=Math.Min(1,-sky.altitude*5)*(1-sky.front);
  for(int i=0;i<640;i++){
   double a=i*2.4,z=.08+.92*i/640,r=Math.Sqrt(1-z*z);
   V p=pos+new V(Math.Cos(a)*r,Math.Sin(a)*r,z)*230;
   ColorOf(0xe7faff,1,alpha*(.74+.25*Math.Sin(flightClock+i)));Tri(p-side*.22,p+side*.22,p+above*.47);
  }
  V moon=pos-new V(sky.sunX,sky.sunY,sky.altitude)*220;
  Glow(moon,side,above,23,0x8caaff,.38*alpha);
  for(int i=0;i<48;i++){
   ColorOf(0xddefff,1,alpha);Tri(moon,moon+side*(7*Math.Cos(i*Pi/24))+above*(7*Math.Sin(i*Pi/24)),moon+side*(7*Math.Cos((i+1)*Pi/24))+above*(7*Math.Sin((i+1)*Pi/24)));
  }
 }
 // One-metre buckets keep particle cover checks local, including at a doorway.
 const int WeatherWidth=28;
 readonly List<Body>[] coverCells=new List<Body>[WeatherWidth*WeatherWidth];
 int coverX,coverY;
 void PrepareCover(V center){
  int x=(int)Math.Floor(center.x)-14,y=(int)Math.Floor(center.y)-14;
  if(coverCells[0]!=null&&x==coverX&&y==coverY)return;
  coverX=x;coverY=y;
  for(int i=0;i<coverCells.Length;i++){
   if(coverCells[i]==null)coverCells[i]=new List<Body>();else coverCells[i].Clear();
  }
  foreach(var b in shelters){
   int left=Math.Max(0,(int)Math.Floor(b.p.x-b.bounds.x)-x),right=Math.Min(WeatherWidth-1,(int)Math.Floor(b.p.x+b.bounds.x)-x);
   if(left>right)continue;
   int bottom=Math.Max(0,(int)Math.Floor(b.p.y-b.bounds.y)-y),top=Math.Min(WeatherWidth-1,(int)Math.Floor(b.p.y+b.bounds.y)-y);
   for(int j=bottom;j<=top;j++)for(int k=left;k<=right;k++)coverCells[j*WeatherWidth+k].Add(b);
  }
 }
 bool Dry(V p){
  int x=(int)Math.Floor(p.x)-coverX,y=(int)Math.Floor(p.y)-coverY;
  return x>=0&&y>=0&&x<WeatherWidth&&y<WeatherWidth&&Blocked(p,coverCells[y*WeatherWidth+x]);
 }
 static double WrapSky(double x){return x-8*Math.Floor(x/8+.5);}
 void Precipitation(V side,V above){
  if(sky.front<=.005)return;
  PrepareCover(pos);
  bool rain=sky.region==0,snow=sky.region==1;
  V fallSpeed=rain?new V(sky.rainX,sky.rainY,-10):new V(snow?2.3:4.4,1,snow?-1.3:-.37);
  double t=flightClock;
  V drift=rain?new V(sky.driftX,sky.driftY,-10*t):fallSpeed*t+new V(Math.Sin(.71*t)*1.2,Math.Cos(t*.9),0);
  V view=Aim;
  int near=(int)(1900*sky.front);
  for(int i=0;i<near+(int)(2600*sky.front);i++){
   bool far=i>=near;
   double span=far?3:1;
   int j=far?i-near+2000:i;
   V q=new V(WrapSky((j*17.719+drift.x-pos.x)/span),WrapSky((j*23.4073+drift.y-pos.y)/span),WrapSky(j*61.113+drift.z-pos.z));
   q.x*=span;q.y*=span;
   if(q.Dot(view)<.11)continue;
   double dist=Math.Max(Math.Abs(q.x),Math.Abs(q.y));
   double fade=far?Math.Min(1,Math.Min(dist-3,12-dist)):Math.Min(1,4-dist);
   if(fade<=0)continue;
   V p=pos+q;
   if(snow)p+=side*(.064*Math.Sin(t*3+i));
   V end=p+fallSpeed*(rain?.018:.013);
   if(Dry(p)||(!snow&&Dry(end)))continue;
   double a=sky.front*fade*Math.Min(1,q.Len*.85);
   if(rain){
    // Keep distant rain legible through small openings.
    V width=side*Math.Max(.002,.00165*q.Len);
    ColorOf(0xc8edff,1,.68*a);Tri(p-width,p+width,end+width*.45);
    Tri(p-width,end+width*.45,end-width*.45);
   }else if(snow){
    ColorOf(0xf4ffff,1,.92*a);
    Tri(p-side*.011,p+above*.016,p+side*.011);Tri(p-side*.011,p-above*.012,p+side*.011);
   }else{
    ColorOf(0xffcb73,1,.65*a);Tri(p-above*.009,p+above*.009,end);
    if(i%5==0)Glow(p,side,above,.93,0xf6af54,.26*a);
   }
  }
 }
 void SkyPass(int w,int h,V side,V above){
  glDepthMask(0);glDisable(2929);
  glMatrixMode(5889);glPushMatrix();glLoadIdentity();glOrtho(0,w,h,0,-1,1);
  glMatrixMode(5888);glPushMatrix();glLoadIdentity();
  double night=1-sky.daylight,dim=sky.front*.31;
  glBlendFunc(0,768);glBegin(4);
  double r=(1-.79*night)*(1-dim),g=(1-.67*night)*(1-dim),b=(1-.43*night)*(1-dim);
  glColor4d(r,g,b,1);Tri(new V(),new V(w,0,0),new V(w,h,0));Tri(new V(),new V(w,h,0),new V(0,h,0));
  glEnd();glBlendFunc(770,771);glBegin(4);
  if(sky.strength>0)Rect(0,0,w,h,sky.region==0?0x324863:sky.region==1?0xc2e3f8:0xd59544,sky.strength*(sky.region==0?.27:.43));
  if(sky.flash>.01){
   Rect(0,0,w,h,0xd4dbff,sky.flash*(roof?.08:.32));
   if(!roof){
    V p=new V(w*.67,0,0);
    for(int j=1;j<=10;j++){
     V q=p+new V(Math.Sin(j*43)*w*.035-h*.012,h*.039,0);
     ColorOf(0xf1eeff,1,sky.flash);Tri(p-sideScreen*2,p+sideScreen*2,q);p=q;
    }
   }
  }
  glEnd();glPopMatrix();glMatrixMode(5889);glPopMatrix();glMatrixMode(5888);glEnable(2929);
  glBegin(4);Stars(side,above);Precipitation(side,above);glEnd();
  if(heat&&deprivation>0)Desaturate(w,h);
  glDepthMask(1);
 }
 static readonly V sideScreen=new V(1,0,0);
 void WeatherTest(){
  WeatherModel m=new WeatherModel();
  m.Update(0,1080,0,0,false);Check(m.daylight==1&&m.altitude>.99,"noon");
  m.Update(2160,1080,0,0,false);Check(m.clock==12,"full orbit");
  m.Update(0,0,0,0,false);Check(m.daylight==0&&m.altitude<-.99,"midnight");
  for(int i=0;i<3;i++){
   double y=i==0?0:i==1?-150:-301;
   m.Update(96,620,1,y,false);
   Check(m.region==i&&m.strength>.8&&m.govern<1&&Math.Abs(m.windX)+Math.Abs(m.windY)>.2,"storm "+i);
   Check(i==2?m.Ambient(81)>125:m.Ambient(60)<50,"temperature "+i);
   double wx=m.windX,wy=m.windY;
   m.Update(96,620,1,y,true);Check(m.rainX==wx&&m.rainY==wy,"exterior wind under shelter");Check(m.strength==0&&m.windX==0&&m.windY==0&&m.Ambient(60)==74,"shelter "+i);
   m.Update(220,620,1,y,false);Check(m.front==0,"clear "+i);
  }
  Check(UnderCover(new V(13,0,1))&&!UnderCover(new V(24,-302,3)),"cabin vs open sky");
  Check(UnderCover(new V(6,-150,30))&&UnderCover(new V(36,-302,3)),"biome overhangs");
  foreach(V center in new[]{new V(13,0,1),new V(6,-150,30),new V(36,-302,3)}){
   PrepareCover(center);Check(Dry(center),"dry interior");
   int outside=0;
   for(int j=-10;j<=10;j+=2)for(int k=-10;k<=10;k+=2){
    V spot=center+new V(j,k,0);
    Check(Dry(spot)==UnderCover(spot),"particle roof lookup");
    if(!Dry(spot))outside++;
   }
   Check(outside>0,"visible exterior weather");
  }
  Console.WriteLine("Day/night, weather regions, wind and shelter passed");
 }
 void RecessTest(){
  var herd=habitat.animals;
  var deer=Array.Find(herd,a=>a.kind=="deer");
  var owl=Array.Find(herd,a=>a.kind=="owl");
  var hawk=Array.Find(herd,a=>a.kind=="hawk");
  var lizard=Array.Find(herd,a=>a.kind=="lizard");
  Check(Array.TrueForAll(herd,a=>a.vision>0&&a.ears>0&&a.axis.Len>.99),"sensory coverage");
  Check(deer.split+deer.angle>2.7&&hawk.angle<.6&&hawk.split==0,"peripheral vs front");
  habitat.Conditions(owl,0,0,550);habitat.Conditions(lizard,0,0,550);
  Check(!owl.asleep&&lizard.asleep&&owl.visual>lizard.visual,"night shifts");
  double ears=owl.audio,sight=owl.visual;
  habitat.Conditions(owl,0,1,550);
  Check(owl.retreat&&owl.audio<ears*.35&&owl.visual<sight*.5,"storm masks");
  habitat.Observe(deer,1,500,.6,.6);Check(deer.panic>500,"alarm");
  habitat.Observe(deer,2,503,0,0);Check(deer.notice==0,"lost pursuit");
  FamilyTest();
  Check(UnderCover(new V(58,5,1))&&!UnderCover(new V(58,-6,1)),"school roof");
  int offshore=0;
  foreach(var a in herd)if(a.kind=="whale"||a.kind=="dolphin"||a.kind=="shark"||a.kind=="octopus"||a.kind=="squid"){
   offshore++;double top=-10;
   for(int j=0;j<220;j++){
    V point=motions[a.id].At(j*.25).Apply(a.eye);
    Check(point.y>105&&point.Len<159,"within surf boundary");
    top=Math.Max(top,point.z);
   }
   Check(top>0,"surfaces "+a.kind);
  }
  Check(offshore==14,"ocean population");
  quietScore=true;silence=false;LoadScore();
  sky.Update(96,620,0,0,false);MixBlock(true);
  Check(Array.Exists(pcm,x=>Math.Abs((int)x)>110),"rain independent of score");
  sky.Update(96,620,0,0,true);MixBlock(true);
  Check(Array.Exists(pcm,x=>Math.Abs((int)x)>40),"muffled storm under cover");
  silence=true;MixBlock(true);Check(Array.TrueForAll(pcm,x=>x==0),"ambient mute");
  for(int h=400;h<=2160;h+=40)Check(PromptTop(h)>h*.82&&PromptTop(h)+53<h,"lower prompt safe area");
  Console.WriteLine("Recess, rain, nocturnal senses, school shelter, offshore routes, audio and HUD passed");
 }
 void SchoolPhotos(){
  gallery=true;zoom=0;fov.Value=80;senses=cones=heat=false;
  Action<string> shot=n=>{Draw();File.Copy("capture0-80.png",n+".png",true);};
  flightClock=0;PeopleTick(0,true);Animate();WeatherTick();
  pos=new V(11,114.9,2.1);heading=new V(-.14,1,0).Unit;pitch=-.12;shot("Pod");
  pos=new V(-6,125,3.1);heading=new V(.68,1,0).Unit;pitch=-.16;shot("Whale");
  pos=new V(-14.9,107.2,1.2);heading=new V(.7,1,0).Unit;pitch=-.42;shot("Reef");
  pos=new V(11,108.3,1.15);heading=new V(0,1,0);pitch=-.33;shot("Squid");
  pos=new V(-25,115,1.44);heading=new V(1,1,0).Unit;pitch=-.2;shot("Fin");
  flightClock=4;PeopleTick(4,true);Animate();WeatherTick();
  pos=new V(37,2,3.7);heading=new V(1,.28,0).Unit;pitch=-.045;shot("School");
  pos=new V(52,-18,5.55);heading=new V(.43,1,0).Unit;pitch=-.298;shot("Recess");
  pos=new V(55.8,6.4,1.48);heading=new V(.84,-.54,0).Unit;pitch=-.09;shot("Classroom");
  pos=new V(-61,-27,2.1);heading=new V(.63,.82,0).Unit;pitch=-.15;heat=senses=cones=true;shot("Watch");
 }
 void BreezeTest(){
  ClientSize=new System.Drawing.Size(1280,720);fov.Value=83;Init();Reset();
  heat=true;Check(TimeRate==.75,"sensory default");senseTime.Value=0;Check(TimeRate==1,"normal");
  senseTime.Value=50;Check(TimeRate==.5,"half time");slow=1;Check(TimeRate==.16,"skeeter priority");
  slow=0;heat=false;senseTime.Value=25;Check(TimeRate==1,"sensory off");
  var m=new WeatherModel();
  foreach(int pct in new[]{0,25,50,100}){
   m.rainFrequency=pct;int storms=0;bool wet=false;
   for(int tick=0;tick<2390;tick++){m.Update(tick,1080,0,0,false);if(!wet&&m.front>0)storms++;wet=m.front>0;}
   Check(storms==(pct==0?0:pct==25?3:pct==50?5:10),"rain schedule "+pct);
   m.Update(96,1080,0,-160,false);Check(m.front>.8,"snow unchanged");
  }
  m.rainFrequency=50;
  m.Update(12,1080,0,0,false);Check(m.front==0&&m.breezeY>.5&&m.windY==0,"fair breeze");
  m.Update(96,1080,0,0,true);Check(m.breezeX==m.rainX&&m.breezeY==m.rainY,"storm aligned");
  Action<string> shot=n=>{Draw();Check(glGetError()==0,n);File.Copy("capture"+zoom+"-83.png",n+".png",true);};
  pos=new V(-13,-5.9,.48);heading=new V(1,.35,0).Unit;pitch=-.09;
  for(int j=0;j<2;j++){
   flightClock=1+j*.75;WeatherTick();Animate();
   for(int i=1;i<=8;i++){
    V d=motions[i].current.delta;
    Check(d.x*sky.breezeX+d.y*sky.breezeY>0,"downwind tree");
   }
   var flower=motions.Find(motion=>motion!=null&&motion.flower);
   Check(flower.parts.Count==10&&(flower.current.Apply(flower.pivot)-flower.pivot).Len<1e-8,"flower anchored");
   shot("Wind"+j);
  }
  Reset();energy=.5;pos=new V(10.64,-.17,4.307);pitch=-1.5;Jump();
  for(int i=0;i<175;i++)Step(.002);
  space=armed=false;zoom=3;boom=stops[zoom];Step(.002);
  Check(canPierce,"third person target");shot("Ready");
  clicked=true;
  for(int i=0;i<85;i++){Step(.002);if(i==36)shot("Strike");}
  Check(feeding&&probe==1&&ProbeTip(probe).z< -12,"third person insertion");shot("Latch");
  clicked=true;for(int i=0;i<100;i++)Step(.002);
  Check(!feeding&&probe==0,"withdrawal");
  Console.WriteLine("Directional wind and third person insertion, latch and release passed");
 }
 void WeatherPhotos(){
  gallery=true;zoom=0;fov.Value=82;heat=false;senses=cones=false;
  Action<string> shot=n=>{Draw();File.Copy("capture0-82.png",n+".png",true);};
  pos=new V(-13,-5.9,1.36);heading=new V(1,.35,0).Unit;pitch=-.12;
  flightClock=0;sky.Update(0,1080,0,0,false);shot("Noon");deprivation=0;
  heat=true;shot("Zero");deprivation=50;shot("Half");deprivation=100;shot("Gray");senses=cones=true;shot("SenseGray");
  heat=false;deprivation=0;sky.Update(0,0,0,0,false);shot("Moonlight");
  flightClock=101.61;sky.Update(flightClock,1000,0,0,false);shot("Thunder");
  flightClock=96;divideStop=0;VisitDivide();sky.Update(flightClock,620,pos.x,pos.y,false);shot("Snow");
  divideStop=3;VisitDivide();sky.Update(flightClock,620,pos.x,pos.y,false);shot("Dust");
  for(int i=0;i<3;i++){
   pos=new[]{new V(13,0,1),new V(6,-150,30),new V(36,-302,3)}[i];
   heading=new V(-1,0,0);pitch=-.05;
   WeatherTick();Check(roof&&sky.front>.8&&sky.strength==0,"shelter photo");
   shot("Shelter"+i);
  }
 }
}
