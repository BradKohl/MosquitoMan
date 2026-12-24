#pragma once
#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "GameFramework/Pawn.h"
#include "GameFramework/HUD.h"
#include "FlightMode.generated.h"

UCLASS()
class AFlightMode : public AGameModeBase {
 GENERATED_BODY()
public:
 AFlightMode();
 virtual void StartPlay() override;
};

UCLASS()
class AMosquitoPawn : public APawn {
 GENERATED_BODY()
public:
 AMosquitoPawn();
 virtual void BeginPlay() override;
 virtual void Tick(float DeltaSeconds) override;
 float Energy=1, Health=1;
 bool Feeding=false, Full=false;
 int32 Eggs=0;
 bool ThirdPerson=false;
private:
 FVector VelocityMM=FVector::ZeroVector, Surface=FVector::UpVector, EscapeFrom=FVector::ZeroVector;
 float Hold=0,Grace=0,Meal=0,Threat=0,Dash=0;
 int32 Jumps=0;
 bool Flying=true,Falling=false,Consumed=false;
 UPROPERTY() TObjectPtr<class UCameraComponent> EyeCamera;
 UPROPERTY() TObjectPtr<USceneComponent> Insect;
 UPROPERTY() TObjectPtr<USceneComponent> LeftWing;
 UPROPERTY() TObjectPtr<USceneComponent> RightWing;
 int32 ZoomLevel=0;
 float CameraDistance=0;
 void BuildInsect();
 void UpdateShoulder(float Dt,APlayerController* PC);
 void Respawn();
 void Simulate(float Dt,APlayerController* PC);
};

UCLASS()
class AFlightHUD : public AHUD {
 GENERATED_BODY()
public:
 virtual void DrawHUD() override;
};

