#include "FlightMode.h"
#include "ImageUtils.h"
#include "Engine/Texture2D.h"
#include "DetailMesh.h"
#include "Lineage.h"
#include "Camera/CameraComponent.h"
#include "FlightTuning.h"
#include "Components/SphereComponent.h"
#include "Components/InstancedStaticMeshComponent.h"
#include "Components/DirectionalLightComponent.h"
#include "Components/PointLightComponent.h"
#include "Components/SkyAtmosphereComponent.h"
#include "Components/SkyLightComponent.h"
#include "Engine/Canvas.h"
#include "Components/ExponentialHeightFogComponent.h"
#include "Engine/StaticMesh.h"
#include "Engine/World.h"
#include "DrawDebugHelpers.h"
#include "GameFramework/PlayerController.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "Modules/ModuleManager.h"

IMPLEMENT_PRIMARY_GAME_MODULE(FDefaultGameModuleImpl, MosquitoMan, "MosquitoMan");

AFlightMode::AFlightMode(){
 DefaultPawnClass=AMosquitoPawn::StaticClass();
 HUDClass=AFlightHUD::StaticClass();
}

// All distances in this layer are in visual metres. The gameplay collision
// world is separate, so a quality change never moves hazards or landing spots.
static void BuildValley(AActor* Yard, USceneComponent* Root,UStaticMesh* Ball,UStaticMesh* Cube){
 UStaticMesh* Cone=LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Cone.Cone"));
 if(!Cone)return;
 TSet<int32> Corridor;
 TArray<FString> Cuts;
 FFileHelper::LoadFileToStringArray(Cuts,*(FPaths::ProjectContentDir()/TEXT("Yard/corridor.csv")));
 for(const auto& Row:Cuts){
  TArray<FString> Fields;Row.ParseIntoArray(Fields,TEXT(","));
  if(Fields.Num()!=3)continue;
  const int32 Y=FCString::Atoi(*Fields[0]),End=FCString::Atoi(*Fields[2]);
  for(int32 X=FCString::Atoi(*Fields[1]);X<End;++X)Corridor.Add(Y*1024+X);
 }
 FRandomStream R(13051);
 auto* PC=Yard->GetWorld()->GetFirstPlayerController();
 auto* Pilot=PC?Cast<AMosquitoPawn>(PC->GetPawn()):nullptr;
 auto Batch=[&](UStaticMesh* Mesh,const TCHAR* Hex,const TArray<FTransform>& Instances,bool Short){
  auto* Part=NewObject<UInstancedStaticMeshComponent>(Yard);
  Part->SetupAttachment(Root);
  Part->SetStaticMesh(Mesh);
  Part->SetCollisionEnabled(ECollisionEnabled::NoCollision);
  Part->SetCanEverAffectNavigation(false);
  Part->SetCastShadow(false);
  Part->RegisterComponent();
  if(auto* Mat=Part->CreateDynamicMaterialInstance(0))Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor::FromSRGBColor(FColor::FromHex(Hex)));
  Part->AddInstances(Instances,false,false,false);
  if(Short&&Pilot)Pilot->Grass.Add(Part);
  return Part;
 };
 // Sort visual-only instances into contiguous tiles for local batch updates.
 auto Plants=[&](UStaticMesh* Shape,const TCHAR* Hex,TArray<FTransform>& Items,bool Short,double Flex){
  auto Tile=[](const FTransform& Item){
   const FVector P=Item.GetLocation();
   return FMath::FloorToInt(P.X/6000)*1024+FMath::FloorToInt(P.Y/6000);
  };
  Items.Sort([&](const FTransform& A,const FTransform& B){return Tile(A)<Tile(B);});
  auto* Part=Batch(Shape,Hex,Items,Short);
  if(Pilot&&Flex>0)for(int Start=0;Start<Items.Num();){
   int End=Start+1;
   while(End<Items.Num()&&Tile(Items[Start])==Tile(Items[End]))++End;
   auto& Patch=Pilot->BreezePatches.AddDefaulted_GetRef();
   Patch.Mesh=Part;Patch.First=Start;Patch.Flex=Flex;
   Patch.Rest.Append(Items.GetData()+Start,End-Start);
   Patch.Shifted=Patch.Rest;Patch.Center=Items[Start].GetLocation();Start=End;
  }
  return Part;
 };
 auto Place=[](FVector P,FVector Size,FRotator Rotation=FRotator::ZeroRotator){return FTransform(Rotation,P*1000.,Size*10.);};
 // Batch the decorative bank separately from landing and hazard geometry.
 TArray<FString> Bank;
 FFileHelper::LoadFileToStringArray(Bank,*(FPaths::ProjectContentDir()/TEXT("Yard/shore.csv")));
 TMap<FString,TArray<FTransform>> Buckets;
 for(const FString& Row:Bank){
  TArray<FString> V;Row.ParseIntoArray(V,TEXT(","));
  if(V.Num()!=11)continue;
  auto D=[&](int K){return FCString::Atod(*V[K]);};
  const FVector A(D(3),D(4),D(5)),B(D(6),D(7),D(8));
  const double W=FMath::Max(D(9),D(10))*2;
  const int Kind=int(D(2));
  const FVector Axis=D(9)<D(10)?A-B:B-A;
  const FQuat Rot=FRotationMatrix::MakeFromZ(Axis).ToQuat();
  const FVector Size(W,Kind==1||Kind==2?W*.24:W,Axis.Size()*1.08);
  Buckets.FindOrAdd(V[0]+V[2]+V[1]).Emplace(Rot,(A+B)*500.,Size*10.);
 }
 for(auto& Entry:Buckets){
  const int Tier=Entry.Key[0]-'0',Kind=Entry.Key[1]-'0';
  const FString Hex=Entry.Key.Mid(2);
  const bool Ripple=Hex=="ffefbd"||Hex=="81c8ca"||Hex=="357d87";
  auto* Patch=Plants(Kind==3||Kind==2?Cone:Kind==1?Cube:Ball,*Hex,Entry.Value,false,Ripple?0:Kind==3?.008:.14);
  if(Kind==3){
   Patch->SetCollisionProfileName(TEXT("BlockAll"));
   Patch->SetCollisionEnabled(ECollisionEnabled::QueryOnly);
   Patch->ComponentTags.Add(Hex=="423d30"?FName(TEXT("wood")):FName(TEXT("crown")));
  }
  Patch->SetCastShadow(Kind==0&&Tier==0);
  if(Kind!=3)Patch->SetCullDistances(5600, Tier==2?9000:Tier==1?15000:30000);
  if(Pilot&&Tier>0)Pilot->ShoreLayers[Tier-1].Add(Patch);
 }
 const TCHAR* RidgeColors[]={TEXT("596282"),TEXT("485e72"),TEXT("314f55")};
 for(int Layer=0;Layer<3;Layer++){
  TArray<FTransform> Ridge;
  for(int J=0;J<95;J++){
   double Angle=J*2.*UE_PI/95.+Layer*.27;
   double Radius=360.-Layer*68.+R.FRandRange(-12,12);
   double Height=(145.-Layer*41.)*(.66+.23*FMath::Cos(Angle*6)+R.FRandRange(-.12,.19));
   double Width=R.FRandRange(60,140);
   Ridge.Add(Place(FVector(Radius*FMath::Cos(Angle),Radius*FMath::Sin(Angle),Height*.34-8),FVector(Width,Width*.84,Height+8),FRotator(R.FRandRange(-14,14),J*31,0)));
  }
  Batch(Cone,RidgeColors[Layer],Ridge,false);
 }
 TArray<FTransform> Cloud;
 for(int J=0;J<26;++J){
  const double A=J*2.4;
  const FVector Center(185*FMath::Cos(A),185*FMath::Sin(A),R.FRandRange(36,81));
  for(int I=0;I<5;++I){
   double H=R.FRandRange(1.5f,5.5f);
   Cloud.Add(Place(Center+FVector(R.FRandRange(-9,9),R.FRandRange(-8,8),H*.35),FVector(H*5,H*2,H),FRotator(0,22,0)));
  }
 }
 Batch(Ball,TEXT("ffd7ae"),Cloud,false);
 const TCHAR* Tones[]={TEXT("678843"),TEXT("a8b447"),TEXT("f0bf50"),TEXT("76a85d"),TEXT("d37f95"),TEXT("a190da")};
 TArray<FTransform> Blades[6];
 for(int I=0;I<34000;I++){
  double X=R.FRandRange(-95,95),Y=R.FRandRange(-69,69);
  if(I<11000){X=R.FRandRange(-18,8);Y=R.FRandRange(-11,11);}
  else if(I<23000){X=R.FRandRange(-95,-17);Y=R.FRandRange(-11,11);}
  double Trail=X< -17?1.12*FMath::Sin((X+71)*.22)+.48*FMath::Sin((X+71)*.42):0.;
  if(FMath::Abs(Y-Trail)<R.FRandRange(.35f,1.15f)||FMath::Square(X-2.)+FMath::Square(Y-2.)<2.)continue;
  if(Corridor.Contains(FMath::RoundToInt(Y*2)*1024+FMath::RoundToInt(X*2)))continue;
  if(FMath::Abs(X-36)<1.45&&FMath::Abs(Y-8)<1.45)continue;
  if((X>45.8&&X<67.8&&FMath::Abs(Y)<14)||(X>18&&X<48&&Y>0&&Y<4.9)||(X>42.8&&X<49&&Y>0&&Y<8.8)||(X>2.8&&X<23&&Y>4.4&&Y<12.6))continue;
  if(FMath::Abs(X+45)<3.6&&FMath::Abs(Y)<2.95)continue;
  bool Skip=X>7.55&&X<18.45&&Y>-4.4&&Y<9.5;
  for(FVector2D C:{FVector2D(-9,-4),FVector2D(23,22),FVector2D(-34,25),FVector2D(33,-26)}){
   if(X>C.X-6.5&&X<C.X+6&&Y>C.Y-2.8&&Y<C.Y+5){Skip=true;break;}
  }
  if(Skip)continue;
  double Band=FMath::Sin(.45*Y+1.6*FMath::Sin(.18*X))+.55*FMath::Sin(.92*Y-.43*X);
  int Tone=Band>.96?2:Band>.03?1:Band<-.88?3:0;
  double Height=R.FRandRange(.08f,.32f)*(I<11000?1:1.7);
  double Width=I<11000?.035:.088;
  Blades[Tone].Add(Place(FVector(X,Y,Height*.45),FVector(Width,Width*.3,Height),FRotator(14+Band*9,24+R.FRandRange(-32,32),R.FRandRange(-16,16))));
  if(FMath::Abs(Band)<.34&&I%2==0)Blades[Band>0?4:5].Add(Place(FVector(X+Height*.2,Y,Height*.89),FVector(.104,.09,.052),FRotator(0,I*53,22)));
 }
 for(int I=0;I<6;I++)Plants(Cube,Tones[I],Blades[I],true,.128);
}
void AMosquitoPawn::UpdateMeadow(int32 Detail){
 for(auto& Part:Grass)if(Part.IsValid())Part->SetCullDistances(8500+Detail*7500,17000+Detail*15500);
}

void BuildDivide(AActor*,USceneComponent*,UStaticMesh*);
void AFlightMode::StartPlay(){
 Super::StartPlay();
 UWorld* World=GetWorld();
 AActor* Yard=World->SpawnActor<AActor>();
 auto* Root=NewObject<USceneComponent>(Yard);
 Yard->SetRootComponent(Root);
 Root->RegisterComponent();
 auto* Sun=NewObject<UDirectionalLightComponent>(Yard);
 Sun->SetupAttachment(Root);Sun->SetMobility(EComponentMobility::Movable);
 Sun->SetRelativeRotation(FRotator(-17,151,0));
 Sun->SetIntensity(6.f);
 Sun->SetLightColor(FLinearColor(1,.74f,.49f));
 Sun->SetAtmosphereSunLight(true);
 Sun->RegisterComponent();
 auto* Sky=NewObject<USkyAtmosphereComponent>(Yard);
 Sky->SetupAttachment(Root);
 Sky->RegisterComponent();
 auto* Fill=NewObject<USkyLightComponent>(Yard);
 Fill->SetupAttachment(Root);
 Fill->SetMobility(EComponentMobility::Movable);
 Fill->RegisterComponent();
 UStaticMesh* Cube=LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Cube.Cube"));
 UStaticMesh* Ball=LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Sphere.Sphere"));
 TArray<FString> Lines;
 if(!Cube||!Ball||!FFileHelper::LoadFileToStringArray(Lines,*(FPaths::ProjectContentDir()/TEXT("Yard/yard.csv")))){
  UE_LOG(LogTemp,Error,TEXT("Cannot load the flight yard"));return;
 }
 UStaticMesh* Wood=LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Cylinder.Cylinder"));
 if(!Wood)Wood=Cube;
 UStaticMesh* Canopy=MeadowDetailMesh(Ball,true,5);
 UStaticMesh* Smooth=MeadowDetailMesh(Ball,true,16);
 UStaticMesh* Bevel=MeadowDetailMesh(Cube,false,6);
 auto* Player=Cast<AMosquitoPawn>(World->GetFirstPlayerController()?World->GetFirstPlayerController()->GetPawn():nullptr);
 BuildDivide(Yard,Root,Cube);if(Player)Player->InitFrontier(Root);
 TArray<FString> Glades;FFileHelper::LoadFileToStringArray(Glades,*(FPaths::ProjectContentDir()/TEXT("Yard/glades.csv")));Lines.Append(Glades);
 TArray<FString> Farm;FFileHelper::LoadFileToStringArray(Farm,*(FPaths::ProjectContentDir()/TEXT("Yard/homestead.csv")));Lines.Append(Farm);
 TArray<FString> Colliders;
 if(Player){
  Player->BuildMacroGrove(Yard,Root);
  FFileHelper::LoadFileToStringArray(Colliders,*(FPaths::ProjectContentDir()/TEXT("Yard/macro.csv")));
  Lines.Append(Colliders);
 }
 if(Player){Player->ReadMotion();Player->FoodWeb.roofs.Add(FVector(6,-150,31));Player->FoodWeb.roofs.Add(FVector(36,-302,4));}
 TMap<FString,UInstancedStaticMeshComponent*> Groups,Proxies;
 TSet<int32> Coats;
 if(Player)for(const auto& Animal:Player->FoodWeb.animals){
  const FString Names=TEXT(" mouse wolf fox dog cat squirrel bear deer rabbit ibex snowfox pika fennec jerboa ");
  if(Names.Contains(FString(TEXT(" "))+Animal.kind+TEXT(" ")))for(int I=0;I<Animal.count;I++)Coats.Add(Animal.id+I);
 }
 int RowNumber=0,Petals=0;
 for(const FString& Line:Lines){
  const bool Invisible=RowNumber++>=Lines.Num()-Colliders.Num();
  TArray<FString> T;Line.ParseIntoArray(T,TEXT(","));
  if(Player&&T.Num()>=8&&(T[0]=="crown"||(T[0]=="leaf"&&FCString::Atod(*T[5])>1.12)))
   Player->FoodWeb.roofs.Add(FVector(FCString::Atod(*T[2]),FCString::Atod(*T[3]),FCString::Atod(*T[4])));
  if(Player&&!Invisible&&T.Num()==8&&T[0]=="stem"&&T[1]=="507532"){
   auto& Flower=Player->Motion.AddDefaulted_GetRef();
   Flower.Flower=true;Flower.Rig=true;Petals=9;
   Flower.Pivot=FVector(FCString::Atod(*T[2]),FCString::Atod(*T[3]),0)*1000.;
   T.Add(FString::FromInt(Player->Motion.Num()-1));
  }else if(Player&&Petals>0&&T.Num()==8&&T[0]=="leaf"){
   T.Add(FString::FromInt(Player->Motion.Num()-1));--Petals;
  }else Petals=0;
  if(!Invisible&&T.Num()==8&&T[0]=="crown")T.Add(TEXT("8"));
  USceneComponent* Frame=Root;
  FString TrackKey;int32 MotionId=0;
  if(T.Num()==9||T.Num()==12){
   TrackKey=TEXT("_")+T.Last();int32 Index=FCString::Atoi(*T.Pop());MotionId=Index;
   if(Player&&Player->Motion.IsValidIndex(Index)){
    auto& Track=Player->Motion[Index];
    if(!Track.Node.IsValid()){
     auto* Pivot=NewObject<USceneComponent>(Yard);Pivot->SetupAttachment(Root);Pivot->RegisterComponent();Track.Node=Pivot;
    }
    Frame=Track.Node.Get();
   }
  }
  const bool Limb=T.Num()==11&&T[0]==TEXT("wood");
  const bool Strip=T.Num()==11&&(T[0]=="flow"||T[0]=="run"||T[0]=="trim");
  if(!Limb&&!Strip&&T.Num()!=8)continue;
  const bool Pond=T[0]==TEXT("water");
  const bool Box=Strip||T[0]==TEXT("box")||T[0]==TEXT("stem");
  auto& Proxy=Proxies.FindOrAdd(T[0]+TrackKey);
  if(!Proxy&&T[0]!=TEXT("mistbank")&&T[0]!=TEXT("trim")&&T[0]!=TEXT("grain")&&T[0]!=TEXT("relic")&&T[0]!=TEXT("detail")&&T[0]!=TEXT("bat")&&T[0]!=TEXT("bird")&&T[0]!=TEXT("plume")){
   Proxy=NewObject<UInstancedStaticMeshComponent>(Yard);
   Proxy->SetupAttachment(Frame);Proxy->SetStaticMesh((Limb||Pond)?Wood:Box?Cube:Ball);
   Proxy->SetCollisionProfileName(TEXT("BlockAll"));Proxy->ComponentTags.Add(FName(*T[0]));
   Proxy->SetVisibility(false);Proxy->SetCastShadow(false);Proxy->RegisterComponent();
  }
  auto& Group=Groups.FindOrAdd(T[0]+T[1]+TrackKey);
  if(!Group){
   Group=NewObject<UInstancedStaticMeshComponent>(Yard);
   Group->SetupAttachment(Frame);
   Group->SetStaticMesh((Limb||Pond)?Wood:(T[0]==TEXT("crown")||T[0]==TEXT("grain"))?Canopy:Strip?Cube:Box?Bevel:Smooth);
   Group->SetCollisionEnabled(ECollisionEnabled::NoCollision);
   Group->ComponentTags.Add(FName(*T[0]));
   Group->RegisterComponent();
   if(T[0]==TEXT("detail"))Group->SetCollisionEnabled(ECollisionEnabled::NoCollision);

   if(auto* Mat=Group->CreateDynamicMaterialInstance(0)){
    Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor::FromSRGBColor(FColor::FromHex(T[1])));
   }
  }
  FVector P(FCString::Atod(*T[2]),FCString::Atod(*T[3]),FCString::Atod(*T[4]));
  FVector Size(FCString::Atod(*T[5]),FCString::Atod(*T[6]),FCString::Atod(*T[7]));
  const FQuat Orientation=Strip?FRotationMatrix::MakeFromX(FVector(FCString::Atod(*T[8]),FCString::Atod(*T[9]),FCString::Atod(*T[10]))).ToQuat():Limb?FRotationMatrix::MakeFromZ(FVector(FCString::Atod(*T[8]),FCString::Atod(*T[9]),FCString::Atod(*T[10]))).ToQuat():FQuat::Identity;
  const FTransform Placement(Orientation,P*1000.,Size*10.);
  if(Proxy)Proxy->AddInstance(Placement);
  if(!Invisible)Group->AddInstance(Placement);
  if(Player&&!Invisible&&(T[0]=="host"||T[0]=="pet"||T[0]=="leaf"||T[0]=="crown"||T[0]=="bird")){
   auto& Surface=Player->Surfaces.AddDefaulted_GetRef();
   Surface.Center=P*1000.;Surface.Frame=Frame;Surface.Radius=Size*500.;
   Surface.Tint=FColor::FromHex(T[1]);
   Surface.Kind=T[0]=="host"?1:T[0]=="crown"?4:Coats.Contains(MotionId)&&Size.Size()>.1?2:T[0]=="leaf"?3:5;
  }
  if(Player&&T[0]==TEXT("relic")){
   Player->Relics.Add(P*1000.);Player->RelicMeshes.Add(Group);
  }
  if(Player&&T[0]==TEXT("crab"))Player->Crabs.Add(P*1000.);
 }
 if(Player){Player->Webs.AddUnique(FVector(-45190,1180,880));Player->ReadPeople();Player->AnimateForest();}
 auto* Mist=NewObject<UExponentialHeightFogComponent>(Yard);
 Mist->SetupAttachment(Root);Mist->SetMobility(EComponentMobility::Movable);
 if(Player){Player->OrbitSun=Sun;Player->OrbitFill=Fill;Player->StormFog=Mist;}
 Mist->SetFogDensity(.005f);
 Mist->SetFogHeightFalloff(.027f);
 Mist->SetFogInscatteringColor(FLinearColor(.54f,.61f,.78f));
 Mist->SetDirectionalInscatteringColor(FLinearColor(1.f,.52f,.24f));
 Mist->SetDirectionalInscatteringExponent(7.f);
 Mist->SetStartDistance(6200.f);
 Mist->SetFogMaxOpacity(.76f);
 Mist->RegisterComponent();
 auto* Glow=NewObject<UPointLightComponent>(Yard);
 Glow->SetupAttachment(Root);Glow->SetMobility(EComponentMobility::Movable);
 Glow->SetRelativeLocation(FVector(11000,-2810,1040));Glow->SetLightColor(FLinearColor(1.f,.31f,.052f));
 Glow->SetAttenuationRadius(4800.f);Glow->SetCastShadows(false);Glow->SetIntensity(65000.f);Glow->RegisterComponent();
 if(Player)Player->EmberLight=Glow;
 BuildValley(Yard,Root,Ball,Cube);
 Fill->RecaptureSky();
}

AMosquitoPawn::AMosquitoPawn(){
 PrimaryActorTick.bCanEverTick=true;
 auto* Body=CreateDefaultSubobject<USphereComponent>(TEXT("Body"));
 Body->InitSphereRadius(12.f);
 Body->SetCollisionProfileName(TEXT("Pawn"));
 SetRootComponent(Body);
 EyeCamera=CreateDefaultSubobject<UCameraComponent>(TEXT("Eye"));
 EyeCamera->PostProcessSettings.bOverride_MotionBlurAmount=true;
 EyeCamera->PostProcessSettings.MotionBlurAmount=0;
 EyeCamera->PostProcessSettings.bOverride_BloomIntensity=true;
 EyeCamera->PostProcessSettings.BloomIntensity=.42f;
 EyeCamera->SetupAttachment(Body);EyeCamera->bUsePawnControlRotation=false;EyeCamera->FieldOfView=105;
 Insect=CreateDefaultSubobject<USceneComponent>(TEXT("Insect"));
 Insect->SetupAttachment(Body);
 Legs=CreateDefaultSubobject<USceneComponent>(TEXT("Legs")); Legs->SetupAttachment(Insect);
 LeftWing=CreateDefaultSubobject<USceneComponent>(TEXT("LeftWing"));
 RightWing=CreateDefaultSubobject<USceneComponent>(TEXT("RightWing"));
 LeftWing->SetupAttachment(Insect); RightWing->SetupAttachment(Insect);
 LeftWing->SetRelativeLocation(FVector(0,0,2)); RightWing->SetRelativeLocation(FVector(0,0,2));
}
void AMosquitoPawn::BeginPlay(){
 Super::BeginPlay();
 SwatPalm=FImageUtils::ImportFileAsTexture2D(FPaths::ProjectContentDir()/TEXT("Yard/Palm.png"));Options.Load();LoadEffects();FString LevelText;if(FFileHelper::LoadFileToString(LevelText,*(FPaths::ProjectSavedDir()/TEXT("Difficulty.txt"))))Difficulty=FMath::Clamp(FCString::Atoi(*LevelText),0,4);LoadSubjects();ReadGold();ReadExpedition();BuildInsect();Respawn();StartLineage();ConnectSwarm();
 FString Bank;
 if(FFileHelper::LoadFileToString(Bank,*(FPaths::ProjectSavedDir()/TEXT("Swarm.txt"))))Swarm=FMath::Max(0,FCString::Atoi(*Bank));
 FString SavedMode;
 SetHeat(FFileHelper::LoadFileToString(SavedMode,*(FPaths::ProjectSavedDir()/TEXT("HeatVision.txt")))&&SavedMode.TrimStartAndEnd()==TEXT("1"),false);
 if(FFileHelper::LoadFileToString(SavedMode,*(FPaths::ProjectSavedDir()/TEXT("Skeeter.txt"))))AutoSlow=SavedMode.TrimStartAndEnd()!=TEXT("0");
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/yard.csv")));
 for(const FString& Row:Rows){
  TArray<FString> Col;Row.ParseIntoArray(Col,TEXT(","));
  if(Col.Num()==9&&(Col[0]==TEXT("bird")||Col[0]==TEXT("bat"))){const int Id=FCString::Atoi(*Col[8]);FlockTracks.Add(Id);if(Col[0]==TEXT("bat"))BatTracks.Add(Id);}
  if(Col.Num()!=8)continue;
  FVector Point(FCString::Atod(*Col[2]),FCString::Atod(*Col[3]),FCString::Atod(*Col[4]));


  if(Col[0]==TEXT("lizard"))Enemies.Add(Point*1000.);
  if(Col[0]==TEXT("spider"))Webs.Add(Point*1000.);
 }
 FString SavedAngle;
 if(FFileHelper::LoadFileToString(SavedAngle,*(FPaths::ProjectSavedDir()/TEXT("FOV.txt")))){
  SavedAngle.TrimStartAndEndInline();
  if(SavedAngle.IsNumeric())ApplyAngle(FCString::Atoi(*SavedAngle),false);
 }
}
void AMosquitoPawn::ApplyAngle(int32 Degrees,bool Save){
 FieldAngle=FMath::Clamp(Degrees,75,130);
 EyeCamera->SetFieldOfView(float(FieldAngle));
 if(Save && !FFileHelper::SaveStringToFile(FString::FromInt(FieldAngle),*(FPaths::ProjectSavedDir()/TEXT("FOV.txt")))){
  UE_LOG(LogTemp,Warning,TEXT("Could not save FOV"));
 }
}
void AMosquitoPawn::ToggleMenu(APlayerController* PC){
 SettingsOpen=!SettingsOpen;
 PC->SetShowMouseCursor(SettingsOpen);
 if(SettingsOpen){
  FInputModeGameAndUI Mode;
  Mode.SetHideCursorDuringCapture(false);
  PC->SetInputMode(Mode);
 }else{
  Options.Save();Options.Calibrating=false;
  ApplyAngle(FieldAngle,true);
  PC->SetInputMode(FInputModeGameOnly());
 }
}
void AMosquitoPawn::Respawn(){NextGate=0;Continuous=false;
 if(!ReplayFrozen){ReplayCount=ReplayEnd=0;ReplayTime=0;}
 CruiseInput=0;
 BodyF=75;Extreme=Trend=Thermal=0;
 Mood=0;Tracking=false;Counter.Reset();for(auto& Subject:Subjects){Subject.Notice=0;Subject.Hunt=FHuntState();}
 Ride.Reset();TapFlight=PlaceEgg=NearPond=OnPond=false;Feedback=0;Kick=0;SetActorLocation(Nest);Slow=Alert=Lockout=0;
 if(Controller)Controller->SetControlRotation(FRotator(6,0,0));
 Health=Energy=1;Flying=true;Falling=Full=Feeding=Consumed=false;
 Probe=MissTime=0;Surge=0;VeinUsed=false;Flow=1;BittenTrack=-1;BiteIssueTime=0;NearFood=OnFood=CanPierce=BiteClick=false;
 FootPart.Reset();FootItem=INDEX_NONE;
 VelocityMM=FVector::ZeroVector;Surface=FVector::UpVector;
 Hold=Threat=Grace=Dash=0;Jumps=0;
}
void AMosquitoPawn::Danger(FVector Point){
 if(GuardTime<=0&&AutoSlow&&Energy>.01f&&Lockout<=0){DangerPoint=Point;Slow=(Swarm>=30?3.f:2.5f)*Energy*StarPower();Lockout=Slow+1.5f;}
}
void AMosquitoPawn::Tick(float Dt){
 Super::Tick(Dt);Options.Apply(*this,Dt);WingAudioTick();
 auto* PC=Cast<APlayerController>(Controller);if(!PC)return;
 RoomTick(Dt,PC);
 if(CabinetKeys(PC))return;
 for(const FVector& Center:Webs){
  if(FVector::DistSquared(Center,GetActorLocation())>FMath::Square(18000.*(Gene(5)?Power(5):1.f)))continue;
  const FColor Silk=HeatVision&&Gene(5)?FColor(110,255,255):FColor(202,225,230);
  for(int32 Strand=0;Strand<12;++Strand){
   const double T=Strand*UE_PI/6.;
   const FVector A(0,FMath::Cos(T),FMath::Sin(T)),B(0,FMath::Cos(T+UE_PI/6.),FMath::Sin(T+UE_PI/6.));
   DrawDebugLine(GetWorld(),Center,Center+A*540.,Silk,false,-1.f,0,HeatVision&&Gene(5)?4.f:1.2f);
   for(int32 Ring=1;Ring<=12;++Ring){
     const FVector From=Center+A*(45.*Ring),To=Center+B*(45.*Ring);
     const FVector Mid=(From+To)*.5-FVector(0,0,Ring*.96);
     DrawDebugLine(GetWorld(),From,Mid,Silk,false,-1.f,0,HeatVision&&Gene(5)?4.f:.68f);
     DrawDebugLine(GetWorld(),Mid,To,Silk,false,-1.f,0,HeatVision&&Gene(5)?4.f:.68f);
    }
  }
 }
 const float LTPressure=PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftTriggerAxis);
 const double LTNow=FPlatformTime::Seconds();
 const bool LTActive=!SettingsOpen&&!Choosing&&!PC->WasInputKeyJustPressed(EKeys::Gamepad_Special_Right)
  &&!PC->WasInputKeyJustPressed(EKeys::Escape)&&!PC->WasInputKeyJustPressed(EKeys::Tab);
 if(!LTActive)LeftTriggerAt=-1;
 bool VisionTap=false;
 if(!LeftTriggerDown&&LTPressure>.35f){
  LeftTriggerDown=true;LeftTriggerAt=LTActive?LTNow:-1.;
 }else if(LeftTriggerDown&&LTPressure<=.2f){
  LeftTriggerDown=false;
  VisionTap=LeftTriggerAt>=0&&LTNow-LeftTriggerAt<=.25;
  LeftTriggerAt=-1;
 }
 if(PC->WasInputKeyJustPressed(EKeys::K))ToggleEffect(3);
 if(PC->WasInputKeyJustPressed(EKeys::M))ToggleEffect(1);
 if(PC->WasInputKeyJustPressed(EKeys::N))NightScore=!NightScore;
 if(PC->WasInputKeyJustPressed(EKeys::Escape)||PC->WasInputKeyJustPressed(EKeys::Tab)||PC->WasInputKeyJustPressed(EKeys::Gamepad_Special_Right)){
  ToggleMenu(PC);return;
 }
 if(SettingsOpen||Choosing){YStart=-1;CruiseInput=0;}
 if(SettingsOpen){float A=0,B=0;Options.Sample(PC,Dt,A,B);UpdateShoulder(0.f,PC);return;}
 if(!Choosing&&PC->WasInputKeyJustPressed(EKeys::I)){Draft=4;Choosing=true;return;}
 if(Choosing&&SwatFlash>0){SwatFlash-=Dt;return;}
 if(Choosing&&ReplayFrozen)ReplayElapsed+=Dt;
 if(Choosing&&Draft){GeneKeys(PC);return;}
 if(Choosing){
  if(PC->WasInputKeyJustPressed(EKeys::Gamepad_DPad_Right)||PC->WasInputKeyJustPressed(EKeys::Right))MutationIndex=(MutationIndex+1)%4;
  if(PC->WasInputKeyJustPressed(EKeys::Gamepad_DPad_Left)||PC->WasInputKeyJustPressed(EKeys::Left))MutationIndex=(MutationIndex+3)%4;
  if(PC->WasInputKeyJustPressed(EKeys::Gamepad_FaceButton_Bottom)||PC->WasInputKeyJustPressed(EKeys::Enter)){Inherit(MutationIndex);return;}
  const FKey Picks[]={EKeys::One,EKeys::Two,EKeys::Three,EKeys::Four};
  for(int32 I=0;I<4;I++)if(PC->WasInputKeyJustPressed(Picks[I])){Inherit(I);break;}
  return;
 }
 if(PC->WasInputKeyJustPressed(EKeys::Gamepad_DPad_Left))NightScore=!NightScore;
 if(PC->WasInputKeyJustPressed(EKeys::Gamepad_DPad_Right))ToggleEffect(1);
 Evolve(Dt*SimRate(),PC);
 Slow=FMath::Max(0.f,Slow-Dt); Lockout-=Dt;
 if(EmberLight.IsValid())EmberLight->SetIntensity(65000.f+7500.f*FMath::Sin(16*FlightClock)+5400.f*FMath::Sin(25*FlightClock));
 const double Speed=VelocityMM.Size();
 const int32 DetailTier=Slow>0?2:Speed>5600?0:Speed<4800||ShoreTier!=0?1:0;
 if(DetailTier!=ShoreTier){
  ShoreTier=DetailTier;
  for(int I=0;I<2;I++)for(auto& Part:ShoreLayers[I])if(Part.IsValid())Part->SetVisibility(I<ShoreTier);
 }
 const double WorldDt=RoomWorldStep(Dt);FlightClock+=WorldDt;PeopleTick(WorldDt);AnimateForest();
 const FVector Here=GetActorLocation();
 QuietFlight=PC->IsInputKeyDown(EKeys::LeftControl)||PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftTriggerAxis)>.35f;
 Feedback-=Dt;
 PlaceEgg=PC->IsInputKeyDown(EKeys::E)||PC->IsInputKeyDown(EKeys::Gamepad_FaceButton_Left);
 if(PC->WasInputKeyJustPressed(EKeys::Gamepad_FaceButton_Left))PadActive=true;
 for(const FVector& Bird:Flock)if(FVector::DistSquared(Here,Bird)<475.*475.)Danger(Bird);
 if(PC->WasInputKeyJustPressed(EKeys::G)||PC->WasInputKeyJustPressed(EKeys::Gamepad_RightThumbstick))ShowCones=!ShowCones;
 if(PC->WasInputKeyJustPressed(EKeys::T))ShowSenses=!ShowSenses;
 Detect(Dt*SimRate());Defenses(Dt*SimRate());
 FHitResult Future;
 if(VelocityMM.Size()>2600.&&GetWorld()->SweepSingleByChannel(Future,Here,Here+VelocityMM*.07,FQuat::Identity,ECC_Visibility,FCollisionShape::MakeSphere(12*BodyScale),FCollisionQueryParams(SCENE_QUERY_STAT(Predict),false,this))&&VelocityMM.Dot(Future.Normal)<-2600.)Danger(Future.ImpactPoint);
 for(const FVector& Jaw:GliderJaws)if(FVector::DistSquared(Here,Jaw)<325.*325.)Danger(Jaw);
 for(const FVector& Predator:Enemies)if(FVector::DistSquared(Here,Predator)<325.*325.)Danger(Predator);
 for(const FVector& Web:Webs)if(FVector::DistSquared(Here,Web)<475.*475.||(FMath::Abs(Here.X-Web.X)<220&&FVector::DistSquared(Here,Web)<540.*540.))Danger(Web);
 float X,Y;PC->GetInputMouseDelta(X,Y);
 FRotator Look=PC->GetControlRotation().GetNormalized();
 const float RX=FlightTuning::Stick(PC->GetInputAnalogKeyState(EKeys::Gamepad_RightX));
 const float RY=FlightTuning::Stick(PC->GetInputAnalogKeyState(EKeys::Gamepad_RightY));
 float Turn=X*Options.Mouse*.01f+RX*Options.StickSpeed*Dt;
 float Tilt=(Y*Options.Mouse*.01f+RY*Options.StickSpeed*Dt)*(Options.Invert?-1.f:1.f);
 Options.Sample(PC,Dt,Turn,Tilt);
 Look.Yaw+=Turn;Look.Pitch=FMath::Clamp(Look.Pitch+Tilt,-89.,89.);
 const double Lean=Flying&&!Feeding?FMath::Clamp(Turn/FMath::Max(.001f,Dt)/160.f,-1.f,1.f)*Options.Bank*FMath::Min(1.,VelocityMM.Size()/1800.):0.;
 Options.Roll=FMath::FInterpTo(Options.Roll,float(Lean),Dt,5.f);
 EyeCamera->SetWorldRotation(FRotator(Look.Pitch,Look.Yaw,Options.Roll));
 if(X!=0||Y!=0||PC->IsInputKeyDown(EKeys::ThumbMouseButton)||PC->IsInputKeyDown(EKeys::ThumbMouseButton2)||PC->IsInputKeyDown(EKeys::W))PadActive=false;
 if(RX!=0||RY!=0||FMath::Abs(PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftY))>.12f||PC->IsInputKeyDown(EKeys::Gamepad_FaceButton_Bottom))PadActive=true;
 PC->SetControlRotation(Look);
 if(PC->WasInputKeyJustPressed(EKeys::B))ToggleEffect(0);
 if(PC->WasInputKeyJustPressed(EKeys::R))Respawn();
 if(PC->WasInputKeyJustPressed(EKeys::H)){Options.Clean=!Options.Clean;Options.Save();}
 if(VisionTap||PC->WasInputKeyJustPressed(EKeys::V))SetHeat(!HeatVision);
 if(PC->WasInputKeyJustPressed(EKeys::F1)||PC->WasInputKeyJustPressed(EKeys::Gamepad_Special_Left)){Respawn();SetActorLocation(FVector(-71000,0,2300));PC->SetControlRotation(FRotator(-3,0,0));}
 if(PC->WasInputKeyJustPressed(EKeys::F2)){
  Flying=true;Falling=Feeding=false;Ride.Reset();Surface=FVector::UpVector;VelocityMM=FVector::ZeroVector;
  SetActorLocation(FVector(4000,-2550,1580));PC->SetControlRotation(FRotator::ZeroRotator);
 }
 if(PC->WasInputKeyJustPressed(EKeys::Home)||PC->WasInputKeyJustPressed(EKeys::O)){
  Flying=true;Falling=Feeding=TapFlight=Consumed=false;Ride.Reset();Surface=FVector::UpVector;VelocityMM=FVector::ZeroVector;
  const bool Sea=PC->WasInputKeyJustPressed(EKeys::O);
  SetActorLocation(Sea?FVector(2000,106000,3450):FVector(40000,5000,3200));PC->SetControlRotation(Sea?FRotator(-7.5,90,0):FRotator(-4.6,4.6,0));
 }
 GroveTick(PC);
 if(PC->WasInputKeyJustPressed(EKeys::F11))VisitDivide(PC);
 if(PC->WasInputKeyJustPressed(EKeys::Y))VisitRiver(PC);
 const bool WellTrip=PC->WasInputKeyJustPressed(EKeys::U);
 if(WellTrip||PC->WasInputKeyJustPressed(EKeys::L)){
  Flying=true;Falling=Feeding=TapFlight=Consumed=false;Ride.Reset();Surface=FVector::UpVector;VelocityMM=FVector::ZeroVector;
  SetActorLocation(WellTrip?FVector(36000,4250,3100):FVector(-1450,87600,2720));
  PC->SetControlRotation(WellTrip?FRotator(-31,90,0):FRotator(-11.34,96.84,0));
 }
 if(PC->WasInputKeyJustPressed(EKeys::F3)){
  Flying=true;Falling=Feeding=false;Ride.Reset();Surface=FVector::UpVector;VelocityMM=FVector::ZeroVector;
  SetActorLocation(FVector(-15990,-1000,500));PC->SetControlRotation(FRotator(-3.15,0,0));
 }
 if(PC->WasInputKeyJustPressed(EKeys::F6)){Respawn();SetActorLocation(FVector(-60100,8000,2400));PC->SetControlRotation(FRotator(2,0,0));}
 if(PC->WasInputKeyJustPressed(EKeys::F7)){Respawn();const FVector Bear=Motion.IsValidIndex(33)?Motion[33].At(FlightClock).TransformPosition(FVector(-110000,18000,0)):FVector(-110000,18000,0);SetActorLocation(Bear+FVector(-3200,-2600,1020));PC->SetControlRotation(FRotator(-1,39,0));}
 if(PC->WasInputKeyJustPressed(EKeys::F9)){Respawn();SetActorLocation(FVector(-60650,-24550,1160));PC->SetControlRotation(FRotator(.52,43.9,0));}
 if(PC->WasInputKeyJustPressed(EKeys::F10)){Respawn();const FVector Bunny=Motion.IsValidIndex(55)?Motion[55].At(FlightClock).TransformPosition(FVector(62000,42000,0)):FVector(62000,42000,0);SetActorLocation(Bunny+FVector(-690,-770,420));PC->SetControlRotation(FRotator(-5.3,48.14,0));}
 if(PC->WasInputKeyJustPressed(EKeys::F8)){Respawn();SetActorLocation(FVector(-66750,7050,1380));PC->SetControlRotation(FRotator(16.36,0,0));}
 if(PC->WasInputKeyJustPressed(EKeys::C)){Respawn();SetActorLocation(FVector(-15000,-4000,3000));PC->SetControlRotation(FRotator(-15,0,0));}
 if(!Shared||RoomHost)Weather.rainFrequency=Options.RainFrequency;
 StreamFrontier();WeatherTick();BendPlants();
 const int Thumb=int(PC->WasInputKeyJustPressed(EKeys::ThumbMouseButton2))-int(PC->WasInputKeyJustPressed(EKeys::ThumbMouseButton));
 if(Thumb){
  if(CruiseInput*Thumb<0){
   CruiseInput=0;VelocityMM=FVector::ZeroVector;
  }else CruiseInput=CruiseInput==Thumb?2*Thumb:Thumb;
  Note=CruiseInput==0?FString(TEXT("Stopped")):FString(Thumb>0?TEXT("Forward"):TEXT("Reverse"))+(FMath::Abs(CruiseInput)==2?TEXT(" boost"):TEXT(" cruise"));NoteTime=1;
 }
 const bool JumpPress=(PC->WasInputKeyJustPressed(EKeys::SpaceBar)||PC->WasInputKeyJustPressed(EKeys::MiddleMouseButton)||PC->WasInputKeyJustPressed(EKeys::Gamepad_FaceButton_Bottom))&&Hold<=0&&!Consumed;
 if(JumpPress)TapFlight=Flying;
 if(JumpPress&&!Flying&&Jumps<2){
  if(Charge>=1&&Hybrid(1)){Charge=0;Flying=Consumed=true;Falling=false;VelocityMM=Look.Vector()*7000.+FVector::UpVector*3000.;Dash=.70f;Kick=.46f;}
  else{Kick=.46f;Falling=true;VelocityMM=Surface*2150.;++Jumps;Grace=.1f;}
 }
 if((PC->WasInputKeyJustPressed(EKeys::X)||PC->WasInputKeyJustPressed(EKeys::Gamepad_FaceButton_Right))&&Energy>DashCost()&&Dash<=0&&ExtraDash<=0){
  VelocityMM=Look.Vector()*7000.;Dash=.55f;EchoDash();Energy-=DashCost();
 }
 const bool Trigger=PC->GetInputAnalogKeyState(EKeys::Gamepad_RightTriggerAxis)>.45f;
 BiteClick=PC->WasInputKeyJustPressed(EKeys::LeftMouseButton)||(Trigger&&!TriggerHeld);
 TriggerHeld=Trigger;
 for(float Left=FMath::Min(Dt,.1f)*(Shared?1.f:SimRate());Left>0&&!Choosing;){
  const float Slice=FMath::Min(Left,.005f);Simulate(Slice,PC);Left-=Slice;
 }
 if(GetActorLocation().X< -78000)for(const auto& Bug:FoodWeb.animals)if(Bug.kind==TEXT("firefly")){
  const FVector At=Bug.p*1000.;
  if(FVector::DistSquared(At,GetActorLocation())<23000.*23000.){
   const float PulseGlow=FMath::Pow(.5+.5*FMath::Sin(4.*FlightClock+Bug.id*2.31),4.);
   DrawDebugPoint(GetWorld(),At,2+5*PulseGlow,FColor(225,255,108),false,-1.f);
  }
 }
 UpdateShoulder(Dt,PC);if(!Choosing){TrackStats(Dt);Discover(Dt);RecordFlight(Dt);}RippleTick(Dt);
}

void AMosquitoPawn::Simulate(float Dt,APlayerController* PC){
 auto Key=[PC](FKey K){return PC->IsInputKeyDown(K);};
 if(!Draining)Cycle=FMath::Min(20.,Cycle+Dt*StarPower()*(Exotic(9)?2:1)*(Flying?2.:1.)+1.e-10);
 Surge=FMath::Max(0.f,Surge-Dt);Dash-=Dt;Grace-=Dt;Kick=FMath::Max(0.f,Kick-Dt);
 if(!Key(EKeys::SpaceBar)&&!Key(EKeys::MiddleMouseButton)&&!Key(EKeys::Gamepad_FaceButton_Bottom)){
  if(TapFlight&&!Consumed&&Flying&&Energy>0){if(Gene(3)){Chain=ChainTime>0?Chain%3+1:1;ChainTime=.75f;if(Chain==3)NoiseBurst=.55f;}VelocityMM.Z=FMath::Min(Gene(3)?7000.:4600.,FMath::Max(0.,VelocityMM.Z)+2450.+(Gene(3)?720.*Chain*Power(3):0.));Kick=.46f;}
  TapFlight=false;Hold=0;Consumed=false;
 }
 else if((Hold+=Dt/(Shared?1.f:SimRate()))>=.34f-1.e-6f&&!Consumed){
  Consumed=true;
  if(Flying){Flying=false;Falling=true;Grace=0;SnapNearby();}
  else if(Energy>0){Flying=true;Falling=false;Grace=.15f;VelocityMM=Surface*1400.;}
 }
 if(Energy<=0&&Flying){Flying=false;Falling=true;}
 const FVector Eye=PC->GetControlRotation().Vector();
 const FVector Side=FRotationMatrix(PC->GetControlRotation()).GetUnitAxis(EAxis::Y);
 if(Key(EKeys::W)||Key(EKeys::S)||Key(EKeys::Up)||Key(EKeys::Down)||FMath::Abs(PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftY))>.2f)CruiseInput=0;
 bool Run=Key(EKeys::LeftShift)||Key(EKeys::Gamepad_LeftThumbstick)||FMath::Abs(CruiseInput)==2;
 PowerTick(Dt,Run);
 const bool Walking=!Flying&&!Falling&&ZoomLevel==0&&!Run;
 const double Down=!Flying&&!Falling&&ZoomLevel==0?-Eye.Dot(Surface):0.;
 const double AngleDown=FMath::RadiansToDegrees(FMath::Asin(FMath::Clamp(Down,0.,1.)));
 const double AimBlend=Run?(Down>.84?1.:0.):FMath::SmoothStep(26.,64.,AngleDown);
 const bool Precise=AimBlend>=1.;
 // Use the surface tangent so pitch doesn't reduce forward speed a second time.
 const FVector Along=Precise?FVector::CrossProduct(Side,Surface).GetSafeNormal():
  Walking?FVector::VectorPlaneProject(Eye,Surface).GetSafeNormal():Eye;
 FVector Wish=Along*((CruiseInput>0||Key(EKeys::W)||Key(EKeys::Up))-(CruiseInput<0||Key(EKeys::S)||Key(EKeys::Down)))+Side*((Key(EKeys::D)||Key(EKeys::Right))-(Key(EKeys::A)||Key(EKeys::Left)));
 Wish+=Along*FlightTuning::Stick(PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftY))+Side*FlightTuning::Stick(PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftX));
 if(Flying)Wish+=FVector::UpVector*((Key(EKeys::Q)||Key(EKeys::Gamepad_RightShoulder))-(Key(EKeys::Z)||Key(EKeys::Gamepad_LeftShoulder)));
 else Wish=FVector::VectorPlaneProject(Wish,Surface);
 Wish=Wish.GetClampedToMaxSize(1.);
 double Speed=Flying?((Key(EKeys::LeftControl)||PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftTriggerAxis)>.35f)?320.:Run?16000.:2000.):Run?1200.:Options.WalkSpeed;
 if(!QuietFlight)Speed*=1.+1.5*FMath::Min(1.f,Surge*.5f);
 if(WakeTime>0)Speed*=1.6;
 if(Full&&Gene(2))Speed*=1.+.18*Power(2);
 if(Flying&&!QuietFlight)Speed*=FlightGain();
 if(Flying)Speed*=Options.FlightSpeed*.01*ExoticSpeed();
 Speed*=StarPower()*(1.+.12*Rank(0));
 Speed=FMath::Lerp(Speed,double(Options.FootSpeed)*BodyScale,AimBlend);
 if(Dash<.46f){
  if(Falling)VelocityMM+=(Wish*3000.-FVector::UpVector*8000.)*Dt;
  else if(Precise)VelocityMM=Wish*(double(Options.FootSpeed)*BodyScale);
  else VelocityMM=FMath::VInterpTo(VelocityMM,Wish*Speed,Dt,(Flying?10.f:28.f)*StarPower()*(1.f+.2f*Rank(2)));
 }
 FHitResult Hit;
 const FVector Drift=Flying&&!Gene(2)&&!QuietFlight?FVector(120,290+120*FMath::Sin(FlightClock*1.7f),40)*(1-BodyScale):FVector::ZeroVector;
 const FVector Driven=Flying?VelocityMM*(Weather.govern*MoveRate())+FVector(Weather.windX,Weather.windY,Weather.windZ)*1000.:VelocityMM*MoveRate();
 AddActorWorldOffset((Driven+Drift)*Dt,true,&Hit);
 if(Hit.bBlockingHit){
  if(Health>0&&GuardTime<=0){const double Excess=FMath::Max(0.,-VelocityMM.Dot(Hit.Normal)*.001-2.6);Health-=(Excess*.0014+Excess*Excess/5476)*(1.+.15*Difficulty)/(1.+Rank(1)*.25)/Reserve();
  if(Health<=0)Cause=TEXT("Impact");}
  const double Closing=VelocityMM.Dot(Hit.Normal);
  VelocityMM=FVector::VectorPlaneProject(VelocityMM,Hit.Normal);
  if(Gene(3)&&Flying&&Closing< -1300&&Hit.GetComponent()&&Hit.GetComponent()->ComponentHasTag(TEXT("crown")))VelocityMM-=Hit.Normal*(Closing*.75);
  if(!Flying&&Grace<=0){Surface=Hit.Normal;Falling=false;Kick=0;Jumps=0;}
 }
 FCollisionQueryParams Params(SCENE_QUERY_STAT(Mosquito),false,this);
 FVector P=GetActorLocation();
 FHitResult Support;
 if(!Flying&&Grace<=0){
  double Best=16.*BodyScale;
  const FVector Directions[]={-Surface,Eye,FVector::UpVector,-FVector::UpVector,FVector::RightVector,-FVector::RightVector,FVector::ForwardVector,-FVector::ForwardVector};
  for(FVector D:Directions){
   FHitResult H;
   if(GetWorld()->LineTraceSingleByChannel(H,P,P+D*Best,ECC_Visibility,Params)&&H.Distance<Best){
    Best=H.Distance;Support=H;
   }
  }
  Falling=!Support.bBlockingHit;
  if(!Falling){
   Surface=Support.Normal;Kick=0;Jumps=0;
   SetActorLocation(Support.ImpactPoint+Surface*(12.1*BodyScale),true);
   VelocityMM=FVector::VectorPlaneProject(VelocityMM,Surface);
  }
 }
 auto Edible=[](const FHitResult& H){
  return H.GetComponent()&&(H.GetComponent()->ComponentHasTag(TEXT("host"))||H.GetComponent()->ComponentHasTag(TEXT("pet"))||H.GetComponent()->ComponentHasTag(TEXT("snake")));
 };
 const FVector Feet=GetActorLocation();
 const bool SamePart=FootPart.IsValid()&&Support.GetComponent()==FootPart.Get()&&Support.Item==FootItem;
 OnFood=!Flying&&!Falling&&Support.bBlockingHit&&Edible(Support)&&FVector::DistSquared(Feet,Support.ImpactPoint)<16.*16.*BodyScale*BodyScale;
 FHitResult Bite;
 const bool HitFood=GetWorld()->LineTraceSingleByChannel(Bite,Feet,Feet+Eye*(240.*BodyScale),ECC_Visibility,Params)&&Edible(Bite);
 NearFood=HitFood;
 if(!NearFood&&!OnFood&&!Sated()&&MealsLearned<3){
  FHitResult Below;
  NearFood=GetWorld()->LineTraceSingleByChannel(Below,Feet,Feet-FVector::UpVector*(240.*BodyScale),ECC_Visibility,Params)&&Edible(Below);
 }
 CanPierce=!Sated()&&OnFood&&HitFood&&Eye.Dot(Surface)<-.90&&Bite.Distance<=17.f*BodyScale&&
  Bite.GetComponent()==Support.GetComponent()&&Bite.Item==Support.Item&&Wish.IsNearlyZero()&&VelocityMM.Size()<50.;
 if(!CanPierce||!SamePart)Feeding=false;
 if(!Feeding)Flow=CanPierce?PierceRate(Bite):1;
 BiteIssueTime-=Dt;
 if(CanPierce&&SamePart)BiteIssueTime=0;
 if(BiteClick&&(!CanPierce||!SamePart)&&!NearPond&&(NearFood||(!Flying&&!Falling))){
  BiteIssueTime=1.9f;
  BiteIssue=Sated()?TEXT("Full / Health and stamina restored"):
   Flying||Falling?TEXT("Land before feeding"):!OnFood?TEXT("Try exposed skin or fur"):
   CruiseInput&&!Wish.IsNearlyZero()?TEXT("Stop cruise with the opposite thumb button"):
   !Wish.IsNearlyZero()||VelocityMM.Size()>=50?TEXT("Stop moving before feeding"):
   Eye.Dot(Surface)>=-.9?TEXT("Aim straight down at your feet"):TEXT("Settle on one body part and try again");
 }
 if(CanPierce&&SamePart&&BiteClick){Feeding=!Feeding;if(Feeding){if((Flow==2||Flow==4)&&!VeinUsed){RedSurge=Flow==4;Surge=SurgeDuration=(RedSurge?16.f:8.f)*StarPower()*(Exotic(12)?2:1);VeinUsed=true;}Bitten(Support.GetComponent());}}
 if(BiteClick&&!CanPierce&&!Flying&&!Falling&&NearFood)MissTime=.09;
 if(Flying||Falling)MissTime=0;
 const double Extension=Feeding?1.:MissTime>0?.42:0.;
 Probe+=FMath::Clamp(Extension-Probe,-6.*Dt,7.*Dt);
 MissTime=FMath::Max(0.,MissTime-Dt);
 BiteClick=false;
 if(!Flying&&!Falling)StridePhase=FMath::Fmod(StridePhase+Dt*2.*UE_PI*FMath::Min(10.,VelocityMM.Size()*.012),2.*UE_PI);
 Ride.Reset();
 if(!Falling&&!Flying&&Support.GetComponent())Ride=Support.GetComponent()->GetAttachParent();
 FootPart=Support.bBlockingHit?Support.GetComponent():nullptr;FootItem=Support.Item;
 static constexpr float Burn[]={1,1.5f,2.25f,3.5f,5},Boost[]={1,1.3f,1.7f,2.2f,3},Restore[]={1,.88f,.75f,.6f,.45f};
 Climate(Dt);
 if(Health<=0||Extreme>=15){Hatch();return;}
 const float HeatScale=FMath::Abs(Thermal)<.01?0.f:float(Thermal);
 float Regen=.5f*StarPower()*Restore[Difficulty]*(1+.25f*FMath::Max(0.f,HeatScale)),Drain=2.f*Burn[Difficulty]/StarPower();
 float Hunger=1+.43f*(Exotic(14)?FMath::Min(0.f,HeatScale):HeatScale);
 if(!Flying&&!Falling&&Wish.IsNearlyZero()){
  if(Exotic(7))Hunger*=.1f;
  if(Fusion(4)&&BodyF<=42)Hunger=0;
  if(Exotic(10)&&Support.GetComponent()&&(Support.GetComponent()->ComponentHasTag(TEXT("wood"))||Support.GetComponent()->ComponentHasTag(TEXT("crown"))))Regen*=6;
  if(Exotic(16)&&OnPond)Regen*=8;
 }
 if(Feeding&&Fusion(2))Regen*=1.5f;
 Health=FMath::Min(1.f,Health+Dt*(Feeding?Regen*Flow*(Swarm>=5?.26f:.2f):-Drain*Hunger/(1800+450*Rank(1))/Reserve()));
 const float Cost=Run&&!QuietFlight&&!Wish.IsNearlyZero()?Boost[Difficulty]:1.f;
 Energy=FMath::Clamp(Energy+Dt*(Feeding?.2f*Flow*Regen:Flying?-Drain/Reserve()*(1+.56f*FMath::Max(0.f,Exotic(13)?0.f:-HeatScale))*Cost/(450.f*(1.f+.01f*FMath::Min(50,Swarm))):Falling?0.f:Regen/(Wish.IsNearlyZero()?120:Run?600:300)),0.f,1.f);
 if(Exotic(3)&&Flying&&!Weather.sheltered&&Weather.daylight>.6&&Weather.front<.15)Energy=FMath::Min(1.f,Energy+Dt*(Fusion(3)?.024f:.012f));
 if(Feeding)GuardTime=0;
 if(Feeding&&Sated()){
  if(Gene(10))for(auto& C:Subjects)if(C.Kind==TEXT("awake")&&FVector::Dist(C.Eye,Feet)<1500&&C.Immune<=FlightClock){C.SleepUntil=FlightClock+7*Power(10);C.Immune=FlightClock+32;C.Notice=0;}
  Full=true;VeinUsed=false;Feeding=CanPierce=false;++MealsLearned;
  if(Exotic(2))Stacks=FMath::Min(5,Stacks+1);
  if(Flow>1||Capillary){
   Flying=true;Falling=TapFlight=false;Ride.Reset();VelocityMM=Surface*2400.;Surface=FVector::UpVector;
   Kick=.46f;Dash=.12f;Grace=.2f;Hold=0;Consumed=true;Jumps=0;
   FRotator Outward=PC->GetControlRotation();Outward.Pitch=7;PC->SetControlRotation(Outward);
   Note=TEXT("Full   /   Taking flight");NoteTime=1.1f;
  }
 }
 const float RiskDt=Shared?Dt*SimRate():Dt;
 if(Threat>.18f&&Threat-RiskDt<=.18f)Danger(SwatSource);
 if(Health<=0){Hatch();return;}
 if(Threat>0&&(Threat-=RiskDt)<=0&&FVector::Dist(P,EscapeFrom)<260.)Swatted();
 const bool WasOnPond=OnPond;
 OnPond=!Flying&&!Falling&&Surface.Z>.25&&Support.GetComponent()&&Support.GetComponent()->ComponentHasTag(TEXT("water"));
 if(OnPond&&!WasOnPond&&Gene(6)&&VelocityMM.Size()>150)WakeTime=1.4f*Power(6);
 NearPond=OnPond;
 if(!OnPond){
  FHitResult Pool;
  NearPond=GetWorld()->LineTraceSingleByChannel(Pool,Feet,Feet-FVector::UpVector*(130.*BodyScale),ECC_Visibility,Params)&&Pool.GetComponent()&&Pool.GetComponent()->ComponentHasTag(TEXT("water"));
 }
 SpawnSac(Support.ImpactPoint,Dt);
 if(GuardTime<=0){
 for(const FVector& Web:Webs)if(Health>0&&FMath::Abs(Web.X-P.X)<20+12*BodyScale&&FVector::DistSquared(Web,P)<540.*540.){Cause=TEXT("Silk");Health=0;}
 for(int I=0;I<Flock.Num()&&Health>0;++I)if(!Distracts(Flock[I])&&FVector::Dist(Flock[I],P)<153+12*BodyScale){PredatorName=FlockBats[I]?TEXT("Bat"):TEXT("Bird");Cause=TEXT("Predator");Health=0;}
 for(const FVector& Jaw:GliderJaws)if(Health>0&&!Distracts(Jaw)&&FVector::Dist(Jaw,P)<63+12*BodyScale){PredatorName=TEXT("Glider");Cause=TEXT("Predator");Health=0;}
 for(const FVector& Enemy:Enemies)if(Health>0&&!Distracts(Enemy)&&FVector::Dist(Enemy,P)<144+12*BodyScale){PredatorName=TEXT("Lizard");Cause=TEXT("Predator");Health=0;}
 }
 if(Health>0)CoastTick(Dt);
 if(Health>0)RiverTick(Dt);
 const bool InShaft=FMath::Abs(P.X-36000)<1010&&FMath::Abs(P.Y-8000)<1010;
 if(Health<=0||P.Z<(InShaft?-12500:-1000)){if(Health>0)Cause=TEXT("Boundary");Hatch();}
}
void AFlightHUD::DrawHUD(){
 Super::DrawHUD();
 auto* M=Cast<AMosquitoPawn>(GetOwningPawn());if(!M||!Canvas)return;
 StormView(M);DrawSenses(M);DrawHeat(M);if(!M->Choosing)DrawGold(M);
 float X=Canvas->SizeX*.5f,H=Canvas->SizeY;
 const float PromptY=H-49.f-FMath::Clamp(H/48.f,10.f,24.f);
 const bool Alerting=M->Slow>0||M->Alert>.72f||M->Threat>0;
 auto Comic=[&](FString Words,float Top,int Style){
  Words=Words.ToUpper();
  const FLinearColor Ink(.012f,.005f,.035f),Paper=Style==1?FLinearColor(1,.26f,.17f):Style==2?FLinearColor(.16f,1,.72f):FLinearColor(1,.81f,.04f);
  float TW=0,TH=0;GetTextSize(Words,TW,TH,nullptr,1.f);
  const float FontScale=FMath::Min(1.55f,(2*X-68)/FMath::Max(1.f,TW));
  TW*=FontScale;TH*=FontScale;
  float L=X-TW*.5f-19,W=TW+38,BH=TH+12;
  DrawRect(Ink,L+4,Top+4,W+3,BH+3);
  DrawRect(FLinearColor(.72f,.08f,.76f),L+3,Top+3,W+2,BH+2);
  DrawRect(Ink,L-2,Top-2,W+4,BH+4);
  DrawRect(Paper,L,Top,W,BH);
  for(int J=0;J<3;J++)DrawLine(L+2+J*4,Top+BH-4,L+6+J*4,Top+BH-13,Ink,2.f);
  DrawText(Words,Ink,L+19,Top+6,nullptr,FontScale);
  DrawText(Words,Ink,L+20,Top+6,nullptr,FontScale);
 };
 if(M->Threat>0 && M->SwatPalm){
  const float Progress=1-FMath::Clamp(M->Threat/.36f,0.f,1.f);
  const FVector Offset=(M->EscapeFrom-M->GetActorLocation())/260.;
  const float Size=H*(.57f+1.94f*Progress*Progress);
  const float CX=X+H*(.31f*(1-Progress)+FVector::DotProduct(Offset,M->EyeCamera->GetRightVector()));
  const float CY=H*(-.07f+.57f*Progress-FVector::DotProduct(Offset,M->EyeCamera->GetUpVector()));
  DrawTexture(M->SwatPalm,CX-Size/3,CY-Size*.375f,Size*2/3,Size,1,1,-1,-1,FLinearColor::White,BLEND_Translucent);
 }
 ClimateEdges(M);DrawRipple(M);DrawSurge(M);
 if(!M->Options.Clean){
 DrawMeters(M,X);
 HuntFace(M->Mood);
 if(M->Slow>0)Comic(TEXT("SKEETER-TIME"),93,1);
 }
 if(!M->Options.Clean&&M->Alert>.01f){
  DrawRect(FLinearColor::Black,X-70,80,140,3);
  DrawRect(FLinearColor(1.f,M->Alert>.72f?.12f:.62f,.04f),X-70,80,140*M->Alert,3);
 }
 if(!M->ThirdPerson)for(int i=-8;i<=8;i++)DrawLine(X+i,H,X,H*((M->Feeding?.54f:.75f)-.058f*FMath::Sin(UE_PI*M->Kick/.46f)),FLinearColor::Black,1.6f);
 if(!M->Options.Clean&&!M->Choosing&&!M->SettingsOpen){
  if(M->Slow>0){
   const FVector D=(M->DangerPoint-M->GetActorLocation()).GetSafeNormal();
   const bool Back=D.Dot(M->EyeCamera->GetForwardVector())<0;
   FVector2D Arrow(D.Dot(M->EyeCamera->GetRightVector()),-D.Dot(M->EyeCamera->GetUpVector()));
   Arrow=Arrow.Size()<.04?FVector2D(0,Back?1:-1):Arrow.GetSafeNormal();
   FVector2D Edge(-Arrow.Y,Arrow.X);
   for(int I=0;I<2;I++){
    const FVector2D Tip=FVector2D(X,H*.5)+Arrow*(H*.19-16*I);
    for(int Side:{-1,1}){
     const auto Tail=Tip-Arrow*16.+Edge*(Side*13.);
     DrawLine(Tip.X,Tip.Y,Tail.X,Tail.Y,I?FLinearColor::Yellow:FLinearColor(1,.09f,.02f),5.f);
    }
   }
   DrawText(Back?TEXT("BEHIND"):TEXT("AHEAD"),FLinearColor::White,X-25,133);
  }
  if(M->NearPond){
   FString Prompt=M->PadActive?TEXT("Hold A to land on water"):TEXT("Hold Space to land on water");
   if(M->Eggs>=10)Prompt=TEXT("100 eggs   /   Royal Hatch earned");
   else if(M->OnPond){
    Prompt=M->PadActive?TEXT("Hold X to lay 10 eggs"):TEXT("Hold E to lay 10 eggs");
    if(M->Draining){
     if(M->AwayFromSac)Prompt=TEXT("Return to unfinished sac");
     else Prompt=FString::Printf(TEXT("%s   %d/10"),M->PlaceEgg?TEXT("Laying"):M->PadActive?TEXT("Hold X to resume"):TEXT("Hold E to resume"),M->Laid);
    }else if(M->Feedback>0)Prompt=M->BlockedEgg?TEXT("Move one body length"):TEXT("Nest set");
    else if(!M->ReadyEgg())Prompt=FString::Printf(TEXT("Charging   %ds"),FMath::CeilToInt(20.-M->Cycle));
    Prompt+=FString::Printf(TEXT("    %d/100"),10*M->Eggs+M->Laid);
   }
   if(!Alerting)Comic(Prompt,PromptY,2);
  }
 }
 if(!M->Sated()&&!M->Choosing&&!M->SettingsOpen&&!M->Options.Clean){
  const FLinearColor Mint(.26f,1.f,.72f);
  const bool Teach=M->MealsLearned<3&&!M->Options.Clean;
  const float Y=PromptY;
  if(M->CanPierce){
   DrawRect(Mint,X-2,H*.5f-2,4,4);
   DrawRect(Mint,X-7,H*.5f+7,14,2);
  }
  if(M->CanPierce&&(M->Flow>1||M->Capillary)&&M->HeatVision){
   const bool Arterial=M->Flow==4;
   DrawRect(FLinearColor(.01f,.02f,.02f,.91f),X-135,Y-42,270,28);
   DrawText(Arterial?TEXT("Artery 4x / 16s / High risk"):M->Capillary?TEXT("Capillary  1x"):TEXT("Vein  2x / 8s"),Arterial?FLinearColor(1,.16f,.18f):M->Capillary?FLinearColor(1,.4f,.66f):FLinearColor(.66f,.26f,1),X-114,Y-39,nullptr,1.16f);
  }
  if(Teach&&M->BiteIssueTime<=0&&!M->NearPond&&(M->OnFood||M->NearFood)){
   const TCHAR* Hint=M->Feeding?TEXT("Feeding   /   Click to release"):M->CanPierce?TEXT("Left click to pierce and feed"):M->OnFood?TEXT("Hold still and aim down at your feet"):TEXT("Hold Space to land on skin or fur");
   if(M->PadActive)Hint=M->Feeding?TEXT("Feeding   /   RT to release"):M->CanPierce?TEXT("Press RT to pierce and feed"):M->OnFood?TEXT("Hold still and aim down at your feet"):TEXT("Hold A to land on skin or fur");
   if(!Alerting)Comic(Hint,Y,M->CanPierce?2:0);
  }
 }
 if(!M->Choosing&&!M->SettingsOpen&&!M->Options.Clean){
  if(Alerting||!M->Counter.IsEmpty()){
   const FVector Dir=(M->DangerPoint-M->GetActorLocation()).GetSafeNormal();
   const double Side=Dir.Dot(M->EyeCamera->GetRightVector()),Up=Dir.Dot(M->EyeCamera->GetUpVector());
   const TCHAR* Way=FMath::Abs(Up)>.72?(Up>0?TEXT("ABOVE"):TEXT("BELOW")):FMath::Abs(Side)>.64?(Side>0?TEXT("RIGHT"):TEXT("LEFT")):Dir.Dot(M->EyeCamera->GetForwardVector())<0?TEXT("BEHIND"):TEXT("AHEAD");
   Comic(M->Slow>0?FString(TEXT("DANGER / "))+Way:M->Threat>0?FString(TEXT("DODGE!")):!M->Counter.IsEmpty()?M->Counter:FString(M->Tracking?TEXT("SPOTTED!"):TEXT("HEARD YOU!")),PromptY,1);
  }else if(M->BiteIssueTime>0&&!M->NearPond){Comic(M->BiteIssue,PromptY,0);
  }else if(M->NoteTime>0&&!M->NearPond&&!M->OnFood&&!M->NearFood){
   const auto& Msg=M->Note;
   if(Msg.Contains(TEXT("HEARD YOU"))||Msg.Contains(TEXT("SPOTTED YOU"))||Msg.Contains(TEXT("Brushed"))||Msg.Contains(TEXT("Seek cover"))||Msg.Contains(TEXT("Scratch")))Comic(Msg,PromptY,0);
   else{
    float W=0,T=0;GetTextSize(Msg,W,T,nullptr,1.f);DrawRect(FLinearColor(.009f,.024f,.03f,.95f),X-W*.5f-14,PromptY,W+28,T+14);
    DrawText(Msg,FLinearColor(.33f,1,.78f),X-W*.5f,PromptY+7);
   }
  }
 }
 if(M->Choosing&&M->SwatFlash>0){if(!M->Options.Clean)Comic(TEXT("SWATTED!"),PromptY,1);return;}
 if(M->Choosing&&M->Draft)DrawGenes(M);
 else if(M->Choosing){
  const float CX=X-FMath::Clamp((Canvas->SizeX-580)*.5f,0.f,139.f);
  const float Y=H*.5f-144;
  DrawRect(FLinearColor(.02f,.05f,.06f,.97f),CX-270,Y,540,288);Spectrum(CX-270,Y,540);
  DrawText(FString::Printf(TEXT("%d eggs    /    +%g%% trait power    /    %d picks left"),M->InheritedEggs,.5*M->InheritedEggs,M->Choices),FLinearColor::Yellow,CX-244,Y+16,nullptr,1.35f);
  DrawText(M->Royal?TEXT("ROYAL HATCH     One rescue this life"):TEXT("Extra picks at 3, 6 and 10 sacs"),FLinearColor::White,CX-244,Y+44);
  const TCHAR* Names[]={TEXT("Swiftwing     Flight speed"),TEXT("Carapace     Longer life and softer impacts"),TEXT("Reflex     Acceleration"),TEXT("Whisper     Slower sight and sound detection")};
  for(int I=0;I<4;I++){
   const bool Done=(M->Picked&(1<<I))!=0;
   auto Tint=Lineage::Pigment(Lineage::Core[I]);Tint.A=M->MutationIndex==I?.32f:.09f;
   DrawRect(Tint,CX-252,Y+69+29*I,504,27);Tint.A=1;
   DrawRect(Tint,CX-252,Y+69+29*I,4,27);
   DrawText(Lineage::Label(Lineage::Core[I]),Tint,CX+167,Y+75+29*I);
   DrawText(FString::Printf(TEXT("%s%d    %s    Lv %d"),Done?TEXT("[+] "):TEXT(""),I+1,Names[I],M->Traits[I]),Done?Tint:FLinearColor::White,CX-241,Y+74+29*I,nullptr,1.1f);
  }
  DrawText(FString::Printf(TEXT("Swarm %d    /    +%d%% flight endurance"),M->Swarm,FMath::Min(50,M->Swarm)),FLinearColor::Yellow,CX-241,Y+197);
  DrawText(!M->SaveOK?TEXT("Session only"):M->Swarm<5?TEXT("5 sacs unlock faster healing"):M->Swarm<15?TEXT("Healing unlocked. At 15, quieter wings"):M->Swarm<30?TEXT("Quiet wings unlocked. At 30, longer Skeeter-Time"):TEXT("Healing, quiet wings and extended Skeeter-Time unlocked"),FLinearColor::White,CX-241,Y+222);
  DrawText(TEXT("Arrows or D-pad to preview    /    Enter or A to choose"),FLinearColor::White,CX-241,Y+252);
 }
 if(M->Choosing&&M->Draft!=4)DrawPreview(M);
 if(M->Choosing&&M->Draft!=1&&M->Draft!=4&&!M->FounderBonus&&M->Fatality.Num()==4){
  FlightReplay(M);
  const float Scale=FMath::Min(1.f,(H-318.f)/152.f);
  if(Scale>0){
   const float Left=X-290*Scale,Top=H*.5f-159-76*Scale;
   const FLinearColor Coral(1,.29f,.19f);
   DrawRect(FLinearColor(.061f,.023f,.035f,.98f),Left,Top,580*Scale,74*Scale);
   DrawRect(Coral,Left,Top,4*Scale,74*Scale);
   for(const auto& Stroke:M->FatalArt)for(int J=1;J<Stroke.Num();J++)
    DrawLine(Left+(12+Stroke[J-1].X)*Scale,Top+(5+Stroke[J-1].Y)*Scale,Left+(12+Stroke[J].X)*Scale,Top+(5+Stroke[J].Y)*Scale,Coral,2.5f*Scale);
   DrawText(TEXT("WHAT KILLED YOU?"),Coral,Left+88*Scale,Top+5*Scale,nullptr,Scale);
   DrawText(M->Fatality[1],FLinearColor::White,Left+88*Scale,Top+20*Scale,nullptr,1.44f*Scale);
   DrawText(M->Fatality[2],FLinearColor(.6f,1,.85f),Left+88*Scale,Top+49*Scale,nullptr,1.07f*Scale);
  }
 }
 if(!M->RoomLabel.IsEmpty()&&!M->Options.Clean)DrawText(M->RoomLabel,FLinearColor(.35f,1,.8f),16,103,nullptr,1.3f);
 DrawOptions(M);DrawCabinet(M);
}

void AFlightHUD::DrawOptions(AMosquitoPawn* Pilot){
 auto* PC=GetOwningPlayerController();if(!PC)return;
 auto& O=Pilot->Options;
 const float W=Canvas->SizeX,H=Canvas->SizeY;
 const FLinearColor Ink(.94f,.95f,.86f),Gold(1.f,.68f,.20f),Mint(.45f,.94f,.79f),Dark(.009f,.023f,.029f,.96f);
 if(!Pilot->SettingsOpen){
  DragAngle=DragDeprivation=false;DragSpeed=-1;
  if(!O.Clean){DrawRect(Dark,W-62,14,48,29);DrawText(TEXT("Tab"),Ink,W-49,20);}
  return;
 }
 const float S=FMath::Min(1.25f,FMath::Min(W/450.f,H/472.f));
 if(S<=0)return;
 const float L=W-426*S,T=(H-438*S)*.5f;
 auto Box=[&](float X,float Y,float B,float D,FLinearColor C){DrawRect(C,L+X*S,T+Y*S,B*S,D*S);};
 auto Label=[&](const FString& Str,float X,float Y,FLinearColor C,float Size=1.12f){DrawText(Str,C,L+X*S,T+Y*S,nullptr,S*Size);};
 float MX=0,MY=0;
 bool HasMouse=PC->GetMousePosition(MX,MY);
 MX=(MX-L)/S;MY=(MY-T)/S;
 bool Click=HasMouse&&PC->WasInputKeyJustPressed(EKeys::LeftMouseButton);
 auto Press=[PC](FKey K){return PC->WasInputKeyJustPressed(K);};
 if((Click&&MX>=342&&MX<=410&&MY>=0&&MY<=46)||Press(EKeys::Gamepad_FaceButton_Right)){Pilot->ToggleMenu(PC);DragAngle=DragDeprivation=false;DragSpeed=-1;return;}
 int32 Next=O.Tab;
 if(Press(EKeys::Gamepad_RightShoulder)||Press(EKeys::PageDown))Next=(Next+1)%3;
 if(Press(EKeys::Gamepad_LeftShoulder)||Press(EKeys::PageUp))Next=(Next+2)%3;
 if(Click&&MY>=48&&MY<85&&MX>=10&&MX<400)Next=int32((MX-10)/130);
 if(Next!=O.Tab){O.Tab=Next;O.Row=0;DragAngle=DragDeprivation=false;DragSpeed=-1;}
 const int OptionRows=O.Tab==2?6:O.Tab==0?13:10;
 const int RowHeight=O.Tab==1?30:O.Tab==0?18:40;
 if(Press(EKeys::Gamepad_DPad_Up)||Press(EKeys::Up))O.Row=(O.Row+OptionRows-1)%OptionRows;
 if(Press(EKeys::Gamepad_DPad_Down)||Press(EKeys::Down))O.Row=(O.Row+1)%OptionRows;
 int32 Delta=0;
 if(Press(EKeys::Gamepad_DPad_Left)||Press(EKeys::Left))Delta=-1;
 if(Press(EKeys::Gamepad_DPad_Right)||Press(EKeys::Right)||Press(EKeys::Enter)||Press(EKeys::Gamepad_FaceButton_Bottom))Delta=1;
 if(Click&&MX>=10&&MX<=400&&MY>=92&&MY<92+RowHeight*OptionRows){
  O.Row=int32((MY-92)/RowHeight);Delta=MX<245?-1:1;
  if(O.Tab==0&&O.Row>=8&&MX>=176&&MX<=340){DragSpeed=O.Row;Delta=0;}
  if(O.Tab==0&&O.Row==7&&MX>=176&&MX<=340){DragDeprivation=true;Delta=0;}
 }
 if(Delta)O.Adjust(*Pilot,Delta);
 if(O.Tab==0){
  if(Click&&MY>=333&&MY<=365&&MX>=18&&MX<=326)DragAngle=true;
  if(Click&&MY>=333&&MY<=365&&MX>326&&MX<=398)Pilot->ApplyAngle(105,false);
  if(DragSpeed>=8&&HasMouse){
   float Pct=FMath::Clamp((MX-183)/150.f,0.f,1.f);
   if(DragSpeed==8)O.WalkSpeed=50+FMath::RoundToInt(Pct*450);
   else if(DragSpeed==9)O.FootSpeed=1+FMath::RoundToInt(Pct*49);
   else if(DragSpeed==12)O.FlightSpeed=25+FMath::RoundToInt(Pct*175);
   else if(DragSpeed==11)O.RainFrequency=FMath::RoundToInt(Pct*100);
   else O.SensorySlow=FMath::RoundToInt(Pct*50);
  }
  if(DragDeprivation&&HasMouse)O.Deprivation=FMath::Clamp(FMath::RoundToInt((MX-183)/1.5f),0,100);
  if(DragAngle&&HasMouse)Pilot->ApplyAngle(75+FMath::RoundToInt((MX-24)*55/296),false);
  if(!PC->IsInputKeyDown(EKeys::LeftMouseButton)){DragAngle=DragDeprivation=false;DragSpeed=-1;}
 }
 static const TCHAR* Tabs[]={TEXT("Picture"),TEXT("Controls"),TEXT("Gyroscope")};
 static const TCHAR* Names[]={TEXT("Device"),TEXT("Graphics"),TEXT("Battery saver"),TEXT("Camera bank"),TEXT("Hide flight HUD"),TEXT("Field of view"),
 TEXT("Mouse speed"),TEXT("Stick speed"),TEXT("Invert look Y"),TEXT("Auto Skeeter-Time [F]"),TEXT("Wing buzz [B]"),TEXT("Feeding tips"),
 TEXT("Gyro input"),TEXT("Sensitivity"),TEXT("Horizontal axis"),TEXT("Invert gyro Y"),TEXT("Calibrate"),TEXT("Clear drift bias")};
 Box(0,0,410,438,Dark);Box(0,0,410,3,Gold);
 Label(TEXT("Flight settings"),18,13,Ink,1.38f);Label(TEXT("Close"),347,16,Mint);
 for(int I=0;I<3;++I){
  Label(Tabs[I],27+130*I,55,I==O.Tab?Gold:Ink);
  if(I==O.Tab)Box(12+130*I,80,124,2,Gold);
 }
 for(int I=0;I<OptionRows;++I){
  float Y=92.f+RowHeight*I;
  if(I==O.Row)Box(10,Y,390,RowHeight-2,FLinearColor(.035f,.095f,.098f));
  static const TCHAR* Extras[]={TEXT("Sensory [V / tap LT]"),TEXT("Music [M]"),TEXT("Time ripples"),TEXT("Mute all [K]")};
  if(O.Tab==0&&I>=8){
   const float U=I==12?(O.FlightSpeed-25)/175.f:I==11?O.RainFrequency/100.f:I==10?O.SensorySlow/50.f:I==8?(O.WalkSpeed-50)/450.f:(O.FootSpeed-1)/49.f;
   Label(I==12?TEXT("Flight speed"):I==11?TEXT("Rain frequency"):I==10?TEXT("Sensory slowdown"):I==8?TEXT("Walk (mm/s)"):TEXT("At feet (mm/s)"),20,Y+5,Ink,1.f);
   Box(183,Y+12,150,3,Ink);Box(180+150*U,Y+4,6,17,Gold);
   Label(I>=10?FString::Printf(TEXT("%d%%"),I==10?O.SensorySlow:I==11?O.RainFrequency:O.FlightSpeed):FString::FromInt(I==8?O.WalkSpeed:O.FootSpeed),345,Y+5,Gold,1.f);continue;
  }
  if(O.Tab==0&&I==7){Label(TEXT("Sensory deprivation"),20,Y+8,Ink,1.0f);Box(183,Y+14,150,3,Ink);Box(180+1.50f*O.Deprivation,Y+7,6,17,Gold);Label(O.Value(*Pilot,I),345,Y+7,Gold,1.f);continue;}
  Label(I==6&&O.Tab==0?TEXT("Difficulty"):I>=6?Extras[I-6]:Names[6*O.Tab+I],20,Y+9,Ink);
  Label(TEXT("<"),202,Y+9,Mint);Label(O.Value(*Pilot,I),222,Y+9,Gold,1.04f);Label(TEXT(">"),376,Y+9,Mint);
 }
 if(O.Tab==0){
  Box(24,347,296,3,Ink);Box(21+296*(Pilot->FieldAngle-75)/55.f,340,7,17,Gold);Label(TEXT("Reset"),339,337,Mint);
  Label(GetWorld()->IsPlayInEditor()?FString(TEXT("Graphics apply in standalone mode")):FString::Printf(TEXT("Render  %.0f%%     /     %d FPS cap%s"),O.Scale,O.Cap,O.OnBattery?TEXT("   Battery"):TEXT("")),18,373,Ink);
 }else if(O.Tab==1){


 }else{
  Label(O.Motion==3?TEXT("Set Steam Input to Gyro to Mouse"):O.Motion==0?TEXT("Select Native or Hold LT to test motion"):O.Calibrating?TEXT("Keep the device still for 1.5 seconds"):O.Signal>0?TEXT("Receiving motion"):TEXT("No motion detected. Tilt to test."),18,339,Mint,1.f);
  Label(O.Motion==3?FString(TEXT("Uses mouse speed. Set gyro gain in Steam.")):O.Status,18,370,Ink,1.f);
 }
 Label(TEXT("LB / RB   Tabs     D-pad   Adjust     B   Close"),18,407,Mint,.98f);
}




void AMosquitoPawn::BendPlants(){
 if(FlightClock<NextBend&&NextBend-FlightClock<.1)return;
 NextBend=FlightClock+.032;
 const FVector Here=GetActorLocation();
 for(auto& Patch:BreezePatches){
  if(!Patch.Mesh.IsValid()||FVector::DistSquared(Patch.Center,Here)>FMath::Square(Patch.Flex<.01?60000.:21000.))continue;
  const FVector Wind(Weather.breezeX,Weather.breezeY,0);
  for(int I=0;I<Patch.Rest.Num();++I){
   const auto& Rest=Patch.Rest[I];const FVector P=Rest.GetLocation();
   const double Phase=.00071*P.X+.00039*P.Y;
   const double Gust=1+.32*FMath::Sin(Phase-2.35*FlightClock)+.13*FMath::Sin(Phase*2.4-4.1*FlightClock);
   const FVector Lean=Wind*(Patch.Flex*Gust);
   const FVector Z=Rest.GetRotation().GetAxisZ(),Axis=Z+Lean*Z.Z;
   auto& Out=Patch.Shifted[I];
   Out.SetLocation(P+Lean*FMath::Max(0.,P.Z));
   Out.SetRotation(FQuat::FindBetweenNormals(Z,Axis.GetSafeNormal())*Rest.GetRotation());
   Out.SetScale3D(Rest.GetScale3D()*FVector(1,1,Axis.Size()));
  }
  Patch.Mesh->BatchUpdateInstancesTransforms(Patch.First,Patch.Shifted,false,true,true);
 }
}
