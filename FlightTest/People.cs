using System;
using System.IO;
using System.Collections.Generic;
partial class Flight {
 class Person {
  public Creature c;
  public Pursuit hunt=new Pursuit();
  public bool chair,prone;
  public int baseId,mode,bites;
  public double clock,itch=-10,chills=-20,nextBite,immune,suspicion,checkUntil;
  public bool brushed;
  public V shelter,origin,baseEye,baseNose;
  public Pose face;
  public Pose[] joints=new Pose[12];
  public bool fever(double t){return chills>t;}
 }
 List<Person> campers=new List<Person>();
 Dictionary<int,Person> owner=new Dictionary<int,Person>();
 double[][] poses;
 double stress{get{return Math.Min(1,(swarm+Known()*2+Math.Max(0,generation-1)*1.5)/42.0);}}
 void SetupPeople(){
  string[] lines=File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","gestures.csv"));
  ReadFamilies();
  var frames=new List<string>(lines);frames.AddRange(File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","houseposes.csv")));lines=frames.ToArray();
  poses=Array.ConvertAll(lines,l=>Array.ConvertAll(l.Split(','),Double.Parse));
  foreach(var c in life)if(c.kind=="awake"||c.kind=="sleeper"){
   Person h=new Person{c=c,baseId=c.track,prone=c.kind=="sleeper",chair=c.track>=620&&c.track<740?c.core.z<1:c.core.z<1.5,origin=new V(c.core.x,c.core.y,0),baseEye=c.eye,baseNose=c.nose};
   c.person=h;campers.Add(h);
   for(int i=0;i<(h.prone?1:12);i++)owner.Add(c.track+i,h);
  }
  PeopleTick(0,true);Animate();
 }
 void Bitten(Body part){
  if(part!=null)habitat.Bite(part.track,flightClock,flow==4);
  Person h;
  if(part==null||!owner.TryGetValue(part.track,out h))return;
  if(flow==4){h.c.suspicion=Math.Max(.68,h.c.suspicion);h.checkUntil=flightClock+5;}
  if(flightClock<h.nextBite)return;
  h.hunt.Irritate(flightClock,flow==4?1.1:.55);h.bites++;h.nextBite=flightClock+3.8;h.brushed=false;
  h.suspicion=Math.Min(1,h.suspicion+(flow==4?.65:.32));
  h.itch=flightClock+(flow==4?(h.prone?.92:.76):h.prone?5.4:2.05-.7*stress-.5*h.suspicion);
  h.checkUntil=h.itch+4;
  h.c.suspicion=Math.Min(.95,h.c.suspicion+(flow==4?0:.28));
  foreach(var friend in campers)if(friend!=h&&!friend.prone&&(friend.c.eye-h.c.eye).Len<6)friend.suspicion=Math.Min(1,friend.suspicion+.13);
  if(h.bites%2==0&&flightClock>=h.immune){
   h.hunt.Irritate(flightClock,1.15);h.chills=flightClock+14;h.immune=flightClock+38;
   ShowNote("Meadow chills   /   Watch for a cough",2);
  }else ShowNote(h.prone?"Sleeper stirring":"Itch   /   Move before they scratch",1.3);
 }
 void PeopleTick(double dt,bool init=false){
  SampleDay();
  foreach(var h in campers){
   var c=h.c;double t=flightClock,age=t-h.itch;
   bool sick=h.fever(t),rub=age>=0&&age<1.65,nap=c.sleep>t;
   var routine=motions[c.track].routine;
   bool pupil=c.track>=620&&c.track<740;double size=pupil?.71:1;var local=zones[0];
   bool night=routine!=null?routine.mode==16:local.daylight<.17+.035*(h.baseId%4);
   bool cover=routine==null&&(night||local.front>.18)&&h.baseId!=59&&h.baseId!=164;
   V targetShift=new V();
   if(cover)targetShift=h.prone?(h.baseId%26==84%26?new V(4,0,.06):new V()):new V();
   if(cover&&!h.prone){
    V offset=motions[c.track].At(h.clock).Apply(h.origin)-h.origin;
    targetShift=(h.chair?new V(3.22,-1.02,.06):new V(4.18,-3.32,.06))-offset;
   }
   V toward=targetShift-h.shelter;
   h.shelter+=toward.Unit*Math.Min(toward.Len,dt*(local.front>.18?1.95:1.1));
   if(night&&toward.Len<.15&&!rub&&t>h.checkUntil){nap=true;c.sleep=Math.Max(c.sleep,t+.32);c.suspicion=0;}
   h.suspicion=Math.Max(0,h.suspicion-dt*.009);
   if(!h.brushed&&age>.45&&age<1.65){
    h.brushed=true;Person perch;
    if(riding!=null&&owner.TryGetValue(riding.track,out perch)&&perch==h&&!air&&!nap){
     feeding=canPierce=false;V outwards=normal;Lift();vel=outwards*1.55+Z*.88;grace=.17;dodge=.1;ShowNote("Brushed off",1);
    }
   }
   if(h.prone){
    double stir=rub?.038*Math.Sin(9*age)*Math.Sin(Pi*age/1.65):0;
    h.joints[0]=new Pose{delta=h.shelter+new V(0,stir,.004*Math.Sin(2*t)+Math.Abs(stir)*.5)};
    c.eye=h.baseEye+h.joints[0].delta;c.nose=h.baseNose+h.joints[0].delta;
   }else{
    bool locked=t<h.hunt.focus&&!nap;
    Chase(h,dt,!h.chair&&!cover&&!rub&&!nap&&(routine==null||routine.mode==0));
    bool chasing=h.hunt.shift.Len>.005||locked&&!h.chair&&!cover;
    if(!cover&&!nap&&!rub&&!chasing)h.clock+=dt*(sick?.52:1);
    Pose root=routine!=null?routine.root:motions[c.track].At(h.clock);
    if(routine!=null)root.delta-=root.Rotate(h.origin);
    root.delta+=h.shelter+h.hunt.shift;
    double u=(h.clock+Math.Floor((h.baseId-60)/26.0)*7)%18;
    bool walk=!h.chair&&(chasing||toward.Len>.1||!cover&&(pupil||u>=5&&u<12));
    double alertness=stress+h.suspicion;
    bool scanning=t<h.checkUntil||c.suspicion>.36||((t+Math.Abs(c.phase))%(16-5*alertness)<1.8+alertness);
    int mode=nap?6:rub?4:sick&&(t+c.phase)%3<1.35?5:scanning?2:h.chair&&(t+c.phase)%10<2.4?3:walk?1:0;
    if(routine!=null){
     walk=routine.mode==1||routine.mode==15;
     if(routine.mode>=7||!rub&&!scanning&&mode!=5)mode=routine.mode;
    }
    h.mode=mode;
    double rate=mode==1?1.07:mode==4?1.55:mode==5?1.35:mode==2?.48+.22*alertness:.29;
    if(mode==14||mode==15)rate=.86;
    double f=(routine==null&&mode==1&&toward.Len<=.1?h.clock:t)*rate*32;
    int j=(int)f%32,first=((routine==null&&(h.chair||cover&&!pupil&&toward.Len<.15)?7:0)+mode)*32;

    double mix=init||mode==17||mode==15?1:1-Math.Exp(-dt*14);
    for(int i=0;i<12;i++){
     bool stride=walk&&!nap&&!rub&&i>=2&&i<8;
     double frame=stride?(routine!=null||chasing||toward.Len>.1?t:h.clock)*1.07*32:f;
     int start=stride?32:first,index=stride?(int)frame%32:j;
     double[] a=poses[start+index],b=poses[start+(index+1)%32];
     int k=6*i;double w=frame-Math.Floor(frame);
     V p=h.origin+new V(a[k]+(b[k]-a[k])*w,a[k+1]+(b[k+1]-a[k+1])*w,a[k+2]+(b[k+2]-a[k+2])*w)*size;
     Pose last=h.joints[i];double yaw=root.yaw+a[k+3]+(b[k+3]-a[k+3])*w;
     Pose bone=new Pose{delta=last.delta+(root.Apply(p)-last.delta)*mix,
      yaw=last.yaw+Math.Atan2(Math.Sin(yaw-last.yaw),Math.Cos(yaw-last.yaw))*mix,
      tilt=last.tilt+(a[k+4]+(b[k+4]-a[k+4])*w-last.tilt)*mix,
      bank=last.bank+(a[k+5]+(b[k+5]-a[k+5])*w-last.bank)*mix};
     if(locked&&i==1&&mode!=14&&mode!=16){
      V aim=h.hunt.mark-bone.delta;
      double faceYaw=Math.Atan2(-aim.y,-aim.x)+(t-h.hunt.seen>.4?.26*Math.Sin(t*5):0);
      double delta=faceYaw-last.yaw,turn=Math.Min(1,dt*9);
      bone.yaw=last.yaw+Math.Atan2(Math.Sin(delta),Math.Cos(delta))*turn;
      bone.tilt=last.tilt+(Math.Max(-.94,Math.Min(1.13,Math.Asin(aim.Unit.z)+.246))-last.tilt)*turn;
      bone.bank=0;
     }
     h.joints[i]=bone;
    }
    h.face=h.joints[1];c.eye=h.face.Apply(new V(-.162,0,.025)*size);c.nose=h.face.Apply(new V(-.176,0,-.054)*size);
   }
  }
 }
 void PeopleTest(){
  Check(campers.Count==56,"camper count");
  Person h=campers.Find(x=>!x.prone&&!x.chair);
  Body part=motions[h.baseId+1].parts[0];
  double initial=stress;
  pos=part.p;V start=pos;riding=part;air=fall=false;
  flightClock=8;PeopleTick(8,true);Animate();
  Check((pos-start).Len>1.5&&(pos-part.p).Len<.001,"moving perch");
  feeding=true;Bitten(part);Bitten(part);
  Check(h.bites==1&&h.suspicion>0&&campers.Exists(x=>x!=h&&x.suspicion>0),"itch and nearby alarm");
  flightClock=h.itch+.5;PeopleTick(.02);
  Check(air&&!feeding&&h.mode==4,"scratch and brush");
  flightClock=12;Bitten(part);Check(h.fever(12)&&!h.fever(27),"chills and recovery");
  generation+=3;Check(stress>initial,"lineage alertness");
  LoadScore();alert=.18;
  for(int i=0;i<150;i++)MixBlock();
  int early=hits;double mild=tension;alert=.93;
  for(int i=0;i<150;i++)MixBlock();
  int late=hits-early;Check(late>early&&tension>mild,"escalation");
  slow=2;int before=hits;
  for(int i=0;i<110;i++){threat=.36*(110-i)/110;MixBlock();}
  Check((hits-before)*150>late*110,"swat acceleration");
  threat=slow=0;royal=false;Hatch();MixBlock();
  Check(deathFrame==480&&Array.Exists(pcm,x=>Math.Abs((int)x)>4000),"death sting");
  quietScore=true;for(int i=0;i<30;i++)MixBlock();
  Check(!Array.Exists(pcm,x=>Math.Abs((int)x)>5),"mute during sting");
 }
 string HumanHint(){
  if(gallery||!heat||!senses)return "";
  foreach(var h in campers){
   if((h.c.eye-pos).Len>2.6)continue;
   if(h.itch>flightClock&&h.itch-flightClock<1)return "Scratch incoming   /   Take off";
   if(h.mode==5)return "Meadow chills   /   Coughing";
   if(h.mode==2&&stress+h.suspicion>.6)return "On guard   /   Stay quiet";
  }
  return "";
 }
}
