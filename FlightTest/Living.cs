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
 class Performer {
  public int id,count,mode,turn,previousMood;
  public V local,point,dir;
  public double radius,duration,rank,next,start=-100;
  public double[] data;
  public Performer(string row){
   data=Array.ConvertAll(row.Split(','),double.Parse);
   id=(int)data[0];count=(int)data[1];local=new V(data[2],data[3],data[4]);
   radius=data[5];duration=data[6];rank=data[7];next=.25+(id*1.618)%5;
  }
  public void Begin(double t,int action,V toward){
   mode=action;dir=toward;start=t;turn++;
   next=t+duration+2.1+(id*1.37+turn*2.76)%4.8;
  }
 }
 List<Performer> wildlife=new List<Performer>();
 double lastWild=-1;
 void Encounters(){
  double t=flightClock;
  bool reset=t<lastWild||t-lastWild>1;
  lastWild=t;
  foreach(var a in wildlife){
   if(reset){a.start=-100;a.next=t+.25+(a.id*1.618)%5;a.turn=0;}
   var track=motions[a.id];
   for(int j=0;j<a.count;j++){
    var limb=motions[a.id+j];
    if(reset||t==0)limb.delay=0;
    else if(limb.paused)limb.delay+=Math.Max(0,t-habitat.last);
   }
   a.point=track.At(track.startled>=0?Math.Min(3.999,Math.Max(0,t-track.startled)):t).Apply(a.local);
   for(int j=0;j<a.count;j++)motions[a.id+j].gesture=new Pose();
  }
  HabitatTick(t);
  for(int index=0;index<wildlife.Count;index++){
   var a=wildlife[index];var state=habitat.animals[index];
   if(t<state.hide||state.retreat||state.returning)continue;
   if(t>=a.next){
    Performer b=state.pal<0?null:wildlife[state.pal];
    if(b!=null&&(t<b.start+b.duration||habitat.animals[state.pal].mood!=5))b=null;
    if(b!=null&&a.turn%3!=2){
     V v=b.point-a.point;v.z=0;v=v.Unit;
     a.Begin(t,b.rank>a.rank?2:1,v);
     b.Begin(t+.21+.09*(b.id%4),a.rank>b.rank?2:1,v*(-1));
    }else a.Begin(t,0,new V(Math.Cos(a.id+t),Math.Sin(a.id+t),0));
   }
  }
  foreach(var a in wildlife){
   double frame=(t-a.start)*32/a.duration;
   if(frame<0||frame>=32)continue;
   int n=(int)frame,k=8+4*(33*a.mode+n);
   double f=frame-n;
   double dx=a.data[k]+(a.data[k+4]-a.data[k])*f,dy=a.data[k+1]+(a.data[k+5]-a.data[k+1])*f;
   double dz=a.data[k+2]+(a.data[k+6]-a.data[k+2])*f,yaw=a.data[k+3]+(a.data[k+7]-a.data[k+3])*f;
   V offset=a.dir*dx+Z.Cross(a.dir)*dy+Z*dz;
   Pose pose=new Pose{yaw=yaw};
   pose.delta=a.point-pose.Rotate(a.point)+offset+motions[a.id].gesture.delta;
   double u=frame/32,pulse=Math.Pow(Math.Sin(Pi*u),2),flutter=pulse*Math.Sin(8*Pi*u);
   int accent=(int)a.data[404];
   for(int j=0;j<a.count;j++){
    Pose g=pose;
    if(j>0)switch(accent){
     case 1:if(j==3)g.delta+=Z*(.046*flutter);break;
     case 2:g.delta+=Z*(.065*flutter);break;
     case 3:g.delta-=Z*(.105*pulse);break;
     case 4:if(j==1)g.delta-=Z*(.084*pulse);break;
     case 5:g.delta-=Z*(.013*j*pulse);break;
     case 6:g.bank=(j==1?-1:1)*flutter*(a.mode==0?.16:.32);break;
    }
    motions[a.id+j].gesture=g;
   }
  }
 }
 void EncounterTest(){
  baseline=true;habitat.last=-1;
  Check(wildlife.Count==397,"all wildlife rigs");
  var acted=new HashSet<int>();var solo=new HashSet<int>();
  var birds=life.FindAll(c=>c.flyingBird);var prev=new V[birds.Count];
  double worst=0;int flapFrames=0;
  for(int i=0;i<=660;i++){
   flightClock=i*.1;Animate();
   for(int j=0;j<birds.Count;j++){
    Pose p=motions[birds[j].track].current;
    if(i>0)Check(p.Rotate(new V(1,0,0)).Dot(p.delta-prev[j])>0,"forward during gestures "+birds[j].kind+" at "+i);
    if(birds[j].kind=="gull")Check(p.delta.y>=91&&p.delta.y<=134,"coastal gestures");
    for(int w=1;w<=2;w++){
     var wing=motions[birds[j].track+w];
     if(Math.Abs(wing.gesture.bank)>.01)flapFrames++;
     worst=Math.Max(worst,(wing.current.delta-p.delta).Len);
    }
    prev[j]=p.delta;
   }
   foreach(var a in wildlife)if(a.start>=0&&flightClock>=a.start&&flightClock<a.start+a.duration){
    if(a.mode==0)solo.Add(a.id);else acted.Add(a.id);
   }
  }
  Console.WriteLine("Wing pivot error "+worst+" m, animated wing samples "+flapFrames);
  Check(worst<.0001&&flapFrames>0,"wing attachment");
  Console.WriteLine("66s wildlife: "+solo.Count+" solo, "+acted.Count+" social");
  Console.WriteLine("Chases "+habitat.chases+" captures "+habitat.catches+" greetings "+habitat.greetings);
  Check(habitat.chases>0&&habitat.catches>0&&habitat.greetings>0,"live habitat");
  Check(acted.Count>65&&solo.Count>140,"wildlife exchange coverage");
  baseline=false;flightClock=0;Animate();
 }
 class Track {
  public bool flower;
  public Routine routine;
  public DrawCell visibility=new DrawCell();
  public bool dive,paused; public double delay, startled=-10;
  public V pivot;
  public double[] data;
  public List<Body> parts=new List<Body>();
  public Pose current,gesture;
  readonly int stride;
  public Track(string line){
   stride=line.StartsWith("R,")?5:4;if(stride==5)line=line.Substring(2);
   data=Array.ConvertAll(line.Split(','),Double.Parse);
   pivot=new V(data[0],data[1],0);
  }
  public Pose At(double t){
   t-=delay;
   int n=(data.Length-2)/stride;
   double frame=(t*24%n+n)%n;
   int a=(int)frame,b=(a+1)%n;
   double f=frame-a;
   a=2+a*stride;b=2+b*stride;
   double angle=data[a+3],d=data[b+3]-angle;
   Pose pose=new Pose{yaw=angle+Math.Atan2(Math.Sin(d),Math.Cos(d))*f};
   V p=new V(data[a],data[a+1],data[a+2]),q=new V(data[b],data[b+1],data[b+2]);
   if(dive)pose.tilt=-.78*Math.Atan2((q.z-p.z)*24,2.5);
   if(stride==5)pose.bank=data[a+4]+(data[b+4]-data[a+4])*f;
   pose.delta=pivot-pose.Rotate(pivot)+p+(q-p)*f;
   return pose;
  }
 }
 List<Track> motions=new List<Track>{null};
 Body riding;
 void LoadMotion(){
  foreach(string row in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","encounters.csv")))wildlife.Add(new Performer(row));
  foreach(string l in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","motion.csv")))motions.Add(new Track(l));
  // Each flower shares one transform with its stem, petals and landing geometry.
  int petals=0;
  foreach(var b in yard){
   if(b.kind=="stem"&&b.color==0x507532){
    motions.Add(new Track("0,0,0,0,0,0"){flower=true,pivot=new V(b.p.x,b.p.y,0)});
    b.track=motions.Count-1;petals=9;
   }else if(petals>0&&b.kind=="leaf"&&b.track==0){b.track=motions.Count-1;petals--;}
   else petals=0;
  }
  habitat=new Habitat(wildlife);habitat.sensors=true;
  foreach(var b in yard)if(b.kind=="crown"||b.kind=="leaf"&&b.h.x>.56)habitat.roofs.Add(b.p);
  habitat.roofs.Add(new V(6,-150,31));habitat.roofs.Add(new V(36,-302,4));
  foreach(var a in habitat.animals){
   if(a.kind=="dolphin")for(int part=0;part<a.count;part++)motions[a.id+part].dive=true;
   var c=life.Find(v=>v.track==a.id);
   a.eye=c!=null?c.eye:wildlife[Array.IndexOf(habitat.animals,a)].local;
   a.axis=c!=null?c.nose-c.eye:new V(1,0,0);
   a.axis.z=0;if(a.axis.Len<.001)a.axis=new V(1,0,0);a.axis=a.axis.Unit;
  }
  foreach(var b in yard)if(b.track>0){motions[b.track].parts.Add(b);b.rest=b.p;}
  foreach(var c in life)c.flyingBird=c.track>0&&motions[c.track].parts.Exists(part=>part.kind=="bird");
 }
 void CompileMotion(){
  for(int i=1;i<motions.Count;i++){
   motions[i].visibility.Measure(motions[i].parts,true);
   glNewList(palette+2000+i,4864);glBegin(4);
   foreach(var b in motions[i].parts){V saved=b.p;b.p=b.rest;BindSurface(b);Mesh(b);b.p=saved;}
   glEnd();glEndList();
  }
 }
 void Animate(){
  Encounters();
  for(int i=1;i<motions.Count;i++){
   var m=motions[i];Person h;Pose p=owner.TryGetValue(i,out h)?h.joints[i-h.baseId]:m.routine!=null?m.routine.root:m.At(flightClock);
   if(m.flower){
    double phase=m.pivot.x*.71+m.pivot.y*.39;
    double bend=.125*(1+.32*Math.Sin(phase-flightClock*2.35)+.13*Math.Sin(phase*2.4-flightClock*4.1));
    p=new Pose{tilt=sky.breezeX*bend,bank=-sky.breezeY*bend};
    p.delta=m.pivot-p.Rotate(m.pivot);
   }
   if(i<=8){
    double bend=sky.Bend(flightClock,i);
    p=new Pose{delta=new V(sky.breezeX*bend,sky.breezeY*bend,.08*bend*Math.Sin(3*flightClock+i))};
   }
   if(m.parts.Count>0&&m.parts[0].kind=="skink"){
    if(flightClock-m.startled<4&&(pos-m.parts[0].p).Len<.95)m.startled=Math.Max(m.startled,flightClock-1);
    if(flightClock-m.startled>=4&&(pos-m.parts[0].rest).Len<.95)m.startled=flightClock;
    p=m.At(Math.Min(3.999,Math.Max(0,flightClock-m.startled)));
   }
   // Gesture yaw turns the whole rig. Wing flutter rolls only around its local hinge.
   if(m.gesture.yaw!=0||m.gesture.delta.Len>0){
    Pose root=m.gesture;root.bank=0;
    p.delta=root.Apply(p.delta);p.yaw+=root.yaw;
   }
   p.bank+=m.gesture.bank;
   if(Shared&&!room.host)p=room.WorldPose(i,p);
   if(riding!=null&&riding.track==i&&!air&&!fall){
    pos=p.Apply(m.current.Inverse(pos-m.current.delta));
    heading=p.Rotate(m.current.Inverse(heading));up=normal=p.Rotate(m.current.Inverse(normal));
   }
   m.current=p;
   foreach(var b in m.parts){b.p=p.Apply(b.rest);b.rotation=p;}
  }
  RecordScents();
 }
 void DrawMotion(){
  for(int i=1;i<motions.Count;i++){
   Pose p=replayFrame==null?motions[i].current:replayFrame.actors[i];var cell=motions[i].visibility;
   if(!InFrame(cell,p.Apply(cell.center)))continue;
   glPushMatrix();glTranslated(p.delta.x,p.delta.y,p.delta.z);glRotated(p.yaw*180/Pi,0,0,1);glRotated(p.tilt*180/Pi,0,1,0);glRotated(p.bank*180/Pi,1,0,0);glCallList(palette+2000+i);if(replayFrame==null&&(p.Apply(cell.center)-cullEye).Len<cell.radius+4)CloseParts(motions[i].parts,true);glPopMatrix();
  }
  glBegin(4);
  foreach(var b in roe)if((b.p-pos).Len<4)Mesh(b);
  glEnd();
 }
 bool tap,nearPond,onPond;
 int laid;
 int EggCount{get{return eggs*10+laid;}}
 V activeSac;
 double layingScale;
 double feedback;
 string notice="";
 V dangerPoint;
 readonly List<double> sacSize=new List<double>();
 bool Crowded(V p){for(int j=0;j<sacs.Count;j++)if((sacs[j]-p).Len<Math.Max(length,sacSize[j]))return true;return false;}
 List<V> sacs=new List<V>();
 List<Body> roe=new List<Body>();
 void ReleaseJump(){
  if(space&&tap&&air&&!armed&&hold<FlightHold&&energy>0&&!menu&&!choosing){
   if(Has(3)){chain=chainTime>0?chain%3+1:1;chainTime=.75;if(chain==3)noiseBurst=.55;}
   vel.z=Math.Min(Has(3)?7:4.6,Math.Max(0,vel.z)+2.45+(Has(3)?chain*.72*Power(3):0));kick=.46;
  }
  tap=space=armed=false;
 }
 string EggHint(){
  if(!nearPond||menu||choosing||gallery)return "";
  if(eggs>=10)return "100 eggs   /   Royal Hatch earned";
  if(!onPond)return padUsed?"Hold A to land on water":"Hold Space to land on water";
  string key=padUsed?"X":"E",total="   /   "+EggCount+" of 100";
  if(draining){
   if((pos-normal*R-activeSac).Len>.013*layingScale)return "Return to the unfinished sac"+total;
   return (K(Keys.E)?"Laying":"Hold "+key+" to resume")+"   "+laid+"/10"+total;
  }
  if(feedback>0)return notice;
  if(Crowded(pos-normal*R))return "Move one body length from other sacs";
  if(!Ready)return "Charging   /   "+(int)Math.Ceiling(20-cycle)+"s"+total;
  return "Hold "+key+" to lay 10 eggs"+total;
 }
 void Water(bool landed,double dt){
  onPond=landed;feedback-=dt;
  V c=pos-normal*R;
  if(!K(Keys.E)||!landed||eggs>=10||draining&&(c-activeSac).Len>.013*layingScale){
   if(draining&&laid==0){cycle=20;draining=false;}
   return;
  }
  if(!draining){
   if(Crowded(c)){feedback=.7;notice="Move one body length from other sacs";return;}
   if(!Ready)return;
   draining=true;activeSac=c;layingScale=BodyScale;feedback=0;
  }
  cycle=Math.Min(25,cycle+dt);
  int count=Math.Min(10,(int)Math.Floor((cycle-20)*2+1e-7));
  while(laid<count){
   if(laid==0){
    sacs.Add(activeSac);sacSize.Add(.026*layingScale);
    nest=activeSac+Z*.18;full=false;
   }
   Body b=new Body("detail,e8b65c,0,0,0,.00218,.00218,.0033");
   int col=laid<4?0:laid<7?-1:1;
   int row=laid<4?laid:((laid-4)%3);
   double x=col==0?(row%2==0?1:-1)*(.5+row/2):row-1;
   b.p=activeSac+new V(.00228*x,.00204*col,.00159)*layingScale;
   b.h=b.h*layingScale;if(laid%2==0)b.color=0xffedb2;
   roe.Add(b);laid++;
  }
  if(laid==10){
   eggs++;laid=0;cycle=0;draining=false;Nursery(activeSac);
   feedback=1.25;notice="Nest set   /   "+EggCount+" of 100"+(eggs==3||eggs==6?"   Extra pick earned":"");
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
  Reset();pos=new V(-4,0,1);Jump();Step(.339);ReleaseJump();Check(air&&vel.z>2,"long flight tap");
  Reset();pos=new V(-4,0,1);Jump();Step(.339);Check(air,"hold before threshold");Step(.001);Check(!air&&fall,"hold threshold");ReleaseJump();
  Reset();pos=new V(-4,0,.012);air=false;Jump();Step(.03);ReleaseJump();Check(!air&&jumps==1,"surface tap");
  Jump();for(int i=0;i<339;i++)Step(.001);Check(jumps==2&&!air,"second jump before threshold");Step(.001);Check(air,"double jump takeoff");ReleaseJump();
  Reset();pos=new V(-4,0,.012);air=false;Jump();for(int i=0;i<340;i++)Step(.001);Check(air,"single jump takeoff");ReleaseJump();
  Reset();pos=new V(-4,0,1);slow=1;Jump();Step(.339*.16);Check(air,"slow tap");Step(.001*.16);Check(!air,"slow transition");
  Reset();pos=new V(-4,0,1);Jump();for(int j=0;j<342;j++)Step(.001);Check(fall&&!air,"drop outside range");
  Body wall=new Body("box,ffffff,-3.91,0,1,.02,1,2");
  Reset();pos=new V(-4,0,.115);UpdateNearby();nearby.Add(wall);Jump();for(int j=0;j<342;j++)Step(.001);
  Check(!fall&&!air&&normal.x<-.99,"wall closer");
  Reset();pos=new V(-4,0,.058);Jump();for(int j=0;j<342;j++)Step(.001);Check(normal.z>.99&&!fall,"floor closer");nearby.Remove(wall);
  Reset();pos=new V(2,2,.22);Step(.001);Check(EggHint().Contains("land"),"water hint");
  Check(!Ready,"first charge");EggClock(20);Jump();for(int j=0;j<342;j++)Step(.001);ReleaseJump();Check(onPond&&EggHint().Contains("to lay 10 eggs"),"pond landing "+EggHint());
  keys.Add(Keys.E);Step(.01);keys.Clear();Step(.01);Check(Ready&&roe.Count==0,"tap cancels");
  keys.Add(Keys.E);for(int i=0;i<50;i++)Step(.01);
  Check(EggCount==1&&Math.Abs(Reserve-1.005)<1e-8&&Math.Abs(FlightGain-1.0025)<1e-8,"first egg");
  for(int i=0;i<200;i++)Step(.01);
  Check(laid==5&&roe.Count==5&&Math.Abs(Blue-.5)<.001,"five visible eggs");
  keys.Clear();Step(.01);EggClock(12);Check(laid==5&&Math.Abs(Blue-.5)<.001,"pause");
  keys.Add(Keys.E);pos+=new V(.045,0,0);Step(.01);Check(laid==5&&EggHint().Contains("Return"),"cannot move sac");
  pos-=new V(.045,0,0);for(int i=0;i<250;i++)Step(.01);
  Check(!draining&&Blue<.01&&eggs==1&&roe.Count==10,"full sac");
  Step(.01);Check(notice.Contains("length"),"overlap");
  keys.Clear();EggClock(19);Check(!Ready,"early");
  for(int i=1;i<=10;i++){
   EggClock(20);pos=new V(2+i*.037,2,.122+R);
   keys.Add(Keys.E);for(int j=0;j<10;j++)Water(true,.5);keys.Clear();
   Check(EggCount==Math.Min((i+1)*10,100)&&roe.Count==EggCount,"cap "+i);
  }
  Check(EggHint().Contains("Royal Hatch")&&Reserve==1.5&&FlightGain==1.25,"limit");
  double dash100=DashCost;
  int saved=eggs;eggs=0;
  Check(Math.Abs(dash100*1.5-DashCost)<1e-8,"relative dash cost");
  eggs=saved;
  health=0;Step(.001);Check(eggs==0&&choosing&&(pos-nest).Len<.001&&Reserve==1&&FlightGain==1&&inheritedEggs==100,"generation");
  Check(Choices(0)==1&&Choices(2)==1&&Choices(3)==2&&Choices(6)==3&&Choices(9)==3,"pick thresholds");
  Check(royal&&picks==4&&swarm==10,"royal hatch");Choose(0);Choose(0);Check(picks==3&&Rank(0)==1.5,"distinct powered boost");Choose(1);Choose(2);Choose(3);Check(!choosing,"inheritance");health=0;Step(.001);Check(!royal&&!choosing&&health==.5,"rescue");swarm=0;inheritedEggs=0;Array.Clear(rankBonus,0,4);traits=new int[4];choosing=false;generation--;sacs.Clear();roe.Clear();nest=new V(-2,0,.51);Reset();
  var critter=life.Find(c=>c.kind=="squirrel");
  var leap=motions[critter.track];
  Check(leap.At(3.92).Apply(critter.core).z>3&&leap.At(5).Apply(critter.core).y>9,"leap");
  Check(motions[life.Find(c=>c.kind=="bear").track].At(6).Apply(new V(-110,18,0)).y<15,"walk");
  Check(motions[life.Find(c=>c.kind=="woodpecker").track].At(1).delta.y>0,"peck");
 }
}




