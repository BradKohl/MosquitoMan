#include "FlightMode.h"
#include "Components/PrimitiveComponent.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

double AMosquitoPawn::Paranoia()const{
 int32 Known=0;
 for(int I=0;I<11;I++)Known+=(Discoveries>>I)&1;
 return FMath::Min(1.,(Swarm+2.*Known+1.5*(Generation-1))/42.);
}
void AMosquitoPawn::ReadPeople(){
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/gestures.csv")));
 for(auto& Row:Rows){
  TArray<FString> Cells;Row.ParseIntoArray(Cells,TEXT(","),false);
  if(Cells.Num()!=72)return;
  auto& Frame=Gesture.AddDefaulted_GetRef();
  for(auto& Cell:Cells)Frame.Add(FCString::Atod(*Cell));
 }
 for(auto& C:Subjects)if(C.Kind=="awake"||C.Kind=="sleeper"){
  C.HomeEye=C.Eye;C.HomeNose=C.Nose;C.Human=true;
 }
 PeopleTick(0,true);
}
void AMosquitoPawn::Bitten(UPrimitiveComponent* Part){
 BittenTrack=-1;if(!Part)return;
 for(const auto& A:Wildlife)for(int J=0;J<A.Count;J++)
  if(Motion[A.Id+J].Node.Get()==Part->GetAttachParent())FoodWeb.Bite(A.Id,FlightClock,Flow==4);
 for(auto& C:Subjects)if(C.Human){
  const bool Nap=C.Kind=="sleeper";
  for(int I=C.Track;I<C.Track+(Nap?1:12);++I){
   if(!Motion.IsValidIndex(I)||Motion[I].Node.Get()!=Part->GetAttachParent())continue;
   BittenTrack=C.Track;
   if(Flow==4){C.Notice=FMath::Max(.68,C.Notice);C.CheckUntil=FlightClock+5;}
   if(FlightClock<C.NextBite)return;
   C.NextBite=FlightClock+3.8;C.Brushed=false;
   C.Wary=FMath::Min(1.,C.Wary+(Flow==4?.65:.32));
   C.Itch=FlightClock+(Flow==4?(Nap?.92:.76):Nap?5.4:2.05-.7*Paranoia()-.5*C.Wary);
   C.CheckUntil=C.Itch+4;C.Notice=FMath::Min(.95,C.Notice+(Flow==4?0.:.28));
   for(auto& Other:Subjects)if(&Other!=&C&&Other.Kind=="awake"&&FVector::Dist(C.Eye,Other.Eye)<6000)Other.Wary=FMath::Min(1.,Other.Wary+.13);
   if(++C.Bites%2==0&&FlightClock>=C.ChillLock){
    C.Chills=FlightClock+14;C.ChillLock=FlightClock+38;Note=TEXT("Meadow chills");NoteTime=2;
   }else{Note=Nap?TEXT("Sleeper stirring"):TEXT("Itch   /   Move before they scratch");NoteTime=1.3f;}
   return;
  }
 }
}
void AMosquitoPawn::PeopleTick(float Dt,bool Init){
 if(Gesture.Num()!=448)return;
 const double T=FlightClock,Stress=Paranoia();
 for(auto& C:Subjects)if(C.Human){
  const bool Prone=C.Kind=="sleeper",Chair=C.Core.Z<1500;
  const int Count=Prone?1:12;
  if(!Motion.IsValidIndex(C.Track+Count-1))continue;
  const double Age=T-C.Itch;
  const bool Rub=Age>=0&&Age<1.65,Sick=C.Chills>T,Nap=C.SleepUntil>T;
  C.Wary=FMath::Max(0.,C.Wary-Dt*.009);
  if(!C.Brushed&&Rub&&Age>.45){
   C.Brushed=true;
   for(int I=0;I<Count;++I)if(!Flying&&!Nap&&Ride.IsValid()&&Ride.Get()==Motion[C.Track+I].Node.Get()){
    Feeding=CanPierce=Falling=false;Flying=true;VelocityMM=Surface*1550.+FVector(0,0,880);
    Grace=.17f;Dash=.1f;Ride.Reset();Note=TEXT("Brushed off");NoteTime=1;break;
   }
  }
  auto& Base=Motion[C.Track];
  if(Prone){
   const double Stir=Rub?38*FMath::Sin(9*Age)*FMath::Sin(PI*Age/1.65):0;
   FVector Shift(0,Stir,4*FMath::Sin(2*T)+FMath::Abs(Stir)*.5);
   Base.Rig=true;Base.Animated=FTransform(Shift);C.Eye=C.HomeEye+Shift;C.Nose=C.HomeNose+Shift;
  }else{
   if(!Nap&&!Rub)C.WalkClock+=Dt*(Sick?.52:1.);
   const auto Root=Base.At(C.WalkClock);
   const double U=FMath::Fmod(C.WalkClock+((C.Track-60)/26)*7.,18.);
   const double Risk=Stress+C.Wary;
   const bool Scan=T<C.CheckUntil||C.Notice>.36||FMath::Fmod(T+C.Phase,16.-5*Risk)<1.8+Risk;
   const int Mode=Nap?6:Rub?4:Sick&&FMath::Fmod(T+C.Phase,3.)<1.35?5:Scan?2:Chair&&FMath::Fmod(T+C.Phase,10.)<2.4?3:!Chair&&U>=5&&U<12?1:0;
   const double Rate=Mode==1?1.07:Mode==4?1.55:Mode==5?1.35:Mode==2?.48+.22*Risk:.29;
   const double F=(Mode==1?C.WalkClock:T)*Rate*32;
   const int J=int(F)%32,First=((Chair?7:0)+Mode)*32;
   auto Value=[&](int K){
    if(!Chair&&!Nap&&!Rub&&U>=5&&U<12&&K>=12&&K<48){
     const double Step=C.WalkClock*1.07*32;
     return FMath::Lerp(Gesture[32+int(Step)%32][K],Gesture[32+(int(Step)+1)%32][K],Step-int(Step));
    }
    return FMath::Lerp(Gesture[First+J][K],Gesture[First+(J+1)%32][K],F-int(F));
   };
   for(int I=0;I<12;I++){
    auto& Bone=Motion[C.Track+I];const int K=6*I;
    FVector P=FVector(C.Core.X,C.Core.Y,0)+1000.*FVector(Value(K),Value(K+1),Value(K+2));
    FQuat Q=Root.GetRotation()*FQuat(FVector::UpVector,Value(K+3))*FQuat(FVector::RightVector,Value(K+4))*FQuat(FVector::ForwardVector,Value(K+5));
    const FTransform Prev=Bone.Animated;
    Bone.Animated.Blend(Prev,FTransform(Q,Root.TransformPosition(P)),Init?1.:1.-FMath::Exp(-Dt*14.));
    Bone.Rig=true;
   }
   const auto& Head=Motion[C.Track+1].Animated;
   C.Eye=Head.TransformPosition(FVector(-162,0,25));C.Nose=Head.TransformPosition(FVector(-176,0,-54));
  }
 }
}
