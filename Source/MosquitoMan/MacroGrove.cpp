#include "FlightMode.h"
#include "ProceduralMeshComponent.h"
#include "Materials/MaterialInterface.h"
#include "GameFramework/PlayerController.h"
#include "Camera/CameraComponent.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"

namespace {
const FVector OriginMM(-45000,0,0);
struct FMacroImage {
 int32 W=0,H=0;
 TArray<uint8> Data;
 FColor Sample(float U,float V,FColor C) const {
  int X=FMath::FloorToInt(U*W)&(W-1),Y=FMath::FloorToInt(V*H)&(H-1);
  const uint8* P=Data.GetData()+4*(X+Y*W);
  return FColor((C.R*P[0])/255,(C.G*P[1])/255,(C.B*P[2])/255,255);
 }
};
}
void AMosquitoPawn::BuildMacroGrove(AActor* Yard,USceneComponent* Root){
 TUniquePtr<FArchive> File(IFileManager::Get().CreateFileReader(*(FPaths::ProjectContentDir()/TEXT("Yard/macro.bin"))));
 auto* Mat=LoadObject<UMaterialInterface>(nullptr,TEXT("/Engine/EngineDebugMaterials/VertexColorMaterial.VertexColorMaterial"));
 if(!File||!Mat){UE_LOG(LogTemp,Error,TEXT("Macro grove asset missing"));return;}
 FArchive& In=*File;
 auto Read=[&](){int32 Value=0;In<<Value;return Value;};
 auto Vector=[&](){float X=0,Y=0,Z=0;In<<X<<Y<<Z;return FVector(X,Y,Z)*1000.;};
 if(Read()!=0x4d414331)return;
 int Count=Read();if(Count<1||Count>32)return;
 TArray<FMacroImage> Images;
 for(int I=0;I<Count;I++){
  auto& Pic=Images.AddDefaulted_GetRef();Pic.W=Read();Pic.H=Read();
  if(Pic.W<1||Pic.H<1||Pic.W>4096||Pic.H>4096)return;
  Pic.Data.SetNumUninitialized(Pic.W*Pic.H*4);In.Serialize(Pic.Data.GetData(),Pic.Data.Num());
 }
 if(Images.IsValidIndex(1)){
  for(int Y=0;Y<128;Y++)for(int X=0;X<128;X++)
   SkinSample.Add(Images[1].Sample(.33f+.24f*X/128,.39f+.14f*Y/128,FColor::White));
 }
 int Num=Read();if(Num<1||Num>100)return;
 for(int I=0;I<Num;I++){
  auto& Patch=MacroPatches.AddDefaulted_GetRef();
  Patch.Center=OriginMM+Vector();Patch.Half=Vector();
  const int Map=Read();if(!Images.IsValidIndex(Map))return;
  auto* Mesh=NewObject<UProceduralMeshComponent>(Yard);
  Mesh->SetupAttachment(Root);Mesh->SetRelativeLocation(OriginMM);
  Mesh->SetCollisionEnabled(ECollisionEnabled::NoCollision);Mesh->SetCanEverAffectNavigation(false);
  for(int K=0;K<5;K++){
   const int N=Read(),M=Read();if(N<=0||M<=0||N>500000||M>3000000||M%3)return;
   TArray<FVector> Points,Normals;TArray<FVector2D> UV;
   TArray<int32> Indices;TArray<FColor> Colors;
   Points.Reserve(N);Normals.Init(FVector::ZeroVector,N);Colors.Reserve(N);UV.Reserve(N);
   for(int J=0;J<N;J++){
    float U=0,V=0;uint8 Pixel[4]={};In<<U<<V;In.Serialize(Pixel,4);
    UV.Emplace(U,V);Points.Add(Vector());
    Colors.Add(Images[Map].Sample(U,V,FColor(Pixel[0],Pixel[1],Pixel[2])));
   }
   Indices.SetNumUninitialized(M);In.Serialize(Indices.GetData(),M*4);if(In.IsError())return;
   Indices.Reserve(M*2);
   for(int J=0;J<M;J+=3){
    int A=Indices[J],B=Indices[J+1],C=Indices[J+2];
    if(!Points.IsValidIndex(A)||!Points.IsValidIndex(B)||!Points.IsValidIndex(C))return;
    FVector D=(Points[B]-Points[A]).Cross(Points[C]-Points[A]);
    Normals[A]+=D;Normals[B]+=D;Normals[C]+=D;
    // Thin petals, silk and guard hairs can be viewed from either side.
    Indices.Add(C);Indices.Add(B);Indices.Add(A);
   }
   for(auto& Normal:Normals)if(!Normal.Normalize())Normal=FVector::UpVector;
   Mesh->CreateMeshSection(K,Points,Indices,Normals,UV,Colors,TArray<FProcMeshTangent>(),false);
   Mesh->SetMaterial(K,Mat);Mesh->SetMeshSectionVisible(K,K==0);
  }
  Mesh->RegisterComponent();Patch.Mesh=Mesh;
 }
}
void AMosquitoPawn::GroveTick(APlayerController* PC){
 if(PC->WasInputKeyJustPressed(EKeys::Insert)){
  static const FVector Views[]={{84,68,9.2},{112,6,3.3},{133,25,14},{-99,2,2.37},{-107.24,34,.79},{86,24,5},{85,-71,5},{4.23,-11.7,1.63},{78.52,15.33,.164},{-18,49,3}};
  static const FVector Looks[]={{97,77,2.2},{121,13,1.59},{147,5,9},{-111,2,.73},{-103,35,.22},{51,13,1.1},{96,-66,1.25},{3.46,-11.736,1.48},{78.56,15.56,.022},{-18,53,.54}};
  int I=EastStop;EastStop=(EastStop+1)%10;
  CruiseInput=0;Flying=true;Falling=Feeding=TapFlight=Consumed=false;ZoomLevel=0;
  Ride.Reset();Surface=FVector::UpVector;VelocityMM=FVector::ZeroVector;
  SetActorLocation(Views[I]*1000.);PC->SetControlRotation((Looks[I]-Views[I]).Rotation());
  Note=I==1?TEXT("Market Street / Insert next"):I==2?TEXT("Skyline Avenue / Insert next"):I==3?TEXT("Cypress Fen / Insert next"):I==4?TEXT("Bullfrog Pool / Insert next"):TEXT("Neighborhood and wildlife / Insert next");NoteTime=1.7f;
 }
 if(PC->WasInputKeyJustPressed(EKeys::J)){
  static const FVector Views[]={{-8,0,1.16},{-2.25,-.705,.89},{-.652,-1.56,.84},{.826,-.57,.415},{1.13,1.04,.225},{-.586,1.12,.897},{-1.925,1.072,.525}};
  static const FVector Looks[]={{0,0,.55},{-2,-.74,.73},{0,-1.48,.885},{1.55,-1.025,.224},{1.35,1.16,.142},{-.19,1.18,.88},{-1.807,1.106,.35}};
  int I=MacroStop;MacroStop=(I+1)%7;
  CruiseInput=0;Flying=true;Falling=Feeding=TapFlight=Consumed=false;ZoomLevel=0;
  Ride.Reset();Surface=FVector::UpVector;VelocityMM=FVector::ZeroVector;
  SetActorLocation(OriginMM+Views[I]*1000.);PC->SetControlRotation((Looks[I]-Views[I]).Rotation());
  Note=TEXT("Macro grove    J next    H detail");NoteTime=1.45f;
 }
 if(PC->WasInputKeyJustPressed(EKeys::H)){
  MacroEnabled=!MacroEnabled;Note=MacroEnabled?TEXT("Macro Vision / Adaptive"):TEXT("Macro Vision / Base mesh");NoteTime=1.4f;
 }
 const FVector Eye=EyeCamera->GetComponentLocation();
 UpdateSurfaces(Eye);
 for(auto& P:MacroPatches)if(auto* Mesh=P.Mesh.Get()){
  const double D=((Eye-P.Center).GetAbs()-P.Half).ComponentMax(FVector::ZeroVector).Size();
  int K=0;
  constexpr double Cuts[]={19500.,6500.,2600.,390.};
  while(MacroEnabled&&K<4&&D<Cuts[K]*(P.Level>K?1.12:1.))K++;
  if(K!=P.Level){Mesh->SetMeshSectionVisible(P.Level,false);Mesh->SetMeshSectionVisible(K,true);P.Level=K;}
 }
}
