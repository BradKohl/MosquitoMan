#pragma once
#include "CoreMinimal.h"
// Simulation seconds, metres, and degrees Fahrenheit. Tests/SyncWeather.js mirrors this in Unreal.
struct FWeatherModel {
 double daylight=1,altitude=.5,sunX=0,sunY=0,clock=16,front=0,strength=0,flash=0,rumble=0,windX=0,windY=0,windZ=0,govern=1;
 // Integrate the outside wind so gusts turn streaks without teleporting the rain field.
 double rainX=0,rainY=0,driftX=0,driftY=0,lastRain=-1;
 // Outdoor foliage keeps the fair-weather breeze even when the observer is indoors.
 double breezeX=.22,breezeY=.84;
 double Bend(double t,int band){
  double wave=1+.32*FMath::Sin(1.65*t+band)+.14*FMath::Sin(3.1*t+.7*band);
  return (band%2==0?.063:.033)*wave+(band%2==0?.009*FMath::Sin(11*t+band):0);
 }
 int rainFrequency=50;
 int region=0;
 bool sheltered=false;
 static double smooth(double t){
  double x=FMath::Min(1.,FMath::Max(0.,t));return x*x*(3-2*x);
 }
 void Update(double t,double offset,double x,double y,bool roof){
  double phase=(t+offset)/2160.0;
  clock=24*(phase-FMath::FloorToDouble(phase));
  double angle=(clock-6)*.261799387799;
  altitude=FMath::Sin(angle);sunX=-.91*FMath::Cos(angle);sunY=-.415*FMath::Cos(angle);
  daylight=smooth((altitude+.19)/.52);
  region=y< -238?2:y< -94?1:0;
  double period=239+region*28;
  if(region==0&&rainFrequency>0)period*=100.0/rainFrequency;
  double window=FMath::FloorToDouble(t/period),u=t-window*period;
  double start=55+23*FMath::Sin(1.78*window+region*2.13);
  double duration=88+17*FMath::Cos(window*2.4+region);
  double dt=u-start;
  front=smooth(dt/19)*smooth((duration-dt)/23);
  if(region==0&&rainFrequency==0)front=0;
  sheltered=roof;
  strength=roof?0:front;
  double wave=1.5*window+2.4*region+t*.039+.46*FMath::Sin(.31*t);
  double gust=(1+.28*FMath::Sin(2.31*t+.07*x)+.23*FMath::Sin(.57*t-.12*y))*front;
  double speed=region==0?1.7:region==1?2.65:3.25;
  rainX=FMath::Cos(wave)*speed*gust;rainY=FMath::Sin(wave)*speed*gust;
  double fair=1-front;
  breezeX=rainX+fair*(.22+.52*FMath::Sin(.21*t));
  breezeY=rainY+fair*(.84+.23*FMath::Sin(.37*t));
  double elapsed=t-lastRain;lastRain=t;
  if(region==0&&elapsed>0&&elapsed<.5){driftX+=rainX*elapsed;driftY+=rainY*elapsed;}
  windX=roof?0:rainX;windY=roof?0:rainY;
  if(roof)gust=0;
  windZ=(.37*FMath::Sin(3.1*t)-(region==2?0:.32))*gust;
  govern=1-strength*(region==0?.17:region==1?.24:.29);
  double seconds=t-12.7*FMath::FloorToDouble(t/12.7);
  flash=region==0?front*FMath::Exp(-seconds*6):0;
  rumble=region==0&&seconds>.69?front*FMath::Exp(-1.16*(seconds-.69))*(roof?.27:1):0;
 }
 double Ambient(double target){
  if(sheltered)return 74;
  if(region==0)return target-17*(1-daylight)-strength*30;
  if(region==1)return target-11*(1-daylight)-strength*24;
  return 54+67*daylight+strength*(daylight*30-12);
 }
 double Rate(double rate){
  return sheltered?.88:rate+strength*(region==0?.48:.55);
 }
};
