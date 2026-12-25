using System;
using System.IO;
using System.Runtime.InteropServices;
partial class Flight{
[DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern bool PlaySound(string path,IntPtr handle,uint flags); string buzz="";
 bool mute,quietScore,nightScore;
 string AudioPath(string name){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Content","Yard",name+".wav");}
 // Small PCM blocks keep the swat transition responsive. Each header owns its buffer until reset.
 [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr h,uint id,byte[] fmt,IntPtr cb,IntPtr inst,uint flags);
 [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr h,IntPtr p,int n);
 [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr h,IntPtr p,int n);
 [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr h,IntPtr p,int n);
 [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr h);
 [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr h);
 IntPtr output;
 readonly IntPtr[] headers=new IntPtr[5];
 int headerSize=IntPtr.Size==8?48:32,slot;
 short[][] layers=new short[5][];
 short[] pcm=new short[960];
 double[] gains=new double[5];
 int[] readIndex=new int[5];
 double exposure,tension,pulse=1,rise;
 int hitFrame=12000,deathFrame=24000,hits;
 short[] panic=new short[72000];
 void LoadScore(){
  byte[] cue=File.ReadAllBytes(AudioPath("Panic"));
  if(cue.Length!=144044)throw new InvalidDataException("Panic");
  Buffer.BlockCopy(cue,44,panic,0,144000);
  int k=0;
  foreach(string name in new[]{"Glide","Dew","Watch","Dilate","Stars"}){
   byte[] bytes=File.ReadAllBytes(AudioPath(name));
   if(bytes.Length<=44||bytes.Length%4!=0||BitConverter.ToInt32(bytes,24)!=24000||bytes[22]!=2||bytes[34]!=16)throw new InvalidDataException(name);
   layers[k]=new short[(bytes.Length-44)/2];Buffer.BlockCopy(bytes,44,layers[k++],0,bytes.Length-44);
  }
 }
 void StartAudio(){
  FormClosing+=(o,e)=>{CloseScore();PlaySound(null,IntPtr.Zero,0);};
  try{LoadScore();}catch(IOException){return;}
  byte[] format={1,0,2,0,192,93,0,0,0,119,1,0,4,0,16,0,0,0};
  if(waveOutOpen(out output,uint.MaxValue,format,IntPtr.Zero,IntPtr.Zero,0)!=0){output=IntPtr.Zero;return;}
  for(int i=0;i<headers.Length;i++){
   IntPtr h=headers[i]=Marshal.AllocHGlobal(headerSize+1920);
   Marshal.Copy(new byte[headerSize],0,h,headerSize);
   Marshal.WriteIntPtr(h,IntPtr.Add(h,headerSize));Marshal.WriteInt32(h,IntPtr.Size,1920);
   if(waveOutPrepareHeader(output,h,headerSize)!=0){CloseScore();return;}
  }
  PumpScore();
 }
 void CloseScore(){
  if(output==IntPtr.Zero)return;
  waveOutReset(output);
  foreach(IntPtr h in headers)if(h!=IntPtr.Zero){waveOutUnprepareHeader(output,h,headerSize);Marshal.FreeHGlobal(h);}
  waveOutClose(output);output=IntPtr.Zero;
 }
 void MixBlock(){
  int mode=slow>0?3:threat>0||alert>.12?2:!air?1:nightScore?4:0;
  double response=MusicOff?.001:mode==3?.00095:mode==2?.00022:.000059;
   double approach=threat>0?1-threat/.36:0;
   exposure=Math.Max(0.0,Math.Min(6.0,exposure+(alert>.08||threat>0?.02:-.04)));
   double targetLevel=threat>0?.76+.24*approach:Math.Min(.72,alert*.64+exposure*.06);
   tension+=(targetLevel-tension)*(threat>0?.45:targetLevel>tension?.08:.04);
   if(tension<.05)pulse=1;
   else if((pulse+=(75+120*tension+165*approach*approach)/3000)>=1){pulse-=1;hitFrame=0;hits++;}
  for(int i=0;i<pcm.Length;i+=2){
   double l=0,r=0;
   for(int k=0;k<5;k++){
    double goal=MusicOff?0:k==mode?.62:k==0?.11:k==1&&mode==0?.08:0;
    gains[k]+=(goal-gains[k])*response;
    l+=layers[k][readIndex[k]++]*gains[k];r+=layers[k][readIndex[k]++]*gains[k];
    if(readIndex[k]==layers[k].Length)readIndex[k]=0;
   }
    double add=0;
    if(hitFrame<12000){
     add+=panic[2*hitFrame++]*tension*(hits%3==0?.55:.42);
    }
    if(threat>0){
     rise+=6.2831853*(155+770*approach*approach)/24000;
     add+=3200*approach*Math.Sin(rise+1.6*Math.Sin(rise*1.5));
    }
    double duck=1;
    if(deathFrame<24000){
     duck=.32+.68*deathFrame/24000.0;
     add+=panic[24000+2*deathFrame++]*.91;
    }
    if(!MusicOff){l=l*duck+add;r=r*duck+add;}else if(silence){l=r=0;}
   pcm[i]=(short)Math.Max(-32767,Math.Min(32767,l));pcm[i+1]=(short)Math.Max(-32767,Math.Min(32767,r));
  }
 }
 void PumpScore(){
  if(output==IntPtr.Zero)return;
  for(int j=0;j<headers.Length;j++){
   IntPtr h=headers[slot];
   if((Marshal.ReadInt32(h,IntPtr.Size==8?24:16)&16)!=0)break;
   MixBlock();Marshal.Copy(pcm,0,IntPtr.Add(h,headerSize),pcm.Length);
   if(waveOutWrite(output,h,headerSize)!=0){CloseScore();return;}
   slot=(slot+1)%headers.Length;
  }
 }
 void SoundTick(){
  PumpScore();
  string next=menu||choosing||WingsOff?"":slow>0?"slow":feeding?"feeding":!air?"":vel.Len>5.6?"dash":vel.Len>.4?"cruise":"hover";
  if(next==buzz)return;
  buzz=next;
  PlaySound(next==""?null:AudioPath(next),IntPtr.Zero,next==""?0u:0x2000bu);
 }
}


