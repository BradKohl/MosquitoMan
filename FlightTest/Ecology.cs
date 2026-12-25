using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
partial class Flight {
 class Animal {
  public int id,count,group,diet,mood,hunt=-1,pal=-1;
  public string kind;
  public double range,speed,reach,height,sense,meal,rest,hide,safe,bite=-1,panic,heard,greet,solitude,until,fear;
  public bool occupied;
  public V p,shift,motion,goal;
  public double[] link;
 }
 class Habitat {
  public Animal[] animals;
  public int n,chases,catches,greetings,lastHunter;
  public double last=-1,think,lastCatch=-100;
  public Habitat(List<Performer> cast){
   string[] rows=File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","ecology.csv"));
   n=rows.Length;animals=new Animal[n];
   if(n!=cast.Count)throw new InvalidDataException("Wildlife count");
   for(int i=0;i<n;i++){
    string[] d=rows[i].Split(',');var actor=cast[i];
    if(int.Parse(d[0])!=actor.id)throw new InvalidDataException("Wildlife ID");
    animals[i]=new Animal{id=actor.id,count=actor.count,sense=actor.radius,kind=d[1],group=int.Parse(d[2]),diet=int.Parse(d[3]),range=double.Parse(d[4]),speed=double.Parse(d[5]),reach=double.Parse(d[6]),height=double.Parse(d[7]),link=new double[n]};
   }
  }
// The decision pass uses metres and simulation seconds in both renderers.
 void Think(double t,V player){
  for(int i=0;i<n;i++){
   var a=animals[i];
   if(t<a.hide)continue;
   int food=-1,enemy=-1,pal=-1;
   double mealScore=0,alarm=0,friendScore=0;
   double hunger=a.diet==0?0:Math.Min(1,(t-a.meal)/28);
   for(int j=0;j<n;j++){
    if(i==j)continue;
    var b=animals[j];
    if(t<b.hide)continue;
    V delta=b.p-a.p;
    double sq=delta.Dot(delta);
    if(sq>144)continue;
    double d=Math.Sqrt(sq);
    double bond=a.link[j];
    if((a.diet&b.group)!=0&&hunger>.5&&t>=a.rest&&t>=b.safe){
     double reach=a.range+1.35;
     if(a.range==0)reach=a.height+.85;
     double score=reach-d+.24*bond+(a.hunt==j?.7:0);
     if(score>mealScore&&d<reach){food=j;mealScore=score;}
    }
    if((b.diet&a.group)!=0){
     double danger=(b.hunt==i?2.5:.78)+Math.Max(0,-bond)*.83-d;
     if(danger>alarm){alarm=danger;enemy=j;}
    }else if((a.diet&b.group)==0&&d<Math.Min(a.sense,b.sense)&&d>.1){
     double affection=1-d/a.sense+.34*bond+(a.kind==b.kind?.28:0);
     if(affection>friendScore){friendScore=affection;pal=j;}
    }
   }
   V away=a.p-player;
   double buzz=away.Len;
   if(buzz<.35&&t>a.heard){
    a.fear=Math.Min(1,a.fear+.035);a.heard=t+6;
   }
   int previous=a.hunt;
   if(previous>=0&&food<0)a.rest=t+2.6;
   a.hunt=-1;a.pal=-1;
   V want=new V();
   if(t<a.panic||buzz<.19+1.32*a.fear){
    want=away.Unit*(a.range+a.height);a.mood=3;
   }else if(enemy>=0){
    var foe=animals[enemy];
    if(foe.hunt==i)a.link[enemy]=Math.Max(-4,a.link[enemy]-.06);
    want=(a.p-foe.p).Unit*(a.range+a.height);a.mood=2;
   }else if(food>=0){
    var prey=animals[food];
    if(previous!=food){a.until=t+4.2;chases++;}
    if(t>=a.until){
     a.rest=t+5;a.mood=0;
    }else{
     a.hunt=food;a.mood=1;
     V diff=prey.p-a.p;
     want=a.shift+diff;
     if(diff.Len<a.reach&&!prey.occupied&&t>=prey.safe){
      a.rest=t+7;a.hunt=-1;a.mood=4;
      a.link[food]=Math.Min(4,a.link[food]+1);
      prey.link[i]=-4;prey.safe=t+42;prey.panic=-1;
      if(prey.group==16||prey.group==64){prey.safe=t+22;prey.mood=2;}
      else {prey.hide=t+12+(prey.id%9);a.meal=t;catches++;lastHunter=i;lastCatch=t;}
     }
    }
   }else if(t<a.rest){a.mood=4;}
   else if(pal>=0&&t>=a.solitude){
    var other=animals[pal];
    a.pal=pal;a.mood=5;
    V gap=other.p-a.p;
    double spacing=.55+Math.Min(.8,a.reach+other.reach);
    want=a.shift+gap.Unit*(gap.Len-spacing)*.47;
    if(t>=a.greet&&other.pal==i&&gap.Len<2.8){
     a.link[pal]=Math.Min(4,a.link[pal]+.5);
     other.link[i]=Math.Min(4,other.link[i]+.5);
     a.greet=t+7;other.greet=t+7;
     a.solitude=t+2.4;other.solitude=t+2.4;
     greetings++;
    }
   }else{
    a.mood=0;
    double phase=t*.35+a.id*2.399;
    want=new V(Math.Cos(phase),Math.Sin(phase*.73),0)*(.22*a.range);
   }
   double h=want.z;want.z=0;
   if(want.Len>a.range)want=want.Unit*a.range;
   want.z=Math.Max(-a.height,Math.Min(a.height,h));
   if(a.group==4||a.range==0)want.z=Math.Max(.19-a.p.z+a.shift.z,want.z);
   if(a.range==0&&a.height==0)want.z=0;
   a.goal=want;
  }
 }
 public void Advance(double t,V player){
  double dt=t-last;
  if(last<0||dt<0||dt>1){
   for(int i=0;i<n;i++){
    var a=animals[i];
    a.shift=new V();a.goal=new V();a.motion=new V();
    a.bite=-1;a.hunt=-1;a.pal=-1;a.hide=-1;a.rest=-1;a.safe=-1;a.panic=-1;a.heard=-1;
    a.meal=t-(a.id%29);a.greet=t;a.solitude=t;a.mood=0;
   }
   dt=0;think=t;lastCatch=-100;
  }
  last=t;
  if(t>=think){Think(t,player);think=t+.099;}
  for(int i=0;i<n;i++){
   var a=animals[i];
   if(t<a.hide){a.shift=new V();a.motion=new V();a.goal=new V();continue;}
   V dv=a.goal-a.shift;
   double pace=a.speed*(a.mood==1?1.36:a.mood==2||a.mood==3?1:.43);
   V target=dv.Unit*Math.Min(dv.Len*3.8,pace);
   a.motion=a.motion+(target-a.motion)*(1-Math.Exp(-dt*9));
   a.shift=a.shift+a.motion*dt;
  }
 }
 public void Bite(int track,double t,bool artery){
  for(int i=0;i<n;i++){
   var a=animals[i];
   if(track<a.id||track>=a.id+a.count||t<a.bite)continue;
   a.bite=t+2;a.fear=Math.Min(1,a.fear+(artery?.61:.34));
   a.panic=t+2+2*a.fear;
   for(int j=0;j<n;j++){
    var witness=animals[j];
    if(j!=i&&witness.link[i]>0&&(witness.p-a.p).Len<3.2)
     witness.fear=Math.Min(1,witness.fear+.09);
   }
  }
 }
  public void Save(string path){
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   using(var writer=new StreamWriter(path+".tmp",false,new System.Text.UTF8Encoding(false))){
    writer.WriteLine("Habitat-1");
    foreach(var a in animals){
     writer.WriteLine(a.id+","+a.kind+",0,"+a.fear.ToString("F5",CultureInfo.InvariantCulture));
     for(int j=0;j<n;j++)if(a.link[j]!=0)writer.WriteLine(a.id+","+a.kind+","+animals[j].id+","+a.link[j].ToString("F5",CultureInfo.InvariantCulture));
    }
   }
   if(File.Exists(path))File.Replace(path+".tmp",path,null);else File.Move(path+".tmp",path);
  }
  public void Load(string path){
   if(!File.Exists(path))return;
   string[] rows=File.ReadAllLines(path);
   if(rows.Length==0||rows[0]!="Habitat-1")return;
   var ids=new Dictionary<int,int>();
   for(int i=0;i<n;i++)ids.Add(animals[i].id,i);
   foreach(string line in rows){
    var d=line.Split(',');int key,i,to,j;double value;
    if(d.Length!=4||!int.TryParse(d[0],out key)||!ids.TryGetValue(key,out i)||animals[i].kind!=d[1]||!int.TryParse(d[2],out to)||!double.TryParse(d[3],NumberStyles.Float,CultureInfo.InvariantCulture,out value)||!(Math.Abs(value)<=4))continue;
    if(to==0)animals[i].fear=Math.Max(0,Math.Min(1,value));
    else if(ids.TryGetValue(to,out j))animals[i].link[j]=value;
   }
  }
 }
 Habitat habitat;
 string habitatFile;
 double nextSave=30,seenHunt=-100;
 void WildlifeSave(bool load){
  if(habitatFile==null)return;
  try{if(load)habitat.Load(habitatFile);else habitat.Save(habitatFile);}
  catch(IOException){ShowNote("Wildlife memory   /   session only");habitatFile=null;}
  catch(UnauthorizedAccessException){ShowNote("Wildlife memory   /   session only");habitatFile=null;}
 }
 void MemoryTest(){
  var world=new Habitat(wildlife);
  var pack=world.animals;
  for(int i=0;i<pack.Length;i++)pack[i].p=new V(100*i,0,0);
  int hunter=Array.FindIndex(pack,a=>a.kind=="frog"),food=Array.FindIndex(pack,a=>a.kind=="damselfly");
  int dog=Array.FindIndex(pack,a=>a.kind=="dog"),cat=Array.FindIndex(pack,a=>a.kind=="cat");
  V far=new V(-10,0,0);world.Advance(0,far);
  pack[hunter].meal=-40;pack[food].p=pack[hunter].p+Z*.6;pack[cat].p=pack[dog].p+Z;
  world.Advance(.1,far);Check(pack[hunter].hunt==food,"hungry hunter");
  world.Advance(.2,far);Check(pack[food].mood==2,"prey flight");
  pack[food].p=pack[hunter].p;pack[food].occupied=true;world.Advance(.3,far);
  Check(world.catches==0,"mounted prey protected");
  pack[food].occupied=false;world.Advance(.4,far);
  Check(world.catches==1&&pack[food].hide>10&&pack[hunter].meal==.4,"catch and satiation");
  world.Bite(pack[dog].id+1,.42,true);world.Advance(.5,far);
  Check(pack[cat].fear>0&&pack[dog].mood==3,"learn from another animal");
  string temp=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString()+".habitat");
  try{
   world.Save(temp);world.Save(temp);
   var fresh=new Habitat(wildlife);fresh.Load(temp);
   Check(fresh.animals[food].link[hunter]<0&&fresh.animals[dog].link[cat]>0&&fresh.animals[dog].fear>.6,"relationship reload");
   for(int i=0;i<pack.Length;i++)fresh.animals[i].p=new V(i*100,0,0);
   fresh.Advance(0,fresh.animals[dog].p+Z*.8);
   Check(fresh.animals[dog].mood==3,"remembered swarm alarm");
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 void HabitatTick(double t){
  for(int i=0;i<wildlife.Count;i++){
   var a=wildlife[i];var s=habitat.animals[i];
   s.p=a.point+s.shift;s.occupied=riding!=null&&riding.track>=a.id&&riding.track<a.id+a.count;
  }
  habitat.Advance(t,pos);
  for(int i=0;i<wildlife.Count;i++){
   var a=wildlife[i];var s=habitat.animals[i];
   V offset=t<s.hide?Z*(-400):s.shift;
   for(int j=0;j<a.count;j++)motions[a.id+j].gesture=new Pose{delta=offset};
   if(t<s.hide){a.start=-100;continue;}
   if(s.mood!=a.previousMood&&s.mood>=1&&s.mood<=3)a.Begin(t,s.mood==1?1:2,s.motion.Unit);
   a.previousMood=s.mood;
  }
  if(habitatFile!=null&&t>=nextSave){WildlifeSave(false);nextSave=t+30;}
  if(habitat.lastCatch>seenHunt){
   seenHunt=habitat.lastCatch;var hunter=habitat.animals[habitat.lastHunter];
   if(heat&&messageTime<=0&&(hunter.p-pos).Len<7)ShowNote("SNAP!   /   "+hunter.kind+" caught dinner",1.6);
  }
 }
}
