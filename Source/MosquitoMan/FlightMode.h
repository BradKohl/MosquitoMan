#pragma once
#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "GameFramework/Pawn.h"
#include "GameFramework/HUD.h"
#include "FlightOptions.h"
#include "Ecology.h"
#include "WeatherModel.h"
#include "FlightMode.generated.h"

struct FBreezePatch {
 TWeakObjectPtr<class UInstancedStaticMeshComponent> Mesh;
 TArray<FTransform> Rest,Shifted;
 FVector Center=FVector::ZeroVector;
 int First=0;
 double Flex=0;
};
struct FSkyGate {
 double Radius=520;
 FVector Center,Axis;
 bool Passed(FVector From,FVector To)const{
  const double A=(From-Center).Dot(Axis),B=(To-Center).Dot(Axis);
  return A<0&&B>=0&&(From+(To-From)*(-A/(B-A))-Center).Size()<=Radius;
 }
};
struct FFlightCourse {
 FString Name;
 TArray<FSkyGate> Gates;
 int BestMs=0;
 bool Won=false;
};
struct FCacheSpot {FVector P;int Zone;bool Open=false;};
struct FExoticInfo {FString Title,Detail;int Grade;};
struct FGoldPickup {int Id=0,Track=0; FVector Anchor=FVector::ZeroVector,Last=FVector::ZeroVector;};
struct FWorldSurface {
 TWeakObjectPtr<USceneComponent> Frame;
 FVector Center,Radius;
 FColor Tint;
 int Kind=0;
};
struct FDetailSlot {
 int Index=-1;
 TWeakObjectPtr<class UProceduralMeshComponent> Mesh;
};
struct FMacroPatch {
 FVector Center,Half;
 int Level=0;
 TWeakObjectPtr<class UProceduralMeshComponent> Mesh;
};
struct FPortraitPart { int32 Group; FString Hex; FVector Center,Radii; FQuat Axis; };
struct FWildPerformer {
 int32 PreviousMood=0,Id=0,Count=0,Mode=0,Turn=0,Rank=0;
 FVector Local=FVector::ZeroVector,Point=FVector::ZeroVector,Dir=FVector::ZeroVector;
 double Radius=0,Duration=0,Next=0,Start=-100;
 TArray<double> Data;
 void Begin(double Time,int Action,FVector Toward){
  Start=Time;Dir=Toward;Mode=Action;++Turn;
  Next=Time+Duration+2.1+FMath::Fmod(Id*1.37+Turn*2.76,4.8);
 }
};
struct FNeighborhoodRoutine {
 TArray<TArray<double>> Points;
 FTransform Root=FTransform::Identity;
 int Mode=0;
 void Sample(double Clock,double T,int RainPct);
};
struct FWindPose {
 bool Flower=false;
 FTransform Gesture=FTransform::Identity;
 double Flutter=0;
 double Delay=0;bool Dive=false,Paused=false;double Startled=-10; bool Rig=false; FTransform Animated=FTransform::Identity;
 FVector Pivot=FVector::ZeroVector;
 TArray<FVector4> Samples; TArray<double> Rolls;
 TWeakObjectPtr<USceneComponent> Node;
 FTransform At(double Time) const;
};
struct FScentDeposit { FVector Point; double Time,Still; };
struct FHuntState {
 double Anger=0,Last=-99,Focus=-99,Seen=-99,Shot=-99,Cool=0;
 FVector Mark=FVector::ZeroVector,Shift=FVector::ZeroVector,Candle=FVector::ZeroVector,Trap=FVector::ZeroVector,Origin=FVector::ZeroVector,Jet=FVector::ZeroVector;
 bool Lit=false,Set=false;
 void Irritate(double T,double Amount){Last=T;Anger=FMath::Min(5.,Anger+Amount);}
};
struct FMeadowSubject {
 FHuntState Hunt;
 TArray<FScentDeposit> Trail;
 FVector Anchor=FVector::ZeroVector;
 double Since=0;
 int32 Head=0;
 bool Human=false;
 FVector ShelterShift=FVector::ZeroVector;double WalkClock=0,Itch=-10,Chills=-20,NextBite=0,ChillLock=0,Wary=0,CheckUntil=0; int32 Bites=0;bool Brushed=false;FVector HomeEye,HomeNose;
 double SleepUntil=0,Immune=0,Memory=0; int32 Track=0; FName Kind; FVector Eye,Nose,Core,End; double Phase=0,Radius=0,Notice=0; };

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
 friend struct FSwarmLink;
 TSharedPtr<struct FSwarmLink> Room;
 bool Shared=false,RoomHost=false;
 FString RoomLabel;
 double RoomWorldStep(float Dt)const;
 void ConnectSwarm();
 void RoomTick(float Dt,APlayerController* PC);
 FTransform SharedPose(int Id,const FTransform& Local)const;
 double MoveRate()const{return Shared?1./SimRate():1.;}
 virtual void BeginPlay() override;
 virtual void Tick(float DeltaSeconds) override;
 TArray<FMacroPatch> MacroPatches;
 TArray<FWorldSurface> Surfaces;
 TArray<FDetailSlot> SurfacePool;
 TArray<FColor> SkinSample;
 double SurfaceScan=-1;
 void UpdateSurfaces(const FVector& Eye);
 bool MacroEnabled=true;
 int CruiseInput=0;
 double YStart=-1;
 int MacroStop=0,EastStop=0;
 void BuildMacroGrove(AActor* Yard,USceneComponent* Root);
 void GroveTick(APlayerController* PC);
 float SimRate()const{return Slow>0?.16f:HeatVision?1.f-.01f*Options.SensorySlow:1.f;}
 TArray<FBreezePatch> BreezePatches;
 double NextBend=-1;
 void BendPlants();
 TWeakObjectPtr<class UInstancedStaticMeshComponent> ProboscisMesh;
 int NeedleIndex=-1;
 double Probe=0,MissTime=0;
 FWeatherModel Weather;
 TWeakObjectPtr<class UDirectionalLightComponent> OrbitSun;
 TWeakObjectPtr<class USkyLightComponent> OrbitFill;
 TWeakObjectPtr<class UExponentialHeightFogComponent> StormFog;
 double HourOffset=1440,NextRoof=-1,LightRefresh=0,NatureTime=0,Grain=0,WindSound=0,WeatherBass=0;
 uint32 WeatherSeed=794347;
 bool StormWarn=false;
 FVector RoofPoint=FVector::ZeroVector;
 void WeatherTick();
 double WeatherAudio();
 double BodyF=75,Extreme=0,Trend=0,Thermal=0;
 int32 DivideStop=0;
 void Climate(double Dt);
 void VisitDivide(APlayerController* PC);
 float Energy=1, Health=1;
 int32 Flow=1,BittenTrack=-1;
 int32 PierceRate(const FHitResult& Bite);
 TArray<FPortraitPart> PortraitParts;
 int32 CoatKey(const TArray<int32>& List,int32 Boost=-1)const;
 int32 Difficulty=0;
 float Surge=0,SurgeDuration=8;
 bool Capillary=false;
 bool VeinUsed=false;
 float DashCost()const{return .06f*(1+.25f*Difficulty)*(1+.56f*FMath::Max(0.f,-float(Thermal)))/Reserve();}
 void SetDifficulty(int32 Level);
 const TCHAR* DifficultyName()const;
 bool Feeding=false, Full=false;
 bool NearFood=false, OnFood=false, CanPierce=false;
 int32 MealsLearned=0;
 bool Sated()const{return Health>=1&&Energy>=1;}
 TArray<FFlightCourse> Courses;
 int NextGate=0,CourseId=0;
 double RaceTime=0,Party=0;
 FString FinishName,FinishResult;
 bool LockedStar(int Id)const{return Id>50&&(!Courses.IsValidIndex(Id-51)||!Courses[Id-51].Won);}
 void CourseTick(float Dt);
 TArray<FGoldPickup> Gold;
 TSet<int> FoundGold,Visited;
 int LastBiome=-1;
 float BiomeAge=0,ArrivalTime=0,StarTime=0;
 bool Continuous=false;
 FVector PreviousFlight=FVector::ZeroVector;
 TArray<FCacheSpot> Chests;
 TArray<FExoticInfo> Specials;
 TArray<int> Offers;
 int LibraryMask=0,Equipped=0,Opened=0,PanelMode=0,BookPage=0,PickIndex=0,CurrentChest=-1,CloseBox=-1,Stacks=0;
 bool InheritPending=false,NearGround=false,PrevBoost=false,HomeSeen=false,AwayTrip=false,FixedPos=false,RedSurge=false;
 double Records[7]={},Nonstop=0,Trip=0,Depth=0,SaveIn=0,Cloak=0,AfterTime=0,CoolBurn=0,TapBoost=-20;
 FVector LastFix=FVector::ZeroVector;
 void ReadExpedition();
 void SaveExpedition();
 void TrackStats(double Dt);
 void PowerTick(double Dt,bool Boosting);
 bool CabinetKeys(APlayerController* PC);
 void SetPanel(APlayerController* PC,int Mode);
 void TakePower(APlayerController* PC,int Index);
 bool Exotic(int Id)const{return (Equipped&(1<<Id))!=0;}
 bool Fusion(int Id)const;
 double ExoticSpeed()const{return (Exotic(0)&&NearGround?1.38:1)*(1+.09*Stacks)*(AfterTime>0?1.85:1);}
 void ReadGold();
 void InitFrontier(USceneComponent* Root);
 void StreamFrontier();
 FIntPoint LastTile=FIntPoint(MAX_int32,MAX_int32);
 TWeakObjectPtr<USceneComponent> FrontierRoot;
 TWeakObjectPtr<class UProceduralMeshComponent> WildTiles[81];
 UPROPERTY() TObjectPtr<class UMaterialInterface> FrontierMaterial;
 TArray<double> Border;
 int CurrentBiome()const;
 FVector StarAt(const FGoldPickup& G)const;
 void Discover(float Dt);
 float StarPower()const{return 1.f+.01f*FoundGold.Num();}
 int32 Eggs=0,Swarm=0,Brood=0,Choices=1,Picked=0,Generation=1;
 double Cycle=0;
 bool Draining=false,Royal=false,SaveOK=true;
 bool ReadyEgg() const{return !Draining&&Cycle>=20&&Eggs<10;}
 virtual void CalcCamera(float Dt,FMinimalViewInfo& Out) override;
 TArray<int32> Genes;
 int32 Cards[3]={},Draft=1,Page=0,Rerolls=0,SwapGene=-1,LockedSlot=-1,Bonus=0,Habitat=-1,Route=-1,Chain=0,Discoveries=0,Locations=0;
 bool SkinReady=false,NightRun=false,FounderBonus=false;
 float SwatFlash=0;
 float BodyScale=1.f,Still=0,Charge=0,EchoTime=0,WakeTime=0,NoiseBurst=0,ChainTime=0,GuardTime=0,Evening=0,TrailTime=0,TrailTick=0,NoteTime=0,ExtraDash=0;
 FVector Lure=FVector::ZeroVector;
 TArray<FVector> Trail,LastTrail;
 TArray<float> SacSizes;
 FString Cause=TEXT("Hunger"),Note;
 bool Gene(int32 I)const{return Genes.Contains(I)||(I==0&&Genes.Contains(9));}
 bool Hybrid(int32 I)const{return Gene(I*2)&&Gene(I*2+1);}
 void StartLineage();
 void Deal();
 void PickGene(int32 I);
 void GeneKeys(APlayerController* PC);
 void NewDraft();
 void Evolve(float Dt,APlayerController* PC);
 void Nursery(FVector P);
 void EchoDash();
 void Swatted();
 bool Distracts(FVector P) const;
 float Loudness() const;
 float Recognition() const;
 void Hatch();
 void Inherit(int32 I);
 bool ThirdPerson=false;
 TArray<FVector> Crabs,Relics;
 TArray<TWeakObjectPtr<class UInstancedStaticMeshComponent>> RelicMeshes;
 int32 Finds=0;
 float Pinch=0;
 FVector SwatSource=FVector::ZeroVector;
 void CoastTick(float Dt);
 int32 RiverStop=0;
 void RiverTick(float Dt);
 void VisitRiver(APlayerController* PC);
 int32 CashRelics();
 float Threat=0; bool AutoSlow=true,Choosing=false;
 float Slow=0,Alert=0,Lockout=0;
 int32 Traits[4]={0,0,0,0};
 FVector Nest=FVector(-2000,0,510);
 TArray<FMeadowSubject> Subjects;
 double Mood=0;bool Tracking=false;FString Counter;
 void Defenses(float Dt);
 void Detect(float Dt);
 void LoadSubjects();
 bool HeatVision=false;
 bool LeftTriggerDown=false;
 double LeftTriggerAt=-1;
 TArray<TArray<double>> BloodShapes,BloodPaths;
 void SetHeat(bool Enabled,bool Save=true);
 bool ShowSenses=true,ShowCones=true;
 double StridePhase=0;
 TWeakObjectPtr<class UInstancedStaticMeshComponent> LegBones,LegJoints;
 bool WalkingPose=false;
 void AnimateStride(const FQuat& Frame);
 float Kick=0;
 TArray<FVector> Enemies,Webs,Flock;
 TArray<int32> FlockTracks;
 TSet<int32> BatTracks;
 TArray<bool> FlockBats;
 FString PredatorName;
 TArray<FString> Fatality;
 TArray<TArray<FVector2D>> FatalArt;
 TArray<FVector> GliderJaws;
 TArray<TWeakObjectPtr<class UInstancedStaticMeshComponent>> ShoreLayers[2];
 int32 ShoreTier=-1;
 TWeakObjectPtr<class UPointLightComponent> EmberLight;
 float FlightClock=0;

 void Danger(FVector Point);
 FVector DangerPoint=FVector::ZeroVector;
 TArray<FWindPose> Motion;
 TMap<int32,FNeighborhoodRoutine> Schedules;
 TArray<TArray<double>> Gesture;
 void ReadPeople();
 void PeopleTick(float Dt,bool Init=false);
 void Bitten(UPrimitiveComponent* Part);
 double Paranoia()const;
 TArray<uint8> Panic;
 double Exposure=0,Tension=0,Pulse=1,Rise=0;
 int32 HitFrame=12000,DeathFrame=24000,Hits=0;
 TArray<FWildPerformer> Wildlife;
 FWildHabitat FoodWeb;
 double HabitatSaveTime=30,SeenHunt=-100;
 void HabitatTick();
 void SaveHabitat();
 void ReadHabitat();
 void Encounters();
 void ReadMotion();
 void AnimateForest();
 void SnapNearby();
 void SpawnSac(FVector P,float Dt);
 int32 Laid=0,InheritedEggs=0;
 float RankBonus[4]={},GeneBonus[11]={};
 int EggCount()const{return Eggs*10+Laid;}
 float Reserve()const{return 1.f+.005f*EggCount()+.02f*FoundGold.Num();}
 float FlightGain()const{return 1.f+.0025f*EggCount();}
 float HatchBonus()const{return InheritedEggs*.005f;}
 float Rank(int Id)const{return (Traits[Id]+RankBonus[Id])*StarPower();}
 float Power(int Id)const{return (1.f+GeneBonus[Id])*StarPower();}
 float LayingScale=1;
 FVector ActiveSac=FVector::ZeroVector;
 bool AwayFromSac=false;
 TWeakObjectPtr<USceneComponent> Ride;
 UPROPERTY() TObjectPtr<class UInstancedStaticMeshComponent> SpawnMesh;
 TArray<FVector> Sacs;
 float Feedback=0;
 bool BlockedEgg=false,NearPond=false,OnPond=false,PlaceEgg=false,TapFlight=false,QuietFlight=false;
 bool MasterMute=false,Ripples=true;
 double PulseAge=0,ActorForce=0,LastMotion=-1,WavePower=0;
 FVector EmitterPoint=FVector::ZeroVector;
 TArray<FVector> PreviousRelative; TArray<FVector4> Wakes;
 void ToggleEffect(int I);
 void LoadEffects();
 void RippleTick(float RealDt);
 bool QuietScore=false,NightScore=false;
 UPROPERTY() TObjectPtr<class UTexture2D> SwatPalm;
 UPROPERTY() TObjectPtr<class USoundWaveProcedural> ScoreWave;
 UPROPERTY() TObjectPtr<class UAudioComponent> ScoreVoice;
 TArray<uint8> Layers[14],Chimes;
 int BellSlot=0,BellFrame[4]={},BellLeft[4]={};
 int32 CursorPCM[14]={};
 int ArrivalFrame=-1;
 float Gains[14]={};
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
 float BiteIssueTime=0;
 FString BiteIssue;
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
 TMap<FString,TWeakObjectPtr<class UInstancedStaticMeshComponent>> ShellMeshes;
 int ShellKey=-1;
 void UpdateCoat();
 UPROPERTY(Transient) TObjectPtr<class USceneCaptureComponent2D> ReplayCamera;
 UPROPERTY(Transient) TArray<TObjectPtr<class UTextureRenderTarget2D>> ReplayImages;
 TArray<double> ReplayTimes;
 TArray<FVector> ReplayPalms;
 int ReplayEnd=0,ReplayCount=0;
 double ReplayTime=0,ReplayElapsed=0;
 bool ReplayFrozen=false;
 void RecordFlight(float Delta,bool Final=false);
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
 void DrawCabinet(AMosquitoPawn* M);
 void DrawGold(AMosquitoPawn* M);
 void DrawSurge(AMosquitoPawn* M);
 void DrawPreview(AMosquitoPawn* M);
 void DrawRipple(AMosquitoPawn* M);
 void ClimateEdges(AMosquitoPawn* M);
 void HuntFace(double Mood);
 void DrawMeters(AMosquitoPawn* M,float X);
 void DrawHeat(AMosquitoPawn* Pilot);
 void DrawSenses(AMosquitoPawn* Pilot);
 int32 DragSpeed=-1;
 bool DragAngle=false,DragDeprivation=false;
 void StormView(AMosquitoPawn* Pilot);
 void DrawOptions(AMosquitoPawn* M);
 void Spectrum(float X,float Y,float W);
 void FlightReplay(AMosquitoPawn* M);
 void DrawGenes(AMosquitoPawn* M);
};





