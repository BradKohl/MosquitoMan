using System;
using System.IO;
using System.Collections.Generic;

partial class Flight {
 int riverStop;
 readonly HashSet<int> reserve=new HashSet<int>();
 readonly List<Creature> riverHunters=new List<Creature>();
 void ReadCorridor(){
  foreach(string line in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","corridor.csv"))){
   int[] v=Array.ConvertAll(line.Split(','),int.Parse);
   for(int i=v[1];i<v[2];i++)reserve.Add(v[0]*1024+i);
  }
  riverHunters.AddRange(life.FindAll(c=>c.kind=="crocodile"||c.kind=="frog"||c.kind=="bullfrog"));
 }
 bool Cleared(double x,double y){return reserve.Contains((int)Math.Floor(y*2+.5)*1024+(int)Math.Floor(x*2+.5));}
 void VisitRiver(){
  PondTour();space=armed=tap=false;zoom=0;
  switch(riverStop++%5){
   case 0:pos=new V(-49.1,52,3.94);heading=new V(-1,0,0);pitch=.068;ShowNote("Glasswater Falls   /   Y for next stop");break;
   case 1:pos=new V(-9.5,52,.85);heading=new V(1,0,0);pitch=.052;ShowNote("Kingfisher Bridge   /   Fly below the beams");break;
   case 2:pos=new V(44,77,8.4);heading=new V(0,1,0);pitch=-.43;ShowNote("Three Mouths   /   Salt meets fresh water");break;
   case 3:
    var croc=riverHunters.Find(c=>c.kind=="crocodile");Pose frame=motions[croc.track].current;
    pos=frame.Apply(croc.core+new V(1.3,2.66,.99));
    heading=frame.Rotate(new V(-.38,-1,0)).Unit;pitch=-.299;ShowNote("Crocodile   /   Avoid the jaws");break;
   default:pos=new V(4.7,6.5,1.76);heading=new V(-1,.38,0).Unit;pitch=-.26;ShowNote("Cabin road   /   Follow the yellow line");break;
  }
  UpdateNearby();
 }
 void FenLights(V side,V above){
  if(pos.x> -78||habitat==null)return;
  foreach(var insect in habitat.animals)if(insect.kind=="firefly"){
   V p=motions[insect.id].current.delta;
   if((p-pos).Len>23)continue;
   double flash=Math.Pow(.5+.5*Math.Sin(4*flightClock+insect.id*2.31),4);
   Glow(p,side,above,.029+.088*flash,0xe1ff6c,(.23+.65*flash)*(1-.48*sky.daylight));
  }
 }
 void RiverTick(double dt){
  if(pos.y<38&&pos.x> -89)return;
  if(air&&Math.Abs(pos.x+62)<.63&&Math.Abs(pos.y-52)<2.17&&pos.z>.3&&pos.z<9.14){
   vel+=new V(3,0,-24)*dt;
   if(!gallery)ShowNote("Downwash   /   Fly sideways",.55);
  }
  if(guardTime>0||pos.z>2)return;
  foreach(var c in riverHunters){
   bool croc=c.kind=="crocodile";
   V jaw=motions[c.track].current.Apply(c.nose);
   double d=(pos-jaw).Len;
   if(d>(croc?.69:.28)||(echo>0&&(lure-jaw).Len<(Pair(2)?4:1.5)))continue;
   Danger(jaw);
   if(d<(croc?.296:.124)+R){health=0;cause=croc?"Crocodile":c.kind=="bullfrog"?"Bullfrog":"Frog";return;}
  }
 }
 void RiverTest(){
  guardTime=0;choosing=false;Reset();flightClock=0;Animate();
  foreach(var c in life)if(c.flyingBird){
   var track=motions[c.track];
   bool coast=false,inland=false;
   bool farmHen=c.kind=="chicken"&&track.At(0).delta.x< -75;
   V previous=track.At(-1.0/24).delta;
   for(int i=0;i<(track.data.Length-2)/5;i++){
    var next=track.At(i/24.0);
    Check(next.Rotate(new V(1,0,0)).Dot(next.delta-previous)>0,"forward heading "+c.kind);
    previous=next.delta;
    if(farmHen)Check((previous-new V(-80,-55.35,.23)).Len<1.7,"farm hen stays near barn");
    if(previous.y>91)coast=true;
    if(previous.y<65)inland=true;
    if(c.kind=="gull")Check(previous.y>=91&&previous.y<=134,"gull range");
   }
   if(!farmHen)Check(coast&&(c.kind=="gull"||inland),"cross-biome route "+c.kind);
  }
  Check(riverHunters.Count==48,"river and fen predators");
  var frog=riverHunters.Find(c=>c.kind=="bullfrog");
  pos=motions[frog.track].current.Apply(frog.nose);RiverTick(.001);
  Check(health==0&&cause=="Bullfrog","bullfrog strike");Reset();
  pos=new V(-104,-.8,.1225+R);UpdateNearby();air=false;guardTime=1;Step(.001);
  Check(onPond,"boardwalk pool is still water");Reset();guardTime=0;
  Check(yard.Exists(b=>b.kind=="water"&&b.p.z>8),"spring pool");
  for(int i=-36;i<=36;i++){
   V q=new V(i*.15,52,.84);
   foreach(var b in yard){
    if(b.kind=="grain"||b.kind=="trim"||b.kind=="detail"||b.track!=0)continue;
    if(Math.Abs(b.p.x-q.x)>b.bounds.x+.1||Math.Abs(b.p.y-q.y)>b.bounds.y+.1)continue;
    V n;Check(b.Gap(q,out n)>.06,"clear bridge span "+b.kind);
   }
  }
  var deck=yard.Find(b=>b.kind=="run"&&Math.Abs(b.p.y-52)<.01);
  V normalTest;Check(deck!=null&&Math.Abs(deck.Gap(new V(0,52,1.926),out normalTest))<.001,"deck height");
  var croc=riverHunters.Find(c=>c.kind=="crocodile");
  Pose pose=motions[croc.track].current;
  pos=pose.Apply(croc.core)+Z*.29;RiverTick(.001);Check(health==1,"safe back");
  pos=pose.Apply(croc.nose)+Z*.46;RiverTick(.001);Check(slow>0&&health==1,"jaw warning");
  pos=pose.Apply(croc.nose);RiverTick(.001);Check(health==0&&cause=="Crocodile","jaw strike");
  Reset();pos=new V(-62,52,4);RiverTick(.02);Check(vel.z<0,"downwash");
  Reset();
 }
 void FallsSpray(V side,V above){
  if((pos-new V(-62,52,2)).Len>25)return;
  for(int i=0;i<68;i++){
   double age=(flightClock*.52+i*.618)%1;
   V p=new V(-62.12+1.91*age+.28*Math.Cos(i*21),52+Math.Sin(i*17)*(2.23+.68*age),.42+1.68*age+.22*Math.Sin(i));
   Glow(p,side,above,.32+.9*age,0xe6ffff,.38*(1-age));
  }
 }
 void RiverPhotos(){
  fov.Value=82;riverStop=0;
  Action<string> shot=name=>{Draw();File.Copy("capture0-82.png",name+".png",true);};
  foreach(string name in new[]{"Falls","Bridge","Delta","Crocodile","Road"}){VisitRiver();shot(name);}
  pos=new V(2.2,29,5.18);heading=new V(-.26,1,0).Unit;pitch=-.27;shot("Fork");
  pos=new V(-67,52,12);heading=new V(1,0,0);pitch=-.61;shot("Spring");
  pos=new V(90,-67,14);heading=new V(1,0,0);pitch=.26;heat=false;shot("ColorNormal");heat=true;shot("ColorVision");
  heat=false;riverStop=3;VisitRiver();senses=true;heat=true;shot("CrocVision");
  heat=false;
  foreach(string kind in new[]{"hawk","pelican","peacock","bluejay","goose","gull"}){
   var bird=life.Find(c=>c.kind==kind);Pose p=motions[bird.track].current;
   pos=p.Apply(new V(2.5,-3.1,1.24)*bird.radius);
   heading=p.Rotate(new V(-2.5,3.1,0)).Unit;heading.z=0;heading=heading.Unit;
   pitch=-.245;shot("Sky-"+kind);
  }
 }
}
