#include "FlightMode.h"
#include "Frontier.h"
#include "ProceduralMeshComponent.h"
#include "Materials/MaterialInterface.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

void AMosquitoPawn::InitFrontier(USceneComponent* Root){
 FrontierRoot=Root;
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/divide.csv")));
 for(const FString& Row:Rows){
  TArray<FString> Parts;Row.ParseIntoArray(Parts,TEXT(","));
  if(Parts.Num()==4)Border.Add(FCString::Atod(*Parts[2]));
 }
 FrontierMaterial=LoadObject<UMaterialInterface>(nullptr,TEXT("/Engine/EngineDebugMaterials/VertexColorMaterial.VertexColorMaterial"));
 StreamFrontier();
}
void AMosquitoPawn::StreamFrontier(){
 if(!FrontierRoot.IsValid()||Border.Num()!=8991)return;
 const FVector Where=GetActorLocation()*.001;
 const FIntPoint Key(FMath::FloorToInt(Where.X/48),FMath::FloorToInt((Where.Y+90)/48));
 if(Key==LastTile)return;
 LastTile=Key;
 for(int Y=Key.Y-4;Y<=Key.Y+4;Y++)for(int X=Key.X-4;X<=Key.X+4;X++){
  const int Slot=(X%9+9)%9+9*((Y%9+9)%9);
  auto* Tile=WildTiles[Slot].Get();
  const FVector Base(X*48000.,Y*48000.-90000.,0);
  if(Tile&&Tile->GetComponentLocation().Equals(Base,.01))continue;
  if(Tile)Tile->ClearAllMeshSections();
  TArray<FVector> Nodes,V,N;
  TArray<int32> Indices;
  TArray<FColor> Colors;
  for(int I=0;I<169;I++){
   const double A=X*48+(I%13)*4,B=Y*48-90+(I/13)*4;
   double Edge=0;
   if(B<=-90&&(FMath::Abs(A)>=160||B<=-530))Edge=Border[FMath::Clamp(int((A+160)/4),0,80)+81*FMath::Clamp(int((-90-B)/4),0,110)];
   Nodes.Emplace(A,B,Frontier::Height(A,B,Edge));
  }
  auto Face=[&](int A,int B,int C){
   const FVector Normal=(Nodes[B]-Nodes[A]).Cross(Nodes[C]-Nodes[A]).GetSafeNormal();
   const FVector P=Nodes[A];
   const int Tone=Frontier::Tint(P.X,P.Y,P.Z);
   const float Light=.68f+.44f*float(Normal.Dot(FVector(-.42,.44,.78)));
   const FColor Color= (FLinearColor::FromSRGBColor(FColor(Tone>>16,(Tone>>8)&255,Tone&255))*Light).ToFColorSRGB();
   for(int K:{A,C,B}){Indices.Add(V.Add(Nodes[K]*1000.-Base));N.Add(Normal);Colors.Add(Color);}
  };
  for(int I=0;I<156;I++)if(I%13!=12){
   const auto& P=Nodes[I];
   if(P.Y< -530||P.Y>=146||FMath::Abs(P.X+.01)>=(P.Y< -90?160:120)){Face(I,I+1,I+14);Face(I,I+14,I+13);}
  }
  if(!Tile){
   Tile=NewObject<UProceduralMeshComponent>(FrontierRoot->GetOwner());
   Tile->SetupAttachment(FrontierRoot.Get());Tile->SetCollisionProfileName(TEXT("BlockAll"));
   Tile->bUseComplexAsSimpleCollision=true;Tile->SetCanEverAffectNavigation(false);
   Tile->RegisterComponent();WildTiles[Slot]=Tile;
  }
  Tile->SetWorldLocation(Base);
  if(V.Num()){
   Tile->CreateMeshSection(0,V,Indices,N,TArray<FVector2D>(),Colors,TArray<FProcMeshTangent>(),true);
   if(FrontierMaterial)Tile->SetMaterial(0,FrontierMaterial);
  }
 }
}
