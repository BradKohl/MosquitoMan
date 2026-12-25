#include "FlightMode.h"
#include "Components/InstancedStaticMeshComponent.h"

// Body space is the same oriented ellipsoid used by the heat overlay.
int32 AMosquitoPawn::PierceRate(const FHitResult& Bite){
 Capillary=false;
 auto* Mesh=Cast<UInstancedStaticMeshComponent>(Bite.GetComponent());
 FTransform Instance;
 if(!Mesh||Bite.Item==INDEX_NONE||!Mesh->GetInstanceTransform(Bite.Item,Instance,true))return 1;
 FVector H=Instance.GetScale3D().GetAbs()*50.;
 if(H.GetMin()<.001)return 1;
 const FVector Local=Instance.InverseTransformPositionNoScale(Bite.ImpactPoint);
 const FVector Hit=(Local/H).GetSafeNormal()*H;
 const double R=H.GetMax();
 const int Axis=H.Z>H.X&&H.Z>H.Y?2:H.Y>H.X?1:0;
 auto Point=[&](const TArray<double>& B,int I){
  double X=B[I],Y=B[I+1],Z=B[I+2];
  return H*(Axis==2?FVector(Y,Z,X):Axis==1?FVector(Y,X,Z):FVector(X,Y,Z));
 };
 double Best=1.00001;
 int32 Result=1;
 for(const auto& B:BloodPaths){
  const FVector A=Point(B,0),D=Point(B,3)-A;
  const FVector Q=A+D*FMath::Clamp((Hit-A).Dot(D)/FMath::Max(.000001,D.SizeSquared()),0.,1.);
  const double Width=FMath::Min(2.6,R*.021)*B[6]+.55*BodyScale;
  const double Distance=FVector::Dist(Hit,(Q/H).GetSafeNormal()*H)/Width;
  if(Distance<Best){Best=Distance;Result=int32(B[8]);Capillary=Result==1;}
 }
 return Result;
}

void AFlightHUD::DrawMeters(AMosquitoPawn* M,float X){
 static const char* Icons[]={"..###...###..",".#####.#####.","#############","#############","#############",".###########.","..#########..","...#######...","....#####....",".....###.....","......#......",".......####..","......####...",".....####....","....####.....","...####......","..#########..",".....#####...",".....####....","....####.....","....##.......","...#.........",".....###.....","....#####....","....#####....","....#####....",".....###.....","..##.....##..",".####...####.","######.######","######.######",".####...####.","..##.....##.."};
 DrawRect(FLinearColor(.005f,.01f,.012f,.82f),X-120,10,226,51);
 for(int J=0;J<33;J++){
  const FLinearColor Tint=J<11?FLinearColor(1,.08f,.1f):J<22?FLinearColor(1,.72f,.09f):J<27?FLinearColor(.48f,.24f,.91f):FLinearColor(.25f,.8f,.35f);
  for(int I=0;I<13;){
   if(Icons[J][I]!='#'){++I;continue;}
   const int Start=I;
   while(I<13&&Icons[J][I]=='#')++I;
   DrawRect(Tint,X-116+Start,14+(J/11)*16+J%11,I-Start,1);
  }
 }
 DrawRect(M->GetActorLocation().X>8000?FLinearColor(.12f,.52f,1):FLinearColor(1,.32f,0),X-102,14,204,11);
 DrawRect(FLinearColor(.025f,.012f,.013f),X-100,16,200,7);
 DrawRect(FLinearColor(.85f,.038f,.045f),X-100,16,200*M->Health,7);
 DrawRect(FLinearColor(.035f,.024f,.012f),X-100,32,200,7);
 DrawRect(FLinearColor(1,.66f,.066f),X-100,32,200*M->Energy,7);
 DrawRect(FLinearColor(.031f,.022f,.04f),X-100,48,200,7);
 static const FLinearColor Shell[]={{.14f,.79f,.38f},{.17f,.28f,.077f},{.64f,.36f,.115f},{.31f,.12f,.048f},{.46f,.19f,.87f},{.19f,.092f,.5f},{.13f,.69f,.37f}};
 const double Fill=200*(M->Draining?(25.-M->Cycle)/5.:M->Cycle/20.);
 for(int I=0;I<Fill;I+=2){
  double T=6.*I/200+.26*FMath::Sin(M->FlightClock*1.6+I*.021)+6;
  int K=int(T)%6;
  float W=float(FMath::Min(2.,Fill-I));
  float Shine=float(.1+.38*FMath::Pow(.5+.5*FMath::Cos(I*.061-M->FlightClock*2.5),8.));
  DrawRect(FMath::Lerp(Shell[K],Shell[K+1],float(T-int(T))),X-100+I,48,W,7);
  DrawRect(FLinearColor(1,.92f,.58f,Shine),X-100+I,48,W,2);
 }
 if(M->ReadyEgg())DrawRect(FLinearColor(.47f,.92f,.34f),X-100,55,200,1);
}
