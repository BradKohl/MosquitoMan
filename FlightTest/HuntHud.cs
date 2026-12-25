using System;
partial class Flight {
 void Oval(double x,double y,double rx,double ry,int tint,double alpha=1){
  ColorOf(tint,1,alpha);
  V p=new V(x,y,0),last=p+new V(rx,0,0);
  for(int i=1;i<=32;i++){
   V next=p+new V(rx*Math.Cos(i*Pi/16),ry*Math.Sin(i*Pi/16),0);
   Tri(p,last,next);last=next;
  }
 }
 void Ink(double x,double y,double tx,double ty,double r,int tint){
  V p=new V(x,y,0),q=new V(tx,ty,0),n=Z.Cross(q-p).Unit*r;
  ColorOf(tint,1);Tri(p-n,p+n,q+n);Tri(p-n,q+n,q-n);
 }
 static readonly string[] timeGlyphs={
 "0111110000011100000111110","1000110010111001001010001","1111110000111101000011111","1111100100001000010000100",
 "1111010001111101010010010","0000000000111110000000000","1111100100001000010011111","1000111011101011000110001"};
 void HuntHud(int w,int h){
  const int ink=0x211527;
  if(slow>0){
   double k=Math.Min(4,Math.Max(2,w/320)),x=w*.5-35.5*k,y=99;
   Rect(x-12,y-6,k*71+26,k*5+17,0xef245a);
   Rect(x-14,y-9,k*71+26,k*5+17,0x1e102a);
   Rect(x-14,y-9,k*71+26,3,0xffb71e);
   const string letters="SKETR-IM";
   int j=0;
   foreach(char ch in "SKEETER-TIME"){
    string mask=timeGlyphs[letters.IndexOf(ch)];
    for(int i=0;i<25;i++)if(mask[i]=='1')Rect(x+(j*6+i%5)*k,y+(i/5)*k,k+.1,k+.1,0xffeb80);
    j++;
   }
  }
  if(mood<=.01)return;
  double t=mood/5,x0=48+(mood>4?Math.Sin(flightClock*22)*1.5:0),y0=48;
  int skin=0xffd27b-((int)(t*151)<<8)-(int)(t*62);
  Oval(x0+2,y0+3,36,36,ink,.72);
  Oval(x0,y0,36,36,0xfff0cb);Oval(x0,y0,34,34,ink);
  Oval(x0,y0,31,31,skin);Oval(x0,y0-5,27,24,0xffe19a,.29);
  for(int sign=-1;sign<=1;sign+=2){
   double cx=x0+12*sign;
   Oval(cx,y0-2,8.5,8-2*t,ink);
   Oval(cx,y0-2,7,6.5-2*t,0xfffbe3);
   Oval(cx-sign*2,y0-2,3.6,4.7-1.8*t,ink);
   Oval(cx-sign*2-1,y0-4,1.2,1.2,0xffffff);
   Ink(x0+sign*3,y0-17+11*t,x0+sign*21,y0-12-6*t,2.4,ink);
   Oval(x0+sign*19,y0+7,5,3,0xdf2445,t*.65);
  }
  if(mood<1)Oval(x0,y0+13,3,4,ink);
  else if(mood>=4){
   Oval(x0,y0+15,13,8,ink);Oval(x0,y0+18,7,3,0xf45662);
   Rect(x0-8,y0+10,16,3,0xfff6cf);
  }else for(int i=-11;i<11;i++)Ink(x0+i,y0+12+(t-.2)*i*i*.09,x0+i+1,y0+12+(t-.2)*(i+1)*(i+1)*.09,1.7,ink);
  if(mood>=3){
   for(int i=0;i<4;i++){
    double u=i*Pi/2+.26;
    Ink(x0+24+Math.Cos(u)*3,y0-24+Math.Sin(u)*3,x0+24+Math.Cos(u)*10,y0-24+Math.Sin(u)*10,2,0xda1436);
   }
  }
 }
}
