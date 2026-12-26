#include "FlightMode.h"
#include "Lineage.h"
#include "Camera/CameraTypes.h"
#include "Components/SphereComponent.h"
#include "Engine/Canvas.h"
#include "DrawDebugHelpers.h"
#include "GameFramework/PlayerController.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"

namespace {
const TCHAR* const Names[]={TEXT("Pinhead"),TEXT("Velvet"),TEXT("Heavywing"),TEXT("Springtail"),TEXT("Echo"),TEXT("Threadlight"),TEXT("Undertow"),TEXT("Mimic"),TEXT("Second Skin"),TEXT("Pinhead II"),TEXT("Dreamdust")};
const TCHAR* const Costs[]={TEXT("75% size, more drift"),TEXT("Quiet at low speed until boost"),TEXT("Resist wind, louder wings"),TEXT("Chain three lifts, then chirp"),TEXT("Dash leaves a lure, double cooldown"),TEXT("Reveal webs, shorter aura range"),TEXT("Burst off water, louder wake"),TEXT("Hide after a second at rest"),TEXT("Escape one swat, lose the meal"),TEXT("Shrink to 55% for tight gaps"),TEXT("A meal briefly lulls a guard")};
const TCHAR* const Fusions[]={TEXT("Mote"),TEXT("Slingshot"),TEXT("Puppeteer"),TEXT("Mirror")};
const TCHAR* const Perks[]={TEXT("Silent precision flight"),TEXT("Charge on wood and jump"),TEXT("Dash casts a lure beyond silk"),TEXT("Vanish on still water")};
FString Book(){return FPaths::ProjectSavedDir()/TEXT("Lineage.txt");}
}
void AMosquitoPawn::CalcCamera(float Dt,FMinimalViewInfo& Out){
 Super::CalcCamera(Dt,Out);
 Out.PerspectiveNearClipPlane=3.f*BodyScale;
 if(HeatVision&&Options.Deprivation>0){
  Out.PostProcessBlendWeight=1.f;
  Out.PostProcessSettings.bOverride_ColorSaturation=true;
  Out.PostProcessSettings.ColorSaturation=FVector4(1,1,1,1.-Options.Deprivation*.01);
 }
}
void AMosquitoPawn::StartLineage(){
 FString History;
 if(FFileHelper::LoadFileToString(History,*Book()))Discoveries=FCString::Atoi(*History);
 Choosing=true;Deal();
}
void AMosquitoPawn::Deal(){
 MutationIndex=0;SwapGene=-1;
 if(Draft==1){for(int I=0;I<3;I++)Cards[I]=Page*3+I;return;}
 TArray<int32> Pool;
 auto Add=[&](int I){if(I>=0&&!Gene(I)&&(I!=9||Gene(0)))Pool.AddUnique(I);};
 if(!Page){
  if(Bonus>0)Add(Habitat);
  Add(Cause==TEXT("Swat")?1:Cause==TEXT("Silk")?5:Cause==TEXT("Impact")?3:Cause==TEXT("Predator")?4:0);
  for(int G:Genes)if(G<8||G==9)Add(G==9?1:G^1);
  Add(9);Add(Habitat);if(MealsLearned)Add(10);
 }
 for(int I=0;I<11;I++)Add((Generation*3+Page*5+I)%11);
 for(int I=0;I<3;I++)Cards[I]=Pool[I];
}
void AMosquitoPawn::NewDraft(){
 LastTrail=MoveTemp(Trail);TrailTime=6;Draft=2;Page=0;LockedSlot=-1;
 Rerolls=CashRelics()+(Brood>=2?1:0);Bonus=Brood>=7;Deal();Habitat=-1;SkinReady=Gene(8);
 GuardTime=2;EchoTime=WakeTime=NoiseBurst=ExtraDash=Charge=Still=0;
}
void AMosquitoPawn::PickGene(int32 I){
 if(Draft==4)return;
 const bool Founder=Draft==1;
 if(I==3&&Draft!=3){
  if(Founder||Rerolls>0){if(!Founder)--Rerolls;Page=(Page+1)%3;Deal();return;}
  Draft=MutationIndex=0;if(FounderBonus){FounderBonus=Choosing=false;GuardTime=2;}return;
 }
 const int G=Draft==3?SwapGene:Cards[I];
 if(Draft==3){if(LockedSlot==I)return;Genes[I]=G;}
 else if(G==9)Genes[Genes.IndexOfByKey(0)]=9;
 else if(Genes.Num()<4)Genes.Add(G);
 else{SwapGene=G;Draft=3;MutationIndex=0;return;}
 GeneBonus[G]=Founder||FounderBonus?0:HatchBonus();
 Discoveries|=1<<G;
 FFileHelper::SaveStringToFile(FString::FromInt(Discoveries),*Book(),FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM);
 SkinReady=Gene(8);MutationIndex=Page=0;
 BodyScale=Gene(9)?.55f:Gene(0)?.75f:1.f;
 CastChecked<USphereComponent>(GetRootComponent())->SetSphereRadius(12.f*BodyScale);
 Insect->SetRelativeScale3D(FVector(BodyScale));
 Note=G<8&&Hybrid(G/2)?FString::Printf(TEXT("%s   /   %s"),Fusions[G/2],Perks[G/2]):FString::Printf(TEXT("%s   /   %s"),Names[G],Costs[G]);
 NoteTime=5;
 if(Founder&&(Discoveries&2048)){FounderBonus=true;Draft=2;Deal();return;}
 if(!Founder&&Bonus){--Bonus;Draft=2;Deal();return;}
 Draft=0;Choosing=!Founder&&!FounderBonus;FounderBonus=false;if(!Choosing)GuardTime=2;
}
void AMosquitoPawn::GeneKeys(APlayerController* PC){
 auto Key=[PC](FKey K){return PC->WasInputKeyJustPressed(K);};
 if(Key(EKeys::Gamepad_FaceButton_Right)||Key(EKeys::BackSpace)||Key(EKeys::I)){
  if(Draft==4){Draft=0;Choosing=false;}else if(Draft==3){Draft=2;MutationIndex=0;}
  return;
 }
 if(Key(EKeys::Left)||Key(EKeys::Gamepad_DPad_Left))MutationIndex=(MutationIndex+3)%4;
 if(Key(EKeys::Right)||Key(EKeys::Gamepad_DPad_Right))MutationIndex=(MutationIndex+1)%4;
 if(Draft==3&&Brood>=4&&(Key(EKeys::P)||Key(EKeys::Gamepad_FaceButton_Top)))LockedSlot=MutationIndex;
 if(Key(EKeys::Gamepad_FaceButton_Left)&&Draft<3){PickGene(3);return;}
 if(Key(EKeys::Enter)||Key(EKeys::Gamepad_FaceButton_Bottom)){PickGene(MutationIndex);return;}
 const FKey Numbers[]={EKeys::One,EKeys::Two,EKeys::Three,EKeys::Four};
 for(int I=0;I<4;I++)if(Key(Numbers[I])){PickGene(I);return;}
}
void AMosquitoPawn::Nursery(FVector P){
 const int I=P.Y< -238000?9:P.Y< -90000?8:P.Z>8000?6:P.Y>40000&&P.X< -12000&&P.X> -20000?7:P.Z< -1000?5:P.X<-25000?2:P.X<0?1:P.X>25000?4:P.X>12000?3:0;
 const int Affinity[]={6,1,5,3,4,7,2,6,2,4};
 if(Habitat<0)Habitat=Affinity[I];
 Locations|=1<<I;
 if(NightRun&&FPlatformMath::CountBits64(uint64(Locations))>=3){
  NightRun=false;Note=TEXT("Migration complete   /   Bonus founder trait");NoteTime=7;
  Discoveries|=2048;FFileHelper::SaveStringToFile(FString::FromInt(Discoveries),*Book(),FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM);
 }
}
void AMosquitoPawn::Evolve(float Dt,APlayerController* PC){
 GuardTime-=Dt;NoiseBurst-=Dt;EchoTime-=Dt;WakeTime-=Dt;ChainTime-=Dt;NoteTime-=Dt;TrailTime-=Dt;ExtraDash-=Dt;
 if(PC->WasInputKeyJustPressed(EKeys::F4)&&!NightRun){NightRun=true;HourOffset=1620-FlightClock;Locations=0;Evening=1080;Note=TEXT("Three nurseries before dawn    /    18 minutes");NoteTime=4;}
 if(NightRun&&(Evening-=Dt)<=0){NightRun=false;Note=TEXT("Dawn    /    Try another migration");NoteTime=5;}
 if(PC->WasInputKeyJustPressed(EKeys::F5)){
  Route=(Route+1)%3;
  const FVector Start[]={FVector(7780,520,1680),FVector(-3290,-5000,720),FVector(14260,0,148)};
  SetActorLocation(Start[Route]);PC->SetControlRotation(FRotator(0,Route?180:0,0));
  VelocityMM=FVector::ZeroVector;Flying=true;Falling=Feeding=false;Ride.Reset();
  Note=Route==0?TEXT("Screen   /   75%   Hold Ctrl + W"):Route==1?TEXT("Zipper   /   55%   Hold Ctrl + W"):TEXT("Door   /   55%   Hold Ctrl + W");NoteTime=5;
 }
 if((TrailTick-=Dt)<=0){TrailTick=.15f;Trail.Add(GetActorLocation());if(Trail.Num()>120)Trail.RemoveAt(0);}
 if(HeatVision&&TrailTime>0)for(int I=1;I<LastTrail.Num();I++)DrawDebugLine(GetWorld(),LastTrail[I-1],LastTrail[I],FColor(70,220,185),false,-1.f,0,2.f);
 if(HeatVision&&EchoTime>0)DrawDebugSphere(GetWorld(),Lure,120.f,12,FColor::Cyan,false,-1.f,0,1.8f);
 Still=!Flying&&!Falling&&VelocityMM.Size()<50?Still+Dt:0;
 if(Hybrid(1)&&!Flying&&!Falling&&FootPart.IsValid()&&FootPart->ComponentHasTag(TEXT("wood"))){
  if(Charge<1&&Charge+Dt>=1){Note=TEXT("Slingshot ready   /   Jump");NoteTime=3;}
  Charge+=Dt;
 }else Charge=0;
 if((PC->IsInputKeyDown(EKeys::LeftShift)||PC->IsInputKeyDown(EKeys::Gamepad_LeftThumbstick))&&Flying&&VelocityMM.Size()>2000)NoiseBurst=.65f;
}
void AMosquitoPawn::EchoDash(){
 GuardTime=0;NoiseBurst=.55f;
 if(Exotic(1))Cloak=2;
 if(Exotic(6)){EchoTime=3;Lure=GetActorLocation();}
 if(Exotic(8)&&Flying){SetActorLocation(GetActorLocation()+VelocityMM.GetSafeNormal()*1800.,true);Continuous=false;Dash=0;VelocityMM=VelocityMM.GetSafeNormal()*2000.;}
 if(!Gene(4))return;
 ExtraDash=1.1f;EchoTime=2.5f*Power(4);Lure=GetActorLocation();
 if(Hybrid(2))for(FVector W:Webs)if(FVector::Dist(W,Lure)<4000){Lure=W+(W-Lure).GetSafeNormal()*750.;break;}
}
bool AMosquitoPawn::Distracts(FVector P) const{return EchoTime>0&&FVector::Dist(P,Lure)<(Hybrid(2)?4000:1500);}
float AMosquitoPawn::Loudness() const{
 if(Cloak>0&&Fusion(1))return 0;
 const float Factor=(Exotic(15)?.5f:1.f)*(Exotic(17)&&NearGround?.35f:1.f);
 if(NoiseBurst>0)return Factor*1.3f/StarPower();
 if(WakeTime>0)return Factor*1.45f/StarPower();
 if(Hybrid(0)&&QuietFlight)return 0;
 return Factor*(Gene(1)&&VelocityMM.Size()<2200?.23f/Power(1):1.f)*(Gene(2)?1.4f:1.f)/StarPower();
}
float AMosquitoPawn::Recognition() const{
 if(Cloak>0)return 0;
 if(Hybrid(3)&&OnPond&&Still>.15f)return 0;
 return BodyScale/StarPower()/(Gene(0)?Power(Gene(9)?9:0):1.f)*(Gene(7)&&Still>=1/Power(7)?.13f:1.f);
}
void AMosquitoPawn::Swatted(){
 if(GuardTime>0)return;
 if(!SkinReady){if(!Royal)SwatFlash=.46f;Cause=TEXT("Swat");Health=0;return;}
 SkinReady=Full=Feeding=Falling=false;Flying=true;VelocityMM=FVector(0,0,2000);GuardTime=2*Power(8);Note=TEXT("Second Skin   /   Meal lost");NoteTime=3;
}
void AFlightHUD::Spectrum(float X,float Y,float W){
 const FLinearColor Hues[]={Lineage::Pigment(0),FLinearColor(.19f,.32f,.072f),Lineage::Pigment(1),FLinearColor(.3f,.12f,.05f),Lineage::Pigment(2),FLinearColor(.14f,.088f,.39f),Lineage::Pigment(0)};
 for(int I=0;I<120;I++)DrawRect(FMath::Lerp(Hues[I/20],Hues[I/20+1],(I%20)*.05f),X+I*W/120,Y,W/120+.2f,4);
}
void AFlightHUD::DrawGenes(AMosquitoPawn* M){
 const float X=Canvas->SizeX*.5f-(M->Draft==4?0.f:FMath::Clamp((Canvas->SizeX-580)*.5f,0.f,139.f)),Y=Canvas->SizeY*.5f-157;
 DrawRect(FLinearColor(.018f,.045f,.06f,.97f),X-290,Y,580,314);Spectrum(X-290,Y,580);
 auto Line=[&](const FString& S,float V,FLinearColor Ink=FLinearColor::White){DrawText(S,Ink,X-266,Y+V,nullptr,1.15f);};
 Line(M->FounderBonus?FString(TEXT("Migration reward   /   Choose your second trait")):M->Draft==1?FString(TEXT("FOUNDER   /   Choose a trait")):M->Draft==4?FString(TEXT("FIELD JOURNAL")):FString::Printf(TEXT("%d eggs    /    +%g%% trait power    /    Generation %d"),M->InheritedEggs,.5*M->InheritedEggs,M->Generation),16,FLinearColor::Yellow);
 FString Active;
 for(int G:M->Genes)Active+=FString(Names[G])+TEXT("   ");
 for(int I=0;I<4;I++)if(M->Hybrid(I))Active+=FString(TEXT(" / "))+Fusions[I];
 Line(Active,42,FLinearColor(.38f,1,.86f));
 if(M->Draft==4){
  for(int I=0;I<4;I++){
   Line(FString::Printf(TEXT("%s   +   %s    /    %s"),Names[2*I],Names[2*I+1],Fusions[I]),73+I*46,Lineage::Pigment(Lineage::Fusion[I]));
   Line(Perks[I],94+I*46,FLinearColor::Yellow);
  }
  Line(M->NightRun?FString::Printf(TEXT("Dawn in %ds    /    %d of 3 nurseries"),int(M->Evening),int(FPlatformMath::CountBits64(uint64(M->Locations)))):FString(TEXT("F4    Start an 18-minute nursery challenge")),263);
  Line(FString::Printf(TEXT("%d of 11 discoveries    /    I or B to return"),int(FPlatformMath::CountBits64(uint64(M->Discoveries&2047)))),285);return;
 }
 const bool Swap=M->Draft==3;
 if(Swap)Line(FString(TEXT("Replace a trait with "))+Names[M->SwapGene],65,FLinearColor::Yellow);
 for(int I=0;I<(Swap?4:3);I++){
  const int G=Swap?M->Genes[I]:M->Cards[I];
  const float V=Swap?92+I*37:76+I*54;
  auto Tint=Lineage::Pigment(Lineage::Family[G]);
  Tint.A=M->MutationIndex==I?.32f:.095f;
  DrawRect(Tint,X-273,Y+V-3,546,Swap?33:46);Tint.A=1;
  DrawRect(Tint,X-274,Y+V-3,4,Swap?33:46);
  DrawText(Lineage::Label(Lineage::Family[G]),Tint,X+192,Y+V+(Swap?1:22),nullptr,.93f);
  Line(FString::Printf(TEXT("%d     %s     %s %s"),I+1,Names[G],Costs[G],Swap&&M->LockedSlot==I?TEXT("[locked]"):TEXT("")),V,Tint);
  if(!Swap&&G<8)Line(FString::Printf(TEXT("    + %s     /     %s    /    %s"),Names[G^1],Fusions[G/2],Perks[G/2]),V+21,Tint);
 }
 Line(Swap?(M->Brood>=4?TEXT("P or Y locks a slot    /    Backspace or B cancels"):TEXT("Backspace or B cancels")):M->Draft==1?TEXT("4 or X    More founders"):M->Rerolls?TEXT("4 or X    Reroll"):TEXT("4 or X    Skip"),249,M->MutationIndex==3?FLinearColor::Yellow:FLinearColor::White);
 Line(TEXT("Press 1 - 4 or use D-pad and A"),280);
}
