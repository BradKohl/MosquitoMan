#pragma once
#include "CoreMinimal.h"
// Deterministic scalar terrain. Tests/SyncFrontier.js mirrors the sampler for Unreal.
struct Frontier {
 static double Outside(double x,double y){
  double dx=FMath::Max(0.,FMath::Abs(x)-160),dy=FMath::Max(0.,FMath::Max(y-146,-530-y));
  double wx=FMath::Max(0.,FMath::Max(-264-x,x+160)),wy=FMath::Max(0.,FMath::Abs(y)-62);
  return FMath::Sqrt(FMath::Min(dx*dx+dy*dy,wx*wx+wy*wy));
 }
 static double Ease(double v){v=FMath::Max(0.,FMath::Min(1.,v));return v*v*(3-2*v);}
 static double Hash(double x,double y){
  double h=FMath::Sin(157.31*x+97.17*y+413.3)*43758.5453;
  return h-FMath::FloorToDouble(h);
 }
 static double N(double x,double y,double period){
  x/=period;y/=period;
  double i=FMath::FloorToDouble(x),j=FMath::FloorToDouble(y),a=Ease(x-i),b=Ease(y-j);
  return (1-b)*(Hash(i,j)*(1-a)+Hash(i+1,j)*a)+b*(Hash(i,j+1)*(1-a)+Hash(i+1,j+1)*a);
 }
 static int Style(double x,double y){
  return (int)FMath::FloorToDouble(6*Hash(FMath::FloorToDouble((x+60)/240),FMath::FloorToDouble((y+120)/240)));
 }
 static double Land(int k,double x,double y,double n,double f,double s){
  if(k==0)return 1.2+f*.95+FMath::Max(0.,n-.56)*23;
  if(k==1)return 3+11*n+(1+FMath::Sin(x*.092+1.6*FMath::Sin(y*.044)+f*2))*(2+7*f);
  if(k==2)return 2+f*5+Ease((n-.38)*9)*31+Ease((n-.66)*16)*18+s;
  if(k==3)return 2+FMath::Pow(1-FMath::Abs(2*n-1),3.)*(36+f*57)+s*5;
  if(k==4)return 3+n*18+f*4+FMath::Exp(-FMath::Pow((f-.48)*11,2.))*15+s;
  return 1+f*5+FMath::FloorToDouble(9*n)*1.3+Ease((s-.6)*6)*(12+29*n);
 }
 static double Height(double x,double y,double edge){
  double d=Outside(x,y);
  if(d<=0)return edge;
  double n=N(x,y,85),f=N(x+231,y,32),s=N(x,y-11,12);
  double i=FMath::FloorToDouble((x+180)/240)*240-60,j=FMath::FloorToDouble((y+240)/240)*240-120;
  double a=Ease((x-i+42)/84),b=Ease((y-j+42)/84);
  double h=(1-b)*((1-a)*Land(Style(i-1,j-1),x,y,n,f,s)+a*Land(Style(i+1,j-1),x,y,n,f,s))+
                 b*((1-a)*Land(Style(i-1,j+1),x,y,n,f,s)+a*Land(Style(i+1,j+1),x,y,n,f,s));
  double coast=Ease(FMath::Max(FMath::Abs(x)-280,y-310)/52);
  if(y>145&&FMath::Abs(x)<280&&y<=310)h=-.03;
  else if(y>145)h*=coast;
  return edge+(h-edge)*Ease(d/68);
 }
 static int Tint(double x,double y,double h){
  if(y>145&&h<=.03)return 0x1c5971;
  int k=Style(x,y);
  if(k==0)return h<3?0xbac6bd:0x918981;
  if(k==1)return h>16?0xf3bb74:0xcb814d;
  if(k==2)return h>32?0xd37d56:0x924941;
  if(k==3)return h>29?0xe3f2fa:0x7496b0;
  if(k==4)return h>21?0x9c6555:0x524459;
  return h>18?0x575874:0x35354b;
 }
};
