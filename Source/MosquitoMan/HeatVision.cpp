#include "FlightMode.h"
#include "Camera/CameraComponent.h"
#include "Camera/PlayerCameraManager.h"
#include "Engine/Canvas.h"
#include "Engine/World.h"
#include "GameFramework/PlayerController.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

void AMosquitoPawn::SetHeat(bool Enabled,bool Save){
 if(!BloodShapes.Num()){
  auto Read=[](const TCHAR* File,int Width,TArray<TArray<double>>& Output){
   TArray<FString> Rows;
   FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard")/File));
   for(const FString& Row:Rows){
    TArray<FString> V;Row.ParseIntoArray(V,TEXT(","));
    if(V.Num()!=Width)continue;
    auto& Values=Output.AddDefaulted_GetRef();
    for(const auto& Item:V)Values.Add(FCString::Atod(*Item));
   }
  };
  Read(TEXT("vascular.csv"),10,BloodShapes);
  Read(TEXT("pulse.csv"),9,BloodPaths);
 }
 HeatVision=Enabled&&BloodShapes.Num()&&BloodPaths.Num();
 auto& PP=EyeCamera->PostProcessSettings;
 PP.bOverride_ColorSaturation=HeatVision;
 PP.ColorSaturation=HeatVision?FVector4(0,0,0,0):FVector4(1,1,1,1);
 if(Save)FFileHelper::SaveStringToFile(HeatVision?TEXT("1"):TEXT("0"),*(FPaths::ProjectSavedDir()/TEXT("HeatVision.txt")));
}

void AFlightHUD::DrawHeat(AMosquitoPawn* Pilot){
 if(!Pilot->HeatVision||Pilot->Choosing)return;
 auto* PC=GetOwningPlayerController();
 if(!PC||!PC->PlayerCameraManager)return;
 const FVector Eye=PC->PlayerCameraManager->GetCameraLocation(),Aim=PC->PlayerCameraManager->GetCameraRotation().Vector();
 const double Focal=Canvas->SizeX*.5/FMath::Tan(UE_PI*Pilot->FieldAngle/360.);
 const double Clock=Pilot->FlightClock;
 FCollisionQueryParams Q(SCENE_QUERY_STAT(HeatVision),false,Pilot);
 for(const auto& V:Pilot->BloodShapes){
  int Index=int(V[0]);FTransform Pose=FTransform::Identity;
  if(Index>0&&Pilot->Motion.IsValidIndex(Index)){
   auto& Track=Pilot->Motion[Index];Pose=Track.Rig?Track.Animated:Track.At(Clock);
  }
  FVector Center=Pose.TransformPosition(1000.*FVector(V[2],V[3],V[4]));
  if(V[1])Center+=Pilot->BirdOffset+FVector(0,0,V[1]==2?84*FMath::Sin(14*Clock):0);
  const FVector H=1000.*FVector(V[5],V[6],V[7]);
  const double Radius=H.GetMax(),Dist=FVector::Dist(Center,Eye),Depth=(Center-Eye).Dot(Aim);
  if(Dist>17000||Dist>100*Radius||Depth<-Radius)continue;
  if(Depth>Radius){
   FVector S=Project(Center);
   double Pad=Focal*Radius/(Depth-Radius);
   if(S.X<-Pad||S.X>Canvas->SizeX+Pad||S.Y<-Pad||S.Y>Canvas->SizeY+Pad)continue;
  }
  FHitResult Hit;
  if(GetWorld()->LineTraceSingleByChannel(Hit,Eye,Center,ECC_Visibility,Q)&&FVector::Dist(Hit.ImpactPoint,Center)>Radius*1.06)continue;
  const FVector Local=Pose.InverseTransformVectorNoScale(Eye-Center);
  const int Axis=H.Z>H.X&&H.Z>H.Y?2:H.Y>H.X?1:0;
  auto Point=[&](const TArray<double>& B,int I){
   double X=B[I],Y=B[I+1],Z=B[I+2];
   return H*(Axis==2?FVector(Y,Z,X):Axis==1?FVector(Y,X,Z):FVector(X,Y,Z));
  };
  const double Phase=Clock*V[8]+V[9]*.317;
  for(const auto& B:Pilot->BloodPaths){
   const int Type=int(B[8]);
   if((Dist>Radius*33&&B[6]<.8)||(Type==1&&Dist>Radius*12))break;
   const FVector A=Point(B,0),End=Point(B,3),Mid=(A+End)*.5;
   if((Mid/(H*H)).Dot(Local-Mid)<0)continue;
   const FVector P=Center+Pose.TransformVectorNoScale(A),D=Center+Pose.TransformVectorNoScale(End);
   if((P-Eye).Dot(Aim)<3||(D-Eye).Dot(Aim)<3)continue;
   const FVector U=Project(P),W=Project(D);
   const double Wave=.5+.5*FMath::Cos(2.*UE_PI*(Phase-B[7]));
   const double Beat=Wave*Wave*Wave*Wave;
   const float Size=float(FMath::Clamp(Focal*FMath::Min(2.6,Radius*.021)*B[6]*(1.+.58*Beat)/FMath::Max(3.,Dist),Type==1?.38:.68,4.));
   const float Alpha=float((.49+.5*Beat)*FMath::Min(1.,(17000.-Dist)/4000.)*FMath::Min(1.,B[6]*1.6));
   auto Tint=Type==4?FLinearColor(1,.005f,.012f):Type==2?FLinearColor(.39f,.025f,1):FLinearColor(1,.15f,.46f);
   Tint.A=.19f*Alpha;
   if(Type!=1)DrawLine(U.X,U.Y,W.X,W.Y,Tint,Size*4.5f);
   Tint.A=Alpha;
   DrawLine(U.X,U.Y,W.X,W.Y,Tint,Size*1.6f);
  }
 }
}
