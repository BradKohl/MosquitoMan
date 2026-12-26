using System;
using System.IO;
partial class Flight {
 // Coarse silhouettes persist across all tiers. Additional layers contain only visual detail.
 int shoreTier=1;
 readonly System.Collections.Generic.List<Body> pines=new System.Collections.Generic.List<Body>();
 V pineLean;
 void LoadPines(){
  foreach(string row in File.ReadLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","shore.csv"))){
   if(!row.StartsWith("0,"))continue;
   var t=row.Split(',');if(t[2]!="3")continue;
   double lo=double.Parse(t[5]),hi=double.Parse(t[8]),w=2*double.Parse(t[9]);
   Body b=new Body((t[1]=="423d30"?"wood":"crown")+","+t[1]+","+t[3]+","+t[4]+","+(lo+hi)*.5+","+w+","+w+","+(hi-lo)+(t[1]=="423d30"?",0,0,1":""));
   b.h.z=(hi-lo)*.5; // The hull uses the actual end caps, without cylinder broad-phase padding.
   b.pine=b.macroProxy=true;b.rest=b.p;b.topRadius=double.Parse(t[10]);
   b.bounds=b.h+new V(.07,.07,0);pines.Add(b);yard.Add(b);
  }
 }
 void LeanPines(){
  V tilt=new V(sky.breezeX,sky.breezeY,0)*(.008*(1+.28*Math.Sin(2.35*flightClock)+.14*Math.Sin(4.1*flightClock)));
  if(riding!=null&&riding.pine&&!air&&!fall)pos+=(tilt-pineLean)*pos.z;
  pineLean=tilt;
  foreach(var pine in pines){pine.lean=tilt;pine.p=pine.rest+tilt*pine.rest.z;}
 }
 void PineTest(){
  Reset();WeatherTick();
  Check(pines.Count>1000&&pines.Count%11==0,"all conifers");
  V n;
  foreach(var b in pines){
   Check(b.Gap(b.p,out n)<0&&b.Gap(b.p+new V(b.h.x+.08,0,0),out n)>.04,"pine hull");
  }
  foreach(string kind in new[]{"wood","crown"}){
   var b=pines.Find(o=>{
    if(o.kind!=kind||o.rest.z<2)return false;
    V p=o.p+(Z+o.lean)*(o.h.z*(kind=="wood"?-.82:-.62))+new V(o.h.x*(kind=="wood"?.94:.81)+.04,0,0);
    return !yard.Exists(item=>item!=o&&(item.p-p).Len<item.bounds.Len+.25&&item.Gap(p,out n)<.2);
   });
   double u=kind=="wood"?.09:.19;
   double r=b.h.x+(b.topRadius-b.h.x)*u;
   V axisPoint=b.p+(Z+b.lean)*(b.h.z*(2*u-1));
   Reset();pos=axisPoint+new V(r+.013,0,0);air=true;vel=new V(-5,0,0);guardTime=0;
   Step(.001);Check(health>.98&&health<.9999&&b.Gap(pos,out n)>=R-.0002,"pine impact "+kind);
   Reset();pos=axisPoint+new V(r+.09,0,0);air=true;vel=new V(-16,0,0);guardTime=1;
   for(int tick=0;tick<14;tick++)Step(.0007);
   Check(b.Gap(pos,out n)>=R-.0002&&pos.x>axisPoint.x,"boost blocked "+kind);
   Reset();pos=axisPoint+new V(r+.078,0,0);air=false;fall=space=armed=true;grace=0;
   Step(.001);Check(!fall&&riding==b,"pine landing "+kind+" "+(riding==null?"none":riding.kind)+" "+fall);
  }
  Reset();Console.WriteLine("Impact and landing passed for "+(pines.Count/11)+" tapered pine trees");
 }
 void FireGlow(V s,V u){
  V center=new V(11,-2.97,.96);
  if((pos-center).Len>8)return;
  double light=.86+.08*Math.Sin(flightClock*16)+.055*Math.Sin(flightClock*25);
  for(int i=0;i<40;i++){
   double a=i*Pi/20,b=a+Pi/20;
   ColorOf(0xffac27,1,.35*light);P(center);ColorOf(0xff6b1b,1,0);
   P(center+s*(1.28*Math.Cos(a))+u*(1.57*Math.Sin(a)));P(center+s*(1.28*Math.Cos(b))+u*(1.57*Math.Sin(b)));
   V p=new V(11,-2.72,.17);
   ColorOf(0xffaf37,1,.38*light);P(p);ColorOf(0xff7614,1,0);
   P(p+new V(1.54*Math.Cos(a),2.3*Math.Sin(a),0));P(p+new V(1.54*Math.Cos(b),2.3*Math.Sin(b),0));
  }
 }
 void CabinTest(){
  Action<V,V,string> route=(a,b,label)=>{
   for(int i=0;i<=80;i++){
    V p=a+(b-a)*(i/80.0);
    foreach(var o in yard){
     if(o.kind=="detail"||o.kind=="plume")continue;
     V d=p-o.p;
     if(Math.Abs(d.x)>o.h.x+.03||Math.Abs(d.y)>o.h.y+.03||Math.Abs(d.z)>o.h.z+.03)continue;
     V n;if(o.Gap(p,out n)<.012)throw new Exception(label+" "+o.kind+" "+o.color.ToString("X")+" "+p.x+" "+p.y+" "+p.z);
    }
   }
  };
  route(new V(7,-2.55,1.6),new V(19,-2.55,1.6),"open door corridor");
  route(new V(7,6.5,1.85),new V(14,6.5,1.85),"garage entrance");
  route(new V(9.2,3,1.93),new V(13,3,4.87),"stairs");
  route(new V(7,0,5.07),new V(9,0,5.07),"master window");
  route(new V(16.9,0,5.07),new V(19,0,5.07),"nursery window");
  Check(life.Exists(x=>x.kind=="infant")&&life.Exists(x=>x.kind=="awake"&&x.core.x>8&&x.core.x<14),"residents");
 }
 void PondTour(){
  cruiseInput=0;
  Lift();feeding=fall=false;riding=feet=null;vel=new V();pos=new V(-15.99,-1,.50);
  normal=up=Z;heading=new V(1,0,0);pitch=-.055;UpdateNearby();
 }
 void WildlifeTest(){
  Reset();flightClock=0;Animate();
  var dog=life.Find(c=>c.kind=="dog");var cat=life.Find(c=>c.kind=="cat");
  var body=motions[dog.track].parts[0];
  Check(life.FindAll(c=>c.kind=="dog"&&c.track>0).Count==8&&life.FindAll(c=>c.kind=="cat"&&c.track>0).Count==4,"all pets animated");
  pos=body.p+Z*(body.h.z+R);riding=body;air=fall=false;
  flightClock=30;Animate();
  Check((pos-new V(-37,25,.58)).Len<.1&&(pos-body.p).Len<.2,"dog carries rider to camp");
  var kitty=motions[cat.track];
  Check(kitty.At(15.6).Apply(cat.core).z>2&&Math.Abs(kitty.At(32).bank)>2.7&&kitty.At(2).Apply(cat.core).z<.31,"leap roll nap");
  Reset();flightClock=0;Animate();var skink=yard.Find(b=>b.kind=="skink");
  pos=skink.p+new V(0,.38,0);Animate();flightClock=.28;Animate();
  Check(skink.p.z-skink.rest.z>.8,"skink bolts");
  var jaw=yard.Find(b=>b.kind=="glider");
  flightClock=2.82;Animate();Check(jaw.p.z>2.12,"glider jump");
  pos=jaw.p+new V(0,.48,0);Predict(.01);Check(slow==0,"no early glide warning");
  pos=jaw.p+new V(0,.25,0);Predict(.01);Check(health>0&&slow>0,"glide warning");
  pos=jaw.p;Predict(.01);Check(health==0,"glider catch");Reset();
 }

 void CompileShore(){
  string[] rows=File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","shore.csv"));
  for(int level=0;level<7;level++){
   glNewList(palette+500+level,4864);glBegin(4);
   foreach(string row in rows){
    if(row[0]-'0'!=(level==3?0:level>3?level-4:level))continue;
    string[] v=row.Split(',');int kind=int.Parse(v[2]);if((kind==3)!=(level==3))continue;
    int color=Convert.ToInt32(v[1],16);
    bool ripple=color==0xffefbd||color==0x81c8ca||color==0x357d87;
    if(ripple!=(level>3))continue;
    V a=new V(double.Parse(v[3]),double.Parse(v[4]),double.Parse(v[5])),b=new V(double.Parse(v[6]),double.Parse(v[7]),double.Parse(v[8]));
    double r=double.Parse(v[9]),q=double.Parse(v[10]);
    V d=(b-a).Unit,x=d.Cross(Math.Abs(d.z)<.96?Z:new V(1,0,0)).Unit,y=d.Cross(x);
    double patch=.94+.11*Math.Sin(a.x*4+a.y*2)+.07*Math.Cos(a.y*8-a.x*2);
    if(kind==1||kind==2){
     double l=kind==1?.47:.94;
     ColorOf(color,l*patch);P(a-x*r);P(a+x*r);ColorOf(color,patch*(l+.47));P(b-x*q);
     P(b-x*q);P(b+x*q);ColorOf(color,l*patch);P(a+x*r);
     if(kind==1){
      V shadow=a+new V(-2.1,1,0)*b.z;
      ColorOf(0x30432b,.86);P(a-x*r);P(a+x*r);ColorOf(0x6c843a,1);P(shadow);
     }
     continue;
    }
    int sides=kind==3?17:8;
    for(int j=0;j<sides;j++){
     double t=2*Pi*j/sides,u=t+2*Pi/sides;
     V m=x*Math.Cos(t)+y*Math.Sin(t),n=x*Math.Cos(u)+y*Math.Sin(u);
     double light=(.85+.31*m.x-.15*m.y+.16*m.z)*patch;
     if(kind==3)light*=.81+.21*Math.Sin(48*t+a.x);
     ColorOf(color,light*.72);P(a+m*r);P(a+n*r);ColorOf(color,light*1.28);P(b+m*q);
     if(q>0){P(b+m*q);P(b+n*q);ColorOf(color,light*.72);P(a+n*r);ColorOf(color,light*1.24);Tri(b,b+n*q,b+m*q);}
    }
   }
   glEnd();glEndList();
  }
 }
 readonly double[] shear={1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1};
 void Reeds(int list,double stiffness){
  double t=flightClock;
  if(worldActive){
   set4(windLoc,(float)sky.breezeX,(float)sky.breezeY,(float)t,(float)stiffness);
   glCallList(list);set4(windLoc,0,0,0,0);
  }else{
   double amount=stiffness*(1+.28*Math.Sin(2.35*t)+.14*Math.Sin(4.1*t));
   shear[8]=sky.breezeX*amount;shear[9]=sky.breezeY*amount;
   glPushMatrix();glMultMatrixd(shear);glCallList(list);glPopMatrix();
  }
 }
 void Shore(){
  glCallList(541);glCallList(543);
  Reeds(540,.128);Reeds(542,.17);shear[8]=pineLean.x;shear[9]=pineLean.y;glPushMatrix();glMultMatrixd(shear);glCallList(503);glPopMatrix();
  double distance=(pos-new V(-13,-1,.35)).Len;
  if(distance>30)return;
  if(slow>0)shoreTier=2;
  else if(vel.Len>5.6)shoreTier=0;
  else if(vel.Len<4.8||shoreTier==2)shoreTier=1;
  Reeds(500,.14);glCallList(504);
  if(shoreTier>0&&distance<15){Reeds(501,.14);glCallList(505);}
  if(shoreTier>1&&distance<9){Reeds(502,.14);glCallList(506);}
 }
}
