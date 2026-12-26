#include "FlightMode.h"
#include "Sockets.h"
#include "SocketSubsystem.h"
#include "IPAddress.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "GameFramework/PlayerController.h"
#include "Components/InstancedStaticMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "DrawDebugHelpers.h"

// Same float32 packet layout as FlightTest/Multiplayer.cs. No remote gameplay commands.
struct FSwarmLink {
 static constexpr float Magic=736041;
 ISocketSubsystem* System=ISocketSubsystem::Get(PLATFORM_SOCKETSUBSYSTEM);
 FSocket* Wire=nullptr;
 TSharedPtr<FInternetAddr> Server,Clients[4];
 double Seen[4]={},Last=-10,Now=0,Sent=-2,PoseSent=-2,NetworkTime=0;
 float Serial[4]={},State[72]={},Packet[325]={},Out[320]={};
 FVector Shown[4]={};
 float Token=FMath::RandRange(1,16000000),Sequence=0,Session=0;
 int Slot=-1;
 bool Host=false;
 FString Status=TEXT("Connecting");
 struct FTracked {FTransform Pose;double Stamp;float Version;};
 TMap<int,FTracked> Tracks;
 TWeakObjectPtr<UInstancedStaticMeshComponent> Models[4][3];
 ~FSwarmLink(){if(Wire){Wire->Close();System->DestroySocket(Wire);}}
 static bool PrivateIP(const FInternetAddr& Addr){
  uint32 IP=0;Addr.GetIp(IP);
  return IP>>24==127||IP>>24==10||IP>>16==0xc0a8||IP>>20==0xac1||IP>>16==0xa9fe;
 }
 bool Start(const FString& Address){
  if(!System)return false;
  Host=Address==TEXT("host");
  auto Local=System->CreateInternetAddr(FNetworkProtocolTypes::IPv4);
  Local->SetAnyAddress();Local->SetPort(Host?47836:0);
  if(!Host){
   bool Valid=false;Server=System->CreateInternetAddr(FNetworkProtocolTypes::IPv4);
   Server->SetIp(*Address,Valid);Server->SetPort(47836);
   if(!Valid||!PrivateIP(*Server))return false;
  }
  Wire=System->CreateSocket(NAME_DGram,TEXT("MosquitoMan LAN"),FNetworkProtocolTypes::IPv4);
  if(!Wire||!Wire->Bind(*Local)||!Wire->SetNonBlocking(true))return false;
  int Actual=0;Wire->SetReceiveBufferSize(512*1024,Actual);
  if(Host){Slot=0;Session=Token;Status=TEXT("Hosting");}
  return true;
 }
 FVector At(int I)const{const int K=9+16*I;return FVector(State[K],State[K+1],State[K+2])*1000.;}
 void Send(float* Data,int N,const FInternetAddr& To){
  int Written=0;Wire->SendTo(reinterpret_cast<uint8*>(Data),4*N,Written,To);
 }
 void Write(AMosquitoPawn& G,APlayerController& PC,float* A){
  FVector P=G.GetActorLocation()*.001,U=G.Flying||G.Falling?FVector::UpVector:G.Surface;
  FVector H=FVector::VectorPlaneProject(PC.GetControlRotation().Vector(),U).GetSafeNormal();
  if(H.IsNearlyZero())H=FVector::CrossProduct(PC.GetControlRotation().RotateVector(FVector::RightVector),U).GetSafeNormal();
  A[0]=Token;
  for(int K=0;K<3;K++){A[1+K]=P[K];A[4+K]=H[K];A[7+K]=U[K];}
  A[10]=G.BodyScale;A[11]=G.Choosing?3:G.Flying?1:G.Feeding?2:0;A[12]=G.SimRate();A[13]=G.Probe;
 }
 bool Pilot(int K)const{
  return Packet[K]>=1&&Packet[K+10]>=.1f&&Packet[K+10]<=2&&Packet[K+11]>=0&&Packet[K+11]<=3&&Packet[K+12]>=.15f&&Packet[K+12]<=1&&Packet[K+13]>=0&&Packet[K+13]<=1.01f;
 }
 void Accept(const TSharedRef<FInternetAddr>& From,int N){
  if(N!=24||Packet[1]!=1||!Pilot(8))return;
  int I=-1;
  for(int J=1;J<4;J++){
   if(Clients[J]&&*Clients[J]==*From){I=J;break;}
   if(!Clients[J]&&I<0)I=J;
  }
  if(I<0){Out[0]=Magic;Out[1]=3;Out[2]=Packet[8];Send(Out,8,*From);return;}
  int K=8+16*I;
  if(Clients[I]&&State[K]==Packet[8]&&Packet[2]<=Serial[I])return;
  bool Fresh=!Clients[I];
  Clients[I]=From;Seen[I]=Now;Serial[I]=Packet[2];FMemory::Memcpy(State+K,Packet+8,64);
  if(Fresh)Shown[I]=At(I);
 }
 void Receive(AMosquitoPawn& G,int N){
  float* A=Packet;
  if(N==8&&A[1]==3&&A[2]==Token){Status=TEXT("Room full");return;}
  if(A[1]==4&&Slot>=0&&A[7]==Session&&(N-8)%7==0){
   for(int K=8;K+6<N;K+=7){
    int Id=int(A[K]);if(Id<1||!G.Motion.IsValidIndex(Id))continue;
    auto* Old=Tracks.Find(Id);if(Old&&Old->Version>=A[2])continue;
    FQuat Q=FQuat(FVector::UpVector,A[K+4])*FQuat(FVector::RightVector,A[K+5])*FQuat(FVector::ForwardVector,A[K+6]);
    Tracks.Add(Id,FTracked{FTransform(Q,FVector(A[K+1],A[K+2],A[K+3])*1000.),Now,A[2]});
   }
   return;
  }
  if(N!=72||A[1]!=2||A[3]<1||A[3]>3||A[3]!=int(A[3])||A[8+16*int(A[3])]!=Token||A[4]<0||A[6]<0||A[6]>100)return;
  if(Session==A[7]&&A[2]<=Serial[0])return;
  for(int K=8;K<72;K+=16)if(A[K]&&!Pilot(K))return;
  if(Session!=A[7]){Session=A[7];Tracks.Reset();}
  bool Fresh=Slot<0;Slot=int(A[3]);Serial[0]=A[2];Last=Now;Status=TEXT("Connected");
  for(int I=0;I<4;I++)if(State[8+16*I]!=A[8+16*I]){
   int K=9+16*I;Shown[I]=FVector(A[K],A[K+1],A[K+2])*1000.;
  }
  FMemory::Memcpy(State,A,sizeof(State));NetworkTime=A[4];
  if(Fresh){G.SetActorLocation(At(0)+FVector(0,105*Slot,40));G.VelocityMM=FVector::ZeroVector;G.Flying=true;G.Falling=false;G.Continuous=false;G.FlightClock=NetworkTime;}
  G.HourOffset=A[5];G.Weather.rainFrequency=A[6];
 }
 void SendWildlife(AMosquitoPawn& G){
  if(Now-PoseSent<.066)return;
  PoseSent=Now;FMemory::Memcpy(Out,State,32);Out[1]=4;
  for(int I=1;I<4;I++)if(Clients[I]){
   int K=8;FVector Observer=At(I)*.001;
   for(const auto& A:G.FoodWeb.animals){
    if(FVector::DistSquared(A.p,Observer)>324||A.count>40)continue;
    if(K+7*A.count>302){Send(Out,K,*Clients[I]);K=8;}
    for(int J=A.id;J<A.id+A.count&&G.Motion.IsValidIndex(J);J++){
     auto* Node=G.Motion[J].Node.Get();if(!Node)continue;
     const FTransform& T=Node->GetRelativeTransform();
     FVector D=T.GetLocation()*.001;FRotator R=T.Rotator();
     Out[K++]=J;Out[K++]=D.X;Out[K++]=D.Y;Out[K++]=D.Z;
     Out[K++]=FMath::DegreesToRadians(R.Yaw);Out[K++]=FMath::DegreesToRadians(-R.Pitch);Out[K++]=FMath::DegreesToRadians(-R.Roll);
    }
   }
   if(K>8)Send(Out,K,*Clients[I]);
  }
 }
 void Pump(AMosquitoPawn& G,APlayerController& PC,float Dt){
  Now=FPlatformTime::Seconds();
  if(Host)for(int I=1;I<4;I++)if(Clients[I]&&Now-Seen[I]>5){Clients[I].Reset();State[8+16*I]=0;Serial[I]=0;}
  for(int J=0;J<96;J++){
   int Len=0;auto From=System->CreateInternetAddr(FNetworkProtocolTypes::IPv4);
   if(!Wire->RecvFrom(reinterpret_cast<uint8*>(Packet),sizeof(Packet),Len,*From))break;
   if(Len<32||Len%4||!PrivateIP(*From)||(!Host&&!(*Server==*From)))continue;
   bool Good=Packet[0]==Magic;
   for(int K=0;K<Len/4&&Good;K++)Good=FMath::Abs(Packet[K])<20000000;
   if(!Good)continue;
   if(Host)Accept(From,Len/4);else Receive(G,Len/4);
  }
  if(!Host&&Slot>=0&&Now-Last>5){Slot=-1;Status=TEXT("Reconnecting");}
  int Count=0;
  for(int I=0;I<4;I++)if(State[8+16*I]){
   ++Count;FVector D=At(I)-Shown[I];Shown[I]+=D*(D.Size()>5000?1.:1.-FMath::Exp(-Dt*36.));
  }
  G.Shared=Slot>=0;
  G.RoomLabel=G.Shared?FString::Printf(TEXT("%s   P%d   %d/4"),*Status,Slot+1,Count):Status;
  if(Now-Sent<(G.Shared?1./30:.45))return;
  Sent=Now;++Sequence;
  if(!Host){Out[0]=Magic;Out[1]=1;Out[2]=Sequence;Write(G,PC,Out+8);Send(Out,24,*Server);return;}
  State[0]=Magic;State[1]=2;State[2]=Sequence;State[4]=G.FlightClock;State[5]=G.HourOffset;State[6]=G.Weather.rainFrequency;State[7]=Session;
  Write(G,PC,State+8);
  for(int I=1;I<4;I++)if(Clients[I]){State[3]=I;Send(State,72,*Clients[I]);}
  if(Count>1)SendWildlife(G);
 }
 void Show(AMosquitoPawn& G){
  const FColor Tints[]={FColor(122,255,186),FColor(116,216,255),FColor(255,189,87),FColor(243,157,255)};
  for(int I=0;I<4;I++){
   const int K=8+16*I;
   const FVector P=Shown[I];const double D=FVector::Dist(P,G.GetActorLocation());
   const bool Visible=G.Shared&&I!=Slot&&State[K]&&State[K+11]!=3&&D<100000;
   for(auto& Part:Models[I])if(Part.IsValid())Part->SetVisibility(Visible&&D<4000);
   if(!Visible)continue;
   FVector H=FVector(State[K+4],State[K+5],State[K+6]).GetSafeNormal(),U=FVector(State[K+7],State[K+8],State[K+9]).GetSafeNormal();
   if(FVector::CrossProduct(H,U).Size()<.9)continue;
   DrawDebugPoint(G.GetWorld(),P+FVector(0,0,21+6*D*.001),6,Tints[I]);
   if(State[K+12]<1)DrawDebugLine(G.GetWorld(),P,P-H*48,State[K+12]<.2f?FColor::Yellow:FColor::Cyan,false,-1.f,0,2.f);
   if(D>=4000)continue;
   FQuat Base=FRotationMatrix::MakeFromXZ(H,U).ToQuat();
   for(int J=0;J<3;J++){
    auto* Mesh=Models[I][J].Get();
    if(!Mesh){
     Mesh=NewObject<UInstancedStaticMeshComponent>(&G);
     Mesh->SetCollisionEnabled(ECollisionEnabled::NoCollision);Mesh->SetCanEverAffectNavigation(false);
     Mesh->SetStaticMesh(LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Sphere.Sphere")));
     Mesh->RegisterComponent();Models[I][J]=Mesh;
     if(auto* Mat=Mesh->CreateDynamicMaterialInstance(0))Mat->SetVectorParameterValue(TEXT("Color"),FLinearColor::FromSRGBColor(Tints[I])*(J?.85f:.25f));
     for(auto& A:G.PortraitParts)if((A.Group==-1?1:A.Group==1?2:0)==J)
      Mesh->AddInstance(FTransform(A.Axis,A.Center,A.Radii*.02));
    }
    float Flap=(J==1?-1.f:J==2?1.f:0.f)*(State[K+11]==1?14+23*FMath::Sin(68*Now+I):5);
    Mesh->SetWorldTransform(FTransform(Base*FQuat(FVector::ForwardVector,FMath::DegreesToRadians(Flap)),P+U*(J?2.:0.),FVector(State[K+10])));
   }
  }
 }
};
void AMosquitoPawn::ConnectSwarm(){
 FString Address;
 if(!FParse::Value(FCommandLine::Get(),TEXT("SwarmLAN="),Address))return;
 Room=MakeShared<FSwarmLink>();
 if(!Room->Start(Address)){Room.Reset();RoomLabel=TEXT("LAN unavailable / check address or port");return;}
 RoomHost=Room->Host;
}
void AMosquitoPawn::RoomTick(float Dt,APlayerController* PC){
 if(!Room)return;
 Room->Pump(*this,*PC,Dt);Room->Show(*this);
 if(Shared&&(Choosing||SettingsOpen||PanelMode)){
  const double Step=RoomWorldStep(Dt);FlightClock+=Step;PeopleTick(Step);AnimateForest();WeatherTick();
 }
}
double AMosquitoPawn::RoomWorldStep(float Dt)const{
 if(!Shared)return Dt*SimRate();
 if(RoomHost)return Dt;
 const double Error=Room->NetworkTime+(Room->Now-Room->Last)-FlightClock;
 return FMath::Abs(Error)>.4?Dt+Error:Dt*(1.+FMath::Clamp(Error*2.,-.15,.15));
}
FTransform AMosquitoPawn::SharedPose(int Id,const FTransform& Local)const{
 if(Shared&&!RoomHost){
  auto* P=Room->Tracks.Find(Id);
  if(P&&Room->Now-P->Stamp<.32)return P->Pose;
 }
 return Local;
}
