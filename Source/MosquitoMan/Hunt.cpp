#include "FlightMode.h"
#include "DrawDebugHelpers.h"
#include "Engine/World.h"
#include "Components/PrimitiveComponent.h"

void AMosquitoPawn::Defenses(float Dt){
 const FVector Here=GetActorLocation(),Z=FVector::UpVector;
 const double T=FlightClock;
 Mood=0;Counter.Reset();
 for(auto& C:Subjects){
  if(C.Kind!="awake")continue;
  auto& A=C.Hunt;
  if(T-A.Last>5)A.Anger=FMath::Max(0.,A.Anger-Dt*.145);
  if(A.Anger<1.65)A.Lit=false;
  if(A.Anger<2.65)A.Set=false;
  if(C.SleepUntil>T)A.Focus=A.Shot=-99;
  Mood=FMath::Max(Mood,A.Anger);
  if(A.Anger<1.65&&T-A.Shot>1.65)continue;
  FCollisionQueryParams Query(SCENE_QUERY_STAT(HuntGear),false,this);
  auto Place=[&](double Sign){
   FVector P=C.Eye+Motion[C.Track+1].Animated.TransformVectorNoScale(FVector(-420,340*Sign,0));
   FHitResult Hit;
   if(GetWorld()->LineTraceSingleByChannel(Hit,P,P-Z*2100.,ECC_Visibility,Query))return Hit.ImpactPoint+Z*85.;
   return FVector(P.X,P.Y,85);
  };
  if(A.Focus>T&&FVector::Dist(Here,C.Eye)<3700){
   if(A.Anger>=2&&!A.Lit){A.Candle=Place(1);A.Lit=true;Note=TEXT("Citronella lit");NoteTime=2;}
   if(A.Anger>=3&&!A.Set){A.Trap=Place(-1);A.Set=true;Note=TEXT("UV trap armed");NoteTime=2;}
  }
  auto Open=[&](FVector P){return GuardTime<=0&&!GetWorld()->LineTraceTestByChannel(P,Here,ECC_Visibility,Query);};
  for(int Index=0;Index<2;Index++){
   const bool UV=Index==1;
   if(UV?!A.Set:!A.Lit)continue;
   const FVector P=UV?A.Trap:A.Candle,D=Here-P;
   const double R=D.Size();
   if(R>12000)continue;
   const FColor Tint=UV?FColor(161,85,255):FColor(255,198,43);
   DrawDebugCylinder(GetWorld(),P-Z*80.,P+Z*80.,67,12,Tint,false,-1,0,12);
   DrawDebugSphere(GetWorld(),P+Z*100.,UV?57:30,8,UV?FColor::Cyan:FColor::Orange,false,-1,0,9);
   for(int I=0;I<22;I++){
    double U=FMath::Fmod(I/22.+T*(UV?.85:.45),1.);
    FVector Radial(FMath::Sin(I+6*U),FMath::Cos(I+6*U),0);
    DrawDebugPoint(GetWorld(),P+Z*(100+U*(UV?230:720))+Radial*(UV?560*(1-U):480*U),3,Tint);
   }
   if(!UV&&R<1120&&Open(P)){
    Energy=FMath::Max(0.f,float(Energy-Dt*.12/Reserve()*(1-R/1120)));Counter=TEXT("CITRONELLA / LEAVE THE HAZE");
   }
   if(UV&&R<860&&Open(P)){
    if(Flying)VelocityMM-=D.GetSafeNormal()*(Dt*7000*(1-R/860));
    Counter=TEXT("UV TRAP / PULL AWAY");
    if(R<320)Danger(P);
    if(R<160){Health-=Dt*1.6f/Reserve();if(Health<=0)Cause=TEXT("UV trap");}
   }
  }
  double Age=T-A.Shot;
  if(Age<0||Age>1.65)continue;
  FHitResult Hit;
  double Limit=GetWorld()->LineTraceSingleByChannel(Hit,A.Origin,A.Origin+A.Jet*3200.,ECC_Visibility,Query)?Hit.Distance:3200.;
  if(Age<.65)DrawDebugLine(GetWorld(),A.Origin,A.Origin+A.Jet*Limit,FColor::Orange,false,-1,0,5);
  else{
   FVector U,V;A.Jet.FindBestAxisVectors(U,V);
   for(int I=0;I<90;I++){
    double X=Limit*FMath::Fmod(I*.618+Age*2.8,1.);
    if(X>(Age-.65)*9000)continue;
    DrawDebugPoint(GetWorld(),A.Origin+A.Jet*X+(U*FMath::Sin(I*7.)+V*FMath::Cos(I*7.))*(100+X*.115),6,FColor(179,246,96));
   }
  }
  FVector D=Here-A.Origin;
  double Along=D.Dot(A.Jet);
  if(Along<0||Along>Limit||(D-A.Jet*Along).Size()>140+.145*Along||!Open(A.Origin))continue;
  Counter=TEXT("BUG SPRAY / DODGE SIDEWAYS");
  if(Age>.38&&Age<.65)Danger(A.Origin);
  if(Age>=.65&&Along<(Age-.65)*9000){Health-=Dt*.82f/Reserve();if(Health<=0)Cause=TEXT("Bug spray");}
 }
}

void AFlightHUD::HuntFace(double Mood){
 if(Mood<=.01)return;
 const float T=Mood*.2f;
 const FLinearColor Ink(.015f,.008f,.021f),White(1,.94f,.76f);
 auto Oval=[&](float X,float Y,float RX,float RY,FLinearColor Color){
  for(int I=-int(RY);I<=int(RY);I++){
   float Span=RX*FMath::Sqrt(FMath::Max(0.f,1-I*I/(RY*RY)));
   DrawRect(Color,X-Span,Y+I,2*Span,1.1f);
  }
 };
 Oval(48,48,36,36,White);Oval(48,48,34,34,Ink);
 Oval(48,48,31,31,FLinearColor(1,.68f-.62f*T,.18f-.14f*T));
 for(int S:{-1,1}){
  Oval(48+S*12,46,8,8-T*2,White);Oval(48+S*10,46,4,4,Ink);
  DrawLine(48+S*3,31+11*T,48+S*21,36-6*T,Ink,5);
 }
 if(Mood<1)Oval(48,61,3,4,Ink);
 else if(Mood>=4){Oval(48,63,13,8,Ink);DrawRect(White,40,58,16,3);Oval(48,66,7,3,FLinearColor(1,.08f,.14f));}
 else for(int I=-11;I<11;I++)DrawLine(48+I,60+(T-.2f)*I*I*.09f,49+I,60+(T-.2f)*(I+1)*(I+1)*.09f,Ink,3);
}
