using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Flight{
 readonly double[] stats=new double[7];
 readonly string[] labels={"Farthest beyond home","Highest altitude","Longest nonstop flight","Top speed","Longest return trip","Total distance flown","Deepest return"};
 double trip,depth,nonstop,saveIn;
 V lastFix;bool fixedPos,awayTrip,homeSeen;
 string statsPath;
 int overlay,bookPage;
 double spinTime;
 class Cabinet:Panel{public Cabinet(){DoubleBuffered=true;}}
 readonly Cabinet ledger=new Cabinet();
 void LoadStats(string path){
  statsPath=path;
  try{
   if(!File.Exists(path))return;
   string[] s=File.ReadAllLines(path);if(s.Length!=9)return;
   int.TryParse(s[0],out libraryMask);int.TryParse(s[1],out treasuresOpened);
   for(int i=0;i<7;i++){long n;if(long.TryParse(s[i+2],out n)&&n>=0)stats[i]=n*.001;}
   inheritPending=libraryMask!=0;
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void SaveStats(){
  if(statsPath==null)return;
  string[] s=new string[9];s[0]=libraryMask.ToString();s[1]=treasuresOpened.ToString();
  for(int i=0;i<7;i++)s[i+2]=Math.Round(stats[i]*1000).ToString("0");
  try{Directory.CreateDirectory(Path.GetDirectoryName(statsPath));File.WriteAllLines(statsPath,s);}
  catch(IOException){ShowNote("Records could not be saved");}catch(UnauthorizedAccessException){ShowNote("Records could not be saved");}
 }
 void BreakTrip(){nonstop=trip=depth=0;fixedPos=homeSeen=awayTrip=false;}
 void TrackStats(double dt){
  double distance=(pos-lastFix).Len;
  if(!continuous||distance>5)BreakTrip();
  double far=Frontier.Outside(pos.x,pos.y);
  if(fixedPos){
   if(air){nonstop+=dt;stats[5]+=distance;stats[2]=Math.Max(stats[2],nonstop);stats[3]=Math.Max(stats[3],vel.Len);}
   else nonstop=0;
   stats[1]=Math.Max(stats[1],pos.z);stats[0]=Math.Max(stats[0],far);
   if(homeSeen&&far>0){
    if(!awayTrip){awayTrip=true;ShowNote("Wastelands   /   Return alive to log the journey");}
    trip+=dt;depth=Math.Max(depth,far);
   }else if(awayTrip&&far==0){
    stats[4]=Math.Max(stats[4],trip);stats[6]=Math.Max(stats[6],depth);
    ShowNote("Home again   /   "+depth.ToString("0.0")+" m beyond civilization");
    awayTrip=false;trip=depth=0;SaveStats();
   }
  }
  if(far==0)homeSeen=true;
  lastFix=pos;fixedPos=true;
  if((saveIn-=dt)<=0){saveIn=8;SaveStats();}
 }
 static string Duration(double s){return ((int)s/60).ToString("00")+":"+((int)s%60).ToString("00");}
 string StatText(int i){return i==2||i==4?Duration(stats[i]):stats[i].ToString("N1")+(i==3?" m/s":" m");}
 void Overlay(int mode){
  if(mode==1&&overlay==1)mode=0;
  if(mode==1)bookPage=0;
  if((mode>0)!=menu)Toggle();
  overlay=mode;settings.Visible=false;ledger.Visible=mode>0;
  ledger.Size=new Size(Math.Min(1040,ClientSize.Width-24),Math.Min(570,ClientSize.Height-76));
  ledger.Location=new Point((ClientSize.Width-ledger.Width)/2,58+(ClientSize.Height-76-ledger.Height)/2);
  if(mode>0){ledger.BringToFront();ledger.Invalidate();SaveStats();}
  keys.Clear();feeding=false;cruiseInput=0;
 }
 void CabinetKey(Keys key){
  if(overlay==1){
   if(key==Keys.P||key==Keys.Escape)Overlay(0);
   else if(key==Keys.Left||key==Keys.Right||key==Keys.Tab)bookPage=1-bookPage;
  }else{
   if(key==Keys.Left||key==Keys.Right)lootCursor=(lootCursor+(key==Keys.Right?1:offer.Count-1))%offer.Count;
   if(key==Keys.Enter)TakeExotic(lootCursor);
   if(key>=Keys.D1&&key<=Keys.D3)TakeExotic((int)key-(int)Keys.D1);
  }
  ledger.Invalidate();
 }
 static void Gem(Graphics g,float x,float y,double t,Color c){
  var ring=new PointF[7];PointF top=new PointF(x,y-64),bottom=new PointF(x,y+68);
  for(int j=0;j<=6;j++){double a=t+j*Math.PI/3;ring[j]=new PointF(x+54*(float)Math.Cos(a),y+14*(float)Math.Sin(a));}
  for(int j=0;j<6;j++){
   double angle=t+(j+.5)*Math.PI/3;if(Math.Sin(angle)<0)continue;
   for(int i=0;i<2;i++){
    PointF[] tri={ring[j],ring[j+1],i==0?top:bottom};
    using(var brush=new SolidBrush(Color.FromArgb((int)(65+Math.Sin(angle+.6)*65+(i==0?99:41)),c)))g.FillPolygon(brush,tri);
    using(var pen=new Pen(Color.FromArgb(160,c),1.4f))g.DrawPolygon(pen,tri);
   }
  }
 }
 void PaintBook(Graphics g,int w,int h){
  g.Clear(Color.FromArgb(12,25,32));g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(w/1040f,h/570f);
  var mint=Color.FromArgb(136,238,192);var gold=Color.FromArgb(255,208,109);var pale=Color.FromArgb(189,212,223);
  Action<string,int,int,int,int,Color> txt=(s,x,y,width,size,c)=>{
   using(var f=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))
   using(var b=new SolidBrush(c))g.DrawString(s,f,b,new RectangleF(x,y,width,90));
  };
  g.FillRectangle(Brushes.Goldenrod,0,0,1040,4);
  txt(overlay==1?(bookPage==0?"Exploration records":"Swarm genetic library"):unopened==null?"Inherit a swarm power":"Choose a power",36,20,900,32,gold);
  if(overlay==2){
   txt(unopened==null?"Carry one discovery into this generation.":"Your choice lasts this life and enters the genetic library forever.",38,72,960,18,pale);
   for(int i=0;i<offer.Count;i++){
    int id=offer[i],x=32+332*i,grade=int.Parse(relicGenes[id][1]);Color color=Color.FromArgb(255,Color.FromArgb(gemColors[grade]));
    using(var fill=new SolidBrush(Color.FromArgb(i==lootCursor?43:16,color)))g.FillRectangle(fill,x,126,310,363);
    using(var pen=new Pen(Color.FromArgb(i==lootCursor?255:100,color),i==lootCursor?3:1))g.DrawRectangle(pen,x,126,310,363);
    txt((i+1)+"    "+grades[grade],x+18,143,280,16,color);
    Gem(g,x+155,242,spinTime*1.64+i,color);
    txt(relicGenes[id][0],x+16,317,290,24,Color.White);txt(relicGenes[id][2],x+16,361,280,17,pale);
    int hybrid=FusionFor(id);
    txt(hybrid>=0?"Hybrid   "+fusions[hybrid]:(libraryMask&(1<<id))==0?"New discovery":"In library",x+16,444,282,16,color);
   }
   txt("Click a crystal or press 1 - 3     /     D-pad and A to choose",38,516,960,18,mint);return;
  }
  txt("P    close",910,32,125,17,pale);
  if(bookPage==0){
   txt(starsFound.Count+" / "+this.gold.Count+" stars      "+visited.Count+" / 9 biomes      "+treasuresOpened+" chests      "+generation+" generations",38,75,950,19,mint);
   txt("EXPEDITIONS",38,137,370,16,gold);txt("GOLDEN CIRCUIT",555,137,470,16,gold);
   for(int i=0;i<stats.Length;i++){txt(labels[i],38,176+38*i,290,18,pale);txt(StatText(i),327,176+38*i,213,19,Color.White);}
   for(int i=0;i<routes.Count;i++){var r=routes[i];txt(r.name,555,176+33*i,265,18,pale);txt(r.best>0?r.best.ToString("0.000")+" s":r.won?"Cleared":"--",850,176+33*i,150,18,r.won?gold:pale);}
   txt(awayTrip?"Outward   "+Duration(trip)+"    /    "+depth.ToString("0")+" m deep":"Home territory",38,455,500,17,mint);
  }else{
   for(int i=0;i<relicGenes.Count;i++){
    int col=i/9,row=i%9,x=36+col*315;bool known=(libraryMask&(1<<i))!=0;
    txt(known?(Exotic(i)?"+  ":"   ")+relicGenes[i][0]:"   Undiscovered",x,109+41*row,300,18,known?Color.FromArgb(255,Color.FromArgb(gemColors[int.Parse(relicGenes[i][1])])):Color.SlateGray);
   }
   txt("+   Active this life",38,70,500,17,mint);
   for(int i=0;i<5;i++){
    txt(fusions[i],680,83+83*i,325,18,Combo(i)?gold:pale);
    txt(relicGenes[partners[i,0]][0]+" + "+relicGenes[partners[i,1]][0],680,108+83*i,340,14,mint);
    txt(synergy[i],680,129+83*i,320,14,pale);
   }
  }
  txt(bookPage==0?"Genetic library    >":"<    Exploration records",38,515,900,20,gold);
  txt("Click here or use left / right",680,516,343,17,pale);
 }
 void ExpeditionTest(){
  ClientSize=new Size(1280,720);Init();Reset();Animate();
  string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".txt");LoadStats(file);
  try{
   Check(chests.Count==27&&relicGenes.Count==18,"chest count");
   int bad=0;
   foreach(var b in chests){
    pos=b.p+Z*.32;UpdateNearby();
    if(CurrentBiome()!=b.zone||CloseChest()!=b){Console.WriteLine("unreachable chest "+chests.IndexOf(b)+" biome "+CurrentBiome());bad++;}
    foreach(var item in nearby){
     V n;
     if(item.Gap(b.p,out n)<.088){Console.WriteLine("obstructed chest "+chests.IndexOf(b)+" "+item.kind+" "+item.p.z);bad++;break;}
    }
    DealExotics(b);Check(offer.Count==3&&offer.Contains(b.zone+4)&&new System.Collections.Generic.HashSet<int>(offer).Count==3,"distinct rolls");
   }
   Check(bad==0,"placement "+bad);
   DealExotics(chests[0]);int pick=offer[0];TakeExotic(0);Check(chests[0].open&&Exotic(pick),"choose");
   NewBrood();libraryMask=0;LoadStats(file);DealExotics(null);
   Check(offer.Count==1&&offer[0]==pick&&equipped==0&&inheritPending,"new generation");
   for(int k=0;k<5;k++){equipped=1<<partners[k,0];Check(FusionFor(partners[k,1])==k,"fusion");equipped|=1<<partners[k,1];Check(Combo(k),"pair");}
   equipped=0;Reset();air=false;flow=1;capillary=false;VesselLaunch();Check(!air,"ordinary bite");
   foreach(int speed in new[]{1,2,4}){air=false;flow=speed;capillary=speed==1;VesselLaunch();Check(air&&vel.z>2,"depart vessel");}
   Reset();pos=new V(0,0,3);keys.Add(Keys.W);
   foreach(int pct in new[]{25,100,200}){flightTune.Value=pct;vel=new V();Step(.1);Check(Math.Abs(vel.Len-.02*pct)<.0001,"flight slider");}
   keys.Clear();flightTune.Value=100;
   BreakTrip();continuous=true;vel=new V(7,0,0);
   for(int i=0;i<=80;i++){pos=new V(158+Math.Min(i,80-i),0,50);TrackStats(.1);}
   SaveStats();Array.Clear(stats,0,stats.Length);LoadStats(file);
   Check(stats[0]==38&&stats[1]==50&&stats[3]==7&&stats[4]>7&&stats[5]==80&&stats[6]==38,"return record");
   pos=new V(2000,0,18);TrackStats(.02);Check(stats[0]==38&&stats[5]==80,"skip tour jumps");
   for(int i=-12;i<=12;i++){
    V v=WildNode(512+i*4,318);V n;Check(Math.Abs(WasteGap(v,out n))<.00001&&n.z>0,"terrain contact");
   }
   Action<string> shot=name=>{WeatherTick();Draw();Check(glGetError()==0,name);File.Copy("capture0-84.png",name+".png",true);};
   fov.Value=84;zoom=0;boom=0;gallery=false;pitch=-.15;heading=new V(-1,.13,0).Unit;
   pos=new V(-159,5.4,2.5);shot("Everglades");
   pos=new V(-159.3,8.8,1.85);pitch=-.35;heading=new V(-1,.07,0).Unit;shot("Spoonbill");
   pos=new V(-65,-56,7.8);heading=new V(-1,.04,0).Unit;pitch=-.29;shot("Farm");
   pos=new V(-75.1,-58.1,1.9);heading=new V(-.17,-1,0).Unit;pitch=-.16;shot("Cows");
   heading=new V(-1,.13,0).Unit;
   pos=chests[0].p+new V(1.05,-.13,.42);pitch=-.34;shot("Chest");
   pos=new V(420,-101,54);heading=new V(1,.14,0).Unit;pitch=-.32;shot("Wastelands");
   pos=new V(-587,-105,57);shot("WastesWest");
   using(var image=new Bitmap(1040,570))using(var gfx=Graphics.FromImage(image)){
    overlay=2;DealExotics(chests[1]);PaintBook(gfx,1040,570);image.Save("Choice.png");
    overlay=1;PaintBook(gfx,1040,570);image.Save("Trophies.png");bookPage=1;PaintBook(gfx,1040,570);image.Save("Library.png");
   }
   Console.WriteLine("Exotics, trophies, returns, speed, terrain and takeoff passed");
  }finally{statsPath=null;if(File.Exists(file))File.Delete(file);}
 }
 void SetupBook(){
  var cup=new Button{Size=new Size(40,40),Location=new Point(ClientSize.Width-102,12),Anchor=AnchorStyles.Top|AnchorStyles.Right,BackColor=Color.FromArgb(27,37,39),FlatStyle=FlatStyle.Flat,ForeColor=Color.Gold,TabStop=false,AccessibleName="Trophies [P]"};
  cup.Paint+=(o,e)=>{var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;using(var pen=new Pen(Color.Gold,2)){g.DrawEllipse(pen,6,10,27,12);g.FillPie(Brushes.Gold,10,3,19,21,0,180);g.FillRectangle(Brushes.Gold,10,10,19,6);g.FillRectangle(Brushes.Gold,18,20,3,9);g.FillRectangle(Brushes.Gold,12,28,15,3);}};
  cup.Click+=(o,e)=>{if(!choosing&&overlay!=2)Overlay(1);};
  Controls.Add(cup);ledger.Visible=false;Controls.Add(ledger);
  ledger.Paint+=(o,e)=>PaintBook(e.Graphics,ledger.Width,ledger.Height);
  ledger.MouseDown+=(o,e)=>{
   int x=e.X*1040/ledger.Width,y=e.Y*570/ledger.Height;
   if(overlay==1){if(y<76&&x>865)Overlay(0);else if(y>487){bookPage=1-bookPage;ledger.Invalidate();}}
   else if(y>125&&y<490&&x>=32&&(x-32)%332<310)TakeExotic((x-32)/332);
  };
 }
}
