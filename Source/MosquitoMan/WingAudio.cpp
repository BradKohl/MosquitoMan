#include "FlightMode.h"
#include "HAL/PlatformProcess.h"
#include "Misc/Paths.h"

namespace WingAudio {
#if PLATFORM_WINDOWS
using FPlay = int (__stdcall *)(const wchar_t*,void*,unsigned long);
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
static void Play(const FString& Name){
 if(!Library())return;
 static auto Fn=reinterpret_cast<FPlay>(FPlatformProcess::GetDllExport(Library(),TEXT("PlaySoundW")));
 if(!Fn)return;
 if(Name.IsEmpty()){Fn(nullptr,nullptr,0);return;}
 FString Path=FPaths::ConvertRelativePathToFull(FPaths::ProjectContentDir()/TEXT("Yard")/(Name+TEXT(".wav")));
 Fn(*Path,nullptr,0x2000b);
}
#else
static void Play(const FString&){}
static void Command(const FString&){}
#endif
}
void AMosquitoPawn::WingAudioTick(){
 if(!MusicChecked){
  MusicChecked=true;
  FString Path=FPaths::ConvertRelativePathToFull(FPaths::ProjectContentDir()/TEXT("Yard/Meadow.wav"));
  if(FPaths::FileExists(Path)){
   WingAudio::Command(FString::Printf(TEXT("open \"%s\" type mpegvideo alias mmfield"),*Path));
   WingAudio::Command(TEXT("setaudio mmfield volume to 350"));
   WingAudio::Command(TEXT("play mmfield repeat"));
  }
 }
 const FString Next=(SettingsOpen||Choosing||MuteBuzz)?TEXT(""):Slow>0?TEXT("slow"):Feeding?TEXT("feeding"):!Flying?TEXT(""):VelocityMM.Size()>5600?TEXT("dash"):VelocityMM.Size()>400?TEXT("cruise"):TEXT("hover");
 if(Next!=CurrentBuzz){WingAudio::Play(Next);CurrentBuzz=Next;}
}
void AMosquitoPawn::EndPlay(const EEndPlayReason::Type Reason){
 WingAudio::Play(TEXT(""));WingAudio::Command(TEXT("close mmfield"));Super::EndPlay(Reason);
}
