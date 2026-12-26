using System;
using System.IO;
using System.Runtime.InteropServices;
partial class Flight {
 [DllImport("opengl32")] static extern void glPushMatrix();
 [DllImport("opengl32")] static extern void glPopMatrix();
 [DllImport("opengl32")] static extern void glMultMatrixd(double[] m);
 [DllImport("opengl32")] static extern void glScaled(double x,double y,double z);
 readonly double[] stops={0,.029,.044,.061,.082,.11,.168};
 int zoom,wheel;
 double boom;
 void AdjustZoom(int delta){
  if(menu)return;
  wheel+=delta;
  zoom=Math.Max(0,Math.Min(stops.Length-1,zoom-wheel/120));
  wheel%=120;
 }
 void Ease(double dt){
  boom+=(stops[zoom]-boom)*(1-Math.Exp(-19*dt));
  if(Math.Abs(boom-stops[zoom])<.0001)boom=stops[zoom];
 }
 V CameraOffset(){
  if(boom==0)return new V();
  V right=up.Cross(heading);
  double narrow=Math.Max(0,105-fov.Value)/30.0;
  double lift=.225-.109*narrow*Math.Min(1,Math.Max(0,(boom-.082)/.028));
  V offset=(Aim*(-1)+right*.275+Aim.Cross(right)*lift)*(boom*BodyScale);
  double safe=1,extent=offset.Len+.006*BodyScale;
  foreach(var b in yard){
   V d=pos-b.p;
   if(Math.Abs(d.x)>b.h.x+extent||Math.Abs(d.y)>b.h.y+extent||Math.Abs(d.z)>b.h.z+extent)continue;
   int n=(int)Math.Ceiling(boom/.003);
   for(int j=1;j<=n&&j<=safe*n;j++){
    V normalOut;
    if(b.Gap(pos+offset*((double)j/n),out normalOut)<.006*BodyScale){safe=(j-1.0)/n;break;}
   }
  }
  return offset*safe;
 }
 static readonly int[] family={1,2,0,0,3,3,0,2,1,1,2};
 static readonly int[] coreFamily={0,1,3,2};
 static readonly int[] hybridFamily={2,0,3,2};
 static readonly int[] pigments={0x76e9aa,0xe6ab68,0xc593ff,0x61ddee};
 static readonly string[] lineageNames={"MOBILITY","RESILIENCE","STEALTH","SENSES"};
 int shellKey=-1;
 int Coat(){return Coat(build,traits);}
 int Coat(System.Collections.Generic.List<int> genesToShow,int[] stats){
  int[] score=new int[4];
  for(int i=0;i<4;i++)score[coreFamily[i]]+=stats[i]*2;
  foreach(int gene in genesToShow)score[family[gene]]+=3;
  int main=0;foreach(int gene in genesToShow)if(score[family[gene]]>=score[main])main=family[gene];
  for(int i=0;i<4;i++)if(score[i]>score[main])main=i;
  int accent=(main+1+generation%3)%4;
  for(int i=0;i<4;i++)if(i!=main&&score[i]>score[accent])accent=i;
  return main+4*accent+16*(generation%2);
 }
 int Dye(int c){
  int baseColor=pigments[shellKey%4],accent=pigments[(shellKey/4)%4];
  if(c==0x474054)return (baseColor&0xfefefe)>>1;
  if(c==0xffeeaa||c==0x476979)return baseColor;
  if(c==0x6c899a)return accent;
  if(c==0xfff1ba||c==0xba6941)return (c==0xfff1ba)==(shellKey<16)?baseColor:accent;
  return c;
 }
 void CompileInsect(int key=-1,int baseList=3){
  shellKey=key<0?Coat():key;
  string[] rows=File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","insect.csv"));
  for(int group=-1;group<=2;group++){
   glNewList(baseList+group,4864);
   foreach(string row in rows){
    var t=row.Split(',');int part=int.Parse(t[0]);if(part!=group&&!(group==0&&part==10+shellKey%4))continue;
    if(part==0&&t[2]=="16"&&t[8]=="18")continue; // Articulated mouthpart drawn below.
    int color=Dye(Convert.ToInt32(t[1],16));
    double[] v=Array.ConvertAll(t,(string x)=>{double y;double.TryParse(x,out y);return y;});
    glPushMatrix();glTranslated(v[2],v[3],v[4]);
    glRotated(Math.Atan2(v[9],v[8])*180/Pi,0,0,1);
    glRotated(-Math.Atan2(v[10],Math.Sqrt(v[8]*v[8]+v[9]*v[9]))*180/Pi,0,1,0);
    glScaled(v[5],v[6],v[7]);glBegin(4);
    Body unit=new Body("leaf,ffffff,0,0,0,2,2,2");
    double h=Pi/18;
    for(int i=0;i<36;i++)for(int j=-9;j<9;j++){
     double a=i*h,b=j*h;
     V p=PointOn(unit,a,b),q=PointOn(unit,a+h,b),r=PointOn(unit,a+h,b+h),s=PointOn(unit,a,b+h);
     ColorOf(color,.83+.32*p.z-.17*p.x,color==0xb2e5ef?.54:1);
     Tri(p,q,r);Tri(p,r,s);
    }
    glEnd();glPopMatrix();
   }
   glEndList();
  }
 }
 double probe,probeMiss;
 void AdvanceProbe(double dt,bool miss){
  if(miss&&!air&&!fall)probeMiss=.09;
  if(air||fall)probeMiss=0;
  double target=feeding?1:probeMiss>0?.42:0;
  probe+=Math.Max(-dt*6,Math.Min(dt*7,target-probe));
  probeMiss=Math.Max(0,probeMiss-dt);
 }
 V ProbeTip(double amount){
  double ease=amount*amount*(3-2*amount);
  double angle=.0555+(2.02-.0555)*ease;
  double length=18.03-(3.6-.37*Math.Sin(flightClock*23))*ease;
  return new V(7+length*Math.Cos(angle),0,-length*Math.Sin(angle));
 }
 void DrawProbe(double amount){
  V basePoint=new V(7,0,0),tip=ProbeTip(amount);
  V hinge=basePoint+(tip-basePoint)*.48+new V(9.8,2.3,2.2)*amount;
  LegSection(basePoint,hinge,.38+amount*.29,false);
  LegSection(hinge,tip,.38+amount*.07,false);
  if(amount>.02){
   V collar=hinge+(tip-hinge)*(.11+.1*Math.Sin(flightClock*23));
   LegSection(collar,collar,1.02*amount,true);
  }
 }
 double stridePhase;
 void LegSection(V a,V b,double radius,bool joint){
  V d=b-a,p=(a+b)*.5;
  glPushMatrix();glTranslated(p.x,p.y,p.z);
  glRotated(Math.Atan2(d.y,d.x)*180/Pi,0,0,1);
  glRotated(-Math.Atan2(d.z,Math.Sqrt(d.x*d.x+d.y*d.y))*180/Pi,0,1,0);
  glScaled(joint?radius:d.Len*.54,radius,radius);glCallList(joint?511:510);glPopMatrix();
 }
 void CompileJoints(){
  for(int i=0;i<2;i++){
   glNewList(510+i,4864);glBegin(4);
   Mesh(new Body("detail,"+(i==0?"252134":"fff1ba")+",0,0,0,2,2,2"));
   glEnd();glEndList();
  }
 }
 void WalkLegs(V x,V y){
  double speed=vel.Len,weight=Math.Min(1,speed/.25);
  V move=new V(vel.Dot(x),vel.Dot(y),0).Unit;
  for(int s=-1;s<=1;s+=2)for(int i=-1;i<=1;i++){
   double phase=stridePhase+((i==0)==(s>0)?Pi:0);
   double swing=Math.Max(0,Math.Sin(phase)),lift=weight*swing*swing;
   V step=move*(-Math.Cos(phase)*weight*(3.2+Math.Min(speed,1.2)*2.4));
   V hip=new V(2.2*i,s,-1),knee=new V(9*i-2,10*s,1+2.4*lift)+step*.32;
   V ankle=new V(15*i-4,14*s,-8+3*lift)+step*.82;
   V foot=new V(19*i-6,17*s,-11.73+4.2*lift)+step;
   LegSection(hip,knee,.52,false);LegSection(knee,ankle,.4,false);LegSection(ankle,foot,.28,false);
   LegSection(knee,knee,.64,true);LegSection(ankle,ankle,.48,true);
  }
 }
 int historyCoat=-1;
 void DrawInsect(V x,V y,V z){
  int list=3;double size=BodyScale;
  if(replayFrame!=null){
   list=702;size=replayFrame.size;
   if(historyCoat!=replayFrame.coat){int old=shellKey;CompileInsect(replayFrame.coat,list);historyCoat=replayFrame.coat;shellKey=old;}
  }else if(Coat()!=shellKey)CompileInsect();
  bool grounded=!air&&!fall;
  if(grounded){z=normal;x=(heading-z*heading.Dot(z)).Unit;y=z.Cross(x).Unit;}
  glPushMatrix();glTranslated(pos.x,pos.y,pos.z);
  glMultMatrixd(new double[]{x.x,x.y,x.z,0,y.x,y.y,y.z,0,z.x,z.y,z.z,0,0,0,0,1});
  double tuck=Math.Sin(Pi*kick/.46);
  glRotated(24*tuck,0,-1,0);glScaled(.001*size,.001*size,.001*size);glCallList(list);DrawProbe(replayFrame==null?probe:0);
  glPushMatrix();glScaled(1-.16*tuck,1-.32*tuck,1-.56*tuck);if(grounded)WalkLegs(x,y);else glCallList(list+2);glPopMatrix();
  for(int side=-1;side<=1;side+=2){
   glPushMatrix();glTranslated(0,0,2);
   glRotated(side*(kick>0?5+tuck*(39+15*Math.Sin(time*50)):air?14+23*Math.Sin(68*time):5),1,0,0);
   if(replayFrame!=null?replayFrame.wide:Has(2))glScaled(1,1.24,1);glCallList(list+side);if(replayFrame!=null?replayFrame.gold:brood>=6){glBegin(1);ColorOf(0xffcc60,1);P(new V());P(new V(-4,side*10,0));glEnd();}glPopMatrix();
  }
  glPopMatrix();
 }
 void TestZoom(){
  AdjustZoom(-60);Check(zoom==0,"partial scroll");AdjustZoom(-60);Check(zoom==1,"wheel");
  V original=pos;pos=new V(-4,0,10);
  for(int i=1;i<stops.Length;i++){
   if(i>1)AdjustZoom(-120);Ease(1);Check(zoom==i&&boom==stops[i]&&CameraOffset().Len>stops[i],"camera stop "+i);
  }
  AdjustZoom(-1200);Ease(1);Check(zoom==6&&CameraOffset().Len>.16,"wide chase");pos=original;
  V saved=pos;pos=new V(8.11,0,.51);Check(CameraOffset().Len<.016,"wall");pos=saved;
  AdjustZoom(1800);Ease(1);Check(zoom==0&&CameraOffset().Len==0,"first person");
 }
}




