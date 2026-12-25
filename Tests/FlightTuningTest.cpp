#include "../Source/MosquitoMan/FlightTuning.h"
#include <cassert>
#include <cstdio>
#include <cmath>
#include <initializer_list>
int main(){
 using namespace FlightTuning;
 assert(Device(true,false,false,false)==Deck);
 assert(Device(false,true,true,false)==Air);
 assert(Device(false,false,false,true)==Portable);
 assert(Device(false,false,false,false)==Desktop);
 assert(Select(Air,Balanced,false).width==1600);
 assert(Select(Air,Quality,false).cap==30);
 assert(Select(Deck,Balanced,false).width==1152);
 assert(Select(Desktop,Balanced,false).cap==120);
 for(int d=1;d<=4;d++)for(int p=0;p<3;p++){
  auto a=Select(d,p,false),b=Select(d,p,true);
  assert(b.cap==30&&b.detail<=a.detail);
  assert(Scale(a.width,800)<=100&&Scale(a.width,7680)>=40);
 }
 assert(Stick(.08f)==0 && Stick(-1.f)<-.99f && Stick(.5f)>0);
 assert(Rate(.006f,0,.01f,1)==0&&Rate(.05f,.05f,.01f,1)==0);
 for(int fps:{30,60,120}){
  float total=0;for(int i=0;i<fps;i++)total+=Rate(1.f,0,1.f/fps,1);
  assert(std::abs(total-57.29578f)<.001f);
 }
 std::puts("PASS: profile selection, all 12 modes, saver, scale, stick, gyro bias and frame independence");
}
