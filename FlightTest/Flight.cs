using System;
using System.Runtime.InteropServices;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
using System.Globalization;
struct V {
 public double x,y,z;
 public V(double X,double Y,double Z){x=X;y=Y;z=Z;}
 public static V operator +(V a,V b){return new V(a.x+b.x,a.y+b.y,a.z+b.z);}
 public static V operator -(V a,V b){return new V(a.x-b.x,a.y-b.y,a.z-b.z);}
 public static V operator *(V a,double b){return new V(a.x*b,a.y*b,a.z*b);}
 public double Dot(V b){return x*b.x+y*b.y+z*b.z;}
 public V Cross(V b){return new V(y*b.z-z*b.y,z*b.x-x*b.z,x*b.y-y*b.x);}
 public double Len{get{return Math.Sqrt(Dot(this));}}
 public V Unit{get{return this*(1/Math.Max(1e-10,Len));}}
}
class Body {
 public V lean;
 public double topRadius;
 public bool pine; public Flight waste;
 public bool macroProxy;public int material;
 public V[] grid;
 public Flight.Pose rotation;public int track;public V rest,bounds;public bool strip;public V p,h,axis; public double radius,halfLength; public string kind; public int color;
 public Body(string row){
 var t=row.Split(','); kind=t[0];if(t.Length==9||t.Length==12)track=int.Parse(t[t.Length-1]); color=Convert.ToInt32(t[1],16);
 p=new V(double.Parse(t[2]),double.Parse(t[3]),double.Parse(t[4]));
 h=new V(double.Parse(t[5]),double.Parse(t[6]),double.Parse(t[7]))*.5;
 if(kind=="wood"){
  axis=new V(double.Parse(t[8]),double.Parse(t[9]),double.Parse(t[10])).Unit;
  radius=h.x;halfLength=h.z;
  h=new V(Math.Abs(axis.x),Math.Abs(axis.y),Math.Abs(axis.z))*halfLength+new V(radius,radius,radius);
 }
 bounds=h;strip=kind=="run"||kind=="flow"||kind=="trim";
 if(strip){
  V d=new V(double.Parse(t[8]),double.Parse(t[9]),double.Parse(t[10]));
  rotation.yaw=Math.Atan2(d.y,d.x);rotation.tilt=-Math.Asin(d.Unit.z);
  V a=rotation.Rotate(new V(h.x,0,0)),b=rotation.Rotate(new V(0,h.y,0)),c=rotation.Rotate(new V(0,0,h.z));
  bounds=new V(Math.Abs(a.x)+Math.Abs(b.x)+Math.Abs(c.x),Math.Abs(a.y)+Math.Abs(b.y)+Math.Abs(c.y),Math.Abs(a.z)+Math.Abs(b.z)+Math.Abs(c.z));
 }
 }
 public bool Round{get{return !strip&&kind!="box"&&kind!="stem";}}
 public double Gap(V q,out V n){
 if(waste!=null)return waste.WasteGap(q,out n);
 if(grid!=null){
  double x=(q.x+160)/4,y=(-q.y-90)/4;
  n=new V(0,0,1);if(x<0||x>=80||y<0||y>=110)return 999;
  int i=(int)x,j=(int)y,a=j*81+i;
  if(x-i+y-j>1){a+=82;n=(grid[a-81]-grid[a]).Cross(grid[a-1]-grid[a]).Unit;}
  else n=(grid[a+81]-grid[a]).Cross(grid[a+1]-grid[a]).Unit;
  return (q-grid[a]).Dot(n);
 }
 V v=q-p;
 if(pine){
  // Closest point on the tapered side or either cap in the tree's axial section.
  V local=v-lean*v.z;
  double r=Math.Sqrt(local.x*local.x+local.y*local.y),z=local.z+h.z,height=2*h.z;
  double dr=topRadius-h.x;
  double t=Math.Max(0,Math.Min(1,((r-h.x)*dr+z*height)/(dr*dr+height*height)));
  double xOff=r-(h.x+t*dr),zOff=z-height*t;
  double below=Math.Max(0,r-h.x),above=Math.Max(0,r-topRadius);
  if(below*below+z*z<xOff*xOff+zOff*zOff){xOff=below;zOff=z;}
  if(above*above+(z-height)*(z-height)<xOff*xOff+zOff*zOff){xOff=above;zOff=z-height;}
  double d=Math.Sqrt(xOff*xOff+zOff*zOff);
  bool inside=z>=0&&z<=height&&r<=h.x+dr*z/height;
  V radial=r>1e-10?new V(local.x/r,local.y/r,0):new V(1,0,0);
  n=d<1e-10?(z<1e-9?new V(0,0,-1):z>=height?new V(0,0,1):(radial*height+new V(0,0,-dr)).Unit):(radial*xOff+new V(0,0,zOff))*((inside?-1:1)/d);
  n.z-=lean.Dot(n);double scale=n.Len;n=n.Unit;
  return (inside?-d:d)/scale;
 }
 if(track==0&&!strip)return LocalGap(v,out n);
 double gap=LocalGap(rotation.Inverse(v),out n);n=rotation.Rotate(n);return gap;
 }
 double LocalGap(V v,out V n){
 if(kind=="water"){
  double radial=Math.Sqrt(v.x*v.x/(h.x*h.x)+v.y*v.y/(h.y*h.y));
  double cap=Math.Abs(v.z)-h.z;
  V rim=new V(v.x/(h.x*h.x),v.y/(h.y*h.y),0).Unit;
  double edge=(radial-1)*Math.Min(h.x,h.y);
  V top=new V(0,0,v.z<0?-1:1);
  if(edge>0&&cap>0){V delta=rim*edge+top*cap;n=delta.Unit;return delta.Len;}
  n=cap>edge?top:rim;return Math.Max(edge,cap);
 }
 if(kind=="wood"){
  double axial=v.Dot(axis); V radial=v-axis*axial;
  double side=radial.Len-radius,cap=Math.Abs(axial)-halfLength;
  V top=axis*(axial<0?-1:1);
  if(side>0&&cap>0){V edge=radial.Unit*side+top*cap;n=edge.Unit;return edge.Len;}
  n=cap>side?top:radial.Unit;return Math.Max(side,cap);
 }
 if(Round){
 V u=new V(v.x/h.x,v.y/h.y,v.z/h.z);
 if(u.Len>1&&u.Len<20&&h.x!=h.z){
  // Project onto a non-uniform ellipsoid by solving for the normal offset.
  double lo=0,hi=v.Len*Math.Max(h.x,Math.Max(h.y,h.z));
  V closest=new V();
  for(int i=0;i<22;i++){
   double t=(lo+hi)*.5;
   closest=new V(v.x*h.x/(t+h.x*h.x),v.y*h.y/(t+h.y*h.y),v.z*h.z/(t+h.z*h.z));
   if(closest.Dot(closest)>1)lo=t;else hi=t;
  }
  V delta=v-new V(closest.x*h.x,closest.y*h.y,closest.z*h.z);
  n=delta.Unit;return delta.Len;
 }
 V g=new V(u.x/h.x,u.y/h.y,u.z/h.z);
 n=g.Unit; return (u.Len-1)*u.Len/Math.Max(g.Len,1e-10);
 }
 double x=Math.Abs(v.x)-h.x,y=Math.Abs(v.y)-h.y,z=Math.Abs(v.z)-h.z;
 if(x>0||y>0||z>0){
  V excess=new V(Math.Sign(v.x)*Math.Max(0,x),Math.Sign(v.y)*Math.Max(0,y),Math.Sign(v.z)*Math.Max(0,z));
  n=excess.Unit;return excess.Len;
 }
 if(x>=y&&x>=z){n=new V(Math.Sign(v.x),0,0);return x;}
 if(y>=z){n=new V(0,Math.Sign(v.y),0);return y;}
 n=new V(0,0,Math.Sign(v.z));return z;
 }
}
partial class Flight:Form{
 [DllImport("opengl32")] static extern void glTexCoord2d(double x,double y);
 [DllImport("opengl32")] static extern void glTexParameteri(int t,int p,int v);
 [DllImport("opengl32")] static extern void glTexImage2D(int t,int level,int fmt,int w,int h,int border,int format,int type,IntPtr data);
 bool palmReady;
 void Palm(int w,int h,V side,V vertical){
  glEnable(3553);
  if(!palmReady){
   using(var src=new Bitmap(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","Palm.png")))
   using(var tex=new Bitmap(src,1024,1024)){
    var data=tex.LockBits(new Rectangle(0,0,1024,1024),System.Drawing.Imaging.ImageLockMode.ReadOnly,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
    glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
    glTexImage2D(3553,0,4,1024,1024,0,32993,5121,data.Scan0);tex.UnlockBits(data);
   }
   palmReady=true;
  }
  double p=1-threat/.36,size=h*(.57+1.94*p*p);
  V offset=(target-pos)*(1/.26);
  double x=w*.5+h*(.31*(1-p)+offset.Dot(side)),y=h*(-.07+.57*p-offset.Dot(vertical));
  if(replayFrame!=null)size*=.61;glColor4d(1,1,1,replayFrame==null?1:.58);glBegin(7);
  glTexCoord2d(1,1);glVertex3d(x-size/3,y-size*.375,0);
  glTexCoord2d(0,1);glVertex3d(x+size/3,y-size*.375,0);
  glTexCoord2d(0,0);glVertex3d(x+size/3,y+size*.625,0);
  glTexCoord2d(1,0);glVertex3d(x-size/3,y+size*.625,0);
  glEnd();glDisable(3553);
 }
[DllImport("opengl32")] static extern void glClearColor(float p0,float p1,float p2,float p3);
[DllImport("opengl32")] static extern void glClear(int p0);
[DllImport("opengl32")] static extern void glEnable(int p0);
[DllImport("opengl32")] static extern void glDisable(int p0);
[DllImport("opengl32")] static extern void glViewport(int p0,int p1,int p2,int p3);
[DllImport("opengl32")] static extern void glMatrixMode(int p0);
[DllImport("opengl32")] static extern void glLoadIdentity();
[DllImport("opengl32")] static extern void glFrustum(double p0,double p1,double p2,double p3,double p4,double p5);
[DllImport("opengl32")] static extern void glOrtho(double p0,double p1,double p2,double p3,double p4,double p5);
[DllImport("opengl32")] static extern void glRotated(double p0,double p1,double p2,double p3);
[DllImport("opengl32")] static extern void glTranslated(double p0,double p1,double p2);
[DllImport("opengl32")] static extern void glBegin(int p0);
[DllImport("opengl32")] static extern void glEnd();
[DllImport("opengl32")] static extern void glVertex3d(double p0,double p1,double p2);
[DllImport("opengl32")] static extern void glColor4d(double p0,double p1,double p2,double p3);
[DllImport("opengl32")] static extern void glNewList(int p0,int p1);
[DllImport("opengl32")] static extern void glEndList();
[DllImport("opengl32")] static extern void glCallList(int p0);
[DllImport("opengl32")] static extern void glBlendFunc(int p0,int p1);
[DllImport("opengl32")] static extern void glFogf(int p0,float p1);
[DllImport("opengl32")] static extern void glFogfv(int p0,float[] p1);
[DllImport("opengl32")] static extern void glReadPixels(int p0,int p1,int p2,int p3,int p4,int p5,byte[] p6);
[DllImport("user32")] static extern IntPtr GetDC(IntPtr h);
[DllImport("gdi32")] static extern int ChoosePixelFormat(IntPtr dc,byte[] p);
[DllImport("gdi32")] static extern bool SetPixelFormat(IntPtr dc,int i,byte[] p);
[DllImport("opengl32")] static extern IntPtr wglCreateContext(IntPtr dc);
[DllImport("opengl32")] static extern bool wglMakeCurrent(IntPtr dc,IntPtr rc);
[DllImport("gdi32")] static extern bool SwapBuffers(IntPtr dc);
IntPtr dc;
protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ClassStyle|=32;return cp;}}
protected override void OnPaintBackground(PaintEventArgs e){}
List<Body> yard=new List<Body>();
V pos,vel,normal,up=new V(0,0,1),heading=new V(1,0,0),Z=new V(0,0,1);
double ImpactLoss(double approach){
 double excess=Math.Max(0,approach-2.6);
 return (excess*.0014+excess*excess/5476)*(1+.15*difficulty)/(1+.25*Rank(1))/Reserve;
}
double pitch,health,energy,hold,grace,time,threat,dodge,cd;
bool Sated{get{return health>=1&&energy>=1;}}
bool air,fall,space,feeding,menu,armed,full;
Body feet;
bool clicked,nearFood,canPierce;
string biteIssue="";
double biteIssueTime;
int learned;
class ComicPrompt:Label{
 bool plain;
 static readonly Color ink=Color.FromArgb(29,13,46);
 public ComicPrompt(){
  DoubleBuffered=true;BackColor=ink;Height=53;UseMnemonic=false;
  Font=new Font("Arial Black",15,FontStyle.Bold|FontStyle.Italic,GraphicsUnit.Point);
 }
 public void Caption(string message,int available,int tone){
  plain=tone==3;string words=plain?message:message.ToUpperInvariant();
  Color fill=tone==1?Color.FromArgb(255,108,79):tone==2?Color.FromArgb(85,255,191):Color.FromArgb(255,229,56);
  if(Text==words&&ForeColor==fill&&available==lastWidth)return;
  lastWidth=available;Text=words;ForeColor=fill;
  Width=Math.Min(available-18,Math.Max(156,TextRenderer.MeasureText(words,Font).Width+66));
  Invalidate();
 }
 int lastWidth;
 protected override void OnPaint(PaintEventArgs e){
  Graphics g=e.Graphics;int w=Width;
   if(plain){
    g.Clear(Color.FromArgb(15,35,40));
    TextRenderer.DrawText(g,Text,SystemFonts.MessageBoxFont,ClientRectangle,Color.Aquamarine,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
    return;
   }
  g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
  g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
  g.Clear(ink);
  using(var shadow=new SolidBrush(Color.FromArgb(187,65,233)))
   g.FillRectangle(shadow,7,8,w-10,42);
  using(var fill=new SolidBrush(ForeColor))
  using(var stroke=new Pen(ink,3)){
   Point[] panel={new Point(10,3),new Point(w-5,3),new Point(w-14,44),new Point(2,44)};
   g.FillPolygon(fill,panel);g.DrawPolygon(stroke,panel);
   for(int i=0;i<3;i++)g.DrawLine(stroke,10+i*5,38,14+i*5,28);
  }
  using(var dots=new SolidBrush(Color.FromArgb(80,ink)))
   for(int y=0;y<5;y++)for(int x=0;x<3;x++)g.FillEllipse(dots,w-32+5*x+(y%2)*2,9+y*5,2.6f,2.6f);
  using(var pen=new SolidBrush(ink))
  using(var fmt=new StringFormat(StringFormat.GenericTypographic)){
   fmt.Alignment=fmt.LineAlignment=StringAlignment.Center;fmt.FormatFlags|=StringFormatFlags.NoWrap;
   float natural=g.MeasureString(Text,Font,10000,fmt).Width;
   g.TranslateTransform(w*.5f,23);g.ScaleTransform(Math.Min(1,(w-74)/Math.Max(1,natural)),1);
   g.DrawString(Text,Font,pen,0,0,fmt);
  }
 }
}
double swatFlash;
ComicPrompt lesson;
static int PromptTop(int height){return height-53-Math.Max(10,Math.Min(24,height/48));}
string Direction(){
 V d=(dangerPoint-pos).Unit;double x=d.Dot(up.Cross(heading)),y=d.Dot(Aim),z=d.Dot(up);
 if(Math.Abs(z)>.72)return z>0?"ABOVE":"BELOW";
 if(Math.Abs(x)>.64)return x>0?"RIGHT":"LEFT";
 return y<0?"BEHIND":"AHEAD";
}
static bool Edible(Body b){return b!=null&&(b.kind=="host"||b.kind=="snake"||b.kind=="pet");}
string Hint(){
 if(menu||choosing||Sated||learned>=3)return "";
 if(feeding)return "Feeding   /   Click to release";
 if(canPierce)return "Left click to pierce and feed";
 if(feet!=null)return "Hold still and aim down at your feet";
 return nearFood?"Hold Space to land on skin or fur":"";
}
int jumps,eggs,generation=1;
const double Pi=Math.PI;
HashSet<Keys> keys=new HashSet<Keys>();
protected override bool IsInputKey(Keys keyData){
 Keys key=keyData&Keys.KeyCode;
 if((!menu||overlay!=0)&&(key==Keys.Up||key==Keys.Down||key==Keys.Left||key==Keys.Right))return true;
 return base.IsInputKey(keyData);
}
int cruiseInput;
bool wheelJump;
void MouseJump(bool down){
 if(down){
  if(menu||choosing||wheelJump)return;
  wheelJump=true;padUsed=false;if(!space)Jump();
 }else if(wheelJump){
  wheelJump=false;if(!heldA&&!keys.Contains(Keys.Space))ReleaseJump();
 }
}
void ThumbMove(MouseButtons button){
 if(menu||choosing)return;
 int dir=button==MouseButtons.XButton2?1:button==MouseButtons.XButton1?-1:0;
 if(dir==0)return;
 padUsed=false;
 if(cruiseInput*dir<0){
  cruiseInput=0;vel=new V();dodge=0;
 }else cruiseInput=cruiseInput==dir?dir*2:dir;
 ShowNote(cruiseInput==0?"Stopped":(dir>0?"Forward":"Reverse")+(Math.Abs(cruiseInput)==2?" boost":" cruise"),1);
}
double TravelAxis(){
 bool ahead=K(Keys.W)||K(Keys.Up),back=K(Keys.S)||K(Keys.Down);
 if(ahead||back||Math.Abs(forward)>.15)cruiseInput=0;
 if(cruiseInput!=0)return Math.Sign(cruiseInput);
 return (ahead?1:forward)-(back?1:0);
}
bool K(Keys k){return keys.Contains(k)||ControllerKey(k);}
void Reset(){
 nextGate=0;continuous=false;recording=false;biteIssueTime=0;
 wheelJump=false;cruiseInput=0;
 mood=0;tracked=false;counter="";foreach(var person in campers)person.hunt=new Pursuit();
 bodyF=75;thermal=trend=extreme=0;
 probe=probeMiss=0;riding=null;tap=nearPond=onPond=false;feedback=0;feet=null;clicked=nearFood=canPierce=false;
 kick=0;foreach(var c in life)c.suspicion=0;pos=nest;slow=lockout=alert=0;vel=new V();normal=up=Z;heading=new V(1,0,0);
 surge=0;veinUsed=false;flow=1;health=energy=1;air=true;fall=space=feeding=armed=full=false;pitch=.105;grace=hold=threat=dodge=cd=0;jumps=0;
}
V Aim{get{return heading*Math.Cos(pitch)+up*Math.Sin(pitch);}}
void Orient(V n){
 V side=up.Cross(heading); double a=heading.Dot(n);
 V f=heading-n*a;
 if(f.Len<.01) f=up*(-Math.Sign(a));
 else if(Math.Abs(a)>.7) f=side.Cross(n);
 if(f.Len<.01) f=new V(1,0,0);
 heading=f.Unit;up=n;
}
void Lift(){if(!air){vel=normal*1.4;grace=.15;}air=true;fall=false;Orient(Z);}
const double FlightHold=.34;
void Jump(){
 if(charge>=1&&Pair(1)){charge=0;Lift();vel=Aim*7+Z*3;dodge=.24;space=armed=true;tap=false;kick=.46;return;}
 tap=air;space=true;hold=0;
 if(!air&&jumps<2){kick=.46;vel=normal*2.15;fall=true;jumps++;grace=.1;}
}
void Step(double dt){ if(choosing)return;if(health<=0){Hatch();return;} if(evolution)EvolveTick(dt);EggClock(dt);Ease(Shared?dt:dt/TimeRate);UpdateNearby();
 surge=Math.Max(0,surge-dt);kick=Math.Max(0,kick-dt);time+=dt;grace-=dt;cd-=dt;
 if(space){
 hold+=Shared?dt:dt/TimeRate;
 if(hold+1e-9>=FlightHold&&!armed){armed=true;if(air){air=false;fall=true;grace=0;}else if(energy>0)Lift();}
 }
 if(energy<=0&&air){air=false;fall=true;}
 bool ground=!air&&!fall;
 V side=up.Cross(heading);
 V wish=((air?Aim:heading)*TravelAxis()+side*((K(Keys.D)||K(Keys.Right)?1:strafe)-(K(Keys.A)||K(Keys.Left)?1:0))+Z*(air?((K(Keys.Q)?1:0)-(K(Keys.Z)?1:0)):0));if(wish.Len>1)wish=wish.Unit;
 bool run=K(Keys.ShiftKey)||Math.Abs(cruiseInput)==2;
 PowerTick(dt,run);
 double speed=air?(K(Keys.ControlKey)?.32:run?16:2):(run?1.2:walkTune.Value*.001);
 if(!K(Keys.ControlKey)&&wish.Len>.01)speed*=RushSpeed;
 if(wake>0)speed*=1.6;
 if(full&&Has(2))speed*=1+.18*Power(2);
 if(air&&!K(Keys.ControlKey))speed*=FlightGain;
 if(air)speed*=flightTune.Value*.01*ExoticSpeed();
 speed*=StarPower*(1+.12*Rank(0));
 // Ease from walking to a body-scaled microstep, relative to the contact surface.
 double down=ground&&zoom==0?-Aim.Dot(normal):0;
 double blend=run?(down>.84?1:0):Math.Max(0,Math.Min(1,(Math.Asin(Math.Max(0,Math.Min(1,down)))*180/Pi-26)/38));
 blend=blend*blend*(3-2*blend);
 double fine=fineTune.Value*.001*BodyScale;
 speed+=(fine-speed)*blend;
 if(dodge>0)dodge-=dt;
 else if(blend>=1)vel=wish*fine;
 else if(fall)vel=vel+ (Z*(-8)+wish*3)*dt;
 else vel=vel+(wish*speed-vel)*Math.Min(1,dt*(air?10:28)*StarPower*(1+.2*Rank(2)));
 if(!air&&!fall)vel=vel-normal*vel.Dot(normal);
 if(air&&BodyScale<1&&!Has(2)&&!K(Keys.ControlKey))pos+=new V(.12,.29+.12*Math.Sin(time*1.7),.04)*(dt*(1-BodyScale));
 pos+=(air?vel*(sky.govern*MoveRate)+Wind:vel*MoveRate)*dt;
 bool contact=false;nearPond=false;
 nearFood=false;
 double best=fall&&space&&armed?5*length+.000001:R+.003*BodyScale;
 V nearest=new V();Body land=null;
 foreach(Body b in nearby){
 if(b.kind=="bat")continue;
 V d=pos-b.p;
 if(Math.Abs(d.x)>b.bounds.x+.24||Math.Abs(d.y)>b.bounds.y+.24||Math.Abs(d.z)>b.bounds.z+.24)continue;
 V n;double gap=b.Gap(pos,out n);
 if(Edible(b)&&gap<.24*BodyScale)nearFood=true;
 if(b.kind=="water"&&gap<=5*length&&n.z>0)nearPond=true;
 if(gap<R){
 double hit=Math.Min(0,vel.Dot(n));if(guardTime<=0)health-=ImpactLoss(-hit);
 if(health<=0){cause="Impact";Hatch();return;}
 pos+=n*(R-gap);vel-=n*hit;
 if(Has(3)&&air&&hit< -1.3&&b.kind=="crown")vel-=n*(hit*.75);
 if(ground&&hit<-.12&&Math.Abs(n.Dot(normal))<.5){nearest=n;land=b;best=-1;}
 }
 if(gap<best){nearest=n;land=b;best=gap;}
 }
 if(!air&&land!=null&&grace<=0){
 contact=true;if(best>R)pos-=nearest*(best-R);
 kick=0;normal=nearest;Orient(normal);fall=false;jumps=0;
 }
 if(ground&&!contact)fall=true;
 if(contact)stridePhase=(stridePhase+dt*2*Pi*Math.Min(10,vel.Len*12))%(2*Pi);
 riding=contact?land:null;Body previous=feet;
 feet=contact&&Edible(land)?land:null;
 V probeNormal;
 canPierce=!Sated&&feet!=null&&wish.Len<.01&&vel.Len<.05&&Aim.Dot(normal)<-.9&&feet.Gap(pos+Aim*(.017*BodyScale),out probeNormal)<=0;
 if(!canPierce||previous!=feet)feeding=false;
 if(!feeding)flow=canPierce?PierceRate(feet,pos,Aim):1;
 biteIssueTime-=dt;
 if(canPierce&&previous==feet)biteIssueTime=0;
 if(clicked&&(!canPierce||previous!=feet)&&!nearPond&&(contact||nearFood)){
  biteIssueTime=1.9;
  biteIssue=Sated?"Full   /   Health and stamina restored":
   !contact?"Land before feeding":feet==null?"Try exposed skin or fur":
   cruiseInput!=0&&wish.Len>.01?"Stop cruise with the opposite thumb button":
   wish.Len>=.01||vel.Len>=.05?"Stop moving before feeding":
   Aim.Dot(normal)>=-.9?"Aim straight down at your feet":
   previous!=feet?"Settle on one spot and click again":"Move closer to the center of this body part";
 }
 if(canPierce&&previous==feet&&clicked){feeding=!feeding;if(feeding){StartRush();Bitten(feet);}}
 AdvanceProbe(dt,clicked&&!canPierce&&contact);
 clicked=false;
 if(health<=0){Hatch();return;}
 Vitals(dt,run&&(!air||(!K(Keys.ControlKey)&&wish.Len>=.1)),wish.Len>=.1);
 if(health<=0){cause="Hunger";Hatch();return;}
 if(feeding)guardTime=0;
 if(feeding&&Sated){if(Has(10))foreach(var person in life)if(person.kind=="awake"&&(person.eye-pos).Len<1.5&&person.immune<=flightClock){person.sleep=flightClock+7*Power(10);person.immune=flightClock+32;person.suspicion=0;}full=true;veinUsed=false;feeding=canPierce=false;learned++;VesselLaunch();}
 if(threat>0){double risk=Shared?dt*TimeRate:dt;if(threat>.18&&threat-risk<=.18)Danger(swatSource);threat-=risk;if(threat<=0&&(pos-target).Len<.26)Evade();}
 if(Has(6)&&contact&&land.kind=="water"&&!onPond&&vel.Len>.15)wake=1.4*Power(6);
 Water(contact&&land.kind=="water"&&normal.z>.25,dt);
 if(health>0)CoastTick(dt);if(health>0)RiverTick(dt);
 bool shaft=Math.Abs(pos.x-36)<1.01&&Math.Abs(pos.y-8)<1.01;
 if(health<=0||pos.z<(shaft?-12.5:-1)){if(health>0)cause="Boundary";Hatch();}
}
V target;
void ColorOf(int c,double l,double alpha=1){glColor4d((c>>16)*l/255,((c>>8)&255)*l/255,(c&255)*l/255,alpha);}
void P(V v){glVertex3d(v.x,v.y,v.z);}
void Tri(V a,V b,V c){P(a);P(b);P(c);}
V PointOn(Body b,double a,double t){
 V h=b.h;return b.p+new V(Math.Cos(a)*Math.Cos(t)*h.x,Math.Sin(a)*Math.Cos(t)*h.y,Math.Sin(t)*h.z);
}
void Mesh(Body b){
 if(b.kind=="water"){
  V top=b.p+Z*b.h.z,depth=Z*(b.h.z*2);
  for(int i=0;i<72;i++){
   double t=i*Pi/36,q=(i+1)*Pi/36;
   V a=top+new V(b.h.x*Math.Cos(t),b.h.y*Math.Sin(t),0),d=top+new V(b.h.x*Math.Cos(q),b.h.y*Math.Sin(q),0);
   ColorOf(b.p.x< -68?b.color:0x86bec4,1);P(top);ColorOf(b.p.x< -68?0x203d38:0x29666b,.88+.16*Math.Cos(5*t));P(a);P(d);
   ColorOf(b.color,.77);Tri(a,d,d-depth);Tri(a,d-depth,a-depth);
  }
  return;
 }
 if(b.kind=="wood"){
  V axis=b.axis,across=axis.Cross(Math.Abs(axis.z)<.93?Z:new V(1,0,0)).Unit,along=axis.Cross(across);
  V basePt=b.p-axis*b.halfLength,endPt=b.p+axis*b.halfLength;
  int sides=b.radius>.14?18:10;
  for(int i=0;i<sides;i++){
   double a=i*2*Pi/sides,q=(i+1)*2*Pi/sides;
   V d=(across*Math.Cos(a)+along*Math.Sin(a))*b.radius,e=(across*Math.Cos(q)+along*Math.Sin(q))*b.radius;
   ColorOf(b.color,.82+.27*d.Unit.Dot(new V(.35,-.55,.76))+.07*Math.Sin(i*9));
   Tri(basePt+d,basePt+e,endPt+e);Tri(basePt+d,endPt+e,endPt+d);
   ColorOf(b.color,.67);Tri(basePt,basePt+e,basePt+d);
   ColorOf(b.color,1.14);Tri(endPt,endPt+d,endPt+e);
  }
  return;
 }
 if(b.Round){
 int count=b.kind=="grain"?8:b.kind=="crown"?10:b.kind=="web"?12:b.kind=="leaf"?(b.h.x>.4?20:12):b.kind=="bird"?20:b.kind=="plume"?12:28;
 for(int i=0;i<count;i++)for(int j=0;j<count/2;j++){
 double s=2*Pi/count,a=i*s,t=j*s-Pi/2;
 V p=PointOn(b,a,t),q=PointOn(b,a+s,t),u=PointOn(b,a+s,t+s),v=PointOn(b,a,t+s);
 ColorOf(b.color,(b.kind=="detail"&&b.p.x>10&&b.p.x<12&&b.p.y< -2.8&&b.p.z<2)?1.38:.72+.36*Math.Sin(t+s*.5)+.21*Math.Cos(a+1)*Math.Cos(t));
 Tri(p,q,u);Tri(p,u,v);
 }
 }else{
 V[] h={new V(b.h.x,0,0),new V(0,b.h.y,0),Z*b.h.z};
 if(b.strip)for(int k=0;k<3;k++)h[k]=b.rotation.Rotate(h[k]);
 for(int i=0;i<3;i++)for(int j=-1;j<=1;j+=2){
 V c=b.p+h[i]*j,a=h[(i+1)%3],d=h[(i+2)%3];
 ColorOf(b.color,i==2?1:i==1?.78:.65);
 for(int m=-1;m<=0;m++)for(int n=-1;n<=0;n++){
    V corner=c+a*m+d*n;
    Tri(corner,corner+a,corner+a+d);Tri(corner,corner+a+d,corner+d);
   }
 }
 }
}
void Compile(){
 CompileCells();
 glNewList(palette+1,4864);glBegin(4);
 foreach(var b in yard){
 if(b.macroProxy||b.grid!=null||b.kind=="relic"||b.track!=0||b.kind=="bird"||b.kind=="plume")continue;
 if(b.p.z>=0&&(b.kind=="stem"||b.h.z>1&&b.kind!="wood")&&b.p.x<8){
 double sz=Math.Max(.12,b.h.x);V p=new V(b.p.x,b.p.y,.002);
 V v=new V(-1,.65,0)*(b.h.z*2),d=new V(.65,1,0)*sz;
 ColorOf(0x415e38,1);Tri(p-d,p+d,p+v+d);Tri(p-d,p+v-d,p+v+d);
 }
 }
 PaintMeadow();PaintDivide();
 // Soft contact shadows beneath the canopies and pier.
 foreach(var b in yard)if(b.kind=="wood"&&b.p.y>=88&&b.h.z>.78){
  V p=new V(b.p.x-.27,b.p.y+.16,.002);
  double radius=b.h.z>1?1.38:.36;
  for(int j=0;j<32;j++){
   double a=j*Pi/16,t=a+Pi/16;
   ColorOf(b.p.y>105?0x217e89:0xb78960,1);
   Tri(p,p+new V(Math.Cos(a),Math.Sin(a)*.89,0)*radius,p+new V(Math.Cos(t),Math.Sin(t)*.89,0)*radius);
  }
 }
 glEnd();glEndList();glNewList(542,4864);glBegin(4);
 var rng=new Random(58);
 for(int i=0;i<31000;i++){
 double x=rng.NextDouble()*23-15,y=rng.NextDouble()*22-11;
 if(Cleared(x,y))continue;
 if(x>7.63&&y>-4.3&&y<9.4)continue;
 if((x-2)*(x-2)+(y-2)*(y-2)<1.8||Math.Abs(x+9)<2&&Math.Abs(y+4)<1.39||Math.Abs(x+5)<1.65&&Math.Abs(y+5)<1.55||Math.Pow((x+13)/2.08,2)+Math.Pow((y+1)/1.56,2)<1)continue;
 V p=new V(x,y,0);double h=.05+rng.NextDouble()*.27;
 double light=.73+.19*Math.Sin(x*1.5+y)+.15*Math.Cos(y*3-x);ColorOf(0x678139,light*(.54+rng.NextDouble()*.6));P(p);P(p+new V(.015,.048,0));
 ColorOf(0xced458,light*(.72+rng.NextDouble()*.4));P(p+new V(.045+.05*Math.Sin(x*63),.04*Math.Cos(y*33),h));
 }
 glEnd();glEndList();glNewList(543,4864);
 glBegin(1);
 foreach(var web in yard)if(web.kind=="spider"&&!web.macroProxy){
 ColorOf(0xe5f6fb,.92);
 for(int i=0;i<12;i++){
  double t=i*Pi/6;V v=new V(0,Math.Cos(t),Math.Sin(t)),next=new V(0,Math.Cos(t+Pi/6),Math.Sin(t+Pi/6));
  P(web.p);P(web.p+v*.54);
  for(int j=1;j<=12;j++){
   V left=web.p+v*(j*.045),right=web.p+next*(j*.045),mid=(left+right)*.5-Z*(j*.00096);
   ColorOf(0xc9dfde,.72+.24*Math.Cos(i*4+j*.7));P(left);P(mid);P(mid);P(right);
  }
 }
 }
 glEnd();glEndList();
}

[DllImport("opengl32")] static extern void glLoadMatrixd(double[] m);
void Rect(double x,double y,double w,double h,int c){ColorOf(c,1);Tri(new V(x,y,0),new V(x+w,y,0),new V(x,y+h,0));Tri(new V(x+w,y,0),new V(x,y+h,0),new V(x+w,y+h,0));}
void Sky(V p){
 V dir=(p-pos).Unit;
 double light=Math.Exp(-Math.Max(0,dir.z)*4),sun=Math.Exp(-Math.Pow((dir-new V(22,-10,7.1).Unit).Len,2)*10);
 if(pos.y< -80&&pos.y> -230&&pos.z>30){
  double k=Math.Min(1,(pos.z-30)/50);
  glColor4d((.22+.94*light+1.3*sun)*(1-k)+k*(.15+.59*light+.25*sun),(.49+.31*light+.38*sun)*(1-k)+k*(.44+.41*light+.12*sun),(.74-.16*light-.27*sun)*(1-k)+k*(.76+.18*light),1);P(p);return;
 }
 glColor4d(.22+.94*light+1.3*sun,.49+.31*light+.38*sun,.74-.16*light-.27*sun,1);P(p);
}
int lastWidth,lastHeight;
void Draw(){
 int w=ClientSize.Width,h=ClientSize.Height;if(w*h==0)return;
 lastWidth=w;lastHeight=h;glViewport(0,0,w,h);glClearColor(.55f,.79f,.86f,1);glClear(16640);
 glMatrixMode(5889);glLoadIdentity();
 double f=HalfWidth(fov.Value)*BodyScale;
 glFrustum(-f,f,-f*h/w,f*h/w,.003*BodyScale,500);
 glMatrixMode(5888);
 V a=Aim,s=up.Cross(heading),u=a.Cross(s);
 V horizontal=s;s=horizontal*Math.Cos(roll)+u*Math.Sin(roll);u=a.Cross(s);V offset=CameraOffset(),eye=pos+offset; bool third=offset.Len>.022*BodyScale; glLoadMatrixd(new double[]{s.x,u.x,-a.x,0,s.y,u.y,-a.y,0,s.z,u.z,-a.z,0,-s.Dot(eye),-u.Dot(eye),a.Dot(eye),1});
 glBegin(4);
 for(int i=0;i<72;i++){
 double t=i*Pi/36,b=t+Pi/36;
 V l=new V(Math.Cos(t),Math.Sin(t),0),r=new V(Math.Cos(b),Math.Sin(b),0);
 for(int j=0;j<17;j++){
 double k=j/16.0,y=k*1.7-.18;
 V p=pos+(l+Z*y)*29,q=pos+(r+Z*y)*29,d=Z*3.082;
 Sky(p);Sky(q);Sky(p+d);Sky(q);Sky(q+d);Sky(p+d);
 }}
 Celestial(s,u);
 if(pos.z>12){
  ColorOf(0xb9d4e8,1);
  for(int i=0;i<48;i++){
   double t=i*Pi/24;
   Sky(pos-Z*14);Sky(pos+new V(100*Math.Cos(t),100*Math.Sin(t),-14));Sky(pos+new V(100*Math.Cos(t+Pi/24),100*Math.Sin(t+Pi/24),-14));
  }
 }
 Atmosphere(s,u);glEnd();
 glEnable(2929);glEnable(2912);glFogfv(2918,pos.y< -85&&pos.y> -225?new float[]{.74f,.85f,.94f,1}:new float[]{1,.748f,.58f,1});glFogf(2914,(float)(.018-.012*Math.Max(0,Math.Min(1,(-pos.y-22)/70))+.031*sky.front));DrawWastes(eye,a);WorldBegin(eye,s,u,a);glCallList(palette+1);DrawCells(eye,a,s,u,w,h);Shore();DrawMotion();WorldEnd();DrawRelics();DrawMacro(eye);FocusMacro(w,h);
 
 glDisable(2912);glEnable(3042);glBlendFunc(770,771);
 glBegin(4);
 DefenseArt(s,u);FenLights(s,u);FireGlow(s,u);Flecks(s,u);glEnd();glDepthMask(0);glBegin(4);FallsSpray(s,u);CloudSea(s,u);glEnd();glDepthMask(1);SkyPass(w,h,s,u);if(heat){DrawSenses(s,u);Bloodflow(eye,a,w);DrawTrail();}DrawGold(eye,s,u,a);DrawChests(eye,s,u);DrawPeers(eye,s,u);if(third)DrawInsect(a,s,u);glDisable(2929);
 glMatrixMode(5889);glLoadIdentity();glOrtho(0,w,h,0,-1,1);
 glMatrixMode(5888);glLoadIdentity();if(threat>0)Palm(w,h,s,u);Ripple(w,h,s,u);glBegin(4);
 ClimateEdges(w,h);Lightning(w,h);DrawWarning(w,h,s,u);double mid=w*.5;
 if(!gallery){Meters(mid);HuntHud(w,h); }
 if(!gallery&&alert>.01){Rect(mid-70,80,140,3,0x272427);Rect(mid-70,80,140*alert,3,alert>.72?0xff4234:0xffb73d);}
 if(canPierce){Rect(mid-2,h*.5-2,4,4,0x55ffc0);Rect(mid-7,h*.5+7,14,2,0x55ffc0);}
 if(!third){double tip=h*((feeding?.54:.75)-.058*Math.Sin(kick*Pi/.46));
 ColorOf(0x111016,1);Tri(new V(mid-10,h,0),new V(mid+10,h,0),new V(mid,tip,0));
 ColorOf(0x51434a,1);Tri(new V(mid-6,h,0),new V(mid-2,h,0),new V(mid,tip,0));
 for(int i=1;i<=6;i++){double y=tip+(h-tip)*i/7;ColorOf(0x17151b,1);Tri(new V(mid,y,0),new V(mid,y+9,0),new V(mid+i+4,y+13,0));}}
 glEnd();GoldHud(w,h);
 if(!Visible&&Environment.GetEnvironmentVariable("MM_CAPTURE")=="1"){
 byte[] pixels=new byte[w*h*3];glReadPixels(0,0,w,h,6407,5121,pixels);
 using(var img=new Bitmap(w,h)){for(int i=0;i<w*h;i++)img.SetPixel(i%w,h-1-i/w,Color.FromArgb(pixels[i*3],pixels[i*3+1],pixels[i*3+2]));img.Save("capture"+zoom+"-"+fov.Value+".png");}
 }
 SwapBuffers(dc);
}
TrackBar sens=new TrackBar{Minimum=1,Maximum=40,Value=14,Width=220},fov=new TrackBar{Minimum=75,Maximum=130,Value=105,Width=220};
Panel settings=new FlowLayoutPanel{Width=252,Height=508,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(10),BackColor=Color.FromArgb(27,37,39),ForeColor=Color.White,Visible=false};
Point CenterScreenPoint{get{return PointToScreen(new Point(ClientSize.Width/2,ClientSize.Height/2));}}
static double HalfWidth(int degrees){return .003*Math.Tan(degrees*Pi/360);}
static readonly string fovFile=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Saved","FOV.txt");
static int ReadAngle(string value){
 int angle;
 return int.TryParse(value.Trim(),out angle)?Math.Max(75,Math.Min(130,angle)):105;
}
readonly TrackBar flightTune=new TrackBar{Minimum=25,Maximum=200,Value=100,SmallChange=5,TickFrequency=25,Width=212,AccessibleName="Flight speed"};
readonly TrackBar walkTune=new TrackBar{Minimum=50,Maximum=500,Value=200,SmallChange=5,TickFrequency=50,Width=212,Height=29,AutoSize=false,AccessibleName="Walking speed"};
readonly TrackBar fineTune=new TrackBar{Minimum=1,Maximum=50,Value=9,TickFrequency=5,Width=212,Height=29,AutoSize=false,AccessibleName="Feet aiming speed"};
static string SpeedFile{get{return Path.Combine(Path.GetDirectoryName(fovFile),"Walking.txt");}}
void SetupWalking(){
 try{
  if(File.Exists(SpeedFile)){
   string[] values=File.ReadAllLines(SpeedFile);
   int n;
   if(values.Length>=2)for(int i=0;i<Math.Min(3,values.Length);i++){
    TrackBar bar=i==0?walkTune:i==1?fineTune:flightTune;
    if(int.TryParse(values[i],out n))bar.Value=Math.Max(bar.Minimum,Math.Min(bar.Maximum,n));
   }
  }
 }catch(IOException){}catch(UnauthorizedAccessException){}
 var flyLabel=new Label{Width=213,Height=16};
 var walkLabel=new Label{Width=213,Height=16};
 var fineLabel=new Label{Width=213,Height=16};
 var midLabel=new Label{Width=213,Height=17,ForeColor=Color.Aquamarine};
 Action refresh=()=>{
  flyLabel.Text="Flight speed    "+flightTune.Value+"%";
  walkLabel.Text="Walking speed    "+walkTune.Value+" mm/s";
  fineLabel.Text="Looking at feet    "+fineTune.Value+" mm/s";
  midLabel.Text="45 degrees    "+((walkTune.Value+fineTune.Value)*.5).ToString("0.#")+" mm/s";
 };
 flightTune.ValueChanged+=(o,e)=>refresh();walkTune.ValueChanged+=(o,e)=>refresh();fineTune.ValueChanged+=(o,e)=>refresh();refresh();
 settings.Controls.AddRange(new Control[]{walkLabel,walkTune,fineLabel,fineTune,midLabel,flyLabel,flightTune});
}
void SaveAngle(){
 try{Directory.CreateDirectory(Path.GetDirectoryName(fovFile));File.WriteAllText(fovFile,fov.Value.ToString());File.WriteAllLines(SpeedFile,new[]{walkTune.Value.ToString(),fineTune.Value.ToString(),flightTune.Value.ToString()});}
 catch(IOException){Text="Could not save FOV";}
 catch(UnauthorizedAccessException){Text="Could not save FOV";}
}
void Toggle(){
 wheelJump=false;cruiseInput=0;
 if(menu)SaveAngle();
 menu=!menu;settings.Visible=menu;keys.Clear();clicked=feeding=space=armed=false;lesson.Visible=false;
 if(menu)Cursor.Show();else{Cursor.Position=CenterScreenPoint;Cursor.Hide();ActiveControl=null;Focus();}
}
void Init(){
 dc=GetDC(Handle);byte[] p=new byte[40];p[0]=40;p[2]=1;p[4]=37;p[9]=32;p[23]=24;
 if(!SetPixelFormat(dc,ChoosePixelFormat(dc,p),p)||!wglMakeCurrent(dc,wglCreateContext(dc)))throw new Exception("OpenGL initialization failed");
 CompileMacro();Compile();CompileShore();CompileJoints();CompileInsect();CompileMotion();
}
void LoadWorld(){
 sky.Update(0,hourOffset,0,0,false);
 CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;ReadLife();ReadCorridor();ReadDivide();vessels=Circulation("vascular");branches=Circulation("pulse");
 CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
 foreach(string row in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","yard.csv")))yard.Add(new Body(row.StartsWith("crown,")&&row.Split(',').Length==8?row+",8":row));
 foreach(string row in File.ReadLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","glades.csv")))yard.Add(new Body(row.StartsWith("crown,")?row+",8":row));
 foreach(string row in File.ReadLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","homestead.csv")))yard.Add(new Body(row));
 banks.AddRange(yard.FindAll(b=>b.kind=="mistbank"));yard.RemoveAll(b=>b.kind=="mistbank");yard.Add(terrain);
 foreach(string row in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","macro.csv")))yard.Add(new Body(row){macroProxy=true});
 wildFloor.waste=this;LoadPines();LoadShelters();
 relics.AddRange(yard.FindAll(b=>b.kind=="relic"));
 LoadMotion();SetupPeople();ReadGold();ReadTreasures();
 Reset();
}
void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}
void Test(){
 foreach(var b in new[]{MouseButtons.XButton1,MouseButtons.XButton2}){
  int dir=b==MouseButtons.XButton1?-1:1;
  ThumbMove(b);Check(TravelAxis()==dir&&TravelAxis()==dir,"latched direction");
  ThumbMove(b);Check(cruiseInput==dir*2&&TravelAxis()==dir,"boost");
  ThumbMove(b);Check(cruiseInput==dir,"back to normal");
  ThumbMove(b==MouseButtons.XButton1?MouseButtons.XButton2:MouseButtons.XButton1);Check(TravelAxis()==0,"opposite stops");
 }
 foreach(int direction in new[]{-1,1})foreach(int pace in new[]{1,2}){
  cruiseInput=pace*direction;vel=new V(16*direction,0,.42);
  var other=direction==1?MouseButtons.XButton1:MouseButtons.XButton2;
  ThumbMove(other);Check(vel.Len==0&&cruiseInput==0,"instant stop");
  ThumbMove(other);Check(cruiseInput==-direction,"reverse normal");
  ThumbMove(other);Check(cruiseInput==-2*direction,"reverse boost");
  ThumbMove(direction==1?MouseButtons.XButton2:MouseButtons.XButton1);
 }
 ThumbMove(MouseButtons.XButton2);ThumbMove(MouseButtons.XButton2);ThumbMove(MouseButtons.XButton1);Check(TravelAxis()==0,"stop boost");
 ThumbMove(MouseButtons.XButton1);Check(TravelAxis()==-1,"reverse after stop");
 keys.Add(Keys.W);Check(TravelAxis()==1&&cruiseInput==0,"manual takeover");keys.Remove(Keys.W);
 Reset();pos=new V(-4,0,1);MouseJump(true);Step(.05);MouseJump(false);Check(air&&vel.z>2,"wheel jump");
 MouseJump(true);Step(.2);keys.Add(Keys.Space);MouseJump(false);Check(space,"mixed jump held");
 Step(.141);Check(!air&&fall,"wheel flight hold");keys.Clear();ReleaseJump();Reset();
 TestZoom();CampTest();VisionTest();
 Check(ReadAngle("74")==75&&ReadAngle("140")==130&&ReadAngle("bad")==105&&ReadAngle(" 91 ")==91,"FOV settings");
 Check(HalfWidth(75)<HalfWidth(105)&&HalfWidth(105)<HalfWidth(130),"FOV projection");
 for(int i=0;i<120;i++)Step(1.0/120);
 Check(Math.Abs(energy-1+1.0/225)<1e-8&&Math.Abs(health-1+1.0/900)<1e-8,"flight");
 pos=new V(0,0,.03);Jump();for(int i=0;i<169;i++)Step(.002);
 Check(air,"early landing");for(int i=0;i<30;i++)Step(.002);Check(!air&&!fall,"landing");
 Reset();pos=new V(10.64,-.17,4.307);pitch=-1.5;clicked=true;energy=0.1;
 Step(.002);Check(!feeding&&Hint().Contains("land"),"hover cannot feed");
 Jump();for(int i=0;i<175;i++)Step(.002);
 Check(feet!=null&&!feeding,"landing must not reuse an old click "+pos.z+" "+(riding==null?"fall":riding.kind+" "+riding.color.ToString("X")));
 space=armed=false;pitch=0;clicked=true;Step(.002);Check(!feeding&&Hint().Contains("aim"),"aim required");
 pitch=-1.5;Step(.002);Check(!feeding&&canPierce,"click required");
 clicked=true;Step(.002);Step(.002);Check(feeding,"latch");
 clicked=true;Step(.002);Check(!feeding,"release");
 clicked=true;Step(.002);pitch=0;Step(.002);Check(!feeding,"aim break");
 pitch=-1.5;clicked=true;Step(.002);Jump();Step(.002);Check(!feeding,"takeoff break");
 Reset();pos=new V(10.64,-.17,4.304);air=false;pitch=-1.5;energy=.1;Step(.002);clicked=true;
 for(int i=0;i<1100&&!full;i++)Step(1.0/120);
 Check(full&&threat==0&&Sated,"feed "+health+" "+energy+" "+full+" "+threat+" "+feeding+" "+canPierce+" "+pos.z+" "+pitch+" "+fall);
 Check(!feeding&&learned==1,"completion");
 Reset();energy=.5;Animate();pos=yard.Find(p=>p.kind=="pet"&&p.color==0x855436&&p.h.x>.3).p+Z*.167;air=false;pitch=-1.5;Step(.002);clicked=true;Step(.002);
 Check(feeding&&feet.kind=="pet","pet feeding");
 Reset();energy=.5;Body snake=yard.Find(b=>b.kind=="snake"&&b.h.z>.07);
 pos=snake.p+Z*(snake.h.z+R);air=false;pitch=-1.5;Step(.002);clicked=true;Step(.002);
 Check(feeding&&feet.kind=="snake"&&health>.99&&slow<=0,"safe snake meal");
 learned=3;Check(Hint()=="","retire tutorial");learned=0;
 Reset();pos=new V(0,0,R);air=false;pitch=-1.5;Step(.002);clicked=true;Step(.002);
 Check(!feeding,"ground cannot feed");full=true;
 cycle=20;pos=new V(2,2,.132);air=false;keys.Add(Keys.E);for(int j=0;j<500;j++)Step(.01);Check(eggs==1,"eggs");Reset();Check(Math.Abs(pos.x-2)<.001,"nest");nest=new V(-2,0,.51);
 keys.Clear();
 for(int mode=0;mode<3;mode++){
 Reset();air=false;pos=new V(0,0,R);energy=.4;
 if(mode>0)keys.Add(Keys.W);if(mode==2)keys.Add(Keys.ShiftKey);
 for(int i=0;i<100;i++)Step(.0025);
 Check(Math.Abs(energy-.4-.125/(mode==0?120:mode==1?300:600))<1e-8,"recovery "+mode);
 keys.Clear();
 }
 Reset();keys.Add(Keys.W);
 for(int i=0;i<2100;i++)Step(.0025);
 Check(pos.x>8.1&&health>.99,"window route");
 keys.Clear();Reset();pos=new V(7.8,0,.6);vel=new V(8,0,0);
 for(int i=0;i<30;i++)Step(.002);Check(health>.96&&health<.999&&pos.x<8,"collision");
 Check(ImpactLoss(2)==0&&ImpactLoss(16)<.055&&ImpactLoss(40)<.32&&ImpactLoss(80)>1,"high-speed impact curve");
}
[STAThread]static void Main(string[] args){
 var g=new Flight();g.LoadWorld();
 if(args.Length>0){
  try{
   if(args[0]=="multiplayer"){g.LanLobby();return;}
   if(args[0]=="swarm-test"){g.SwarmTest();return;}
   if(args[0]=="lan"){using(g.room=new SwarmLink(Environment.GetEnvironmentVariable("MM_ADDRESS")??"host",SwarmLink.Port)){g.Controls.Add(g.squad);g.RunGame();}return;}
   if(args[0]=="wing-test"){g.EncounterTest();return;}
   if(args[0]=="families"){g.FamilyPhotos();return;}
   if(args[0]=="family-test"){g.FamilyTest();return;}
   if(args[0]=="food-test"){g.FoodTest();return;}
   if(args[0]=="hunt-test"){g.HuntTest();return;}
   if(args[0]=="recess-test"){g.RecessTest();return;}
   if(args[0]=="effects-panel"){g.RunGame(true);return;}
   if(args[0]=="soundtrack"){g.MixTest();return;}
   if(args[0]=="grove-run"){g.GroveRun();return;}
   if(args[0]=="east"){g.EastPhotos();return;}
   if(args[0]=="world"){g.WorldPhotos();return;}
   if(args[0]=="macro"){g.MacroPhotos();return;}
   if(args[0]=="breeze"){g.BreezeTest();return;}
   if(args[0]=="expedition"){g.ExpeditionTest();return;}
   if(args[0]=="gold"){g.GoldTest();return;}
   if(args[0]=="founder"){g.PreviewTest();File.Copy("Preview0.png","Founder.png",true);return;}
   using(var trial=new Flight()){trial.LoadWorld();trial.ChallengeTest();trial.PierceTest();trial.PeopleTest();trial.WildlifeTest();trial.CabinTest();trial.RiverTest();trial.CoastTest();trial.EncounterTest();trial.MemoryTest();trial.FoodTest();trial.ClimateTest();trial.WeatherTest();trial.RecessTest();trial.HuntTest();}
   g.Test();g.ControllerTest();g.LivingTest();g.EvolutionTest();
   if(args[0]=="render"){
    g.Reset();g.LoadScore();g.EffectsTest();
    for(int k=0;k<5;k++){
     g.air=k!=1;g.nightScore=k==4;g.alert=k==2?.5:0;g.slow=k==3?1:0;
     for(int j=0;j<120;j++)g.MixBlock();
     g.Check(g.gains[k]>.58&&Array.Exists(g.pcm,x=>Math.Abs((int)x)>40),"score "+k);
    }
    g.quietScore=true;for(int j=0;j<180;j++)g.MixBlock();
    g.Check(!Array.Exists(g.pcm,x=>Math.Abs((int)x)>5),"mute music");
    g.Reset();g.Animate();if(args.Length>1&&(args[1]=="school"||args[1]=="weather"||args[1]=="divide"||args[1]=="river"||args[1]=="coast"||args[1]=="surge"||args[1]=="coat"||args[1]=="ripple"||args[1]=="meters"||args[1]=="thermal"||args[1]=="eggs"||args[1]=="cabin"||args[1]=="shore"||args[1]=="living"||args[1]=="people")){g.gallery=true;g.senses=false;}else if(args.Length>1&&args[1]=="grove"){g.gallery=true;g.senses=false;}else if(args.Length>1&&args[1]=="palm"){g.pos=new V(-14,-5.7,1.88);g.heading=new V(.88,.475,0).Unit;g.pitch=-.20;g.target=g.pos;g.threat=.174;g.gallery=true;}else if(args.Length>1&&args[1]=="jump"){g.pos=new V(-14,-5.7,1.88);g.heading=new V(.88,.475,0).Unit;g.pitch=-.20;g.gallery=true;g.air=false;g.Jump();g.Step(.22);}else if(args.Length>1&&args[1]=="senses"){g.pos=new V(-14,-5.7,1.88);g.heading=new V(.88,.475,0).Unit;g.pitch=-.20;g.gallery=true;}else if(args.Length>1&&args[1]=="valley"){g.ValleyStart();g.gallery=true;}else if(args.Length>1){g.pos=new V(-15,-4,3);g.pitch=-.26;}g.ClientSize=g.gallery?new Size(1440,900):new Size(960,540);g.Init();
    if(args.Length>1&&args[1]=="school"){g.SchoolPhotos();}else if(args.Length>1&&args[1]=="weather"){g.WeatherPhotos();}else if(args.Length>1&&args[1]=="divide"){g.DividePhotos();}else if(args.Length>1&&args[1]=="river"){g.RiverPhotos();}
    else if(args.Length>1&&args[1]=="coast"){
     g.fov.Value=85;g.zoom=0;
     Action<string> shot=n=>{g.Draw();File.Copy("capture0-85.png",n+".png",true);};
     g.VisitCoast(false);shot("Beach");g.VisitCoast(true);shot("Well");
     g.pos=new V(36,7.8,-10.74);g.pitch=-1.31;shot("Cistern");
     g.pos=new V(1,97.2,.26);g.pitch=-.04;shot("Keep");
    }else if(args.Length>1&&args[1]=="surge"){
     g.PondTour();g.gallery=false;g.cones=false;g.fov.Value=86;g.zoom=0;
     g.flow=4;g.StartRush();g.Draw();File.Copy("capture0-86.png","Surge.png",true);
     g.veinUsed=false;g.flow=2;g.StartRush();g.Draw();File.Copy("capture0-86.png","Purple.png",true);
     g.surge=0;g.Draw();File.Copy("capture0-86.png","Clear.png",true);
    }else if(args.Length>1&&args[1]=="coat"){
     g.fov.Value=75;g.zoom=2;g.boom=.061;g.pos=new V(-15.99,-1,.5);g.heading=new V(1,0,0);g.pitch=-.12;g.cones=false;
     for(int i=0;i<4;i++){g.generation=i+1;g.build.Clear();g.build.Add(new[]{3,8,1,5}[i]);g.Draw();File.Copy("capture2-75.png","Coat"+i+".png",true);}
    }else if(args.Length>1&&args[1]=="ripple"){
     g.gallery=false;g.cones=false;g.fov.Value=86;g.zoom=0;g.PondTour();g.cycle=20;g.energy=.78;
     g.dangerPoint=g.pos+new V(1,.21,.1);g.threat=.174;g.target=g.pos;g.slow=2;
     Action<string> shot=n=>{g.Draw();File.Copy("capture0-86.png",n+".png",true);};
     g.mood=4.8;g.TrackRipple(.36);shot("Heartwave");g.ripples=false;shot("RippleOff");g.ripples=true;g.threat=0;g.vel=new V(8,0,0);g.TrackRipple(.065);shot("Wake");
    }else if(args.Length>1&&args[1]=="meters"){
     g.gallery=false;g.cones=false;g.fov.Value=86;g.zoom=0;g.PondTour();g.cycle=20;g.health=.84;g.energy=.72;
     g.Draw();File.Copy("capture0-86.png","Meters.png",true);
     foreach(int count in new[]{1,37,100}){
      g.eggs=count/10;g.laid=count%10;g.Draw();File.Copy("capture0-86.png","EggMeter"+count+".png",true);
     }
    }else if(args.Length>1&&args[1]=="thermal"){
     g.fov.Value=79;g.zoom=0;g.pos=new V(-12.01,-4.86,.66);g.heading=new V(.88,.62,0).Unit;g.pitch=-.13;
     g.cones=true;g.senses=true;g.flightClock=0;g.PeopleTick(0,true);g.Animate();
     Action<string> photo=n=>{g.Draw();File.Copy("capture0-79.png",n+".png",true);};
     photo("BeforeV");g.cones=g.senses=false;photo("NormalFiltered");g.cones=g.senses=true;
     g.heat=true;photo("Heat");g.cones=g.senses=false;photo("VesselsOnly");g.cones=g.senses=true;g.heat=false;photo("AfterV");g.heat=true;
     g.flightClock=.26;photo("Pulse");
     g.pos=new V(-12.17,-2.93,1.52);g.heading=new V(.92,.37,0).Unit;photo("CamperHeat");
     g.cones=false;
     for(int tick=1;tick<=288;tick++){g.flightClock=tick/16.0;g.PeopleTick(.0625);g.Animate();}
     g.pos=new V(-13,-5.9,1.36);g.heading=new V(1,.35,0).Unit;g.pitch=-.15;photo("Scent");
     using(var scene=new Bitmap("Scent.png"))
     using(var card=new ComicPrompt()){
      card.Caption("Skeeter-Time!    /    Behind",scene.Width,1);
      card.DrawToBitmap(scene,new Rectangle((scene.Width-card.Width)/2,PromptTop(scene.Height),card.Width,card.Height));
      scene.Save("Comic.png",System.Drawing.Imaging.ImageFormat.Png);
     }
    }else if(args.Length>1&&args[1]=="eggs"){
     g.fov.Value=95;g.zoom=0;g.pos=new V(2,2,.134);g.air=false;g.pitch=-1.52;
     g.cycle=20;g.roe.Clear();g.sacs.Clear();g.sacSize.Clear();g.eggs=g.laid=0;g.keys.Add(Keys.E);
     for(int i=1;i<=10;i++){
      g.Water(true,.5);
      if(i==5){
       g.zoom=6;g.boom=g.stops[6];g.Draw();
       using(var view=new Bitmap("capture4-95.png"))using(var guide=new ComicPrompt()){
        guide.Caption("Laying    /    "+g.laid+" of 10",view.Width,2);
        guide.DrawToBitmap(view,new Rectangle((view.Width-guide.Width)/2,PromptTop(view.Height),guide.Width,guide.Height));
        view.Save("HalfClutch.png",System.Drawing.Imaging.ImageFormat.Png);
       }
       g.zoom=0;g.boom=0;
      }
      if(i==1||i==5||i==10){g.Draw();File.Copy("capture0-95.png","Clutch"+i+".png",true);}
     }
     g.zoom=6;g.boom=g.stops[6];g.pos-=g.heading*.021;g.Draw();
     using(var scene=new Bitmap("capture4-95.png"))using(var card=new ComicPrompt()){
      card.Caption(g.notice,scene.Width,2);
      card.DrawToBitmap(scene,new Rectangle((scene.Width-card.Width)/2,PromptTop(scene.Height),card.Width,card.Height));
      scene.Save("EggView.png",System.Drawing.Imaging.ImageFormat.Png);
     }
     g.pos=new V(8.87,-2.52,.154);g.pitch=-.24;g.boom=.082;g.zoom=3;g.vel=new V(.44,0,0);g.stridePhase=1.57;g.Draw();File.Copy("capture3-95.png","StepA.png",true);
     g.stridePhase+=Pi;g.Draw();File.Copy("capture3-95.png","StepB.png",true);
    }else if(args.Length>1&&args[1]=="cabin"){
     g.fov.Value=92;g.zoom=0;g.flightClock=1;g.PeopleTick(1,true);g.Animate();
     Action<string,V,V,double> photo=(name,p,h,a)=>{g.pos=p;g.heading=h.Unit;g.pitch=a;g.Draw();File.Copy("capture0-92.png",name+".png",true);};
     photo("Cabin",new V(-1.5,3.4,3.43),new V(1,-.085,0),.076);
     photo("Hearth",new V(9.48,.83,1.55),new V(.58,-1,0),-.13);
     photo("Garage",new V(8.11,4.81,2.43),new V(1,.465,0),-.43);
     photo("Master",new V(8.47,.8,5.24),new V(1,-.41,0),-.32);
     photo("Crib",new V(15.05,-.53,5.26),new V(1,-.96,0),-.74);
     photo("Kitchen",new V(14.58,.47,1.54),new V(.58,-1,0),-.18);
     photo("Bath",new V(15.25,2.16,1.63),new V(1,.15,0),-.36);
    }else if(args.Length>1&&args[1]=="shore"){
     g.fov.Value=86;g.zoom=0;g.pos=new V(-15.99,-1,.50);g.heading=new V(1,0,0);g.pitch=-.055;
     g.flightClock=0;g.PeopleTick(0,true);g.Animate();
     for(int i=0;i<3;i++){
      g.slow=i==2?1:0;g.vel=new V(i==0?8:2,0,0);g.Draw();g.Check(g.shoreTier==i,"shore tier");
      File.Copy("capture0-86.png","Bank"+i+".png",true);
     }
     g.pos=new V(-11.67,-9.34,2.44);g.heading=new V(0,1,0);g.pitch=-.13;g.flightClock=2.825;g.Animate();g.Draw();File.Copy("capture0-86.png","Glider.png",true);
     g.pos=new V(-6.4,-6.25,2.4);g.heading=new V(1,.92,0).Unit;g.pitch=-.21;g.flightClock=19;g.PeopleTick(0,true);g.Animate();g.Draw();File.Copy("capture0-86.png","Tent.png",true);
     g.pos=new V(-12.6,-5.55,.59);g.heading=new V(1,.42,0).Unit;g.pitch=-.22;g.flightClock=32;g.Animate();g.Draw();File.Copy("capture0-86.png","Play.png",true);
    }else if(args.Length>1&&args[1]=="people"){
     g.fov.Value=75;g.zoom=0;g.cones=false;g.pos=new V(-13.4,-4.6,1.55);g.heading=new V(.88,.475,0).Unit;g.pitch=-.12;
     g.flightClock=0;g.PeopleTick(0,true);g.Animate();g.Draw();File.Copy("capture0-75.png","Camp.png",true);
     g.flightClock=8;g.PeopleTick(8,true);g.Animate();g.pos=new V(-5,-.5,1.42);g.heading=new V(-.9,-.5,0).Unit;g.Draw();File.Copy("capture0-75.png","Walk.png",true);
    }else if(args.Length>1&&args[1]=="living"){
     g.fov.Value=75;g.zoom=0;
     g.flightClock=0;g.Animate();
     for(int j=9;j<=10;j++){g.Grove(j);g.Draw();File.Copy("capture0-75.png","Clearing"+j+".png",true);}
     g.Grove(6);g.flightClock=3.92;g.Animate();g.Draw();File.Copy("capture0-75.png","Leap.png",true);
     g.Reset();g.pos=new V(-14,-5.7,1.88);g.heading=new V(.88,.475,0).Unit;g.pitch=-.12;
     g.UpdateNearby();g.Draw();File.Copy("capture0-75.png","Hearing.png",true);
     g.Reset();g.pos=new V(2,2,.134);g.air=false;
     for(int i=0;i<3;i++){g.pos=new V(2,2+.034*i,.134);g.EggClock(5);g.EggClock(20);g.keys.Add(Keys.E);g.Water(true,5);g.keys.Clear();g.Step(.001);}
     g.pos=new V(1.993,2.034,.189);g.pitch=-1.46;g.Draw();File.Copy("capture0-75.png","Spawn.png",true);
    }else if(args.Length>1&&args[1]=="grove"){
     for(int i=6;i<=8;i++){g.Grove(i);g.zoom=0;g.fov.Value=75;g.Draw();File.Copy("capture0-75.png","grove"+i+".png",true);}
    }else foreach(int degrees in new int[]{75,130,105}){
     g.fov.Value=degrees;
     for(int i=0;i<g.stops.Length;i++){g.zoom=i;g.Ease(1);g.Draw();}
    }
   }
   Console.WriteLine("PASS");
  }catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}
  return;
 }
 g.RunGame();
}
void Grove(int view){
 Reset();
 if(view==6){pos=new V(-60.1,8,2.4);pitch=2*Pi/180;}
 if(view==7){pos=motions[33].At(flightClock).Apply(new V(-110,18,0))+new V(-3.2,-2.6,1.02);heading=new V(3.2,2.6,0).Unit;pitch=-Pi/180;}
 if(view==9){pos=new V(-60.65,-24.55,1.16);heading=new V(2.65,2.55,0).Unit;pitch=.009;}
 if(view==10){pos=motions[55].At(flightClock).Apply(new V(62,42,0))+new V(-.69,-.77,.42);heading=new V(.69,.77,0).Unit;pitch=-.093;}
 if(view==8){pos=new V(-66.75,7.05,1.38);pitch=Pi/11;}
}
bool borderless;
Rectangle windowBounds;
FormWindowState savedState;
void Fullscreen(){
 SuspendLayout();
 if(!borderless){
  savedState=WindowState;
  windowBounds=savedState==FormWindowState.Normal?Bounds:RestoreBounds;
  Rectangle display=Screen.FromControl(this).Bounds;
  WindowState=FormWindowState.Normal;FormBorderStyle=FormBorderStyle.None;Bounds=display;
 }else{
  WindowState=FormWindowState.Normal;FormBorderStyle=FormBorderStyle.Sizable;
  Bounds=windowBounds;WindowState=savedState;
 }
 borderless=!borderless;
 ResumeLayout(true);
 if(Visible&&!menu&&!choosing)Cursor.Position=CenterScreenPoint;
}
protected override bool ProcessCmdKey(ref Message msg,Keys keyData){
 if(keyData==(Keys.Alt|Keys.Enter)){
  if((msg.LParam.ToInt64()&0x40000000)==0)Fullscreen();
  return true;
 }
 return base.ProcessCmdKey(ref msg,keyData);
}
void RunGame(bool previewPanel=false){
 LoadSwarm();StartEvolution();
 var departures=new Random();foreach(var a in habitat.animals)a.seed=departures.Next(1,2147483646);
 if(!previewPanel){LoadStats(Path.Combine(Path.GetDirectoryName(SwarmFile),"Expedition.txt"));FormClosing+=(o,e)=>SaveStats();LoadDiscoveries(Path.Combine(Path.GetDirectoryName(SwarmFile),"Discoveries.txt"));habitatFile=Path.Combine(Path.GetDirectoryName(SwarmFile),"Habitat.txt");WildlifeSave(true);FormClosing+=(o,e)=>WildlifeSave(false); }
 ClientSize=new Size(1280,720);MinimumSize=new Size(640,400);StartPosition=FormStartPosition.CenterScreen;KeyPreview=true;
 settings.Location=new Point(ClientSize.Width-272,55);settings.Height=Math.Min(774,ClientSize.Height-60);Resize+=(o,e)=>settings.Height=Math.Max(160,Math.Min(774,ClientSize.Height-60));settings.Anchor=AnchorStyles.Top|AnchorStyles.Right;
 settings.Controls.Add(new Label{Text="Mouse / stick sensitivity",Width=210});settings.Controls.Add(sens);
 try{if(File.Exists(fovFile))fov.Value=ReadAngle(File.ReadAllText(fovFile));}
 catch(IOException){}catch(UnauthorizedAccessException){}
 var angleLabel=new Label{Text="Field of view   "+fov.Value+"\u00b0",Width=144};
 var resetAngle=new Button{Text="Reset",Width=64,Height=23,FlatStyle=FlatStyle.Flat};
 resetAngle.Click+=(o,e)=>fov.Value=105;
 fov.TickFrequency=5;
 fov.ValueChanged+=(o,e)=>{angleLabel.Text="Field of view   "+fov.Value+"\u00b0";if(menu)Draw();};
 FormClosing+=(o,e)=>{if(menu)SaveAngle();};
 var angleRow=new FlowLayoutPanel{Width=220,Height=29,Margin=Padding.Empty};angleRow.Controls.Add(angleLabel);angleRow.Controls.Add(resetAngle);settings.Controls.Add(angleRow);settings.Controls.Add(fov);
 SetupWalking();SetupDifficulty();SetupSlow();SetupHeat();SetupDeprivation();SetupSenseTime();SetupRain();SetupEffects();var resume=new Button{Text="Resume",Width=208,Height=32,FlatStyle=FlatStyle.Flat};resume.Click+=(o,e)=>Toggle();settings.Controls.Add(resume);
 foreach(Control item in settings.Controls){
  item.Margin=new Padding(3,0,3,1);
  if(item is TrackBar){((TrackBar)item).AutoSize=false;item.Height=28;}
 }
 Controls.Add(settings);
 if(previewPanel){
  Controls.Remove(settings);settings.Visible=true;settings.CreateControl();settings.PerformLayout();
  using(var shot=new Bitmap(settings.Width,settings.Height)){
   settings.DrawToBitmap(shot,new Rectangle(0,0,shot.Width,shot.Height));shot.Save("Effects.png");
  }
  Check(resume.Bottom<settings.Height,"settings fit");
  ToggleEffect(3);Check(MusicOff&&WingsOff,"mute shortcut");ToggleEffect(3);Check(!silence,"restore shortcut");
  return;
 }
 var choice=new Inheritance(this);string panelState="";double lastPreview=-1;
 Controls.Add(choice);
 lesson=new ComicPrompt{Visible=false};
 Controls.Add(lesson);
 lesson.MouseDown+=(o,e)=>{if(e.Button==MouseButtons.Middle)MouseJump(true);else ThumbMove(e.Button);padUsed=false;if(e.Button==MouseButtons.Left&&!menu)clicked=true;};
 var gear=new Button{Text="\u2699",Font=new Font("Segoe UI Symbol",15),TabStop=false,Size=new Size(40,40),Location=new Point(ClientSize.Width-56,12),Anchor=AnchorStyles.Top|AnchorStyles.Right,FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=Color.FromArgb(27,37,39)};
 Controls.Add(gear);SetupBook();ActiveControl=null;gear.Click+=(o,e)=>{if(!choosing&&overlay!=2){if(overlay==1)Overlay(0);Toggle();}};
 KeyDown+=(o,e)=>{padUsed=false;
 if(overlay>0&&!e.Alt){e.SuppressKeyPress=true;CabinetKey(e.KeyCode);return;}
 if(e.KeyCode==Keys.K){if(keys.Add(e.KeyCode))ToggleEffect(3);e.SuppressKeyPress=true;return;}
 if(choosing){
  if(e.Alt&&e.KeyCode==Keys.F4)return;
  e.SuppressKeyPress=true;if(!keys.Add(e.KeyCode))return;
  if(draft==4){CancelSwap();return;}
  if(e.KeyCode==Keys.Back){CancelSwap();return;}
  if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right||e.KeyCode==Keys.Up||e.KeyCode==Keys.Down){mutation=(mutation+(e.KeyCode==Keys.Left||e.KeyCode==Keys.Up?3:1))%4;return;}
  if(e.KeyCode==Keys.P&&draft==3&&brood>=4){protectedSlot=mutation;return;}
  Choose(e.KeyCode==Keys.Enter?mutation:(int)e.KeyCode-(int)Keys.D1);return;
 }
 if(e.Alt&&e.KeyCode==Keys.F4)return;
 if(!keys.Add(e.KeyCode)){if(!menu)e.SuppressKeyPress=true;return;}
 if(e.KeyCode==Keys.Escape){Toggle();e.SuppressKeyPress=true;return;}
 if(menu)return;
 e.SuppressKeyPress=true;
 if(e.KeyCode==Keys.W||e.KeyCode==Keys.S||e.KeyCode==Keys.Up||e.KeyCode==Keys.Down)cruiseInput=0;
 if(e.KeyCode==Keys.P){Overlay(1);return;}
 if(e.KeyCode==Keys.E&&!onPond){var box=CloseChest();if(box!=null){OpenBox(box);return;}}
 if(e.KeyCode==Keys.F)ToggleSkeeter();
 if(e.KeyCode==Keys.Space&&!space)Jump();
 if(e.KeyCode==Keys.I){draft=4;choosing=true;space=armed=false;}
 if(e.KeyCode==Keys.F4&&!e.Alt&&!nightRun&&(room==null||room.host)){nightRun=true;hourOffset=1620-flightClock;locations=0;evening=1080;ShowNote("Three nurseries before dawn   /   18 minutes");}
 if(e.KeyCode==Keys.F2){PondTour();pos=new V(4,-2.55,1.58);pitch=0;UpdateNearby();}
 if(e.KeyCode==Keys.F3)PondTour();
 if(e.KeyCode==Keys.O){PondTour();space=tap=armed=false;pos=new V(2,106,3.45);heading=new V(0,1,0);pitch=-.13;UpdateNearby();}
 if(e.KeyCode==Keys.Insert)VisitEast();
 if(e.KeyCode==Keys.J&&!e.Control){VisitMacro(stop);stop=(stop+1)%tourNames.Length;}
 if(e.KeyCode==Keys.H&&!e.Control){macro=!macro;ShowNote(macro?"Macro Vision   /   Adaptive":"Macro Vision   /   Base mesh");}
 if(e.KeyCode==Keys.Home){PondTour();space=tap=armed=false;pos=new V(40,5,3.2);heading=new V(1,.08,0).Unit;pitch=-.08;UpdateNearby();}
 if(e.KeyCode==Keys.F11)VisitDivide();
 if(e.KeyCode==Keys.Y)VisitRiver();
 if(e.KeyCode==Keys.L||e.KeyCode==Keys.U)VisitCoast(e.KeyCode==Keys.U);
 if(e.KeyCode==Keys.F5)Tour();
 if(e.KeyCode==Keys.R)Reset();
 if(e.KeyCode==Keys.G)cones=!cones;
 if(e.KeyCode==Keys.T)senses=!senses;
 if(e.KeyCode==Keys.V)heatBox.Checked=!heatBox.Checked;
 if(e.KeyCode==Keys.F1)ValleyStart();
 if(e.KeyCode==Keys.H&&e.Control)gallery=!gallery;
 if(e.KeyCode==Keys.J&&e.Control)steady=!steady;
 if(e.KeyCode>=Keys.F6&&e.KeyCode<=Keys.F10)Grove(6+(int)e.KeyCode-(int)Keys.F6);
 if(e.KeyCode==Keys.C){Reset();pos=new V(-15,-4,3);pitch=-.26;}
 if(e.KeyCode==Keys.M)ToggleEffect(1);
 if(e.KeyCode==Keys.N)nightScore=!nightScore;
 if(e.KeyCode==Keys.B)ToggleEffect(0);
 if(e.KeyCode==Keys.X&&cd<=0&&energy>DashCost){vel=(K(Keys.A)?up.Cross(heading)*-1:K(Keys.D)?up.Cross(heading):air?Aim:heading)*7;energy-=DashCost;dodge=.09;cd=.55;DashGene();}
 };
 KeyUp+=(o,e)=>{keys.Remove(e.KeyCode);if(e.KeyCode==Keys.Space&&!heldA&&!wheelJump)ReleaseJump();};
 MouseUp+=(o,e)=>{if(e.Button==MouseButtons.Middle)MouseJump(false);};
 lesson.MouseUp+=(o,e)=>{if(e.Button==MouseButtons.Middle)MouseJump(false);};
 MouseWheel+=(o,e)=>AdjustZoom(e.Delta);MouseDown+=(o,e)=>{if(e.Button==MouseButtons.Middle)MouseJump(true);else ThumbMove(e.Button);if(e.Button==MouseButtons.Left&&!menu&&!choosing)clicked=true;};
 Deactivate+=(o,e)=>{yStart=-1;if(!menu&&!choosing)Toggle();};
 Show();ActiveControl=null;Init();Animate();Draw();Cursor.Hide();Cursor.Position=CenterScreenPoint;
 var clock=Stopwatch.StartNew();double last=0;
 var timer=new Timer{Interval=1};
 timer.Tick+=(o,e)=>{
 double now=clock.Elapsed.TotalSeconds,dt=Math.Min(.05,now-last);last=now;
 if(room!=null)RoomTick(now,dt);
 PollPad(dt);SoundTick();if(overlay!=0){spinTime=now;ledger.Invalidate();return;}if(WindowState==FormWindowState.Minimized)return;if(menu){if(ClientSize.Width!=lastWidth||ClientSize.Height!=lastHeight)Draw();return;}
 Point c=CenterScreenPoint,m=Cursor.Position;if(choosing||choice.Visible)m=c;else Cursor.Position=c;
 double angle=(m.X-c.X)*sens.Value*.00018+lookX*Math.Abs(lookX)*dt*3.2*sens.Value/14;
 roll+=((steady||!air?0:Math.Max(-.075,Math.Min(.075,angle/Math.Max(.001,dt)*.03))*Math.Min(1,vel.Len/2))-roll)*(1-Math.Exp(-dt*5));
 heading=(heading*Math.Cos(angle)+up.Cross(heading)*Math.Sin(angle)).Unit;
 pitch=Math.Max(-1.55,Math.Min(1.55,pitch+lookY*Math.Abs(lookY)*dt*2.35*sens.Value/14-(m.Y-c.Y)*sens.Value*.00018));
 if(choosing&&swatFlash>0){
  swatFlash-=dt;lesson.Caption("Swatted!",ClientSize.Width,1);
  lesson.Location=new Point((ClientSize.Width-lesson.Width)/2,PromptTop(ClientSize.Height));lesson.Visible=true;return;
 }
 swatFlash=0;
 if(choosing){
  lesson.Visible=false;
  if(!choice.Visible){Cursor.Show();Draw();choice.Show();choice.BringToFront();}
  int width=Math.Min(1030,Math.Min(ClientSize.Width-12,(ClientSize.Height-12)*1030/choice.DesignHeight));
  choice.Size=new Size(width,width*choice.DesignHeight/1030);
  choice.Location=new Point((ClientSize.Width-choice.Width)/2,(ClientSize.Height-choice.Height)/2);
  string state=mutation+"|"+(draft>0?DraftText():ChoiceText());
  if(panelState!=state||now-lastPreview>=1.0/30){panelState=state;lastPreview=now;showcase=now;PlayLastFlight(now);RenderPortrait();choice.Invalidate();}
  Text="MOSQUITO MAN   /   MACRO GROVE";return;
 }
 if(choice.Visible){panelState="";choice.Hide();Cursor.Hide();Cursor.Position=c;}
 if(inheritPending){inheritPending=false;OpenBox(null);if(overlay!=0)return;}
 if(!recording)StartRecording();
 SampleFlight(dt);
 double realDt=dt;Predict(dt);double world=WorldStep(dt);if(!Shared)dt*=TimeRate;flightClock+=world;PeopleTick(world);Animate();WeatherTick();
 while(dt>0){double d=Math.Min(vel.Len*MoveRate>5?Math.Min(.0007,.014/(vel.Len*MoveRate)):.0025,dt);Step(d);dt-=d;}
 if(!choosing){TrackStats(realDt);Discover(realDt);}
 TrackRipple(realDt);
 string hint=biteIssueTime>0&&!gallery?biteIssue:FlowHint();if(hint.Length==0)hint=EggHint();if(hint.Length==0)hint=HumanHint();if(hint.Length==0)hint=Hint();if(hint.Length==0&&messageTime>0&&!gallery)hint=banner;if(!onPond&&CloseChest()!=null)hint=padUsed?"X   Open treasure":"E   Open treasure";if(alert>.72&&!gallery)hint=tracked?"SPOTTED!":"HEARD YOU!";if(!gallery&&!String.IsNullOrEmpty(counter))hint=counter;if(threat>0&&!gallery)hint="DODGE!";if(slow>0&&!gallery)hint="DANGER    /    "+Direction();if(padUsed)hint=hint.Replace("Left click","RT").Replace("Click","RT").Replace("Space","A");lesson.Visible=hint.Length>0;
 if(lesson.Visible){
  bool plain=hint==banner&&hint.IndexOf("HEARD YOU")<0&&hint.IndexOf("SPOTTED YOU")<0&&!hint.Contains("Brushed")&&!hint.Contains("Seek cover")&&!hint.Contains("Scratch");
  lesson.Caption(hint,ClientSize.Width,plain?3:slow>0||threat>0||alert>.72||canPierce&&flow==4?1:canPierce||nearPond?2:0);
  lesson.Location=new Point((ClientSize.Width-lesson.Width)/2,PromptTop(ClientSize.Height));
 }
 Text="MOSQUITO MAN   /   MACRO GROVE    J Tour    H Detail   |     Generation "+generation+"   "+(int)Math.Round(100*BodyScale)+"%    Eggs "+EggCount+"/100"+"     "+(slow>0?"SKEETER-TIME":threat>0?"DODGE!":feeding?"Feeding":"J   /   Macro   Home   /   School   F11   /   Divide     Y   /   River     V   /   Senses     L   /   Beach     U   /   Well")+"     [Esc] Settings";
 Draw();
 };
 StartAudio();timer.Start();Application.Run(this);
}
}


















