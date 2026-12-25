#include "FlightMode.h"
#include "Engine/World.h"
#include "Engine/Canvas.h"
#include "Engine/Texture2D.h"
#include "GameFramework/PlayerController.h"
#include "Camera/PlayerCameraManager.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"
#include "DrawDebugHelpers.h"

namespace {
constexpr double SightRange=3600., HalfAngle=.64;
FVector BirdPosition(double Clock){
 return FVector(-6000*FMath::Sin(Clock*.75),500*FMath::Sin(Clock*1.5),520*FMath::Sin(Clock*2.));
}

}
void AMosquitoPawn::LoadSubjects(){
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/creatures.csv")));
 for(const FString& Row:Rows){
  TArray<FString> Col;Row.ParseIntoArray(Col,TEXT(","));
  if(Col.Num()!=15)continue;
  auto Point=[&](int32 I){return FVector(FCString::Atod(*Col[I]),FCString::Atod(*Col[I+1]),FCString::Atod(*Col[I+2]))*1000.;};
  FMeadowSubject C;
  C.Kind=FName(*Col[0]);C.Track=FCString::Atoi(*Col[14]);C.Eye=Point(1);C.Nose=Point(4);C.Core=Point(7);C.End=Point(11);
  C.Radius=FCString::Atod(*Col[10])*1000.;C.Phase=Subjects.Num()*2.399;
  Subjects.Add(C);
 }
}
void AMosquitoPawn::Detect(float Dt){
 const FVector Here=GetActorLocation();
 Alert=0;
 FCollisionQueryParams Query(SCENE_QUERY_STAT(Sight),false,this);
 for(auto& C:Subjects){
  if(C.Kind!=TEXT("awake")||C.SleepUntil>FlightClock||GuardTime>0)continue;
  C.Memory=FMath::Max(0.,C.Memory-.04*Dt);
  if(!Motion.IsValidIndex(C.Track+1))continue;
  const auto& Head=Motion[C.Track+1].Animated;
  FVector V=Here-C.Eye,Axis=Head.TransformVectorNoScale(FVector(-.97,0,-.244)).GetSafeNormal();
  const double Distance=V.Size();
  bool Visible=Distance<SightRange&&V.GetSafeNormal().Dot(Axis)>FMath::Cos(HalfAngle)
    &&!GetWorld()->LineTraceTestByChannel(C.Eye,Here,ECC_Visibility,Query);
  double Rate=(.58+.54*FMath::Min(1.,VelocityMM.Size()/2000.)+(Flying?.19:0.))*(1-.65*Distance/SightRange)/(1+.24*Traits[3]);
  double Heard=0;
  for(int Sign:{-1,1}){
   const FVector Ear=Head.TransformPosition(FVector(0,153*Sign,0));
   const FVector Out=Head.TransformVectorNoScale(FVector(.18,Sign,-.12)).GetSafeNormal();
   const FVector Delta=Here-Ear;
   if(Delta.Size()<2400.&&Delta.GetSafeNormal().Dot(Out)>FMath::Cos(.9)){
    const double Noise=Dash>.46?1.9:Flying?(QuietFlight?.09:.36+.85*FMath::Min(1.,VelocityMM.Size()/3000.)):FMath::Min(.32,VelocityMM.Size()/3600.);
    const bool Muffled=GetWorld()->LineTraceTestByChannel(Ear,Here,ECC_Visibility,Query);
    Heard=FMath::Max(Heard,Noise*Loudness()*(Swarm>=15?.8:1.)*(1.-Delta.Size()/2400.)*(Muffled?.12:1.)/(1.+.3*Traits[3]));
   }
   if(HeatVision&&ShowCones&&Distance<11000){
    FVector A,B;Out.FindBestAxisVectors(A,B);
    FVector Prev=Ear;
    for(int I=0;I<=32;I++){
     const double T=I*UE_PI/16.;
     const FVector Boundary=Ear+(Out*FMath::Cos(.9)+(A*FMath::Cos(T)+B*FMath::Sin(T))*FMath::Sin(.9))*2400.;
     const FColor Blue(43,157,255);
     if(I>0)DrawDebugLine(GetWorld(),Prev,Boundary,Blue,false,-1.f,0,1.8f);
     if(I%8==0&&I<32)DrawDebugLine(GetWorld(),Ear,Boundary,Blue,false,-1.f,0,1.8f);
     Prev=Boundary;
    }
   }
  }
  const bool Felt=Feeding&&Flow==4&&BittenTrack==C.Track;
  double Signal=EchoTime>0&&FVector::Dist(C.Eye,Lure)<3000?0.:((Visible?Rate*Recognition():0.)+Heard)*(1.+.18*C.Memory+.48*Paranoia()+.52*C.Wary)*(C.Chills>FlightClock?.65:1.);
  if(Felt)Signal+=1.12/(1.+.24*Traits[3]);
  C.Notice=FMath::Clamp(C.Notice+Dt*(Signal>.08?Signal:-.77),0.,1.);
  if((Visible||Heard>.08||Felt)&&C.Notice>=1&&Distance<1180&&Threat<=0){
   C.CheckUntil=FlightClock+3;C.Memory=FMath::Min(3.,C.Memory+1);Threat=.36f;EscapeFrom=Here;C.Notice=.18;SwatSource=C.Eye;
  }
  Alert=FMath::Max(Alert,float(C.Notice));
  if(!HeatVision||!ShowCones||Distance>11000)continue;
  const FVector Side=FVector::UpVector.Cross(Axis).GetSafeNormal(),Vertical=Axis.Cross(Side);
  const FColor Tint=C.Notice>.72?FColor(255,62,27):C.Notice>.1?FColor(255,165,40):FColor(255,222,135);
  FVector Previous=C.Eye;
  for(int32 I=0;I<=36;I++){
   const double Angle=UE_PI*I/18.;
   FVector Ray=Axis*FMath::Cos(HalfAngle)+(Side*FMath::Cos(Angle)+Vertical*FMath::Sin(Angle))*FMath::Sin(HalfAngle);
   FVector Boundary=C.Eye+Ray*SightRange;
   FHitResult Hit;
   if(GetWorld()->LineTraceSingleByChannel(Hit,C.Eye,Boundary,ECC_Visibility,Query))Boundary=Hit.ImpactPoint;
   if(I>0){
    DrawDebugLine(GetWorld(),Previous,Boundary,Tint,false,-1.f,0,1.9f);
    if(I%9==0)DrawDebugLine(GetWorld(),C.Eye,Boundary,Tint,false,-1.f,0,1.4f);
   }
   Previous=Boundary;
  }
 }
}
void AFlightHUD::DrawSenses(AMosquitoPawn* Pilot){
 if(!Pilot->HeatVision||!Pilot->ShowSenses||Pilot->Choosing)return;
 auto* PC=GetOwningPlayerController();
 if(!PC||!PC->PlayerCameraManager)return;
 if(!MistSprite){
  TArray64<uint8> Bytes;
  for(int Y=0;Y<64;++Y)for(int X=0;X<64;++X){
   const double A=FMath::Max(0.,1.-FMath::Sqrt(FMath::Square(X-31.5)+FMath::Square(Y-31.5))/32.);
   Bytes.Add(255);Bytes.Add(255);Bytes.Add(255);Bytes.Add(uint8(255*A*A));
  }
  MistSprite=UTexture2D::CreateTransient(64,64,PF_B8G8R8A8,NAME_None,Bytes);
  if(!MistSprite)return;
  MistSprite->UpdateResource();
 }
 const FVector Camera=PC->PlayerCameraManager->GetCameraLocation(),Forward=PC->PlayerCameraManager->GetCameraRotation().Vector();
 const double Focal=Canvas->SizeX*.5/FMath::Tan(UE_PI*Pilot->FieldAngle/360.);
 const double Clock=Pilot->FlightClock;
 FCollisionQueryParams Q(SCENE_QUERY_STAT(Scent),false,Pilot);
 auto Halo=[&](const FVector& Center,double Radius,FLinearColor Color){
  const double Depth=(Center-Camera).Dot(Forward);
  if(Depth<20)return;
  const FVector Screen=Project(Center);
  float R=FMath::Min(float(Canvas->SizeY)*.58f,float(Focal*Radius/Depth));
  if(Screen.X< -R||Screen.X>Canvas->SizeX+R||Screen.Y< -R||Screen.Y>Canvas->SizeY+R)return;
  DrawTexture(MistSprite,Screen.X-R,Screen.Y-R,2*R,2*R,0,0,1,1,Color,BLEND_Additive);
 };
 for(const auto& C:Pilot->Subjects){
  bool Bird=C.Kind==TEXT("bird");
  const FVector Offset=Bird?Pilot->BirdOffset:FVector::ZeroVector;
  const FWindPose* Track=C.Track&&Pilot->Motion.IsValidIndex(C.Track)?&Pilot->Motion[C.Track]:nullptr;
  const auto Pose=Track?(Track->Rig?Track->Animated:Track->At(Clock)):FTransform::Identity;
  const bool Standing=C.Kind=="awake"&&Pilot->Motion.IsValidIndex(C.Track+1);
  const FVector Center=Standing?Pilot->Motion[C.Track+1].Animated.GetLocation():Pose.TransformPosition(C.Core)+Offset;
  const double Distance=FVector::Dist(Camera,Center);
  if(Distance>(Pilot->Gene(5)?9000:17000)||(Center-Camera).Dot(Forward)<-2000)continue;
  const double Fade=FMath::Clamp((17000.-Distance)/6000.,0.,1.)*FMath::Min(1.,Distance/(C.Radius*1.25));
  const int Steps=1+FMath::CeilToInt(FVector::Dist(C.Core,C.End)/(C.Radius*1.15));
  for(int I=0;I<Steps;++I){
   FVector Pos=Center+(Standing?Pose.GetLocation()-FVector(0,0,170)-Center:Pose.TransformVectorNoScale(C.End-C.Core))*(double(I)/FMath::Max(1,Steps-1));
   FHitResult H;
   if(GetWorld()->LineTraceSingleByChannel(H,Camera,Pos,ECC_Visibility,Q)&&FVector::Dist(H.ImpactPoint,Pos)>C.Radius*1.1)continue;
   Halo(Pos,C.Radius*1.78,FLinearColor(1.f,.012f,.042f,float(Fade*(.28+.08*FMath::Sin(6*Clock+C.Phase)))));
  }
  const double Scale=FMath::Min(1.,C.Radius*.0038);
  bool Occluded=false;
  FVector Last[2]={FVector::ZeroVector,FVector::ZeroVector};
  bool Connected=false;
  int Count=Bird?76:24;
  for(int I=0;I<Count;++I){
   double F=double(I)/Count,Age=F*1.65,T=Clock-Age;
   FVector Origin=C.Kind=="skink"?Pose.TransformPosition(C.Nose):C.Breaths.Num()?C.Breaths[(C.Sample+36-int(Age*20))%36]:(Track?Track->At(T).TransformPosition(C.Nose):C.Nose)+(Bird?BirdPosition(T):FVector::ZeroVector);
   FVector Exhale=(C.Kind==TEXT("sleeper")||C.Kind==TEXT("infant"))?FVector::UpVector:Standing?Pilot->Motion[C.Track+1].Animated.TransformVectorNoScale(FVector(-1,0,-.2)):FVector(-1,0,.12);
   FVector Mist=Origin+Exhale*((1-FMath::Exp(-Age*4))*460.*Scale)+FVector(70*Age,340*Age+54*FMath::Sin(6*T+C.Phase)*F,200*Age+65*F*FMath::Sin(8*T+C.Phase));
   if(I%4==0)Occluded=GetWorld()->LineTraceTestByChannel(Camera,Mist,ECC_Visibility,Q);
   if(Occluded||(Mist-Camera).Dot(Forward)<30){Connected=false;continue;}
   if(Distance<11000){
    const double Twist=12*F+C.Phase+Clock*1.8;
    const FVector Curl=PC->PlayerCameraManager->GetCameraRotation().RotateVector(FVector(0,FMath::Cos(Twist),FMath::Sin(Twist)))*(Scale*(22+57*F));
    const float Alpha=float(Fade*(1-F)*.64*FMath::Min(1.,(11000.-Distance)/3000.));
    for(int J=0;J<2;J++){
     const FVector P=Mist+(J?-Curl:Curl);
     if(Connected&&FVector::DistSquared(P,Last[J])<850.*850.){
      const FVector A=Project(Last[J]),B=Project(P);
      DrawLine(A.X,A.Y,B.X,B.Y,J?FLinearColor(1,.52f,.025f,Alpha):FLinearColor(.035f,1,.48f,Alpha),J?1.2f:1.6f);
     }
     Last[J]=P;
    }
    Connected=true;
   }
   double Puff=.18+.82*FMath::Pow(.5+.5*FMath::Cos(3.7*T+C.Phase),3.);
   Halo(Mist,(59+173*F)*Scale,FLinearColor(C.Chills>Clock?.68f:.38f,.84f,C.Chills>Clock?.34f:1.f,float(Fade*(1-F)*Puff*(Bird?.225:.49))));
  }
 }
}

