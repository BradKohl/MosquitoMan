#include "FlightOptions.h"
#include "FlightMode.h"
#include "FlightTuning.h"
#include "Engine/Engine.h"
#include "Engine/Canvas.h"
#include "GameFramework/PlayerController.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"
#include "HAL/PlatformMisc.h"
#include "HAL/IConsoleManager.h"
#include "Scalability.h"

namespace {
FString PrefFile(){return FPaths::ProjectSavedDir()/TEXT("FlightPreferences.txt");}
const TCHAR* Machines[]={TEXT("Auto"),TEXT("Desktop"),TEXT("M4 Air"),TEXT("Steam Deck"),TEXT("Laptop")};
const TCHAR* Looks[]={TEXT("Performance"),TEXT("Balanced"),TEXT("Quality")};
const TCHAR* Powers[]={TEXT("Normal"),TEXT("On battery"),TEXT("Always")};
const TCHAR* Modes[]={TEXT("Off"),TEXT("Native"),TEXT("Hold LT"),TEXT("Steam mouse")};
const TCHAR* YesNo(bool V){return V?TEXT("On"):TEXT("Off");}
int32 Cycle(int32 V,int32 N,int32 D){return (V+N+D)%N;}
}
void FFlightOptions::Load(){
 FString CPU=FPlatformMisc::GetCPUBrand(),GPU=FPlatformMisc::GetPrimaryGPUBrand();
 const bool Handheld=FPlatformMisc::GetEnvironmentVariable(TEXT("SteamDeck"))==TEXT("1")||GPU.Contains(TEXT("Van Gogh"))||GPU.Contains(TEXT("VANGOGH"))||GPU.Contains(TEXT("AMD Custom GPU 0405"))||GPU.Contains(TEXT("AMD Custom GPU 0932"));
 Detected=FlightTuning::Device(Handheld,PLATFORM_MAC&&(CPU.Contains(TEXT("Apple M4"))||GPU.Contains(TEXT("Apple M4"))),PLATFORM_MAC,GPU.Contains(TEXT("Intel(R) UHD"))||GPU.Contains(TEXT("Iris"))||GPU.Contains(TEXT("Radeon(TM) Graphics")));
 TArray<FString> Data;
 FFileHelper::LoadFileToStringArray(Data,*PrefFile());
 if((Data.Num()!=14&&Data.Num()!=15&&Data.Num()!=17&&Data.Num()!=18&&Data.Num()!=19&&Data.Num()!=20)||Data[0]!=TEXT("MM1"))return;
 auto Read=[&Data](int32 I,int32 A,int32 B){return FMath::Clamp(FCString::Atoi(*Data[I]),A,B);};
 if(Data.Num()>=15)Deprivation=Read(14,0,100);
 if(Data.Num()==20)FlightSpeed=Read(19,25,200);
 if(Data.Num()>=19)RainFrequency=Read(18,0,100);
 if(Data.Num()>=18)SensorySlow=Read(17,0,50);
 if(Data.Num()>=17){WalkSpeed=Read(15,50,500);FootSpeed=Read(16,1,50);}
 Hardware=Read(1,0,4);Preset=Read(2,0,2);Power=Read(3,0,2);Mouse=Read(4,1,40);
 StickSpeed=Read(5,50,300);Bank=Read(6,0,10);Motion=Read(7,0,3);Gain=Read(8,25,300);
 Axis=Read(9,0,1);Invert=Read(10,0,1)!=0;InvertGyro=Read(11,0,1)!=0;Clean=Read(12,0,1)!=0;
 if(!Bias.InitFromString(Data[13])||Bias.ContainsNaN()||Bias.Size()>.35)Bias=FVector::ZeroVector;
}
void FFlightOptions::Save()const{
 const FString Data=FString::Printf(TEXT("MM1\n%d\n%d\n%d\n%d\n%d\n%d\n%d\n%d\n%d\n%d\n%d\n%d\n%s"),Hardware,Preset,Power,Mouse,StickSpeed,Bank,Motion,Gain,Axis,int32(Invert),int32(InvertGyro),int32(Clean),*Bias.ToString())+TEXT("\n")+FString::FromInt(Deprivation)+FString::Printf(TEXT("\n%d\n%d"),WalkSpeed,FootSpeed)+TEXT("\n")+FString::FromInt(SensorySlow)+TEXT("\n")+FString::FromInt(RainFrequency)+TEXT("\n")+FString::FromInt(FlightSpeed);
 if(!FFileHelper::SaveStringToFile(Data,*PrefFile()))UE_LOG(LogTemp,Warning,TEXT("Flight preferences could not be saved"));
}
void FFlightOptions::Apply(AMosquitoPawn& Pilot,float Dt){
 auto* PC=Cast<APlayerController>(Pilot.GetController());if(!PC||!GEngine)return;
 Poll-=Dt;
 if(!Dirty&&Poll>0)return;
 Poll=1;
 int32 W=0,H=0;PC->GetViewportSize(W,H);
 if(W<1){Dirty=true;return;}
 bool Battery=Power==1&&FPlatformMisc::IsRunningOnBattery();
 if(!Dirty&&LastWidth==W&&Battery==OnBattery)return;
 Dirty=false;LastWidth=W;OnBattery=Battery;
 const auto Plan=FlightTuning::Select(Device(),Preset,Power==2||OnBattery);
 Detail=Plan.detail;Cap=Plan.cap;Scale=FlightTuning::Scale(Plan.width,W);
 if(!Pilot.GetWorld()->IsPlayInEditor()){
  auto Levels=Scalability::GetQualityLevels();
  Levels.SetFromSingleQualityLevel(Detail);
  Levels.ResolutionQuality=Scale;
  Levels.AntiAliasingQuality=FMath::Max(2,Detail);
  Levels.TextureQuality=FMath::Max(1,Detail);
  Levels.GlobalIlluminationQuality=(Device()==FlightTuning::Desktop&&Detail==3)?2:1;
  Levels.ReflectionQuality=FMath::Min(1,Detail);
  Scalability::SetQualityLevels(Levels);
  GEngine->SetMaxFPS(float(Cap));
 }
 Pilot.UpdateMeadow(Detail);
 UE_LOG(LogTemp,Display,TEXT("Flight profile %s, %s, %.0f percent, cap %d"),Machines[Device()],Looks[Preset],Scale,Cap);
}
void FFlightOptions::Sample(APlayerController* PC,float Dt,float& Yaw,float& Pitch){
 if(Motion!=1&&Motion!=2)return;
 FVector Tilt,Rate,Gravity,Accel;
 PC->GetInputMotionState(Tilt,Rate,Gravity,Accel);
 if(Rate.ContainsNaN()||Gravity.ContainsNaN()||Accel.ContainsNaN())return;
 Signal=(!Rate.IsNearlyZero()||!Gravity.IsNearlyZero()||!Accel.IsNearlyZero())?2.f:FMath::Max(0.f,Signal-Dt);
 if(Calibrating){
  Elapsed+=Dt;
  if(Rate.Size()>.25){Status=TEXT("Movement detected. Retry.");Calibrating=false;return;}
  if(Signal>0){Sum+=Rate;++SampleCount;}
  if(Elapsed>=1.5f){
   Calibrating=false;
   if(SampleCount<10){Status=TEXT("No sensor samples");return;}
   Bias=Sum/SampleCount;Status=TEXT("Calibrated");Save();
  }
  return;
 }
 if((Rate.IsNearlyZero()&&Gravity.IsNearlyZero()&&Accel.IsNearlyZero())||Signal<=0||PC->ShouldShowMouseCursor()||(Motion==2&&PC->GetInputAnalogKeyState(EKeys::Gamepad_LeftTriggerAxis)<.35f))return;
 const float Factor=Gain*.01f;
 Yaw+=FlightTuning::Rate(Axis?Rate.Y:Rate.Z,Axis?Bias.Y:Bias.Z,Dt,Factor);
 Pitch+=FlightTuning::Rate(Rate.X,Bias.X,Dt,Factor)*(InvertGyro?-1:1);
}
void FFlightOptions::Adjust(AMosquitoPawn& P,int32 D){
 if(Tab==0&&Row==12){FlightSpeed=FMath::Clamp(FlightSpeed+D*5,25,200);return;}
 if(Tab==0&&Row==11){RainFrequency=FMath::Clamp(RainFrequency+D*5,0,100);return;}
 if(Tab==0&&Row==10){SensorySlow=FMath::Clamp(SensorySlow+D*5,0,50);return;}
 switch(Tab*10+Row){
 case 0:Hardware=Cycle(Hardware,5,D);Dirty=true;break;
 case 1:Preset=Cycle(Preset,3,D);Dirty=true;break;
 case 2:Power=Cycle(Power,3,D);Dirty=true;break;
 case 3:Bank=FMath::Clamp(Bank+D,0,10);break;
 case 4:Clean=!Clean;break;
 case 5:P.ApplyAngle(FMath::Clamp(P.FieldAngle+D,75,130),false);break;
 case 8:WalkSpeed=FMath::Clamp(WalkSpeed+D*5,50,500);break;
 case 9:FootSpeed=FMath::Clamp(FootSpeed+D,1,50);break;
 case 7:Deprivation=FMath::Clamp(Deprivation+D*5,0,100);break;
 case 6:P.SetDifficulty((P.Difficulty+D+5)%5);break;
 case 10:Mouse=FMath::Clamp(Mouse+D,1,40);break;
 case 11:StickSpeed=FMath::Clamp(StickSpeed+10*D,50,300);break;
 case 12:Invert=!Invert;break;
 case 13:P.AutoSlow=!P.AutoSlow;P.Slow=0;FFileHelper::SaveStringToFile(P.AutoSlow?TEXT("1"):TEXT("0"),*(FPaths::ProjectSavedDir()/TEXT("Skeeter.txt")));break;
 case 14:P.ToggleEffect(0);break;
 case 17:case 18:case 19:P.ToggleEffect(Row-6);break;
 case 16:P.SetHeat(!P.HeatVision);break;
 case 15:P.MealsLearned=0;break;
 case 20:Motion=Cycle(Motion,4,D);Status.Empty();Signal=0;Calibrating=false;break;
 case 21:Gain=FMath::Clamp(Gain+5*D,25,300);break;
 case 22:Axis=1-Axis;break;
 case 23:InvertGyro=!InvertGyro;break;
 case 24:if(Motion==1||Motion==2){Sum=FVector::ZeroVector;SampleCount=0;Elapsed=0;Calibrating=true;Status.Empty();}break;
 case 25:Bias=FVector::ZeroVector;Calibrating=false;Status=TEXT("Bias cleared");break;
 }
}
FString FFlightOptions::Value(const AMosquitoPawn& P,int32 I)const{
 switch(Tab*10+I){
 case 0:return Hardware?FString(Machines[Hardware]):FString(TEXT("Auto / "))+Machines[Detected];
 case 1:return Looks[Preset];case 2:return Powers[Power];case 3:return FString::Printf(TEXT("%d deg"),Bank);
 case 4:return YesNo(Clean);case 5:return FString::Printf(TEXT("%d deg"),P.FieldAngle);
 case 7:return FString::Printf(TEXT("%d%%"),Deprivation);
 case 6:return P.DifficultyName();
 case 10:return FString::FromInt(Mouse);case 11:return FString::Printf(TEXT("%d deg/s"),StickSpeed);
 case 12:return YesNo(Invert);case 13:return YesNo(P.AutoSlow);case 14:return YesNo(!P.MuteBuzz);
 case 16:return YesNo(P.HeatVision);
 case 17:return YesNo(!P.QuietScore);case 18:return YesNo(P.Ripples);case 19:return YesNo(P.MasterMute);
 case 15:return P.MealsLearned==0?TEXT("Ready"):TEXT("Replay");
 case 20:return Modes[Motion];case 21:return FString::Printf(TEXT("%d%%"),Gain);case 22:return Axis?TEXT("Y"):TEXT("Z");
 case 23:return YesNo(InvertGyro);case 24:return Calibrating?TEXT("Hold still"):TEXT("Start");case 25:return TEXT("Reset");
 }
 return TEXT("");
}

