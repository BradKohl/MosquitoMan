using System.Collections.Generic;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Drawing;
partial class Flight{
 [DllImport("opengl32")]static extern void glInterleavedArrays(int fmt,int stride,IntPtr ptr);
 [DllImport("opengl32")]static extern void glDrawElements(int mode,int count,int type,IntPtr indices);
 [DllImport("opengl32")]static extern void glPushClientAttrib(uint mask);
 [DllImport("opengl32")]static extern void glPopClientAttrib();
 [DllImport("opengl32")]static extern void glPolygonStipple(byte[] mask);
 [DllImport("opengl32")]static extern void glFinish();
 [DllImport("opengl32")]static extern int glGetError();
 [DllImport("opengl32")]static extern IntPtr glGetString(int id);
 class MacroPatch{
  public V center,extent;
  public int texture,lod=-1,old;
  public double change=-1;
  public int[] triangles=new int[5];
  public double Distance(V eye){
   V v=eye-center;
   return new V(Math.Max(0,Math.Abs(v.x)-extent.x),Math.Max(0,Math.Abs(v.y)-extent.y),Math.Max(0,Math.Abs(v.z)-extent.z)).Len;
  }
 }
 MacroPatch[] grove;
 bool macro=true,instant;
 int stop,groveTriangles;
 readonly byte[][] inverseMasks=new byte[17][];
 readonly byte[][] masks=new byte[17][];
 readonly double[] thresholds={19.5,6.5,2.6,.39};
 static readonly V groveOrigin=new V(-45,0,0);
 static readonly string[] tourNames={"Flight lane","Coneflower","Alder bark","Resting fox","Water lily","Silk and dew","Palm"};
 static readonly V[] views={
  new V(-8,0,1.16),new V(-2.25,-.705,.89),new V(-.652,-1.56,.84),
  new V(.826,-.57,.415),new V(1.13,1.04,.225),new V(-.586,1.12,.897),new V(-1.925,1.072,.525)};
 static readonly V[] looks={
  new V(0,0,.55),new V(-2,-.74,.73),new V(0,-1.48,.885),new V(1.55,-1.025,.224),
  new V(1.35,1.16,.142),new V(-.19,1.18,.88),new V(-1.807,1.106,.35)};
 void VisitMacro(int i){
  PondTour();space=tap=armed=false;zoom=0;boom=0;
  pos=groveOrigin+views[i];V f=(looks[i]-views[i]).Unit;
  pitch=Math.Asin(f.z);heading=new V(f.x,f.y,0).Unit;
  UpdateNearby();ShowNote(tourNames[i]+"    /    J next    H detail",1.45);
 }
 static V MacroVector(BinaryReader r){return new V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());}
 void MacroTexture(BinaryReader r,int id){
  int w=r.ReadInt32(),h=r.ReadInt32();var pixels=r.ReadBytes(w*h*4);
  glBindTexture(3553,id);glTexParameteri(3553,10241,9987);glTexParameteri(3553,10240,9729);
  for(int level=0;;level++){
   var pin=GCHandle.Alloc(pixels,GCHandleType.Pinned);
   try{glTexImage2D(3553,level,6408,w,h,0,6408,5121,pin.AddrOfPinnedObject());}finally{pin.Free();}
   if(w==1&&h==1)break;
   int nw=Math.Max(1,w/2),nh=Math.Max(1,h/2);
   for(int y=0;y<nh;y++)for(int x=0;x<nw;x++)for(int k=0;k<4;k++){
    int a=4*(2*y*w+2*x)+k,b=a+(w>1?4:0),d=h>1?w*4:0;
    pixels[4*(y*nw+x)+k]=(byte)((pixels[a]+pixels[b]+pixels[a+d]+pixels[b+d]+2)/4);
   }
   w=nw;h=nh;
  }
 }
 delegate int LocationGL(int program,string name);
 delegate void Set4GL(int loc,float x,float y,float z,float w);
 delegate void Set1GL(int loc,int value);
 Set4GL set4;SingleGL activeTexture;
 int macroShader,focusShader,viewLoc,sunLoc,timeLoc,opticsLoc;
 int MacroProgram(string file,string vertex){
  int program=GLFunction<NewProgram>("glCreateProgram")();
  foreach(int stage in new[]{35633,35632}){
   int shader=GLFunction<NewShader>("glCreateShader")(stage);
   string code=stage==35633?"#version 120\nvarying vec2 uv;void main(){uv=gl_MultiTexCoord0.xy;"+vertex+"}":File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard",file));
   if(stage==35633&&file=="world.glsl")code=File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","world.vert"));
   if(stage==35633&&file=="macro.glsl")code=code.Replace("void main","varying vec3 p; varying vec3 pigment;void main");
   IntPtr ptr=Marshal.StringToHGlobalAnsi(code);
   try{GLFunction<SourceGL>("glShaderSource")(shader,1,ref ptr,IntPtr.Zero);}finally{Marshal.FreeHGlobal(ptr);}
   GLFunction<SingleGL>("glCompileShader")(shader);GLFunction<AttachGL>("glAttachShader")(program,shader);
   GLFunction<SingleGL>("glDeleteShader")(shader);
  }
  GLFunction<SingleGL>("glLinkProgram")(program);
  int ok;GLFunction<QueryGL>("glGetProgramiv")(program,35714,out ok);
  return ok==1?program:0;
 }
 void SetupMacroShaders(){
  try{
   activeTexture=GLFunction<SingleGL>("glActiveTexture");useShader=GLFunction<SingleGL>("glUseProgram");
   set4=GLFunction<Set4GL>("glUniform4f");var locate=GLFunction<LocationGL>("glGetUniformLocation");
   macroShader=MacroProgram("macro.glsl","p=gl_Vertex.xyz;pigment=gl_Color.rgb;gl_Position=ftransform();");
   focusShader=MacroProgram("focus.glsl","gl_Position=gl_Vertex;");
   if(macroShader!=0){
    useShader(macroShader);GLFunction<Set1GL>("glUniform1i")(locate(macroShader,"palm"),1);useShader(0);
    viewLoc=locate(macroShader,"view");sunLoc=locate(macroShader,"sun");timeLoc=locate(macroShader,"options");
   }
   if(focusShader!=0){
    useShader(focusShader);GLFunction<Set1GL>("glUniform1i")(locate(focusShader,"depth"),1);
    opticsLoc=locate(focusShader,"optics");useShader(0);
   }
  }catch(NotSupportedException){macroShader=focusShader=0;}
 }
 void FocusMacro(int w,int h){
  if(!macro||focusShader==0||vel.Len>=4.5||heat)return;
  double weight=Math.Min(1,Math.Min(4.5-vel.Len,Math.Min(4.6-Math.Abs(pos.x+45),3.8-Math.Abs(pos.y))));
  weight=Math.Max(weight,Math.Min(.78,Math.Min(4.5-vel.Len,2.4-focusDistance)));if(weight<=.001)return;
  for(int j=0;j<2;j++){
   activeTexture(33984+j);glBindTexture(3553,120+j);
   glTexParameteri(3553,10241,j==0?9729:9728);glTexParameteri(3553,10240,j==0?9729:9728);
   glTexParameteri(3553,10242,33071);glTexParameteri(3553,10243,33071);
   glCopyTexImage2D(3553,0,j==0?6407:6402,0,0,w,h,0);
  }
  activeTexture(33984);glDisable(2929);useShader(focusShader);
  set4(opticsLoc,.0095f*h/w,.0095f,(float)(.003*BodyScale),(float)weight);
  glBegin(7);
  for(int i=0;i<4;i++){int x=i==1||i==2?1:0,y=i>1?1:0;glTexCoord2d(x,y);glVertex3d(2*x-1,2*y-1,0);}
  glEnd();useShader(0);activeTexture(33985);glBindTexture(3553,0);activeTexture(33984);glBindTexture(3553,0);glEnable(2929);
 }
 void CompileMacro(){
  SetupMacroShaders();WorldSetup();
  for(int k=0;k<=16;k++){
   masks[k]=new byte[128];
   int[] bayer={0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
   for(int j=0;j<1024;j++)if(bayer[(j%4)+4*((j/32)%4)]<k)masks[k][j/8]|=(byte)(1<<(7-j%8));
   inverseMasks[k]=Array.ConvertAll(masks[k],b=>(byte)~b);
  }
  using(var r=new BinaryReader(File.OpenRead(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard","macro.bin")))){
   if(r.ReadInt32()!=0x4d414331)throw new InvalidDataException("Macro archive");
   int textures=r.ReadInt32();
   for(int i=0;i<textures;i++)MacroTexture(r,100+i);
   glBindTexture(3553,0);
   grove=new MacroPatch[r.ReadInt32()];glPushClientAttrib(2);
   for(int i=0;i<grove.Length;i++){
    var g=grove[i]=new MacroPatch{center=groveOrigin+MacroVector(r),extent=MacroVector(r),texture=r.ReadInt32()};
    for(int k=0;k<5;k++){
     int n=r.ReadInt32(),m=r.ReadInt32();g.triangles[k]=m/3;
     byte[] v=r.ReadBytes(checked(n*24)),ix=r.ReadBytes(checked(m*4));
     if(v.Length!=n*24||ix.Length!=m*4)throw new InvalidDataException("Truncated grove");
     for(int j=0;j<m;j++)if(BitConverter.ToUInt32(ix,j*4)>=n)throw new InvalidDataException("Grove index");
     var vp=GCHandle.Alloc(v,GCHandleType.Pinned);var ip=GCHandle.Alloc(ix,GCHandleType.Pinned);
     try{
      glInterleavedArrays(0x2a29,24,vp.AddrOfPinnedObject());
      glNewList(6000+i*5+k,4864);glDrawElements(4,m,5125,ip.AddrOfPinnedObject());glEndList();
     }finally{ip.Free();vp.Free();}
    }
   }
   glPopClientAttrib();
  }
 }
 int Tier(MacroPatch g,V eye){
  if(!macro)return 0;
  double d=g.Distance(eye);
  int k=0;
  while(k<4&&d<thresholds[k]*(g.lod>k?1.12:1))k++;
  return k;
 }
 void DrawMacro(V eye){
  groveTriangles=0;
  V d=eye-groveOrigin;
  if(d.Len>64)return;
  glDisable(3042);glPushMatrix();glTranslated(-45,0,0);glEnable(3553);
  double now=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
  bool shade=macroShader!=0&&macro;
  if(shade){
   activeTexture(33985);glBindTexture(3553,101);activeTexture(33984);
   useShader(macroShader);set4(sunLoc,(float)-sky.sunX,(float)-sky.sunY,(float)Math.Max(.36,sky.altitude),1);
   set4(timeLoc,(float)flightClock,0,0,0);
  }
  for(int i=0;i<grove.Length;i++){
   if(shade)set4(viewLoc,(float)d.x,(float)d.y,(float)d.z,i);
   var g=grove[i];V diff=g.center-eye;
   if(diff.Dot(Aim)<-g.extent.Len-.15)continue;
   int k=Tier(g,eye);
   if(k!=g.lod){
    g.old=g.lod;g.lod=k;g.change=now;
   }
   glBindTexture(3553,100+g.texture);
   int list=6000+5*i;
   int step=(int)((now-g.change)*16/(vel.Len>6?.047:.145));
   if(!instant&&g.old>=0&&step<16){
    glEnable(2882);glPolygonStipple(masks[16-step]);glCallList(list+g.old);
    glPolygonStipple(inverseMasks[16-step]);groveTriangles+=g.triangles[g.old];
   }
   glCallList(list+k);glDisable(2882);groveTriangles+=g.triangles[k];
  }
  if(shade){useShader(0);activeTexture(33985);glBindTexture(3553,0);activeTexture(33984);}
  glBindTexture(3553,0);glDisable(3553);glPopMatrix();glColor4d(1,1,1,1);
 }
 // Culling only affects submitted geometry. Body simulation and collision stay active.
 class DrawCell{
  public V center;
  public double radius,maxObject;public List<Body> objects;
  public void Measure(List<Body> parts,bool moving){
   objects=parts;if(parts.Count==0)return;
   foreach(var b in parts)center+=moving?b.rest:b.p;
   center*=1.0/parts.Count;
   foreach(var b in parts){
    double r=b.h.Len;
    radius=Math.Max(radius,((moving?b.rest:b.p)-center).Len+r);
    maxObject=Math.Max(maxObject,r);
   }
  }
 }
 List<DrawCell> cells=new List<DrawCell>();
 V cullEye,cullForward,cullRight,cullUp;
 double tanX,tanY,secX,secY;
 bool InFrame(DrawCell cell,V center){
  V d=center-cullEye;
  double r=cell.radius,z=d.Dot(cullForward);
  if(z+r<0||z-r>500)return false;
  if(Math.Abs(d.Dot(cullRight))>z*tanX+r*secX||Math.Abs(d.Dot(cullUp))>z*tanY+r*secY)return false;
  return true;
 }
 void DrawCells(V eye,V forwardAxis,V right,V vertical,double width,double height){
  cullEye=eye;cullForward=forwardAxis;cullRight=right;cullUp=vertical;
  tanX=replayFrame==null?HalfWidth(fov.Value)/.003:1;tanY=tanX*height/width;
  secX=Math.Sqrt(1+tanX*tanX);secY=Math.Sqrt(1+tanY*tanY);
  for(int i=0;i<cells.Count;i++){
   var cell=cells[i];
   if(InFrame(cell,cell.center)){glCallList(10000+i);if(replayFrame==null&&(cell.center-eye).Len<cell.radius+4)CloseParts(cell.objects,false);}
  }
 }
 void CompileCells(){
  var batches=new Dictionary<Tuple<int,int,int>,List<Body>>();
  foreach(var b in yard){
   if(b.macroProxy||b.grid!=null||b.kind=="relic"||b.track!=0||b.kind=="bird"||b.kind=="plume")continue;
   var key=Tuple.Create((int)Math.Floor(b.p.x/12),(int)Math.Floor(b.p.y/12),(int)Math.Floor(b.p.z/12));
   List<Body> batch;
   if(!batches.TryGetValue(key,out batch)){batch=new List<Body>();batches.Add(key,batch);}
   batch.Add(b);
  }
  foreach(var batch in batches.Values){
   var group=new DrawCell();group.Measure(batch,false);
   glNewList(10000+cells.Count,4864);glBegin(4);
   foreach(var b in batch){BindSurface(b);Mesh(b);}
   glEnd();glEndList();cells.Add(group);
  }
 }
 void GroveRun(){
  ClientSize=new Size(1440,900);gallery=false;Init();VisitMacro(0);
  Check(glGetError()==0,"grove startup");
  Console.WriteLine(Marshal.PtrToStringAnsi(glGetString(7937))+" 1440x900");
  const int samples=120;
  for(int pass=0;pass<10;pass++){
   VisitMacro(pass<2?0:1);
   macro=pass%2==1;
   var times=new double[samples];
   var watch=new Stopwatch();
   for(int j=-10;j<samples;j++){
    int k=Math.Max(0,j);
    if(pass<2){vel=new V(16,0,0);pos=groveOrigin+new V(-8+16.0*k/samples,0,.77);}
    if(pass>=4){
     int route=(pass-4)/2;
     V start=new[]{new V(-19,-4,1.44),new V(-12,-150,31),new V(18,-302,3.2)}[route];
     vel=new V(16,0,0);pos=start+vel*(k*1.5/samples);heading=new V(1,0,0);pitch=-.13;
    }
    watch.Restart();
    flightClock+=1.0/120;PeopleTick(1.0/120);Animate();WeatherTick();UpdateNearby();
    Draw();glFinish();watch.Stop();
    if(j>=0)times[j]=watch.Elapsed.TotalMilliseconds;
   }
   Array.Sort(times);
   Console.WriteLine((new[]{"Fly","Close","Camp","Alpine","Desert"}[pass/2])+(macro?" adaptive":" base")+" median "+times[60].ToString("F2")+" p95 "+times[113].ToString("F2")+" ms");
   Check(glGetError()==0,"grove renders");
  }
 }
 void MacroPhotos(){
  gallery=true;instant=true;heat=false;cones=senses=false;ClientSize=new Size(1440,900);fov.Value=77;
  Init();Console.WriteLine("Renderer "+Marshal.PtrToStringAnsi(glGetString(7937)));
  Console.WriteLine("World "+worldShader);Check(worldShader!=0,"world shader");Console.WriteLine("Material "+macroShader+" focus "+focusShader);
  Check(glGetError()==0,"macro GL upload");
  for(int i=0;i<7;i++){
   VisitMacro(i);Check((pos-(groveOrigin+views[i])).Len<.001,"tour point");
   foreach(var b in nearby){V n;Check(b.Gap(pos,out n)>R,"view obstructed "+i+" "+b.kind);}
   for(int k=0;k<2;k++){
    macro=k==1;Draw();glFinish();
    Console.WriteLine(i+" "+k+" "+groveTriangles);
    File.Copy("capture0-77.png",(macro?"Macro":"Base")+i+".png",true);
    Check(glGetError()==0,"macro GL draw");
   }
  }
  var flower=grove[0];flower.lod=-1;
  for(int k=0;k<5;k++){
   double gap=new double[]{21,9,3,1,.1}[k];
   Check(Tier(flower,flower.center+Z*(flower.extent.z+gap))==k,"detail "+k);
  }
  Console.WriteLine("All five tiers and seven viewpoints passed");
 }
}

