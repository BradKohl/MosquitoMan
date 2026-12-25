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
 if(!Samples.Num())return FTransform::Identity;
 const double Index=FMath::Fmod(FMath::Fmod(Time*24.,double(Samples.Num()))+Samples.Num(),double(Samples.Num()));
 const int32 A=int32(Index)%Samples.Num();
 const FVector4 L=Samples[A],R=Samples[(A+1)%Samples.Num()];
 const double Alpha=Index-FMath::FloorToDouble(Index);
 const FQuat Turn(FVector::UpVector,L.W+FMath::FindDeltaAngleRadians(L.W,R.W)*Alpha);
 const FVector Offset=FMath::Lerp(FVector(L.X,L.Y,L.Z),FVector(R.X,R.Y,R.Z),Alpha);
 return FTransform(Turn,Pivot-Turn.RotateVector(Pivot)+Offset);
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
  Track.Pivot=FVector(M(0),M(1),0);
  for(int I=2;I+3<T.Num();I+=4)Track.Samples.Emplace(M(I),M(I+1),M(I+2),FCString::Atod(*T[I+3]));
 }
}
void AMosquitoPawn::AnimateForest(){
 for(const auto& Track:Motion){
  auto* Part=Track.Node.Get();if(!Part)continue;
  const FTransform Next=Track.Rig?Track.Animated:Track.At(FlightClock);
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
void AMosquitoPawn::SpawnSac(FVector P){
 Feedback=1.35f;BlockedEgg=false;
 for(int I=0;I<Sacs.Num();I++)if(FVector::Dist(P,Sacs[I])<FMath::Max(26.f*BodyScale,SacSizes[I])){BlockedEgg=true;return;}
 if(!ReadyEgg()){Feedback=0;return;}
 Draining=true;
 if(!SpawnMesh){
  auto* Yard=GetWorld()->SpawnActor<AActor>();
  SpawnMesh=NewObject<UInstancedStaticMeshComponent>(Yard);Yard->SetRootComponent(SpawnMesh);
  SpawnMesh->SetStaticMesh(LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Sphere.Sphere")));
  SpawnMesh->SetCollisionEnabled(ECollisionEnabled::NoCollision);SpawnMesh->RegisterComponent();
  if(auto* Mat=SpawnMesh->CreateDynamicMaterialInstance(0))Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor(1,.72f,.24f));
 }
 for(int I=-1;I<=1;I++)for(int J=-2;J<=2;J++){
  if(I&&FMath::Abs(J)==2)continue;
  SpawnMesh->AddInstance(FTransform(FQuat::Identity,P+FVector(3.7*J,3.6*I,2.2)*BodyScale,FVector(.04,.04,.06)*BodyScale),true);
 }
 Nursery(P);SacSizes.Add(26.f*BodyScale);Sacs.Add(P);Nest=P+FVector::UpVector*180.;++Eggs;Full=false;
}

void AMosquitoPawn::Hatch(){
 if(Royal){Royal=false;Respawn();Health=.5f;return;}
 DeathFrame=0;Exposure=Tension=0;HitFrame=12000;Pulse=1;
 Brood=Eggs;Eggs=0;Swarm+=Brood;Cycle=0;Draining=false;
 Choices=1+(Brood>=3)+(Brood>=6)+(Brood==10);
 Royal=Brood==10;Picked=MutationIndex=0;
 if(Brood>0)SaveOK=FFileHelper::SaveStringToFile(FString::FromInt(Swarm),*(FPaths::ProjectSavedDir()/TEXT("Swarm.txt")),FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM);
 ++Generation;NewDraft();Respawn();Choosing=true;
}
void AMosquitoPawn::Inherit(int32 I){
 if((Picked&(1<<I))!=0)return;
 Picked|=1<<I;++Traits[I];
 Choosing=--Choices>0;if(!Choosing)Cause=TEXT("Hunger");
 if(Choosing)while(Picked&(1<<MutationIndex))MutationIndex=(MutationIndex+1)%4;
}
