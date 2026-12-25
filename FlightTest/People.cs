using System;
using System.IO;
using System.Collections.Generic;
partial class Flight {
 class Person {
  public Creature c;
  public bool chair,prone;
  public int baseId,mode,bites;
  public double clock,itch=-10,chills=-20,nextBite,immune,suspicion,checkUntil;
  public bool brushed;
  public V origin,baseEye,baseNose;
  public Pose face;
  public Pose[] joints=new Pose[12];
  public V[] breaths=new V[36];
  public int sample;
  public double nextSample;
  public bool fever(double t){return chills>t;}
 }
 List<Person> campers=new List<Person>();
 Dictionary<int,Person> owner=new Dictionary<int,Person>();
 double[][] poses;
 double stress{get{return Math.Min(1,(swarm+Known()*2+Math.Max(0,generation-1)*1.5)/42.0);}}
 void SetupPeople(){
  string[] lines=File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","gestures.csv"));
  poses=Array.ConvertAll(lines,l=>Array.ConvertAll(l.Split(','),Double.Parse));
  foreach(var c in life)if(c.kind=="awake"||c.kind=="sleeper"){
   Person h=new Person{c=c,baseId=c.track,prone=c.kind=="sleeper",chair=c.core.z<1.5,origin=new V(c.core.x,c.core.y,0),baseEye=c.eye,baseNose=c.nose};
   c.person=h;campers.Add(h);
   for(int i=0;i<(h.prone?1:12);i++)owner.Add(c.track+i,h);
   for(int i=0;i<36;i++)h.breaths[i]=c.nose;
  }
  PeopleTick(0,true);Animate();
 }
 void Bitten(Body part){
  Person h;
  if(part==null||!owner.TryGetValue(part.track,out h))return;
  if(flow==4){h.c.suspicion=Math.Max(.68,h.c.suspicion);h.checkUntil=flightClock+5;}
  if(flightClock<h.nextBite)return;
  h.bites++;h.nextBite=flightClock+3.8;h.brushed=false;
  h.suspicion=Math.Min(1,h.suspicion+(flow==4?.65:.32));
  h.itch=flightClock+(flow==4?(h.prone?.92:.76):h.prone?5.4:2.05-.7*stress-.5*h.suspicion);
  h.checkUntil=h.itch+4;
  h.c.suspicion=Math.Min(.95,h.c.suspicion+(flow==4?0:.28));
  foreach(var friend in campers)if(friend!=h&&!friend.prone&&(friend.c.eye-h.c.eye).Len<6)friend.suspicion=Math.Min(1,friend.suspicion+.13);
  if(h.bites%2==0&&flightClock>=h.immune){
   h.chills=flightClock+14;h.immune=flightClock+38;
   ShowNote("Meadow chills   /   Watch for a cough",2);
  }else ShowNote(h.prone?"Sleeper stirring":"Itch   /   Move before they scratch",1.3);
 }
 void PeopleTick(double dt,bool init=false){
  foreach(var h in campers){
   var c=h.c;double t=flightClock,age=t-h.itch;
   bool sick=h.fever(t),rub=age>=0&&age<1.65,nap=c.sleep>t;
   h.suspicion=Math.Max(0,h.suspicion-dt*.009);
   if(!h.brushed&&age>.45&&age<1.65){
    h.brushed=true;Person perch;
    if(riding!=null&&owner.TryGetValue(riding.track,out perch)&&perch==h&&!air&&!nap){
     feeding=canPierce=false;V outwards=normal;Lift();vel=outwards*1.55+Z*.88;grace=.17;dodge=.1;ShowNote("Brushed off",1);
    }
   }
   if(h.prone){
    double stir=rub?.038*Math.Sin(9*age)*Math.Sin(Pi*age/1.65):0;
    h.joints[0]=new Pose{delta=new V(0,stir,.004*Math.Sin(2*t)+Math.Abs(stir)*.5)};
    c.eye=h.baseEye+h.joints[0].delta;c.nose=h.baseNose+h.joints[0].delta;
   }else{
    if(!nap&&!rub)h.clock+=dt*(sick?.52:1);
    Pose root=motions[c.track].At(h.clock);
    double u=(h.clock+Math.Floor((h.baseId-60)/26.0)*7)%18;
    bool walk=!h.chair&&u>=5&&u<12;
    double alertness=stress+h.suspicion;
    bool scanning=t<h.checkUntil||c.suspicion>.36||((t+Math.Abs(c.phase))%(16-5*alertness)<1.8+alertness);
    int mode=nap?6:rub?4:sick&&(t+c.phase)%3<1.35?5:scanning?2:h.chair&&(t+c.phase)%10<2.4?3:walk?1:0;
    h.mode=mode;
    double rate=mode==1?1.07:mode==4?1.55:mode==5?1.35:mode==2?.48+.22*alertness:.29;
    double f=(mode==1?h.clock:t)*rate*32;
    int j=(int)f%32,first=((h.chair?7:0)+mode)*32;

    double mix=init?1:1-Math.Exp(-dt*14);
    for(int i=0;i<12;i++){
     bool stride=walk&&!nap&&!rub&&i>=2&&i<8;
     double frame=stride?h.clock*1.07*32:f;
     int start=stride?32:first,index=stride?(int)frame%32:j;
     double[] a=poses[start+index],b=poses[start+(index+1)%32];
     int k=6*i;double w=frame-Math.Floor(frame);
     V p=h.origin+new V(a[k]+(b[k]-a[k])*w,a[k+1]+(b[k+1]-a[k+1])*w,a[k+2]+(b[k+2]-a[k+2])*w);
     Pose last=h.joints[i];double yaw=root.yaw+a[k+3]+(b[k+3]-a[k+3])*w;
     Pose bone=new Pose{delta=last.delta+(root.Apply(p)-last.delta)*mix,
      yaw=last.yaw+Math.Atan2(Math.Sin(yaw-last.yaw),Math.Cos(yaw-last.yaw))*mix,
      tilt=last.tilt+(a[k+4]+(b[k+4]-a[k+4])*w-last.tilt)*mix,
      bank=last.bank+(a[k+5]+(b[k+5]-a[k+5])*w-last.bank)*mix};
     h.joints[i]=bone;
    }
    h.face=h.joints[1];c.eye=h.face.Apply(new V(-.162,0,.025));c.nose=h.face.Apply(new V(-.176,0,-.054));
   }
   if(init||t>=h.nextSample){h.nextSample=t+.05;h.sample=(h.sample+1)%36;h.breaths[h.sample]=c.nose;}
  }
 }
 void PeopleTest(){
  Check(campers.Count==18,"camper count");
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
