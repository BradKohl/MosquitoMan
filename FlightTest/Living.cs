using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Flight {
 public struct Pose {
  public V delta;
  public double yaw,tilt,bank;
  public V Inverse(V v){
   double a=v.x*Math.Cos(yaw)+v.y*Math.Sin(yaw),b=v.y*Math.Cos(yaw)-v.x*Math.Sin(yaw);
   double x=a*Math.Cos(tilt)-v.z*Math.Sin(tilt),z=a*Math.Sin(tilt)+v.z*Math.Cos(tilt);
   return new V(x,b*Math.Cos(bank)+z*Math.Sin(bank),z*Math.Cos(bank)-b*Math.Sin(bank));
  }
  public V Rotate(V p){
   if(bank!=0||tilt!=0){
    double y=p.y*Math.Cos(bank)-p.z*Math.Sin(bank),z=p.y*Math.Sin(bank)+p.z*Math.Cos(bank);
    p=new V(p.x*Math.Cos(tilt)+z*Math.Sin(tilt),y,z*Math.Cos(tilt)-p.x*Math.Sin(tilt));
   }
   return new V(p.x*Math.Cos(yaw)-p.y*Math.Sin(yaw),p.y*Math.Cos(yaw)+p.x*Math.Sin(yaw),p.z);}
  public V Apply(V p){return Rotate(p)+delta;}
 }
 class Track {
  public V pivot;
  public double[] data;
  public List<Body> parts=new List<Body>();
  public Pose current;
  public Track(string line){
   data=Array.ConvertAll(line.Split(','),Double.Parse);
   pivot=new V(data[0],data[1],0);
  }
  public Pose At(double t){
   int n=(data.Length-2)/4;
   double frame=(t*24%n+n)%n;
   int a=(int)frame,b=(a+1)%n;
   double f=frame-a;
   a=2+a*4;b=2+b*4;
   double angle=data[a+3],d=data[b+3]-angle;
   Pose pose=new Pose{yaw=angle+Math.Atan2(Math.Sin(d),Math.Cos(d))*f};
   V p=new V(data[a],data[a+1],data[a+2]),q=new V(data[b],data[b+1],data[b+2]);
   pose.delta=pivot-pose.Rotate(pivot)+p+(q-p)*f;
   return pose;
  }
 }
 List<Track> motions=new List<Track>{null};
 Body riding;
 void LoadMotion(){
  foreach(string l in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","motion.csv")))motions.Add(new Track(l));
  foreach(var b in yard)if(b.track>0){motions[b.track].parts.Add(b);b.rest=b.p;}
 }
 void CompileMotion(){
  for(int i=1;i<motions.Count;i++){
   glNewList(20+i,4864);glBegin(4);
   foreach(var b in motions[i].parts){V saved=b.p;b.p=b.rest;Mesh(b);b.p=saved;}
   glEnd();glEndList();
  }
 }
 void Animate(){
  for(int i=1;i<motions.Count;i++){
   var m=motions[i];Person h;Pose p=owner.TryGetValue(i,out h)?h.joints[i-h.baseId]:m.At(flightClock);
   if(riding!=null&&riding.track==i&&!air&&!fall){
    pos=p.Apply(m.current.Inverse(pos-m.current.delta));
    heading=p.Rotate(m.current.Inverse(heading));up=normal=p.Rotate(m.current.Inverse(normal));
   }
   m.current=p;
   foreach(var b in m.parts){b.p=p.Apply(b.rest);b.rotation=p;}
  }
 }
 void DrawMotion(){
  for(int i=1;i<motions.Count;i++){
   Pose p=motions[i].current;
   glPushMatrix();glTranslated(p.delta.x,p.delta.y,p.delta.z);glRotated(p.yaw*180/Pi,0,0,1);glRotated(p.tilt*180/Pi,0,1,0);glRotated(p.bank*180/Pi,1,0,0);glCallList(20+i);glPopMatrix();
  }
  glBegin(4);
  foreach(var b in roe)if((b.p-pos).Len<4)Mesh(b);
  glEnd();
 }
 bool tap,nearPond,onPond,layDown;
 double feedback;
 string notice="";
 V dangerPoint;
 readonly List<double> sacSize=new List<double>();
 bool Crowded(V p){for(int j=0;j<sacs.Count;j++)if((sacs[j]-p).Len<Math.Max(length,sacSize[j]))return true;return false;}
 List<V> sacs=new List<V>();
 List<Body> roe=new List<Body>();
 void ReleaseJump(){
  if(space&&tap&&air&&!armed&&hold<.17&&energy>0&&!menu&&!choosing){
   if(Has(3)){chain=chainTime>0?chain%3+1:1;chainTime=.75;if(chain==3)noiseBurst=.55;}
   vel.z=Math.Min(Has(3)?7:4.6,Math.Max(0,vel.z)+2.45+(Has(3)?chain*.72:0));kick=.46;
  }
  tap=space=armed=false;
 }
 string EggHint(){
  if(!nearPond||menu||choosing||gallery)return "";
  if(eggs>=10)return "10 sacs laid   /   Royal Hatch earned";
  if(!onPond)return padUsed?"Hold A to land on water":"Hold Space to land on water";
  if(feedback>0)return notice;
  if(!Ready)return (draining?"Laying   /   ":"Charging   /   ")+(int)Math.Ceiling((draining?45:20)-cycle)+"s until ready";
  if(Crowded(pos-normal*R))return "Move one body length from other sacs";
  return (padUsed?"Press X to lay eggs.":"Press 'E' to lay eggs.")+"   "+(10-eggs)+" left   /   Next "+(eggs<2?"reroll at 2":eggs<3?"pick at 3":eggs<6?"pick at 6":eggs<7?"gene at 7":"royal at 10");
 }
 void Water(bool landed,double dt){
  onPond=landed;feedback-=dt;
  bool down=K(Keys.E);
  bool place=down&&!layDown;layDown=down;
  if(!place||!onPond||eggs>=10)return;
  V c=pos-normal*R;
  feedback=1.35;
  if(Crowded(c)){notice="Move one body length from other sacs";return;}
  if(!Ready)return;draining=true;sacs.Add(c);sacSize.Add(length);Nursery(c);eggs++;full=false;nest=c+Z*.18;
  notice="Nest set   /   "+eggs+" of 10    "+(eggs==3||eggs==6?"Extra pick earned":eggs==10?"Royal hatch":"");
  for(int i=-1;i<=1;i++)for(int j=-2;j<=2;j++){
   if(i!=0&&Math.Abs(j)==2)continue;
   Body b=new Body("detail,e8b65c,0,0,0,.004,.004,.006");
   b.p=c+new V(.0037*j,.0036*i,.0022)*BodyScale;b.h=b.h*BodyScale;
   if(i==0)b.color=0xffedb2;roe.Add(b);
  }
 }
 void DrawWarning(int w,int h,V right,V above){
  if(slow<=0||gallery)return;
  V v=(dangerPoint-pos).Unit;
  double x=v.Dot(right),y=-v.Dot(above),l=Math.Sqrt(x*x+y*y);
  bool behind=v.Dot(Aim)<0;
  if(l<.04){x=0;y=behind?1:-1;l=1;}
  V dir=new V(x/l,y/l,0),side=new V(-dir.y,dir.x,0);
  V tip=new V(w*.5,h*.5,0)+dir*(h*.19);
  for(int k=0;k<2;k++){
   V t=tip-dir*(16*k);ColorOf(k==0?0xff4a29:0xffd05e,1);
   Tri(t,t-dir*17+side*14,t-dir*10);Tri(t,t-dir*10,t-dir*17-side*14);
  }
 }

 void LivingTest(){
  eggs=0;cycle=0;draining=false;sacs.Clear();sacSize.Clear();roe.Clear();Reset();Jump();Step(.05);ReleaseJump();Check(air&&vel.z>2&&kick>0,"flight tap");
  Reset();pos=new V(-4,0,1);Jump();for(int j=0;j<172;j++)Step(.001);Check(fall&&!air,"drop outside range");
  Body wall=new Body("box,ffffff,-3.91,0,1,.02,1,2");
  Reset();pos=new V(-4,0,.115);UpdateNearby();nearby.Add(wall);Jump();for(int j=0;j<172;j++)Step(.001);
  Check(!fall&&!air&&normal.x<-.99,"wall closer");
  Reset();pos=new V(-4,0,.058);Jump();for(int j=0;j<172;j++)Step(.001);Check(normal.z>.99&&!fall,"floor closer");nearby.Remove(wall);
  Reset();pos=new V(2,2,.22);Step(.001);Check(EggHint().Contains("land"),"water hint");
  Check(!Ready,"first charge");EggClock(20);Jump();for(int j=0;j<172;j++)Step(.001);ReleaseJump();Check(onPond&&EggHint().Contains("Press"),"pond landing");
  keys.Add(Keys.E);Step(.001);keys.Clear();Step(.001);keys.Add(Keys.E);Step(.001);Check(eggs==1&&notice.Contains("length"),"overlap");
  keys.Clear();Step(.001);
  Check(draining&&Blue>.99,"spend starts");EggClock(2.5);Check(Math.Abs(Blue-.5)<.01,"blue half");
  EggClock(2.5);Check(!draining&&Blue<.01,"refill starts");EggClock(19);Check(!Ready,"early");
  for(int i=1;i<=10;i++){
   EggClock(25);EggClock(20);
   pos=new V(2+i*.037,2,.122-.026*i*i*.001+R);
   Step(.001);keys.Add(Keys.E);Step(.001);Step(.001);keys.Clear();Step(.001);
   Check(eggs==Math.Min(i+1,10),"sac "+i+" count "+eggs+" pos "+pos.x+" "+pos.z+" "+onPond+" "+notice+" "+sacs[0].x+" "+sacs[0].z);
  }
  Check(EggHint().Contains("Royal Hatch"),"limit");
  health=0;Step(.001);Check(eggs==0&&choosing&&(pos-nest).Len<.001,"generation");
  Check(Choices(0)==1&&Choices(2)==1&&Choices(3)==2&&Choices(6)==3&&Choices(9)==3,"pick thresholds");
  Check(royal&&picks==4&&swarm==10,"royal hatch");Choose(0);Choose(0);Check(picks==3,"distinct");Choose(1);Choose(2);Choose(3);Check(!choosing,"inheritance");health=0;Step(.001);Check(!royal&&!choosing&&health==.5,"rescue");swarm=0;traits=new int[4];choosing=false;generation--;sacs.Clear();roe.Clear();nest=new V(-2,0,.51);Reset();
  var critter=life.Find(c=>c.kind=="squirrel");
  var leap=motions[critter.track];
  Check(leap.At(3.92).Apply(critter.core).z>3&&leap.At(5).Apply(critter.core).y>9,"leap");
  Check(motions[life.Find(c=>c.kind=="bear").track].At(6).Apply(new V(-110,18,0)).y<15,"walk");
  Check(motions[life.Find(c=>c.kind=="woodpecker").track].At(1).delta.y>0,"peck");
 }
}




