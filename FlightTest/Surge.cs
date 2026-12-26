using System;
using System.IO;
using System.Windows.Forms;
partial class Flight{
 bool redSurge;
 static readonly string[] levels={"Explore","Scout","Hunter","Survivor","Nightmare"};
 static readonly double[] burn={1,1.5,2.25,3.5,5},boostCost={1,1.3,1.7,2.2,3},recovery={1,.88,.75,.6,.45};
 int difficulty;
 double surge,surgeDuration=8;
 bool veinUsed;
 double DashCost{get{return .06*(1+difficulty*.25)*(1+.56*Math.Max(0,-thermal))/Reserve;}}
 double RushSpeed{get{return 1+1.5*Math.Min(1,surge/2);}}
 Button level;
 void CycleDifficulty(int step){
  difficulty=(difficulty+step+levels.Length)%levels.Length;
  level.Text=levels[difficulty]+"   >";
  string file=Path.Combine(Path.GetDirectoryName(fovFile),"Difficulty.txt");
  try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(file,difficulty.ToString());}
  catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void SetupDifficulty(){
  string file=Path.Combine(Path.GetDirectoryName(fovFile),"Difficulty.txt");
  int saved;
  try{if(int.TryParse(File.ReadAllText(file),out saved)&&saved>=0&&saved<levels.Length)difficulty=saved;}
  catch(IOException){}catch(UnauthorizedAccessException){}
  level=new Button{Width=131,Height=24,FlatStyle=FlatStyle.Flat,Text=levels[difficulty]+"   >"};
  level.Click+=(o,e)=>CycleDifficulty(1);
  var line=new FlowLayoutPanel{Width=222,Height=31,Margin=Padding.Empty};
  line.Controls.Add(new Label{Text="Difficulty",Width=76,Height=23,TextAlign=System.Drawing.ContentAlignment.MiddleLeft});
  line.Controls.Add(level);settings.Controls.Add(line);
 }
 void Vitals(double dt,bool boosting,bool moving){
  Climate(dt);if(extreme>=15)return;
  double regen=StarPower*.5*recovery[difficulty]*(1+.25*(thermal>.01?thermal:0)),drain=2*burn[difficulty]/StarPower;
  double metabolism=Math.Abs(thermal)<.01?1:1+.43*thermal;
  if(!moving&&!air&&!fall){
   if(Exotic(7))metabolism*=.1;
   if(Combo(4)&&bodyF<=42)metabolism=0;
   if(Exotic(10)&&riding!=null&&(riding.kind=="wood"||riding.kind=="crown"))regen*=6;
   if(Exotic(16)&&onPond)regen*=8;
  }
  if(Exotic(14)&&thermal>0)metabolism=1;
  if(feeding&&Combo(2))regen*=1.5;
  health=Math.Min(1,health+dt*(feeding?flow*regen*(swarm>=5?.26:.2):-drain*metabolism/(1800+450*Rank(1))/Reserve));
  double rate=feeding?.2*flow*regen:air?-drain/Reserve*(1+.56*(thermal<-.01&&!Exotic(13)?-thermal:0))*(boosting?boostCost[difficulty]:1)/(450*(1+Math.Min(50,swarm)*.01)):
    fall?0:regen/(!moving?120:boosting?600:300);
  if(Exotic(3)&&air&&!roof&&sky.daylight>.6&&sky.front<.15)rate+=Combo(3)?.024:.012;
  energy=Math.Max(0,Math.Min(1,energy+dt*rate));
 }
 void StartRush(){
  if((flow!=2&&flow!=4)||veinUsed)return;
  redSurge=flow==4;surge=surgeDuration=(flow==4?16:8)*StarPower*(Exotic(12)?2:1);veinUsed=true;
 }
 void RedArc(V a,V b,double scale,double strength){
  V d=(b-a).Unit;V n=new V(-d.y,d.x,0);
  for(int k=0;k<3;k++){
   V w=n*(scale*(k==0?7:k==1?3:.95));
   ColorOf(flow==4?(k==2?0xffb8a5:0xff0711):(k==2?0xf0c2ff:0x9d14ff),1,strength*(k==0?.14:k==1?.45:.97));
   Tri(a-w,a+w,b+w);Tri(a-w,b+w,b-w);
  }
 }
 void Lightning(int w,int h){
  if(surge<=0||choosing)return;
  double u=surge/surgeDuration,beat=surgeDuration*(1-u)*(.65+1.7*(1+u));
  double power=Math.Min(1,surge)*(.29+.71*Math.Pow(.5+.5*Math.Cos(beat*Pi*2),5));
  double scale=Math.Max(.72,h/800.0);
  var rng=new Random(958+(int)(beat*3));
  for(int side=0;side<4;side++){
   bool vertical=side%2!=0;
   V basePoint=new V(side==1?w:0,side==2?h:0,0);
   V along=vertical?new V(0,1,0):new V(1,0,0);
   V inward=vertical?new V(side==1?-1:1,0,0):new V(0,side==2?-1:1,0);
   double size=vertical?h:w;
   for(int i=0;i<12;i++){
    V a=basePoint+inward*(i*scale*3),b=a+along*size,c=inward*(scale*3);
    ColorOf(redSurge?0xff0017:0x8310ff,1,power*.49*(1-i/12.0)*(1-i/12.0));Tri(a,b,a+c);Tri(b,a+c,b+c);
   }
   V p=basePoint;
   int count=(int)(size/(16*scale));
   for(int i=1;i<=count;i++){
    double distance=i==count?0:scale*(3+rng.NextDouble()*(11+power*12)+5*Math.Sin(i*.4));
    V q=basePoint+along*(size*i/count)+inward*distance;
    RedArc(p,q,scale,power);
    if(i%9==4){
     V branch=q+inward*(scale*16)+along*(scale*(rng.NextDouble()-.5)*32);
     RedArc(q,branch,scale*.66,power*.85);RedArc(branch,branch+(inward+along)*(scale*15),scale*.45,power*.6);
    }
    p=q;
   }
  }
 }
 void ChallengeTest(){
  double lastDrain=0,lastBoost=0,lastRest=1,lastMeal=1;
  for(difficulty=0;difficulty<5;difficulty++){
   Reset();Vitals(1,false,true);double drain=1-energy;
   Check(Math.Abs(drain-burn[difficulty]/225)<1e-8&&drain>lastDrain&&Math.Abs(1-health-burn[difficulty]/900)<1e-8,"difficulty drain");
   Reset();Vitals(1,true,true);double dash=1-energy;
   Check(Math.Abs(dash-drain*boostCost[difficulty])<1e-8&&dash>lastBoost&&dash>=drain,"boost curve");
   air=false;energy=0;Vitals(1,false,false);double rest=energy;
   energy=health=0;feeding=true;Vitals(1,false,false);
   Check(Math.Abs(rest-recovery[difficulty]/240)<1e-8&&Math.Abs(energy-.1*recovery[difficulty])<1e-8&&rest<lastRest&&energy<lastMeal&&Math.Abs(health-energy)<.0001,"recovery curve");
   lastDrain=drain;lastBoost=dash;lastRest=rest;lastMeal=energy;
  }
  difficulty=0;Reset();flow=4;StartRush();Check(surge==16,"arterial surge");Reset();
  flow=2;StartRush();Check(RushSpeed==2.5,"vein rush");surge=1;StartRush();Check(RushSpeed==1.75,"no refresh");
  Reset();Check(surge==0&&!veinUsed,"reset rush");
 }
}
