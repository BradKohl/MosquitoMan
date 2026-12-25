#include "FlightMode.h"
#include "ProceduralMeshComponent.h"
#include "Materials/MaterialInterface.h"
#include "Camera/CameraComponent.h"

// A small pool follows the closest visible parts. Original instances keep their collision.
void AMosquitoPawn::UpdateSurfaces(const FVector& Eye){
 const bool Detail=MacroEnabled&&VelocityMM.Size()<11000;
 if(!Detail){
  for(auto& Slot:SurfacePool)if(Slot.Mesh.IsValid())Slot.Mesh->SetVisibility(false);
  SurfaceScan=-1;return;
 }
 if(FlightClock<SurfaceScan&&SurfaceScan-FlightClock<.12)return;
 SurfaceScan=FlightClock+.08;
 struct FCandidate {int Id;double Distance;};
 TArray<FCandidate> Targets;
 const FVector ViewDir=EyeCamera->GetForwardVector();
 for(int I=0;I<Surfaces.Num();I++){
  const auto& S=Surfaces[I];if(!S.Frame.IsValid())continue;
  FVector D=S.Frame->GetComponentTransform().TransformPosition(S.Center)-Eye;
  const double R=S.Radius.GetMax();
  if(D.Dot(ViewDir)<-R||R<8||D.SizeSquared()>FMath::Square(2750.+R))continue;
  double Gap=D.Size()-R;
  if(Gap<FMath::Min(2600.,R*9))Targets.Add({I,Gap});
 }
 Targets.Sort([](const FCandidate& A,const FCandidate& B){return A.Distance<B.Distance;});
 if(Targets.Num()>32)Targets.SetNum(32);
 TSet<int> Wanted,Ready;
 for(auto& T:Targets)Wanted.Add(T.Id);
 for(auto& Slot:SurfacePool){
  if(!Slot.Mesh.IsValid()){Slot.Index=-1;continue;}
  bool Keep=Wanted.Contains(Slot.Index);
  Slot.Mesh->SetVisibility(Keep);
  if(Keep)Ready.Add(Slot.Index);else Slot.Index=-1;
 }
 int Budget=2;
 for(auto& T:Targets){
  if(Ready.Contains(T.Id))continue;
  if(Budget--<=0)break;
  auto& S=Surfaces[T.Id];
  auto* Slot=SurfacePool.FindByPredicate([](const FDetailSlot& V){return V.Index<0;});
  if(!Slot)Slot=&SurfacePool.AddDefaulted_GetRef();
  auto* Mesh=Slot->Mesh.Get();
  if(!Mesh){
   Mesh=NewObject<UProceduralMeshComponent>(S.Frame->GetOwner());
   Mesh->SetCollisionEnabled(ECollisionEnabled::NoCollision);Mesh->SetCanEverAffectNavigation(false);
   Mesh->SetCastShadow(false);Mesh->RegisterComponent();
   Mesh->SetMaterial(0,LoadObject<UMaterialInterface>(nullptr,TEXT("/Engine/EngineDebugMaterials/VertexColorMaterial.VertexColorMaterial")));
   Slot->Mesh=Mesh;
  }
  Slot->Index=T.Id;
  Mesh->AttachToComponent(S.Frame.Get(),FAttachmentTransformRules::SnapToTargetNotIncludingScale);
  Mesh->SetRelativeLocation(S.Center);
  TArray<FVector> P,N;TArray<int32> Indices;TArray<FColor> Colors;
  FRandomStream Rng(7861+T.Id);
  auto Vertex=[&](FVector V,double Light){
   P.Add(V*S.Radius*1.001);
   N.Add((V/S.Radius.ComponentMax(FVector::OneVector)).GetSafeNormal());
   auto Channel=[&](uint8 Value){return uint8(FMath::Clamp(Value*Light,0.,255.));};
   Colors.Add(FColor(Channel(S.Tint.R),Channel(S.Tint.G),Channel(S.Tint.B)));
  };
  auto Triangle=[&](int A,int B,int C){Indices.Append({A,B,C,C,B,A});};
  const int Steps=S.Kind==1?64:36;
  for(int J=0;J<=Steps/2;J++)for(int I=0;I<=Steps;I++){
   double A=2*UE_PI*I/Steps,B=UE_PI*(double(J)/(Steps/2)-.5);
   FVector V(FMath::Cos(A)*FMath::Cos(B),FMath::Sin(A)*FMath::Cos(B),FMath::Sin(B));
   double Light=.88+.12*V.Z+.09*Rng.FRand();
   if(S.Kind==1&&SkinSample.Num()==16384){
    int X=int((V.X+1)*63),Y=int((V.Z+1)*63);
    Light+=.32*(SkinSample[X+128*Y].G/255.-.47);
   }
   if(S.Kind==3)Light+=.28*FMath::Exp(-30*FMath::Abs(V.X))+.07*FMath::Cos((V.Y-FMath::Abs(V.X)*.58)*51.);
   int K=P.Num();Vertex(V,Light);
   if(I>0&&J>0){Triangle(K,K-1,K-Steps-2);Triangle(K,K-Steps-2,K-Steps-1);}
  }
  int Count=S.Kind==2?3200:S.Kind==4?780:0;
  for(int I=0;I<Count;I++){
   FVector V=Rng.VRand(),U,W;V.FindBestAxisVectors(U,W);
   int K=P.Num();
   if(S.Kind==2){
    Vertex(V-W*.006,.65);Vertex(V+W*.006,.82);
    Vertex(V*(1.02+.05*Rng.FRand())+U*.045-FVector::UpVector*.025,1.22);
    Triangle(K,K+1,K+2);
   }else{
    FVector Mid=V*1.016+U*.076;
    Vertex(V*.97,.65);Vertex(Mid+W*.046,1.08);Vertex(V*1.075+U*.15,1.22);Vertex(Mid-W*.046,.88);
    Triangle(K,K+1,K+2);Triangle(K,K+2,K+3);
   }
  }
  Mesh->CreateMeshSection(0,P,Indices,N,TArray<FVector2D>(),Colors,TArray<FProcMeshTangent>(),false);
  Mesh->SetVisibility(true);
 }
}
