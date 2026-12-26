using System;
partial class Flight{
 int flow=1;
 bool capillary;
 void PierceTest(){
  foreach(var animal in life)if(animal.kind!="damselfly")
   Check(Array.Exists(vessels,v=>(int)v[0]==animal.track),"circulation "+animal.kind+" "+animal.track);
  Reset();energy=.5;flightClock=0;Animate();
  var bear=motions[967].parts[0];
  Check(bear.kind=="pet"&&Array.FindAll(vessels,v=>v[0]==967).Length==13,"river bear circulation");
  pos=bear.p+Z*(bear.h.z+R);air=false;pitch=-Pi/2;UpdateNearby();Step(.001);
  Check(feet==bear&&canPierce,"river bear landing");
  clicked=true;Step(.001);Check(feeding,"river bear latch");
  clicked=true;Step(.001);health=energy=1;clicked=true;Step(.001);Check(!feeding&&biteIssue.Contains("Full"),"full meal feedback");
  Reset();health=.4;air=fall=false;zoom=0;pitch=-Pi/2;var skin=new Body("pet,884422,0,0,50,.4,.4,.4");
  pos=skin.p+Z*(.2+R);UpdateNearby();nearby.Add(skin);
  keys.Add(System.Windows.Forms.Keys.Up);surge=4;vel=heading;
  Step(.05);Check(Math.Abs(pos.x-.00045*BodyScale)<.000001,"50ms precision tap");
  keys.Clear();Step(.01);Check(vel.Len==0&&feet==skin&&canPierce,"precision brake and immediate aim");
  nearby.Remove(skin);
  foreach(int test in new[]{0,1,2}){
   fall=false;air=test==2;pitch=test==1?0:-Pi/2;zoom=test==0?1:0;vel=new V();
   keys.Add(System.Windows.Forms.Keys.W);Step(.05);Check(vel.Len>.1,"restore speed "+test);keys.Clear();
  }
  zoom=0;
  double lastSpeed=1;
  for(int degrees=0;degrees<=90;degrees+=5){
   Reset();air=false;pos=new V(0,0,R);pitch=-degrees*Pi/180;
   keys.Add(System.Windows.Forms.Keys.W);Step(.05);keys.Clear();
   Check(vel.Len<=lastSpeed+1e-8,"smooth walk "+degrees);lastSpeed=vel.Len;
   if(degrees==0||degrees==45||degrees==90)
    Check(Math.Abs(vel.Len-(degrees==0?.20:degrees==45?.1045:.009))<1e-7,"walk speed "+degrees);
  }
  Reset();air=false;pos=new V(0,0,R);pitch=-Pi/4;
  walkTune.Value=300;fineTune.Value=20;
  keys.Add(System.Windows.Forms.Keys.W);Step(.05);keys.Clear();
  Check(Math.Abs(vel.Len-.16)<1e-7,"custom midpoint");
  walkTune.Value=200;fineTune.Value=9;
  Reset();UpdateNearby();
  foreach(int speed in new[]{1,2,4}){
   Reset();Body targetPart=new Body("pet,884422,0,0,10,.4,.4,.4");
   double[] branch=Array.Find(branches,b=>Math.Abs(b[6]-(speed==4?1:.82))<.001&&Math.Abs(b[0])<.001);
   V n=speed==1?new V(1,0,0):SurfacePoint(branch,0,targetPart.h,0).Unit;
   pos=targetPart.p+n*(.2+R);air=false;normal=up=n;heading=n.Cross(Z).Unit;pitch=-Pi/2;health=energy=.01;
   UpdateNearby();nearby.Add(targetPart);Step(.001);clicked=true;
   int ticks=0;while(!full&&ticks<10020){Step(.001);ticks++;}
   Check(flow==speed&&Math.Abs(ticks-9900/speed)<=2&&health==1&&energy==1&&air==(speed>1||capillary),"feed "+speed+"x ticks="+ticks+" rate="+flow);
   double duration=speed==4?16:speed==2?8:0;
   Check(Math.Abs(surge-Math.Max(0,duration-ticks*.001))<.003,"vessel boost duration");
   if(speed==1){
    health=.997;energy=1;clicked=true;Step(.001);Check(feeding,"can refill before laying");
    for(int i=0;i<32&&feeding;i++)Step(.001);
    Check(Sated&&!feeding&&!air,"short health-only refill");
   }
   nearby.Remove(targetPart);
  }
  foreach(int kind in new[]{1,2,4}){
   var segment=Array.Find(branches,b=>b[8]==kind&&b[6]<.7);
   V radii=new V(.2,.2,.2);
   V middle=(SurfacePoint(segment,0,radii,0)+SurfacePoint(segment,3,radii,0)).Unit*.2;
   Check(VesselAt(middle,radii)==kind&&capillary==(kind==1),"fine branch class");
  }
  Reset();var h=campers.Find(p=>!p.prone&&!p.chair);
  var body=motions[h.baseId+1].parts[0];
  pos=h.c.eye-h.c.Look(0)*.55;flow=4;feet=body;feeding=true;air=false;Bitten(body);UpdateNearby();
  Detect(.32);Check(threat>0,"felt artery behind head");
  h.suspicion=h.nextBite=h.checkUntil=h.bites=0;h.itch=-10;h.c.memory=0;
  foreach(var other in campers)other.suspicion=0;
  Reset();
 }
 // Intersect the aim ray with the actual ellipsoid, in its moving local frame.
 int PierceRate(Body part,V origin,V ray){
  capillary=false;
  V p=part.rotation.Inverse(origin-part.p),u=part.rotation.Inverse(ray),h=part.h;
  V o=new V(p.x/h.x,p.y/h.y,p.z/h.z),v=new V(u.x/h.x,u.y/h.y,u.z/h.z);
  double a=v.Dot(v),b=o.Dot(v),disc=b*b-a*(o.Dot(o)-1);
  if(disc<0||b>=0||a<1e-12)return 1;
  double t=(-b-Math.Sqrt(disc))/a;
  if(t>.0171*BodyScale)return 1;
  V hit=p+u*Math.Max(0,t);
  return VesselAt(hit,h);
 }
 int VesselAt(V hit,V h){
  int axis=h.z>h.x&&h.z>h.y?2:h.y>h.x?1:0,rate=1;
  double radius=Math.Max(h.x,Math.Max(h.y,h.z)),best=1.00001;
  foreach(double[] b in branches){
   V a=SurfacePoint(b,0,h,axis),d=SurfacePoint(b,3,h,axis)-a;
   V q=a+d*Math.Max(0,Math.Min(1,(hit-a).Dot(d)/Math.Max(1e-12,d.Dot(d))));
   double width=Math.Min(.0026,radius*.021)*b[6]+.00055*BodyScale;
   // The visible chords sit just inside the curved surface. Compare on that surface.
   double scale=new V(q.x/h.x,q.y/h.y,q.z/h.z).Len;
   double distance=(hit-q*(1/scale)).Len/width;
   if(distance<best){best=distance;rate=(int)b[8];capillary=rate==1;}
  }
  return rate;
 }
 string FlowHint(){
  if(gallery||menu||choosing||!canPierce||(flow==1&&!capillary)||!heat)return "";
  return (flow==4?"Artery  4x  /  16s  /  High risk":flow==2?"Vein  2x  /  8s":"Capillary  1x")+(feeding?"   /   Click to release":"   /   Click to feed");
 }
 static readonly string[] symbols={"..###...###..",".#####.#####.","#############","#############","#############",".###########.","..#########..","...#######...","....#####....",".....###.....","......#......",".......####..","......####...",".....####....","....####.....","...####......","..#########..",".....#####...",".....####....","....####.....","....##.......","...#.........",".....###.....","....#####....","....#####....","....#####....",".....###.....","..##.....##..",".####...####.","######.######","######.######",".####...####.","..##.....##.."};
 static readonly int[] shell={0x69e6a5,0x73914e,0xd1a25f,0x97613f,0xb778f0,0x7855bb,0x65d7a3};
 void Meters(double x){
  int count=EggCount;
  double width=200*Reserve,extra=Math.Max(width-200,count>0?30:0);
  x-=Math.Round(extra/2);
  Rect(x-120,10,226+extra,67,0x10191b,.82);
  if(count>0){
   string digits=count.ToString();
   for(int j=0;j<digits.Length;j++){
    int bits=glyph[digits[j]-'0'];
    for(int k=0;k<15;k++)if((bits&(1<<(14-k)))!=0)Rect(x+106+j*8+k%3*2,46+k/3*2,2,2,0xb7f69d);
   }
  }
  for(int j=0;j<33;j++){
   int start=symbols[j].IndexOf('#'),end=symbols[j].LastIndexOf('#');
   int y=14+(j/11)*16+j%11;
   int tint=j<11?0xff505b:j<22?0xffdc52:j<27?0xb987f5:0x8ae4a1;
   for(int i=start;i<=end;i++)if(symbols[j][i]=='#')Rect(x-116+i,y,1,1,tint);
  }
  int edge=trend>0?0xff983d:trend<0?0x69cbff:0xd1eaed;
  Rect(x-102,14,width+4,11,edge);Rect(x-102,30,width+4,11,edge);Thermometer(x);
  Rect(x-100,16,width,7,0x281e20);Rect(x-100,16,width*health,7,0xe03944);
  Rect(x-100,32,width,7,0x352f21);Rect(x-100,32,width*energy,7,0xffd447);
  Rect(x-100,48,200,7,0x302737);
  double fill=200*Blue;
  for(int i=0;i<fill;i+=2){
   double t=6.0*i/200+.26*Math.Sin(time*1.6+i*.021)+6;
   int k=(int)t%6;double f=t-Math.Floor(t);
   int a=shell[k],b=shell[k+1],color=0;
   for(int s=0;s<=16;s+=8)color|=(int)(((a>>s)&255)*(1-f)+((b>>s)&255)*f)<<s;
   double w=Math.Min(2,fill-i),shine=.10+.38*Math.Pow(.5+.5*Math.Cos(i*.061-time*2.5),8);
   Rect(x-100+i,48,w,7,color);Rect(x-100+i,48,w,2,0xfff4c7,shine);
  }
  if(Ready)Rect(x-100,55,200,1,0xb7f69d);
 }
 void Rect(double x,double y,double w,double h,int color,double alpha){
  ColorOf(color,1,alpha);Tri(new V(x,y,0),new V(x+w,y,0),new V(x+w,y+h,0));Tri(new V(x,y,0),new V(x+w,y+h,0),new V(x,y+h,0));
 }
}
