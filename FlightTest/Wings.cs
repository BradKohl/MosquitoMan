using System;
using System.IO;
using System.Runtime.InteropServices;
partial class Flight{
 [DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern bool PlaySound(string path,IntPtr handle,uint flags);
 [DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern int mciSendString(string cmd,IntPtr result,int size,IntPtr callback);
 string buzz="";
 bool mute;
 string AudioPath(string name){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard",name+".wav");}
 void Music(string cmd){mciSendString(cmd,IntPtr.Zero,0,IntPtr.Zero);}
 void StartAudio(){
  if(File.Exists(AudioPath("Meadow"))){
   Music("open \""+AudioPath("Meadow")+"\" type mpegvideo alias mmfield");
   Music("setaudio mmfield volume to 350");Music("play mmfield repeat");
  }
  FormClosing+=(o,e)=>{Music("close mmfield");PlaySound(null,IntPtr.Zero,0);};
 }
 void SoundTick(){
  string next=menu||choosing||mute?"":slow>0?"slow":feeding?"feeding":!air?"":vel.Len>5.6?"dash":vel.Len>.4?"cruise":"hover";
  if(next==buzz)return;
  buzz=next;
  PlaySound(next==""?null:AudioPath(next),IntPtr.Zero,next==""?0u:0x2000bu);
 }
}
