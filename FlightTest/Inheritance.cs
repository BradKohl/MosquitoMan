using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Flight {
 sealed class Inheritance:Control {
  Flight game;
  static Color mint=Color.FromArgb(111,242,201),gold=Color.FromArgb(255,207,109),paper=Color.FromArgb(237,245,236),muted=Color.FromArgb(159,187,191);
  public int DesignHeight{get{return game.fatality!=null&&!game.founderBonus&&game.draft!=1&&game.draft!=4?(game.finished?660:520):424;}}
  public Inheritance(Flight f){
   game=f;DoubleBuffered=true;Size=new Size(1030,424);Visible=false;
   MouseMove+=(o,e)=>{
    if(game.draft==4||e.X*1030/Width>=730)return;
    int y=e.Y*DesignHeight/Height;if(y>=100&&y<364)game.mutation=(y-100)/66;
   };
   MouseDown+=(o,e)=>{
    if(!game.choosing||e.X*1030/Width>=730)return;
    if(game.draft==4){game.CancelSwap();return;}
    int y=e.Y*DesignHeight/Height;if(y>=100&&y<364)game.Choose((y-100)/66);
   };
  }
  static void TextAt(Graphics g,string s,int x,int y,int size,Color ink,bool bold=false){
   using(var font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
   using(var brush=new SolidBrush(ink))g.DrawString(s,font,brush,x,y);
  }
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;var f=game;
   g.ScaleTransform(Width/1030f,Height/(float)DesignHeight);
   using(var b=new LinearGradientBrush(new Rectangle(0,0,1030,424),Color.FromArgb(14,41,45),Color.FromArgb(9,20,31),40f))g.FillRectangle(b,0,0,1030,424);
   using(var shine=new LinearGradientBrush(new Rectangle(0,0,1030,5),mint,gold,0f)){
    shine.InterpolationColors=new ColorBlend{Colors=new[]{mint,Color.FromArgb(124,155,79),gold,Color.FromArgb(153,96,61),Color.FromArgb(190,127,255),Color.FromArgb(109,80,169),mint},Positions=new[]{0f,.16f,.33f,.5f,.66f,.83f,1f}};
    g.FillRectangle(shine,0,0,1030,5);
   }
   g.SmoothingMode=SmoothingMode.AntiAlias;
   if(DesignHeight==660){
    var coral=Color.FromArgb(255,133,109);
    using(var bg=new SolidBrush(Color.FromArgb(30,25,37)))g.FillRectangle(bg,0,424,1030,236);
    if(f.replayPicture!=null)g.DrawImage(f.replayPicture,12,432,384,216);
    using(var bar=new SolidBrush(coral))g.FillRectangle(bar,12,648,(float)(384*f.replayFraction),4);
    using(var band=new SolidBrush(Color.FromArgb(185,6,15,23)))g.FillRectangle(band,12,432,384,25);
    TextAt(g,"LAST FLIGHT    /    0.5x",21,436,12,mint,true);
    double left=(1-f.replayFraction)*(f.historyTime-f.History(0).stamp);
    TextAt(g,left<.001?"IMPACT":"-"+left.ToString("0.00")+" s",321,436,12,Color.White,true);
    g.TranslateTransform(391,18);
    using(var pen=new Pen(coral,3){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round})
     foreach(var stroke in f.strokes)g.DrawLines(pen,stroke);
    g.ResetTransform();g.ScaleTransform(Width/1030f,Height/(float)DesignHeight);
    TextAt(g,"WHAT KILLED YOU?",517,459,13,coral,true);
    TextAt(g,f.fatality[1],515,479,25,paper,true);
    TextAt(g,"NEXT FLIGHT",428,538,13,mint,true);
    TextAt(g,f.fatality[2],427,560,17,paper);
    var sample=f.History(Math.Max(0,f.frameIndex));
    TextAt(g,"HEALTH   "+Math.Round(100*sample.hp)+"%        /        BODY   "+Math.Round(sample.temp)+" F",428,611,14,muted,true);
   }else if(DesignHeight==520){
    var coral=Color.FromArgb(255,133,109);
    using(var bg=new SolidBrush(Color.FromArgb(43,27,39)))g.FillRectangle(bg,0,424,1030,96);
    using(var pen=new Pen(coral,3){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round}){
     g.DrawLine(pen,2,425,2,519);
     foreach(var stroke in f.strokes)g.DrawLines(pen,stroke);
    }
    TextAt(g,"WHAT KILLED YOU?",124,444,13,coral,true);
    TextAt(g,f.fatality[1],122,463,24,paper,true);
    TextAt(g,"NEXT FLIGHT",432,444,13,mint,true);
    TextAt(g,f.fatality[2],431,467,17,paper);
   }
   int d=f.draft;
   double scale;bool broad;string titleHint;
   int coat=f.Projection(out scale,out broad,out titleHint);
   var primary=Color.FromArgb(255,Color.FromArgb(pigments[coat%4]));
   var secondary=Color.FromArgb(255,Color.FromArgb(pigments[(coat/4)%4]));
   using(var shade=new SolidBrush(Color.FromArgb(10,24,30)))g.FillRectangle(shade,722,14,298,397);
   if(f.portrait!=null)g.DrawImage(f.portrait,727,58,288,288);
   using(var ring=new Pen(Color.FromArgb(82,primary),1)){
    g.DrawEllipse(ring,739,70,264,264);float phase=(float)(f.showcase*34%360);
    ring.Width=3;ring.Color=primary;g.DrawArc(ring,735,66,272,272,phase,110);
    ring.Color=secondary;g.DrawArc(ring,735,66,272,272,phase+180,110);
   }
   TextAt(g,"HATCH PREVIEW",741,23,12,primary,true);
   TextAt(g,lineageNames[coat%4]+"  /  "+lineageNames[(coat/4)%4],741,40,10,secondary,true);
   TextAt(g,(int)Math.Round(scale*100)+"% SIZE",928,26,12,paper,true);
   TextAt(g,titleHint,741,343,18,paper,true);
   string[] marks={"Chevrons","Scales","Eyespots","Stripes"};
   TextAt(g,marks[coat%4]+(broad?"   /   Wide wings":""),741,373,14,primary);
   using(var ink=new SolidBrush(primary))g.FillEllipse(ink,958,375,13,13);
   using(var ink=new SolidBrush(secondary))g.FillEllipse(ink,978,375,13,13);
   TextAt(g,"MOSQUITO MAN    /    GENERATION  "+String.Format("{0:00}",f.generation),23,15,12,mint,true);
   TextAt(g,"SWARM  "+f.swarm+"     /     "+(int)Math.Round(f.BodyScale*100)+"% SIZE",522,15,12,gold,true);
   string title=f.founderBonus?"Migration reward   /   Choose your second trait":d==1?"Choose your founder":d==3?"Replace a trait with "+f.genes[f.replace]:d==4?"Hybrid journal":f.inheritedEggs+" eggs   /   +"+(.5*f.inheritedEggs)+"% trait power   /   "+(d==2?"Adapt":"Boost   "+f.picks+" left");
   TextAt(g,title,22,31,24,paper,true);
   TextAt(g,d==1?"Traits pair automatically. Pick a partner at your next hatch.":f.Active(),23,67,15,muted);
   string[] core={"Swiftwing","Carapace","Reflex","Whisper"};
   string[] detail={"+"+(12*(1+f.HatchBonus)*f.StarPower).ToString("0.##")+"% speed","Longer life and softer impacts","+"+(20*(1+f.HatchBonus)*f.StarPower).ToString("0.##")+"% acceleration","Slower detection by sight and sound"};
   for(int i=0;i<4;i++){
    int y=100+66*i;
    bool selected=f.mutation==i&&d!=4,got=d==0&&(f.chosenMask&(1<<i))!=0||d==4&&f.Pair(i);
    int type=d==0?coreFamily[i]:d==4?hybridFamily[i]:d==3?family[f.build[i]]:i<3?family[f.cards[i]]:-1;
    Color accent=type<0?muted:Color.FromArgb(255,Color.FromArgb(pigments[type]));
    Color baseInk=Color.FromArgb(17,32,39);
    using(var fill=new SolidBrush(baseInk))g.FillRectangle(fill,22,y,686,60);
    using(var fill=new LinearGradientBrush(new Rectangle(22,y,686,60),Color.FromArgb(selected?91:42,accent),Color.FromArgb(selected?45:8,accent),0f))g.FillRectangle(fill,22,y,686,60);
    if(selected)using(var edge=new Pen(accent,1.6f))g.DrawRectangle(edge,22,y,685,59);
    if(type>=0)TextAt(g,lineageNames[type],79,y+34,11,accent,true);
    using(var fill=new SolidBrush(accent))g.FillRectangle(fill,22,y,4,60);
    TextAt(g,got?"+":(i+1).ToString(),38,y+16,19,accent,true);
    string name,line,sub="";
    if(d==0){name=core[i]+"   "+f.traits[i];line=detail[i];}
    else if(d==4){name=f.hybrids[i];line=f.genes[i*2]+" + "+f.genes[i*2+1];sub=f.powers[i];}
    else if(d!=3&&i==3){name=d==1?"Next page":f.rerolls>0?"Reroll":"Skip";line=d==1?"Founder set "+(f.page+1)+" of 3":f.rerolls>0?"Spend your brood reroll":"Keep your active traits";sub=d==1?"Choose any one of the nine starting traits.":"Your inherited boosts come next.";}
    else{
     int k=d==3?f.build[i]:f.cards[i];name=f.genes[k];line=f.effects[k];
     if(d==3)sub=f.protectedSlot==i?"Locked":"Replace this trait";
     else if(k<8)sub=(f.Has(k^1)?"Activates ":"Add "+f.genes[k^1]+" for ")+f.hybrids[k/2]+"   /   "+f.powers[k/2];
     else sub=k==9?"Upgrade Pinhead in place":"Special adaptation";
    }
    TextAt(g,name,78,y+(type<0?16:8),18,paper,true);TextAt(g,line,250,y+(sub==""?17:7),15,paper);TextAt(g,sub,250,y+31,13,accent);
   }
   TextAt(g,d==4?"I or B to close":d==3?"Choose 1 - 4    /    Backspace or B cancels":"1 - 4 or D-pad and A to choose",22,369,14,mint,true);
   TextAt(g,d==4?"Discovered "+f.Known()+" / 11     "+(f.nightRun?"Dawn in "+(int)f.evening+"s   /   "+f.CountSites()+" of 3 ponds":"F4 starts the migration challenge"):d==3&&f.brood>=4?"P or Y locks the selected slot":f.royal?"Royal Hatch   /   One rescue this generation":d==0?"Endurance +"+Math.Min(50,f.swarm)+"%    /    "+(f.swarm<5?"Faster healing at 5":f.swarm<15?"Quieter wings at 15":f.swarm<30?"Longer Skeeter-Time at 30":"All swarm milestones unlocked"):"I opens the journal     /     F5 visits the three size trials",22,393,14,muted);
  }
 }
}
