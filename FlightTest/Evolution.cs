using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
partial class Flight {
 // Adjacent genes pair up. Rank two of Pinhead uses the same slot.
 readonly string[] genes={"Pinhead","Velvet","Heavywing","Springtail","Echo","Threadlight","Undertow","Mimic","Second Skin","Pinhead II","Dreamdust"};
 readonly string[] effects={"75% size, smaller meals, more drift","Quiet at low speed until you boost","Resist wind, louder wings","Chain three lifts, then chirp","Dash leaves a lure, double cooldown","Reveal webs, shorter aura range","Speed burst off water, louder wake","Hide after a second at rest","Escape one swat, lose the meal","55% size, fit the smallest seams","A meal briefly lulls a nearby guard"};
 readonly string[] hybrids={"Mote","Slingshot","Puppeteer","Mirror"};
 readonly string[] powers={"Silent precision flight","Charge on wood, jump to launch","Dash casts a lure beyond nearby web","Vanish on still water"};
 List<int> build=new List<int>();
 int[] cards=new int[3];
 int draft,page,rerolls,replace=-1,protectedSlot=-1,bonus,firstHabitat=-1,route=-1,chain,record,locations;
 bool evolution,skin,nightRun,founderBonus;
 string cause="Hunger",banner="";
 double messageTime,still,charge,echo,wake,noiseBurst,chainTime,guardTime,evening,trailTime,trailTick;
 V lure,lastDeath;
 List<V> path=new List<V>(),oldPath=new List<V>();
 bool Has(int i){return build.Contains(i)||i==0&&build.Contains(9);}
 bool Pair(int i){return Has(i*2)&&Has(i*2+1);}
 double BodyScale{get{return Has(9)?.55:Has(0)?.75:1;}}
 double R{get{return .012*BodyScale;}}
 double length{get{return .026*BodyScale;}}
 string JournalFile{get{return Path.Combine(Path.GetDirectoryName(SwarmFile),"Lineage.txt");}}
 void StartEvolution(){
  if(saveSwarm&&File.Exists(JournalFile))try{int.TryParse(File.ReadAllText(JournalFile),out record);}catch(IOException){}
  if(record<0)record=0;
  evolution=true;draft=1;choosing=true;Deal();
 }
 void ShowNote(string text,double duration=3){banner=text;messageTime=duration;}
 void Deal(){
  mutation=0;replace=-1;
  if(draft==1){
   int[] starter={0,1,2,3,4,5,6,7,8};
   for(int j=0;j<3;j++)cards[j]=starter[page*3+j];
   return;
  }
  List<int> pool=new List<int>();
  Action<int> add=i=>{if(!Has(i)&&!pool.Contains(i)&&(i!=9||Has(0)))pool.Add(i);};
  if(page==0){
   if(bonus>0&&firstHabitat>=0)add(firstHabitat);
   add(cause=="Swat"?1:cause=="Silk"?5:cause=="Impact"?3:cause=="Predator"?4:0);
   foreach(int g in build)if(g<8||g==9)add(g==9?1:g^1);
   if(Has(0))add(9);
   if(firstHabitat>=0)add(firstHabitat);
   if(learned>0)add(10);
  }
  for(int i=0;i<11;i++)add((generation*3+page*5+i)%11);
  for(int j=0;j<3;j++)cards[j]=pool[j];
 }
 void ChangeHand(){
  if(draft==1){page=(page+1)%3;Deal();}
  else if(draft==2&&rerolls>0){rerolls--;page++;Deal();}
 }
 string Active(){
  string s="";
  foreach(int g in build)s+=(s==""?"":" + ")+genes[g];
  for(int i=0;i<4;i++)if(Pair(i))s+="   /   "+hybrids[i];
  return s==""?"Unadapted":s;
 }
 string DraftText(){
  bool swap=draft==3;
  string s=draft==1?"FOUNDER    /    Choose your first trait":draft==4?"FIELD JOURNAL":cause.ToUpperInvariant()+"    /    "+brood+" sacs    /    Generation "+generation;
  s+="\n"+Active()+"\n";
  if(draft==4){
   for(int i=0;i<4;i++)s+="\n"+(Pair(i)?"* ":"")+hybrids[i]+" = "+genes[2*i]+" + "+genes[2*i+1]+"\n"+powers[i];
   s+="\nDiscovered "+Known()+" of 11 traits";return s+"\n"+(nightRun?"Dawn in "+(int)evening+"s     "+CountSites()+"/3 nurseries":"F4 starts an 18-minute nursery challenge")+"    /    I or B to return";
  }
  if(swap)s+="\nChoose a trait to replace with "+genes[replace];
  for(int i=0;i<(swap?4:3);i++){
   int g=swap?build[i]:cards[i];
   s+="\n"+(i==mutation?"> ":"")+(i+1)+"    "+genes[g]+"    "+effects[g];
   if(swap&&protectedSlot==i)s+="   [locked]";
   if(!swap&&g<8)s+="\n"+(Has(g^1)?"Activates ":"Pair with "+genes[g^1]+" for ")+hybrids[g/2]+"    /    "+powers[g/2];
  }
  return s+"\n\n"+(swap?"B or Backspace to cancel   "+(brood>=4?"P / Y locks a slot":""):"4 or X    "+(draft==1?"More founders":rerolls>0?"Reroll ("+rerolls+")":"Skip"))+"\n1 - 4 or D-pad and A";
 }
 void CancelSwap(){if(draft==3){draft=2;mutation=0;}else if(draft==4){draft=0;choosing=false;}}
 void PickGene(int i){
  if(i<0||i>3||draft==4)return;
  bool start=draft==1;
  if(i==3&&draft!=3){
   if(start||rerolls>0){ChangeHand();return;}
   draft=0;mutation=0;if(founderBonus){founderBonus=false;choosing=false;guardTime=2;}return;
  }
  int g=draft==3?replace:cards[i];
  if(draft==3){if(i==protectedSlot)return;build[i]=g;}
  else if(g==9)build[build.IndexOf(0)]=9;
  else if(build.Count<4)build.Add(g);
  else{replace=g;draft=3;mutation=0;return;}
  geneBonus[g]=start||founderBonus?0:HatchBonus;
  record|=1<<g;
  SaveJournal();
  skin=Has(8);mutation=0;page=0;
  ShowNote(g<8&&Pair(g/2)?hybrids[g/2]+"   /   "+powers[g/2]:genes[g]+"   /   "+effects[g],5);
  if(start&&(record&2048)!=0){founderBonus=true;draft=2;Deal();return;}
  if(!start&&bonus>0){bonus--;draft=2;Deal();return;}
  draft=0;choosing=!start&&!founderBonus;founderBonus=false;
  if(start||!choosing)guardTime=2;
 }
 void OpenDraft(){
  lastDeath=pos;oldPath=new List<V>(path);path.Clear();trailTime=6;
  draft=2;page=0;protectedSlot=-1;rerolls=CashRelics()+(brood>=2?1:0);bonus=brood>=7?1:0;
  Deal();firstHabitat=-1;skin=Has(8);guardTime=2;echo=wake=noiseBurst=0;
 }
 void SaveJournal(){
  if(saveSwarm)try{Directory.CreateDirectory(Path.GetDirectoryName(JournalFile));File.WriteAllText(JournalFile,record.ToString());}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 int Known(){int n=0;for(int i=0;i<11;i++)if((record&(1<<i))!=0)n++;return n;}
 int CountSites(){int n=0;for(int i=0;i<10;i++)if((locations&(1<<i))!=0)n++;return n;}
 void Nursery(V c){
  int i=c.y< -238?9:c.y< -90?8:c.z>8?6:c.y>40&&c.x< -12&&c.x> -20?7:c.z< -1?5:c.x<-25?2:c.x<0?1:c.x>25?4:c.x>12?3:0;
  if(firstHabitat<0)firstHabitat=new[]{6,1,5,3,4,7,2,6,2,4}[i];
  locations|=1<<i;
  if(nightRun&&CountSites()>=3){nightRun=false;record|=2048;SaveJournal();ShowNote("Migration complete   /   Bonus founder trait",7);}
 }
 void Tour(){
  route=(route+1)%3;pos=new[]{new V(7.78,.52,1.68),new V(-3.29,-5,.72),new V(14.26,0,.148)}[route];
  vel=new V();up=normal=Z;air=true;fall=feeding=space=armed=false;heading=new V(route==0?1:-1,0,0);pitch=0;
  ShowNote(new[]{"Screen   /   75%","Zipper   /   55%","Door   /   55%"}[route]+"    Hold Ctrl + W",5);
 }
 void EvolveTick(double dt){
  guardTime-=dt;echo-=dt;noiseBurst-=dt;wake-=dt;chainTime-=dt;messageTime-=dt;trailTime-=dt;
  if(nightRun&&(evening-=dt)<=0){nightRun=false;ShowNote("Dawn   /   "+CountSites()+" of 3 nurseries",6);}
  if((trailTick-=dt)<=0){trailTick=.15;path.Add(pos);if(path.Count>120)path.RemoveAt(0);}
  still=!air&&!fall&&vel.Len<.05?still+dt:0;
  if(Pair(1)&&riding!=null&&riding.kind=="wood"&&!air&&!fall){
   if(charge<1&&charge+dt>=1)ShowNote("Slingshot ready   /   Jump");charge+=dt;
  }else charge=0;
  if(K(Keys.ShiftKey)&&air&&vel.Len>2)noiseBurst=.65;
 }
 void DashGene(){
  guardTime=0;noiseBurst=.55;ExoticDash();
  if(!Has(4))return;
  cd=1.1;echo=2.5*Power(4);lure=pos;
  if(Pair(2))foreach(var b in nearby)if(b.kind=="spider"&&(b.p-pos).Len<4){lure=b.p+(b.p-pos).Unit*.75;break;}
 }
 double Noise(){if(cloak>0&&Combo(1))return 0;return BaseNoise()*(Exotic(15)?.5:1)*(Exotic(17)&&nearGround?.35:1);}
 double BaseNoise(){
  if(noiseBurst>0)return 1.3/StarPower;
  if(wake>0)return 1.45/StarPower;
  if(Pair(0)&&K(Keys.ControlKey))return 0;
  return 1/StarPower*(Has(1)&&vel.Len<2.2?.23/Power(1):1)*(Has(2)?1.4:1);
 }
 double SightFactor(){
  if(cloak>0)return 0;
  if(Pair(3)&&onPond&&still>.15)return 0;
  return BodyScale/StarPower/(Has(0)?Power(Has(9)?9:0):1)*(Has(7)&&still>=1/Power(7)?.13:1);
 }
 void Evade(){
  if(guardTime>0)return;
  if(!skin){if(!royal)swatFlash=.46;cause="Swat";health=0;return;}
  skin=false;full=feeding=false;Lift();vel=Z*2;guardTime=2*Power(8);ShowNote("Second Skin   /   Meal lost");
 }
 void DrawTrail(){
  if(trailTime>0){glBegin(1);ColorOf(0x66ffe4,1,Math.Min(.65,trailTime*.2));for(int i=1;i<oldPath.Count;i++){P(oldPath[i-1]);P(oldPath[i]);}glEnd();}
  if(echo>0){glBegin(1);ColorOf(0x60ddff,1,.8);for(int i=0;i<32;i++)for(int j=0;j<2;j++){double a=(i+j)*Pi/16;P(lure+new V(Math.Cos(a),Math.Sin(a),0)*(.1+.25*(echo%.6)));}glEnd();}
 }

 void EvolutionTest(){
  evolution=true;draft=1;choosing=true;Deal();PickGene(0);Check(BodyScale==.75&&!choosing,"founder");
  inheritedEggs=37;brood=3;generation=2;OpenDraft();Check(Array.IndexOf(cards,1)>=0&&Array.IndexOf(cards,9)>=0,"partner and specialization");
  PickGene(Array.IndexOf(cards,1));Check(Pair(0)&&Math.Abs(Power(1)-1.185)<1e-8,"Mote and partial clutch inheritance");inheritedEggs=0;geneBonus[1]=0;keys.Add(Keys.ControlKey);Check(Noise()==0,"mote silence");
  for(int stage=0;stage<3;stage++)for(int i=0;i<3;i++){
   build.Clear();if(stage!=0)build.Add(stage==1?0:9);
   Reset();route=i-1;Tour();V startPos=pos;keys.Add(Keys.W);choosing=false;
   for(int j=0;j<1500;j++)Step(.001);
   bool past=(pos-startPos).Dot(heading)>.34;
   Check(past==(stage==2||stage==1&&i==0),"gate "+i+" stage "+stage+" travel "+(pos-startPos).Len);
  }
  keys.Clear();build.Clear();route=-1;Reset();cycle=0;draining=false;EggClock(5);Check(Blue==.5,"air rate");air=false;EggClock(9.9);Check(!Ready,"mixed rate");EggClock(.1);Check(Ready,"mixed full");
  air=true;draining=true;cycle=22.5;EggClock(2.5);Check(Blue==.5,"paused lay in flight");draining=false;cycle=0;EggClock(10);Check(Ready,"flight full");
  build.AddRange(new int[]{2,3,4,5});charge=1;Jump();Check(air&&dodge>.2,"slingshot");
  pos=new V(-8,-.5,1.12);UpdateNearby();DashGene();Check(echo>0&&lure.y>0,"puppeteer");
  build.Clear();build.AddRange(new int[]{6,7,8,0});onPond=true;still=.18;Check(SightFactor()==0,"mirror");
  draft=2;brood=5;Deal();PickGene(0);Check(draft==3,"replacement");protectedSlot=1;PickGene(1);Check(draft==3,"lock");PickGene(2);Check(build.Count==4&&draft==0,"replacement commit");
  picks=1;chosenMask=0;Choose(1);Check(!choosing,"core boost after adaptation");build.Clear();build.Add(9);Reset();energy=.5;air=false;pos=new V(10.64,-.17,4.219+.0725+R);pitch=-1.5;Step(.002);clicked=true;Step(.002);Check(feeding,"small probe "+pos.z+" "+(feet==null?"null":feet.kind)+" "+canPierce+" "+air+" "+fall+" "+Aim.Dot(normal)+" "+vel.Len+" "+R+" "+choosing+" "+full+" "+space+" "+cd);
  sacSize.Add(.026);sacs.Add(new V());Check(Crowded(new V(.018,0,0))&&!Crowded(new V(.027,0,0)),"historic sac spacing");sacs.Clear();sacSize.Clear();
  build.Clear();nightRun=true;locations=record=0;Nursery(new V(2,2,0));Nursery(new V(-13,-1,0));Nursery(new V(-38,28,0));
  Check(!nightRun&&(record&2048)>0,"migration unlock");
  draft=1;page=0;choosing=true;Deal();PickGene(0);Check(choosing&&founderBonus,"founder bonus");PickGene(Array.IndexOf(cards,1));Check(!choosing&&Pair(0),"founder fusion");
  record=0;locations=0;build.Clear();evolution=false;draft=0;choosing=false;cycle=0;draining=false;guardTime=0;echo=0;messageTime=0;generation=1;Reset();
 }
}


