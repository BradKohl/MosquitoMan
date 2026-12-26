using System;
using System.IO;
partial class Flight {
 int swarm,brood,picks=1,chosenMask;
 bool saveSwarm,royal,draining;
 double cycle;
 double Blue {get{return cycle<=20?cycle/20:(25-cycle)/5;}}
 bool Ready {get{return cycle==20&&!draining&&eggs<10;}}
 void EggClock(double dt){
  if(!draining)cycle=Math.Min(20,cycle+dt*StarPower*(Exotic(9)?2:1)*(air?2:1));
  if(!draining&&cycle>20-1e-9)cycle=20;
 }
 string SwarmFile {get{return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Saved","Swarm.txt");}}
 void LoadSwarm(){
  try{if(File.Exists(SwarmFile))swarm=Math.Max(0,int.Parse(File.ReadAllText(SwarmFile).Trim()));saveSwarm=true;}
  catch(Exception){saveSwarm=false;}
 }
 static int Choices(int n){return 1+(n>=3?1:0)+(n>=6?1:0)+(n==10?1:0);}
 string predatorName="Bird";
 string[] fatality;
 readonly System.Collections.Generic.List<System.Drawing.Point[]> strokes=new System.Collections.Generic.List<System.Drawing.Point[]>();
 void RecordDeath(){
  string key=cause=="Predator"?predatorName:cause;
  fatality=null;strokes.Clear();
  string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","fatalities.txt");
  if(!File.Exists(file))return;
  foreach(string row in File.ReadAllLines(file)){
   if(!row.StartsWith(key+"|",StringComparison.Ordinal))continue;
   var parts=row.Split('|');if(parts.Length!=4)return;
   fatality=parts;
   foreach(string path in parts[3].Split(';')){
    var values=Array.ConvertAll(path.Split(' '),int.Parse);
    var points=new System.Drawing.Point[values.Length/2];
    for(int i=0;i<points.Length;i++)points[i]=new System.Drawing.Point(values[i*2]+38,values[i*2+1]+440);
    strokes.Add(points);
   }
   break;
  }
 }
 // Vitals are stored as fractions. Extra capacity scales incoming costs, not recovery time.
 int inheritedEggs;
 readonly double[] rankBonus=new double[4],geneBonus=new double[11];
 double Reserve{get{return 1+.005*EggCount+.02*starsFound.Count;}}
 double FlightGain{get{return 1+.0025*EggCount;}}
 double HatchBonus{get{return inheritedEggs*.005;}}
 double Rank(int index){return (traits[index]+rankBonus[index])*StarPower;}
 double Power(int gene){return (1+geneBonus[gene])*StarPower;}
 void Hatch(){
  if(royal){royal=false;Reset();health=.5;cause="Hunger";return;}
  NewBrood();SaveStats();SampleFlight(0,true);
  RecordDeath();
  deathFrame=0;exposure=tension=0;hitFrame=12000;pulse=1;
  inheritedEggs=EggCount;brood=eggs;swarm+=brood;eggs=0;picks=Choices(brood);chosenMask=0;mutation=0;
  cycle=0;laid=0;draining=false;royal=brood==10;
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
