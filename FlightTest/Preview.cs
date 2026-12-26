using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
partial class Flight {
 double showcase;
 Bitmap portrait;
 // Resolve the highlighted row on copies. No picks, ranks or discoveries are spent here.
 int Projection(out double scale,out bool wide,out string label){
  var list=new List<int>(build);int[] ranks=(int[])traits.Clone();
  int i=mutation;
  label="Current form";
  if(draft==0&&(chosenMask&(1<<i))==0){
   ranks[i]++;label=new[]{"Swiftwing","Carapace","Reflex","Whisper"}[i];
  }else if(draft==3){
   if(i!=protectedSlot){list[i]=replace;label=genes[replace];}else label="Slot locked";
  }else if((draft==1||draft==2)&&i<3){
   int g=cards[i];label=genes[g];
   if(g==9&&list.Contains(0))list[list.IndexOf(0)]=9;
   else if(list.Count<4)list.Add(g);
   else label="Select slot to preview";
  }
  scale=list.Contains(9)?.55:list.Contains(0)?.75:1;wide=list.Contains(2);
  return Coat(list,ranks);
 }
 void RenderPortrait(){
  double scale;bool wide;string label;
  int key=Projection(out scale,out wide,out label);
  if(shellKey!=key)CompileInsect(key);
  const int n=288;
  if(portrait==null)portrait=new Bitmap(n,n,PixelFormat.Format24bppRgb);
  glViewport(0,0,n,n);glClearColor(.039f,.094f,.117f,1);glClear(16640);
  glEnable(2929);glDisable(2912);glEnable(3042);glBlendFunc(770,771);
  glMatrixMode(5889);glLoadIdentity();glOrtho(-35,35,35,-35,-80,80);
  glMatrixMode(5888);glLoadIdentity();glScaled(scale,scale,scale);
  glRotated(53,1,0,0);glRotated(showcase*34-32,0,0,1);
  glCallList(3);DrawProbe(0);glCallList(5);
  for(int s=-1;s<=1;s+=2){
   glPushMatrix();glTranslated(0,0,2);glRotated(s*(12+5*Math.Sin(showcase*3)),1,0,0);
   if(wide)glScaled(1,1.24,1);glCallList(3+s);glPopMatrix();
  }
  var data=portrait.LockBits(new Rectangle(0,0,n,n),ImageLockMode.WriteOnly,PixelFormat.Format24bppRgb);
  try{ReadPreview(0,0,n,n,32992,5121,data.Scan0);}finally{portrait.UnlockBits(data);}
 }
 [DllImport("opengl32",EntryPoint="glReadPixels")]static extern void ReadPreview(int x,int y,int w,int h,int format,int type,IntPtr data);
 void PreviewTest(){
  ClientSize=new Size(1100,650);Init();StartEvolution();
  using(var panel=new Inheritance(this)){
   for(int i=0;i<4;i++){
    mutation=i==3?0:i;showcase=i==3?2.3:0;
    RenderPortrait();Check(build.Count==0&&generation==1,"preview is non-destructive");
    using(var image=new Bitmap(1030,424)){panel.DrawToBitmap(image,new Rectangle(0,0,1030,424));image.Save("Preview"+i+".png");}
   }
  }
  cause="Silk";royal=false;Hatch();
  using(var deathPanel=new Inheritance(this)){
   Check(deathPanel.DesignHeight==520&&fatality[0]=="Silk","death report");
   deathPanel.Size=new Size(1030,520);
   RenderPortrait();
   using(var shot=new Bitmap(deathPanel.Width,deathPanel.Height)){
    deathPanel.DrawToBitmap(shot,deathPanel.ClientRectangle);shot.Save("LastFlight.png");
    foreach(string causeId in new[]{"Hunger","Swat","Impact","Frozen","Heatstroke","UV trap","Bug spray","Crocodile","Crab","Frog","Salt spray","Boundary","Bird","Bat","Glider","Lizard"}){
     predatorName=causeId;cause=(causeId=="Bird"||causeId=="Bat"||causeId=="Lizard"||causeId=="Glider")?"Predator":causeId;
     RecordDeath();Check(fatality[0]==causeId&&strokes.Count>0,"fatality "+causeId);
     deathPanel.DrawToBitmap(shot,deathPanel.ClientRectangle);
    }
   }
   draft=4;Check(deathPanel.DesignHeight==424,"no death in journal");
  }
  ReplayTest();
  draft=3;mutation=2;build.AddRange(new[]{0,1,3,4});replace=2;protectedSlot=-1;
  double size;bool wing;string name;
  int key=Projection(out size,out wing,out name);
  Check(wing&&size==.75&&build[2]==3,"projected replacement");
  build[2]=2;Check(key==Coat(),"projected colors match inheritance");
  protectedSlot=2;replace=6;Check(Projection(out size,out wing,out name)==key&&name=="Slot locked","protected preview");
 }
}

// A bounded pose history. No second scene draw, texture readback or file I/O in flight.
partial class Flight {
 sealed class FlightFrame {
  public V point,dir,axis,surface,speed,swat,offset;
  public double stamp,clock,anim,angle,jump,step,hand,size,hp,temp;
  public bool flying,dropping,wide,gold;
  public int coat;
  public Pose[] actors;
  public Pursuit[] defenses;
  public void Read(Flight g){
   point=g.pos;dir=g.heading;axis=g.up;surface=g.normal;speed=g.vel;swat=g.target;
   clock=g.flightClock;anim=g.time;angle=g.pitch;jump=g.kick;step=g.stridePhase;
   hand=g.threat;flying=g.air;dropping=g.fall;
  }
  public void Apply(Flight g){
   g.pos=point;g.heading=dir;g.up=axis;g.normal=surface;g.vel=speed;g.target=swat;
   g.flightClock=clock;g.time=anim;g.pitch=angle;g.kick=jump;g.stridePhase=step;
   g.threat=hand;g.air=flying;g.fall=dropping;
  }
 }
 const int HistorySize=152;
 readonly FlightFrame[] history=new FlightFrame[HistorySize];
 int historyEnd,historyCount,frameIndex=-1;
 double historyTime,replayStart=-1,replayFraction;
 bool recording,finished;
 Bitmap replayPicture;
 FlightFrame replayFrame;
 void ReplayTest(){
  Reset();choosing=false;StartRecording();pitch=0;heading=new V(1,0,0);up=Z;
  for(int j=0;j<=210;j++){
   flightClock=time=j*.02;Animate();pos=yard.Find(b=>b.kind=="spider").p+new V(-.03-(210-j)*.018,.18,0);UpdateNearby();SampleFlight(.02);
  }
  Check(historyTime-History(0).stamp>=2.94&&historyTime-History(0).stamp<=3.001,"three seconds");
  pos=yard.Find(b=>b.kind=="spider").p+new V(0,.18,0);guardTime=0;Predict(.001);Check(health==0&&cause=="Silk","web kill");
  Hatch();V spawn=pos;double frozen=flightClock;
  using(var panel=new Inheritance(this)){
   panel.Size=new Size(1030,panel.DesignHeight);
   Check(panel.Height==660,"replay layout");
   double duration=historyTime-History(0).stamp;
   foreach(double t in new[]{0,2.9,duration*2-.55,duration*2+.2,duration*2+.8}){
    PlayLastFlight(t);RenderPortrait();
    Check((pos-spawn).Len<1e-8&&flightClock==frozen&&glGetError()==0,"isolated playback");
    if(t==2.9)Check(Math.Abs(replayFraction-.5)<.03,"half speed");
    if(t>duration*2&&t<duration*2+.7)Check(frameIndex==historyCount-1,"impact hold");
    using(var shot=new Bitmap(panel.Width,panel.Height)){
     panel.DrawToBitmap(shot,panel.ClientRectangle);shot.Save("Replay"+(int)(t*10)+".png");
    }
   }
   Check(frameIndex<=1,"replay loop");
   if(System.Environment.GetEnvironmentVariable("MM_REPLAY_DEMO")=="1"){
    replayStart=-1;
    for(int i=0;i<=75;i++){
     showcase=i*.08;PlayLastFlight(showcase);RenderPortrait();
     using(var shot=new Bitmap(panel.Width,panel.Height)){
      panel.DrawToBitmap(shot,panel.ClientRectangle);shot.Save("FlightFrame"+i.ToString("000")+".png");
     }
    }
   }
   Reset();StartRecording();choosing=false;pos=new V(-14,-5.7,1.88);heading=new V(.88,.475,0).Unit;target=pos;
   guardTime=0;skin=royal=false;
   for(int k=0;k<17;k++){threat=.36-.02*k;SampleFlight(.02);}
   Evade();Check(health==0&&cause=="Swat","fatal swat");
   Hatch();PlayLastFlight(0);PlayLastFlight(.71);
   Check(History(frameIndex).hand>0&&glGetError()==0,"hand at impact");
   replayPicture.Save("SwatReplay.png");
  }
  StartRecording();Check(historyCount==0&&!finished,"clear previous generation");
  Console.WriteLine("Third-person replay, web hit, half speed, hold and reset passed");
 }
 void StartRecording(){
  historyCount=historyEnd=0;historyTime=0;frameIndex=-1;replayStart=-1;
  recording=true;finished=false;
 }
 FlightFrame History(int i){return history[(historyEnd+HistorySize-historyCount+i)%HistorySize];}
 void SampleFlight(double dt,bool final=false){
  if(!recording||finished)return;
  historyTime+=dt;
  if(historyCount>0&&!final&&historyTime-History(historyCount-1).stamp<1.0/48)return;
  var f=history[historyEnd]??(history[historyEnd]=new FlightFrame());
  f.Read(this);f.stamp=historyTime;f.size=BodyScale;f.wide=Has(2);f.gold=brood>=6;f.coat=Coat();
  f.hp=Math.Max(0,health);f.temp=bodyF;
  if(final&&cause=="Swat")f.hand=.0001;
  if(f.actors==null||f.actors.Length!=motions.Count)f.actors=new Pose[motions.Count];
  for(int i=1;i<motions.Count;i++)f.actors[i]=motions[i].current;
  if(f.defenses==null||f.defenses.Length!=campers.Count)f.defenses=new Pursuit[campers.Count];
  for(int i=0;i<campers.Count;i++){
   var a=campers[i].hunt;
   if(a.set||a.lit||flightClock-a.shot<1.7){
    var d=f.defenses[i]??(f.defenses[i]=new Pursuit());
    d.lit=a.lit;d.set=a.set;d.candle=a.candle;d.trap=a.trap;d.shot=a.shot;d.origin=a.origin;d.jet=a.jet;
   }else f.defenses[i]=null;
  }
  // Boom rises away from the surface even when looking straight down to feed.
  V side=up.Cross(heading),back=(air||fall)?Aim:heading;
  V wish=(back*(-.114)+side*.033+back.Cross(side)*.047)*f.size;
  f.offset=ReplayBoom(wish);
  if(f.offset.Len<.052*f.size) {
   V other=ReplayBoom((up*.098+side*.053-heading*.035)*f.size);
   if(other.Len>f.offset.Len)f.offset=other;
  }
  historyEnd=(historyEnd+1)%HistorySize;historyCount=Math.Min(historyCount+1,HistorySize);
  while(historyCount>1&&historyTime-History(0).stamp>3)historyCount--;
  if(final){finished=true;recording=false;frameIndex=-1;replayStart=-1;}
 }
 V ReplayBoom(V wish){
  double reach=wish.Len+.005,safe=1;
  foreach(var b in nearby){
   if(b.kind=="spider"||b.kind=="bird"||b.kind=="bat"||b.kind=="glider")continue;
   V d=pos-b.p;
   if(Math.Abs(d.x)>b.bounds.x+reach||Math.Abs(d.y)>b.bounds.y+reach||Math.Abs(d.z)>b.bounds.z+reach)continue;
   V n;
   for(int j=1;j<=safe*24;j++)if(b.Gap(pos+wish*(j/24.0),out n)<.003*BodyScale){safe=(j-1)/24.0;break;}
  }
  return wish*Math.Max(.28,safe);
 }
 void PlayLastFlight(double now){
  if(!finished||historyCount==0||draft==1||draft==4||founderBonus)return;
  if(replayStart<0)replayStart=now;
  double duration=historyTime-History(0).stamp;
  double seek=Math.Min(duration,((now-replayStart)%(duration*2+.78))*.5);
  replayFraction=duration>0?seek/duration:1;
  int i=historyCount-1;
  while(i>0&&History(i).stamp>History(0).stamp+seek+.000001)i--;
  if(i==frameIndex)return;
  var f=History(i);
  var saved=new FlightFrame();saved.Read(this);
  int tier=shoreTier;
  try{
   f.Apply(this);replayFrame=f;
   RenderLastFlight(f);frameIndex=i;
  }finally{saved.Apply(this);shoreTier=tier;replayFrame=null;}
 }
 void RenderLastFlight(FlightFrame f){
  const int w=384,h=216;
  if(replayPicture==null)replayPicture=new Bitmap(w,h,PixelFormat.Format24bppRgb);
  glViewport(0,0,w,h);glClearColor(.48f,.72f,.83f,1);glClear(16640);
  glMatrixMode(5889);glLoadIdentity();glFrustum(-.002,.002,-.001125,.001125,.002,500);
  glMatrixMode(5888);
  V eye=pos+f.offset,a=(f.offset*(-1)).Unit,s=up.Cross(a).Unit,u=a.Cross(s);
  glLoadMatrixd(new double[]{s.x,u.x,-a.x,0,s.y,u.y,-a.y,0,s.z,u.z,-a.z,0,-s.Dot(eye),-u.Dot(eye),a.Dot(eye),1});
  glEnable(2929);glEnable(2912);glFogf(2914,.017f);
  glCallList(palette+1);DrawCells(eye,a,s,u,w,h);Shore();DrawMotion();
  glDisable(2912);glEnable(3042);glBlendFunc(770,771);
  glBegin(4);DefenseArt(s,u);glEnd();
  DrawInsect(Aim,up.Cross(heading),Aim.Cross(up.Cross(heading)));
  glDisable(2929);
  glMatrixMode(5889);glLoadIdentity();glOrtho(0,w,h,0,-1,1);
  glMatrixMode(5888);glLoadIdentity();if(threat>0)Palm(w,h,s,u);
  var pixels=replayPicture.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format24bppRgb);
  try{ReadPreview(0,0,w,h,32992,5121,pixels.Scan0);}finally{replayPicture.UnlockBits(pixels);}
  replayPicture.RotateFlip(RotateFlipType.RotateNoneFlipY);
 }
}