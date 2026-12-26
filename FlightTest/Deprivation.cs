using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
partial class Flight{
 readonly TrackBar senseTime=new TrackBar{Minimum=0,Maximum=50,Value=25,Width=214,TickFrequency=5,Height=32,AutoSize=false,AccessibleName="Sensory slowdown"};
 double TimeRate{get{return slow>0?.16:heat?1-.01*senseTime.Value:1;}}
 void SetupSenseTime(){
  string file=Path.Combine(Path.GetDirectoryName(fovFile),"SensoryTime.txt");
  try{int value;if(int.TryParse(File.ReadAllText(file),out value))senseTime.Value=Math.Max(0,Math.Min(50,value));}catch(IOException){}catch(UnauthorizedAccessException){}
  var label=new Label{Width=216,Height=19,Text="Sensory slowdown    "+senseTime.Value+"%"};
  senseTime.ValueChanged+=(o,e)=>label.Text="Sensory slowdown    "+senseTime.Value+"%";
  Action save=()=>{
   try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(file,senseTime.Value.ToString());}catch(IOException){}catch(UnauthorizedAccessException){}
  };
  senseTime.MouseUp+=(o,e)=>save();senseTime.KeyUp+=(o,e)=>save();senseTime.Leave+=(o,e)=>save();FormClosing+=(o,e)=>save();
  settings.Controls.Add(label);settings.Controls.Add(senseTime);
 }
 readonly TrackBar rainTune=new TrackBar{Minimum=0,Maximum=100,Value=50,Width=214,TickFrequency=5,Height=32,AutoSize=false,AccessibleName="Rain frequency"};
 void SetupRain(){
  string file=Path.Combine(Path.GetDirectoryName(fovFile),"RainFrequency.txt");
  try{int value;if(int.TryParse(File.ReadAllText(file),out value))rainTune.Value=Math.Max(0,Math.Min(100,value));}catch(IOException){}catch(UnauthorizedAccessException){}
  var label=new Label{Width=216,Height=19,Text="Rain frequency    "+rainTune.Value+"%"};
  sky.rainFrequency=rainTune.Value;
  rainTune.ValueChanged+=(o,e)=>{sky.rainFrequency=rainTune.Value;label.Text="Rain frequency    "+rainTune.Value+"%";};
  Action save=()=>{
   try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(file,rainTune.Value.ToString());}catch(IOException){}catch(UnauthorizedAccessException){}
  };
  rainTune.MouseUp+=(o,e)=>save();rainTune.KeyUp+=(o,e)=>save();rainTune.Leave+=(o,e)=>save();FormClosing+=(o,e)=>save();
  settings.Controls.Add(label);settings.Controls.Add(rainTune);
 }
 int deprivation=50;
 void SetupDeprivation(){
  string file=Path.Combine(Path.GetDirectoryName(fovFile),"Deprivation.txt");
  try{int stored;if(int.TryParse(File.ReadAllText(file),out stored))deprivation=stored;}catch(IOException){}catch(UnauthorizedAccessException){}
  deprivation=Math.Max(0,Math.Min(100,deprivation));
  var label=new Label{Width=216,Height=19,Text="Sensory deprivation    "+deprivation+"%"};
  var slider=new TrackBar{Minimum=0,Maximum=100,Value=deprivation,Width=214,TickFrequency=10,Height=32,AutoSize=false,AccessibleName="Sensory deprivation"};
  slider.ValueChanged+=(o,e)=>{
   deprivation=slider.Value;label.Text="Sensory deprivation    "+deprivation+"%";
   if(menu)Draw();
  };
  Action save=()=>{
   try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(file,deprivation.ToString());}catch(IOException){}catch(UnauthorizedAccessException){}
  };
  slider.MouseUp+=(o,e)=>save();slider.KeyUp+=(o,e)=>save();slider.Leave+=(o,e)=>save();
  FormClosing+=(o,e)=>save();
  settings.Controls.Add(label);settings.Controls.Add(slider);
 }
 // Apply to the scene before drawing the sensory overlays. No copy at zero.
 [DllImport("opengl32",ExactSpelling=true)]static extern IntPtr wglGetProcAddress(string name);
 delegate int NewShader(int type);
 delegate int NewProgram();
 delegate void SingleGL(int obj);
 delegate void AttachGL(int program,int shader);
 delegate void SourceGL(int shader,int count,ref IntPtr source,IntPtr lengths);
 delegate void QueryGL(int obj,int parameter,out int value);
 static T GLFunction<T>(string name) where T:class{
  IntPtr ptr=wglGetProcAddress(name);
  if(ptr.ToInt64()<=3)throw new NotSupportedException();
  return Marshal.GetDelegateForFunctionPointer(ptr,typeof(T)) as T;
 }
 int grayProgram=-1;
 SingleGL useShader;
 byte[] grayPixels;
 int GrayShader(){
  try{
   int shader=GLFunction<NewShader>("glCreateShader")(35632);
   if(shader==0)return 0;
   IntPtr text=Marshal.StringToHGlobalAnsi("#version 110\nuniform sampler2D scene;void main(){vec3 c=texture2D(scene,gl_TexCoord[0].xy).rgb;gl_FragColor=vec4(mix(c,vec3(dot(c,vec3(.299,.587,.114))),gl_Color.a),1.);}");
   try{GLFunction<SourceGL>("glShaderSource")(shader,1,ref text,IntPtr.Zero);}finally{Marshal.FreeHGlobal(text);}
   GLFunction<SingleGL>("glCompileShader")(shader);
   int program=GLFunction<NewProgram>("glCreateProgram")();
   GLFunction<AttachGL>("glAttachShader")(program,shader);
   GLFunction<SingleGL>("glLinkProgram")(program);
   GLFunction<SingleGL>("glDeleteShader")(shader);
   int linked;GLFunction<QueryGL>("glGetProgramiv")(program,35714,out linked);
   useShader=GLFunction<SingleGL>("glUseProgram");return linked==1?program:0;
  }catch(NotSupportedException){return 0;}
 }
 void Desaturate(int w,int h){
  glDisable(2929);glBindTexture(3553,73);glEnable(3553);
  glTexParameteri(3553,10241,9728);glTexParameteri(3553,10240,9728);
  if(grayProgram<0)grayProgram=GrayShader();
  if(grayProgram>0){
   glCopyTexImage2D(3553,0,6407,0,0,w,h,0);useShader(grayProgram);
  }else{
   // Older compatibility contexts can render the same filter without GLSL.
   if(grayPixels==null||grayPixels.Length!=w*h*4)grayPixels=new byte[w*h*4];
   glReadPixels(0,0,w,h,6408,5121,grayPixels);
   for(int i=0;i<grayPixels.Length;i+=4){
    byte y=(byte)((77*grayPixels[i]+150*grayPixels[i+1]+29*grayPixels[i+2])>>8);
    grayPixels[i]=grayPixels[i+1]=grayPixels[i+2]=y;grayPixels[i+3]=255;
   }
   var handle=GCHandle.Alloc(grayPixels,GCHandleType.Pinned);
   try{glTexImage2D(3553,0,6408,w,h,0,6408,5121,handle.AddrOfPinnedObject());}finally{handle.Free();}
  }
  glMatrixMode(5889);glPushMatrix();glLoadIdentity();glMatrixMode(5888);glPushMatrix();glLoadIdentity();
  glColor4d(1,1,1,deprivation*.01);glBegin(7);
  for(int i=0;i<4;i++){int u=i==1||i==2?1:0,v=i>1?1:0;glTexCoord2d(u,v);P(new V(2*u-1,2*v-1,0));}
  glEnd();if(grayProgram>0)useShader(0);
  glPopMatrix();glMatrixMode(5889);glPopMatrix();glMatrixMode(5888);
  glDisable(3553);glBindTexture(3553,0);glEnable(2929);
 }
}
