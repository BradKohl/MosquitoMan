#include "FlightMode.h"
#include "HAL/FileManager.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

void AMosquitoPawn::ReadHabitat(){
 TArray<FString> Rows;
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectContentDir()/TEXT("Yard/ecology.csv")));
 FoodWeb=FWildHabitat();
 if(Rows.Num()!=Wildlife.Num())return;
 TMap<int,int> Ids;
 for(int I=0;I<Rows.Num();I++){
  TArray<FString> D;Rows[I].ParseIntoArray(D,TEXT(","),false);
  auto& A=Wildlife[I];
  if(D.Num()!=8||FCString::Atoi(*D[0])!=A.Id)return;
  auto& S=FoodWeb.animals.AddDefaulted_GetRef();
  S.id=A.Id;S.count=A.Count;S.seed=FMath::RandRange(1,1000000);S.sense=A.Radius*.001;S.kind=D[1];
  S.group=FCString::Atoi(*D[2]);S.diet=FCString::Atoi(*D[3]);
  S.range=FCString::Atod(*D[4]);S.speed=FCString::Atod(*D[5]);
  S.reach=FCString::Atod(*D[6]);S.height=FCString::Atod(*D[7]);
  if(S.kind=="dolphin")for(int J=0;J<A.Count;J++)Motion[A.Id+J].Dive=true;
  FoodWeb.Profile(S);S.eye=A.Local*.001;
  for(const auto& C:Subjects)if(C.Track==A.Id){
   S.eye=C.Eye*.001;
   if(!(C.Nose-C.Eye).GetSafeNormal2D().IsNearlyZero())S.axis=(C.Nose-C.Eye).GetSafeNormal2D();
   break;
  }
  S.link.Init(0.,Rows.Num());Ids.Add(A.Id,I);
 }
 FoodWeb.n=Rows.Num();
 Rows.Reset();
 FFileHelper::LoadFileToStringArray(Rows,*(FPaths::ProjectSavedDir()/TEXT("Habitat.txt")));
 if(!Rows.Num()||Rows[0]!=TEXT("Habitat-1"))return;
 for(auto& Row:Rows){
  TArray<FString> D;Row.ParseIntoArray(D,TEXT(","),false);
  if(D.Num()!=4||!D[2].IsNumeric()||!D[3].IsNumeric())continue;
  auto* I=Ids.Find(FCString::Atoi(*D[0]));if(!I)continue;
  auto& S=FoodWeb.animals[*I];if(S.kind!=D[1])continue;
  int To=FCString::Atoi(*D[2]);double Value=FCString::Atod(*D[3]);
  if(!FMath::IsFinite(Value)||FMath::Abs(Value)>4)continue;
  if(!To)S.fear=FMath::Clamp(Value,0.,1.);
  else if(auto* J=Ids.Find(To))S.link[*J]=Value;
 }
}
void AMosquitoPawn::SaveHabitat(){
 if(!FoodWeb.n)return;
 FString Out=TEXT("Habitat-1\n");
 for(const auto& A:FoodWeb.animals){
  Out+=FString::Printf(TEXT("%d,%s,0,%.5f\n"),A.id,*A.kind,A.fear);
  for(int J=0;J<FoodWeb.n;J++)if(A.link[J]!=0)
   Out+=FString::Printf(TEXT("%d,%s,%d,%.5f\n"),A.id,*A.kind,FoodWeb.animals[J].id,A.link[J]);
 }
 FString Path=FPaths::ProjectSavedDir()/TEXT("Habitat.txt"),Temp=Path+TEXT(".tmp");
 if(!FFileHelper::SaveStringToFile(Out,*Temp,FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM)||!IFileManager::Get().Move(*Path,*Temp,true))
  UE_LOG(LogTemp,Warning,TEXT("Could not save habitat memory"));
}
void AMosquitoPawn::HabitatTick(){
 const double T=FlightClock;
 FWeatherModel Zones[3];Zones[0].rainFrequency=Options.RainFrequency;
 for(int K=0;K<3;K++)Zones[K].Update(T,HourOffset,0,-150*K,false);
 for(int I=0;I<FoodWeb.n;I++){
  const auto& A=Wildlife[I];auto& S=FoodWeb.animals[I];
  S.p=A.Point*.001+S.shift+S.journey;S.facing=Motion[A.Id].At(T).TransformVectorNoScale(S.axis);S.occupied=false;
  const auto& Zone=Zones[S.p.Y< -238?2:S.p.Y< -94?1:0];
  FoodWeb.Conditions(S,Zone.daylight,Zone.front,T);
  for(int J=0;J<A.Count;J++)Motion[A.Id+J].Paused=(S.retreat||S.returning)&&S.kind!="skink";
  if(Ride.IsValid())for(int J=0;J<A.Count;J++)if(Motion[A.Id+J].Node.Get()==Ride.Get())S.occupied=true;
 }
 FoodWeb.Advance(T,GetActorLocation()*.001);
 for(int I=0;I<FoodWeb.n;I++){
  auto& A=Wildlife[I];auto& S=FoodWeb.animals[I];
  const FVector Offset=T<S.hide?FVector(0,0,-400000):(S.shift+S.journey)*1000.;
  for(int J=0;J<A.Count;J++)Motion[A.Id+J].Gesture=FTransform(Offset);
  if(T<S.hide||S.retreat||S.returning){A.Start=-100;continue;}
  if(S.mood!=A.PreviousMood&&S.mood>=1&&S.mood<=3)A.Begin(T,S.mood==1?1:2,S.motion.GetSafeNormal());
  A.PreviousMood=S.mood;
 }
 if(T>=HabitatSaveTime){SaveHabitat();HabitatSaveTime=T+30;}
 if(FoodWeb.lastCatch>SeenHunt){
  SeenHunt=FoodWeb.lastCatch;const auto& Hunter=FoodWeb.animals[FoodWeb.lastHunter];
  if(HeatVision&&NoteTime<=0&&FVector::Dist(Hunter.p,GetActorLocation()*.001)<7){
   Note=TEXT("SNAP!   /   ")+Hunter.kind+TEXT(" caught dinner");NoteTime=1.6f;
  }
 }
}
