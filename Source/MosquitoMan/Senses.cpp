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
constexpr double HalfAngle=.64;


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
 Alert=0;Tracking=false;
 FCollisionQueryParams Query(SCENE_QUERY_STAT(Sight),false,this);
 const double SightRange=3600.*(.38+.62*Weather.daylight)*(1-.55*Weather.front);
 const double EarRange=2400.*(1-.71*Weather.front);
 for(auto& A:FoodWeb.animals){
  if(A.kind=="honey"||FlightClock<A.hide||!Motion.IsValidIndex(A.id))continue;
  const auto& Track=Motion[A.id];
  const FTransform Pose=Track.Rig?Track.Animated:Track.At(FlightClock);
  const FVector Origin=Pose.TransformPosition(A.eye*1000.),Ray=Here-Origin;
  const double D=Ray.Size()*.001;
  const bool Draw=HeatVision&&ShowCones&&(A.group!=1||A.kind==TEXT("worm"));
  if(D>FMath::Max(A.visual,A.audio)+(Draw?3.:0.)){
   if(A.notice>0)FoodWeb.Observe(A,Dt,FlightClock,0,0);
   continue;
  }
  FVector Ahead=Pose.TransformVectorNoScale(A.axis),Right=FVector::CrossProduct(FVector::UpVector,Ahead).GetSafeNormal();
  bool Seen=false,Audible=false;
  for(int Channel=0;Channel<2;Channel++){
   const double Angle=Channel?1.22:A.angle,Length=Channel?A.audio:A.visual,Split=Channel?1.36:A.split;
   if(Length<=0)continue;
   for(int Sign:{-1,1}){
    FVector Axis=Ahead*FMath::Cos(Split)+Right*(Sign*FMath::Sin(Split));
    if(D<Length&&Ray.GetSafeNormal().Dot(Axis)>FMath::Cos(Angle)){if(Channel)Audible=true;else Seen=true;}
    if(Draw){
     FVector U,V;Axis.FindBestAxisVectors(U,V);
     FVector Prev=Origin;
     FColor Tint=Channel?FColor(54,170,255):A.notice>.55?FColor(255,82,64):FColor(255,206,97);
     for(int J=0;J<=20;J++){
      double F=J*UE_PI/10;
      FVector Edge=Origin+(Axis*FMath::Cos(Angle)+(U*FMath::Cos(F)+V*FMath::Sin(F))*FMath::Sin(Angle))*(1000.*Length);
      if(J)DrawDebugLine(GetWorld(),Prev,Edge,Tint,false,-1.f,0,1.25f);
      if(J%5==0)DrawDebugLine(GetWorld(),Origin,Edge,Tint,false,-1.f,0,1.25f);
      Prev=Edge;
     }
    }
    if(!Split)break;
   }
  }
  bool Blocked=false;
  if(Seen||Audible){
   FCollisionQueryParams Test=Query;
   for(int J=0;J<A.count;J++)if(auto* Node=Motion[A.id+J].Node.Get()){
    for(const auto& Child:Node->GetAttachChildren())if(auto* Part=Cast<UPrimitiveComponent>(Child))Test.AddIgnoredComponent(Part);
   }
   Blocked=GetWorld()->LineTraceTestByChannel(Origin,Here,ECC_Visibility,Test);
  }
  double Level=Dash>.46?1.9:Flying?(QuietFlight?.09:.36+.85*FMath::Min(1.,VelocityMM.Size()/3000.)):FMath::Min(.32,VelocityMM.Size()/3600.);
  double Vision=Seen&&!Blocked?Recognition()*(.53+.66*FMath::Min(1.,VelocityMM.Size()/2000.))*(1-.7*D/A.visual):0;
  double Sound=Audible?Level*Loudness()*(Blocked?.12:1)*(1-D/A.audio):0;
  double Gain=GuardTime>0||(EchoTime>0&&FVector::Dist(Origin,Lure)<3000)?0.:1./(1+.28*Rank(3));
  const double HeardAt=A.heard;
  FoodWeb.Observe(A,Dt,FlightClock,Gain*Vision,Gain*Sound);
  if(A.heard!=HeardAt&&NoteTime<=0){Note=A.kind.ToUpper()+(Sound>Vision?TEXT(" HEARD YOU!"):TEXT(" SPOTTED YOU!"));NoteTime=1;}
 }

 for(auto& C:Subjects){
  if(C.Kind!=TEXT("awake")||C.SleepUntil>FlightClock||GuardTime>0)continue;
  C.Memory=FMath::Max(0.,C.Memory-.04*Dt);
  if(!Motion.IsValidIndex(C.Track+1))continue;
  const auto& Head=Motion[C.Track+1].Animated;
  FVector V=Here-C.Eye,Axis=Head.TransformVectorNoScale(FVector(-.97,0,-.244)).GetSafeNormal();
  const double Distance=V.Size();
  bool Visible=Distance<SightRange&&V.GetSafeNormal().Dot(Axis)>FMath::Cos(HalfAngle)
    &&!GetWorld()->LineTraceTestByChannel(C.Eye,Here,ECC_Visibility,Query);
  double Rate=(.58+.54*FMath::Min(1.,VelocityMM.Size()/2000.)+(Flying?.19:0.))*(1-.65*Distance/SightRange)/(1+.24*Rank(3));
  double Heard=0;
  for(int Sign:{-1,1}){
   const FVector Ear=Head.TransformPosition(FVector(0,(C.Track>=620&&C.Track<740?109:153)*Sign,0));
   const FVector Out=Head.TransformVectorNoScale(FVector(.18,Sign,-.12)).GetSafeNormal();
   const FVector Delta=Here-Ear;
   if(Delta.Size()<EarRange&&Delta.GetSafeNormal().Dot(Out)>FMath::Cos(.9)){
    const double Noise=Dash>.46?1.9:Flying?(QuietFlight?.09:.36+.85*FMath::Min(1.,VelocityMM.Size()/3000.)):FMath::Min(.32,VelocityMM.Size()/3600.);
    const bool Muffled=GetWorld()->LineTraceTestByChannel(Ear,Here,ECC_Visibility,Query);
    Heard=FMath::Max(Heard,Noise*Loudness()*(Swarm>=15?.8:1.)*(1.-Delta.Size()/EarRange)*(Muffled?.12:1.)/(1.+.3*Rank(3)));
   }
   if(HeatVision&&ShowCones&&Distance<11000){
    FVector A,B;Out.FindBestAxisVectors(A,B);
    FVector Prev=Ear;
    for(int I=0;I<=32;I++){
     const double T=I*UE_PI/16.;
     const FVector Boundary=Ear+(Out*FMath::Cos(.9)+(A*FMath::Cos(T)+B*FMath::Sin(T))*FMath::Sin(.9))*EarRange;
     const FColor Blue(43,157,255);
     if(I>0)DrawDebugLine(GetWorld(),Prev,Boundary,Blue,false,-1.f,0,1.8f);
     if(I%8==0&&I<32)DrawDebugLine(GetWorld(),Ear,Boundary,Blue,false,-1.f,0,1.8f);
     Prev=Boundary;
    }
   }
  }
  const bool Felt=Feeding&&Flow==4&&BittenTrack==C.Track;
  double Signal=EchoTime>0&&FVector::Dist(C.Eye,Lure)<3000?0.:((Visible?Rate*Recognition():0.)+Heard)*(1.+.18*C.Memory+.48*Paranoia()+.52*C.Wary)*(C.Chills>FlightClock?.65:1.);
  if(Felt)Signal+=1.12/(1.+.24*Rank(3));
  C.Notice=FMath::Clamp(C.Notice+Dt*(Signal>.08?Signal:-.77),0.,1.);
  const bool Fooled=EchoTime>0&&FVector::Dist(C.Eye,Lure)<3000;
  auto& Hunt=C.Hunt;
  if(!Fooled&&(Visible||Heard>.08||Felt)){
   if(C.Notice>=.72){
    if(Visible||Felt){
     Hunt.Mark=Here;Hunt.Seen=FlightClock;Hunt.Focus=FlightClock+3.5;
     Hunt.Anger=FMath::Max(1.,Hunt.Anger);Tracking=true;
    }else if(FlightClock-Hunt.Seen>.6){
     Hunt.Mark=Here+FVector(420*FMath::Sin(C.Phase),420*FMath::Cos(C.Phase),160);Hunt.Focus=FlightClock+1.4;
    }
    C.CheckUntil=FMath::Max(C.CheckUntil,Hunt.Focus);
   }
   Hunt.Irritate(FlightClock,Dt*((Visible?.34:0)+FMath::Min(Heard,1.)*.26+(Felt?.24:0)));
   if(Hunt.Anger>=4&&Visible&&FlightClock-Hunt.Seen<.1&&FlightClock>=Hunt.Cool&&Distance<3150){
    Hunt.Origin=C.Eye;Hunt.Jet=V.GetSafeNormal();Hunt.Shot=FlightClock;Hunt.Cool=FlightClock+(Hunt.Anger>=4.8?2.5:4);
   }
  }
  if(!Fooled&&(Visible||Heard>.08||Felt)&&C.Notice>=1&&Distance<1180&&Threat<=0&&(Visible||Felt||!GetWorld()->LineTraceTestByChannel(C.Eye,Here,ECC_Visibility,Query))){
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
  if(C.Kind=="damselfly")continue;


  const FWindPose* Track=C.Track&&Pilot->Motion.IsValidIndex(C.Track)?&Pilot->Motion[C.Track]:nullptr;
  const auto Pose=Track?(Track->Rig?Track->Animated:Track->At(Clock)):FTransform::Identity;
  const bool Standing=C.Kind=="awake"&&Pilot->Motion.IsValidIndex(C.Track+1);
  const FVector Center=Standing?Pilot->Motion[C.Track+1].Animated.GetLocation():Pose.TransformPosition(C.Core);
  const double Distance=FVector::Dist(Camera,Center);
  const double Scale=FMath::Min(1.,C.Radius*.0038);
  auto Front=[](double T){
   double Cycle=FMath::FloorToDouble(T/13.),X=FMath::Min(1.,(T-Cycle*13.)/2.);
   return Cycle+X*X*(3.-2.*X);
  };
  auto Drift=[&](FVector P,double Age){
   double U=Clock-.00012*P.Y-.000045*P.X-4.;
   return FVector(Pilot->Weather.windX,Pilot->Weather.windY,Pilot->Weather.windZ)*(320*Age)+FVector(220+160*FMath::Sin(.00007*P.Y),840,105)*(Front(U)-Front(U-Age));
  };
  FVector Last[2]={Center,Center};
  bool Connected=false,Blocked=false;
  for(int I=0;I<C.Trail.Num();I++){
   const auto& D=C.Trail[(C.Head+C.Trail.Num()-I)%C.Trail.Num()];
   double Age=Clock-D.Time,F=Age/6.5;
   if(F>=1||Age<0)break;
   if(FVector::DistSquared(Camera,D.Point)>13000.*13000.){Connected=false;continue;}
   FVector P=D.Point+Drift(D.Point,Age)+FVector::UpVector*(Scale*F*(130+340*D.Still));
   double Range=FVector::Dist(Camera,P);
   if(Range>=11000||(P-Camera).Dot(Forward)<150){Connected=false;continue;}
   if(I%5==0||(!Connected&&!Blocked))Blocked=GetWorld()->LineTraceTestByChannel(Camera,P,ECC_Visibility,Q);
   if(Blocked){Connected=false;continue;}
   double A=D.Time*3.4+C.Phase+.68*Age+F*D.Still*7;
   FVector Curl=FVector(FMath::Cos(A),FMath::Sin(A),.65*FMath::Cos(A*1.37))*(Scale*(19+38*F+31*D.Still));
   float Alpha=float(.57*(1-F)*FMath::Min(1.,(11000.-Range)/3000.)*(1+.22*D.Still));
   for(int J=0;J<2;J++){
    FVector Next=P+(J?-Curl:Curl);
    if(Connected&&FVector::DistSquared(Next,Last[J])<1600.*1600.){
     FVector From=Project(Last[J]),To=Project(Next);
     DrawLine(From.X,From.Y,To.X,To.Y,J?FLinearColor(1,.52f,.025f,Alpha):FLinearColor(.035f,1,.48f,Alpha),float((J?1.2:1.6)*(1+.26*D.Still)));
    }
    Last[J]=Next;
   }
   Connected=true;
  }
  if(Distance>17000||(Center-Camera).Dot(Forward)<-2000)continue;
  const double Fade=FMath::Clamp((17000.-Distance)/6000.,0.,1.)*FMath::Min(1.,Distance/(C.Radius*1.25));
  const int Steps=1+FMath::CeilToInt(FVector::Dist(C.Core,C.End)/(C.Radius*1.15));
  for(int I=0;I<Steps;++I){
   FVector Pos=Center+(Standing?Pose.GetLocation()-FVector(0,0,170)-Center:Pose.TransformVectorNoScale(C.End-C.Core))*(double(I)/FMath::Max(1,Steps-1));
   FHitResult H;
   if(GetWorld()->LineTraceSingleByChannel(H,Camera,Pos,ECC_Visibility,Q)&&FVector::Dist(H.ImpactPoint,Pos)>C.Radius*1.1)continue;
   Halo(Pos,C.Radius*1.78,FLinearColor(1.f,.012f,.042f,float(Fade*(.28+.08*FMath::Sin(6*Clock+C.Phase)))));
  }
  double Still=C.Trail.Num()?C.Trail[C.Head].Still:0.;
  FVector Mouth=C.Human?C.Nose:Pose.TransformPosition(C.Nose);
  bool Ill=C.Chills>Clock,Occluded=false;
  for(int I=0;I<42;I++){
   double F=I/42.,Age=F*(2.2+.65*Still),T=Clock-Age;
   double A=C.Phase+2.3*T+F*(5+5*Still)+(I%3)*2*UE_PI/3;
   double R=F*(100+95*Still+60*FMath::Sin(5*T+C.Phase));
   FVector Mist=Mouth+FVector(R*FMath::Cos(A),R*FMath::Sin(A),Age*(Ill?430.:340.)+40*F*FMath::Sin(T*7))*Scale+Drift(Mouth,Age);
   if(I%3==0)Occluded=GetWorld()->LineTraceTestByChannel(Camera,Mist,ECC_Visibility,Q);
   if(Occluded)continue;
   double Puff=.25+.75*FMath::Pow(.5+.5*FMath::Cos(3.7*T+C.Phase),3.);
   Halo(Mist,(48+175*F)*Scale*(1+.14*Still),FLinearColor(Ill?.68f:.38f,.84f,Ill?.34f:1.f,float(Fade*(1-F)*Puff*(Ill?.48:.32)*(1+.24*Still))));
  }
 }
}
