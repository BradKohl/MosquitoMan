#include "FlightMode.h"
#include "Components/InstancedStaticMeshComponent.h"

int32 AMosquitoPawn::CashRelics(){
 const int32 Count=FPlatformMath::CountBits64(uint64(Finds));
 Finds=0;
 for(auto& Mesh:RelicMeshes)if(Mesh.IsValid())Mesh->SetVisibility(true);
 return Count;
}

void AMosquitoPawn::CoastTick(float Dt){
 Pinch-=Dt;
 const FVector Here=GetActorLocation();
 if(Here.Y<87000&&Here.Z>=-1000&&Here.X> -89000)return;
 for(int32 I=0;I<Relics.Num();I++){
  if((Finds&(1<<I))||FVector::DistSquared(Here,Relics[I])>160.*160.)continue;
  Finds|=1<<I;Energy=1;
  if(RelicMeshes[I].IsValid())RelicMeshes[I]->SetVisibility(false);
  Note=FString(Relics[I].X< -89000?TEXT("Fen amber"):Relics[I].Z<0?TEXT("Well star"):Relics[I].Y>105000?TEXT("Moon pearl"):TEXT("Tide amber"))+TEXT("   /   Full stamina + 1 reroll");
  NoteTime=3;
 }
 if(GuardTime>0||Here.Y<88000)return;
 if(!Exotic(11)&&Here.Y>=105000&&Here.Y<=310000&&FMath::Abs(Here.X)<=280000&&Here.Z<56){
  Energy=FMath::Max(0.f,Energy-Dt*.46f/Reserve());Health-=Dt*.23f/Reserve();
  if(Health<=0)Cause=TEXT("Salt spray");
  Note=TEXT("Salt spray   /   Climb above the surf");NoteTime=.7f;
 }
 for(const auto& Crab:Crabs)if(Pinch<=0){
  const double Distance=FVector::Dist(Here,Crab);
  if(Distance<360)Danger(Crab);
  if(Distance<224){
   Pinch=1.25f;Health-=.36f/Reserve();Energy=FMath::Max(0.f,Energy-.22f/Reserve());
   Note=TEXT("Crab pinch   /   Pull up");NoteTime=1.3f;
   if(Health<=0)Cause=TEXT("Crab");
  }
 }
}
