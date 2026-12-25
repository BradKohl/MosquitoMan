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
  foreach(var b in shelters){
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
  sky.Update(flightClock,hourOffset,pos.x,pos.y,roof);
  if(lastRegion!=sky.region||sky.front<.025)stormWarn=false;
  if(!stormWarn&&sky.front>.08){
   stormWarn=true;
   if(messageTime<=0)ShowNote((sky.region==0?"Thunderstorm":sky.region==1?"Blizzard":"Sandstorm")+(roof?"  /  Sheltered":"  /  Seek cover"),3);
  }else if(lastRegion==sky.region&&sky.front>.2&&roof&&!wasCovered&&messageTime<=0)ShowNote("Sheltered",1.3);
  wasCovered=roof;lastRegion=sky.region;
 }
 bool wasCovered;
 double WeatherSound(){
  staticSeed=unchecked(1664525*staticSeed+1013904223);
  double noise=(staticSeed>>8)/8388608.0-1;
  windSound+=(noise-windSound)*(sky.region==0?.31:.065);
  bass+=(windSound-bass)*.016;
  return windSound*(sky.strength*1570+sky.front*110)+bass*sky.rumble*25400;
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
 static double WrapSky(double x){return x-8*Math.Floor(x/8+.5);}
 void Precipitation(V side,V above){
  if(sky.strength<=.005)return;
  bool rain=sky.region==0,snow=sky.region==1;
  V fallSpeed=new V(rain?1.9:snow?2.3:4.4,1,rain?-10:snow?-1.3:-.37);
  double t=flightClock;
  V drift=fallSpeed*t+new V(Math.Sin(.71*t)*1.2,Math.Cos(t*.9),0);
  for(int i=0;i<1900*sky.strength;i++){
   V q=new V(WrapSky(i*17.719+drift.x-pos.x),WrapSky(i*23.4073+drift.y-pos.y),WrapSky(i*61.113+drift.z-pos.z));
   if(q.Dot(Aim)<.11)continue;
   V p=pos+q;double a=sky.strength*Math.Min(1,q.Len*.85);
   if(rain){
    ColorOf(0xc8edff,1,.56*a);Tri(p-side*.002,p+side*.002,p+fallSpeed*.018);
   }else if(snow){
    p+=side*(.064*Math.Sin(t*3+i));ColorOf(0xf4ffff,1,.92*a);
    Tri(p-side*.011,p+above*.016,p+side*.011);Tri(p-side*.011,p-above*.012,p+side*.011);
   }else{
    ColorOf(0xffcb73,1,.65*a);Tri(p-above*.003,p+above*.003,p+fallSpeed*.013);
    if(i%11==0)Glow(p,side,above,.54,0xf6af54,.18*a);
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
   m.Update(96,620,1,y,true);Check(m.strength==0&&m.windX==0&&m.windY==0&&m.Ambient(60)==74,"shelter "+i);
   m.Update(220,620,1,y,false);Check(m.front==0,"clear "+i);
  }
  Check(UnderCover(new V(13,0,1))&&!UnderCover(new V(24,-302,3)),"cabin vs open sky");
  Check(UnderCover(new V(6,-150,30))&&UnderCover(new V(36,-302,3)),"biome overhangs");
  Console.WriteLine("Day/night, weather regions, wind and shelter passed");
 }
 void WeatherPhotos(){
  gallery=true;zoom=0;fov.Value=82;heat=false;senses=cones=false;
  Action<string> shot=n=>{Draw();File.Copy("capture0-82.png",n+".png",true);};
  pos=new V(-13,-5.9,1.36);heading=new V(1,.35,0).Unit;pitch=-.12;
  flightClock=0;sky.Update(0,1080,0,0,false);shot("Noon");
  heat=true;shot("Zero");deprivation=50;shot("Half");deprivation=100;shot("Gray");senses=cones=true;shot("SenseGray");
  heat=false;deprivation=0;sky.Update(0,0,0,0,false);shot("Moonlight");
  flightClock=101.61;sky.Update(flightClock,1000,0,0,false);shot("Thunder");
  flightClock=96;divideStop=0;VisitDivide();sky.Update(flightClock,620,pos.x,pos.y,false);shot("Snow");
  divideStop=3;VisitDivide();sky.Update(flightClock,620,pos.x,pos.y,false);shot("Dust");
 }
}
