using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
partial class Flight {
 [DllImport("opengl32")]static extern void glDepthMask(byte enabled);
 class Creature {
  public Trail trail=new Trail();
  public Person person;public int track;public string kind;
  public V eye,nose,core,end;
  public bool flyingBird;
  public double radius,phase,suspicion,sleep,immune,memory;
  public Creature(string row,int index){
   string[] t=row.Split(',');kind=t[0];track=(int)double.Parse(t[14]);phase=index*2.399;
   Func<int,V> v=i=>new V(double.Parse(t[i]),double.Parse(t[i+1]),double.Parse(t[i+2]));
   eye=v(1);nose=v(4);core=v(7);radius=double.Parse(t[10]);end=v(11);
  }
  public V Look(double t){
   if(person!=null&&!person.prone)return person.face.Rotate(new V(-.97,0,-.244)).Unit;
   double az=.47*Math.Sin(t*.85+phase),el=-.25+.12*Math.Sin(t*.62+phase);
   return new V(-Math.Cos(az)*Math.Cos(el),Math.Sin(az)*Math.Cos(el),Math.Sin(el));
  }
 }
 List<Creature> life=new List<Creature>();
 bool cones=true,senses=true;
 V swatSource;
 double kick;
 const double half=.64;
 double humanSight{get{return 3.6*(.38+.62*sky.daylight)*(1-.55*sky.front);}}
 double humanEar{get{return 2.4*(1-.71*sky.front);}}
 void AnimalSenses(double dt,bool draw){
  foreach(var a in habitat.animals){
   if(flightClock<a.hide||a.kind=="honey"||(draw&&a.group==1&&a.kind!="worm"))continue;
   Pose pose=motions[a.id].current;
   V origin=pose.Apply(a.eye),forward=pose.Rotate(a.axis).Unit,side=Z.Cross(forward).Unit;
   V ray=pos-origin;double distance=ray.Len;
   if(distance>Math.Max(a.visual,a.audio)+(draw?3:0)){
    if(!draw&&a.notice>0)habitat.Observe(a,dt,flightClock,0,0);
    continue;
   }
   bool seen=false,heard=false;
   for(int channel=0;channel<2;channel++){
    bool ear=channel==1;
    double angle=ear?1.22:a.angle,length=ear?a.audio:a.visual,split=ear?1.36:a.split;
    if(length<=0)continue;
    for(int sign=-1;sign<=1;sign+=2){
     V axis=forward*Math.Cos(split)+side*(sign*Math.Sin(split));
     if(distance<length&&ray.Unit.Dot(axis)>Math.Cos(angle)){if(ear)heard=true;else seen=true;}
     if(draw){
      int tint=ear?0x36aaff:a.notice>.55?0xff5240:0xffce61;
      V u=Z.Cross(axis).Unit,v=axis.Cross(u),prev=new V();
      glBegin(1);
      for(int j=0;j<=20;j++){
       double f=j*Pi/10;
       V edge=origin+(axis*Math.Cos(angle)+(u*Math.Cos(f)+v*Math.Sin(f))*Math.Sin(angle))*length;
       if(j>0){ColorOf(tint,1,.56+.35*a.notice);P(prev);P(edge);}
       if(j%4==0){ColorOf(tint,1,.53);P(origin);P(edge);}
       prev=edge;
      }
      glEnd();
      glBegin(4);ColorOf(tint,1,.032+.03*a.notice);
      for(int j=0;j<=20;j++){
       double f=j*Pi/10;
       V edge=origin+(axis*Math.Cos(angle)+(u*Math.Cos(f)+v*Math.Sin(f))*Math.Sin(angle))*length;
       if(j>0)Tri(origin,prev,edge);
       prev=edge;
      }
      glEnd();
     }
     if(split==0)break;
    }
   }
   if(draw)continue;
   bool blocked=false;
   if(seen||heard)foreach(var b in nearby){
    if(b.track>=a.id&&b.track<a.id+a.count||b.kind=="web"||b.kind=="bird")continue;
    if(Entry(b,origin,ray)<.999){blocked=true;break;}
   }
   double noise=dodge>0?1.9:air?(K(System.Windows.Forms.Keys.ControlKey)?.09:.36+.85*Math.Min(1,vel.Len/3)):Math.Min(.32,vel.Len/3.6);
   double sight=seen&&!blocked?SightFactor()*(.53+.66*Math.Min(1,vel.Len/2))*(1-.7*distance/a.visual):0;
   double sound=heard?noise*Noise()*(blocked?.12:1)*(1-distance/a.audio):0;
   double gain=guardTime>0||echo>0&&(origin-lure).Len<3?0:1/(1+.28*Rank(3));
   double before=a.notice;
   habitat.Observe(a,dt,flightClock,gain*sight,gain*sound);
   if(a.heard==flightClock+3&&before<1&&messageTime<=0)ShowNote(a.kind.ToUpperInvariant()+(sound>sight?" HEARD YOU!":" SPOTTED YOU!"),1);
  }
 }

 void ReadLife(){
  foreach(string row in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","creatures.csv")))life.Add(new Creature(row,life.Count));
 }
 static bool Slab(double v,double d,double h,ref double lo,ref double hi){
  if(Math.Abs(d)<1e-9)return Math.Abs(v)<h;
  double m=(-h-v)/d,n=(h-v)/d;lo=Math.Max(lo,Math.Min(m,n));hi=Math.Min(hi,Math.Max(m,n));return lo<hi;
 }
 static double Entry(Body b,V origin,V ray){
  if(b.pine||b.waste!=null){
   double span=ray.Len,at=0;
   if((origin-b.p).Len>span+b.bounds.Len)return 1;
   for(int i=0;i<32&&at<=1;i++){
    V n;double distance=b.Gap(origin+ray*at,out n);
    if(distance<=.0001)return at;
    at+=.94*distance/Math.Max(1e-9,span);
   }
   return 1;
  }
  V p=origin-b.p,h=b.h;if(b.track!=0||b.strip){p=b.rotation.Inverse(p);ray=b.rotation.Inverse(ray);}
  if(b.kind=="wood"){
   double lo=0,hi=1,z=p.Dot(b.axis),dz=ray.Dot(b.axis);
   if(!Slab(z,dz,b.halfLength,ref lo,ref hi))return 1;
   V radial=p-b.axis*z,delta=ray-b.axis*dz;
   double aa=delta.Dot(delta),bb=delta.Dot(radial),cc=radial.Dot(radial)-b.radius*b.radius;
   if(aa<1e-12)return cc<=0?lo:1;
   double det=bb*bb-aa*cc;if(det<0)return 1;
   lo=Math.Max(lo,(-bb-Math.Sqrt(det))/aa);hi=Math.Min(hi,(-bb+Math.Sqrt(det))/aa);
   return lo<=hi?lo:1;
  }
  if(!b.Round){
   double lo=0,hi=1;
   return Slab(p.x,ray.x,h.x,ref lo,ref hi)&&Slab(p.y,ray.y,h.y,ref lo,ref hi)&&Slab(p.z,ray.z,h.z,ref lo,ref hi)?lo:1;
  }
  V o=new V(p.x/h.x,p.y/h.y,p.z/h.z),r=new V(ray.x/h.x,ray.y/h.y,ray.z/h.z);
  double a=r.Dot(r),q=o.Dot(r),c=o.Dot(o)-1,disc=q*q-a*c;
  if(c<=0)return 0;
  return a<1e-10||q>=0||disc<=0?1:Math.Min(1,(-q-Math.Sqrt(disc))/a);
 }
 double Sight(V from,V ray){
  double fraction=1;
  foreach(var b in nearby){
   if(b.kind=="bird"||b.kind=="web")continue;
   fraction=Math.Min(fraction,Entry(b,from,ray));
  }
  return fraction;
 }
 static V Ear(Creature c,int side){return c.person.face.Apply(new V(0,(c.track>=620&&c.track<740?.109:.153)*side,0));}
 static V HearingAxis(int side){return new V(.18,side,-.12).Unit;}
 double Heard(Creature c){
  double level=0;
  for(int side=-1;side<=1;side+=2){
   V ear=Ear(c,side),ray=pos-ear;
   if(ray.Len>=humanEar||ray.Unit.Dot(c.person.face.Rotate(HearingAxis(side)))<=Math.Cos(.9))continue;
   double noise=dodge>0?1.9:air?(K(System.Windows.Forms.Keys.ControlKey)?.09:.36+.85*Math.Min(1,vel.Len/3)):Math.Min(.32,vel.Len/3.6);
   level=Math.Max(level,noise*Noise()*(swarm>=15?.8:1)*(1-ray.Len/humanEar)*(Sight(ear,ray)<.999?.12:1)/(1+.3*Rank(3)));
  }
  return level;
 }
 void Detect(double dt){
  AnimalSenses(dt,false);double reach=humanSight;
  alert=0;tracked=false;
  foreach(Creature c in life){
   if(c.kind=="damselfly")continue;
   if(c.kind!="awake")continue;
   if(c.sleep>flightClock||guardTime>0)continue;
   c.memory=Math.Max(0,c.memory-dt*.04);V to=pos-c.eye;double r=to.Len;
   bool inside=r<reach&&to.Unit.Dot(c.Look(flightClock))>Math.Cos(half);
   bool seen=inside&&Sight(c.eye,to)>.999;
   double gain=(.58+.54*Math.Min(1,vel.Len/2)+(air?.19:0))*(1-.65*r/reach)/(1+.24*Rank(3));
   double heard=Heard(c),signal=(seen?gain*SightFactor():0)+heard;if(echo>0&&(c.eye-lure).Len<3)signal=0;signal*=(1+c.memory*.18+.48*stress+.52*c.person.suspicion)*(c.person.fever(flightClock)?.65:1);
   bool felt=feeding&&flow==4&&feet!=null&&feet.track>=c.track&&feet.track<c.track+12;
   if(felt)signal+=1.12/(1+.24*Rank(3));
   c.suspicion=Math.Max(0,Math.Min(1,c.suspicion+dt*(signal>.08?signal:-.77)));
   bool fooled=echo>0&&(c.eye-lure).Len<3;
   Pursue(c.person,dt,seen&&!fooled,fooled?0:heard,felt);
   if(!fooled&&(seen||heard>.08||felt)&&c.suspicion>=1&&r<1.18&&threat<=0&&(seen||felt||Sight(c.eye,to)>.999)){
    c.person.checkUntil=flightClock+3;c.memory=Math.Min(3,c.memory+1);target=pos;threat=.36;swatSource=c.eye;c.suspicion=.18;
   }
   alert=Math.Max(alert,c.suspicion);
  }
  Defenses(dt);
 }
 // Camera-facing soft falloff. Depth tests preserve foreground silhouettes.
 void Glow(V center,V side,V vertical,double radius,int tint,double strength){
  const int N=16;
  V last=side*radius;
  for(int i=1;i<=N;i++){
   double t=2*Pi*i/N;V d=(side*Math.Cos(t)+vertical*Math.Sin(t))*radius;
   ColorOf(tint,1,strength);P(center);ColorOf(tint,1,0);P(center+last);P(center+d);last=d;
  }
 }
 // Record world positions even when vision is off. Time is simulation time.
 struct Deposit { public V point; public double time,still; }
 class Trail {
  public Deposit[] dots=new Deposit[104];
  public int head,count;
  public V anchor;
  public double since;
  public void Add(V p,double t,double radius){
   double dt=t-dots[head].time;
   if(count>0&&dt>=0&&dt<.06249)return;
   if(dt<0||dt>.35)count=0;
   if(count==0||(p-anchor).Len>Math.Max(.055,radius*.65)){anchor=p;since=t;}
   head=(head+1)%dots.Length;count=Math.Min(count+1,dots.Length);
   dots[head]=new Deposit{point=p,time=t,still=1-Math.Exp((since-t)/16)};
  }
 }
 void RecordScents(){
  foreach(var c in life){
   if(c.kind=="damselfly")continue;
   V point=c.person!=null&&!c.person.prone?c.person.face.delta:c.track>0?motions[c.track].current.Apply(c.core):c.core;
   c.trail.Add(point,flightClock,c.radius);
  }
 }
 // Integral of a travelling two-second gust. Displaced scent stays displaced.
 static double Front(double t){
  double cycle=Math.Floor(t/13),x=Math.Min(1,(t-cycle*13)/2);
  return cycle+x*x*(3-2*x);
 }
 V Drift(V p,double t,double age){
  double u=t-.12*p.y-.045*p.x-4;
  return Wind*(age*.32)+new V(.22+.16*Math.Sin(.07*p.y),.84,.105)*(Front(u)-Front(u-age));
 }
 void DrawAir(Creature c,V core,V mouth,V side,V vertical,double dist,double fade){
  Trail trail=c.trail;
  double still=trail.count==0?0:trail.dots[trail.head].still;
  double span=Math.Min(1,c.radius*3.8),clock=flightClock;
  if(dist<17){
   bool ill=c.person!=null&&c.person.fever(clock);
   for(int i=0;i<42;i++){
    double f=i/42.0,age=f*(2.2+.65*still),t=clock-age;
    double a=c.phase+2.3*t+f*(5+5*still)+(i%3)*2*Pi/3;
    double r=f*(.10+.095*still+.06*Math.Sin(5*t+c.phase));
    V p=mouth+new V(r*Math.Cos(a),r*Math.Sin(a),age*(ill?.43:.34)+.04*f*Math.Sin(t*7))*span+Drift(mouth,clock,age);
    double puff=.25+.75*Math.Pow(.5+.5*Math.Cos(3.7*t+c.phase),3);
    Glow(p,side,vertical,span*(.048+.175*f)*(1+.14*still),ill?0xa8ff69:0x9cefff,fade*(1-f)*puff*(ill?.38:.22)*(1+.24*still));
   }
  }
  V oldMint=core,oldGold=core;
  for(int i=0;i<trail.count;i++){
   Deposit d=trail.dots[(trail.head+trail.dots.Length-i)%trail.dots.Length];
   double age=clock-d.time,f=age/6.5;if(f>=1||age<0)break;
   if((d.point-pos).Len>13){oldMint=oldGold=d.point;continue;}
   double a=d.time*3.4+c.phase+.68*age+f*d.still*7;
   double r=span*(.019+.038*f+.031*d.still);
   V curl=new V(Math.Cos(a),Math.Sin(a),.65*Math.Cos(a*1.37))*r;
   V p=d.point+Drift(d.point,clock,age)+Z*(span*f*(.13+.34*d.still));
   V mint=p+curl,gold=p-curl;
   double range=(p-pos).Len;
   if(range<11&&(mint-oldMint).Len<1.6){
    double alpha=.57*(1-f)*Math.Min(1,(11-range)/3)*(1+.22*d.still);
    double width=Math.Min(.0032,range*.0017)*(1+.26*d.still);
    Artery(oldMint,mint,(mint-oldMint).Cross(pos-mint).Unit*width,alpha,0x39ffbc);
    Artery(oldGold,gold,(gold-oldGold).Cross(pos-gold).Unit*(width*.8),alpha,0xffac25);
   }
   oldMint=mint;oldGold=gold;
  }
 }
 void DrawSenses(V side,V vertical){
  if(!senses&&!cones&&!Has(5))return;
  glDepthMask(0);glBlendFunc(770,1);glBegin(4);
  foreach(var c in life){
   if(c.kind=="damselfly")continue;

   Pose pose=c.track>0?motions[c.track].current:new Pose();
   V core=pose.Apply(c.core),end=pose.Apply(c.end);if(c.person!=null&&!c.person.prone){core=c.person.face.delta;end=c.person.joints[0].delta-Z*.17;}
   double dist=(core-pos).Len;
   if(senses)DrawAir(c,core,c.person!=null?c.nose:pose.Apply(c.nose),side,vertical,dist,Math.Min(1,(17-dist)/6));
   if(dist>(Has(5)?9:17))continue;
   double fade=Math.Min(1,(17-dist)/6)*Math.Min(1,dist/(c.radius*1.25));
   if(senses){
    double pulse=.72+.22*Math.Sin(6*flightClock+c.phase);
    int steps=1+(int)Math.Ceiling((c.end-c.core).Len/(c.radius*1.15));
    for(int i=0;i<steps;i++){
     V p=core+(end-core)*(i/(double)Math.Max(1,steps-1));
     Glow(p+(pos-p).Unit*c.radius*.72,side,vertical,c.radius*1.56,0xff122c,fade*pulse*.22);
    }
   }
  }
  glEnd();glBlendFunc(770,771);
  double reach=humanSight;if(cones)AnimalSenses(0,true);
  if(cones)foreach(Creature c in life){
   if(c.kind=="damselfly")continue;
   if(c.kind!="awake"||c.sleep>flightClock||(pos-c.eye).Len>11)continue;
   for(int sign=-1;sign<=1;sign+=2){
    V origin=Ear(c,sign),axis=c.person.face.Rotate(HearingAxis(sign)),horizontal=Z.Cross(axis).Unit,verticalAxis=axis.Cross(horizontal),last=origin;
    for(int j=0;j<=32;j++){
     double arc=j*Pi/16;
     V edge=origin+(axis*Math.Cos(.9)+(horizontal*Math.Cos(arc)+verticalAxis*Math.Sin(arc))*Math.Sin(.9))*humanEar;
     if(j>0){
      glBegin(4);ColorOf(0x239cff,1,.09);P(origin);ColorOf(0x4aaaff,1,.035);P(last);P(edge);glEnd();
      glBegin(1);ColorOf(0x369bff,1,.58);P(last);P(edge);if(j%8==0){P(origin);P(edge);}glEnd();
     }
     last=edge;
    }
   }
   V look=c.Look(flightClock),right=Z.Cross(look).Unit,upCone=look.Cross(right);
   int color=c.suspicion>.72?0xff4628:c.suspicion>.1?0xffb934:0xffdf8a;
   V prev=new V();
   for(int i=0;i<=48;i++){
    double t=i*Pi/24;
    V dir=look*Math.Cos(half)+(right*Math.Cos(t)+upCone*Math.Sin(t))*Math.Sin(half);
    V v=c.eye+dir*(reach*Sight(c.eye,dir*reach));
    if(i>0){
     glBegin(4);ColorOf(color,1,.035);P(c.eye);ColorOf(color,1,.093);P(prev);P(v);glEnd();
     glBegin(1);ColorOf(color,1,.41);P(prev);P(v);
     if(i%12==0){P(c.eye);P(v);}glEnd();
    }
    prev=v;
   }
  }
  if(Has(5)){glBegin(1);foreach(var web in yard)if(web.kind=="spider"&&(web.p-pos).Len<15*Power(5)){for(int k=0;k<16;k++){ColorOf(0x96ffff,.85+.15*Math.Sin(time*6+k));P(web.p);P(web.p+new V(0,.54*Math.Cos(k*Pi/8),.54*Math.Sin(k*Pi/8)));}}glEnd();}
  glDepthMask(1);
 }
 void VisionTest(){
  Trail tr=new Trail();V start=new V(1,2,3);
  for(int i=0;i<=320;i++)tr.Add(start,i*.1,.2);
  Check(tr.count==104&&tr.dots[tr.head].still>.85,"resting scent accumulates");
  int resting=tr.head;tr.Add(start+Z,32.1,.2);
  Check(tr.dots[tr.head].still==0&&(tr.dots[resting].point-start).Len==0,"old deposit stays behind");
  Check(Drift(start,7,4).Len>.8&&Drift(start,10,2).Len==0&&Drift(start,5,0).Len==0,"gust catches older particles");

  var perch=yard.Find(b=>b.kind=="wood"&&(b.p-new V(-56,6.79,1.82)).Len<.001);
  V contact;Check(perch!=null&&Math.Abs(perch.Gap(new V(-56,6.79,1.94),out contact)-.02)<.001&&contact.z>.99,"branch perch");
  Check(Entry(perch,new V(-56,6.79,2.82),Z*(-2))<.5,"branch cover");
  Check(life.Count==334&&life.FindAll(v=>v.kind=="crocodile").Count==25&&life.FindAll(v=>v.kind=="bullfrog").Count==5&&life.FindAll(v=>v.kind=="terrapin").Count==3&&life.FindAll(v=>v.kind=="spoonbill").Count==7&&life.FindAll(v=>v.kind=="ibis").Count==4&&life.FindAll(v=>v.kind=="cow").Count==3&&life.FindAll(v=>v.kind=="skink").Count==5&&life.FindAll(v=>v.kind=="glider").Count==4&&life.FindAll(v=>v.kind=="deer").Count==4&&life.FindAll(v=>v.kind=="rabbit").Count==4&&life.FindAll(v=>v.kind=="squirrel").Count==8&&life.FindAll(v=>v.kind=="woodpecker").Count==8&&life.FindAll(v=>v.kind=="bear").Count==7&&life.FindAll(v=>v.kind=="awake").Count==39&&life.FindAll(v=>v.flyingBird).Count==46&&life.FindAll(v=>v.kind=="blackswan").Count==1,"one sensor per subject");
  var guard=life.Find(v=>v.kind=="awake");
  Reset();pos=Ear(guard,1)+HearingAxis(1)*.75;UpdateNearby();vel=new V(3,0,0);
  double loud=Heard(guard);Check(loud>.6,"flight noise");
  keys.Add(System.Windows.Forms.Keys.ControlKey);Check(Heard(guard)<.08,"precision noise");keys.Clear();
  var barrier=new Body("box,dddddd,-9.9,-1.56,1.7,1,.04,1");nearby.Add(barrier);
  Check(Heard(guard)<loud*.2,"muffled");nearby.Remove(barrier);
  Detect(2);Check(threat>0,"audible swat");
  Reset();pos=guard.eye-guard.Look(0)*.6;UpdateNearby();Detect(3);Check(guard.suspicion==0&&threat==0,"blind side");
  pos=guard.eye+guard.Look(flightClock)*.63;UpdateNearby();
  Body wall=new Body("box,333333,-10.4,-2.1,1.72,.04,2,1");nearby.Add(wall);
  Detect(3);Check(guard.suspicion==0,"cover");nearby.Remove(wall);
  Detect(.5);Check(guard.suspicion>0&&guard.suspicion<1,"alert grows");
  pos=guard.eye-guard.Look(flightClock)*.7;Detect(1);Check(guard.suspicion==0,"alert decays");
  pos=guard.eye+guard.Look(flightClock)*2.1;UpdateNearby();Detect(4);Check(guard.suspicion>.95&&threat==0,"outside arm reach");
  pos=guard.eye+guard.Look(flightClock)*.63;Detect(3);Check(threat>0&&slow==0,"swat windup");Step(.181);Check(slow>0,"halfway swat warning");
  Reset();pos=new V(11,-.72,4.57);UpdateNearby();Detect(4);Check(threat==0,"sleeping");
  Reset();air=false;Jump();Check(kick>0,"jump pose");Step(.04);Jump();Check(kick>.4&&jumps==2,"second kick");Reset();
 }
}

