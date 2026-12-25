using System;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
partial class Flight{
 bool silence,ripples=true;
 CheckBox[] soundOptions;
 bool MusicOff{get{return quietScore||silence;}}
 bool WingsOff{get{return mute||silence;}}
 string EffectsFile{get{return Path.Combine(Path.GetDirectoryName(fovFile),"Effects.txt");}}
 void EffectsTest(){
  Check(MusicOff==quietScore&&WingsOff==mute,"initial mix");
  mute=true;quietScore=false;silence=true;
  MixBlock();Check(WingsOff&&MusicOff&&!Array.Exists(pcm,x=>x!=0),"master cuts all audio");
  silence=false;Check(!MusicOff&&WingsOff,"master restores previous balance");
  mute=false;quietScore=true;Check(MusicOff&&!WingsOff,"independent wing sound");quietScore=false;
  bool previous=autoSlow;autoSlow=true;slow=1;flightClock=0;pos=new V(-12,-3,1.5);heading=new V(1,0,0);pitch=0;
  TrackRipple(.01);flightClock=.016;pos+=heading*.1;TrackRipple(.1);
  Check(actorForce>.1&&pulseAge>.1,"moving subjects pulse in player frame");
  ripples=false;TrackRipple(.01);Check(slow==1&&autoSlow&&pulseAge==0,"visual toggle keeps slow motion");
  autoSlow=previous;ripples=true;Reset();
 }
 void SetupEffects(){
  try{
   string flags=File.ReadAllText(EffectsFile).Trim();
   if(flags.Length==3){mute=flags[0]=='0';quietScore=flags[1]=='0';ripples=flags[2]!='0';}
  }catch(IOException){}catch(UnauthorizedAccessException){}
  soundOptions=new CheckBox[4];
  string[] names={"Mosquito sounds   [B]","Music   [M]","Skeeter-Time ripples","Mute all   [K]"};
  bool[] values={!mute,!quietScore,ripples,false};
  for(int i=0;i<4;i++){
   var item=soundOptions[i]=new CheckBox{Text=names[i],Checked=values[i],Width=210,Height=21,Margin=new Padding(3,1,3,1)};
   item.CheckedChanged+=(o,e)=>{
    mute=!soundOptions[0].Checked;quietScore=!soundOptions[1].Checked;ripples=soundOptions[2].Checked;silence=soundOptions[3].Checked;
    if(o!=soundOptions[3])try{
     Directory.CreateDirectory(Path.GetDirectoryName(EffectsFile));
     File.WriteAllText(EffectsFile,(mute?"0":"1")+(quietScore?"0":"1")+(ripples?"1":"0"));
    }catch(IOException){}catch(UnauthorizedAccessException){}
    if(menu)Draw();
   };
   settings.Controls.Add(item);
  }
 }
 void ToggleEffect(int index){
  soundOptions[index].Checked=!soundOptions[index].Checked;
  if(index==3)ShowNote(silence?"All sounds muted   /   K to restore":"Sound mix restored",1.35);
 }
 [DllImport("opengl32")] static extern void glBindTexture(int target,int texture);
 [DllImport("opengl32")] static extern void glCopyTexImage2D(int target,int level,int format,int x,int y,int w,int h,int border);
 double pulseAge,force,actorForce,lastMotionTime=-1;
 V emitter;
 V[] previousRelative;
 readonly V[] wakes=new V[8];
 readonly double[] wakePower=new double[8];
 int wakeCount;
 void TrackRipple(double realDt){
  if(slow<=0||!ripples){pulseAge=actorForce=0;lastMotionTime=-1;return;}
  if(previousRelative==null)previousRelative=new V[life.Count];
  double step=flightClock-lastMotionTime,fastest=0;
  wakeCount=0;V source=dangerPoint;
  for(int i=0;i<life.Count;i++){
   var c=life[i];
   V p=c.track>0?motions[c.track].current.Apply(c.core):c.core;
   if(c.person!=null&&!c.person.prone)p=c.person.face.delta;
   V diff=p-pos;
   if(lastMotionTime>=0&&step>0&&diff.Len<9&&diff.Unit.Dot(Aim)>.32){
    double speed=(diff-previousRelative[i]).Len/step;
    double weight=Math.Min(1,Math.Max(0,(speed-1.4)/4.8))/(1+.25*diff.Len);
    if(weight>.045){
     int j=Math.Min(7,wakeCount);
     if(wakeCount<8||weight>wakePower[j]){
      while(j>0&&wakePower[j-1]<weight){wakePower[j]=wakePower[j-1];wakes[j]=wakes[j-1];j--;}
      wakePower[j]=weight;wakes[j]=p;wakeCount=Math.Min(8,wakeCount+1);
     }
    }
    if(weight>fastest){source=p;fastest=weight;}
   }
   previousRelative[i]=diff;
  }
  lastMotionTime=flightClock;
  double old=pulseAge;pulseAge+=realDt;
  if(old==0||(int)(old/.79)!=(int)(pulseAge/.79)||actorForce==0&&fastest>.12){
   emitter=source;actorForce=fastest;
  }
  force=Math.Min(1,Math.Max(vel.Len/8,Math.Max(actorForce,threat>0?1-threat/.72:0)));
 }
 // Refract the finished scene only inside the travelling fronts. The HUD stays crisp.
 void Ripple(int w,int h,V side,V above){
  if(!ripples||slow<=0)return;
  double env=Math.Min(1,slow*7),t=pulseAge%.79;
  double beat=Math.Exp(-t*10)+.63*Math.Exp(-Math.Abs(t-.155)*17);
  V diff=emitter-pos;
  double depth=Math.Max(.02,Math.Abs(diff.Dot(Aim))),f=w*.5/Math.Tan(fov.Value*Pi/360);
  double x=f*diff.Dot(side)/depth,y=-f*diff.Dot(above)/depth;
  if(threat>0){double p=1-threat/.36;x=h*(.31*(1-p)+(target-pos).Dot(side)/.26);y=h*(-.32+.47*p-(target-pos).Dot(above)/.26);}
  double scale=Math.Max(1,Math.Max(Math.Abs(x)/(.42*w),Math.Abs(y)/(.40*h)));
  V center=new V(w*.5+x/scale,h*.5+y/scale,0);
  glBindTexture(3553,71);
  glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
  glTexParameteri(3553,10242,33071);glTexParameteri(3553,10243,33071);
  glCopyTexImage2D(3553,0,6407,0,0,w,h,0);
  glEnable(3553);glColor4d(1,1,1,1);
  glBegin(7);
  for(int wave=0;wave<5;wave++){
   double age=t-wave*.095;if(age<0)continue;
   double radius=h*(.034+age*(.93+.31*force));
   double band=Math.Min(radius*.65,h*.046);
   for(int i=0;i<128;i++)for(int k=-3;k<3;k++){
    for(int j=0;j<4;j++){
     double a=2*Pi*(i+(j==1||j==2?1:0))/128;
     V dir=new V(Math.Cos(a),Math.Sin(a),0);
     double u=(k+(j>=2?1:0))/3.0;
     V p=center+dir*(radius+u*band);
     V sample=p+dir*(Math.Sin(u*Pi)*h*.013*env*(.5+force)*(1-age/.8));
     glTexCoord2d(sample.x/w,1-sample.y/h);P(p);
    }
   }
  }
  glEnd();glDisable(3553);glBindTexture(3553,0);
  glBegin(4);Rect(0,0,w,h,0x104466,env*(.105+.06*beat));
  for(int j=0;j<20;j++){
   double u=j/20.0,alpha=env*(.23+.32*beat)*(1-u)*(1-u);
   double dx=w*.01,dy=h*.011;
   Rect(0,j*dy,w,dy,0x04142f,alpha);Rect(0,h-(j+1)*dy,w,dy,0x04142f,alpha);
   Rect(j*dx,0,dx,h,0x04142f,alpha);Rect(w-(j+1)*dx,0,dx,h,0x04142f,alpha);
  }
  glEnd();glBlendFunc(770,1);glBegin(4);
  for(int wave=0;wave<5;wave++){
   double age=t-wave*.095;if(age<0)continue;
   double radius=h*(.034+age*(.93+.31*force));
   double power=env*(1-age/.8)*(.54+.4*force);
   for(int i=0;i<160;i++){
    double a=i*Pi/80,b=(i+1)*Pi/80;
    V n=new V(Math.Cos(a),Math.Sin(a),0),m=new V(Math.Cos(b),Math.Sin(b),0);
    int tint=wave==0?0x8afff4:0xff8873;
    double alpha=power*(.72+.25*Math.Sin(5*a-9*age));
    for(int j=0;j<3;j++){
     double width=h*(j==0?.015:j==1?.004:.0011);
     ColorOf(tint,alpha*(j==0?.1:j==1?.27:.88));
     V p=center+n*(radius-width),q=center+m*(radius-width),r=center+n*(radius+width),s=center+m*(radius+width);
     Tri(p,q,r);Tri(r,q,s);
    }
    if(i%4==0&&force>.24){ColorOf(tint,alpha*.47);P(center+n*radius);P(center+m*radius);ColorOf(tint,0);P(center+n*(radius+h*(.017+.035*force)));}
   }
  }
  glEnd();
  glBegin(1);
  for(int j=0;j<wakeCount;j++){
   V d=wakes[j]-pos;double z=d.Dot(Aim);if(z<.04)continue;
   V origin=new V(w*.5+f*d.Dot(side)/z,h*.5-f*d.Dot(above)/z,0);
   for(int k=0;k<3;k++){
    double age=(pulseAge*2.1+k/3.0)%1,rad=h*(.007+age*(.041+.065*wakePower[j]));
    ColorOf(0x73eaff,1,env*(1-age)*(.4+.57*wakePower[j]));
    for(int i=0;i<32;i++){
     double a=i*Pi/16,b=a+Pi/16;
     P(origin+new V(Math.Cos(a),Math.Sin(a),0)*rad);P(origin+new V(Math.Cos(b),Math.Sin(b),0)*rad);
    }
   }
  }
  glEnd();glBlendFunc(770,771);
 }
}
