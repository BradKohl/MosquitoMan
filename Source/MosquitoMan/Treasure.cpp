#include "FlightMode.h"
#include "Frontier.h"
#include "Engine/Canvas.h"
#include "Engine/World.h"
#include "DrawDebugHelpers.h"
#include "GameFramework/PlayerController.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"

namespace {
const int Pairs[][2]={{0,5},{1,6},{2,12},{3,14},{4,7}};
const TCHAR* const Duos[]={TEXT("Jetstream"),TEXT("Vanishing Act"),TEXT("Crimson Tide"),TEXT("Photosynthesis"),TEXT("Winter Sleep")};
FString JournalPath(){return FPaths::ProjectSavedDir()/TEXT("Expedition.txt");}
}
bool AMosquitoPawn::Fusion(int Id)const{return Exotic(Pairs[Id][0])&&Exotic(Pairs[Id][1]);}
void AMosquitoPawn::ReadExpedition(){
 TArray<FString> Rows;
 FString Folder=FPaths::ProjectContentDir()/TEXT("Yard");
 FFileHelper::LoadFileToStringArray(Rows,*(Folder/TEXT("exotics.csv")));
 for(auto& Row:Rows){
  TArray<FString> A;Row.ParseIntoArray(A,TEXT(","));
  if(A.Num()==3)Specials.Add(FExoticInfo{A[0],A[2],FMath::Clamp(FCString::Atoi(*A[1]),0,3)});
 }
 if(Specials.Num()!=18){Specials.Reset();return;}
 Rows.Reset();FFileHelper::LoadFileToStringArray(Rows,*(Folder/TEXT("chests.csv")));
 for(auto& Row:Rows){
  TArray<FString> A;Row.ParseIntoArray(A,TEXT(","));
  if(A.Num()==4)Chests.Add(FCacheSpot{FVector(FCString::Atod(*A[1]),FCString::Atod(*A[2]),FCString::Atod(*A[3])+.14)*1000.,FCString::Atoi(*A[0])});
 }
 Rows.Reset();
 if(FFileHelper::LoadFileToStringArray(Rows,*JournalPath())&&Rows.Num()==9){
  LibraryMask=FCString::Atoi(*Rows[0])&0x3ffff;Opened=FCString::Atoi(*Rows[1]);
  for(int I=0;I<7;I++)Records[I]=FCString::Atoi64(*Rows[I+2])*.001;
  InheritPending=LibraryMask!=0;
 }
}
void AMosquitoPawn::SaveExpedition(){
 FString Data=FString::Printf(TEXT("%d\n%d\n"),LibraryMask,Opened);
 for(double V:Records)Data+=FString::Printf(TEXT("%.0f\n"),V*1000.);
 if(!FFileHelper::SaveStringToFile(Data,*JournalPath(),FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM)){
  Note=TEXT("Unable to save expedition");NoteTime=3;
 }
}
void AMosquitoPawn::TrackStats(double Dt){
 const FVector At=GetActorLocation()*.001;
 double Dist=FVector::Dist(At,LastFix),Far=Frontier::Outside(At.X,At.Y);
 if(!FixedPos||!Continuous||Dist>5){Nonstop=Trip=Depth=0;HomeSeen=AwayTrip=false;}
 else{
  if(Flying){
   Nonstop+=Dt;Records[5]+=Dist;Records[2]=FMath::Max(Nonstop,Records[2]);Records[3]=FMath::Max(Records[3],VelocityMM.Size()*.001);
  }else Nonstop=0;
  Records[0]=FMath::Max(Far,Records[0]);Records[1]=FMath::Max(At.Z,Records[1]);
  if(HomeSeen&&Far>0){
   if(!AwayTrip){Note=TEXT("Wastelands   /   Return alive to log the journey");NoteTime=3;}
   AwayTrip=true;Trip+=Dt;Depth=FMath::Max(Depth,Far);
  }else if(AwayTrip&&Far==0){
   Records[4]=FMath::Max(Records[4],Trip);Records[6]=FMath::Max(Records[6],Depth);
   Note=FString::Printf(TEXT("Home again   /   %.1f m beyond civilization"),Depth);NoteTime=3;
   AwayTrip=false;Trip=Depth=0;SaveExpedition();
  }
 }
 if(Far==0)HomeSeen=true;
 LastFix=At;FixedPos=true;
 if((SaveIn-=Dt)<=0){SaveIn=8;SaveExpedition();}
}
void AMosquitoPawn::PowerTick(double Dt,bool Boosting){
 Cloak-=Dt;AfterTime-=Dt;CoolBurn-=Dt;
 if(Boosting&&!PrevBoost&&Flying&&Exotic(5)){
  if(FlightClock-TapBoost<.4&&CoolBurn<=0){AfterTime=Fusion(0)?2.4:1.35;CoolBurn=6;Note=TEXT("Afterburner!");NoteTime=1;}
  TapBoost=FlightClock;
 }
 PrevBoost=Boosting;
 NearGround=(Exotic(0)||Exotic(17))&&GetWorld()->OverlapBlockingTestByChannel(GetActorLocation(),FQuat::Identity,ECC_Visibility,FCollisionShape::MakeSphere(580),FCollisionQueryParams(NAME_None,false,this));
}
void AMosquitoPawn::SetPanel(APlayerController* PC,int Mode){
 PanelMode=Mode;BookPage=PickIndex=0;CruiseInput=0;TapFlight=BiteClick=false;
 PC->SetShowMouseCursor(Mode!=0);
 if(Mode){FInputModeGameAndUI UI;UI.SetHideCursorDuringCapture(false);PC->SetInputMode(UI);}
 else PC->SetInputMode(FInputModeGameOnly());
}
void AMosquitoPawn::TakePower(APlayerController* PC,int Index){
 if(!Offers.IsValidIndex(Index))return;
 int Id=Offers[Index];Equipped|=1<<Id;LibraryMask|=1<<Id;
 if(Chests.IsValidIndex(CurrentChest)){Chests[CurrentChest].Open=true;++Opened;}
 Note=Specials[Id].Title;NoteTime=4;
 for(int I=0;I<5;I++)if(Fusion(I)&&(Pairs[I][0]==Id||Pairs[I][1]==Id))Note+=FString(TEXT("   +   "))+Duos[I];
 Offers.Reset();SetPanel(PC,0);SaveExpedition();
}
bool AMosquitoPawn::CabinetKeys(APlayerController* PC){
 if(Choosing||Specials.IsEmpty())return false;
 auto Press=[PC](FKey K){return PC->WasInputKeyJustPressed(K);};
 bool Book=Press(EKeys::P)||(SettingsOpen&&Press(EKeys::Gamepad_FaceButton_Top));
 if(PanelMode){
  int N=PanelMode==1?2:Offers.Num();
  int& Cursor=PanelMode==1?BookPage:PickIndex;
  if(Press(EKeys::Left)||Press(EKeys::Gamepad_DPad_Left))Cursor=(Cursor+N-1)%N;
  if(Press(EKeys::Right)||Press(EKeys::Gamepad_DPad_Right))Cursor=(Cursor+1)%N;
  if(PanelMode==1){
   if(Book||Press(EKeys::Escape)||Press(EKeys::Gamepad_FaceButton_Right))SetPanel(PC,0);
  }else{
   if(Press(EKeys::One))TakePower(PC,0);
   else if(Press(EKeys::Two))TakePower(PC,1);
   else if(Press(EKeys::Three))TakePower(PC,2);
   else if(Press(EKeys::Enter)||Press(EKeys::Gamepad_FaceButton_Bottom))TakePower(PC,PickIndex);
  }
  return true;
 }
 if(Book){if(SettingsOpen)ToggleMenu(PC);SetPanel(PC,1);return true;}
 if(SettingsOpen)return false;
 CloseBox=-1;
 for(int I=0;I<Chests.Num();I++){
  const auto& B=Chests[I];double D=FVector::Dist(GetActorLocation(),B.P);
  if(D>25000)continue;
  auto Part=[&](FVector Offset,FVector H,FColor C){DrawDebugSolidBox(GetWorld(),FBox(B.P+Offset-H,B.P+Offset+H),C);};
  Part({0,0,-40},{205,132,93},FColor(99,52,40));
  Part({0,0,47},{218,143,14},FColor(255,185,46));
  Part(B.Open?FVector(0,125,140):FVector(0,0,102),B.Open?FVector(210,32,100):FVector(210,136,45),FColor(161,72,51));
  for(int J:{-1,1}){
   Part({J*142.,0,0},{18,147,142},FColor(255,193,54));
   Part({0,J*150.,28},{36,10,37},FColor::Cyan);
  }
  if(B.Open)continue;
  DrawDebugSphere(GetWorld(),B.P+FVector(0,0,290+32*FMath::Sin(FlightClock*3)),57,6,FColor::Yellow,false,-1,0,5);
  if(D<780&&!GetWorld()->LineTraceTestByChannel(GetActorLocation(),B.P,ECC_Visibility,FCollisionQueryParams(NAME_None,false,this)))CloseBox=I;
 }
 if(!InheritPending&&(CloseBox<0||OnPond||!(Press(EKeys::E)||Press(EKeys::Gamepad_FaceButton_Left))))return false;
 CurrentChest=InheritPending?-1:CloseBox;InheritPending=false;Offers.Reset();
 if(CurrentChest>=0){
  int Regional=Chests[CurrentChest].Zone+4;
  if(Specials.IsValidIndex(Regional)&&!Exotic(Regional))Offers.Add(Regional);
 }
 while(Offers.Num()<3){
  TArray<int> Pool;
  for(int I=0;I<Specials.Num();I++){
   if(Exotic(I)||Offers.Contains(I)||(CurrentChest<0?!(LibraryMask&(1<<I)):I>=9))continue;
   const int Odds[]={11,6,3,1};
   int Weight=CurrentChest<0?1:Odds[Specials[I].Grade];
   while(Weight-->0)Pool.Add(I);
  }
  if(Pool.IsEmpty())break;
  Offers.Add(Pool[FMath::RandHelper(Pool.Num())]);
 }
 if(Offers.IsEmpty()){
  if(CurrentChest>=0){Chests[CurrentChest].Open=true;++Opened;Health=Energy=1;SaveExpedition();}
  return true;
 }
 for(int I=Offers.Num()-1;I>0;I--)Offers.Swap(I,FMath::RandHelper(I+1));
 SetPanel(PC,2);return true;
}

void AFlightHUD::DrawCabinet(AMosquitoPawn* M){
 if(M->Choosing)return;
 auto* PC=GetOwningPlayerController();if(!PC)return;
 float W=Canvas->SizeX,H=Canvas->SizeY,S=FMath::Min(W/1000.f,H/550.f),X=W*.5f-490*S,Y=H*.5f-265*S;
 const FLinearColor GoldTint(1,.6f,.1f),Mint(.28f,1,.66f),Paper(.85f,.95f,1),Ink(.006f,.024f,.034f,.98f);
 float MX=0,MY=0;
 bool Click=PC->WasInputKeyJustPressed(EKeys::LeftMouseButton)&&PC->GetMousePosition(MX,MY);
 if(M->PanelMode!=2&&(!M->Options.Clean||M->PanelMode)){
  float T=W-114;DrawRect(Ink,T,14,46,29);DrawRect(GoldTint,T+9,19,13,9);DrawRect(GoldTint,T+14,27,3,7);DrawRect(GoldTint,T+9,34,13,2);
  for(int I:{-1,1})DrawLine(T+15+10*I,20,T+15+5*I,27,GoldTint,2);
  DrawText(TEXT("P"),Paper,T+29,20);
  if(Click&&MX>=T&&MX<T+46&&MY>=14&&MY<=43){if(M->SettingsOpen)M->ToggleMenu(PC);M->SetPanel(PC,M->PanelMode?0:1);return;}
 }
 if(!M->PanelMode){
  if(!M->SettingsOpen&&M->CloseBox>=0&&!M->OnPond)DrawText(TEXT("E / X    Open treasure"),GoldTint,W*.5f-100*S,H*.76f,nullptr,1.5f*S);
  return;
 }
 DrawRect(Ink,X,Y,980*S,530*S);DrawRect(GoldTint,X,Y,980*S,3*S);
 auto Label=[&](FString Text,float A,float B,FLinearColor C,float Size=1.3f){DrawText(Text,C,X+A*S,Y+B*S,nullptr,S*Size);};
 if(M->PanelMode==1){
  Label(M->BookPage?TEXT("Genetic library"):TEXT("Expedition records"),28,24,GoldTint,2.2f);
  Label(TEXT("<   Change page   >       P / B   Close"),590,32,Mint);
  if(Click&&MY>=Y&&MY<=Y+72*S&&MX>X+570*S)M->BookPage^=1;
  if(!M->BookPage){
   const TCHAR* Titles[]={TEXT("Farthest beyond home"),TEXT("Highest altitude"),TEXT("Longest nonstop flight"),TEXT("Top speed"),TEXT("Longest return trip"),TEXT("Total distance flown"),TEXT("Deepest return")};
   for(int I=0;I<7;I++){
    Label(Titles[I],32,98+I*45,Paper,1.35f);
    Label(FString::Printf(TEXT("%.1f %s"),M->Records[I],I==2||I==4?TEXT("s"):I==3?TEXT("m/s"):TEXT("m")),306,98+I*45,Mint,1.35f);
   }
   for(int I=0;I<M->Courses.Num();I++){
    const auto& Course=M->Courses[I];
    Label(Course.Name,548,98+I*34,Paper);
    Label(Course.BestMs>0?FString::Printf(TEXT("%.3f s"),Course.BestMs*.001):FString(Course.Won?TEXT("Cleared"):TEXT("--")),813,98+I*34,Mint);
   }
   Label(FString::Printf(TEXT("%d / %d stars      %d / 9 biomes      Generation %d"),M->FoundGold.Num(),M->Gold.Num(),M->Visited.Num(),M->Generation),34,416,Mint);
   Label(FString::Printf(TEXT("%d chests opened     /     %d of 18 genes"),M->Opened,int(FMath::CountBits64(uint64(M->LibraryMask)))),34,453,GoldTint,1.65f);
  }else{
   for(int I=0;I<M->Specials.Num();I++)Label((M->LibraryMask&(1<<I))?M->Specials[I].Title:FString(TEXT("?")),40+280*(I/9),92+I%9*41,M->Exotic(I)?Mint:Paper);
   for(int I=0;I<5;I++){
    Label(Duos[I],605,94+I*70,M->Fusion(I)?Mint:GoldTint);
    Label(M->Specials[Pairs[I][0]].Title+TEXT(" + ")+M->Specials[Pairs[I][1]].Title,605,119+I*70,Paper,1.08f);
   }
   Label(TEXT("Green marks active genes and hybrids"),40,481,Mint);
  }
  return;
 }
 Label(M->CurrentChest<0?TEXT("Inherit a gene"):TEXT("Choose a power"),28,26,GoldTint,2.1f);
 Label(TEXT("Active this life   /   Remembered by the swarm"),28,78,Paper);
 const FLinearColor Gems[]={Mint,FLinearColor(.21f,.64f,1),FLinearColor(.7f,.33f,1),GoldTint};
 const TCHAR* Grades[]={TEXT("COMMON"),TEXT("RARE"),TEXT("EPIC"),TEXT("LEGENDARY")};
 for(int I=0;I<M->Offers.Num();I++){
  float A=25+315*I;int Id=M->Offers[I];const auto& G=M->Specials[Id];FLinearColor C=Gems[G.Grade];
  DrawRect(M->PickIndex==I?FLinearColor(.035f,.12f,.11f):FLinearColor(.01f,.04f,.05f),X+A*S,Y+123*S,300*S,330*S);
  DrawRect(C,X+A*S,Y+123*S,300*S,(M->PickIndex==I?5:1)*S);
  Label(FString::Printf(TEXT("%d   %s"),I+1,Grades[G.Grade]),A+16,142,C);
  for(int J=0;J<5;J++){
   double Phase=FPlatformTime::Seconds()*2+J*1.256637;
   float U=X+(A+150+58*FMath::Cos(Phase))*S,V=Y+(231+14*FMath::Sin(Phase))*S;
   for(int K:{-1,1})DrawLine(U,V,X+(A+150)*S,Y+(231+58*K)*S,C,3*S);
  }
  Label(G.Title,A+14,304,Paper,1.6f);
  int Cut=FMath::Min(33,G.Detail.Len());while(Cut<G.Detail.Len()&&Cut>0&&G.Detail[Cut]!=' ')--Cut;
  Label(G.Detail.Left(Cut),A+14,346,Paper,1.15f);Label(G.Detail.Mid(Cut),A+14,370,Paper,1.15f);
  FString State=M->LibraryMask&(1<<Id)?TEXT("In library"):TEXT("New discovery");
  for(int J=0;J<5;J++)for(int K=0;K<2;K++)if(Pairs[J][K]==Id&&M->Exotic(Pairs[J][1-K]))State=Duos[J];
  Label(State,A+14,411,Mint);
  if(Click&&MX>X+A*S&&MX<X+(A+300)*S&&MY>Y+123*S&&MY<Y+453*S){M->TakePower(PC,I);return;}
 }
 Label(TEXT("Click or press 1 - 3     /     D-pad and A to choose"),28,484,Mint);
}
