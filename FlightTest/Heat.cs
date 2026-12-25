using System;
using System.IO;
using System.Windows.Forms;
partial class Flight{
 bool heat,gray,heatCompiled;
 int palette;
 CheckBox heatBox;
 double[][] vessels,branches;
 double[][] Circulation(string name){
  string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard",name+".csv");
  return Array.ConvertAll(File.ReadAllLines(path),s=>Array.ConvertAll(s.Split(','),double.Parse));
 }
 void SetupHeat(){
  string path=Path.Combine(Path.GetDirectoryName(fovFile),"HeatVision.txt");
  try{heat=File.Exists(path)&&File.ReadAllText(path).Trim()=="1";}catch(IOException){}catch(UnauthorizedAccessException){}
  heatBox=new CheckBox{Checked=heat,Text="Sensory Vision   [V]",Width=210};
  heatBox.CheckedChanged+=(o,e)=>{
   heat=heatBox.Checked;
   try{Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,heat?"1":"0");}catch(IOException){}catch(UnauthorizedAccessException){}
   if(menu)Draw();
  };
  settings.Controls.Add(heatBox);
 }
 void WorldPalette(){
  gray=heat;palette=heat?1000:0;
  if(heat&&!heatCompiled){
   vessels=Circulation("vascular");
   Compile();CompileShore();CompileMotion();heatCompiled=true;
  }
 }
 V SurfacePoint(double[] b,int i,V h,int axis){
  double x=b[i],y=b[i+1],z=b[i+2];
  if(axis==1)return new V(y*h.x,x*h.y,z*h.z);
  if(axis==2)return new V(y*h.x,z*h.y,x*h.z);
  return new V(x*h.x,y*h.y,z*h.z);
 }
 void Artery(V a,V b,V w,double alpha,int color){
  ColorOf(color,1,alpha);Tri(a-w,b-w,b+w);Tri(a-w,b+w,a+w);
 }
 void Bloodflow(V eye,V aim,int width){
  glDepthMask(0);glBlendFunc(770,1);glBegin(4);
  double pixel=2*Math.Tan(fov.Value*Pi/360)/width;
  foreach(double[] v in vessels){
   int track=(int)v[0];Pose pose=track>0?motions[track].current:new Pose();
   V center=pose.Apply(new V(v[2],v[3],v[4]));
   if(v[1]!=0)center+=BirdAt(flightClock)+Z*(v[1]==2?.084*Math.Sin(14*flightClock):0);
   V h=new V(v[5],v[6],v[7]);double r=Math.Max(h.x,Math.Max(h.y,h.z)),d=(center-eye).Len;
   if(d>17||d>r*100||(center-eye).Dot(aim)<-r)continue;
   int axis=h.z>h.x&&h.z>h.y?2:h.y>h.x?1:0;
   double phase=flightClock*v[8]+v[9]*.317;
   V camera=pose.Inverse(eye-center);
   foreach(double[] b in branches){
    int type=(int)b[8];
    if((d>r*33&&b[6]<.8)||(type==1&&d>r*12))break;
    V a=SurfacePoint(b,0,h,axis),q=SurfacePoint(b,3,h,axis),mid=(a+q)*.5;
    V n=new V(mid.x/(h.x*h.x),mid.y/(h.y*h.y),mid.z/(h.z*h.z));
    if(n.Dot(camera-mid)<0)continue;
    V p=center+pose.Rotate(a*(1+Math.Min(.022,.00025/r))),end=center+pose.Rotate(q*(1+Math.Min(.022,.00025/r)));
    double wave=.5+.5*Math.Cos(2*Pi*(phase-b[7]));
    double beat=wave*wave*wave*wave;
    double size=Math.Max((type==1?.34:.52)*pixel*d,Math.Min(.0026,r*.021)*b[6]*(1+.58*beat));
    V across=(end-p).Cross(eye-p).Unit*size;
    double glow=(.49+.5*beat)*Math.Min(1,(17-d)/4)*Math.Min(1,b[6]*1.6);
    int tint=type==4?0xff0012:type==2?0x7400ff:0xed459f;
    int core=type==4?0xff1822:type==2?0xa32aff:0xff65ad;
    if(type!=1)Artery(p,end,across*3,.19*glow,tint);
    Artery(p,end,across*1.65,.3*glow,tint);
    Artery(p,end,across,glow,core);
   }
  }
  glEnd();glDepthMask(1);glBlendFunc(770,771);
 }
}
