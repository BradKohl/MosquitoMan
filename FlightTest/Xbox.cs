using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
partial class Flight {
 [StructLayout(LayoutKind.Sequential)]
 struct Pad {
  public uint packet;
  public ushort buttons;
  public byte lt,rt;
  public short lx,ly,rx,ry;
 }
 [DllImport("xinput1_4.dll")] static extern uint XInputGetState(uint index,out Pad state);
 int slotPad=-1,oldButtons,mutation,row;
 double forward,strafe,lookX,lookY,reconnect;
 bool triggerDown,padUsed,heldA;
 CheckBox slowBox;
 const int AButton=4096,BButton=8192,XButton=16384,YButton=32768;
 static double Axis(short value){
  double a=Math.Max(0,(Math.Abs((double)value)-6000)/26768);
  return Math.Sign(value)*a;
 }
 bool Held(int mask){return (oldButtons&mask)!=0;}
 bool ControllerKey(Keys key){
  if(menu||choosing)return false;
  return key==Keys.ShiftKey?Held(64):key==Keys.Q?Held(512):key==Keys.Z?Held(256):key==Keys.E?Held(XButton):key==Keys.ControlKey&&precision;
 }
 bool precision;
 bool leftDown;
 double leftPressed=-1;
 // Release below a separate threshold so trigger jitter cannot repeat a tap.
 bool VisionTap(byte pressure,double now,bool active){
  if(!active)leftPressed=-1;
  if(!leftDown&&pressure>90){
   leftDown=true;leftPressed=active?now:-1;
  }else if(leftDown&&pressure<=51){
   leftDown=false;
   bool tap=leftPressed>=0&&now-leftPressed<=.25;
   leftPressed=-1;
   return tap;
  }
  return false;
 }
 void PollPad(double dt){
  Pad p=new Pad();
  if(Form.ActiveForm!=this){leftPressed=-1;ApplyPad(p);return;}
  try{
   if(slotPad>=0&&XInputGetState((uint)slotPad,out p)==0){ApplyPad(p);return;}
   if(slotPad>=0){yStart=leftPressed=-1;ApplyPad(new Pad());slotPad=-1;padUsed=false;}
   reconnect-=dt;if(reconnect>0)return;reconnect=.65;
   for(uint i=0;i<4;i++)if(XInputGetState(i,out p)==0){slotPad=(int)i;ApplyPad(p);return;}
  }catch(DllNotFoundException){reconnect=double.PositiveInfinity;}
 }
 void FocusSetting(){
  Control[] controls={sens,fov,walkTune,fineTune,flightTune,level,slowBox,heatBox,senseTime,rainTune,soundOptions[0],soundOptions[1],soundOptions[2],soundOptions[3]};
  for(int i=0;i<controls.Length;i++)controls[i].BackColor=i==row?Color.Teal:settings.BackColor;
  controls[row].Focus();
 }
 double yStart=-1;
 void ToggleSkeeter(){
  if(slowBox!=null)slowBox.Checked=!slowBox.Checked;else{autoSlow=!autoSlow;slow=0;}
  ShowNote(autoSlow?"Auto Skeeter-Time ON":"Auto Skeeter-Time OFF",1.8);
 }
 void ApplyPad(Pad p,double now=-1){
  int press=p.buttons&~oldButtons;oldButtons=p.buttons;
  if(now<0)now=System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency;
  if(VisionTap(p.lt,now,!menu&&!choosing&&(press&16)==0))heatBox.Checked=!heatBox.Checked;
  bool rt=p.rt>115;
  bool pierce=rt&&!triggerDown;triggerDown=rt;
  if(heldA&&!Held(AButton)){heldA=false;if(!keys.Contains(Keys.Space)&&!wheelJump)ReleaseJump();}
  forward=strafe=lookX=lookY=0;precision=false;
  if(press!=0||rt||p.lt>90||Axis(p.lx)!=0||Axis(p.ly)!=0||Axis(p.rx)!=0||Axis(p.ry)!=0)padUsed=true;
  if(choosing||menu||(press&16)!=0)yStart=-1;
  if(overlay!=0){
   if((press&4)!=0)CabinetKey(Keys.Left);if((press&8)!=0)CabinetKey(Keys.Right);
   if((press&AButton)!=0)CabinetKey(Keys.Enter);
   if((press&(BButton|16))!=0)CabinetKey(Keys.Escape);return;
  }
  if(menu&&(press&YButton)!=0){Overlay(1);return;}
  if(!menu&&!choosing&&(press&XButton)!=0&&!onPond){var box=CloseChest();if(box!=null){OpenBox(box);return;}}
  if((press&16)!=0&&choosing)return;
  if((press&16)!=0){Toggle();if(menu)FocusSetting();return;}
  int dir=((press&8)!=0?1:0)-((press&4)!=0?1:0);
  if(menu){
   if((press&BButton)!=0){Toggle();return;}
   if((press&3)!=0){row=(row+((press&1)!=0?13:1))%14;FocusSetting();}
   if(row==5){if(dir!=0||(press&AButton)!=0)CycleDifficulty(dir!=0?dir:1);}
   else if(row==9){rainTune.Value=Math.Max(0,Math.Min(100,rainTune.Value+dir*5));}
   else if(row==8){senseTime.Value=Math.Max(0,Math.Min(50,senseTime.Value+dir*5));}
   else if(row>=6){var option=row==6?slowBox:row==7?heatBox:soundOptions[row-10];if(dir!=0||(press&AButton)!=0)option.Checked=!option.Checked;}
   else if(dir!=0){var t=row==0?sens:row==1?fov:row==2?walkTune:row==3?fineTune:flightTune;t.Value=Math.Max(t.Minimum,Math.Min(t.Maximum,t.Value+dir*t.SmallChange));}
   return;
  }
  if(choosing){
   if((press&BButton)!=0){CancelSwap();return;}
   if((press&YButton)!=0&&draft==3&&brood>=4)protectedSlot=mutation;
   if((press&XButton)!=0&&(draft==1||draft==2)){Choose(3);return;}
   mutation=(mutation+dir+4)%4;
   if((press&AButton)!=0)Choose(mutation);
   return;
  }
  forward=Axis(p.ly);strafe=Axis(p.lx);precision=p.lt>90;
  lookX=Axis(p.rx);lookY=Axis(p.ry);
  if((press&32)!=0)ValleyStart();
  if((press&128)!=0)cones=!cones;
  if((press&4)!=0)nightScore=!nightScore;
  if((press&8)!=0)ToggleEffect(1);
  if((press&1)!=0)AdjustZoom(120);
  if((press&2)!=0)AdjustZoom(-120);
  if((press&YButton)!=0)yStart=now;
  if(yStart>=0&&now-yStart>=.45){ToggleSkeeter();yStart=-1;}
  if(yStart>=0&&!Held(YButton)){zoom=(zoom+1)%stops.Length;yStart=-1;}
  if((press&AButton)!=0){heldA=true;if(!space)Jump();}
  if((press&BButton)!=0&&cd<=0&&energy>DashCost){
   V aim=air?Aim:heading;
   vel=(Math.Abs(strafe)+Math.Abs(forward)>.1?(aim*forward+up.Cross(heading)*strafe).Unit:aim)*7;
   energy-=DashCost;dodge=.09;cd=.55;DashGene();
  }
  if(pierce)clicked=true;
 }
 void ControllerTest(){
  int prior=zoom;bool was=autoSlow;
  ApplyPad(new Pad{buttons=YButton},.1);ApplyPad(new Pad{buttons=YButton},.6);ApplyPad(new Pad{buttons=YButton},.8);ApplyPad(new Pad(),.9);
  Check(autoSlow!=was&&zoom==prior,"hold Y toggles once");
  ApplyPad(new Pad{buttons=YButton},1);ApplyPad(new Pad(),1.1);
  Check(zoom==(prior+1)%stops.Length&&autoSlow!=was,"tap Y zooms");autoSlow=was;zoom=prior;
  Rectangle old=Bounds;Fullscreen();Check(borderless&&FormBorderStyle==FormBorderStyle.None,"fullscreen");Fullscreen();Check(Bounds==old&&!borderless,"restore window");
  using(var testBox=new CheckBox()){
   heatBox=testBox;
   ApplyPad(new Pad{lt=255},1);ApplyPad(new Pad{lt=80},1.08);
   Check(!testBox.Checked,"LT waits for release");
   ApplyPad(new Pad(),1.13);ApplyPad(new Pad(),1.14);
   Check(testBox.Checked,"LT on once");
   ApplyPad(new Pad{lt=255},2);ApplyPad(new Pad(),2.1);
   Check(!testBox.Checked,"LT off");
   ApplyPad(new Pad{lt=230},3);Check(precision,"LT precision");
   ApplyPad(new Pad(),3.5);Check(!testBox.Checked,"LT hold preserves vision");
   choosing=true;ApplyPad(new Pad{lt=255},4);choosing=false;ApplyPad(new Pad(),4.1);
   Check(!testBox.Checked,"LT ignores draft");
   heatBox=null;
  }
  Reset();ApplyPad(new Pad{ly=3000});Check(forward==0,"stick drift");
  ApplyPad(new Pad{ly=19000,rx=24000,lt=110,buttons=512},5);
  Check(forward>.4&&forward<.6&&lookX>0&&K(Keys.Q)&&K(Keys.ControlKey),"analog");
  ApplyPad(new Pad{buttons=AButton,rt=200},5.5);Check(space&&clicked,"A and RT");
  clicked=false;ApplyPad(new Pad{rt=200});Check(!space&&!clicked,"release and trigger edge");
  ApplyPad(new Pad{buttons=BButton});Check(dodge>0,"dash");
  ApplyPad(new Pad());choosing=true;chosenMask=0;picks=1;mutation=0;ApplyPad(new Pad{buttons=8});ApplyPad(new Pad{buttons=AButton});
  Check(!choosing&&traits[1]>0,"pad mutation");traits[1]--;ApplyPad(new Pad());Reset();
 }
}
