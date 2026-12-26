using System;
using System.Collections.Generic;
partial class Flight{
 readonly Body wildFloor=new Body("waste,000000,0,0,0,200000000,200000000,200000000");
 static bool WildCell(double x,double y){
  return y< -530||y>=146||Math.Abs(x+.01)>=(y< -90?160:120);
 }
 V WildNode(double x,double y){
  double edge=0;
  if(y<=-90&&(Math.Abs(x)>=160||y<=-530)){
   int i=(int)Math.Max(0,Math.Min(80,(x+160)/4)),j=(int)Math.Min(110,(-90-y)/4);
   edge=ridge[i+j*81].z;
  }
  return new V(x,y,Frontier.Height(x,y,edge));
 }
 double gx=double.NaN,gy;V ga,gb,gc,gd;
 public double WasteGap(V q,out V n){
  double x=Math.Floor(q.x/4)*4,y=Math.Floor((q.y+90)/4)*4-90;
  n=Z;if(!WildCell(x,y))return 999;
  if(gx!=x||gy!=y){gx=x;gy=y;ga=WildNode(x,y);gb=WildNode(x+4,y);gc=WildNode(x,y+4);gd=WildNode(x+4,y+4);}
  if(q.y-y>=q.x-x){n=(gd-gc).Cross(ga-gc).Unit*(-1);return (q-gc).Dot(n);}
  n=(ga-gb).Cross(gd-gb).Unit*(-1);return (q-gb).Dot(n);
 }
 readonly int[] tileX=new int[81],tileY=new int[81];
 readonly bool[] tiled=new bool[81];
 void WildFace(V a,V b,V c){
  V normal=(b-a).Cross(c-a).Unit;
  ColorOf(Frontier.Tint(a.x,a.y,a.z),.68+.44*normal.Dot(new V(-.42,.44,.78)));Tri(a,b,c);
 }
 void DrawWastes(V eye,V ahead){
  int cx=(int)Math.Floor(eye.x/48),cy=(int)Math.Floor((eye.y+90)/48);
  for(int j=cy-4;j<=cy+4;j++)for(int i=cx-4;i<=cx+4;i++){
   int k=((i%9+9)%9)+9*((j%9+9)%9),list=40000+k;
   if(!tiled[k]||tileX[k]!=i||tileY[k]!=j){
    tileX[k]=i;tileY[k]=j;tiled[k]=true;
    glNewList(list,4864);glBegin(4);
    V[] p=new V[169];
    for(int l=0;l<169;l++)p[l]=WildNode(i*48+4*(l%13),j*48-90+4*(l/13));
    for(int l=0;l<156;l++)if(l%13<12&&WildCell(p[l].x,p[l].y)){
     WildFace(p[l],p[l+1],p[l+14]);WildFace(p[l],p[l+14],p[l+13]);
    }
    glEnd();glEndList();
   }
   if((new V(i*48+24,j*48-66,30)-eye).Dot(ahead)>-130)glCallList(list);
  }
 }
}
