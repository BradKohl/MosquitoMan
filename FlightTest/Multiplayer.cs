using System.IO;
using System;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;

partial class Flight {
 // Little-endian float32 protocol, also used by the Unreal build.
 // Header [version, kind, sequence, recipient, clock, sun offset, rain, session].
 // Per player [nonce, x,y,z, forward.xyz, up.xyz, scale, mode, rate, probe, reserved x2].
 sealed class SwarmLink : IDisposable {
  public const int Port=47836;
  const float Magic=736041;
  public readonly bool host;
  readonly Socket wire=new Socket(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp);
  readonly IPEndPoint server;
  readonly IPEndPoint[] clients=new IPEndPoint[4];
  readonly double[] seen=new double[4];
  readonly float[] serial=new float[4];
  readonly byte[] bytes=new byte[1300];
  readonly float[] incoming=new float[325],outgoing=new float[320];
  readonly float token=new Random(Guid.NewGuid().GetHashCode()).Next(1,16000000);
  public readonly float[] state=new float[72];
  public readonly V[] shown=new V[4];
  public int slot=-1;
  public double last=-10,networkTime,sent=-2,poseSent=-2,now;
  float seq,session;
  public string status="Connecting";
  public bool online{get{return slot>=0;}}
  public int Count{get{int n=0;for(int j=8;j<72;j+=16)if(state[j]>0)n++;return n;}}
  public static bool Allowed(IPAddress ip){
   byte[] a=ip.GetAddressBytes();
   return a.Length==4&&(a[0]==127||a[0]==10||a[0]==192&&a[1]==168||a[0]==172&&a[1]>=16&&a[1]<=31||a[0]==169&&a[1]==254);
  }
  public SwarmLink(string address,int port){
   host=address=="host";
   try{
    if(!host){
     IPAddress ip;
     if(!IPAddress.TryParse(address,out ip)||!Allowed(ip))throw new ArgumentException("Enter the host's local IPv4 address.");
     server=new IPEndPoint(ip,port);
    }
    wire.ExclusiveAddressUse=true;
    wire.Bind(new IPEndPoint(IPAddress.Any,host?port:0));wire.Blocking=false;
    wire.ReceiveBufferSize=512*1024;
    if(host){slot=0;session=token;status="Hosting";}
   }catch{wire.Close();throw;}
  }
  public void Dispose(){wire.Close();}
  public V At(int i){int k=9+i*16;return new V(state[k],state[k+1],state[k+2]);}
  public bool Other(int i){return online&&i!=slot&&state[8+i*16]!=0;}
  void Send(float[] src,int n,IPEndPoint dest){
   Buffer.BlockCopy(src,0,bytes,0,n*4);
   try{wire.SendTo(bytes,0,n*4,SocketFlags.None,dest);}catch(SocketException){}
  }
  void WritePilot(Flight g,float[] dest,int k){
   V h=g.heading,u=g.up,p=g.pos;
   dest[k]=token;dest[k+1]=(float)p.x;dest[k+2]=(float)p.y;dest[k+3]=(float)p.z;
   dest[k+4]=(float)h.x;dest[k+5]=(float)h.y;dest[k+6]=(float)h.z;
   dest[k+7]=(float)u.x;dest[k+8]=(float)u.y;dest[k+9]=(float)u.z;
   dest[k+10]=(float)g.BodyScale;dest[k+11]=g.choosing?3:g.air?1:g.feeding?2:0;
   dest[k+12]=(float)g.TimeRate;dest[k+13]=(float)g.probe;
  }
  static bool Pilot(float[] a,int j){
   return a[j]>=1&&a[j+10]>=.1&&a[j+10]<=2&&a[j+12]>=.15&&a[j+12]<=1&&a[j+11]>=0&&a[j+11]<=3&&a[j+13]>=0&&a[j+13]<=1.01;
  }
  void Accept(IPEndPoint from,int n){
   if(n!=24||incoming[1]!=1||!Pilot(incoming,8))return;
   int i=Array.IndexOf(clients,from);
   if(i<0)i=Array.IndexOf(clients,null,1);
   if(i<0){
    outgoing[0]=Magic;outgoing[1]=3;outgoing[2]=incoming[8];Send(outgoing,8,from);return;
   }
   int k=8+16*i;
   if(clients[i]!=null&&state[k]==incoming[8]&&incoming[2]<=serial[i])return;
   if(clients[i]==null)shown[i]=new V(incoming[9],incoming[10],incoming[11]);
   clients[i]=from;seen[i]=now;serial[i]=incoming[2];
   Array.Copy(incoming,8,state,k,16);
  }
  readonly Dictionary<int,Pose> poses=new Dictionary<int,Pose>();
  readonly Dictionary<int,double> stamps=new Dictionary<int,double>();
  readonly Dictionary<int,float> versions=new Dictionary<int,float>();
  public Pose WorldPose(int track,Pose local){
   double stamp;return !host&&online&&stamps.TryGetValue(track,out stamp)&&now-stamp<.32?poses[track]:local;
  }
  void Receive(Flight g,int n){
   var a=incoming;
   if(n==8&&a[1]==3&&a[2]==token){status="Room full";return;}
   if(a[1]==4&&online&&a[7]==session&&(n-8)%7==0){
    for(int k=8;k+6<n;k+=7){
     int id=(int)a[k];float v;
     if(id<1||id>=g.motions.Count||versions.TryGetValue(id,out v)&&v>=a[2])continue;
     poses[id]=new Pose{delta=new V(a[k+1],a[k+2],a[k+3]),yaw=a[k+4],tilt=a[k+5],bank=a[k+6]};
     stamps[id]=now;versions[id]=a[2];
    }
    return;
   }
   if(n!=72||a[1]!=2||a[3]<1||a[3]>3||a[3]!=(int)a[3]||a[8+16*(int)a[3]]!=token||a[4]<0||a[6]<0||a[6]>100)return;
   if(a[7]==session&&a[2]<=serial[0])return;
   for(int k=8;k<72;k+=16)if(a[k]!=0&&!Pilot(a,k))return;
   if(session!=a[7]){stamps.Clear();versions.Clear();session=a[7];}
   bool fresh=!online;slot=(int)a[3];serial[0]=a[2];last=now;status="Connected";
   for(int i=0;i<4;i++)if(state[8+16*i]!=a[8+16*i])shown[i]=new V(a[9+16*i],a[10+16*i],a[11+16*i]);
   Array.Copy(a,state,72);networkTime=a[4];
   if(fresh){g.pos=At(0)+new V(0,.105*slot,.04);g.vel=new V();g.Lift();g.continuous=false;g.flightClock=networkTime;}
   g.hourOffset=a[5];g.sky.rainFrequency=(int)a[6];
  }
  void ShareWildlife(Flight g){
   if(Count<2||now-poseSent<.066||g.habitat==null)return;
   poseSent=now;
   Array.Copy(state,outgoing,8);outgoing[1]=4;
   for(int s=1;s<4;s++)if(clients[s]!=null){
    int k=8;V observer=At(s);
    foreach(var animal in g.habitat.animals){
     if((animal.p-observer).Len>18||animal.count>40)continue;
     if(k+animal.count*7>302){Send(outgoing,k,clients[s]);k=8;}
     for(int i=animal.id;i<animal.id+animal.count&&i<g.motions.Count;i++){
      Pose p=g.motions[i].current;
      outgoing[k++]=i;outgoing[k++]=(float)p.delta.x;outgoing[k++]=(float)p.delta.y;outgoing[k++]=(float)p.delta.z;
      outgoing[k++]=(float)p.yaw;outgoing[k++]=(float)p.tilt;outgoing[k++]=(float)p.bank;
     }
    }
    if(k>8)Send(outgoing,k,clients[s]);
   }
  }
  public void Tick(Flight g,double t,double dt){
   now=t;
   if(host)for(int i=1;i<4;i++)if(clients[i]!=null&&now-seen[i]>5){clients[i]=null;state[8+16*i]=0;serial[i]=0;}
   for(int j=0;j<96;j++){
    EndPoint remote=new IPEndPoint(IPAddress.Any,0);int len;
    try{len=wire.ReceiveFrom(bytes,ref remote);}catch(SocketException){break;}
    var from=(IPEndPoint)remote;
    if(len<32||len%4!=0||!Allowed(from.Address)||!host&&!server.Equals(from))continue;
    Buffer.BlockCopy(bytes,0,incoming,0,len);
    bool good=incoming[0]==Magic;
    for(int k=0;k<len/4&&good;k++)good=Math.Abs(incoming[k])<20000000;
    if(!good)continue;
    if(host)Accept(from,len/4);else Receive(g,len/4);
   }
   if(!host&&now-last>5){if(online){slot=-1;status="Reconnecting";}else if(now>5&&status=="Connecting")status="Host unavailable";}
   for(int i=0;i<4;i++)if(Other(i)){
    V d=At(i)-shown[i];shown[i]+=d*(d.Len>5?1:1-Math.Exp(-dt*36));
   }
   if(now-sent<(online?1.0/30:.45))return;
   sent=now;seq++;
   if(!host){
    outgoing[0]=Magic;outgoing[1]=1;outgoing[2]=seq;
    WritePilot(g,outgoing,8);Send(outgoing,24,server);return;
   }
   state[0]=Magic;state[1]=2;state[2]=seq;state[4]=(float)g.flightClock;state[5]=(float)g.hourOffset;state[6]=(float)g.sky.rainFrequency;state[7]=session;
   WritePilot(g,state,8);
   for(int i=1;i<4;i++)if(clients[i]!=null){state[3]=i;Send(state,72,clients[i]);}
   ShareWildlife(g);
  }
 }
 SwarmLink room;
 bool Shared{get{return room!=null&&room.online;}}
 double MoveRate{get{return Shared?1/TimeRate:1;}}
 double WorldStep(double dt){
  if(!Shared)return dt*TimeRate;
  if(room.host)return dt;
  double error=room.networkTime+room.now-room.last-flightClock;
  if(Math.Abs(error)>.4){flightClock+=error;return dt;}
  return dt*(1+Math.Max(-.15,Math.Min(.15,error*2)));
 }
 void RoomTick(double now,double dt){
  room.Tick(this,now,dt);
  if(Shared&&(menu||choosing||overlay!=0||WindowState==FormWindowState.Minimized)){
   double world=WorldStep(dt);flightClock+=world;PeopleTick(world);Animate();WeatherTick();
  }
  string message=room.status+(Shared?"   P"+(room.slot+1)+"   "+room.Count+"/4":"");
  if(squad.Text!=message)squad.Text=message;
 }
 readonly Label squad=new Label{AutoSize=true,BackColor=System.Drawing.Color.FromArgb(26,34,41),ForeColor=System.Drawing.Color.Aquamarine,Location=new System.Drawing.Point(13,94),Padding=new Padding(5)};
 readonly int[] teammateTint={0x7affba,0x74d8ff,0xffbd57,0xf39dff};
 void DrawPeers(V eye,V side,V above){
  if(!Shared||replayFrame!=null)return;
  for(int i=0;i<4;i++)if(room.Other(i)){
   float[] r=room.state;int j=8+16*i;
   if(r[j+11]==3)continue;
   V p=room.shown[i],x=new V(r[j+4],r[j+5],r[j+6]).Unit,z=new V(r[j+7],r[j+8],r[j+9]).Unit,y=z.Cross(x).Unit;
   double d=(eye-p).Len,scale=r[j+10];
   if(d>100||d<.004||y.Len<.9)continue;
   z=x.Cross(y);
   if(d<4){
    glPushMatrix();glTranslated(p.x,p.y,p.z);
    glMultMatrixd(new double[]{x.x,x.y,x.z,0,y.x,y.y,y.z,0,z.x,z.y,z.z,0,0,0,0,1});
    glScaled(.001*scale,.001*scale,.001*scale);glCallList(3);glCallList(5);DrawProbe(r[j+13]);
    for(int s=-1;s<=1;s+=2){
     glPushMatrix();glTranslated(0,0,2);glRotated(s*(r[j+11]==1?14+23*Math.Sin(68*time+i):5),1,0,0);glCallList(3+s);glPopMatrix();
    }
    glPopMatrix();
   }
   glBegin(4);
   double a=Math.Max(.0018,d*.005);V c=p+Z*(.021*scale+2*a);
   ColorOf(teammateTint[i],1);Tri(c+side*a,c-side*a,c-above*(a*1.6));
   if(r[j+12]<1){
    for(int b=1;b<=7;b++)Glow(p-x*(b*.007),side,above,.008,r[j+12]<.2?0xffcf55:0x9adfff,.55*(1-b*.12));
   }
   glEnd();
  }
 }
 void LanLobby(){
  using(var box=new Form()){
   box.ClientSize=new System.Drawing.Size(524,326);box.FormBorderStyle=FormBorderStyle.FixedDialog;
   box.StartPosition=FormStartPosition.CenterScreen;box.MaximizeBox=false;
   box.Text="Mosquito Man: The Flying Syringe";box.BackColor=System.Drawing.Color.FromArgb(13,28,32);
   box.ForeColor=System.Drawing.Color.White;box.Font=new System.Drawing.Font("Segoe UI",10);
   var gold=System.Drawing.Color.FromArgb(255,204,97);var mint=System.Drawing.Color.FromArgb(122,255,186);
   box.Controls.Add(new Label{Text="FLY TOGETHER",AutoSize=true,Left=24,Top=19,Font=new System.Drawing.Font("Segoe UI",18,System.Drawing.FontStyle.Bold),ForeColor=mint});
   box.Controls.Add(new Label{Text="1 host + 3 friends   /   Same local network   /   UDP 47836",AutoSize=true,Left=26,Top=61});
   var ips=new List<string>();
   foreach(var nic in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()){
    if(nic.OperationalStatus!=System.Net.NetworkInformation.OperationalStatus.Up)continue;
    foreach(var a in nic.GetIPProperties().UnicastAddresses)if(SwarmLink.Allowed(a.Address)&&!IPAddress.IsLoopback(a.Address))ips.Add(a.Address.ToString());
   }
   box.Controls.Add(new Label{Text="Your local address    "+(ips.Count==0?"No network found":string.Join("   /   ",ips.ToArray())),Left=26,Top=95,Width=475,Height=45,ForeColor=gold});
   var host=new Button{Text="Host a swarm",Left=26,Top=147,Width=180,Height=40,FlatStyle=FlatStyle.Flat,ForeColor=mint};
   var join=new Button{Text="Join host",Left=26,Top=204,Width=180,Height=40,FlatStyle=FlatStyle.Flat,ForeColor=gold};
   var ip=new TextBox{Left=225,Top=210,Width=268,MaxLength=15};
   var engine=new CheckBox{Text="Use local Unreal Editor build",AutoSize=true,Left=225,Top=154,Enabled=File.Exists("Binaries/Win64/UnrealEditor-MosquitoMan.dll")};
   var info=new Label{Text="To join, enter the host's local IPv4 address beside Join host.",Left=26,Top=265,Width=475,Height=55};
   box.Controls.AddRange(new Control[]{host,join,ip,engine,info});
   Action<string> open=address=>{
    try{
     if(engine.Checked){
      string root=Environment.GetEnvironmentVariable("UE58")??@"C:\Program Files\Epic Games\UE_5.8";
      Process.Start(Path.Combine(root,"Engine/Binaries/Win64/UnrealEditor.exe"),"\""+Path.GetFullPath("MosquitoMan.uproject")+"\" -game -windowed -NoLiveCoding -SwarmLAN="+address);
     }else room=new SwarmLink(address,SwarmLink.Port);
     box.DialogResult=DialogResult.OK;
    }catch(Exception e){info.Text=e.Message;}
   };
   host.Click+=(o,e)=>open("host");
   join.Click+=(o,e)=>{
    IPAddress address;if(!IPAddress.TryParse(ip.Text.Trim(),out address)||!SwarmLink.Allowed(address)){info.Text="Enter a local IPv4 address, such as 192.168.1.12.";return;}
    open(address.ToString());
   };
   box.AcceptButton=join;
   if(box.ShowDialog()!=DialogResult.OK||room==null)return;
  }
  using(room){Controls.Add(squad);RunGame();}
 }
 void SwarmTest(){
  int port=49000+new Random().Next(900);
  var links=new List<SwarmLink>();
  try{
   Reset();Animate();
   for(int i=0;i<5;i++)links.Add(new SwarmLink(i==0?"host":"127.0.0.1",port));
   for(int j=0;j<22;j++)for(int i=0;i<5;i++){
    room=links[i];pos=new V(-2,.1*i,.5);slow=i==1?2:0;heat=false;flightClock=14+j*.05;
    room.Tick(this,1+j*.05,.05);
   }
   for(int i=0;i<4;i++){
    var link=links[i];
    Check(link.slot==i&&link.Count==4,"four slots "+i+" "+link.status+" "+link.Count);
    Check(link.state[36]<.17&&link.state[20]==1&&link.state[52]==1,"private time rate");
    Check(Math.Abs(link.At(2).y-.2)<.001,"relayed pose");
   }
   if(Environment.GetEnvironmentVariable("MM_CAPTURE")=="1"){
    room=links[0];ClientSize=new System.Drawing.Size(1280,720);Init();Reset();
    pos=new V(-2,0,.6);fov.Value=85;pitch=0;zoom=0;boom=0;
    for(int i=1;i<=3;i++)room.shown[i]=pos+new V(.132,(i-2)*.066,.017*Math.Sin(3.7*i));
    Animate();Draw();Check(glGetError()==0,"multiplayer render");File.Copy("capture0-85.png","SwarmFlight.png",true);
   }
   Check(!links[4].online&&links[4].status=="Room full","room limit");
   room=links[0];slow=1;Check(MoveRate==6.25&&WorldStep(.02)==.02,"private acceleration");
   pos=new V(-2,0,10);vel=new V(2,0,0);dodge=.1;threat=1;double start=pos.x;
   Step(.001);Check(Math.Abs(pos.x-start-.0125)<.00001&&Math.Abs(threat-.99984)<.000001,"accelerated displacement and local danger");
   slow=0;start=pos.x;Step(.001);Check(Math.Abs(pos.x-start-.002)<.00001,"normal displacement");
   slow=0;heat=true;senseTime.Value=25;Check(Math.Abs(MoveRate-4.0/3)<.001,"sensory boost");
   heat=false;Check(MoveRate==1,"normal speed");
   room.Tick(this,2.1,.05);
   for(int i=1;i<=2;i++)links[i].Tick(this,6.6,.01);
   room.Tick(this,6.65,.01);links[4].Tick(this,7.2,.01);room.Tick(this,7.3,.01);for(int n=0;n<12;n++){System.Threading.Thread.Sleep(3);room.Tick(this,7.4+.05*n,.05);links[4].Tick(this,7.4+.05*n,.05);}
   Check(links[4].slot==3,"reclaim disconnected slot "+links[4].slot+" "+links[4].status+" count "+room.Count+" stamp "+links[4].sent);
   Console.WriteLine("LAN passed: four peers, room full, slot reuse, motion relay and private time");
  }finally{foreach(var l in links)l.Dispose();room=null;}
 }
}

