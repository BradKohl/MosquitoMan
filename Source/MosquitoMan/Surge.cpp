#include "FlightMode.h"
#include "Lineage.h"
#include "Engine/Canvas.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

void AMosquitoPawn::SetDifficulty(int32 Level){
 Difficulty=FMath::Clamp(Level,0,4);
 FFileHelper::SaveStringToFile(FString::FromInt(Difficulty),*(FPaths::ProjectSavedDir()/TEXT("Difficulty.txt")),FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM);
}
const TCHAR* AMosquitoPawn::DifficultyName()const{
 static const TCHAR* Levels[]={TEXT("Explore"),TEXT("Scout"),TEXT("Hunter"),TEXT("Survivor"),TEXT("Nightmare")};
 return Levels[Difficulty];
}

void AFlightHUD::DrawSurge(AMosquitoPawn* M){
 if(M->Surge<=0||M->Choosing)return;
 const bool Red=M->SurgeDuration==16;
 const float U=M->Surge/M->SurgeDuration,Beat=M->SurgeDuration*(1-U)*(.65f+1.7f*(1+U));
 const float Power=FMath::Min(1.f,M->Surge)*(.29f+.71f*FMath::Pow(.5f+.5f*FMath::Cos(Beat*2*PI),5.f));
 const float W=Canvas->SizeX,H=Canvas->SizeY,S=FMath::Max(.72f,H/800);
 FRandomStream Rand(958+int(Beat*3));
 for(int Side=0;Side<4;Side++){
  const bool V=Side%2!=0;
  const float Length=V?H:W,Sign=(Side==1||Side==2)?-1:1;
  auto Pt=[&](float T,float D){return V?FVector2D((Side==1?W:0)+Sign*D,T):FVector2D(T,(Side==2?H:0)+Sign*D);};
  auto Stroke=[&](FVector2D A,FVector2D B,float Size,FLinearColor C){if(!Red)C=Size<2?FLinearColor(.85f,.55f,1,C.A):FLinearColor(.39f,.01f,1,C.A);DrawLine(A.X,A.Y,B.X,B.Y,C,S*Size);};
  for(int J=0;J<12;J++)Stroke(Pt(0,J*3*S),Pt(Length,J*3*S),3.1f,FLinearColor(1,0,.01f,.49f*Power*FMath::Square(1-J/12.f)));
  auto A=Pt(0,0);
  const int N=int(Length/(16*S));
  for(int J=1;J<=N;J++){
   auto B=Pt(Length*J/N,J==N?0:S*(3+Rand.FRand()*(11+Power*12)+5*FMath::Sin(J*.4f)));
   Stroke(A,B,14,FLinearColor(1,0,0,.14f*Power));
   Stroke(A,B,6,FLinearColor(1,0,0,.45f*Power));
   Stroke(A,B,1.9f,FLinearColor(1,.5f,.42f,Power));
   if(J%9==3)Stroke(A,Pt(Length*(J+1)/N,S*Rand.FRandRange(28,55)),1,FLinearColor(1,.07f,.025f,Power));
   A=B;
  }
 }
}

void AFlightHUD::DrawPreview(AMosquitoPawn* M){
 TArray<int32> List=M->Genes;
 const int I=M->MutationIndex;
 int Boost=-1;
 FString Caption;
 if(!M->Draft&&!(M->Picked&(1<<I)))Boost=I;
 else if(M->Draft==3){
  if(I==M->LockedSlot)Caption=TEXT("Locked");
  else if(List.IsValidIndex(I))List[I]=M->SwapGene;
 }else if((M->Draft==1||M->Draft==2)&&I<3){
  int G=M->Cards[I];
  if(G==9&&List.Contains(0))List[List.Find(0)]=9;
  else if(List.Num()<4)List.Add(G);
  else Caption=TEXT("Choose slot");
 }
 const int Key=M->CoatKey(List,Boost),Main=Key%4;
 const auto A=Lineage::Pigment(Main),B=Lineage::Pigment((Key/4)%4);
 const float Size=List.Contains(9)?.55f:List.Contains(0)?.75f:1.f;
 const float W=Canvas->SizeX,H=Canvas->SizeY;
 float Width=FMath::Clamp(W-590,0.f,268.f),X=W/2+295+Width/2-FMath::Clamp((W-580)*.5f,0.f,139.f),Y=H/2;
 if(Width<130){Width=FMath::Min(220.f,(H-324)*.5f);X=W/2;Y=H/2-161-Width/2;}
 if(Width<45)return;
 DrawRect(FLinearColor(.006f,.016f,.024f,.98f),X-Width/2,Y-Width/2,Width,Width);
 Spectrum(X-Width/2,Y-Width/2,Width);
 if(Caption.IsEmpty())Caption=FString::Printf(TEXT("%s   /   %d%%"),Lineage::Label(Main),FMath::RoundToInt(Size*100));
 if(Width>=130)DrawText(Caption,A,X-Width/2+10,Y+Width/2-24);
 const double Clock=FPlatformTime::Seconds();
 for(int J=0;J<2;J++)for(int K=0;K<42;K++){
  double Phase=Clock*.59+J*UE_PI+K*.045,R=Width*.39;
  DrawLine(X+R*FMath::Cos(Phase),Y+R*FMath::Sin(Phase),X+R*FMath::Cos(Phase+.045),Y+R*FMath::Sin(Phase+.045),J?B:A,2.f);
 }
 if(Width>=215)DrawText(FString::Printf(TEXT("%s  /  %s"),Lineage::Label(Main),Lineage::Label((Key/4)%4)),B,X-Width/2+10,Y-Width/2+9);
 const FQuat Turn=FQuat(FVector::ForwardVector,.925)*FQuat(FVector::UpVector,Clock*.59);
 struct FFacet{double Depth;FCanvasUVTri Tri;};
 TArray<FFacet> Faces;
 Faces.Reserve(M->PortraitParts.Num()*100);
 for(const auto& Part:M->PortraitParts){
  if(Part.Group>=10&&Part.Group!=10+Main)continue;
  const FString& Hex=Part.Hex;
  FLinearColor Ink=FLinearColor::FromSRGBColor(FColor::FromHex(Hex));
  if(Hex=="474054")Ink=A*.28f;
  else if(Hex=="ffeeaa"||Hex=="476979")Ink=A;
  else if(Hex=="6c899a")Ink=B;
  else if(Hex=="fff1ba"||Hex=="ba6941")Ink=((Hex=="fff1ba")== (Key<16))?A:B;
  const bool Wing=FMath::Abs(Part.Group)==1;
  const FQuat Flap(FVector::ForwardVector,Part.Group*(.21+.08*FMath::Sin(Clock*3)));
  struct FPoint{FVector2D XY;double Depth;FLinearColor Color;};
  FPoint Grid[7][11];
  for(int J=0;J<=6;J++)for(int K=0;K<=10;K++){
   double Lat=(J-3)*UE_PI/6,Lon=K*UE_PI/5;
   FVector N(FMath::Cos(Lat)*FMath::Cos(Lon),FMath::Cos(Lat)*FMath::Sin(Lon),FMath::Sin(Lat));
   FVector P=Part.Center+Part.Axis.RotateVector(N*Part.Radii);
   N=Part.Axis.RotateVector((N/Part.Radii).GetSafeNormal());
   if(Wing){
    if(List.Contains(2))P.Y*=1.24;
    P=Flap.RotateVector(P)+FVector(0,0,2);N=Flap.RotateVector(N);
   }
   P=Turn.RotateVector(P);N=Turn.RotateVector(N);
   auto Color=Ink*float(.62+.78*FMath::Max(0.,N.Dot(FVector(-.4,.6,.69))))+FLinearColor(.012f,.012f,.022f);
   Color.A=Wing&&Hex=="6c899a"?.58f:1.f;
   Grid[J][K]={FVector2D(X+P.X*Width*Size/72,Y-P.Y*Width*Size/72),P.Z,Color};
  }
  auto Add=[&](FPoint P,FPoint Q,FPoint R){
   FFacet& Face=Faces.AddDefaulted_GetRef();
   Face.Depth=P.Depth+Q.Depth+R.Depth;
   auto& T=Face.Tri;
   T.V0_Pos=P.XY;T.V1_Pos=Q.XY;T.V2_Pos=R.XY;
   T.V0_Color=P.Color;T.V1_Color=Q.Color;T.V2_Color=R.Color;
   T.V0_UV=T.V1_UV=T.V2_UV=FVector2D::ZeroVector;
  };
  for(int J=0;J<6;J++)for(int K=0;K<10;K++){
   if(J)Add(Grid[J][K],Grid[J][K+1],Grid[J+1][K]);
   if(J<5)Add(Grid[J+1][K],Grid[J][K+1],Grid[J+1][K+1]);
  }
 }
 Faces.Sort([](const FFacet& L,const FFacet& R){return L.Depth<R.Depth;});
 TArray<FCanvasUVTri> Tris;Tris.Reserve(Faces.Num());
 for(auto& Face:Faces)Tris.Add(Face.Tri);
 Canvas->K2_DrawTriangle(nullptr,MoveTemp(Tris));
}
