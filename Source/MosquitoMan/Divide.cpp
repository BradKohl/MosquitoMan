#include "Frontier.h"
#include "FlightMode.h"
#include "ProceduralMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "Engine/Canvas.h"
#include "GameFramework/PlayerController.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

void BuildDivide(AActor* Yard,USceneComponent* Root,UStaticMesh* Template){
 TArray<FString> Lines;
 FFileHelper::LoadFileToStringArray(Lines,*(FPaths::ProjectContentDir()/TEXT("Yard/divide.csv")));
 if(Lines.Num()!=8991)return;
 TArray<FVector> Points;TArray<FString> Colors;
 for(const FString& Row:Lines){
  TArray<FString> C;Row.ParseIntoArray(C,TEXT(","));
  if(C.Num()!=4)return;
  Points.Emplace(FCString::Atod(*C[0])*1000,FCString::Atod(*C[1])*1000,FCString::Atod(*C[2])*1000);
  Colors.Add(C[3]);
 }
 struct FChunk {TArray<FVector> P,N;TArray<int32> Index;};
 TMap<FString,FChunk> Chunks;
 auto Face=[&](int A,int B,int C){
  auto& Part=Chunks.FindOrAdd(Colors[A]);
  FVector N=(Points[B]-Points[A]).Cross(Points[C]-Points[A]).GetSafeNormal();
  for(int I:{A,C,B}){Part.Index.Add(Part.P.Add(Points[I]));Part.N.Add(N);}
 };
 for(int J=0;J<110;J++)for(int I=0;I<80;I++){
  int A=J*81+I;Face(A,A+81,A+1);Face(A+82,A+1,A+81);
 }
 auto* Terrain=NewObject<UProceduralMeshComponent>(Yard);
 Terrain->SetupAttachment(Root);Terrain->bUseComplexAsSimpleCollision=true;
 Terrain->SetCollisionProfileName(TEXT("BlockAll"));Terrain->SetCanEverAffectNavigation(false);
 int Index=0;
 for(auto& Entry:Chunks){
  auto& Data=Entry.Value;
  Terrain->CreateMeshSection(Index,Data.P,Data.Index,Data.N,TArray<FVector2D>(),TArray<FColor>(),TArray<FProcMeshTangent>(),true);
  if(auto* Mat=Terrain->CreateDynamicMaterialInstance(Index,Template->GetMaterial(0)))
   Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor::FromSRGBColor(FColor::FromHex(Entry.Key)));
  Index++;
 }
 Terrain->RegisterComponent();
}

void AMosquitoPawn::VisitDivide(APlayerController* PC){
 Flying=true;Falling=Feeding=TapFlight=Consumed=false;ZoomLevel=0;
 Ride.Reset();Surface=FVector::UpVector;VelocityMM=FVector::ZeroVector;
 FVector P(0,-95000,38000);FRotator Aim(8.6,-90,0);
 Note=TEXT("Frostgate  /  F11 to tour the Divide");NoteTime=3;
 switch(DivideStop++%4){
  case 1:P=FVector(-104000,-94000,146000);Aim=FRotator(-22.35,-31.38,0);Note=TEXT("The Crown  /  Descend to the hot spring");break;
  case 2:P=FVector(0,-140000,32400);Aim=FRotator(-16.6,-90,0);Note=TEXT("Thawpool  /  Recover beside the spring");break;
  case 3:P=FVector(24000,-279000,12200);Aim=FRotator(-20,-90,0);Note=TEXT("Amber Sea  /  Cool off by the oasis");break;
 }
 SetActorLocation(P);PC->SetControlRotation(Aim);
}
void AMosquitoPawn::Climate(double Dt){
 const FVector P=GetActorLocation()*.001;const double D=-P.Y;
 const bool Spring=FVector::Dist(P,FVector(0,-150,29))<6,Oasis=FVector::Dist(P,FVector(24,-302,2))<11;
 double Goal=81,Rate=.018;
 if(D>94&&D<238){Goal=62-.58*P.Z;Rate=.24+.003*FMath::Clamp(P.Z,0.,110.);}
 if(D>=238){Goal=121;Rate=.39;}
 if(Frontier::Outside(P.X,P.Y)>20){
  int K=Frontier::Style(P.X,P.Y);Goal=K==3?32:K==1?119:K==5?99:79;Rate=K==1||K==3?.18:.045;
 }
 Goal=Weather.Ambient(Goal);Rate=Weather.Rate(Rate);
 if(FVector::Dist(P,FVector(11,-2.97,.96))<2.4){Goal=115;Rate=.62;}
 if(Spring||Oasis){Goal=Spring?82:72;Rate=1.65;}
 Trend=FMath::Sign(Goal-BodyF);
 double Old=BodyF;
 BodyF=FMath::Clamp(BodyF+Trend*FMath::Min(FMath::Abs(Goal-BodyF),Rate*Dt*(Trend*Thermal>0?1./StarPower():StarPower())),40.,110.);
 Thermal=(BodyF-75)/35;
 if(Exotic(4)&&BodyF==40&&!Flying&&!Falling&&VelocityMM.Size()<1){Extreme=0;return;}
 if(BodyF==40||BodyF==110){
  double Before=Extreme;
  Extreme+=FMath::Max(0.,Dt-FMath::Abs(BodyF-Old)/Rate);
  if(Before==0||(Before<10&&Extreme>=10)){
   Note=FString::Printf(TEXT("%s  /  %ds"),BodyF==40?TEXT("FREEZING! Find warmth"):TEXT("OVERHEATING! Find water"),FMath::CeilToInt(FMath::Max(0.,15.-Extreme)));NoteTime=3;
  }
  if(Extreme>=15){Health=0;Cause=BodyF==40?TEXT("Frozen"):TEXT("Heatstroke");}
 }else Extreme=0;
}
void AFlightHUD::ClimateEdges(AMosquitoPawn* M){
 const float Power=FMath::Clamp(float((FMath::Abs(M->Thermal)-.46)/.54),0.f,1.f);
 if(Power<=0||M->Choosing)return;
 const float W=Canvas->SizeX,H=Canvas->SizeY,T=M->FlightClock;
 const bool Ice=M->Thermal<0;
 for(int I=0;I<4;I++){
  FVector2D Start(I==1||I==2?W:0,I>=2?H:0);
  FVector2D Axis(I==0?1:I==2?-1:0,I==1?1:I==3?-1:0),In(-Axis.Y,Axis.X);
  int Count=FMath::Max(1,int((I%2?H:W)/10));
  for(int J=0;J<Count;J++){
   FVector2D P=Start+Axis*(J*(I%2?H:W)/Count);
   float Seed=FMath::Sin(J*137.1f+I*47.f)*.5f+.5f;
   float Depth=H*Power*(.018f+.093f*Seed*Seed);
   FVector2D Tip=P+In*(Depth*(Ice?1.:.75+.23*FMath::Sin(6*T+J)))+Axis*(Depth*(Ice?.2:.21*FMath::Sin(T*4+J)));
   for(int K=0;K<4;K++){
    FVector2D A=P+(Tip-P)*(K*.25),B=P+(Tip-P)*((K+1)*.25);
    float Opacity=Power*(.62f-.14f*K);
    DrawLine(A.X,A.Y,B.X,B.Y,Ice?FLinearColor(.27f,.72f,1,Opacity):FLinearColor(1,.08f+.16f*K,.016f,Opacity),15-3*K);
   }
   if(Ice){
    DrawLine(P.X,P.Y,Tip.X,Tip.Y,FLinearColor(.85f,1,1,Power*.7f),1.2f);
    for(int S:{-1,1})for(int K=1;K<=3;K++){
     FVector2D B=P+(Tip-P)*(.18*K),End=B+(In+Axis*S)*(.15*Depth);
     DrawLine(B.X,B.Y,End.X,End.Y,FLinearColor(.84f,.98f,1,Power*.66f),1.f);
    }
   }else if(J%3==0){
    float U=FMath::Frac(.56f*T+Seed*5);
    FVector2D Vapor=Tip+In*(U*28)+Axis*(10*FMath::Sin(T+J));
    for(int B=1;B<=4;B++)DrawLine(Vapor.X,Vapor.Y,Vapor.X+1,Vapor.Y+1,FLinearColor(1,.95f,.79f,.065f*Power*(1-U)),B*8);
    if(I!=2)DrawLine(P.X,P.Y+85*U*U,P.X,P.Y+85*U*U+6,FLinearColor(.6f,.9f,1,Power*(1-U)),3.f);
   }
  }
 }
}
