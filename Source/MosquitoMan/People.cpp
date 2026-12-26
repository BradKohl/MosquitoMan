#include "FlightMode.h"
#include "Engine/World.h"
#include "Components/PrimitiveComponent.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

double AMosquitoPawn::Paranoia()const{
 int32 Known=0;
 for(int I=0;I<11;I++)Known+=(Discoveries>>I)&1;
 return FMath::Min(1.,(Swarm+2.*Known+1.5*(Generation-1))/42.);
}
void FNeighborhoodRoutine::Sample(double Clock,double T,int RainPct){
 int Lo=0,Hi=Points.Num()-1;
 while(Hi-Lo>1){int Mid=(Lo+Hi)/2;if(Points[Mid][1]<=Clock)Lo=Mid;else Hi=Mid;}
 const auto& A=Points[Lo];const auto& B=Points[Hi];
 double U=(Clock-A[1])/(B[1]-A[1]);Mode=int(A[6]);
 if(A[8]>0)for(double K=A[7];K<=A[8];K+=10){
  FWeatherModel Sky;Sky.rainFrequency=RainPct;Sky.Update(FMath::Max(0.,T-Clock+K),0,0,0,false);
  if(Sky.front>.18){Mode=0;Root=FTransform(FVector(A[9],A[10],A[11])*1000.);return;}
 }
 const double Angle=A[5]+U*FMath::FindDeltaAngleRadians(A[5],B[5]);
 Root=FTransform(FQuat(FVector::UpVector,Angle),1000.*FMath::Lerp(FVector(A[2],A[3],A[4]),FVector(B[2],B[3],B[4]),U));
}
void AMosquitoPawn::ReadPeople(){
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/gestures.csv")));
 TArray<FString> More;
 FFileHelper::LoadFileToStringArray(More,*(FPaths::ProjectContentDir()/TEXT("Yard/houseposes.csv")));Rows.Append(More);
 FFileHelper::LoadFileToStringArray(More,*(FPaths::ProjectContentDir()/TEXT("Yard/daily.csv")));
 for(const auto& Row:More){
  TArray<FString> Cells;Row.ParseIntoArray(Cells,TEXT(","),false);
  if(Cells.Num()!=12)continue;
  auto& Key=Schedules.FindOrAdd(FCString::Atoi(*Cells[0])).Points.AddDefaulted_GetRef();
  for(auto& Cell:Cells)Key.Add(FCString::Atod(*Cell));
 }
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
   C.Hunt.Irritate(FlightClock,Flow==4?1.1:.55);
   C.Wary=FMath::Min(1.,C.Wary+(Flow==4?.65:.32));
   C.Itch=FlightClock+(Flow==4?(Nap?.92:.76):Nap?5.4:2.05-.7*Paranoia()-.5*C.Wary);
   C.CheckUntil=C.Itch+4;C.Notice=FMath::Min(.95,C.Notice+(Flow==4?0.:.28));
   for(auto& Other:Subjects)if(&Other!=&C&&Other.Kind=="awake"&&FVector::Dist(C.Eye,Other.Eye)<6000)Other.Wary=FMath::Min(1.,Other.Wary+.13);
   if(++C.Bites%2==0&&FlightClock>=C.ChillLock){
    C.Hunt.Irritate(FlightClock,1.15);C.Chills=FlightClock+14;C.ChillLock=FlightClock+38;Note=TEXT("Meadow chills");NoteTime=2;
   }else{Note=Nap?TEXT("Sleeper stirring"):TEXT("Itch   /   Move before they scratch");NoteTime=1.3f;}
   return;
  }
 }
}
void AMosquitoPawn::PeopleTick(float Dt,bool Init){
 if(Gesture.Num()!=576)return;
 const double T=FlightClock,Stress=Paranoia();
 double Clock=FMath::Fmod(T+HourOffset,2160.);if(Clock<0)Clock+=2160;
 for(auto& Pair:Schedules){
  Pair.Value.Sample(Clock,T,Options.RainFrequency);
  if(Motion.IsValidIndex(Pair.Key)&&!Subjects.ContainsByPredicate([&](const auto& Actor){return Actor.Human&&Actor.Track==Pair.Key;})){auto& Rig=Motion[Pair.Key];Rig.Rig=true;Rig.Animated=Pair.Value.Root;}
 }
 for(auto& C:Subjects)if(C.Human){
  const bool Prone=C.Kind=="sleeper",Pupil=C.Track>=620&&C.Track<740,Chair=Pupil?C.Core.Z<1000:C.Core.Z<1500;
  const double BodySize=Pupil?.71:1.;FWeatherModel LocalSky;LocalSky.rainFrequency=Options.RainFrequency;LocalSky.Update(T,HourOffset,0,0,false);
  const int Count=Prone?1:12;
  if(!Motion.IsValidIndex(C.Track+Count-1))continue;
  const double Age=T-C.Itch;
  const bool Rub=Age>=0&&Age<1.65,Sick=C.Chills>T;
  const auto* Routine=Schedules.Find(C.Track);
  const bool Night=Routine?Routine->Mode==16:LocalSky.daylight<.17+.035*(C.Track%4);
  const bool Cover=!Routine&&(Night||LocalSky.front>.18)&&C.Track!=59&&C.Track!=164;
  FVector Destination=FVector::ZeroVector;
  if(Cover)Destination=Prone?(C.Track%26==84%26?FVector(4000,0,60):FVector::ZeroVector):FVector::ZeroVector;
  if(Cover&&!Prone){
   const FVector Anchor(C.Core.X,C.Core.Y,0),Offset=Motion[C.Track].At(C.WalkClock).TransformPosition(Anchor)-Anchor;
   Destination=(Chair?FVector(3220,-1020,60):FVector(4180,-3320,60))-Offset;
  }
  const FVector Toward=Destination-C.ShelterShift;
  C.ShelterShift+=Toward.GetSafeNormal()*FMath::Min(Toward.Size(),Dt*(LocalSky.front>.18?1950.:1100.));
  if(Night&&Toward.Size()<150&&!Rub&&T>C.CheckUntil){C.SleepUntil=FMath::Max(double(C.SleepUntil),T+.32);C.Notice=0;}
  const bool Nap=C.SleepUntil>T;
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
   Shift+=C.ShelterShift;Base.Rig=true;Base.Animated=FTransform(Shift);C.Eye=C.HomeEye+Shift;C.Nose=C.HomeNose+Shift;
  }else{
   auto& Hunt=C.Hunt;
   bool Locked=T<Hunt.Focus&&!Nap;
   if(Locked&&!Chair&&!Cover&&!Rub&&(!Routine||Routine->Mode==0)){
    FVector D=Hunt.Mark-C.Eye;D.Z=0;
    double Step=FMath::Min(FMath::Max(0.,D.Size()-720.),Dt*(860.+170*Hunt.Anger));
    if(Step>0&&Hunt.Shift.Size()<3400){
     FCollisionQueryParams Query(SCENE_QUERY_STAT(HuntWalk),false,this);
     for(int I=0;I<12;I++)if(auto* Node=Motion[C.Track+I].Node.Get())for(USceneComponent* Child:Node->GetAttachChildren())if(auto* Part=Cast<UPrimitiveComponent>(Child))Query.AddIgnoredComponent(Part);
     FVector Start=C.Eye-FVector(0,0,620),Low=Start-FVector(0,0,690),Test=D.GetSafeNormal()*(Step+350);
     if(!GetWorld()->LineTraceTestByChannel(Start,Start+Test,ECC_Visibility,Query)&&!GetWorld()->LineTraceTestByChannel(Low,Low+Test,ECC_Visibility,Query))Hunt.Shift+=D.GetSafeNormal()*Step;
    }
   }else Hunt.Shift-=Hunt.Shift.GetSafeNormal()*FMath::Min(Hunt.Shift.Size(),Dt*980.);
   const bool Chasing=Hunt.Shift.Size()>5||(Locked&&!Chair&&!Cover);
   if(!Cover&&!Nap&&!Rub&&!Chasing)C.WalkClock+=Dt*(Sick?.52:1.);
   auto Root=Routine?Routine->Root:Base.At(C.WalkClock);
   if(Routine)Root.AddToTranslation(-Root.TransformVectorNoScale(FVector(C.Core.X,C.Core.Y,0)));
   Root.AddToTranslation(C.ShelterShift+Hunt.Shift);
   const double U=FMath::Fmod(C.WalkClock+((C.Track-60)/26)*7.,18.);
   const double Risk=Stress+C.Wary;
   const bool Scan=T<C.CheckUntil||C.Notice>.36||FMath::Fmod(T+C.Phase,16.-5*Risk)<1.8+Risk;
   int Mode=Nap?6:Rub?4:Sick&&FMath::Fmod(T+C.Phase,3.)<1.35?5:Scan?2:Chair&&FMath::Fmod(T+C.Phase,10.)<2.4?3:!Chair&&(Toward.Size()>100||(!Cover&&(Pupil||(U>=5&&U<12))))?1:0;
   if(Routine&&(Routine->Mode>=7||(!Rub&&!Scan&&Mode!=5)))Mode=Routine->Mode;
   const bool Walking=Routine?(Routine->Mode==1||Routine->Mode==15):!Chair&&(Chasing||Toward.Size()>100||(!Cover&&(Pupil||(U>=5&&U<12))));
   const double Rate=Mode==14||Mode==15?.86:Mode==1?1.07:Mode==4?1.55:Mode==5?1.35:Mode==2?.48+.22*Risk:.29;
   const double F=(!Routine&&Mode==1&&Toward.Size()<=100?C.WalkClock:T)*Rate*32;
   const int J=int(F)%32,First=((!Routine&&(Chair||(Cover&&!Pupil&&Toward.Size()<150))?7:0)+Mode)*32;
   auto Value=[&](int K){
    if(Walking&&!Nap&&!Rub&&K>=12&&K<48){
     const double Step=(Routine||Chasing||Toward.Size()>100?T:C.WalkClock)*1.07*32;
     return FMath::Lerp(Gesture[32+int(Step)%32][K],Gesture[32+(int(Step)+1)%32][K],Step-int(Step));
    }
    return FMath::Lerp(Gesture[First+J][K],Gesture[First+(J+1)%32][K],F-int(F));
   };
   for(int I=0;I<12;I++){
    auto& Bone=Motion[C.Track+I];const int K=6*I;
    FVector P=FVector(C.Core.X,C.Core.Y,0)+1000.*BodySize*FVector(Value(K),Value(K+1),Value(K+2));
    FQuat Q=Root.GetRotation()*FQuat(FVector::UpVector,Value(K+3))*FQuat(FVector::RightVector,Value(K+4))*FQuat(FVector::ForwardVector,Value(K+5));
    if(Locked&&I==1&&Mode!=14&&Mode!=16){
     FVector AimAt=(Hunt.Mark-Root.TransformPosition(P)).GetSafeNormal();
     double Yaw=FMath::Atan2(-AimAt.Y,-AimAt.X)+(T-Hunt.Seen>.4?.26*FMath::Sin(T*5):0);
     Q=FQuat(FVector::UpVector,Yaw)*FQuat(FVector::RightVector,FMath::Clamp(FMath::Asin(AimAt.Z)+.246,-.94,1.13));
    }
    const FTransform Prev=Bone.Animated;
    Bone.Animated.Blend(Prev,FTransform(Q,Root.TransformPosition(P)),Init||Mode==17||Mode==15?1.:1.-FMath::Exp(-Dt*14.));
    Bone.Rig=true;
   }
   const auto& Head=Motion[C.Track+1].Animated;
   C.Eye=Head.TransformPosition(FVector(-162,0,25)*BodySize);C.Nose=Head.TransformPosition(FVector(-176,0,-54)*BodySize);
  }
 }
}
