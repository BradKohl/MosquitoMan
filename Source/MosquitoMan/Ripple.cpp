#include "FlightMode.h"
#include "Camera/CameraComponent.h"
#include "Engine/Canvas.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

void AMosquitoPawn::LoadEffects(){
 FString Flags;
 if(FFileHelper::LoadFileToString(Flags,*(FPaths::ProjectSavedDir()/TEXT("Effects.txt")))&&Flags.TrimStartAndEnd().Len()==3){
  Flags.TrimStartAndEndInline();MuteBuzz=Flags[0]=='0';QuietScore=Flags[1]=='0';Ripples=Flags[2]!='0';
 }
}
void AMosquitoPawn::ToggleEffect(int I){
 if(I==3){
  MasterMute=!MasterMute;Note=MasterMute?TEXT("All sounds muted   /   K to restore"):TEXT("Sound mix restored");NoteTime=1.35f;
  return;
 }
 if(I==0)MuteBuzz=!MuteBuzz;
 if(I==1)QuietScore=!QuietScore;
 if(I==2)Ripples=!Ripples;
 const FString Flags=FString::Printf(TEXT("%d%d%d"),int(!MuteBuzz),int(!QuietScore),int(Ripples));
 FFileHelper::SaveStringToFile(Flags,*(FPaths::ProjectSavedDir()/TEXT("Effects.txt")),FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM);
}
void AMosquitoPawn::RippleTick(float RealDt){
 if(Slow<=0||!Ripples){PulseAge=ActorForce=0;LastMotion=-1;return;}
 if(PreviousRelative.Num()!=Subjects.Num()){PreviousRelative.Init(FVector::ZeroVector,Subjects.Num());LastMotion=-1;}
 double Step=FlightClock-LastMotion,Fastest=0;
 Wakes.Reset();FVector SourcePoint=DangerPoint;
 for(int I=0;I<Subjects.Num();I++){
  const auto& C=Subjects[I];FVector P=C.Core;
  if(C.Kind=="awake")P=C.Eye;
  else if(C.Track>0&&Motion.IsValidIndex(C.Track)){
   const auto& Track=Motion[C.Track];P=(Track.Rig?Track.Animated:Track.At(FlightClock)).TransformPosition(C.Core);
  }
  FVector Diff=P-GetActorLocation();
  if(LastMotion>=0&&Step>0&&Diff.Size()<9000&&Diff.GetSafeNormal().Dot(EyeCamera->GetForwardVector())>.32){
   const double Speed=(Diff-PreviousRelative[I]).Size()/Step;
   const double Weight=FMath::Clamp((Speed-1400.)/4800.,0.,1.)/(1.+.00025*Diff.Size());
   if(Weight>.045){
    int J=0;while(J<Wakes.Num()&&Wakes[J].W>Weight)J++;
    if(J<8){Wakes.Insert(FVector4(P,Weight),J);if(Wakes.Num()>8)Wakes.Pop();}
   }
   if(Weight>Fastest){Fastest=Weight;SourcePoint=P;}
  }
  PreviousRelative[I]=Diff;
 }
 LastMotion=FlightClock;
 const double Old=PulseAge;PulseAge+=RealDt;
 if(!Old||int(Old/.79)!=int(PulseAge/.79)||(ActorForce==0&&Fastest>.12)){
  EmitterPoint=SourcePoint;ActorForce=Fastest;
 }
 WavePower=FMath::Min(1.,FMath::Max3(VelocityMM.Size()/8000.,ActorForce,Threat>0?1.-Threat/.72:0.));
}

void AFlightHUD::DrawRipple(AMosquitoPawn* M){
 if(!M->Ripples||M->Slow<=0||M->Choosing)return;
 const double W=Canvas->SizeX,H=Canvas->SizeY,Power=M->WavePower;
 double T=FMath::Fmod(M->PulseAge,.79),Env=FMath::Min(1.,M->Slow*7.);
 double Beat=FMath::Exp(-T*10)+.63*FMath::Exp(-FMath::Abs(T-.155)*17);
 const auto* Camera=M->EyeCamera.Get();
 FVector Diff=M->EmitterPoint-M->GetActorLocation();
 double Focal=W*.5/FMath::Tan(UE_PI*M->FieldAngle/360.);
 double Depth=FMath::Max(20.,FMath::Abs(Diff.Dot(Camera->GetForwardVector())));
 double X=Focal*Diff.Dot(Camera->GetRightVector())/Depth,Y=-Focal*Diff.Dot(Camera->GetUpVector())/Depth;
 if(M->Threat>0){
  const double P=1-M->Threat/.36;
  const FVector Offset=(M->EscapeFrom-M->GetActorLocation())/260.;
  X=H*(.31*(1-P)+Offset.Dot(Camera->GetRightVector()));
  Y=H*(-.32+.47*P-Offset.Dot(Camera->GetUpVector()));
 }
 const double Fit=FMath::Max3(1.,FMath::Abs(X)/(.42*W),FMath::Abs(Y)/(.4*H));
 FVector2D Center(W*.5+X/Fit,H*.5+Y/Fit);
 DrawRect(FLinearColor(.006f,.056f,.13f,float(Env*(.105+.06*Beat))),0,0,W,H);
 for(int I=0;I<20;I++){
  const FLinearColor Shade(.002f,.007f,.033f,float(Env*(.23+.32*Beat)*FMath::Square(1.-I*.05)));
  double Dx=.01*W,Dy=.011*H;
  DrawRect(Shade,0,I*Dy,W,Dy);DrawRect(Shade,0,H-(I+1)*Dy,W,Dy);
  DrawRect(Shade,I*Dx,0,Dx,H);DrawRect(Shade,W-(I+1)*Dx,0,Dx,H);
 }
 for(const auto& Wake:M->Wakes){
  FVector P=Project(FVector(Wake));if(P.Z<=0)continue;
  for(int K=0;K<3;K++){
   double Age=FMath::Fmod(M->PulseAge*2.1+K/3.,1.),R=H*(.007+Age*(.041+.065*Wake.W));
   for(int I=0;I<32;I++){
    double A=I*UE_PI/16,B=A+UE_PI/16;
    DrawLine(P.X+R*FMath::Cos(A),P.Y+R*FMath::Sin(A),P.X+R*FMath::Cos(B),P.Y+R*FMath::Sin(B),FLinearColor(.17f,.84f,1,float(Env*(1-Age)*(.4+.57*Wake.W))),1.4f);
   }
  }
 }
 for(int J=0;J<5;J++){
  const double Age=T-J*.095;if(Age<0)continue;
  double R=H*(.034+Age*(.93+.31*Power));
  for(int I=0;I<128;I++){
   double A=I*UE_PI/64.,B=(I+1)*UE_PI/64.;
   FVector2D N(FMath::Cos(A),FMath::Sin(A)),U=Center+N*R,V=Center+FVector2D(FMath::Cos(B),FMath::Sin(B))*R;
   if(U.X<-.05*W||U.X>1.05*W||U.Y<-.05*H||U.Y>1.05*H)continue;
   float Alpha=float(Env*(1-Age/.8)*(.64+.36*Power)*(.72+.25*FMath::Sin(5*A-9*Age)));
   FLinearColor Tint=J?FLinearColor(1,.24f,.15f):FLinearColor(.23f,1,.93f);
   Tint.A=.13f*Alpha;DrawLine(U.X,U.Y,V.X,V.Y,Tint,H*.031);
   Tint.A=.32f*Alpha;DrawLine(U.X,U.Y,V.X,V.Y,Tint,H*.009);
   Tint.A=Alpha;DrawLine(U.X,U.Y,V.X,V.Y,Tint,H*.0024);
   if(I%4==0&&Power>.24){
    FVector2D Tip=U+N*(H*(.017+.035*Power));
    Tint.A*=.45f;DrawLine(U.X,U.Y,Tip.X,Tip.Y,Tint,H*.002);
   }
  }
 }
}
