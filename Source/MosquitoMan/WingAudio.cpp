#include "FlightMode.h"
#include "HAL/PlatformProcess.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"
#include "Kismet/GameplayStatics.h"
#include "Components/AudioComponent.h"
#include "Sound/SoundWaveProcedural.h"

namespace WingAudio {
#if PLATFORM_WINDOWS
using FCommand = unsigned long (__stdcall *)(const wchar_t*,wchar_t*,unsigned int,void*);
static void* Library(){
 static void* Handle=FPlatformProcess::GetDllHandle(TEXT("winmm.dll"));
 return Handle;
}
static void Command(const FString& Line){
 if(!Library())return;
 static auto Fn=reinterpret_cast<FCommand>(FPlatformProcess::GetDllExport(Library(),TEXT("mciSendStringW")));
 if(Fn)Fn(*Line,nullptr,0,nullptr);
}
#else
static void Command(const FString&){}
#endif
}
void AMosquitoPawn::WingAudioTick(){
 if(!MusicChecked){
  MusicChecked=true;
  // All five built-in loops are mono PCM16, 24 kHz, two seconds.
  for(const TCHAR* Name:{TEXT("hover"),TEXT("cruise"),TEXT("feeding"),TEXT("dash"),TEXT("slow")}){
   TArray<uint8> Bytes;
   if(FFileHelper::LoadFileToArray(Bytes,*(FPaths::ProjectContentDir()/TEXT("Yard")/(FString(Name)+TEXT(".wav")))) && Bytes.Num()==96044){
    WingSamples.Add(Name,MoveTemp(Bytes));
   }
  }
  FString Path=FPaths::ConvertRelativePathToFull(FPaths::ProjectContentDir()/TEXT("Yard/Meadow.wav"));
  if(FPaths::FileExists(Path)){
   WingAudio::Command(FString::Printf(TEXT("open \"%s\" type mpegvideo alias mmfield"),*Path));
   WingAudio::Command(TEXT("setaudio mmfield volume to 350"));
   WingAudio::Command(TEXT("play mmfield repeat"));
  }
 }
 const FString Next=(SettingsOpen||Choosing||MuteBuzz)?TEXT(""):Slow>0?TEXT("slow"):Feeding?TEXT("feeding"):!Flying?TEXT(""):VelocityMM.Size()>5600?TEXT("dash"):VelocityMM.Size()>400?TEXT("cruise"):TEXT("hover");
 if(Next!=CurrentBuzz){
  if(IsValid(WingVoice))WingVoice->FadeOut(.045f,0.f);
  WingVoice=nullptr;WingWave=nullptr;CurrentBuzz=Next;
  if(auto* Bytes=WingSamples.Find(Next)){
   WingWave=NewObject<USoundWaveProcedural>(this);
   WingWave->SetSampleRate(24000);WingWave->NumChannels=1;
   WingWave->Duration=INDEFINITELY_LOOPING_DURATION;
   WingWave->QueueAudio(Bytes->GetData()+44,96000);
   WingVoice=UGameplayStatics::SpawnSound2D(this,WingWave,.65f);
  }
 }
 if(IsValid(WingWave)&&IsValid(WingVoice)&&WingWave->GetAvailableAudioByteCount()<24000){
  if(auto* Bytes=WingSamples.Find(CurrentBuzz))WingWave->QueueAudio(Bytes->GetData()+44,96000);
 }
}
void AMosquitoPawn::EndPlay(const EEndPlayReason::Type Reason){
 if(IsValid(WingVoice))WingVoice->Stop();
 WingAudio::Command(TEXT("close mmfield"));Super::EndPlay(Reason);
}
