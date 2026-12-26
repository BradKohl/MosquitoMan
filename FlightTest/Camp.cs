using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Flight {
 double flightClock;
 V nest=new V(-2,0,.51);
 double slow,lockout,alert;
 bool autoSlow=true,choosing;
 int[] traits=new int[4];
 List<Body> nearby=new List<Body>();
 double broadTime=-1;V localCenter=new V(300,0,0);
 void UpdateNearby(){
  if((pos-localCenter).Len<.8&&flightClock-broadTime<.45)return;broadTime=flightClock;
  nearby.Clear();localCenter=pos;if(Math.Abs(pos.x)>116||pos.y>142||pos.y< -526)nearby.Add(wildFloor);
  foreach(Body b in yard){
   if(b.kind=="trim"||b.kind=="grain"||b.kind=="relic"||b.kind=="detail"||b.kind=="plume")continue;
   if(b.kind=="bat"||b.kind=="glider"||b.kind=="bird"||b.track>0&&b.kind=="pet"){nearby.Add(b);continue;}
   V d=pos-b.p;
   if(Math.Abs(d.x)<b.bounds.x+4&&Math.Abs(d.y)<b.bounds.y+4&&Math.Abs(d.z)<b.bounds.z+4)nearby.Add(b);
  }
 }
 void Danger(){Danger(pos+Aim);}
 void Danger(V origin){
  if(autoSlow&&lockout<=0&&energy>.01){dangerPoint=origin;slow=energy*StarPower*(swarm>=30?3:2.5);lockout=slow+1.5;}
 }
 void Predict(double dt){
  UpdateNearby();slow=Math.Max(0,slow-dt);lockout-=dt;
  Detect(dt*TimeRate);
  foreach(var b in nearby){
   if(health<=0)break;
   V v=b.p-pos;
   double d=v.Len;
   
   if(guardTime>0)continue;
   if(b.kind=="spider"){
    if(d<.475||(Math.Abs(v.x)<.22&&d<.54))Danger(b.p);
    if(Math.Abs(v.x)<.02+R&&d<.54){cause="Silk";health=0;}
   }
   if(b.kind=="bat"||b.kind=="glider"||b.kind=="lizard"||b.kind=="bird"){
    if(d<.33&&habitat!=null&&Array.Exists(habitat.animals,a=>a.id==b.track&&a.asleep))continue;
    if(echo>0&&(lure-b.p).Len<(Pair(2)?4:1.5))continue;
    if(d<.325)Danger(b.p);
    if(d<(b.kind=="glider"?.063:b.kind=="bat"?.083:.144)+R){predatorName=char.ToUpperInvariant(b.kind[0])+b.kind.Substring(1);cause="Predator";health=0;}
   }
   if(vel.Len>2.6&&lockout<=0){
    V n;double gap=b.Gap(pos,out n),closing=-vel.Dot(n);
    if(closing>2.6&&gap<closing*.07&&gap>=R)Danger(pos-n*gap);
   }
  }
 }
 void Choose(int i){
  if(!choosing||i<0||i>3)return;
  if(draft>0){PickGene(i);return;}
  if((chosenMask&(1<<i))!=0)return;
  chosenMask|=1<<i;traits[i]++;rankBonus[i]+=HatchBonus;choosing=--picks>0;if(!choosing){cause="Hunger";keys.Clear();}
  if(choosing)while((chosenMask&(1<<mutation))!=0)mutation=(mutation+1)%4;
 }
 void SetupSlow(){
  var path=Path.Combine(Path.GetDirectoryName(fovFile),"Skeeter.txt");
  try{autoSlow=!File.Exists(path)||File.ReadAllText(path).Trim()!="0";}catch(IOException){}catch(UnauthorizedAccessException){}
  var cb=slowBox=new CheckBox{Checked=autoSlow,Text="Auto Skeeter-Time [F]",Width=210};
  cb.CheckedChanged+=(o,e)=>{
   autoSlow=cb.Checked;slow=0;
   try{Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,autoSlow?"1":"0");}catch(IOException){}catch(UnauthorizedAccessException){}
  };
  settings.Controls.Add(cb);
 }
 void CampTest(){
  Reset();autoSlow=false;Danger();Check(slow==0,"manual");autoSlow=true;energy=.4;Danger();Check(Math.Abs(slow-1)<.00001,"stamina window");
  Reset();pos=new V(-8.6,0,1.12);Predict(.01);Check(slow==0,"short web warning");
  pos=new V(-8.44,0,1.12);Predict(.01);Check(slow>0,"web warning");
  Reset();pos=new V(-8,.4,1.12);Predict(.01);Check(health==0,"web");Step(.001);Check(choosing&&fatality[0]=="Silk","web death report");Choose(0);Check(traits[0]==1&&!choosing,"mutation");traits[0]=0;
  Reset();
 }
}


