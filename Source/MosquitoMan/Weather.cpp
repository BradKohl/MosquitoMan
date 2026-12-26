#include "FlightMode.h"
#include "DrawDebugHelpers.h"
#include "Components/DirectionalLightComponent.h"
#include "Components/SkyLightComponent.h"
#include "Components/ExponentialHeightFogComponent.h"
#include "Engine/World.h"
#include "Engine/Canvas.h"
#include "GameFramework/PlayerController.h"

void AMosquitoPawn::WeatherTick(){
 const FVector Here=GetActorLocation();
 bool Covered=Weather.sheltered;
 if(FlightClock>=NextRoof||FVector::DistSquared(Here,RoofPoint)>220.*220.){
  NextRoof=FlightClock+.12;RoofPoint=Here;
  FHitResult Hit;
  FCollisionQueryParams Params(SCENE_QUERY_STAT(SkyCover),false,this);
  Covered=GetWorld()->LineTraceSingleByChannel(Hit,Here+FVector(0,0,18),Here+FVector(0,0,12018),ECC_Visibility,Params);
  if(Covered&&Hit.GetComponent()){
   const auto& RoofTags=Hit.GetComponent()->ComponentTags;
   if(RoofTags.Contains(TEXT("water"))||RoofTags.Contains(TEXT("flow"))||RoofTags.Contains(TEXT("host"))||RoofTags.Contains(TEXT("pet")))Covered=false;
  }
 }
 const int Prior=Weather.region;
 bool WasCovered=Weather.sheltered;
 Weather.Update(FlightClock,HourOffset,Here.X*.001,Here.Y*.001,Covered);
 if(Prior!=Weather.region||Weather.front<.025)StormWarn=false;
 if(!StormWarn&&Weather.front>.08){
  StormWarn=true;
  if(NoteTime<=0){
   Note=Weather.region==0?TEXT("Thunderstorm"):Weather.region==1?TEXT("Blizzard"):TEXT("Sandstorm");
   Note+=Covered?TEXT(" / Sheltered"):TEXT(" / Seek cover");NoteTime=3;
  }
 }else if(Weather.front>.2&&Covered&&!WasCovered&&NoteTime<=0){Note=TEXT("Sheltered");NoteTime=1.3f;}
 // Use depth-tested world streaks under cover. HUD rain would paint over walls.
 if((Covered||Weather.region==0)&&Weather.front>.005){
  const bool Rain=Weather.region==0,Snow=Weather.region==1;
  const FVector Speed=Rain?FVector(1000*Weather.rainX,1000*Weather.rainY,-10000):Snow?FVector(2300,1000,-1300):FVector(4400,1000,-370);
  const FVector Drift=Rain?FVector(1000*Weather.driftX,1000*Weather.driftY,-10000*FlightClock):Speed*FlightClock;
  const FVector View=GetControlRotation().Vector();
  const FColor Tint=Rain?FColor(163,205,244):Snow?FColor(235,250,255):FColor(255,192,93);
  FCollisionQueryParams Query(SCENE_QUERY_STAT(ExteriorStorm),false,this);
  auto Wrap=[](double Value,double Span){return Value-Span*FMath::FloorToDouble(Value/Span+.5);};
  for(int32 I=0;I<(Covered?900:2800)*Weather.front;++I){
   const FVector Offset(Wrap(I*17719.+Drift.X-Here.X,24000.),Wrap(I*23407.3+Drift.Y-Here.Y,24000.),Wrap(I*61113.+Drift.Z-Here.Z,8000.));
   if(Offset.Dot(View)<.3*Offset.Size())continue;
   const FVector P=Here+Offset;
   const FVector End=P+Speed*(Rain?.022:Snow?.012:.03);
   if(Covered&&GetWorld()->LineTraceTestByChannel(End,End+FVector(0,0,12000),ECC_Visibility,Query))continue;
   DrawDebugLine(GetWorld(),P,End,Tint,false,-1.f,0,Snow?22.f:6.f);
  }
 }
 if(FlightClock<LightRefresh&&Weather.flash<.01)return;
 LightRefresh=FlightClock+.12;
 const float Day=Weather.daylight,Storm=Weather.front;
 if(auto* Sun=OrbitSun.Get()){
  Sun->SetWorldRotation((-FVector(Weather.sunX,Weather.sunY,Weather.altitude)).Rotation());
  Sun->SetIntensity(float((.12+5.88*Day)*(1-.72*Storm)+Weather.flash*3));
  Sun->SetLightColor(FMath::Lerp(FLinearColor(1,.43f,.18f),FLinearColor(1,.94f,.81f),float(FMath::Clamp(Weather.altitude*1.6,0.,1.))));
 }
 if(auto* Fill=OrbitFill.Get()){
  Fill->SetIntensity(.19f+.78f*Day+float(Weather.flash)*1.2f);
  Fill->SetLightColor(FMath::Lerp(FLinearColor(.34f,.51f,1),FLinearColor::White,Day));
 }
 if(auto* Mist=StormFog.Get()){
  FLinearColor Base=FMath::Lerp(FLinearColor(.04f,.07f,.19f),FLinearColor(.54f,.61f,.78f),Day);
  FLinearColor Tint=Weather.region==1?FLinearColor(.81f,.92f,1):Weather.region==2?FLinearColor(.93f,.5f,.13f):FLinearColor(.18f,.24f,.39f);
  Mist->SetFogInscatteringColor(FMath::Lerp(Base,Tint,Storm));
  Mist->SetFogDensity(.005f+.042f*Storm);Mist->SetStartDistance(6200.f-4900.f*Storm);
 }
}
double AMosquitoPawn::WeatherAudio(){
 WeatherSeed=1664525u*WeatherSeed+1013904223u;
 double Noise=(WeatherSeed>>8)/8388608.-1;
 WindSound+=(Noise-WindSound)*(Weather.region==0?.31:.065);
 WeatherBass+=(WindSound-WeatherBass)*.016;
  // 24 kHz environmental bed. Filtered hiss, individual drops and grains, distant calls.
  NatureTime+=1.0/24000;
  double dusk=1-Weather.daylight,open=Weather.sheltered?.22:1;
  double breeze=WindSound*(56+26*FMath::Sin(NatureTime*1.67));
  double phase=NatureTime-6.8*FMath::Floor(NatureTime/6.8);
  double trill=FMath::Sin(26400*NatureTime)*FMath::Max(0.,FMath::Sin(148*NatureTime))*FMath::Max(0.,FMath::Sin(4.1*NatureTime));
  double call=phase<1.3?FMath::Sin(2380*NatureTime+12*FMath::Sin(phase*6))*FMath::Pow(FMath::Sin(phase*7.25),4.):0;
  double wild=dusk*(trill*136+call*143);
  if(Noise>.996)Grain=1;
  Grain*=Weather.region==0?.978:.87;
  double gust=1+.32*FMath::Sin(NatureTime*2.3)+.16*FMath::Sin(NatureTime*.57);
  double storm=Weather.region==0?WindSound*1270+Grain*Noise*2400:
   Weather.region==1?WeatherBass*6400+WindSound*1320+FMath::Sin(NatureTime*1330+22*FMath::Sin(NatureTime*1.4))*103:
   WindSound*2230+Noise*Grain*3520;
  return open*(breeze+wild*(1-Weather.front))+storm*gust*(Weather.front*(Weather.sheltered?.36:1.09))+WeatherBass*Weather.rumble*25400;
}
void AFlightHUD::StormView(AMosquitoPawn* Pilot){
 const auto& Sky=Pilot->Weather;
 const float W=Canvas->SizeX,H=Canvas->SizeY,T=Pilot->FlightClock,A=Sky.strength;
 if(Sky.altitude<0)DrawRect(FLinearColor(.003f,.016f,.06f,float(.31*(1-Sky.daylight))),0,0,W,H);
 if(Sky.flash>.01)DrawRect(FLinearColor(.7f,.81f,1,float(Sky.flash*(Sky.sheltered?.08:.32))),0,0,W,H);
 if(A<.005f)return;
 bool Rain=Sky.region==0,Snow=Sky.region==1;
 DrawRect(Rain?FLinearColor(.07f,.14f,.24f,.19f*A):Snow?FLinearColor(.69f,.86f,1,.33f*A):FLinearColor(.82f,.39f,.07f,.39f*A),0,0,W,H);
 if(Rain&&Sky.flash>.01){
  FVector2D P(W*.67,0);
  for(int J=1;J<=10;J++){
   FVector2D Q=P+FVector2D(FMath::Sin(J*43.)*W*.035-H*.012,H*.039);
   DrawLine(P.X,P.Y,Q.X,Q.Y,FLinearColor(.9f,.9f,1,float(Sky.flash)),2.5f);P=Q;
  }
 }
 if(Rain)return; // World-space drops already follow the wind.
 auto Wrap=[](double D){return D-FMath::FloorToDouble(D);};
 for(int I=0;I<560*A;I++){
  double X=W*Wrap(I*.61803+T*(Snow?.27:.62)+.036*FMath::Sin(I+T));
  double Y=H*Wrap(I*.37329+T*(Snow?.34:.054)+.013*FMath::Cos(.44*I+T));
  if(Snow)DrawRect(FLinearColor(.9f,.97f,1,A*.81f),X,Y,2+I%4,2+I%4);
  else DrawLine(X,Y,X+18,Y+2,FLinearColor(1,.7f,.27f,.46f*A),1.3f);
 }
}
