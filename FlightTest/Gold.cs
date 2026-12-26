using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
partial class Flight {
 sealed class Treasure {
  public int id,track;
  public V anchor,last;
  public string name;
  public V At(Flight g){return track==0?anchor:g.motions[track].current.Apply(anchor);}
 }
 readonly List<Treasure> gold=new List<Treasure>();
 readonly HashSet<int> starsFound=new HashSet<int>(),visited=new HashSet<int>();
 double StarPower {get{return 1+.01*starsFound.Count;}}
 double starTimer,arrivalTime,regionAge;
 int lastBiome=-2,arrival=-1;
 string discoveries;
 V previousFlight;
 bool continuous;
 static readonly string[] regions={"Meadow","Woodland","Sunlit Coast","Riverlands","Frost Peaks","Amber Desert","Eastborough","Cypress Fen"};
 int CurrentBiome(){
  double x=pos.x,y=pos.y;
  return y< -238?10:y< -94?9:y>87?7:x< -89&&y> -61&&y<54?12:
   x>78||(x>42&&x<68&&Math.Abs(y)<16)?11:
   (x>=-76&&x<=46&&Math.Abs(y-52)<7)||(Math.Abs(x-44)<7&&y>=48)?8:
   Math.Abs(x)>32||y< -32?6:5;
 }
 struct Gate{
  public V center,axis,right,top;
  public V Rim(double a){return right*Math.Cos(a)+top*Math.Sin(a);}
  public bool Passed(V from,V to){
   double a=(from-center).Dot(axis),b=(to-center).Dot(axis);
   return a<0&&b>=0&&(from+(to-from)*(-a/(b-a))-center).Len<=.52;
  }
 }
 readonly List<Gate> course=new List<Gate>();
 const int skylineStar=51;
 bool skylineWon;
 int nextGate;
 double raceTime,bestTime;
 void CourseTick(double dt){
  if(!continuous||(pos-previousFlight).Len>5||(pos-new V(146,-6,27)).Len>20){nextGate=0;return;}
  if(nextGate>0)raceTime+=dt;
  if(!air||course.Count==0)return;
  if(nextGate>0&&course[0].Passed(previousFlight,pos))nextGate=0;
  if(!course[nextGate].Passed(previousFlight,pos))return;
  if(nextGate++==0)raceTime=0;
  Chime(nextGate);
  if(nextGate==course.Count){
   bool unlock=!skylineWon;
   if(unlock){skylineWon=true;Remember("C1");}
   bool record=bestTime==0||raceTime<bestTime;
   if(record)bestTime=raceTime;
   ShowNote((unlock?"Golden Star ahead!   ":"")+(record?"Skyline record!  ":"Skyline  ")+raceTime.ToString("0.00")+" s    /    Best "+bestTime.ToString("0.00")+" s",5);nextGate=0;
  }else ShowNote("Skyline   "+nextGate+" / "+course.Count+"     "+raceTime.ToString("0.00")+" s",2);
 }
 void DrawCourse(V eye){
  for(int i=nextGate;i<course.Count;i++){
   Gate gate=course[i];if((eye-gate.center).Len>29)continue;
   bool live=i==nextGate;
   double pulse=.5+.5*Math.Sin(flightClock*4);
   for(int j=0;j<48;j++){
    V a=gate.Rim(j*Pi/24),b=gate.Rim((j+1)*Pi/24);
    for(int band=0;band<3;band++){
     double radius=band==0?.68:band==1?.555:.53,inner=band==0?.38:band==1?.49:.505;
     ColorOf(band==2?0xfffee2:band==1?0xffb008:0xffc21a,1,(live?1:.48)*(band==0?.13+.1*pulse:1));
     V p=gate.center+a*radius,q=gate.center+b*radius,r=gate.center+b*inner,u=gate.center+a*inner;
     Tri(p,q,r);Tri(p,r,u);
    }
    if(live&&j%8==0){
     V c=gate.center+gate.Rim(j*Pi/24+flightClock)*(.65+.05*pulse);
     StarShape(c,gate.right,gate.top,.047,flightClock,.96);
    }
   }
  }
 }
 void ReadGold(){
  course.Clear();
  foreach(string line in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","skyline.csv"))){
   double[] a=Array.ConvertAll(line.Split(','),v=>double.Parse(v,System.Globalization.CultureInfo.InvariantCulture));
   V axis=new V(a[3],a[4],a[5]).Unit,right=Z.Cross(axis).Unit;
   course.Add(new Gate{center=new V(a[0],a[1],a[2]),axis=axis,right=right,top=axis.Cross(right)});
  }
  foreach(string row in File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","gold.csv"))){
   var c=row.Split(',');
   gold.Add(new Treasure{id=int.Parse(c[0]),track=int.Parse(c[1]),anchor=new V(double.Parse(c[2]),double.Parse(c[3]),double.Parse(c[4])),name=c[5]});
  }
 }
 void LoadDiscoveries(string file){
  discoveries=file;
  try{
   if(!File.Exists(file))return;
   foreach(string line in File.ReadAllLines(file)){
    int id;
    if(line.Length<2||!int.TryParse(line.Substring(1),out id))continue;
    if(line[0]=='S'&&id>=1&&id<=skylineStar){starsFound.Add(id);if(id==skylineStar)skylineWon=true;}
    if(line=="C1")skylineWon=true;
    if(line[0]=='B'&&id>=5&&id<=12)visited.Add(id);
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void Remember(string code){
  if(discoveries==null)return;
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(discoveries));
   File.AppendAllText(discoveries,code+"\n");
  }catch(IOException){ShowNote("Cannot save discoveries");}catch(UnauthorizedAccessException){ShowNote("Cannot save discoveries");}
 }
 void Discover(double dt){
  starTimer=Math.Max(0,starTimer-dt);arrivalTime=Math.Max(0,arrivalTime-dt);
  int region=CurrentBiome();
  if(lastBiome!=region){lastBiome=region;regionAge=0;arrivalTime=0;}
  regionAge+=dt;
  // Ignore a one-frame crossing or a jump between tour stops.
  if(regionAge>.22&&starTimer<=0&&visited.Add(region)){
   Remember("B"+region);arrival=region;arrivalTime=3.25;arrivalFrame=0;
  }
  CourseTick(dt);
  foreach(var star in gold){
   if((star.id==skylineStar&&!skylineWon)||starsFound.Contains(star.id))continue;
   V here=star.At(this),end=pos-here,start=previousFlight-star.last;
   if(!continuous||(pos-previousFlight).Len>5||(here-star.last).Len>5)start=end;
   star.last=here;
   V delta=end-start;
   double u=Math.Max(0,Math.Min(1,-start.Dot(delta)/Math.Max(1e-12,delta.Dot(delta))));
   if((start+delta*u).Len>.119+R+length)continue;
   starsFound.Add(star.id);Remember("S"+star.id);
   starTimer=4.6;arrivalTime=0;
  }
  continuous=true;previousFlight=pos;
 }
 void StarShape(V p,V side,V above,double r,double angle,double fade){
  V prev=p;
  for(int i=0;i<=10;i++){
   double t=angle+Pi*i/5,rad=i%2==0?r:r*.46;
   V q=p+(side*Math.Sin(t)+above*Math.Cos(t))*rad;
   if(i>0){ColorOf(i%2==0?0xffb011:0xffed7c,1,fade);Tri(p,prev,q);}
   prev=q;
  }
 }
 void GoldTest(){
  Reset();air=true;continuous=true;
  var file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".txt");
  LoadDiscoveries(file);
  try{
  Check(course.Count==17,"course loaded");
  pos=gold[50].anchor;continuous=false;Discover(.01);
  Check(!skylineWon&&starsFound.Count==0,"locked finish");
  silence=false;
  for(int i=0;i<course.Count;i++){
   var gate=course[i];V center=gate.center;
   Check(!gate.Passed(center+gate.axis,center-gate.axis)&&!gate.Passed(center+gate.right-gate.axis,center+gate.right+gate.axis),"miss and wrong way");
   V last=i==0?center-gate.axis:course[i-1].center;
   foreach(var b in yard){
    if(b.track>0||b.grid!=null||(b.p-center).Len>b.bounds.Len+6)continue;
    V n;
    for(int j=0;j<=24;j++){
     Check(b.Gap(center+gate.Rim(j*Pi/12)*.55,out n)>.02,"ring blocked "+i+" "+b.kind);
     Check(b.Gap(last+(center-last)*(j/24.0),out n)>.025,"route blocked "+i+" "+b.kind);
    }
   }
   previousFlight=center-gate.axis;pos=center+gate.axis;CourseTick(.3);
   Check(bellSlot==i+1&&bells[i&3]==i*48000,"ring chime "+i);
   Check(skylineWon==(i==16),"first finish unlock");
   Check(nextGate==(i+1)%course.Count,"gate count "+i);
  }
  Check(bestTime>0&&starsFound.Count==0,"course complete");
  skylineWon=false;LoadDiscoveries(file);Check(skylineWon,"uncollected reward saved");
  for(int lap=0;lap<2;lap++){
   if(lap==1){skylineWon=false;starsFound.Clear();LoadDiscoveries(file);Check(starsFound.Contains(51),"saved course pickup");}
   foreach(var ring in course){previousFlight=ring.center-ring.axis;pos=ring.center+ring.axis;CourseTick(.25);}
   pos=gold[50].anchor;Discover(.02);Check(starsFound.Count==1&&starsFound.Contains(51),"one course trophy");
  }
  Check(Array.FindAll(File.ReadAllLines(file),v=>v=="C1").Length==1&&Array.FindAll(File.ReadAllLines(file),v=>v=="S51").Length==1,"no duplicate trophy");
  starsFound.Clear();skylineWon=false;File.Delete(file);
  Remember("S50");LoadDiscoveries(file);Check(starsFound.Contains(50)&&!skylineWon,"legacy save");
  skylineWon=true;Remember("C1");
  Reset();Animate();V before=gold[4].At(this);flightClock+=1;Animate();Check((gold[4].At(this)-before).Len>.01,"swan follows");Check(gold.Count==51,"51 stars");
  var seen=new HashSet<int>();
  foreach(var g in gold){
   Check(seen.Add(g.id)&&g.id>=1&&g.id<=51,"unique star");
   V p=g.At(this);
   if(g.track>0)continue;
   foreach(var b in yard){
    if(b.track!=0||b.kind=="trim"||b.kind=="detail"||b.kind=="grain"||b.kind=="relic"||b.kind=="plume")continue;
    V n,d=p-b.p;
    if(b.grid==null&&(Math.Abs(d.x)>b.bounds.x+.06||Math.Abs(d.y)>b.bounds.y+.06||Math.Abs(d.z)>b.bounds.z+.06))continue;
    Check(b.Gap(p,out n)>=.042,"blocked "+g.id+" "+b.kind);
   }
  }

   foreach(var g in gold){
    pos=g.At(this);continuous=false;Discover(.3);Discover(.01);
   }
   Check(starsFound.Count==51&&StarPower==1.51&&Reserve==2.02,"gold cap");
   starsFound.Clear();LoadDiscoveries(file);Check(starsFound.Count==51,"reload");
   starsFound.Clear();visited.Clear();starTimer=arrivalTime=0;lastBiome=-2;continuous=false;
   var first=gold[0];pos=first.anchor+Z;Discover(.3);pos=first.anchor-Z;Discover(.05);Check(starsFound.Count==1,"swept star");
   var second=gold[1];continuous=false;
   pos=second.anchor+Z*(.119+R+length+.0001);Discover(.01);Check(starsFound.Count==1,"outside pickup halo");
   pos=second.anchor+Z*(.119+R+length-.0001);Discover(.01);Check(starsFound.Count==2,"one body length pickup");
   starTimer=0;arrivalTime=0;lastBiome=-2;Discover(.3);Check(arrivalTime==0,"first entry only");
  }finally{if(File.Exists(file))File.Delete(file);discoveries=null;}
  starsFound.Clear();visited.Clear();continuous=false;
  ClientSize=new Size(1280,720);Init();gallery=false;zoom=0;fov.Value=84;
  pos=new V(-99,2,2.37);heading=new V(-1,0,0);pitch=-.13;WeatherTick();
  Action<string> shot=name=>{Draw();Check(glGetError()==0,"draw "+name);File.Copy("capture0-84.png",name+".png",true);};
  Discover(.3);Discover(.8);shot("NewBiome");
  for(int i=0;i<5;i++)starsFound.Add(i+1);
  arrivalTime=0;starTimer=3.5;shot("Prism");starTimer=1.8;shot("StarCount");
  starTimer=0;starsFound.Clear();pos=gold[43].anchor+new V(1.24,0,.4);pitch=-.31;shot("StarView");
  pos=new V(140.83,-7.19,30.99);heading=new V(1,.22,0).Unit;pitch=-.03;nextGate=1;WeatherTick();shot("Skyline");
  pos=new V(152.35,-9.55,24.53);heading=new V(1,0,0);pitch=0;nextGate=0;shot("FinishStar");
  Console.WriteLine("Gold saves, collection, bonuses and biome intro passed");
 }
 void DrawGold(V eye,V side,V above,V forwardAxis){
  glDepthMask(0);glBegin(4);DrawCourse(eye);
  foreach(var star in gold){
   if((star.id==skylineStar&&!skylineWon)||starsFound.Contains(star.id))continue;
   V p=star.At(this);double distance=(p-eye).Len;
   if(distance>14||(p-eye).Dot(forwardAxis)<0)continue;
   double t=flightClock*2.7+star.id,fade=Math.Min(1,(14-distance)*.5);
   Glow(p,side,above,.215+.024*Math.Sin(t),0xffad15,.54*fade);
   StarShape(p,side,above,.11,.19*Math.Sin(t),fade);
   for(int j=0;j<4;j++){
    V spark=p+(side*Math.Cos(t+j*1.57)+above*Math.Sin(t+j*1.57))*(.145+.026*Math.Sin(2*t+j));
    StarShape(spark,side,above,.009,0,fade);
   }
  }
  glEnd();glDepthMask(1);
 }
 static readonly int[] spectrum={0xff426b,0xff9440,0xffe056,0x85ff72,0x53ffed,0x5586ff,0xad62ff,0xff64cb};
 void Ribbon(int w,int h){
  if(starTimer<=2.45)return;
  double t=(4.6-starTimer)/2.15,alpha=Math.Sin(t*Pi),r=Math.Sqrt(w*w+h*h)*.57;
  V origin=new V(w*.5,h*.5,0);
  glBegin(4);
  for(int j=0;j<24;j++){
   V a=origin,b=a;
   for(int k=0;k<=24;k++){
    double u=k/24.0,rad=r*(.10+.91*u),theta=j*Pi/12+2.9*t+1.24*Math.Sin(u*4-4*t),width=.12+.06*Math.Cos(u*8-6*t);
    V c=origin+new V(Math.Cos(theta),Math.Sin(theta),0)*rad,d=origin+new V(Math.Cos(theta+width),Math.Sin(theta+width),0)*rad;
    if(k!=0){ColorOf(spectrum[j%8],1,alpha*(.06+.38*u));Tri(a,b,c);Tri(c,b,d);}
    a=c;b=d;
   }
  }
  glEnd();
 }
 string goldMessage="";
 void Title(string headingText,string sub,double x,double y,double width,double opacity){
  glBindTexture(3553,89);glEnable(3553);
  if(goldMessage!=headingText+sub){
   goldMessage=headingText+sub;
   using(var bmp=new Bitmap(768,164))using(var g=Graphics.FromImage(bmp))
   using(var big=new Font("Georgia",58,FontStyle.Bold,GraphicsUnit.Pixel))
   using(var small=new Font("Segoe UI",21,FontStyle.Bold,GraphicsUnit.Pixel))
   using(var align=new StringFormat{Alignment=StringAlignment.Center})
   using(var brush=new SolidBrush(Color.FromArgb(255,238,164))){
    g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
    for(int i=0;i<2;i++){
     g.DrawString(headingText,big,i==0?Brushes.Black:brush,384,25-i*3,align);
     g.DrawString(sub,small,i==0?Brushes.Black:Brushes.White,384,111-i*2,align);
    }
    g.DrawLine(Pens.Goldenrod,130,102,637,102);
    var data=bmp.LockBits(new Rectangle(0,0,768,164),System.Drawing.Imaging.ImageLockMode.ReadOnly,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
    glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
    glTexImage2D(3553,0,4,768,164,0,32993,5121,data.Scan0);bmp.UnlockBits(data);
   }
  }
  glColor4d(1,1,1,opacity);glBegin(7);
  for(int j=0;j<4;j++){
   int a=j==1||j==2?1:0,b=j>=2?1:0;
   glTexCoord2d(a,b);P(new V(x+(a-.5)*width,y+(b-.5)*width*164/768,0));
  }
  glEnd();glDisable(3553);glBindTexture(3553,0);
 }
 void GoldHud(int w,int h){
  if(choosing||menu||gallery)return;
  Ribbon(w,h);
  if(starsFound.Count>0){
   double x=w-153;
   glBegin(4);Rect(x,13,80,26,0x10191b,.87);
   StarShape(new V(x+14,26,0),new V(1,0,0),new V(0,-1,0),10,0,1);
   string tally=starsFound.Count+"/"+gold.Count;
   for(int j=0;j<tally.Length;j++){
    int bits=tally[j]=='/'?4692:glyph[tally[j]-'0'];
    for(int k=0;k<15;k++)if((bits&(1<<(14-k)))!=0)Rect(x+28+j*9+k%3*2,21+k/3*2,2,2,0xffeaa1);
   }
   glEnd();
  }
  double left=starTimer>0?starTimer:arrivalTime,limit=starTimer>0?2.45:3.25;
  if(left<=0||left>limit)return;
  double fade=Math.Min(1,Math.Min(left,limit-left)*3.1),width=Math.Min(724,w*.84);
  double y=h*.32;
  glBegin(4);Rect(w*.5-width*.42,y-width*.09,width*.84,width*.18,0x081920,.56*fade);glEnd();
  if(starTimer>0)Title(starsFound.Count+" / "+gold.Count,starsFound.Count==gold.Count?"ALL GOLDEN STARS FOUND":"GOLDEN STARS FOUND",w*.5,y,width,fade);
  else Title(regions[arrival-5],"NEW BIOME",w*.5,y,width,fade);
 }
}
