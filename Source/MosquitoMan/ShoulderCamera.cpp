#include "FlightMode.h"
#include "DetailMesh.h"
#include "Camera/CameraComponent.h"
#include "Components/InstancedStaticMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "Engine/World.h"
#include "GameFramework/PlayerController.h"
#include "InputCoreTypes.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

void AMosquitoPawn::BuildInsect()
{
 UStaticMesh* Ball=LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Sphere.Sphere"));
 TArray<FString> Rows;
 if(!Ball || !FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/insect.csv")))){
  UE_LOG(LogTemp,Error,TEXT("Could not load the mosquito body"));
  return;
 }
 Ball=MeadowDetailMesh(Ball,true,20);
 TMap<FString,UInstancedStaticMeshComponent*> Batches;
 for(const FString& Row:Rows){
  TArray<FString> Cells;
  Row.ParseIntoArray(Cells,TEXT(","));
  if(Cells.Num()!=11)continue;
  const int32 Group=FCString::Atoi(*Cells[0]);
  auto& Mesh=Batches.FindOrAdd(Cells[0]+TEXT(":")+Cells[1]);
  if(!Mesh){
   Mesh=NewObject<UInstancedStaticMeshComponent>(this);
   Mesh->SetupAttachment(Group==2?Legs.Get():Group==0?Insect.Get():(Group<0?LeftWing.Get():RightWing.Get()));
   Mesh->SetCollisionEnabled(ECollisionEnabled::NoCollision);
   Mesh->SetCanEverAffectNavigation(false);
   Mesh->SetStaticMesh(Ball);
   Mesh->RegisterComponent();
   if(auto* Mat=Mesh->CreateDynamicMaterialInstance(0)){
    Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor::FromSRGBColor(FColor::FromHex(Cells[1])));
   }
  }
  auto Read=[&Cells](int32 Start){return FVector(FCString::Atod(*Cells[Start]),FCString::Atod(*Cells[Start+1]),FCString::Atod(*Cells[Start+2]));};
  Mesh->AddInstance(FTransform(Read(8).Rotation(),Read(2),Read(5)*.02));
 }
 Insect->SetVisibility(false,true);
}

void AMosquitoPawn::UpdateShoulder(float Dt,APlayerController* PC)
{
 static constexpr float Distances[]={0.f,44.f,61.f,82.f,110.f};
 const int32 Steps=int32(PC->WasInputKeyJustPressed(EKeys::MouseScrollDown))-int32(PC->WasInputKeyJustPressed(EKeys::MouseScrollUp));
 if(!SettingsOpen){
  const int32 Pad=int32(PC->WasInputKeyJustPressed(EKeys::Gamepad_DPad_Down))-int32(PC->WasInputKeyJustPressed(EKeys::Gamepad_DPad_Up));
  ZoomLevel=PC->WasInputKeyJustPressed(EKeys::Gamepad_FaceButton_Top)?(ZoomLevel+1)%5:FMath::Clamp(ZoomLevel+Steps+Pad,0,4);
 }
 CameraDistance+=(Distances[ZoomLevel]-CameraDistance)*(1.f-FMath::Exp(-19.f*Dt));
 if(FMath::Abs(CameraDistance-Distances[ZoomLevel])<.1f)CameraDistance=Distances[ZoomLevel];
 const FRotator AimRotation=PC->GetControlRotation();
 const float Narrow=FMath::Max(0,105-FieldAngle)/30.f;
 const float Lift=.225f-.109f*Narrow*FMath::Clamp((CameraDistance-82.f)/28.f,0.f,1.f);
 FVector Offset=AimRotation.RotateVector(FVector(-1,.275,Lift)*(CameraDistance*BodyScale));
 if(CameraDistance>0){
  FHitResult Block;
  const FVector Origin=GetActorLocation();
  FCollisionQueryParams Query(SCENE_QUERY_STAT(ShoulderCheck),false,this);
  if(GetWorld()->SweepSingleByChannel(Block,Origin,Origin+Offset,FQuat::Identity,ECC_Visibility,FCollisionShape::MakeSphere(6.f*BodyScale),Query)){
   Offset*=FMath::Max(0.f,Block.Time-.01f);
  }
 }
 const bool Show=Offset.Size()>33.*BodyScale;
 EyeCamera->SetWorldLocation(GetActorLocation()+Offset);
 if(Show!=ThirdPerson){
  ThirdPerson=Show;
  Insect->SetVisibility(Show,true);
 }
 if(!Show)return;
 const float Tuck=FMath::Sin(UE_PI*Kick/.46f);
 Insect->SetWorldRotation(FRotator(AimRotation.Pitch+24*Tuck,AimRotation.Yaw,AimRotation.Roll));
 Legs->SetRelativeScale3D(FVector(1-.16*Tuck,1-.32*Tuck,1-.56*Tuck));
 const float Beat=Kick>0?5.f+Tuck*(39.f+15.f*FMath::Sin(FlightClock*50.f)):Flying?14.f+23.f*FMath::Sin(GetWorld()->GetTimeSeconds()*68.f):5.f;
 RightWing->SetRelativeScale3D(FVector(1,Gene(2)?1.24:1.,1));LeftWing->SetRelativeScale3D(RightWing->GetRelativeScale3D());
 RightWing->SetRelativeRotation(FRotator(0,0,-Beat));
 LeftWing->SetRelativeRotation(FRotator(0,0,Beat));
}




