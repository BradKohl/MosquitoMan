#pragma once
// No engine dependencies. Units are degrees, seconds and physical pixels.
namespace FlightTuning {
enum { Automatic, Desktop, Air, Deck, Portable };
enum { Efficient, Balanced, Quality };
struct Plan { int width,cap,detail; };
inline int Device(bool steamDeck,bool macM4,bool mac,bool integrated){
 return steamDeck?Deck:macM4?Air:(mac||integrated)?Portable:Desktop;
}
inline Plan Select(int device,int preset,bool saver){
 static constexpr Plan configs[4][3]={
  {{1600,144,1},{1920,120,2},{2560,60,3}},
  {{1280,60,1},{1600,60,2},{1920,30,3}},
  {{960,60,0},{1152,60,1},{1280,40,2}},
  {{1152,60,0},{1440,60,1},{1600,30,2}}
 };
 if(device<Desktop||device>Portable)device=Portable;
 if(preset<Efficient||preset>Quality)preset=Balanced;
 if(saver)return {device==Deck?960:1280,30,0};
 return configs[device-1][preset];
}
inline float Scale(int target,int actual){
 const float pct=100.f*target/(actual>0?actual:target);
 return pct<40?40:pct>100?100:pct;
}
inline float Stick(float axis){
 const float a=axis<0?-axis:axis;
 if(a<=.12f)return 0;
 const float v=(a-.12f)/.88f;
 return (axis<0?-1.f:1.f)*v*(.38f+.62f*v);
}
inline float Rate(float radians,float bias,float dt,float multiplier){
 float d=radians-bias;
 if(d<.012f&&d>-.012f)return 0;
 if(d>6)d=6;
 if(d< -6)d=-6;
 return d*57.29578f*(dt>.05f?.05f:dt)*multiplier;
}
}
