#include "Frontier.h"
#include "FlightMode.h"
#include "Engine/Canvas.h"
#include "Camera/CameraComponent.h"
#include "Engine/World.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"

static FString DiscoveryFile(){return FPaths::ProjectSavedDir()/TEXT("Discoveries.txt");}
static void SaveDiscovery(const TCHAR* Prefix,int Id){
 if(!FFileHelper::SaveStringToFile(FString::Printf(TEXT("%s%d\n"),Prefix,Id),*DiscoveryFile(),FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM,&IFileManager::Get(),FILEWRITE_Append))
  UE_LOG(LogTemp,Warning,TEXT("Unable to save discovery %s%d"),Prefix,Id);
}
void AMosquitoPawn::CourseTick(float Dt){
 const FVector P=GetActorLocation();
 Party=FMath::Max(0.,Party-Dt);
 if(Courses.IsEmpty())return;
 const bool Jumped=!Continuous||(P-PreviousFlight).Size()>5000;
 if(Jumped||(NextGate>0&&(P-Courses[CourseId].Gates[NextGate].Center).Size()>36000))NextGate=0;
 if(!NextGate)for(int I=0;I<Courses.Num();I++){
  if((P-Courses[I].Gates[0].Center).SizeSquared()<(P-Courses[CourseId].Gates[0].Center).SizeSquared())CourseId=I;
 }
 if(Jumped)return;
 auto& Active=Courses[CourseId];const auto& Course=Active.Gates;
 if(NextGate>0)RaceTime+=Dt;
 if(!Flying)return;
 if(NextGate>0&&Course[0].Passed(PreviousFlight,P))NextGate=0;
 if(!Course[NextGate].Passed(PreviousFlight,P))return;
 if(NextGate++==0)RaceTime=0;
 if(!MasterMute&&NextGate<=17){
  const int Voice=BellSlot;BellSlot=(BellSlot+1)%4;
  BellFrame[Voice]=((NextGate-1)*16/(Course.Num()-1))*24000;BellLeft[Voice]=24000;
 }
 if(NextGate==Course.Num()){
  const bool Unlock=!Active.Won;
  if(Unlock){Active.Won=true;SaveDiscovery(TEXT("C"),CourseId+1);}
  const int Ms=FMath::Max(1,FMath::RoundToInt(RaceTime*1000));
  const bool Record=!Active.BestMs||Ms<Active.BestMs;
  if(Record){
   Active.BestMs=Ms;
   SaveDiscovery(*FString::Printf(TEXT("T%d,"),CourseId+1),Ms);
  }
  Party=3.4;FinishName=Active.Name;
  FinishResult=Record?FString::Printf(TEXT("NEW BEST    %.3f s"),RaceTime):FString::Printf(TEXT("TIME    %.3f s     BEST    %.3f s"),RaceTime,Active.BestMs*.001);
  Note=FString::Printf(TEXT("%s%s%s   %.2f s  /  Best %.2f s"),Unlock?TEXT("Star ahead!  "):TEXT(""),*Active.Name,Record?TEXT(" record!"):TEXT(""),RaceTime,Active.BestMs*.001);
  NoteTime=5;NextGate=0;
 }else{
  Note=FString::Printf(TEXT("%s   %d / %d   %.2f s"),*Active.Name,NextGate,Course.Num(),RaceTime);
  if(Active.BestMs)Note+=FString::Printf(TEXT("  /  Best %.2f s"),Active.BestMs*.001);
  NoteTime=2;
 }
}
void AMosquitoPawn::ReadGold(){
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/courses.csv")));
 for(const FString& Row:Rows){
  TArray<FString> C;if(Row.ParseIntoArray(C,TEXT(","))!=9)continue;
  const int Id=FCString::Atoi(*C[0]);
  if(Id==Courses.Num()+1)Courses.AddDefaulted_GetRef().Name=C[1];
  if(!Courses.IsValidIndex(Id-1))continue;
  auto V=[&](int I){return FVector(FCString::Atod(*C[I]),FCString::Atod(*C[I+1]),FCString::Atod(*C[I+2]));};
  Courses[Id-1].Gates.Add(FSkyGate{FCString::Atod(*C[2])*1000.,V(3)*1000.,V(6).GetSafeNormal()});
 }
 Rows.Reset();
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/gold.csv")));
 for(const FString& Row:Rows){
  TArray<FString> C;
  if(Row.ParseIntoArray(C,TEXT(","))<5)continue;
  FGoldPickup G;
  G.Id=FCString::Atoi(*C[0]);G.Track=FCString::Atoi(*C[1]);
  if(G.Id<1||G.Id>50+Courses.Num())continue;
  G.Anchor=1000.*FVector(FCString::Atod(*C[2]),FCString::Atod(*C[3]),FCString::Atod(*C[4]));
  Gold.Add(G);
 }
 Rows.Reset();FFileHelper::LoadFileToStringArray(Rows,*DiscoveryFile());
 for(const FString& Row:Rows){
  const int Id=FCString::Atoi(*Row.Mid(1));
  if(Row.StartsWith(TEXT("S"))&&Id>=1&&Id<=Gold.Num()){
   FoundGold.Add(Id);if(Id>50)Courses[Id-51].Won=true;
  }
  if(Courses.IsValidIndex(Id-1)){
   auto& R=Courses[Id-1];
   if(Row.StartsWith(TEXT("C")))R.Won=true;
   if(Row.StartsWith(TEXT("T"))){
    FString Key,Value;
    if(Row.Split(TEXT(","),&Key,&Value)){
     const int Ms=FCString::Atoi(*Value);
     if(Ms>0&&(!R.BestMs||Ms<R.BestMs))R.BestMs=Ms;
    }
   }
  }
  if(Row.StartsWith(TEXT("B"))&&Id>=5&&Id<=13)Visited.Add(Id);
 }
}
int AMosquitoPawn::CurrentBiome()const{
 const FVector P=GetActorLocation()/1000.;
 const double X=P.X,Y=P.Y;
 if(X< -152&&FMath::Abs(Y)<62)return 13;
 return Y< -238?10:Y< -94?9:Y>87?7:X< -89&&Y> -61&&Y<54?12:
  X>78||(X>42&&X<68&&FMath::Abs(Y)<16)?11:
  (X>=-76&&X<=46&&FMath::Abs(Y-52)<7)||(FMath::Abs(X-44)<7&&Y>=48)?8:
  FMath::Abs(X)>32||Y< -32?6:5;
}
FVector AMosquitoPawn::StarAt(const FGoldPickup& G)const{
 if(!G.Track||!Motion.IsValidIndex(G.Track))return G.Anchor;
 const auto& T=Motion[G.Track];
 return (T.Rig?T.Animated:T.At(FlightClock)).TransformPosition(G.Anchor);
}
void AMosquitoPawn::Discover(float Dt){
 StarTime=FMath::Max(0.f,StarTime-Dt);ArrivalTime=FMath::Max(0.f,ArrivalTime-Dt);
 const int Region=CurrentBiome();
 if(LastBiome!=Region){LastBiome=Region;BiomeAge=ArrivalTime=0;}
 BiomeAge+=Dt;
 if(Frontier::Outside(GetActorLocation().X*.001,GetActorLocation().Y*.001)==0&&BiomeAge>.22&&StarTime<=0&&!Visited.Contains(Region)){
  Visited.Add(Region);SaveDiscovery(TEXT("B"),Region);ArrivalTime=3.25f;ArrivalFrame=0;
 }
 const FVector P=GetActorLocation();
 CourseTick(Dt);
 for(auto& G:Gold){
  if(LockedStar(G.Id)||FoundGold.Contains(G.Id))continue;
  const FVector Here=StarAt(G),End=P-Here;
  const FVector Start=Continuous&&(P-PreviousFlight).Size()<5000&&(Here-G.Last).Size()<5000?PreviousFlight-G.Last:End;
  G.Last=Here;
  if(FMath::PointDistToSegment(FVector::ZeroVector,Start,End)>119+(12+26)*BodyScale)continue;
  FoundGold.Add(G.Id);SaveDiscovery(TEXT("S"),G.Id);StarTime=4.6f;ArrivalTime=0;
 }
 Continuous=true;PreviousFlight=P;
}
void AFlightHUD::DrawGold(AMosquitoPawn* M){
 const float W=Canvas->SizeX,H=Canvas->SizeY,T=M->FlightClock;
 const FLinearColor Sun(1,.67f,.07f);
 const FVector Eye=M->EyeCamera->GetComponentLocation();
 if(M->Courses.IsValidIndex(M->CourseId)){
 const auto& Gates=M->Courses[M->CourseId].Gates;
 for(int I=M->NextGate;I<FMath::Min(M->NextGate+4,Gates.Num());++I){
  const auto& G=Gates[I];const FVector D=G.Center-Eye;
  const FVector Facing=M->EyeCamera->GetForwardVector();
  if(D.Size()>29000||D.Dot(Facing)<-G.Radius)continue;
  if(GetWorld()->LineTraceTestByChannel(Eye,G.Center,ECC_Visibility,FCollisionQueryParams(SCENE_QUERY_STAT(GateSight),false,M)))continue;
  const FVector Right=FVector::UpVector.Cross(G.Axis).GetSafeNormal(),Top=G.Axis.Cross(Right);
  const bool Active=I==M->NextGate;
  const float Width=FMath::Clamp(float(22*W/(FMath::Max(120.,D.Size())*FMath::Tan(M->EyeCamera->FieldOfView*PI/360))),1.f,H*.07f);
  FVector Last=FVector::ZeroVector;bool Valid=false;
  for(int J=0;J<=48;J++){
   const double A=J*PI/24+T;
   const FVector At=G.Center+(Right*FMath::Cos(A)+Top*FMath::Sin(A))*G.Radius;
   if((At-Eye).Dot(Facing)<20){Valid=false;continue;}
   const FVector Q=Project(At);
   if(Valid){
    DrawLine(Last.X,Last.Y,Q.X,Q.Y,FLinearColor(1,.54f,.01f,Active?.24f:.08f),Width*4);
    DrawLine(Last.X,Last.Y,Q.X,Q.Y,FLinearColor(1,.56f,.01f,Active?1.f:.52f),Width);
    if(Active)DrawLine(Last.X,Last.Y,Q.X,Q.Y,FLinearColor(1,.96f,.64f),Width*(J%8==0?1.4f:.38f));
   }
   Last=Q;Valid=true;
  }
 }
 }
 for(const auto& G:M->Gold){
  if(M->LockedStar(G.Id)||M->FoundGold.Contains(G.Id))continue;
  const FVector P=M->StarAt(G),D=P-Eye;
  const double Depth=D.Dot(M->EyeCamera->GetForwardVector());
  if(Depth<=0||D.Size()>14000)continue;
  FHitResult Hit;
  if(GetWorld()->LineTraceSingleByChannel(Hit,Eye,P,ECC_Visibility,FCollisionQueryParams(SCENE_QUERY_STAT(GoldSight),false,M))&&Hit.Distance+45<D.Size())continue;
  const FVector Q=Project(P);
  const float R=FMath::Clamp(float(55*W/(Depth*FMath::Tan(FMath::DegreesToRadians(M->EyeCamera->FieldOfView*.5f)))),4.f,H*.28f);
  FVector2D Prev=FVector2D::ZeroVector;
  for(int I=0;I<=10;I++){
   const float A=I*PI/5-.5f*PI+.18f*FMath::Sin(T*3),L=I%2?R*.44f:R;
   const FVector2D V(Q.X+L*FMath::Cos(A),Q.Y+L*FMath::Sin(A));
   if(I){
    DrawLine(Prev.X,Prev.Y,V.X,V.Y,Sun,2+R*.07f);
    for(int J=0;J<8;J++){
     FVector2D U=Prev+(V-Prev)*(J/8.);
     DrawLine(Q.X,Q.Y,U.X,U.Y,J<4?Sun:FLinearColor(1,.9f,.45f),1+R*.09f);
    }
   }
   Prev=V;
  }
 }
 if(M->Party>0){
  const double Time=3.4-M->Party;
  const float Unit=FMath::Min(W/1280,H/720);
  for(int J=0;J<9;J++){
   const double Age=Time-J*.24;if(Age<0||Age>1.18)continue;
   const double X=W*((J%2?.83:.17)+.1*FMath::Sin(J*17.1)),Y=H*(.26+.17*FMath::Sin(J*8.4)+Age*Age*.135);
   for(int K=0;K<34;K++){
    const double A=K*PI/17+J,R=H*(.17+.055*FMath::Cos(J*4.1))*(1+.18*FMath::Sin(42.*K));
    const FVector2D Dir(FMath::Cos(A),FMath::Sin(A));
    const FVector2D P=FVector2D(X,Y)+Dir*(R*(1-FMath::Exp(-3*Age))),Q=P-Dir*(R*.13*(1-Age*.65));
    FLinearColor Ink=K%3?FLinearColor::MakeFromHSV8(uint8(J*83+K%2*18),176,255):Sun;
    Ink.A=FMath::Min(1.f,float((1.18-Age)*1.6));
    DrawLine(P.X,P.Y,Q.X,Q.Y-H*.022*Age,Ink,3*Unit);
   }
  }
  for(int J=0;J<177;J++){
   const double Age=Time-.7*(J%17)/17.;if(Age<0)continue;
   const double Q=J*7.9+Age*(5+J%7),X=W*(.5+.56*FMath::Sin(J*71.1)+.049*FMath::Sin(Q*.31)),Y=H*(-.07+Age*(.22+.13*FMath::Cos(J*2.6))+.07*Age*Age);
   FLinearColor Ink=J%3?FLinearColor::MakeFromHSV8(uint8(J*97),174,255):Sun;
   Ink.A=FMath::Min(1.f,float(2*M->Party));
   DrawLine(X,Y,X+12*Unit*FMath::Cos(Q),Y+12*Unit*FMath::Sin(Q),Ink,Unit*(1+4*FMath::Abs(FMath::Cos(Q*1.8))));
  }
 }
 const int Count=M->FoundGold.Num();
 if(Count)DrawText(FString::Printf(TEXT("*  %d / %d"),Count,M->Gold.Num()),Sun,W-235,16,nullptr,1.55f);
 if(M->StarTime>2.45f){
  const float U=(4.6f-M->StarTime)/2.15f;
  for(int J=0;J<32;J++){
   FVector2D Prev=FVector2D::ZeroVector;
   for(int I=0;I<=28;I++){
    const float R=.16f+I*.022f,A=J*PI/16+U*5+R*1.4f*FMath::Sin(7*U+R*4);
    const FVector2D V(W*(.5+R*FMath::Cos(A)),H*(.5+R*FMath::Sin(A)));
    FLinearColor Ink=FLinearColor::MakeFromHSV8(uint8((J*8+I*3+int(U*255))%256),203,255);
    Ink.A=.48f*FMath::Sin(PI*U);
    if(I)DrawLine(Prev.X,Prev.Y,V.X,V.Y,Ink,R*H*.095f);
    Prev=V;
   }
  }
  return;
 }
 const bool Found=M->StarTime>0;
 const bool Finish=!Found&&M->Party>0;
 const float Left=Found?M->StarTime:Finish?M->Party:M->ArrivalTime;
 if(Left<=0)return;
 static const TCHAR* Names[]={TEXT("MEADOW"),TEXT("WOODLAND"),TEXT("SUNLIT COAST"),TEXT("RIVERLANDS"),TEXT("FROST PEAKS"),TEXT("AMBER DESERT"),TEXT("EASTBOROUGH"),TEXT("CYPRESS FEN"),TEXT("EVERGLADES")};
 const float BaseY=H*(Finish?.225f:.32f);
 const float Fade=Finish?FMath::Min(1.f,Left*2.8f):FMath::Clamp(3.1f*FMath::Min(Left,(Found?2.45f:3.25f)-Left),0.f,1.f);
 const float S=FMath::Min(W/1280,H/720);
 DrawRect(FLinearColor(.005f,.015f,.025f,.6f*Fade),W*.5f-300*S,BaseY-60*S,600*S,120*S);
 auto Label=[&](FString Msg,float Y,float Size,FLinearColor Ink){
  float A,B;GetTextSize(Msg,A,B,nullptr,Size*S);Ink.A=Fade;
  DrawText(Msg,Ink,(W-A)*.5f,BaseY+Y*S-B*.5f,nullptr,Size*S);
 };
 if(Finish){Label(M->FinishName,-13,3.3f,Sun);Label(M->FinishResult,34,1.6f,FLinearColor::White);return;}
 Label(Found?FString::Printf(TEXT("%d / %d"),Count,M->Gold.Num()):FString(Names[M->LastBiome-5]),-13,4,Sun);
 Label(Found?(Count==M->Gold.Num()?TEXT("ALL GOLDEN STARS FOUND"):TEXT("GOLDEN STARS FOUND")):TEXT("NEW BIOME"),34,1.6f,FLinearColor::White);
}
