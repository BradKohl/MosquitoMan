using System;
using System.Collections.Generic;
using System.IO;
partial class Flight {
 class Routine {
  public List<double[]> points=new List<double[]>();
  public int mode;public Pose root;
  public void Sample(double clock,double t,WeatherModel forecast){
   int lo=0,hi=points.Count-1;
   while(hi-lo>1){int m=(hi+lo)/2;if(points[m][1]<=clock)lo=m;else hi=m;}
   var a=points[lo];var b=points[hi];double u=(clock-a[1])/(b[1]-a[1]);
   mode=(int)a[6];
   if(a[8]>0){
    for(double k=a[7];k<=a[8];k+=10){
     forecast.Update(Math.Max(0,t-clock+k),0,0,0,false);
     if(forecast.front>.18){root=new Pose{delta=new V(a[9],a[10],a[11])};mode=0;return;}
    }
   }
   double yaw=b[5]-a[5];
   root=new Pose{delta=new V(a[2]+(b[2]-a[2])*u,a[3]+(b[3]-a[3])*u,a[4]+(b[4]-a[4])*u),
    yaw=a[5]+u*Math.Atan2(Math.Sin(yaw),Math.Cos(yaw))};
  }
 }
 readonly Dictionary<int,Routine> schedules=new Dictionary<int,Routine>();
 readonly WeatherModel forecast=new WeatherModel();
 void ReadFamilies(){
  foreach(string l in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","daily.csv"))){
   var a=Array.ConvertAll(l.Split(','),double.Parse);int id=(int)a[0];
   Routine r;if(!schedules.TryGetValue(id,out r))schedules[id]=r=new Routine();
   r.points.Add(a);motions[id].routine=r;
  }
 }
 void SampleDay(){
  double clock=(flightClock+hourOffset)%2160;if(clock<0)clock+=2160;
  forecast.rainFrequency=sky.rainFrequency;
  foreach(var r in schedules.Values)r.Sample(clock,flightClock,forecast);
 }
 void FamilyPhotos(){
  gallery=true;heat=false;cones=senses=false;ClientSize=new System.Drawing.Size(1440,900);fov.Value=78;
  Init();PeopleTick(0,true);Animate();WeatherTick();
  foreach(int id in new[]{1075,1113,1150,1216,620}){
   V p=schedules[id].root.delta;
   V camera=id==1075?new V(2.5,1.85,1.85):id==1113?new V(-3,-3.8,1.7):id==1216?new V(2.42,2.7,1.6):new V(-2.08,2.55,1.3);
   pos=p+camera;
   V d=p+Z*(id==1075?.06:id==620?.56:.78)-pos;
   heading=new V(d.x,d.y,0).Unit;pitch=Math.Asin(d.Unit.z);
   Draw();File.Copy("capture0-78.png","Resident"+id+".png",true);
  }
  PondTour();zoom=0;
  for(int i=0;i<stops.Length;i++){zoom=i;Ease(1);Draw();Check(glGetError()==0,"camera render");File.Copy("capture"+i+"-78.png","Cam"+i+".png",true);}
 }
 void FamilyTest(){
  Check(schedules.Count==44,"thirty residents and fourteen moving props");
  var kids=campers.FindAll(p=>p.baseId>=620&&p.baseId<740);
  Check(kids.Count==10&&campers.FindAll(p=>p.baseId>=1063).Count==20,"households");
  double oldClock=flightClock,oldOffset=hourOffset;
  hourOffset=0;
  foreach(double t in new[]{431.0,688,795,1390,1560,2020}){
   flightClock=t;PeopleTick(.1,true);Animate();
   if(t==795)Check(kids.TrueForAll(p=>p.c.eye.x>50&&p.c.eye.x<66&&p.c.eye.y>0&&p.c.eye.y<13),"morning class");
   else if(t==688||t==1390)Check(kids.Exists(p=>p.c.eye.x>67&&p.c.eye.x<91),"walking to or from school");
   else Check(kids.TrueForAll(p=>p.c.eye.x>91&&p.c.eye.z>0),"home after school");
  }
  flightClock=1050;PeopleTick(.1,true);Animate();
  foreach(double y in new double[]{76,56,35,12,-6,-24,-53,-64})
   Check(campers.Exists(p=>p.baseId>=1063&&p.c.eye.x>125&&p.c.eye.x<130&&Math.Abs(p.c.eye.y-y)<3.7),"staffed business "+y);
  Check(kids.TrueForAll(p=>p.c.eye.x<67),"no children working in town");
  flightClock=0;hourOffset=1440;PeopleTick(0,true);Animate();
  var seen=new HashSet<int>();foreach(var p in campers)if(p.baseId>=1063)seen.Add(p.mode);
  Check(seen.Contains(14)&&seen.Contains(15)&&seen.Contains(17),"afternoon activities");
  foreach(var entry in schedules){
   var path=entry.Value.points;
   Check(path[0][1]==0&&path[path.Count-1][1]==2160,"full day");
   for(int k=1;k<path.Count;k++)Check(path[k][1]>path[k-1][1],"key order");
  }
  flightClock=oldClock;hourOffset=oldOffset;PeopleTick(0,true);Animate();
  Console.WriteLine("Family attendance, routes, swim, mowing and driving passed");
 }
}
