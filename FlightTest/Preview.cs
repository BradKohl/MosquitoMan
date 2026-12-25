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
  glCallList(3);glCallList(5);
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
  draft=3;mutation=2;build.AddRange(new[]{0,1,3,4});replace=2;protectedSlot=-1;
  double size;bool wing;string name;
  int key=Projection(out size,out wing,out name);
  Check(wing&&size==.75&&build[2]==3,"projected replacement");
  build[2]=2;Check(key==Coat(),"projected colors match inheritance");
  protectedSlot=2;replace=6;Check(Projection(out size,out wing,out name)==key&&name=="Slot locked","protected preview");
 }
}
