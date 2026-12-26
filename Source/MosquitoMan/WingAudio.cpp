#include "FlightMode.h"
#include "HAL/PlatformProcess.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"
#include "Kismet/GameplayStatics.h"
#include "Components/AudioComponent.h"
#include "Sound/SoundWaveProcedural.h"

// The stereo streams share one audio clock, including muted layers.
void AMosquitoPawn::MixScore(){
 if(!IsValid(ScoreWave)||!IsValid(ScoreVoice))return;
 const bool Silent=QuietScore||MasterMute;
 const int32 Mode=Slow>0?3:Threat>0||Alert>.12f?2:!Flying?1:(NightScore||Weather.daylight<.35)?4:0;
 const int Region=FMath::Min(12,CurrentBiome());
 const float Fade=Silent?.001f:(Mode==2||Mode==3)?.00045f:.000059f;
 const float Response=Silent?.001f:Mode==3?.00095f:Mode==2?.00022f:.000059f;
 for(int32 Count=0;Count<4 && ScoreWave->GetAvailableAudioByteCount()<7680;++Count){
  int16 Block[960];
  const int16* Cue=Panic.Num()==144044?reinterpret_cast<const int16*>(Panic.GetData()+44):nullptr;
   double Approach=Threat>0?1-Threat/.36:0;
   Exposure=FMath::Max(0.,FMath::Min(6.,Exposure+(Alert>.08||Threat>0?.02:-.04)));
   double TargetLevel=Threat>0?.76+.24*Approach:FMath::Min(.72,Alert*.64+Exposure*.06);
   Tension+=(TargetLevel-Tension)*(Threat>0?.45:TargetLevel>Tension?.08:.04);
   if(Tension<.05)Pulse=1;
   else if((Pulse+=(75+120*Tension+165*Approach*Approach)/3000)>=1){Pulse-=1;HitFrame=0;Hits++;}

  for(int32 Frame=0;Frame<480;++Frame){
   float L=0,R=0;
   for(int32 K=0;K<5;++K){
    const float Goal=Silent?0.f:K==Mode?.62f:K==0?.11f:K==1&&Mode==0?.08f:0.f;
    Gains[K]+=(Goal-Gains[K])*Response;
    const int16* Pair=reinterpret_cast<const int16*>(Layers[K].GetData()+44+CursorPCM[K]);
    L+=Pair[0]*Gains[K];R+=Pair[1]*Gains[K];
    CursorPCM[K]+=4;if(CursorPCM[K]>=Layers[K].Num()-44)CursorPCM[K]=0;
   }
   float ZoneL=0,ZoneR=0,Weight=0;
   for(int K=6;K<13;++K){
    const float Goal=Silent||Region!=K?0.f:(Mode==2||Mode==3)?.035f:Mode==4?.49f:Mode==1?.55f:.78f;
    Gains[K]+=(Goal-Gains[K])*Fade;
    const int16* Stereo=reinterpret_cast<const int16*>(Layers[K].GetData()+44+CursorPCM[K]);
    ZoneL+=Stereo[0]*Gains[K];ZoneR+=Stereo[1]*Gains[K];Weight+=Gains[K];
    CursorPCM[K]+=4;if(CursorPCM[K]>=Layers[K].Num()-44)CursorPCM[K]=0;
   }
   L=L*(1-.76f*Weight)+ZoneL;R=R*(1-.76f*Weight)+ZoneR;
   if(ArrivalFrame>=0&&ArrivalFrame+48<=Layers[13].Num()){
    const float Volume=Silent?0.f:(Mode==2||Mode==3)?.13f:.68f;
    const int16* Hit=reinterpret_cast<const int16*>(Layers[13].GetData()+44+ArrivalFrame);
    L+=Hit[0]*Volume;R+=Hit[1]*Volume;ArrivalFrame+=4;
   }
    // Keep the double-time stem running on the same sample clock even at zero gain.
    const float TargetMix=Silent?0.f:FMath::Min(1.f,Surge/1.45f);
    Gains[5]+=(TargetMix-Gains[5])*(Silent?.001f:TargetMix>Gains[5]?.00026f:.00013f);
    const float Bed=1-.52f*Gains[5];
    const int16* Synth=reinterpret_cast<const int16*>(Layers[5].GetData()+44+CursorPCM[5]);
    L=L*Bed+Synth[0]*Gains[5]*.72f;R=R*Bed+Synth[1]*Gains[5]*.72f;
    CursorPCM[5]+=4;if(CursorPCM[5]>=Layers[5].Num()-44)CursorPCM[5]=0;
    double add=0;
    if(Cue&&HitFrame<12000){
     add+=Cue[2*HitFrame++]*Tension*(Hits%3==0?.55:.42);
    }
    if(Threat>0){
     Rise+=6.2831853*(155+770*Approach*Approach)/24000;
     add+=3200*Approach*FMath::Sin(Rise+1.6*FMath::Sin(Rise*1.5));
    }
    double duck=1;
    if(Cue&&DeathFrame<24000){
     duck=.32+.68*DeathFrame/24000.;
     add+=Cue[24000+2*DeathFrame++]*.91;
    }
    if(!Silent){L=L*duck+add;R=R*duck+add;}else if(MasterMute){L=R=0;}
   if(!MasterMute){float Ambience=float(WeatherAudio());L+=Ambience;R+=Ambience;}
   Block[Frame*2]=int16(FMath::Clamp(L,-32767.f,32767.f));
   Block[Frame*2+1]=int16(FMath::Clamp(R,-32767.f,32767.f));
  }
  if(Chimes.Num()==44+17*96000){
   const int16* Bells=reinterpret_cast<const int16*>(Chimes.GetData()+44);
   for(int Voice=0;Voice<4;Voice++){
    if(MasterMute)BellLeft[Voice]=0;
    if(BellLeft[Voice]<=0)continue;
    for(int J=0;J<960;J++)
     Block[J]=int16(FMath::Clamp(int(Block[J])+Bells[2*BellFrame[Voice]+J],-32767,32767));
    BellFrame[Voice]+=480;BellLeft[Voice]-=480;
   }
  }
  ScoreWave->QueueAudio(reinterpret_cast<uint8*>(Block),sizeof(Block));
 }
}
void AMosquitoPawn::WingAudioTick(){
 if(!MusicChecked){
  MusicChecked=true;
  FFileHelper::LoadFileToArray(Panic,*(FPaths::ProjectContentDir()/TEXT("Yard/Panic.wav")));
  // All five built-in loops are mono PCM16, 24 kHz, two seconds.
  for(const TCHAR* Name:{TEXT("hover"),TEXT("cruise"),TEXT("feeding"),TEXT("dash"),TEXT("slow")}){
   TArray<uint8> Bytes;
   if(FFileHelper::LoadFileToArray(Bytes,*(FPaths::ProjectContentDir()/TEXT("Yard")/(FString(Name)+TEXT(".wav")))) && Bytes.Num()==96044){
    WingSamples.Add(Name,MoveTemp(Bytes));
   }
  }
  int32 K=0;
  bool Ready=true;
  for(const TCHAR* File:{TEXT("Glide"),TEXT("Dew"),TEXT("Watch"),TEXT("Dilate"),TEXT("Stars"),TEXT("Surge"),TEXT("Timber"),TEXT("Tide"),TEXT("Cascade"),TEXT("Summit"),TEXT("Mirage"),TEXT("Porch"),TEXT("Fen"),TEXT("Arrival")}){
   auto& Data=Layers[K++];
   Ready &= FFileHelper::LoadFileToArray(Data,*(FPaths::ProjectContentDir()/TEXT("Yard")/(FString(File)+TEXT(".wav")))) && Data.Num()>44 && Data.Num()%4==0;
  }
  FFileHelper::LoadFileToArray(Chimes,*(FPaths::ProjectContentDir()/TEXT("Yard/Chimes.wav")));
  if(Ready){
   ScoreWave=NewObject<USoundWaveProcedural>(this);
   ScoreWave->SetSampleRate(24000);ScoreWave->NumChannels=2;
   ScoreWave->Duration=INDEFINITELY_LOOPING_DURATION;
   ScoreVoice=UGameplayStatics::SpawnSound2D(this,ScoreWave,1.f,1.f,0.f,nullptr,false,false);
  }
 }
 MixScore();
 const FString Next=(SettingsOpen||Choosing||MuteBuzz||MasterMute)?TEXT(""):Slow>0?TEXT("slow"):Feeding?TEXT("feeding"):!Flying?TEXT(""):VelocityMM.Size()>5600?TEXT("dash"):VelocityMM.Size()>400?TEXT("cruise"):TEXT("hover");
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
 if(IsValid(ScoreVoice))ScoreVoice->Stop();
 SaveHabitat();
 if(Specials.Num())SaveExpedition();
 Room.Reset();
 Super::EndPlay(Reason);
}


