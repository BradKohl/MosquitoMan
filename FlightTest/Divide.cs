using System;
using System.IO;
using System.Collections.Generic;
partial class Flight{
 double bodyF=75,extreme,thermal,trend;
 int divideStop;
 readonly List<Body> banks=new List<Body>();
 readonly Body terrain=new Body("ridge,ffffff,0,-310,80,320,440,180");
 readonly V[] ridge=new V[81*111];
 readonly int[] stone=new int[81*111];
 void ReadDivide(){
  int i=0;
  foreach(string line in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","divide.csv"))){
   string[] t=line.Split(',');
   ridge[i]=new V(double.Parse(t[0]),double.Parse(t[1]),double.Parse(t[2]));stone[i++]=Convert.ToInt32(t[3],16);
  }
  terrain.grid=ridge;
 }
 void Facet(int i,int j,int k){
  V a=ridge[i],b=ridge[j],c=ridge[k],normal=(b-a).Cross(c-a).Unit;
  ColorOf(stone[i],.72+.37*normal.Dot(new V(-.47,.59,.66)));Tri(a,b,c);
 }
 void PaintDivide(){
  for(int j=0;j<110;j++)for(int i=0;i<80;i++){
   int a=j*81+i;Facet(a,a+81,a+1);Facet(a+82,a+1,a+81);
  }
 }
 void CloudSea(V side,V vertical){
  if(pos.y> -44||pos.y< -300)return;
  foreach(var b in banks){
   double fade=Math.Min(1,(148-(pos-b.p).Len)/48);
   if(fade<=0)continue;
   for(int i=-4;i<=4;i++){
    V p=b.p+new V(b.h.x*i*.25,Math.Sin(i*3.6+b.p.x)*2,Math.Cos(i*1.2+b.p.y));
    Glow(p,side,vertical,b.h.z*(2.9+.32*Math.Sin(i*3+b.p.x)),0xe9f6ff,fade*.54);
   }
  }
 }
 void VisitDivide(){
  PondTour();space=armed=tap=false;zoom=0;
  switch(divideStop++%4){
   case 0:pos=new V(0,-95,38);heading=new V(0,-1,0);pitch=.15;ShowNote("Frostgate  /  F11 to tour the Divide");break;
   case 1:pos=new V(-104,-94,146);heading=new V(1,-.61,0).Unit;pitch=-.39;ShowNote("The Crown  /  Descend to the hot spring");break;
   case 2:pos=new V(0,-140,32.4);heading=new V(0,-1,0);pitch=-.29;ShowNote("Thawpool  /  Recover beside the spring");break;
   default:pos=new V(24,-279,12.2);heading=new V(0,-1,0);pitch=-.35;ShowNote("Amber Sea  /  Cool off by the oasis");break;
  }
  UpdateNearby();
 }
 void Climate(double dt){
  double d=-pos.y;
  bool spring=(pos-new V(0,-150,29)).Len<6,oasis=(pos-new V(24,-302,2)).Len<11;
  double target=81,rate=.018;
  if(d>94&&d<238){target=62-.58*pos.z;rate=.24+.003*Math.Min(110,Math.Max(0,pos.z));}
  if(d>=238){target=121;rate=.39;}
  if(Frontier.Outside(pos.x,pos.y)>20){
   int k=Frontier.Style(pos.x,pos.y);target=k==3?32:k==1?119:k==5?99:79;rate=k==1||k==3?.18:.045;
  }
  target=sky.Ambient(target);rate=sky.Rate(rate);
  if((pos-new V(11,-2.97,.96)).Len<2.4){target=115;rate=.62;}
  if(spring||oasis){target=spring?82:72;rate=1.65;}
  trend=Math.Sign(target-bodyF);
  double old=bodyF;
  bodyF=Math.Max(40,Math.Min(110,bodyF+trend*Math.Min(Math.Abs(target-bodyF),rate*dt*(trend*thermal>0?1/StarPower:StarPower))));
  thermal=(bodyF-75)/35;
  if(bodyF==40&&Exotic(4)&&!air&&!fall&&vel.Len<.05){extreme=0;return;}
  if(bodyF==40||bodyF==110){
   double before=extreme;
   extreme+=Math.Max(0,dt-Math.Abs(bodyF-old)/rate);
   if(before==0||before<10&&extreme>=10)ShowNote((bodyF==40?"FREEZING!   Find warmth":"OVERHEATING!   Find water")+"   /   "+Math.Ceiling(Math.Max(0,15-extreme))+"s");
   if(extreme>=15){health=0;cause=bodyF==40?"Frozen":"Heatstroke";}
  }else extreme=0;
 }
 static readonly int[] glyph={31599,11415,29671,29647,23497,31183,31215,29257,31727,31695,31140};
 void Thermometer(double x){
  int tint=trend>0?0xff9c47:trend<0?0x66dcff:0xcbe4d8;
  Rect(x-114,68,9,5,tint);Rect(x-111,61,3,10,tint);
  int[] ramp={0x57baff,0x72f3f0,0x96f9aa,0xffd355,0xff6240};
  for(int j=0;j<5;j++)Rect(x-100+j*32,63,32,7,ramp[j],.78);
  double mark=x-100+160*(bodyF-40)/70;
  Rect(mark-2,61,5,11,0x11132c);Rect(mark-1,61,3,11,0xffffff);
  string digits=((int)Math.Round(bodyF)).ToString()+"F";
  for(int j=0;j<digits.Length;j++){
   int bits=glyph[digits[j]=='F'?10:digits[j]-'0'];
   for(int k=0;k<15;k++)if((bits&(1<<(14-k)))!=0)Rect(x+100-(digits.Length-j)*8+k%3*2,62+k/3*2,2,2,0xffffff);
  }
  if(extreme>0)Rect(x-100,73,200*(1-extreme/15),2,0xff4d38);
 }
 void ClimateEdges(int w,int h){
  double power=Math.Max(0,(Math.Abs(thermal)-.46)/.54);if(power<=0||choosing)return;
  bool ice=thermal<0;
  for(int edge=0;edge<4;edge++){
   V start=new V(edge==1||edge==2?w:0,edge>=2?h:0,0);
   V axis=new V(edge==0?1:edge==2?-1:0,edge==1?1:edge==3?-1:0,0),inward=new V(-axis.y,axis.x,0);
   double length=edge%2==0?w:h;
   int count=(int)(length/13);
   for(int i=0;i<count;i++){
    V p=start+axis*(i*length/count);
    double seed=Math.Sin(i*137.1+edge*47)*.5+.5;
    double height=h*power*(.024+.091*seed*seed);
    V tip=p+inward*(height*(ice?1:.73+.28*Math.Sin(time*6+i)))+axis*(ice?height*.21:height*.23*Math.Sin(time*4+i));
    ColorOf(ice?0x77cdff:0xff4717,1,.58*power);P(p-axis*13);P(p+axis*14);
    ColorOf(ice?0xcffaff:0xffcf47,1,.15*power);P(tip);
    if(ice){
     ColorOf(0xf1ffff,1,.63*power);Tri(p,tip,p+axis*2);
     for(int j=1;j<=3;j++){
      V b=p+(tip-p)*(.18*j);
      for(int sign=-1;sign<=1;sign+=2)Tri(b,b+inward*2,b+(axis*sign+inward)*(height*.145));
     }
    }else if(i%3==0){
     double u=(time*.56+seed*5)%1;
     Glow(p+inward*(height*.3),axis,inward,12*power,0xff9f22,.75*power);
     Glow(p+inward*(height*.55+30*u)+axis*(10*Math.Sin(i+time)),axis,inward,17+19*u,0xffefdc,.32*(1-u)*power);
     if(edge==0||edge==1||edge==3){
      V drop=p+inward*10+new V(0,u*u*85,0);
      Glow(drop,axis,inward,5,0xa2f4ff,.6*power*(1-u));Glow(drop+new V(-1,-1,0),axis,inward,2,0xffffff,power*(1-u));
     }
    }
   }
  }
 }
 void ClimateTest(){
  Reset();divideStop=0;
  V n;
  for(int i=0;i<4;i++){VisitDivide();Check(terrain.Gap(pos,out n)>.2,"divide tour clearance "+i);}
  Check(Math.Abs(terrain.Gap(new V(0,-150,29),out n))<.0001&&n.z>.999,"spring shelf");
  Check(Math.Abs(terrain.Gap(new V(24,-302,2),out n))<.0001,"oasis shelf");
  Reset();pos=new V(-98,-115,108);bodyF=41;Vitals(1,false,true);
  double chilly=health,chillCost=1-energy;
  Reset();pos=new V(0,-350,14);bodyF=109;Vitals(1,false,true);
  Check(chilly>health&&chillCost>1-energy,"cold conserves health and costs stamina");
  energy=0;air=false;Vitals(.5,false,false);Check(energy>.5/240,"warm recovery");
  foreach(bool hot in new[]{false,true}){
   Reset();pos=hot?new V(0,-350,14):new V(0,-150,103);
   Climate(59);Check(extreme==0,"time to react");
   Climate(hot?32:6);Check(Math.Abs(thermal)==1&&health>0,"extreme reached");
   pos=hot?new V(24,-302,3):new V(0,-150,30);Climate(2);
   Check(extreme==0&&Math.Abs(thermal)<1,"refuge");
   pos=hot?new V(0,-350,14):new V(0,-150,103);bodyF=hot?110:40;
   Climate(14.9);Check(health>0,"grace");Climate(.11);
   Check(health==0&&cause==(hot?"Heatstroke":"Frozen"),"thermal death");
   Reset();Check(bodyF==75&&extreme==0,"new life");
  }
  pos=new V(-104,-88,146);Step(.01);Check(!choosing,"high return flight");
  pos=new V(24,-302,2.5);Step(.01);Check(!choosing,"desert bounds");
  locations=0;Nursery(new V(0,-150,29));Nursery(new V(24,-302,2));Check(CountSites()==2&&(locations&768)==768,"two new nurseries");
  Console.WriteLine("Divide temperature, terrain and refuge checks passed");
 }
 void DividePhotos(){
  fov.Value=82;divideStop=0;gallery=true;
  foreach(string name in new[]{"Frostgate","Crown","Thawpool","Oasis"}){
   VisitDivide();Draw();File.Copy("capture0-82.png",name+".png",true);
  }
  gallery=false;
  foreach(bool hot in new[]{true,false}){
   if(!hot){divideStop=1;VisitDivide();}
   bodyF=hot?108:42;thermal=(bodyF-75)/35;trend=hot?1:-1;
   Draw();File.Copy("capture0-82.png",(hot?"Scorch":"Frost")+".png",true);
  }
 }
}
