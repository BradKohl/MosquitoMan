using System;
using System.IO;
using System.Runtime.InteropServices;
partial class Flight {
 [DllImport("opengl32")] static extern void glPushMatrix();
 [DllImport("opengl32")] static extern void glPopMatrix();
 [DllImport("opengl32")] static extern void glMultMatrixd(double[] m);
 [DllImport("opengl32")] static extern void glScaled(double x,double y,double z);
 readonly double[] stops={0,.044,.061,.082,.11};
 int zoom,wheel;
 double boom;
 void AdjustZoom(int delta){
  if(menu)return;
  wheel+=delta;
  zoom=Math.Max(0,Math.Min(4,zoom-wheel/120));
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
  double safe=1;
  foreach(var b in yard){
   V d=pos-b.p;
   if(Math.Abs(d.x)>b.h.x+.15||Math.Abs(d.y)>b.h.y+.15||Math.Abs(d.z)>b.h.z+.15)continue;
   int n=(int)Math.Ceiling(boom/.003);
   for(int j=1;j<=n&&j<=safe*n;j++){
    V normalOut;
    if(b.Gap(pos+offset*((double)j/n),out normalOut)<.006*BodyScale){safe=(j-1.0)/n;break;}
   }
  }
  return offset*safe;
 }
 void CompileInsect(){
  string[] rows=File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","insect.csv"));
  for(int group=-1;group<=2;group++){
   glNewList(3+group,4864);
   foreach(string row in rows){
    var t=row.Split(',');if(int.Parse(t[0])!=group)continue;
    int color=Convert.ToInt32(t[1],16);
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
 void DrawInsect(V x,V y,V z){
  glPushMatrix();glTranslated(pos.x,pos.y,pos.z);
  glMultMatrixd(new double[]{x.x,x.y,x.z,0,y.x,y.y,y.z,0,z.x,z.y,z.z,0,0,0,0,1});
  double tuck=Math.Sin(Pi*kick/.46);
  glRotated(24*tuck,0,-1,0);glScaled(.001*BodyScale,.001*BodyScale,.001*BodyScale);glCallList(3);
  glPushMatrix();glScaled(1-.16*tuck,1-.32*tuck,1-.56*tuck);glCallList(5);glPopMatrix();
  for(int side=-1;side<=1;side+=2){
   glPushMatrix();glTranslated(0,0,2);
   glRotated(side*(kick>0?5+tuck*(39+15*Math.Sin(time*50)):air?14+23*Math.Sin(68*time):5),1,0,0);
   if(Has(2))glScaled(1,1.24,1);glCallList(3+side);if(brood>=6){glBegin(1);ColorOf(0xffcc60,1);P(new V());P(new V(-4,side*10,0));glEnd();}glPopMatrix();
  }
  glPopMatrix();
 }
 void TestZoom(){
  AdjustZoom(-60);Check(zoom==0,"partial scroll");AdjustZoom(-60);Check(zoom==1,"wheel");
  AdjustZoom(-1200);Ease(1);Check(zoom==4&&CameraOffset().Len>.1,"shoulder");
  V saved=pos;pos=new V(8.11,0,.51);Check(CameraOffset().Len<.016,"wall");pos=saved;
  AdjustZoom(1800);Ease(1);Check(zoom==0&&CameraOffset().Len==0,"first person");
 }
}




