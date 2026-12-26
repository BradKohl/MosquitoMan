#include "FlightMode.h"
#include "GameFramework/PlayerController.h"

void AMosquitoPawn::VisitRiver(APlayerController* PC){
 Flying=true;Falling=Feeding=TapFlight=Consumed=false;
 Ride.Reset();Surface=FVector::UpVector;VelocityMM=FVector::ZeroVector;
 FVector P(-49100,52000,3940);FRotator Aim(3.9,180,0);
 Note=TEXT("Glasswater Falls   /   Y for next stop");NoteTime=3;
 switch(RiverStop++%5){
  case 1:P=FVector(-9500,52000,850);Aim=FRotator(3,0,0);Note=TEXT("Kingfisher Bridge   /   Fly below the beams");break;
  case 2:P=FVector(44000,77000,8400);Aim=FRotator(-24.64,90,0);Note=TEXT("Three Mouths   /   Salt meets fresh water");break;
  case 3:
   for(const auto& C:Subjects)if(C.Kind=="crocodile"&&Motion.IsValidIndex(C.Track)){
    const FTransform Frame=Motion[C.Track].At(FlightClock);
    P=Frame.TransformPosition(C.Core+FVector(1300,2660,990));
    Aim=Frame.TransformVectorNoScale(FVector(-.38,-1,-.33)).Rotation();
    Note=TEXT("Crocodile   /   Avoid the jaws");break;
   }
   break;
  case 4:P=FVector(4700,6500,1760);Aim=FRotator(-15,159,0);Note=TEXT("Cabin road   /   Follow the yellow line");break;
 }
 SetActorLocation(P);PC->SetControlRotation(Aim);
}

void AMosquitoPawn::RiverTick(float Dt){
 const FVector Here=GetActorLocation();
 if(Here.Y<38000&&Here.X> -89000)return;
 if(Flying&&FMath::Abs(Here.X+62000)<630&&FMath::Abs(Here.Y-52000)<2170&&Here.Z>300&&Here.Z<9140){
  VelocityMM+=FVector(3000,0,-24000)*Dt;Note=TEXT("Downwash   /   Fly sideways");NoteTime=.55f;
 }
 if(GuardTime>0||Here.Z>2000)return;
 for(const auto& C:Subjects){
  const bool Croc=C.Kind=="crocodile";
  if((!Croc&&C.Kind!="frog"&&C.Kind!="bullfrog")||!Motion.IsValidIndex(C.Track))continue;
  const FVector Mouth=Motion[C.Track].At(FlightClock).TransformPosition(C.Nose);
  const double D=FVector::Dist(Here,Mouth);
  if(D>(Croc?690.:280.)||Distracts(Mouth))continue;
  Danger(Mouth);
  if(D<(Croc?296.:124.)+12.*BodyScale){Cause=Croc?TEXT("Crocodile"):C.Kind=="bullfrog"?TEXT("Bullfrog"):TEXT("Frog");Health=0;return;}
 }
}
