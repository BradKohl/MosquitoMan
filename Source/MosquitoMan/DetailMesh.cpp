#include "DetailMesh.h"
#include "Engine/StaticMesh.h"
#include "MeshDescription.h"
#include "MeshDescriptionBuilder.h"
#include "StaticMeshAttributes.h"

UStaticMesh* MeadowDetailMesh(UStaticMesh* Original,bool Round,int32 Divisions){
 if(!Original)return nullptr;
 // One shared render mesh per shape. Stock collision primitives stay untouched.
 FMeshDescription Description;
 FStaticMeshAttributes Fields(Description);
 Fields.Register();
 FMeshDescriptionBuilder Builder;
 Builder.SetMeshDescription(&Description);
 Builder.SetNumUVLayers(1);
 const FPolygonGroupID Material=Builder.AppendPolygonGroup(TEXT("Body"));
 for(int Face=0;Face<6;Face++){
  FVector N=FVector::ZeroVector;N[Face/2]=Face%2?1.:-1.;
  FVector A,B;N.FindBestAxisVectors(A,B);
  if(A.Cross(B).Dot(N)<0)B=-B;
  TArray<FVertexInstanceID> Grid;
  for(int J=0;J<=Divisions;J++)for(int I=0;I<=Divisions;I++){
   const double U=double(I)/Divisions,V=double(J)/Divisions;
   auto Coordinate=[Round](double X){
    if(Round)return FMath::Tan((X-.5)*UE_PI*.5);
    const double T=X*2.-1.;
    return FMath::Sign(T)*(1.-FMath::Pow(1.-FMath::Abs(T),3.));
   };
   const FVector P=N+A*Coordinate(U)+B*Coordinate(V);
   const FVector Base=Round?FVector::ZeroVector:P.BoundToCube(.92);
   const FVector Normal=(P-Base).GetSafeNormal();
   const FVector Point=(Base+Normal*(Round?1.:.08))*50.;
   const FVertexInstanceID Instance=Builder.AppendInstance(Builder.AppendVertex(Point));
   Builder.SetInstanceTangentSpace(Instance,Normal,FVector::VectorPlaneProject(A,Normal).GetSafeNormal(),1.f);
   Builder.SetInstanceUV(Instance,FVector2D(U,V));
   Grid.Add(Instance);
   if(I>0&&J>0){
    int D=Grid.Num()-1,C=D-1,E=D-Divisions-1,F=E-1;
    Builder.AppendTriangle(Grid[F],Grid[C],Grid[D],Material);
    Builder.AppendTriangle(Grid[F],Grid[D],Grid[E],Material);
   }
  }
 }
 auto* Mesh=NewObject<UStaticMesh>(GetTransientPackage(),NAME_None,RF_Transient);
 Mesh->GetStaticMaterials().Add(FStaticMaterial(Original->GetMaterial(0),TEXT("Body"),TEXT("Body")));
 UStaticMesh::FBuildMeshDescriptionsParams Params;
 Params.bFastBuild=true;
 Params.bCommitMeshDescription=false;
 Params.bBuildSimpleCollision=false;
 return Mesh->BuildFromMeshDescriptions({&Description},Params)?Mesh:Original;
}
