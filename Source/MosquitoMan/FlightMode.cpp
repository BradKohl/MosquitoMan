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
   if(T[0]==TEXT("bird")){
    Group->SetCollisionEnabled(ECollisionEnabled::NoCollision);
    if(auto* Pilot=Cast<AMosquitoPawn>(World->GetFirstPlayerController()?World->GetFirstPlayerController()->GetPawn():nullptr))Pilot->BirdMeshes.Add(Group);
   }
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
void AMosquitoPawn::BeginPlay(){
 Super::BeginPlay();BuildInsect();Respawn();
 FString SavedMode;
 if(FFileHelper::LoadFileToString(SavedMode,*(FPaths::ProjectSavedDir()/TEXT("Skeeter.txt"))))AutoSlow=SavedMode.TrimStartAndEnd()!=TEXT("0");
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/yard.csv")));
 for(const FString& Row:Rows){
  TArray<FString> Col;Row.ParseIntoArray(Col,TEXT(","));
  if(Col.Num()!=8)continue;
  FVector Point(FCString::Atod(*Col[2]),FCString::Atod(*Col[3]),FCString::Atod(*Col[4]));
  if(Col[0]==TEXT("host"))People.Add(Point*1000.);
  if(Col[0]==TEXT("bird"))Flock.Add(Point*1000.);
  if(Col[0]==TEXT("snake")||Col[0]==TEXT("lizard"))Enemies.Add(Point*1000.);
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
  ApplyAngle(FieldAngle,true);
  PC->SetInputMode(FInputModeGameOnly());
 }
}
void AMosquitoPawn::Respawn(){
 SetActorLocation(Nest);Slow=Alert=Lockout=0;
 if(Controller)Controller->SetControlRotation(FRotator(6,0,0));
 Health=Energy=1;Flying=true;Falling=Full=Feeding=Consumed=false;
 NearFood=OnFood=CanPierce=BiteClick=false;
 FootPart.Reset();FootItem=INDEX_NONE;
 VelocityMM=FVector::ZeroVector;Surface=FVector::UpVector;
 Hold=Meal=Threat=Grace=Dash=0;Jumps=0;
}
void AMosquitoPawn::Danger(){
 if(AutoSlow&&Energy>.01f&&Lockout<=0){Slow=2.5f*Energy;Lockout=Slow+1.5f;}
}
void AMosquitoPawn::Tick(float Dt){
 Super::Tick(Dt);WingAudioTick();
 auto* PC=Cast<APlayerController>(Controller);if(!PC)return;
 for(const FVector& Center:Webs){
  if(FVector::DistSquared(Center,GetActorLocation())>18000.*18000.)continue;
  const FColor Silk(202,225,230);
  for(int32 Strand=0;Strand<12;++Strand){
   const double T=Strand*UE_PI/6.;
   const FVector A(0,FMath::Cos(T),FMath::Sin(T)),B(0,FMath::Cos(T+UE_PI/6.),FMath::Sin(T+UE_PI/6.));
   DrawDebugLine(GetWorld(),Center,Center+A*540.,Silk,false,-1.f,0,1.2f);
   for(int32 Ring=1;Ring<=6;++Ring)DrawDebugLine(GetWorld(),Center+A*(90.*Ring),Center+B*(90.*Ring),Silk,false,-1.f,0,1.2f);
  }
 }
 if(Threat>0){
  const FVector Palm=EscapeFrom+FVector(0,0,1100.*Threat);
  const FColor Skin(233,157,100);
  for(int32 Digit=-2;Digit<=2;++Digit){
   const FVector Finger=Palm+FVector(70.*Digit,0,0);
   DrawDebugLine(GetWorld(),Finger-FVector(0,200,0),Finger+FVector(0,180,0),Skin,false,-1.f,0,55.f);
  }
 }
 if(PC->WasInputKeyJustPressed(EKeys::Escape)||PC->WasInputKeyJustPressed(EKeys::Tab)){
  ToggleMenu(PC);return;
 }
 if(SettingsOpen){UpdateShoulder(0.f,PC);return;}
 if(Choosing){
  const FKey Options[]={EKeys::One,EKeys::Two,EKeys::Three,EKeys::Four};
  for(int32 I=0;I<4;I++)if(PC->WasInputKeyJustPressed(Options[I])){Traits[I]++;Choosing=false;break;}
  return;
 }
 Slow=FMath::Max(0.f,Slow-Dt); Lockout-=Dt;
 const FVector Here=GetActorLocation();
 FlightClock+=Dt*(Slow>0?.16f:1.f);
 BirdOffset=FVector(-6000.*FMath::Sin(FlightClock*.75f),500.*FMath::Sin(FlightClock*1.5f),520.*FMath::Sin(FlightClock*2.f));
 for(const auto& Part:BirdMeshes)if(Part.IsValid())Part->SetRelativeLocation(BirdOffset);
 for(const FVector& Bird:Flock)if(FVector::DistSquared(Here,Bird+BirdOffset)<950.*950.)Danger();
 bool Near=false;
 for(const FVector& Person:People)if(FVector::DistSquared(Here,Person)<850.*850.){Near=true;break;}
 if(Threat<=0){
  Alert=FMath::Max(0.f,Alert+Dt*(Near?1.f/(1+.24f*Traits[3]):-2.f));
  if(Alert>2.3f){Threat=.36f;EscapeFrom=Here;Alert=0;Danger();}
 }
 FHitResult Future;
 if(VelocityMM.Size()>2600.&&GetWorld()->SweepSingleByChannel(Future,Here,Here+VelocityMM*.14,FQuat::Identity,ECC_Visibility,FCollisionShape::MakeSphere(12),FCollisionQueryParams(SCENE_QUERY_STAT(Predict),false,this))&&VelocityMM.Dot(Future.Normal)<-2600.)Danger();
 for(const FVector& Predator:Enemies)if(FVector::DistSquared(Here,Predator)<650.*650.)Danger();
 for(const FVector& Web:Webs)if(FVector::DistSquared(Here,Web)<950.*950.)Danger();
 float X,Y;PC->GetInputMouseDelta(X,Y);
 FRotator Look=PC->GetControlRotation().GetNormalized();
 Look.Yaw+=X*.14;Look.Pitch=FMath::Clamp(Look.Pitch+Y*.14,-89.,89.);
 PC->SetControlRotation(Look);
 if(PC->WasInputKeyJustPressed(EKeys::B))MuteBuzz=!MuteBuzz;
 if(PC->WasInputKeyJustPressed(EKeys::R))Respawn();
 if(PC->WasInputKeyJustPressed(EKeys::C)){Respawn();SetActorLocation(FVector(-15000,-4000,3000));PC->SetControlRotation(FRotator(-15,0,0));}
 if(PC->WasInputKeyJustPressed(EKeys::SpaceBar)&&!Flying&&Jumps<2){
  Falling=true;VelocityMM=Surface*2150.;++Jumps;Grace=.1f;
 }
 if(PC->WasInputKeyJustPressed(EKeys::X)&&Energy>.03f&&Dash<=0){
  VelocityMM=Look.Vector()*7000.;Dash=.55f;Energy-=.03f;
 }
 BiteClick=PC->WasInputKeyJustPressed(EKeys::LeftMouseButton);
 for(float Left=FMath::Min(Dt,.1f)*(Slow>0?.16f:1.f);Left>0&&!Choosing;Left-=.005f)Simulate(FMath::Min(.005f,Left),PC);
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
 if(Flying)Wish+=FVector::UpVector*(Key(EKeys::Q)-Key(EKeys::Z));
 else Wish=FVector::VectorPlaneProject(Wish,Surface);
 Wish.Normalize();
 double Speed=Flying?(Key(EKeys::LeftControl)?320.:Run?16000.:2000.):Run?1200.:440.;
 Speed*=1.+.12*Traits[0];
 if(Dash<.46f){
  if(Falling)VelocityMM+=(Wish*3000.-FVector::UpVector*8000.)*Dt;
  else VelocityMM=FMath::VInterpTo(VelocityMM,Wish*Speed,Dt,(Flying?10.f:28.f)*(1.f+.2f*Traits[2]));
 }
 FHitResult Hit;
 AddActorWorldOffset(VelocityMM*Dt,true,&Hit);
 if(Hit.bBlockingHit){
  Health-=FMath::Max(0.,-VelocityMM.Dot(Hit.Normal)-2600.)*.000085/(1.+Traits[1]*.25);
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
 auto Edible=[](const FHitResult& H){
  return H.GetComponent()&&(H.GetComponent()->ComponentHasTag(TEXT("host"))||H.GetComponent()->ComponentHasTag(TEXT("pet")));
 };
 const FVector Feet=GetActorLocation();
 const bool SamePart=FootPart.IsValid()&&Support.GetComponent()==FootPart.Get()&&Support.Item==FootItem;
 OnFood=!Flying&&!Falling&&Support.bBlockingHit&&Edible(Support)&&FVector::DistSquared(Feet,Support.ImpactPoint)<16.*16.;
 FHitResult Bite;
 const bool HitFood=GetWorld()->LineTraceSingleByChannel(Bite,Feet,Feet+Eye*240.,ECC_Visibility,Params)&&Edible(Bite);
 NearFood=HitFood;
 if(!NearFood&&!OnFood&&!Full&&MealsLearned<3){
  FHitResult Below;
  NearFood=GetWorld()->LineTraceSingleByChannel(Below,Feet,Feet-FVector::UpVector*240.,ECC_Visibility,Params)&&Edible(Below);
 }
 CanPierce=!Full&&OnFood&&HitFood&&Eye.Dot(Surface)<-.90&&Bite.Distance<=17.f&&
  Bite.GetComponent()==Support.GetComponent()&&Bite.Item==Support.Item&&Wish.IsNearlyZero()&&VelocityMM.Size()<50.;
 if(!CanPierce||!SamePart)Feeding=false;
 else if(BiteClick)Feeding=!Feeding;
 BiteClick=false;
 FootPart=OnFood?Support.GetComponent():nullptr;FootItem=Support.Item;
 Health=FMath::Min(1.f,Health+Dt*(Feeding?.2f:-1.f/(1800+450*Traits[1])));
 Energy=FMath::Clamp(Energy+Dt*(Feeding?.2f:Flying?-1.f/450:Falling?0.f:Wish.IsNearlyZero()?1.f/120:Run?1.f/600:1.f/300),0.f,1.f);
 if(Feeding&&!Full&&(Meal+=Dt)>=5){
  Meal=0;Full=true;Feeding=CanPierce=false;++MealsLearned;if(Threat<=0&&Alert>0){EscapeFrom=P;Threat=.36f;Danger();}
 }
 if(Threat>0&&(Threat-=Dt)<=0&&FVector::Dist(P,EscapeFrom)<260.)Health=0;
 if(Full&&Key(EKeys::E)&&Support.GetComponent()&&Support.GetComponent()->ComponentHasTag(TEXT("water"))){++Eggs;Full=false;Nest=P+FVector::UpVector*180.;}
 for(const FVector& Web:Webs)if(FMath::Abs(Web.X-P.X)<32&&FVector::DistSquared(Web,P)<540.*540.)Health=0;
 for(const FVector& Bird:Flock)if(FVector::DistSquared(Bird+BirdOffset,P)<165.*165.)Health=0;
 for(const FVector& Enemy:Enemies)if(FVector::DistSquared(Enemy,P)<156.*156.)Health=0;
 if(Health<=0||P.Z< -1000||P.Size()>160000){Respawn();Choosing=true;}
}
void AFlightHUD::DrawHUD(){
 Super::DrawHUD();
 auto* M=Cast<AMosquitoPawn>(GetOwningPawn());if(!M||!Canvas)return;
 float X=Canvas->SizeX*.5f,H=Canvas->SizeY;
 DrawRect(M->GetActorLocation().X>8000?FLinearColor::Blue:FLinearColor(1.f,.32f,0.f),X-102,18,204,10);
 DrawRect(FLinearColor::Black,X-100,20,200,6);
 DrawRect(FLinearColor::Red,X-100,20,200*M->Health,6);
 DrawRect(FLinearColor::Yellow,X-100,31,200*M->Energy,4);
 if(!M->ThirdPerson)for(int i=-8;i<=8;i++)DrawLine(X+i,H,X,H*(M->Feeding?.54f:.75f),FLinearColor::Black,1.6f);
 if(M->Full)DrawText(TEXT("Land on water + E"),FLinearColor::White,X-76,46);
 if(!M->Full&&!M->Choosing&&!M->SettingsOpen){
  const FLinearColor Mint(.26f,1.f,.72f);
  const bool Teach=M->MealsLearned<3;
  const float Y=H*.66f;
  if(M->CanPierce){
   DrawRect(Mint,X-2,H*.5f-2,4,4);
   DrawRect(Mint,X-7,H*.5f+7,14,2);
  }
  if(M->Feeding){
   DrawRect(FLinearColor::Black,X-91,Y-8,182,6);
   DrawRect(Mint,X-90,Y-7,180*M->Meal/5.f,4);
  }
  if(Teach&&(M->OnFood||M->NearFood)){
   const TCHAR* Hint=M->Feeding?TEXT("Feeding   /   Click to release"):M->CanPierce?TEXT("Left click to pierce and feed"):M->OnFood?TEXT("Hold still and aim down at your feet"):TEXT("Hold Space to land on skin or fur");
   DrawRect(FLinearColor(.012f,.024f,.027f,.92f),X-150,Y,300,34);
   DrawText(Hint,M->CanPierce?Mint:FLinearColor::White,X-136,Y+8,nullptr,1.14f);
  }
 }
 if(M->Slow>0||M->Alert>1||M->Threat>0)DrawText(M->Slow>0?TEXT("SKEETER-TIME"):TEXT("DODGE"),FLinearColor::Yellow,X-50,70);
 if(M->Choosing){
  DrawRect(FLinearColor(.02f,.05f,.06f,.95f),X-230,H*.45,460,92);
  DrawText(TEXT("New generation   /   Choose one mutation"),FLinearColor::Yellow,X-204,H*.45+14,nullptr,1.3f);
  DrawText(TEXT("1  Speed      2  Health      3  Agility      4  Stealth"),FLinearColor::White,X-204,H*.45+50,nullptr,1.25f);
 }
 DrawOptions(M);
}

void AFlightHUD::DrawOptions(AMosquitoPawn* M){
 auto* PC=GetOwningPlayerController();if(!PC)return;
 const float L=Canvas->SizeX-308.f;
 const FLinearColor Panel(.012f,.024f,.027f,.95f),Ink(.93f,.97f,.91f),Gold(1.f,.7f,.14f);
 DrawRect(Panel,L+242,16,48,34);
 DrawText(M->SettingsOpen?TEXT("Close"):TEXT("Tab"),Ink,L+250,24);
 if(!M->SettingsOpen){DragAngle=false;return;}
 float MX=0,MY=0;
 const bool Pointer=PC->GetMousePosition(MX,MY);
 if(Pointer && PC->WasInputKeyJustPressed(EKeys::LeftMouseButton)){
  if(MX>=L+242&&MX<=L+290&&MY>=16&&MY<=50){M->ToggleMenu(PC);DragAngle=false;return;}
  if(MX>=L+220&&MX<=L+280&&MY>=68&&MY<=100)M->ApplyAngle(105,true);
  if(MX>=L+12&&MX<=L+280&&MY>=172&&MY<=207){
   M->AutoSlow=!M->AutoSlow;M->Slow=0;
   FFileHelper::SaveStringToFile(M->AutoSlow?TEXT("1"):TEXT("0"),*(FPaths::ProjectSavedDir()/TEXT("Skeeter.txt")));
  }
  DragAngle=MX>=L+10&&MX<=L+280&&MY>=106&&MY<=138;
 }
 if(DragAngle){
  const bool EndDrag=!PC->IsInputKeyDown(EKeys::LeftMouseButton);
  if(Pointer)M->ApplyAngle(75+FMath::RoundToInt((MX-L-20.f)*55.f/250.f),EndDrag);
  if(EndDrag)DragAngle=false;
 }
 DrawRect(Panel,L,60,290,154);
 DrawText(M->AutoSlow?TEXT("Auto Skeeter-Time      ON"):TEXT("Auto Skeeter-Time      OFF"),Gold,L+20,180,nullptr,1.15f);
 DrawText(FString::Printf(TEXT("Field of view    %d\u00B0"),M->FieldAngle),Ink,L+20,76,nullptr,1.15f);
 DrawText(TEXT("Reset"),Gold,L+229,77);
 const float Fill=(M->FieldAngle-75)*250.f/55.f;
 DrawRect(Ink,L+20,120,250,3);
 DrawRect(Gold,L+20,120,Fill,3);
 DrawRect(Gold,L+15+Fill,111,10,21);
 DrawText(TEXT("75"),Ink,L+16,142);
 DrawText(TEXT("130"),Ink,L+253,142);
}






