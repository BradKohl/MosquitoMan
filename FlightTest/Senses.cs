using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
partial class Flight {
 [DllImport("opengl32")]static extern void glDepthMask(byte enabled);
 class Creature {
  public Person person;public int track;public string kind;
  public V eye,nose,core,end;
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
 const double reach=3.6,half=.64;
 static V BirdAt(double t){return new V(-6*Math.Sin(t*.75),.5*Math.Sin(t*1.5),.52*Math.Sin(2*t));}
 void ReadLife(){
  foreach(string row in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","creatures.csv")))life.Add(new Creature(row,life.Count));
 }
 static bool Slab(double v,double d,double h,ref double lo,ref double hi){
  if(Math.Abs(d)<1e-9)return Math.Abs(v)<h;
  double m=(-h-v)/d,n=(h-v)/d;lo=Math.Max(lo,Math.Min(m,n));hi=Math.Min(hi,Math.Max(m,n));return lo<hi;
 }
 static double Entry(Body b,V origin,V ray){
  V p=origin-b.p,h=b.h;if(b.track!=0){p=b.rotation.Inverse(p);ray=b.rotation.Inverse(ray);}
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
 static V Ear(Creature c,int side){return c.person.face.Apply(new V(0,.153*side,0));}
 static V HearingAxis(int side){return new V(.18,side,-.12).Unit;}
 double Heard(Creature c){
  double level=0;
  for(int side=-1;side<=1;side+=2){
   V ear=Ear(c,side),ray=pos-ear;
   if(ray.Len>=2.4||ray.Unit.Dot(c.person.face.Rotate(HearingAxis(side)))<=Math.Cos(.9))continue;
   double noise=dodge>0?1.9:air?(K(System.Windows.Forms.Keys.ControlKey)?.09:.36+.85*Math.Min(1,vel.Len/3)):Math.Min(.32,vel.Len/3.6);
   level=Math.Max(level,noise*Noise()*(swarm>=15?.8:1)*(1-ray.Len/2.4)*(Sight(ear,ray)<.999?.12:1)/(1+.3*traits[3]));
  }
  return level;
 }
 void Detect(double dt){
  alert=0;
  foreach(Creature c in life){
   if(c.kind!="awake")continue;
   if(c.sleep>flightClock||guardTime>0)continue;
   c.memory=Math.Max(0,c.memory-dt*.04);V to=pos-c.eye;double r=to.Len;
   bool inside=r<reach&&to.Unit.Dot(c.Look(flightClock))>Math.Cos(half);
   bool seen=inside&&Sight(c.eye,to)>.999;
   double gain=(.58+.54*Math.Min(1,vel.Len/2)+(air?.19:0))*(1-.65*r/reach)/(1+.24*traits[3]);
   double heard=Heard(c),signal=(seen?gain*SightFactor():0)+heard;if(echo>0&&(c.eye-lure).Len<3)signal=0;signal*=(1+c.memory*.18+.48*stress+.52*c.person.suspicion)*(c.person.fever(flightClock)?.65:1);
   bool felt=feeding&&flow==4&&feet!=null&&feet.track>=c.track&&feet.track<c.track+12;
   if(felt)signal+=1.12/(1+.24*traits[3]);
   c.suspicion=Math.Max(0,Math.Min(1,c.suspicion+dt*(signal>.08?signal:-.77)));
   if((seen||heard>.08||felt)&&c.suspicion>=1&&r<1.18&&threat<=0){
    c.person.checkUntil=flightClock+3;c.memory=Math.Min(3,c.memory+1);target=pos;threat=.36;swatSource=c.eye;c.suspicion=.18;
   }
   alert=Math.Max(alert,c.suspicion);
  }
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
 void DrawSenses(V side,V vertical){
  if(!senses&&!cones&&!Has(5))return;
  glDepthMask(0);glBlendFunc(770,1);glBegin(4);
  foreach(var c in life){
   V at=c.kind=="bird"?BirdAt(flightClock):new V();
   Pose pose=c.track>0?motions[c.track].current:new Pose();
   V core=pose.Apply(c.core),end=pose.Apply(c.end);if(c.person!=null&&!c.person.prone){core=c.person.face.delta;end=c.person.joints[0].delta-Z*.17;}
   double dist=(core+at-pos).Len;
   if(dist>(Has(5)?9:17))continue;
   double fade=Math.Min(1,(17-dist)/6)*Math.Min(1,dist/(c.radius*1.25));
   if(senses){
    double pulse=.72+.22*Math.Sin(6*flightClock+c.phase);
    int steps=1+(int)Math.Ceiling((c.end-c.core).Len/(c.radius*1.15));
    for(int i=0;i<steps;i++){
     V p=core+at+(end-core)*(i/(double)Math.Max(1,steps-1));
     Glow(p+(pos-p).Unit*c.radius*.72,side,vertical,c.radius*1.56,0xff122c,fade*pulse*.22);
    }
    double span=Math.Min(1,c.radius*3.8);
    V oldMint=new V(),oldGold=new V();
    int samples=c.kind=="bird"?96:36;
    for(int i=0;i<samples;i++){
     double f=i/(double)samples,age=f*1.65,t=flightClock-age;
     V p=(c.track>0?(c.kind=="skink"?motions[c.track].current:motions[c.track].At(t)).Apply(c.nose):c.nose)+(c.kind=="bird"?BirdAt(t):new V());
     if(c.person!=null)p=c.person.breaths[(c.person.sample+36-(int)(age*20))%36];
     V ex=(c.kind=="sleeper"||c.kind=="infant")?Z:c.kind=="awake"?c.Look(t):new V(-1,0,.12);
     p+=ex*((1-Math.Exp(-age*4))*.46*span)+new V(.07*age,.34*age+.054*Math.Sin(6*t+c.phase)*f,.2*age+.065*f*Math.Sin(8*t+c.phase));
     bool ill=c.person!=null&&c.person.fever(flightClock);if(ill)p+=Z*(f*.18);
     // Scent rides the same wind and sampled path as exhaled mist.
     double twist=12*f+c.phase+flightClock*1.8;
     V curl=(side*Math.Cos(twist)+vertical*Math.Sin(twist))*(span*(.022+.057*f));
     V mint=p+curl,gold=p-curl;
     if(i>0&&dist<11&&(mint-oldMint).Len<.85){
      double lineWidth=Math.Min(.0032,(mint-pos).Len*.0017);
      double strand=fade*(1-f)*.62*Math.Min(1,(11-dist)/3);
      Artery(oldMint,mint,(mint-oldMint).Cross(pos-mint).Unit*lineWidth,strand,0x39ffbc);
      Artery(oldGold,gold,(gold-oldGold).Cross(pos-gold).Unit*Math.Min(.0024,(gold-pos).Len*.0014),strand,0xffac25);
     }
     oldMint=mint;oldGold=gold;
     double puff=.18+.82*Math.Pow(.5+.5*Math.Cos(3.7*t+c.phase),3);
     Glow(p,side,vertical,(.060+.152*f)*span,ill?0xa8ff69:0x9cefff,fade*(1-f)*puff*(ill?.54:c.kind=="bird"?.17:.29));
    }
   }
  }
  glEnd();glBlendFunc(770,771);
  if(cones)foreach(Creature c in life){
   if(c.kind!="awake"||c.sleep>flightClock||(pos-c.eye).Len>11)continue;
   for(int sign=-1;sign<=1;sign+=2){
    V origin=Ear(c,sign),axis=c.person.face.Rotate(HearingAxis(sign)),horizontal=Z.Cross(axis).Unit,verticalAxis=axis.Cross(horizontal),last=origin;
    for(int j=0;j<=32;j++){
     double arc=j*Pi/16;
     V edge=origin+(axis*Math.Cos(.9)+(horizontal*Math.Cos(arc)+verticalAxis*Math.Sin(arc))*Math.Sin(.9))*2.4;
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
  if(Has(5)){glBegin(1);foreach(var web in yard)if(web.kind=="spider"&&(web.p-pos).Len<15){for(int k=0;k<16;k++){ColorOf(0x96ffff,.85+.15*Math.Sin(time*6+k));P(web.p);P(web.p+new V(0,.54*Math.Cos(k*Pi/8),.54*Math.Sin(k*Pi/8)));}}glEnd();}
  glDepthMask(1);
 }
 void VisionTest(){
  var perch=yard.Find(b=>b.kind=="wood"&&(b.p-new V(-56,6.79,1.82)).Len<.001);
  V contact;Check(perch!=null&&Math.Abs(perch.Gap(new V(-56,6.79,1.94),out contact)-.02)<.001&&contact.z>.99,"branch perch");
  Check(Entry(perch,new V(-56,6.79,2.82),Z*(-2))<.5,"branch cover");
  Check(life.Count==106&&life.FindAll(v=>v.kind=="skink").Count==5&&life.FindAll(v=>v.kind=="glider").Count==3&&life.FindAll(v=>v.kind=="deer").Count==4&&life.FindAll(v=>v.kind=="rabbit").Count==4&&life.FindAll(v=>v.kind=="squirrel").Count==8&&life.FindAll(v=>v.kind=="woodpecker").Count==8&&life.FindAll(v=>v.kind=="bear").Count==6&&life.FindAll(v=>v.kind=="awake").Count==9&&life.FindAll(v=>v.kind=="bird").Count==21,"one sensor per subject");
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

