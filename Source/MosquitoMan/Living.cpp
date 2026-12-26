#include "FlightMode.h"
#include "Components/InstancedStaticMeshComponent.h"
#include "Engine/OverlapResult.h"
#include "Engine/StaticMesh.h"
#include "Engine/World.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "PhysicsEngine/BodyInstance.h"

FTransform FWindPose::At(double Time) const{
 Time-=Delay;
 if(!Samples.Num())return FTransform::Identity;
 const double Index=FMath::Fmod(FMath::Fmod(Time*24.,double(Samples.Num()))+Samples.Num(),double(Samples.Num()));
 const int32 A=int32(Index)%Samples.Num();
 const FVector4 L=Samples[A],R=Samples[(A+1)%Samples.Num()];
 const double Alpha=Index-FMath::FloorToDouble(Index);
 FQuat Turn(FVector::UpVector,L.W+FMath::FindDeltaAngleRadians(L.W,R.W)*Alpha);
 if(Dive)Turn=Turn*FQuat(FVector::RightVector,-.78*FMath::Atan2((R.Z-L.Z)*24.,2500.));
 if(Rolls.Num())Turn=Turn*FQuat(FVector::ForwardVector,FMath::Lerp(Rolls[A],Rolls[(A+1)%Rolls.Num()],Alpha));
 const FVector Offset=FMath::Lerp(FVector(L.X,L.Y,L.Z),FVector(R.X,R.Y,R.Z),Alpha);
 const FVector Center=Pivot-Turn.RotateVector(Pivot)+Offset;
 if(Flutter!=0)Turn=Turn*FQuat(FVector::ForwardVector,Flutter);
 return FTransform(Gesture.GetRotation()*Turn,Gesture.TransformPosition(Center));
}
void AMosquitoPawn::ReadMotion(){
 Motion.Reset();Motion.AddDefaulted();
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/motion.csv")));
 for(const FString& Row:Rows){
  auto& Track=Motion.AddDefaulted_GetRef();
  TArray<FString> T;Row.ParseIntoArray(T,TEXT(","),false);
  auto M=[&](int I){return 1000.*FCString::Atod(*T[I]);};
  if(T.Num()<6)continue;
  const int Width=T[0]==TEXT("R")?5:4;if(Width==5)T.RemoveAt(0);
  Track.Pivot=FVector(M(0),M(1),0);
  for(int I=2;I+Width<=T.Num();I+=Width){
   Track.Samples.Emplace(M(I),M(I+1),M(I+2),FCString::Atod(*T[I+3]));
   if(Width==5)Track.Rolls.Add(FCString::Atod(*T[I+4]));
  }
 }
 TArray<FString> Actions;
 FFileHelper::LoadFileToStringArray(Actions,*(FPaths::ProjectContentDir()/TEXT("Yard/encounters.csv")));
 Wildlife.Reset();
 for(const auto& Row:Actions){
  TArray<FString> Cells;Row.ParseIntoArray(Cells,TEXT(","),false);
  if(Cells.Num()!=405)continue;
  auto& A=Wildlife.AddDefaulted_GetRef();
  for(const auto& Cell:Cells)A.Data.Add(FCString::Atod(*Cell));
  A.Id=int(A.Data[0]);A.Count=int(A.Data[1]);
  A.Local=FVector(A.Data[2],A.Data[3],A.Data[4])*1000.;
  A.Radius=A.Data[5]*1000.;A.Duration=A.Data[6];A.Rank=int(A.Data[7]);
  A.Next=.25+FMath::Fmod(A.Id*1.618,5.);
 }
 ReadHabitat();
}
void AMosquitoPawn::Encounters(){
 const double T=FlightClock;
 for(auto& A:Wildlife){
  for(int J=0;J<A.Count;J++){
   auto& M=Motion[A.Id+J];if(M.Paused&&FoodWeb.last>=0)M.Delay+=FMath::Clamp(T-FoodWeb.last,0.,1.);
   M.Gesture=FTransform::Identity;M.Flutter=0;
  }
  const auto& Base=Motion[A.Id];
  A.Point=Base.At(Base.Startled>=0?FMath::Clamp(T-Base.Startled,0.,3.999):T).TransformPosition(A.Local);
 }
 HabitatTick();
 for(int I=0;I<FoodWeb.n;I++){
  auto& A=Wildlife[I];auto& S=FoodWeb.animals[I];
  if(S.retreat||S.returning||T<A.Next||T<S.hide)continue;
  FWildPerformer* B=S.pal<0?nullptr:&Wildlife[S.pal];
  if(B&&(T<B->Start+B->Duration||FoodWeb.animals[S.pal].mood!=5))B=nullptr;
  if(B&&A.Turn%3!=2){
   FVector V=(B->Point-A.Point).GetSafeNormal2D();
   A.Begin(T,B->Rank>A.Rank?2:1,V);
   B->Begin(T+.21+.09*(B->Id%4),A.Rank>B->Rank?2:1,-V);
  }else A.Begin(T,0,FVector(FMath::Cos(A.Id+T),FMath::Sin(A.Id+T),0));
 }
 for(const auto& A:Wildlife){
  double Frame=(T-A.Start)*32/A.Duration;
  if(Frame<0||Frame>=32)continue;
  int N=int(Frame),K=8+4*(33*A.Mode+N);
  auto Sample=[&](int I){return FMath::Lerp(A.Data[K+I],A.Data[K+I+4],Frame-N);};
  FVector Shift=(A.Dir*Sample(0)+FVector::CrossProduct(FVector::UpVector,A.Dir)*Sample(1)+FVector::UpVector*Sample(2))*1000.;
  FQuat Twist(FVector::UpVector,Sample(3));
  double U=Frame/32,GestureEnvelope=FMath::Square(FMath::Sin(UE_PI*U)),Flutter=GestureEnvelope*FMath::Sin(8*UE_PI*U);
  for(int J=0;J<A.Count;J++){
   auto& M=Motion[A.Id+J];FVector D=Shift+M.Gesture.GetTranslation();
   if(J>0)switch(int(A.Data[404])){
    case 1:if(J==3)D.Z+=46*Flutter;break;
    case 2:D.Z+=65*Flutter;break;
    case 3:D.Z-=105*GestureEnvelope;break;
    case 4:if(J==1)D.Z-=84*GestureEnvelope;break;
    case 5:D.Z-=13*J*GestureEnvelope;break;
    case 6:M.Flutter=(J==1?-1:1)*Flutter*(A.Mode==0?.16:.32);break;
   }
   M.Gesture=FTransform(Twist,A.Point-Twist.RotateVector(A.Point)+D);
  }
 }
}
void AMosquitoPawn::AnimateForest(){
 Encounters();
 TSet<int32> Sleeping;
 for(const auto& S:FoodWeb.animals)if(S.asleep)Sleeping.Add(S.id);
 Flock.Reset();FlockBats.Reset();
 for(int32 TrackId:FlockTracks)if(!Sleeping.Contains(TrackId)&&Motion.IsValidIndex(TrackId)){Flock.Add(Motion[TrackId].At(FlightClock).GetLocation());FlockBats.Add(BatTracks.Contains(TrackId));}
 GliderJaws.Reset();
 for(auto& C:Subjects)if(Motion.IsValidIndex(C.Track)){
  auto& M=Motion[C.Track];
  if(C.Kind=="skink"){
   if(FlightClock-M.Startled>=4&&FVector::Dist(GetActorLocation(),C.Core)<950)M.Startled=FlightClock;
   if(FlightClock-M.Startled<4&&FVector::Dist(GetActorLocation(),M.Animated.TransformPosition(C.Core))<950)M.Startled=FMath::Max(M.Startled,FlightClock-1.);
   M.Rig=true;M.Animated=M.At(FMath::Min(3.999,FlightClock-M.Startled));
  }
  if(C.Kind=="glider"&&!Sleeping.Contains(C.Track))GliderJaws.Add(M.At(FlightClock).TransformPosition(C.Core+FVector(129,0,0)));
 }
 // Keep bounded simulation-time history for subjects outside the view too.
 for(auto& C:Subjects){
  double Dt=C.Trail.Num()?FlightClock-C.Trail[C.Head].Time:0.;
  if(C.Trail.Num()&&Dt>=0&&Dt<.06249)continue;
  if(Dt<0||Dt>.35)C.Trail.Reset();
  const auto& M=Motion[C.Track];
  FVector Point=C.Kind=="awake"?Motion[C.Track+1].Animated.GetLocation():(M.Rig?M.Animated:M.At(FlightClock)).TransformPosition(C.Core);
  if(!C.Trail.Num()||FVector::Dist(Point,C.Anchor)>FMath::Max(55.,C.Radius*.65)){C.Anchor=Point;C.Since=FlightClock;}
  if(C.Trail.Num()<104)C.Head=C.Trail.AddUninitialized();
  else C.Head=(C.Head+1)%104;
  C.Trail[C.Head]={Point,FlightClock,1.-FMath::Exp((C.Since-FlightClock)/16.)};
 }
 for(int I=1;I<=8&&Motion.IsValidIndex(I);++I){
  auto& Branch=Motion[I];const double Flex=Weather.Bend(FlightClock,I);
  Branch.Rig=true;
  Branch.Animated=FTransform(FVector(Weather.breezeX,Weather.breezeY,.08*FMath::Sin(3*FlightClock+I))*(1000*Flex));
 }
 for(auto& Track:Motion){
  if(Track.Flower){
   const double Phase=Track.Pivot.X*.00071+Track.Pivot.Y*.00039;
   const double Flex=.125*(1+.32*FMath::Sin(Phase-FlightClock*2.35)+.13*FMath::Sin(Phase*2.4-FlightClock*4.1));
   const FQuat Turn=FQuat::FindBetweenNormals(FVector::UpVector,FVector(Weather.breezeX*Flex,Weather.breezeY*Flex,1).GetSafeNormal());
   Track.Rig=true;
   Track.Animated=FTransform(Turn,Track.Pivot-Turn.RotateVector(Track.Pivot));
  }
  auto* Part=Track.Node.Get();if(!Part)continue;
  const FTransform Next=SharedPose(int(&Track-Motion.GetData()),Track.Rig?Track.Animated:Track.At(FlightClock));
  const bool Carry=!Flying&&!Falling&&Ride.Get()==Part;
  const FTransform Last=Part->GetRelativeTransform();
  Part->SetRelativeTransform(Next,false,nullptr,ETeleportType::TeleportPhysics);
  if(Carry){
   SetActorLocation(Next.TransformPosition(Last.InverseTransformPosition(GetActorLocation())));
   Surface=Next.TransformVectorNoScale(Last.InverseTransformVectorNoScale(Surface));
  }
 }
}
void AMosquitoPawn::SnapNearby(){
 const FVector Here=GetActorLocation();
 FCollisionQueryParams Q(SCENE_QUERY_STAT(Grab),false,this);
 TArray<FOverlapResult> Found;
 GetWorld()->OverlapMultiByChannel(Found,Here,FQuat::Identity,ECC_Visibility,FCollisionShape::MakeSphere(130.f*BodyScale),Q);
 double Best=130.*BodyScale+.001;
 FVector Target=Here;
 for(const auto& O:Found){
  UPrimitiveComponent* C=O.GetComponent();
  if(!C||!O.bBlockingHit)continue;
  const FBodyInstance* B=C->GetBodyInstance(NAME_None,false,O.ItemIndex);
  if(!B)continue;
  FVector Point;
  const double Gap=B->GetDistanceToBody(Here,Point);
  if(Gap<=0||Gap>=Best)continue;
  Best=Gap;Surface=(Here-Point).GetSafeNormal();Target=Point+Surface*(12.1*BodyScale);
 }
 if(Best<=130.*BodyScale){
  SetActorLocation(Target,true);Falling=false;VelocityMM=FVector::ZeroVector;Jumps=0;
 }
}
void AMosquitoPawn::SpawnSac(FVector P,float Dt){
 AwayFromSac=Draining&&(!OnPond||FVector::Dist(P,ActiveSac)>13*LayingScale);
 if(!PlaceEgg||!OnPond||Eggs>=10||AwayFromSac){
  if(Draining&&!Laid){Draining=false;Cycle=20.;}
  return;
 }
 if(!Draining){
  for(int I=0;I<Sacs.Num();I++)if(FVector::Dist(P,Sacs[I])<FMath::Max(26.f*BodyScale,SacSizes[I])){
   Feedback=.7f;BlockedEgg=true;return;
  }
  if(!ReadyEgg())return;
  Feedback=0;BlockedEgg=false;ActiveSac=P;LayingScale=BodyScale;Draining=true;
 }
 Cycle=FMath::Min(25.,Cycle+Dt);
 const int32 Count=FMath::Min(10,FMath::FloorToInt((Cycle-20.)*2.+1.e-6));
 if(Laid>=Count)return;
 if(!SpawnMesh){
  auto* Yard=GetWorld()->SpawnActor<AActor>();
  SpawnMesh=NewObject<UInstancedStaticMeshComponent>(Yard);Yard->SetRootComponent(SpawnMesh);
  SpawnMesh->SetStaticMesh(LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Sphere.Sphere")));
  SpawnMesh->SetCollisionEnabled(ECollisionEnabled::NoCollision);SpawnMesh->RegisterComponent();
  if(auto* Mat=SpawnMesh->CreateDynamicMaterialInstance(0))Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor(1,.72f,.24f));
 }
 if(!Laid){
  SacSizes.Add(26.f*LayingScale);Sacs.Add(ActiveSac);Nest=ActiveSac+FVector::UpVector*180.;Full=false;
 }
 while(Laid<Count){
  const int Col=Laid<4?0:Laid<7?-1:1;
  const int Row=Laid<4?Laid:(Laid-4)%3;
  const double X=Col==0?(Row%2?-1:1)*(.5+Row/2):Row-1;
  FVector Spot=ActiveSac+FVector(2.28*X,2.04*Col,1.59)*LayingScale;
  SpawnMesh->AddInstance(FTransform(FQuat::Identity,Spot,FVector(.0218,.0218,.033)*LayingScale),true);
  ++Laid;
 }
 if(Laid==10){
  ++Eggs;Laid=0;Draining=false;Cycle=0;Feedback=1.25f;Nursery(ActiveSac);
 }
}

void AMosquitoPawn::Hatch(){
 if(Royal){Royal=false;Respawn();Health=.5f;Cause=TEXT("Hunger");return;}
 SaveExpedition();FixedPos=false;Equipped=Stacks=0;Cloak=AfterTime=CoolBurn=0;TapBoost=-20;PrevBoost=false;
 for(auto& Box:Chests)Box.Open=false;
 InheritPending=LibraryMask!=0;
 RecordFlight(0,true);
 Fatality.Reset();FatalArt.Reset();
 const FString Key=Cause==TEXT("Predator")?PredatorName:Cause;
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/fatalities.txt")));
 for(const auto& Row:Rows)if(Row.StartsWith(Key+TEXT("|"))){
  Row.ParseIntoArray(Fatality,TEXT("|"));
  if(Fatality.Num()!=4)break;
  TArray<FString> Paths;
  Fatality[3].ParseIntoArray(Paths,TEXT(";"));
  for(const auto& Path:Paths){
   TArray<FString> Points;
   Path.ParseIntoArrayWS(Points);
   auto& Stroke=FatalArt.AddDefaulted_GetRef();
   for(int I=1;I<Points.Num();I+=2)Stroke.Emplace(FCString::Atof(*Points[I-1]),FCString::Atof(*Points[I]));
  }
  break;
 }
 DeathFrame=0;Exposure=Tension=0;HitFrame=12000;Pulse=1;
 InheritedEggs=EggCount();Brood=Eggs;Eggs=Laid=0;Swarm+=Brood;Cycle=0;Draining=false;
 Choices=1+(Brood>=3)+(Brood>=6)+(Brood==10);
 Royal=Brood==10;Picked=MutationIndex=0;
 if(Brood>0)SaveOK=FFileHelper::SaveStringToFile(FString::FromInt(Swarm),*(FPaths::ProjectSavedDir()/TEXT("Swarm.txt")),FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM);
 ++Generation;NewDraft();Respawn();Choosing=true;
}
void AMosquitoPawn::Inherit(int32 I){
 if((Picked&(1<<I))!=0)return;
 Picked|=1<<I;++Traits[I];RankBonus[I]+=HatchBonus();
 Choosing=--Choices>0;if(!Choosing)Cause=TEXT("Hunger");
 if(Choosing)while(Picked&(1<<MutationIndex))MutationIndex=(MutationIndex+1)%4;
}
