using System;
using System.IO;
partial class Flight {
 int swarm,brood,picks=1,chosenMask;
 bool saveSwarm,royal;
 double cycle;
 double Blue {get{return cycle<=20?cycle/20:(25-cycle)/5;}}
 bool Ready {get{return cycle==20&&!draining&&eggs<10;}}
 // On a valid lay the stored charge starts counting down.
 bool draining;
 void EggClock(double dt){
  if(draining){
   cycle+=dt;
   if(cycle>=25-1e-9){cycle=Math.Max(0,cycle-25);draining=false;}
  }else cycle=Math.Min(20,cycle+dt*(air?2:1));
  if(!draining&&cycle>20-1e-9)cycle=20;
 }
 string SwarmFile {get{return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Saved","Swarm.txt");}}
 void LoadSwarm(){
  try{if(File.Exists(SwarmFile))swarm=Math.Max(0,int.Parse(File.ReadAllText(SwarmFile).Trim()));saveSwarm=true;}
  catch(Exception){saveSwarm=false;}
 }
 static int Choices(int n){return 1+(n>=3?1:0)+(n>=6?1:0)+(n==10?1:0);}
 void Hatch(){
  if(royal){royal=false;Reset();health=.5;return;}
  deathFrame=0;exposure=tension=0;hitFrame=12000;pulse=1;
  brood=eggs;swarm+=brood;eggs=0;picks=Choices(brood);chosenMask=0;mutation=0;
  cycle=0;draining=false;royal=brood==10;
  if(saveSwarm&&brood>0){
   try{
    Directory.CreateDirectory(Path.GetDirectoryName(SwarmFile));
    File.WriteAllText(SwarmFile,swarm.ToString());
   }catch(IOException){saveSwarm=false;}catch(UnauthorizedAccessException){saveSwarm=false;}
  }
  generation++;if(evolution)OpenDraft();Reset();choosing=true;
 }
 string ChoiceText(){
  string[] titles={"Swiftwing    +12% speed","Carapace    Longer life and softer impacts","Reflex    +20% acceleration","Whisper    Slower sight and sound detection"};
  string s="GENERATION "+generation+"     /     "+brood+" sacs     /     "+picks+" picks left\n";
  s+=royal?"ROYAL HATCH    One rescue this life":"Extra picks at 3, 6 and 10 sacs";
  for(int i=0;i<4;i++)s+="\n"+((chosenMask&(1<<i))!=0?"[+] ":padUsed&&i==mutation?">  ":"")+(i+1)+"    "+titles[i]+"    Lv "+traits[i];
  s+="\n\nSwarm "+swarm+"    /    +"+Math.Min(50,swarm)+"% flight endurance";
  s+="\n"+(!saveSwarm?"Session only":swarm<5?"5 sacs unlock faster healing":swarm<15?"Healing unlocked. At 15, quieter wings":swarm<30?"Quiet wings unlocked. At 30, longer Skeeter-Time":"Healing, quiet wings and extended Skeeter-Time unlocked");
  return s+"\n"+(padUsed?"D-pad selects    /    A confirms":"Press 1 - 4 to inherit a trait");
 }
}
