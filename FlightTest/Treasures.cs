using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Flight{
 class CacheBox{public V p;public int zone;public bool open;}
 readonly List<CacheBox> chests=new List<CacheBox>();
 readonly List<string[]> relicGenes=new List<string[]>();
 readonly string[] grades={"COMMON","RARE","EPIC","LEGENDARY"};
 readonly int[] gemColors={0x86ebb6,0x69d3ff,0xd09bff,0xffcd61};
 readonly int[] odds={11,6,3,1};
 readonly Random lootRng=new Random();
 readonly List<int> offer=new List<int>();
 int libraryMask,equipped,treasuresOpened,stacks,lootCursor;
 bool inheritPending,nearGround;
 CacheBox unopened;
 double afterTime,coolBurn,cloak,tapBoost=-20;
 bool prevBoost;
 readonly string[] fusions={"Jetstream","Vanishing Act","Crimson Tide","Photosynthesis","Winter Sleep"};
 readonly string[] synergy={"Longer afterburner","Silent while cloaked","Faster feeding","Double solar charge","Halt cold drain at rest"};
 readonly int[,] partners={{0,5},{1,6},{2,12},{3,14},{4,7}};
 bool Exotic(int i){return (equipped&(1<<i))!=0;}
 bool Combo(int i){return Exotic(partners[i,0])&&Exotic(partners[i,1]);}
 int FusionFor(int gene){
  for(int i=0;i<5;i++)if((gene==partners[i,0]&&Exotic(partners[i,1]))||(gene==partners[i,1]&&Exotic(partners[i,0])))return i;
  return -1;
 }
 void ReadTreasures(){
  string folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard");
  foreach(string line in File.ReadLines(Path.Combine(folder,"exotics.csv")))relicGenes.Add(line.Split(','));
  foreach(string line in File.ReadLines(Path.Combine(folder,"chests.csv"))){
   var a=line.Split(',');
   chests.Add(new CacheBox{zone=int.Parse(a[0]),p=new V(double.Parse(a[1]),double.Parse(a[2]),double.Parse(a[3]))+Z*.14});
  }
 }
 CacheBox CloseChest(){
  foreach(var box in chests)if(!box.open&&(pos-box.p).Len<.78){
   bool blocked=false;
   foreach(var b in nearby)if(!b.pine&&b.waste==null&&b.grid==null&&b!=riding&&b.kind!="water"&&Entry(b,pos,box.p-pos)<.97){blocked=true;break;}
   if(!blocked)return box;
  }
  return null;
 }
 void DealExotics(CacheBox box){
  unopened=box;offer.Clear();lootCursor=0;
  int regional=box==null?-1:box.zone+4;
  if(regional>=0&&!Exotic(regional))offer.Add(regional);
  while(offer.Count<3){
   List<int> pool=new List<int>();
   for(int i=0;i<relicGenes.Count;i++){
    if(Exotic(i)||offer.Contains(i)||(box==null?(libraryMask&(1<<i))==0:i>=9))continue;
    int weight=box==null?1:odds[int.Parse(relicGenes[i][1])];
    for(int j=0;j<weight;j++)pool.Add(i);
   }
   if(pool.Count==0)break;
   offer.Add(pool[lootRng.Next(pool.Count)]);
  }
  for(int i=offer.Count-1;i>0;i--){int pick=lootRng.Next(i+1),g=offer[pick];offer[pick]=offer[i];offer[i]=g;}
 }
 void OpenBox(CacheBox box){
  DealExotics(box);
  if(offer.Count==0){if(box!=null){box.open=true;treasuresOpened++;health=energy=1;ShowNote("Fully adapted  /  Reserves restored");SaveStats();}return;}
  Overlay(2);
 }
 void TakeExotic(int index){
  if(index<0||index>=offer.Count)return;
  int id=offer[index];int fusion=FusionFor(id);
  equipped|=1<<id;libraryMask|=1<<id;
  if(unopened!=null){unopened.open=true;treasuresOpened++;}
  unopened=null;offer.Clear();SaveStats();Overlay(0);
  ShowNote(relicGenes[id][0]+(fusion<0?"   /   "+relicGenes[id][2]:"   +   "+fusions[fusion]+"   /   "+synergy[fusion]),4);
 }
 void NewBrood(){
  equipped=stacks=0;cloak=coolBurn=afterTime=0;tapBoost=-20;prevBoost=false;
  foreach(var chest in chests)chest.open=false;
  inheritPending=libraryMask!=0;BreakTrip();
 }
 void PowerTick(double dt,bool boosting){
  cloak-=dt;afterTime-=dt;coolBurn-=dt;
  if(boosting&&!prevBoost&&air&&Exotic(5)){
   if(flightClock-tapBoost<.4&&coolBurn<=0){
    afterTime=Combo(0)?2.4:1.35;coolBurn=6;ShowNote("Afterburner!",1);
   }
   tapBoost=flightClock;
  }
  prevBoost=boosting;nearGround=false;
  if(Exotic(0)||Exotic(17)){
   foreach(var b in nearby){
    V d=b.p-pos,n;
    if(Math.Abs(d.x)>b.bounds.x+.6||Math.Abs(d.y)>b.bounds.y+.6||Math.Abs(d.z)>b.bounds.z+.6)continue;
    if(b.Gap(pos,out n)<.58){nearGround=true;break;}
   }
  }
 }
 double ExoticSpeed(){return (Exotic(0)&&nearGround?1.38:1)*(1+.09*stacks)*(afterTime>0?1.85:1);}
 void ExoticDash(){
  if(Exotic(1))cloak=2;
  if(Exotic(6)){echo=3;lure=pos;}
  if(Exotic(8)&&air){
   V ray=vel.Unit*1.8;
   double f=1;
   foreach(var b in nearby){
    if((pos-b.p).Len>b.bounds.Len+2)continue;
    if(b.grid!=null||b.waste!=null){V n;for(int j=1;j<=90;j++)if(b.Gap(pos+ray*(j/90.0),out n)<.04){f=Math.Min(f,j/90.0);break;}}
    else f=Math.Min(f,Entry(b,pos,ray));
   }
   pos+=ray*Math.Max(0,f-.035);dodge=0;vel=vel.Unit*2;continuous=false;
  }
 }
 void VesselLaunch(){
  if(Exotic(2))stacks=Math.Min(5,stacks+1);
  if(flow==1&&!capillary)return;
  V away=normal;Lift();kick=.46;vel=away*2.4;dodge=.12;grace=.2;riding=feet=null;pitch=.12;space=armed=tap=false;
  ShowNote("Full   /   Taking flight",1.1);
 }
 void ChestBlock(V p,V h,int color){
  V x=new V(h.x,0,0),y=new V(0,h.y,0),z=Z*h.z;
  for(int i=0;i<3;i++){
   for(int s=-1;s<=1;s+=2){
    V c=p+z*s;ColorOf(color,(i==0?1.2:i==1?.85:.64)*(s==1?1:.93));
    Tri(c-x-y,c+x-y,c+x+y);Tri(c-x-y,c+x+y,c-x+y);
   }
   V tmp=x;x=y;y=z;z=tmp;
  }
 }
 void DrawChests(V eye,V side,V above){
  glBegin(4);
  foreach(var b in chests){
   V p=b.p;if((eye-p).Len>25)continue;
   ChestBlock(p-Z*.04,new V(.205,.132,.093),0x643338);
   ChestBlock(p+Z*.047,new V(.218,.143,.014),0xffbd48);
   ChestBlock(p+(b.open?new V(0,.125,.14):Z*.102),b.open?new V(.21,.032,.1):new V(.21,.136,.045),0x9a4936);
   for(int j=-1;j<=1;j+=2){
    ChestBlock(p+new V(.142*j,0,0),new V(.018,.147,.142),0xffc359);
    ChestBlock(p+new V(0,.15*j,.028),new V(.036,.01,.037),0x76ffff);
   }
   if(!b.open){
    V jewel=p+Z*(.29+.032*Math.Sin(3*flightClock));
    Glow(jewel,side,above,.26,0xffb030,.5);
    StarShape(jewel,side,above,.071,flightClock,1);
   }
  }
  glEnd();
 }
}
