#include "FlightMode.h"
#include "Components/SceneCaptureComponent2D.h"
#include "Engine/TextureRenderTarget2D.h"
#include "Engine/Canvas.h"
#include "DetailMesh.h"
#include "Lineage.h"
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
   Mesh->SetupAttachment(Group==2?Legs.Get():(Group==0||Group>=10)?Insect.Get():(Group<0?LeftWing.Get():RightWing.Get()));
   Mesh->SetCollisionEnabled(ECollisionEnabled::NoCollision);
   Mesh->SetCanEverAffectNavigation(false);
   Mesh->SetStaticMesh(Ball);
   Mesh->RegisterComponent();
   ShellMeshes.Add(Cells[0]+TEXT(":")+Cells[1],Mesh);
   if(Group==2){if(Cells[1]==TEXT("252134"))LegBones=Mesh;else LegJoints=Mesh;}
   if(auto* Mat=Mesh->CreateDynamicMaterialInstance(0)){
    Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor::FromSRGBColor(FColor::FromHex(Cells[1])));
   }
  }
  auto Read=[&Cells](int32 Start){return FVector(FCString::Atod(*Cells[Start]),FCString::Atod(*Cells[Start+1]),FCString::Atod(*Cells[Start+2]));};
  PortraitParts.Add(FPortraitPart{Group,Cells[1],Read(2),Read(5),Read(8).Rotation().Quaternion()});
  const int Index=Mesh->AddInstance(FTransform(Read(8).Rotation(),Read(2),Read(5)*.02));
  if(Group==0&&Read(2).X==16&&Read(8).X==18){
   ProboscisMesh=Mesh;NeedleIndex=Index;Mesh->AddInstance(FTransform::Identity);
  }
 }
 for(auto& Entry:ShellMeshes)if(Entry.Value.IsValid())Entry.Value->SetVisibleInSceneCaptureOnly(true);
}

// Two offset tripods. Swing the feet along the local direction of travel.
void AMosquitoPawn::AnimateStride(const FQuat& Frame){
 const bool Grounded=!Flying&&!Falling;
 if(!LegBones.IsValid()||!LegJoints.IsValid()||(!Grounded&&!WalkingPose))return;
 WalkingPose=Grounded;
 const double Speed=Grounded?VelocityMM.Size()/1000.:0.,Weight=FMath::Min(1.,Speed/.25);
 const FVector Travel=Frame.UnrotateVector(VelocityMM).GetSafeNormal2D();
 int Bone=0,Joint=0;
 auto Segment=[&](FVector A,FVector B,double Radius){
  const FVector Delta=B-A;
  LegBones->UpdateInstanceTransform(Bone,FTransform(Delta.Rotation(),(A+B)*.5,FVector(Delta.Size()*.54,Radius,Radius)*.02),false,Bone==17,true);++Bone;
 };
 auto Dot=[&](FVector P,double Radius){
  LegJoints->UpdateInstanceTransform(Joint,FTransform(FQuat::Identity,P,FVector(Radius*.02)),false,Joint==11,true);++Joint;
 };
 for(int S:{-1,1})for(int I=-1;I<=1;++I){
  double Phase=StridePhase+((I==0)==(S>0)?UE_PI:0.);
  double Raise=Weight*FMath::Square(FMath::Max(0.,FMath::Sin(Phase)));
  FVector Step=Travel*(-FMath::Cos(Phase)*Weight*(3.2+FMath::Min(Speed,1.2)*2.4));
  FVector Hip(2.2*I,S,-1);
  FVector Knee=FVector(9*I-2,10*S,1+2.4*Raise)+Step*.32;
  FVector Ankle=FVector(15*I-4,14*S,-8+3*Raise)+Step*.82;
  FVector Foot=FVector(19*I-6,17*S,(Grounded?-11.73:-11.)+4.2*Raise)+Step;
  Segment(Hip,Knee,.52);Segment(Knee,Ankle,.4);Segment(Ankle,Foot,.28);
  Dot(Knee,.64);Dot(Ankle,.48);
 }
}

int32 AMosquitoPawn::CoatKey(const TArray<int32>& List,int32 Boost)const{
 int Scores[4]={};
 for(int I=0;I<4;I++)Scores[Lineage::Core[I]]+=(Traits[I]+(Boost==I?1:0))*2;
 for(int G:List)Scores[Lineage::Family[G]]+=3;
 int Main=0;
 for(int G:List)if(Scores[Lineage::Family[G]]>=Scores[Main])Main=Lineage::Family[G];
 for(int I=0;I<4;I++)if(Scores[I]>Scores[Main])Main=I;
 int Accent=(Main+1+Generation%3)%4;
 for(int I=0;I<4;I++)if(I!=Main&&Scores[I]>Scores[Accent])Accent=I;
 return Main+4*Accent+16*(Generation%2);
}
void AMosquitoPawn::UpdateCoat(){
 const int Key=CoatKey(Genes),Main=Key%4,Accent=(Key/4)%4;
 if(Key==ShellKey)return;
 ShellKey=Key;
 const auto A=Lineage::Pigment(Main),B=Lineage::Pigment(Accent);
 for(auto& Entry:ShellMeshes){
  auto* Mesh=Entry.Value.Get();if(!Mesh)continue;
  FString Group,Hex;Entry.Key.Split(TEXT(":"),&Group,&Hex);
  int Id=FCString::Atoi(*Group);
  if(Id>=10)Mesh->SetVisibility(Id==10+Main);
  auto* Mat=Cast<UMaterialInstanceDynamic>(Mesh->GetMaterial(0));
  if(!Mat)continue;
  FLinearColor Dye;
  if(Hex=="474054")Dye=A*.28f;
  else if(Hex=="ffeeaa"||Hex=="476979")Dye=A;
  else if(Hex=="6c899a")Dye=B;
  else if(Hex=="fff1ba"||Hex=="ba6941")Dye=((Hex=="fff1ba")== (Key<16))?A:B;
  else continue;
  Mat->SetVectorParameterValue(TEXT("Color"),Dye);
 }
}

void AMosquitoPawn::UpdateShoulder(float Dt,APlayerController* PC)
{
 static constexpr float Distances[]={0.f,29.f,44.f,61.f,82.f,110.f,168.f};
 const int32 Steps=int32(PC->WasInputKeyJustPressed(EKeys::MouseScrollDown))-int32(PC->WasInputKeyJustPressed(EKeys::MouseScrollUp));
 if(!SettingsOpen){
  const int32 Pad=int32(PC->WasInputKeyJustPressed(EKeys::Gamepad_DPad_Down))-int32(PC->WasInputKeyJustPressed(EKeys::Gamepad_DPad_Up));
  ZoomLevel=FMath::Clamp(ZoomLevel+Steps+Pad,0,6);
  const double Now=FPlatformTime::Seconds();
  if(PC->WasInputKeyJustPressed(EKeys::Gamepad_FaceButton_Top))YStart=Now;
  if(PC->WasInputKeyJustPressed(EKeys::F)||(YStart>=0&&Now-YStart>=.45)){
   YStart=-1;AutoSlow=!AutoSlow;Slow=0;
   FFileHelper::SaveStringToFile(AutoSlow?TEXT("1"):TEXT("0"),*(FPaths::ProjectSavedDir()/TEXT("Skeeter.txt")));
   Note=AutoSlow?TEXT("Auto Skeeter-Time ON"):TEXT("Auto Skeeter-Time OFF");NoteTime=1.8f;
  }
  if(YStart>=0&&!PC->IsInputKeyDown(EKeys::Gamepad_FaceButton_Top)){YStart=-1;ZoomLevel=(ZoomLevel+1)%7;}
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
 const bool Show=Offset.Size()>22.*BodyScale;
 EyeCamera->SetWorldLocation(GetActorLocation()+Offset);
 if(Show!=ThirdPerson){
  ThirdPerson=Show;
  for(auto& Entry:ShellMeshes)if(Entry.Value.IsValid())Entry.Value->SetVisibleInSceneCaptureOnly(!Show);
  ShellKey=-1;
 }

 UpdateCoat();
 const float Tuck=FMath::Sin(UE_PI*Kick/.46f);
 const FQuat Frame=!Flying&&!Falling?FRotationMatrix::MakeFromZX(Surface,AimRotation.Vector()).ToQuat():FRotator(AimRotation.Pitch+24*Tuck,AimRotation.Yaw,AimRotation.Roll).Quaternion();
 Insect->SetWorldRotation(Frame);AnimateStride(Frame);
 if(ProboscisMesh.IsValid()&&NeedleIndex>=0){
  const double Ease=Probe*Probe*(3-2*Probe),Angle=.0555+1.9645*Ease;
  const double Reach=18.03-(3.6-.37*FMath::Sin(FlightClock*23))*Ease;
  const FVector Base(7,0,0),Tip=Base+FVector(FMath::Cos(Angle),0,-FMath::Sin(Angle))*Reach;
  const FVector Hinge=Base+(Tip-Base)*.48+FVector(9.8,2.3,2.2)*Probe;
  auto Segment=[&](int I,FVector A,FVector B,double Radius){
   const FVector D=B-A;
   ProboscisMesh->UpdateInstanceTransform(NeedleIndex+I,FTransform(D.Rotation(),(A+B)*.5,FVector(D.Size()*.54,Radius,Radius)*.02),false,I==1,true);
  };
  Segment(0,Base,Hinge,.38+.29*Probe);Segment(1,Hinge,Tip,.38+.07*Probe);
 }
 Legs->SetRelativeScale3D(FVector(1-.16*Tuck,1-.32*Tuck,1-.56*Tuck));
 const float Beat=Kick>0?5.f+Tuck*(39.f+15.f*FMath::Sin(FlightClock*50.f)):Flying?14.f+23.f*FMath::Sin(GetWorld()->GetTimeSeconds()*68.f):5.f;
 RightWing->SetRelativeScale3D(FVector(1,Gene(2)?1.24:1.,1));LeftWing->SetRelativeScale3D(RightWing->GetRelativeScale3D());
 RightWing->SetRelativeRotation(FRotator(0,0,-Beat));
 LeftWing->SetRelativeRotation(FRotator(0,0,Beat));
}





void AMosquitoPawn::RecordFlight(float Delta,bool Final){
 if(!GetWorld()||!IsLocallyControlled()||IsRunningDedicatedServer())return;
 constexpr int Capacity=92;
 if(!ReplayCamera){
  ReplayCamera=NewObject<USceneCaptureComponent2D>(this);
  ReplayCamera->bCaptureEveryFrame=false;
  ReplayCamera->bCaptureOnMovement=false;
  ReplayCamera->CaptureSource=SCS_FinalColorLDR;
  ReplayCamera->FOVAngle=90;
  ReplayCamera->ShowFlags.SetMotionBlur(false);
  ReplayCamera->ShowFlags.SetDynamicShadows(false);
  ReplayCamera->LODDistanceFactor=2;
  ReplayCamera->RegisterComponent();
  ReplayImages.SetNum(Capacity);ReplayTimes.SetNum(Capacity);ReplayPalms.SetNum(Capacity);
 }
 if(ReplayFrozen){ReplayFrozen=false;ReplayCount=ReplayEnd=0;ReplayTime=0;}
 ReplayTime+=Delta;
 if(ReplayCount&&!Final&&ReplayTime-ReplayTimes[(ReplayEnd+Capacity-1)%Capacity]<1./30.)return;
 auto& Image=ReplayImages[ReplayEnd];
 if(!Image){
  Image=NewObject<UTextureRenderTarget2D>(this);
  Image->InitCustomFormat(320,180,PF_B8G8R8A8,false);
 }
 const FVector Center=GetActorLocation();
 FVector Boom=Insect->GetComponentQuat().RotateVector(FVector(-114,33,47)*BodyScale);
 FHitResult Obstacle;
 if(GetWorld()->SweepSingleByChannel(Obstacle,Center,Center+Boom,FQuat::Identity,ECC_Visibility,
  FCollisionShape::MakeSphere(3*BodyScale),FCollisionQueryParams(SCENE_QUERY_STAT(ReplayBoom),false,this)))
  Boom*=FMath::Max(.28f,Obstacle.Time-.01f);
 const FRotator View=(-Boom).Rotation();
 ReplayCamera->SetWorldLocationAndRotation(Center+Boom,View);
 ReplayCamera->TextureTarget=Image;
 ReplayCamera->CaptureScene();
 ReplayTimes[ReplayEnd]=ReplayTime;
 const FVector Miss=(EscapeFrom-Center)/260.;
 const double Hand=Final&&Cause==TEXT("Swat")?1.:(Threat>0?1.-Threat/.36:-1.);
 ReplayPalms[ReplayEnd]=FVector(Hand,Miss.Dot(ReplayCamera->GetRightVector()),Miss.Dot(ReplayCamera->GetUpVector()));
 ReplayEnd=(ReplayEnd+1)%Capacity;ReplayCount=FMath::Min(ReplayCount+1,Capacity);
 while(ReplayCount>1&&ReplayTime-ReplayTimes[(ReplayEnd+Capacity-ReplayCount)%Capacity]>3.)--ReplayCount;
 if(Final){ReplayFrozen=true;ReplayElapsed=0;}
}

void AFlightHUD::FlightReplay(AMosquitoPawn* M){
 if(!M->ReplayFrozen||!M->ReplayCount)return;
 const int N=M->ReplayImages.Num(),Start=(M->ReplayEnd+N-M->ReplayCount)%N;
 const double Duration=M->ReplayTime-M->ReplayTimes[Start];
 const double At=FMath::Min(Duration,FMath::Fmod(M->ReplayElapsed,Duration*2.+.78)*.5);
 int Frame=(M->ReplayEnd+N-1)%N;
 while(Frame!=Start&&M->ReplayTimes[Frame]>M->ReplayTimes[Start]+At+.000001)Frame=(Frame+N-1)%N;
 const float H=FMath::Min(216.f,(Canvas->SizeY-336.f)*.5f),W=H*16/9;
 if(H<32)return;
 const float X=(Canvas->SizeX-W)*.5f,Y=Canvas->SizeY*.5f+162;
 DrawTexture(M->ReplayImages[Frame],X,Y,W,H,0,0,1,1,FLinearColor::White,BLEND_Opaque);
 const auto Palm=M->ReplayPalms[Frame];
 if(Palm.X>=0&&M->SwatPalm){
  const float Size=.61*H*(.57+1.94*Palm.X*Palm.X);
  const float CX=X+W*.5f+H*(.31*(1-Palm.X)+Palm.Y),CY=Y+H*(-.07+.57*Palm.X-Palm.Z);
  const float L=FMath::Max(X,CX-Size/3),R=FMath::Min(X+W,CX+Size/3);
  const float T=FMath::Max(Y,CY-Size*.375f),B=FMath::Min(Y+H,CY+Size*.625f);
  if(R>L&&B>T)DrawTexture(M->SwatPalm,L,T,R-L,B-T,.5f-(L-CX)*1.5f/Size,.625f-(T-CY)/Size,(L-R)*1.5f/Size,(T-B)/Size,FLinearColor(1,1,1,.58f),BLEND_Translucent);
 }
 DrawRect(FLinearColor(0,.01f,.02f,.8f),X,Y,W,19);
 DrawText(TEXT("LAST FLIGHT    /    0.5x"),FLinearColor(.4f,1,.8f),X+6,Y+2,nullptr,FMath::Min(1.f,W/230));
 if(W>200)DrawText(FString::Printf(TEXT("-%.2f s"),Duration-At),FLinearColor::White,X+W-58,Y+2);
 DrawRect(FLinearColor(1,.25f,.13f),X,Y+H,W*(Duration>0?At/Duration:1),3);
}
