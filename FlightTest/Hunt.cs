using System;
partial class Flight {
 class Pursuit {
  public double anger,last=-99,focus=-99,seen=-99,shot=-99,cool;
  public V mark,shift,candle,trap,origin,jet;
  public bool lit,set;
  public void Irritate(double t,double amount){
   last=t;anger=Math.Min(5,anger+amount);
  }
  public void Fade(double t,double dt){
   if(t-last>5)anger=Math.Max(0,anger-dt*.145);
   if(anger<1.65)lit=false;
   if(anger<2.65)set=false;
  }
 }
 double mood;
 bool tracked;
 string counter;
 void Pursue(Person h,double dt,bool see,double sound,bool felt){
  var a=h.hunt;var c=h.c;double t=flightClock;
  if(c.suspicion>=.72&&(see||sound>.08||felt)){
   if(see||felt){
    a.mark=pos;a.seen=t;a.focus=t+3.5;
    a.anger=Math.Max(a.anger,1);tracked=true;
   }else if(t-a.seen>.6){
    // A sound gives a direction to investigate, not a precise lock.
    a.mark=pos+new V(.42*Math.Sin(c.phase),.42*Math.Cos(c.phase),.16);a.focus=t+1.4;
   }
   h.checkUntil=Math.Max(h.checkUntil,a.focus);
  }
  if(see||sound>.08||felt)a.Irritate(t,dt*((see?.34:0)+Math.Min(sound,1)*.26+(felt?.24:0)));
  if(a.anger>=4&&see&&t-a.seen<.1&&t>=a.cool&&(pos-c.eye).Len<3.15){
   a.origin=c.eye;a.jet=(pos-a.origin).Unit;a.shot=t;a.cool=t+(a.anger>=4.8?2.5:4);
  }
 }
 V Place(Person h,int sign){
  V p=h.c.eye+h.face.Rotate(new V(-.42,.34*sign,0));
  V down=Z*(-2.1);double floor=Math.Min(1,Math.Max(0,p.z/2.1));
  foreach(var b in nearby)if(b.track==0&&b.kind!="web"&&b.kind!="bird")floor=Math.Min(floor,Entry(b,p,down));
  return p+down*floor+Z*.085;
 }
 void Defenses(double dt){
  mood=0;counter="";
  foreach(Person h in campers){
   var a=h.hunt;double t=flightClock;
   a.Fade(t,dt);
   if(h.prone||h.c.sleep>t){a.focus=-99;a.shot=-99;}
   if(h.prone)continue;
   mood=Math.Max(mood,a.anger);
   if(h.c.sleep<=t&&t<a.focus&&(pos-h.c.eye).Len<3.7){
    if(!a.lit&&a.anger>=2){a.lit=true;a.candle=Place(h,1);ShowNote("Citronella lit   /   Avoid the haze",2);}
    if(!a.set&&a.anger>=3){a.set=true;a.trap=Place(h,-1);ShowNote("UV trap   /   Keep clear",2);}
   }
   if(guardTime>0)continue;
   V d=pos-a.candle;
   if(a.lit&&d.Len<1.12&&Sight(a.candle,d)>.99){
    energy=Math.Max(0,energy-dt*.12/Reserve*(1-d.Len/1.12));counter="CITRONELLA   /   LEAVE THE HAZE";
   }
   d=pos-a.trap;
   if(a.set&&d.Len<.86&&Sight(a.trap,d)>.99){
    if(air)vel-=d.Unit*(dt*7*(1-d.Len/.86));
    counter="UV TRAP   /   PULL AWAY";
    if(d.Len<.32)Danger(a.trap);
    if(d.Len<.16){health-=dt*1.6/Reserve;if(health<=0)cause="UV trap";}
   }
   double age=t-a.shot;
   if(age<0||age>1.65)continue;
   d=pos-a.origin;double along=d.Dot(a.jet);
   if(along<0||along>3.2||(d-a.jet*along).Len>.14+.145*along||Sight(a.origin,d)<.99)continue;
   counter="BUG SPRAY   /   DODGE SIDEWAYS";
   if(age>.38&&age<.65)Danger(a.origin);
   if(age>=.65&&along<(age-.65)*9){health-=dt*.82/Reserve;if(health<=0)cause="Bug spray";}
  }
 }
 void Chase(Person h,double dt,bool mobile){
  var a=h.hunt;V step=new V();
  if(mobile&&flightClock<a.focus){
   V d=a.mark-h.c.eye;d.z=0;
   double n=Math.Min(Math.Max(0,d.Len-.72),dt*(.86+.17*a.anger));
   if(n>0&&a.shift.Len<3.4){
    step=d.Unit*n;
    foreach(var b in nearby){
     if(b.track!=0||b.kind=="web"||b.kind=="bird")continue;
     V from=h.c.eye-Z*.62;
     if(Entry(b,from,d.Unit*(.35+n))<1||Entry(b,from-Z*.69,d.Unit*(.35+n))<1){step=new V();break;}
    }
   }
  }else step=a.shift.Unit*(-Math.Min(a.shift.Len,dt*.98));
  a.shift+=step;
 }
 void HuntTest(){
  Reset();flightClock=1;guardTime=0;nearby.Clear();
  var h=campers.Find(p=>!p.prone&&!p.chair&&p.baseId<620);
  var a=h.hunt;h.c.sleep=0;h.c.suspicion=.9;
  pos=h.c.eye+new V(-2,.5,0);
  Pursue(h,.4,false,.7,false);
  Check(a.anger>0&&a.seen<0&&(a.mark-pos).Len>.2,"sound investigation");
  Pursue(h,.1,true,0,false);
  Check(tracked&&a.anger>=1&&(a.mark-pos).Len<.001,"visual lock");
  Chase(h,.1,true);Check(a.shift.Len>.05,"follow on foot");
  V last=a.mark;pos+=Z*1.2;
  Pursue(h,.1,false,0,false);Check((a.mark-last).Len==0,"last known position");
  for(int i=0;i<14;i++){
   flightClock+=.5;Pursue(h,.5,true,0,false);Defenses(.01);
   if(i==6)Check(a.lit&&!a.set,"candle first");
  }
  Check(a.set&&a.shot<0,"trap second");
  pos=a.candle+Z*.2;energy=1;Defenses(.1);Check(energy<1,"citronella drain");
  pos=a.trap+Z*.1;health=1;Defenses(.1);Check(health<1,"trap damage");
  pos=h.c.eye+new V(-2,0,0);a.Irritate(flightClock,1.6);
  Pursue(h,.1,true,0,false);health=1;
  Defenses(.1);Check(health==1&&counter.Contains("SPRAY"),"spray warning");
  flightClock+=.95;pos+=Z;Defenses(.1);Check(health==1,"sidestep spray");
  pos-=Z;Defenses(.1);Check(health<1,"spray contact");
  flightClock+=4;Defenses(.1);Check(mood>4,"quiet grace");
  for(int i=0;i<40;i++){flightClock++;Defenses(1);}
  Check(mood==0&&!a.set&&!a.lit,"stand down");
  Console.WriteLine("Investigation, pursuit, memory, defenses, dodge and cooldown passed");
 }
 void DefenseArt(V side,V above){
  for(int qIndex=0;qIndex<campers.Count;qIndex++){
   var a=replayFrame==null?campers[qIndex].hunt:replayFrame.defenses[qIndex];if(a==null)continue;
   if(a.lit&&(pos-a.candle).Len<12){
    V p=a.candle;
    Can(p,side,.065,.08,0xffbb36);
    Glow(p+Z*.105,side,above,.32,0xffbd41,.74);
    Glow(p+Z*(.11+.009*Math.Sin(flightClock*17)),side,above,.052,0xfff7a0,1);
    for(int i=0;i<22;i++){
     double u=(i/22.0+flightClock*.43)%1;
     Glow(p+Z*(.15+u)+side*(Math.Sin(i+u*4)*u*.63),side,above,.11+.38*u,0xe8ef57,.125*(1-u));
    }
   }
   if(a.set&&(pos-a.trap).Len<12){
    V p=a.trap;Can(p,side,.08,.08,0x211833);
    Can(p+Z*.054,side,.054,.084,0xab76ff);Can(p+Z*.135,side,.084,.017,0x231938);
    Glow(p+Z*.06,side,above,.44,0x9746ff,.7);
    for(int i=0;i<18;i++){
     double u=(flightClock*.89+i/18.0)%1;
     Glow(p+(side*Math.Sin(5*u+i)+above*Math.Cos(5*u+i))*(.55*(1-u)),side,above,.025,0xd8d6ff,.8);
    }
   }
   double age=flightClock-a.shot;
   if(age<0||age>1.65||(pos-a.origin).Len>10)continue;
   double limit=3.2*Sight(a.origin,a.jet*3.2);
   for(int i=1;i<=84;i++){
    double u=(i*.618+age*2.8)%1,x=limit*u;
    if(age<.65){if(i<=22)Glow(a.origin+a.jet*(limit*i/22),side,above,.035,0xff6622,.9);continue;}
    if(x>(age-.65)*9)continue;
    V q=a.origin+a.jet*x+(side*Math.Sin(i*7)+above*Math.Cos(i*7))*(.1+x*.115);
    Glow(q,side,above,.15+x*.085,0xc5f784,.26*Math.Min(1,(1.65-age)*4));
   }
  }
 }
 void Can(V p,V side,double radius,double height,int color){
  V u=side*radius,v=Z*height;ColorOf(color,1);
  Tri(p-u-v,p+u-v,p+u+v);Tri(p-u-v,p+u+v,p-u+v);
 }
}
