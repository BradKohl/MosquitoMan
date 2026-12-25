using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Flight {
 readonly List<Body> flock=new List<Body>();
 readonly List<V> roost=new List<V>();
 double flightClock;
 void MoveFlock(double dt){
  flightClock+=dt;
  double t=flightClock;
  V offset=new V(-6*Math.Sin(t*.75),.5*Math.Sin(t*1.5),.52*Math.Sin(t*2));
  for(int i=0;i<flock.Count;i++){
   var b=flock[i]; b.p=roost[i]+offset;
   if(b.color==0x695659)b.p+=Z*(.084*Math.Sin(14*t));
  }
 }
 V nest=new V(-2,0,.51);
 double slow,lockout,alert;
 bool autoSlow=true,choosing;
 int[] traits=new int[4];
 List<Body> nearby=new List<Body>();
 V localCenter=new V(300,0,0);
 void UpdateNearby(){
  if((pos-localCenter).Len<.8)return;
  nearby.Clear();localCenter=pos;
  foreach(Body b in yard){
   if(b.kind=="bird"){nearby.Add(b);continue;}
   V d=pos-b.p;
   if(Math.Abs(d.x)<b.h.x+4&&Math.Abs(d.y)<b.h.y+4&&Math.Abs(d.z)<b.h.z+4)nearby.Add(b);
  }
 }
 void Danger(){
  if(autoSlow&&lockout<=0&&energy>.01){slow=energy*2.5;lockout=slow+1.5;}
 }
 void Predict(double dt){
  UpdateNearby();slow=Math.Max(0,slow-dt);lockout-=dt;
  bool near=false;
  foreach(var b in nearby){
   V v=b.p-pos;
   double d=v.Len;
   if(b.kind=="host"&&d<.85)near=true;
   if(b.kind=="spider"){
    if(d<.95)Danger();
    if(Math.Abs(v.x)<.032&&d<.54)health=0;
   }
   if(b.kind=="snake"||b.kind=="lizard"||b.kind=="bird"){
    if(d<.65)Danger();
    if(d<.156)health=0;
   }
   if(vel.Len>2.6&&lockout<=0){
    V n;double gap=b.Gap(pos,out n),closing=-vel.Dot(n);
    if(closing>2.6&&gap<closing*.14&&gap>=R)Danger();
   }
  }
  if(threat<=0){
   alert=Math.Max(0,alert+dt*(near?1/(1+.24*traits[3]):-2));
   if(alert>2.3){alert=0;target=pos;threat=.36;Danger();}
  }
 }
 void Choose(int i){
  if(!choosing||i<0||i>3)return;
  traits[i]++;choosing=false;keys.Clear();
 }
 void SetupSlow(){
  var path=Path.Combine(Path.GetDirectoryName(fovFile),"Skeeter.txt");
  try{autoSlow=!File.Exists(path)||File.ReadAllText(path).Trim()!="0";}catch(IOException){}catch(UnauthorizedAccessException){}
  var cb=new CheckBox{Checked=autoSlow,Text="Auto Skeeter-Time",Width=210};
  cb.CheckedChanged+=(o,e)=>{
   autoSlow=cb.Checked;slow=0;
   try{Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,autoSlow?"1":"0");}catch(IOException){}catch(UnauthorizedAccessException){}
  };
  settings.Controls.Add(cb);
 }
 void CampTest(){
  Reset();autoSlow=false;Danger();Check(slow==0,"manual");autoSlow=true;energy=.4;Danger();Check(Math.Abs(slow-1)<.00001,"stamina window");
  Reset();pos=new V(-8,.4,1.12);Predict(.01);Check(health==0,"web");Step(.001);Check(choosing,"upgrade");Choose(0);Check(traits[0]==1&&!choosing,"mutation");traits[0]=0;
  Reset();pos=new V(-10,-2.1,1.73);Predict(2.4);Check(threat>0&&slow>0,"swat");
  Reset();
 }
}


