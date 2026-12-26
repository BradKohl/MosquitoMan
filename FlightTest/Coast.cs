using System;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Flight {
 readonly List<Body> relics=new List<Body>();
 int finds;
 double pinch;
 void VisitCoast(bool well){
  PondTour();space=armed=tap=false;
  pos=well?new V(36,4.25,3.1):new V(-1.45,87.6,2.72);
  heading=well?new V(0,1,0):new V(-.12,1,0).Unit;pitch=well?-.54:-.198;
  UpdateNearby();
 }
 void DrawRelics(){
  glBegin(4);
  for(int i=0;i<relics.Count;i++){
   var b=relics[i];if((finds&(1<<i))!=0||(b.p-pos).Len>14)continue;
   Mesh(b);
   for(int j=0;j<8;j++){
    double t=time*2+Pi*j/4;
    V p=b.p+new V(Math.Cos(t),Math.Sin(t),Math.Sin(2*t))*.096;
    V w=new V(.004,.003,0);
    ColorOf(b.color,1.5);Tri(p-w,p+w,p+Z*.019);Tri(p+w,p-w,p-Z*.019);
   }
  }
  glEnd();
 }
 int CashRelics(){
  int count=0;for(int mask=finds;mask!=0;mask>>=1)count+=mask&1;
  finds=0;return count;
 }
 void CoastTick(double dt){
  pinch-=dt;
  if(pos.y<87&&pos.z>=-1&&pos.x> -89)return;
  for(int i=0;i<relics.Count;i++){
   var b=relics[i];
   if((finds&(1<<i))!=0||(b.p-pos).Len>.16)continue;
   finds|=1<<i;energy=1;
   ShowNote((b.p.x< -89?"Fen amber":b.p.z<0?"Well star":b.p.y>105?"Moon pearl":"Tide amber")+"   /   Full stamina + 1 reroll");
  }
  if(guardTime>0||pos.y<88)return;
  if(!Exotic(11)&&pos.y>=105&&pos.y<=310&&Math.Abs(pos.x)<=280&&pos.z<.056){
   energy=Math.Max(0,energy-dt*.46/Reserve);health-=dt*.23/Reserve;
   if(health<=0)cause="Salt spray";ShowNote("Salt spray   /   Climb above the surf",.7);
  }
  foreach(var b in nearby)if(b.kind=="crab"&&pinch<=0){
   double d=(pos-b.p).Len;
   if(d<.36)Danger(b.p);
   if(d<.224){pinch=1.25;health-=.36/Reserve;energy=Math.Max(0,energy-.22/Reserve);ShowNote("Crab pinch   /   Pull up",1.3);if(health<=0)cause="Crab";}
  }
 }
 void CoastTest(){
  keys.Clear();choosing=false;Reset();Check(relics.Count==4&&yard.FindAll(b=>b.kind=="water"&&b.p.z<0).Count==1,"one well");
  pos=new V(36,7.78,2.9);
  vel=Z*(-5);Predict(.001);Check(slow==0,"open approach");
  vel=new V();keys.Add(Keys.Z);
  for(int i=0;i<7450;i++)Step(.001);
  keys.Clear();Check(pos.z< -11.6&&pos.z> -12&&air,"clear shaft "+pos.x+" "+pos.y+" "+pos.z+" "+air+" "+choosing);
  for(int i=0;i<200;i++)Step(.001);
  Jump();for(int i=0;i<390;i++)Step(.001);
  Check(onPond&&!fall&&!air,"well landing");
  space=armed=false;cycle=20;keys.Add(Keys.E);
  for(int i=0;i<501;i++)Step(.01);
  keys.Clear();Check((locations&32)!=0&&eggs==1&&nest.z< -11,"nest below ground");
  Reset();Check(pos.z< -11,"well respawn");keys.Add(Keys.Q);
  for(int i=0;i<7400;i++)Step(.001);
  keys.Clear();Check(pos.z>2&&air,"well exit");
  foreach(var b in relics){pos=b.p;CoastTick(.001);CoastTick(.001);}
  brood=2;OpenDraft();Check(rerolls==5&&CashRelics()==0,"treasures once per generation");guardTime=0;
  pos=new V(2,107,.024);CoastTick(.1);Check(health<.99&&!onPond,"salt damage");
  pos=yard.Find(b=>b.kind=="crab").p+Z*.17;UpdateNearby();CoastTick(.01);
  Check(health<.7&&slow>0,"crab hazard");
 }
}
