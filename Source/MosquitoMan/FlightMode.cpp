#include "FlightMode.h"
#include "Camera/CameraComponent.h"
#include "Components/SphereComponent.h"
#include "Components/InstancedStaticMeshComponent.h"
#include "Components/DirectionalLightComponent.h"
#include "Components/SkyAtmosphereComponent.h"
#include "Components/SkyLightComponent.h"
#include "Engine/Canvas.h"
#include "Engine/StaticMesh.h"
#include "Engine/World.h"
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

void AFlightMode::StartPlay(){
 Super::StartPlay();
 UWorld* World=GetWorld();
 AActor* Yard=World->SpawnActor<AActor>();
 auto* Root=NewObject<USceneComponent>(Yard);
 Yard->SetRootComponent(Root);
 Root->RegisterComponent();
 auto* Sun=NewObject<UDirectionalLightComponent>(Yard);
 Sun->SetupAttachment(Root);
 Sun->SetRelativeRotation(FRotator(-32,145,0));
 Sun->SetIntensity(6.f);
 Sun->SetLightColor(FLinearColor(1,.81f,.59f));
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
 TMap<FString,UInstancedStaticMeshComponent*> Groups;
 for(const FString& Line:Lines){
  TArray<FString> T;Line.ParseIntoArray(T,TEXT(","));
  if(T.Num()!=8)continue;
  auto& Group=Groups.FindOrAdd(T[0]+T[1]);
  if(!Group){
   Group=NewObject<UInstancedStaticMeshComponent>(Yard);
   Group->SetupAttachment(Root);
   Group->SetStaticMesh(T[0]==TEXT("box")||T[0]==TEXT("stem")?Cube:Ball);
   Group->SetCollisionProfileName(TEXT("BlockAll"));
   Group->ComponentTags.Add(FName(*T[0]));
   Group->RegisterComponent();
   if(auto* Mat=Group->CreateDynamicMaterialInstance(0)){
    Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor::FromSRGBColor(FColor::FromHex(T[1])));
   }
  }
  FVector P(FCString::Atod(*T[2]),FCString::Atod(*T[3]),FCString::Atod(*T[4]));
  FVector Size(FCString::Atod(*T[5]),FCString::Atod(*T[6]),FCString::Atod(*T[7]));
  Group->AddInstance(FTransform(FQuat::Identity,P*1000.,Size*10.));
 }
 Fill->RecaptureSky();
}

AMosquitoPawn::AMosquitoPawn(){
 PrimaryActorTick.bCanEverTick=true;
 auto* Body=CreateDefaultSubobject<USphereComponent>(TEXT("Body"));
 Body->InitSphereRadius(12.f);
 Body->SetCollisionProfileName(TEXT("Pawn"));
 SetRootComponent(Body);
 EyeCamera=CreateDefaultSubobject<UCameraComponent>(TEXT("Eye"));
 EyeCamera->SetupAttachment(Body);EyeCamera->bUsePawnControlRotation=true;EyeCamera->FieldOfView=105;
 Insect=CreateDefaultSubobject<USceneComponent>(TEXT("Insect"));
 Insect->SetupAttachment(Body);
 LeftWing=CreateDefaultSubobject<USceneComponent>(TEXT("LeftWing"));
 RightWing=CreateDefaultSubobject<USceneComponent>(TEXT("RightWing"));
 LeftWing->SetupAttachment(Insect); RightWing->SetupAttachment(Insect);
 LeftWing->SetRelativeLocation(FVector(0,0,2)); RightWing->SetRelativeLocation(FVector(0,0,2));
}
void AMosquitoPawn::BeginPlay(){Super::BeginPlay();BuildInsect();Respawn();}
void AMosquitoPawn::Respawn(){
 SetActorLocation(FVector(-2000,0,510));
 if(Controller)Controller->SetControlRotation(FRotator(6,0,0));
 Health=Energy=1;Flying=true;Falling=Full=Feeding=Consumed=false;
 VelocityMM=FVector::ZeroVector;Surface=FVector::UpVector;
 Hold=Meal=Threat=Grace=Dash=0;Jumps=0;
}
void AMosquitoPawn::Tick(float Dt){
 Super::Tick(Dt);
 auto* PC=Cast<APlayerController>(Controller);if(!PC)return;
 float X,Y;PC->GetInputMouseDelta(X,Y);
 FRotator Look=PC->GetControlRotation().GetNormalized();
 Look.Yaw+=X*.14;Look.Pitch=FMath::Clamp(Look.Pitch+Y*.14,-89.,89.);
 PC->SetControlRotation(Look);
 if(PC->WasInputKeyJustPressed(EKeys::R))Respawn();
 if(PC->WasInputKeyJustPressed(EKeys::SpaceBar)&&!Flying&&Jumps<2){
  Falling=true;VelocityMM=Surface*2150.;++Jumps;Grace=.1f;
 }
 if(PC->WasInputKeyJustPressed(EKeys::X)&&Energy>.03f&&Dash<=0){
  VelocityMM=Look.Vector()*7000.;Dash=.55f;Energy-=.03f;
 }
 for(float Left=FMath::Min(Dt,.1f);Left>0;Left-=.005f)Simulate(FMath::Min(.005f,Left),PC);
 UpdateShoulder(Dt,PC);
}

void AMosquitoPawn::Simulate(float Dt,APlayerController* PC){
 auto Key=[PC](FKey K){return PC->IsInputKeyDown(K);};
 Dash-=Dt;Grace-=Dt;
 if(!Key(EKeys::SpaceBar)){Hold=0;Consumed=false;}
 else if((Hold+=Dt)>.17f&&!Consumed){
  Consumed=true;
  if(Flying){Flying=false;Falling=true;}
  else if(Energy>0){Flying=true;Falling=false;Grace=.15f;VelocityMM=Surface*1400.;}
 }
 if(Energy<=0&&Flying){Flying=false;Falling=true;}
 const FVector Eye=PC->GetControlRotation().Vector();
 const FVector Side=FRotationMatrix(PC->GetControlRotation()).GetUnitAxis(EAxis::Y);
 bool Run=Key(EKeys::LeftShift);
 FVector Wish=Eye*(Key(EKeys::W)-Key(EKeys::S))+Side*(Key(EKeys::D)-Key(EKeys::A));
 if(Flying)Wish+=FVector::UpVector*(Key(EKeys::E)-Key(EKeys::Q));
 else Wish=FVector::VectorPlaneProject(Wish,Surface);
 Wish.Normalize();
 double Speed=Flying?(Key(EKeys::LeftControl)?320.:Run?8000.:2000.):Run?1200.:440.;
 if(Dash<.46f){
  if(Falling)VelocityMM+=(Wish*3000.-FVector::UpVector*8000.)*Dt;
  else VelocityMM=FMath::VInterpTo(VelocityMM,Wish*Speed,Dt,Flying?10.f:28.f);
 }
 FHitResult Hit;
 AddActorWorldOffset(VelocityMM*Dt,true,&Hit);
 if(Hit.bBlockingHit){
  Health-=FMath::Max(0.,-VelocityMM.Dot(Hit.Normal)-2600.)*.000085;
  VelocityMM=FVector::VectorPlaneProject(VelocityMM,Hit.Normal);
  if(!Flying&&Grace<=0){Surface=Hit.Normal;Falling=false;Jumps=0;}
 }
 FCollisionQueryParams Params(SCENE_QUERY_STAT(Mosquito),false,this);
 FVector P=GetActorLocation();
 FHitResult Support;
 if(!Flying&&Grace<=0){
  double Best=Falling&&Consumed?53.:16.;
  const FVector Directions[]={-Surface,Eye,FVector::UpVector,-FVector::UpVector,FVector::RightVector,-FVector::RightVector,FVector::ForwardVector,-FVector::ForwardVector};
  for(FVector D:Directions){
   FHitResult H;
   if(GetWorld()->LineTraceSingleByChannel(H,P,P+D*Best,ECC_Visibility,Params)&&H.Distance<Best){
    Best=H.Distance;Support=H;
   }
  }
  Falling=!Support.bBlockingHit;
  if(!Falling){
   Surface=Support.Normal;Jumps=0;
   SetActorLocation(Support.ImpactPoint+Surface*12.1,true);
   VelocityMM=FVector::VectorPlaneProject(VelocityMM,Surface);
  }
 }
 FHitResult Bite;
 Feeding=Key(EKeys::LeftMouseButton)&&GetWorld()->LineTraceSingleByChannel(Bite,P,P+Eye*46.,ECC_Visibility,Params)&&Bite.GetComponent()&&Bite.GetComponent()->ComponentHasTag(TEXT("host"));
 Health=FMath::Min(1.f,Health+Dt*(Feeding?.2f:-1.f/3600));
 Energy=FMath::Clamp(Energy+Dt*(Feeding?.2f:Flying?-1.f/900:Falling?0.f:Wish.IsNearlyZero()?1.f/120:Run?1.f/600:1.f/300),0.f,1.f);
 if(Feeding&&!Full&&(Meal+=Dt)>=5){
  Meal=0;Full=true;EscapeFrom=P;Threat=.25f+Energy*2.25f;
 }
 if(Threat>0&&(Threat-=Dt)<=0&&FVector::Dist(P,EscapeFrom)<260.)Health=0;
 if(Full&&Key(EKeys::F)&&Support.GetComponent()&&Support.GetComponent()->ComponentHasTag(TEXT("water"))){++Eggs;Full=false;}
 if(Health<=0||P.Z< -1000||P.Size()>50000)Respawn();
}
void AFlightHUD::DrawHUD(){
 Super::DrawHUD();
 auto* M=Cast<AMosquitoPawn>(GetOwningPawn());if(!M||!Canvas)return;
 float X=Canvas->SizeX*.5f,H=Canvas->SizeY;
 DrawRect(M->GetActorLocation().X>8000?FLinearColor::Blue:FLinearColor(1,.32,0),X-102,18,204,10);
 DrawRect(FLinearColor::Black,X-100,20,200,6);
 DrawRect(FLinearColor::Red,X-100,20,200*M->Health,6);
 DrawRect(FLinearColor::Yellow,X-100,31,200*M->Energy,4);
 if(!M->ThirdPerson)for(int i=-8;i<=8;i++)DrawLine(X+i,H,X,H*(M->Feeding?.54f:.75f),FLinearColor::Black,1.6f);
 if(M->Full)DrawText(TEXT("Dodge and return to water"),FLinearColor::White,X-76,46);
}

