#pragma once
#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "GameFramework/Pawn.h"
#include "GameFramework/HUD.h"
#include "FlightOptions.h"
#include "FlightMode.generated.h"

struct FWindPose {
 FVector Pivot=FVector::ZeroVector;
 TArray<FVector4> Samples;
 TWeakObjectPtr<USceneComponent> Node;
 FTransform At(double Time) const;
};
struct FMeadowSubject { int32 Track=0; FName Kind; FVector Eye,Nose,Core,End; double Phase=0,Radius=0,Notice=0; };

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
 bool NearFood=false, OnFood=false, CanPierce=false;
 int32 MealsLearned=0;
 float Meal=0;
 int32 Eggs=0,Swarm=0,Brood=0,Choices=1,Picked=0,Generation=1;
 double Cycle=0;
 bool Draining=false,Royal=false,SaveOK=true;
 bool ReadyEgg() const{return !Draining&&Cycle>=20&&Eggs<10;}
 void Hatch();
 void Inherit(int32 I);
 bool ThirdPerson=false;
 float Threat=0; bool AutoSlow=true,Choosing=false;
 float Slow=0,Alert=0,Lockout=0;
 int32 Traits[4]={0,0,0,0};
 FVector Nest=FVector(-2000,0,510);
 TArray<FMeadowSubject> Subjects;
 void Detect(float Dt);
 void LoadSubjects();
 bool ShowSenses=true,ShowCones=true;
 float Kick=0;
 TArray<FVector> Enemies,Webs,Flock;
 TArray<TWeakObjectPtr<class UInstancedStaticMeshComponent>> BirdMeshes;
 float FlightClock=0;
 FVector BirdOffset=FVector::ZeroVector;
 void Danger(FVector Point);
 FVector DangerPoint=FVector::ZeroVector;
 TArray<FWindPose> Motion;
 void ReadMotion();
 void AnimateForest();
 void SnapNearby();
 void SpawnSac(FVector P);
 TWeakObjectPtr<USceneComponent> Ride;
 UPROPERTY() TObjectPtr<class UInstancedStaticMeshComponent> SpawnMesh;
 TArray<FVector> Sacs;
 float Feedback=0;
 bool BlockedEgg=false,NearPond=false,OnPond=false,PlaceEgg=false,TapFlight=false,QuietFlight=false;
 bool QuietScore=false,NightScore=false;
 UPROPERTY() TObjectPtr<class UTexture2D> SwatPalm;
 UPROPERTY() TObjectPtr<class USoundWaveProcedural> ScoreWave;
 UPROPERTY() TObjectPtr<class UAudioComponent> ScoreVoice;
 TArray<uint8> Layers[5];
 int32 CursorPCM[5]={};
 float Gains[5]={};
 void MixScore();
 bool MusicChecked=false,MuteBuzz=false;
 FString CurrentBuzz;
 UPROPERTY() TObjectPtr<class UAudioComponent> WingVoice;
 UPROPERTY() TObjectPtr<class USoundWaveProcedural> WingWave;
 TMap<FString,TArray<uint8>> WingSamples;
 void WingAudioTick();
 virtual void EndPlay(const EEndPlayReason::Type Reason) override;
 FFlightOptions Options;
 void UpdateMeadow(int32 Detail);
 bool SettingsOpen=false;
 bool PadActive=false;
 int32 MutationIndex=0;
 bool TriggerHeld=false;
 TArray<TWeakObjectPtr<class UInstancedStaticMeshComponent>> Grass;
 int32 FieldAngle=105;
 void ApplyAngle(int32 Degrees,bool Save);
 void ToggleMenu(APlayerController* PC);
private:
 friend class AFlightHUD;
 FVector VelocityMM=FVector::ZeroVector, Surface=FVector::UpVector, EscapeFrom=FVector::ZeroVector;
 float Hold=0,Grace=0,Dash=0;
 bool BiteClick=false;
 TWeakObjectPtr<UPrimitiveComponent> FootPart;
 int32 FootItem=INDEX_NONE;
 int32 Jumps=0;
 bool Flying=true,Falling=false,Consumed=false;
 UPROPERTY() TObjectPtr<class UCameraComponent> EyeCamera;
 UPROPERTY() TObjectPtr<USceneComponent> Insect;
 UPROPERTY() TObjectPtr<USceneComponent> Legs;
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
 UPROPERTY() TObjectPtr<class UTexture2D> MistSprite;
 void DrawSenses(AMosquitoPawn* Pilot);
 bool DragAngle=false;
 void DrawOptions(AMosquitoPawn* M);
};





