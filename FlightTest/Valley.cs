using System;
using System.Windows.Forms;
partial class Flight {
 double roll;
 bool gallery,steady;
 void ValleyStart(){
  Reset();pos=new V(-71,0,2.3);pitch=-.052;
 }
 void Atmosphere(V side,V above){
  // A ring of distant silhouettes, with different slopes and a low sun.
  var rng=new Random(787);
  for(int i=0;i<84;i++){
   double a=rng.NextDouble()*2*Pi,z=.15+rng.NextDouble()*.47;
   V center=pos+new V(Math.Cos(a),Math.Sin(a),z)*35;
   V x=new V(-Math.Sin(a),Math.Cos(a),.02);
   for(int k=0;k<6;k++){
    double h=.08+rng.NextDouble()*.48,w=h*(3+rng.NextDouble()*5);
    V p=center+x*((rng.NextDouble()-.5)*5)+Z*rng.NextDouble()*.42;
    for(int j=0;j<12;j++){
     double t=Pi*j/6;
     ColorOf(0xffd7b0,.9);P(p);
     for(int l=0;l<2;l++){
      double b=t+l*Pi/6;
      ColorOf(Math.Sin(b)>0?0xffebc5:0xedb0a3,1);
      P(p+x*(w*Math.Cos(b))+Z*(h*Math.Sin(b)));
     }
    }
   }
  }
  int[] high={0xc0a0b0,0x9788a5,0x687b95,0x4f7181},low={0xffc69a,0xf5b9a1,0xe2aea1,0xe9b981};
  for(int j=0;j<4;j++){
   V prev=new V(),foot=new V();
   for(int i=0;i<=640;i++){
    double t=i*Pi/320,ph=t+j*.53;
    double z=.245-.047*j+.047*Math.Sin(6*ph)+.029*Math.Cos(13*ph)+.017*Math.Sin(29*ph)+.012*rng.NextDouble()+.004*Math.Sin(143*ph);
    V d=new V(Math.Cos(t),Math.Sin(t),0);
    double dip=Math.Max(0,Math.Min(.56,(pos.z-12)*.004));
    V v=pos+(d+Z*(z-dip))*40,f=pos+(d-Z*(.08+dip))*40;
    if(i>0){
     ColorOf(high[j],1);P(prev);P(v);ColorOf(low[j],1);P(f);P(f);P(foot);ColorOf(high[j],1);P(prev);
    }
    prev=v;foot=f;
   }
  }
 }
 void PaintMeadow(){
  // Curved swaths follow the contours of the open air corridor.
  var r=new Random(791);
  int[] tones={0x566c4a,0x617b43,0x899544,0xb4a04d,0xd8af51};
  for(int j=0;j<84;j++)for(int i=0;i<52;i++){
   double x=-120+i*4.65,y=-95+j*2.32;
   if(y>80||(x>29&&x<38&&y> -2&&y<15))continue;
   if(x>-20&&x<16&&Math.Abs(y)<14)continue;
   V a=Ribbon(x,y),b=Ribbon(x+4.65,y),c=Ribbon(x+4.65,y+2.32),d=Ribbon(x,y+2.32);
   double l=.83+.15*Math.Sin(x*.19+y*.4);
   ColorOf(tones[(int)(2.45+2.4*Math.Cos(j*.38+i*.1))],l);
   Tri(a,b,c);Tri(a,c,d);
  }
  glEnd();glEndList();glNewList(540,4864);glBegin(4);
  for(int i=0;i<44000;i++){
   double x=-113+220*r.NextDouble(),y=134*r.NextDouble()-67;
   if(i<21500){x=-92+r.NextDouble()*75;y=(r.NextDouble()-.5)*27;}
   if(Math.Abs(x-36)<1.45&&Math.Abs(y-8)<1.45)continue;
   if((x>45.8&&x<67.8&&Math.Abs(y)<14)||(x>18&&x<48&&y>0&&y<4.9)||(x>42.8&&x<49&&y>0&&y<8.8)||(x>2.8&&x<23&&y>4.4&&y<12.6))continue;
   if(Math.Abs(x+45)<3.6&&Math.Abs(y)<2.95)continue;
   if(Cleared(x,y))continue;
   if(x>-16&&x<18.5&&Math.Abs(y)<12)continue;
   double trail=1.12*Math.Sin((x+71)*.22)+.48*Math.Sin((x+71)*.42);
   if(Math.Abs(y-trail)<.34+r.NextDouble()*.89)continue;
   double clump=Math.Sin(y*1.8+.42*x)+Math.Cos(x*.51-y*.21);
   double h=.14+.49*r.NextDouble()+clump*.061;
   V p=new V(x,y,.014),tip=p+new V(h*.39,.08,h);
   ColorOf(0x344d45,.86);P(p);P(p+new V(.018,.1,0));ColorOf(clump>0?0xffce60:0xbcd562,.89+.22*r.NextDouble());P(tip);
   if(clump>1.12||clump< -1.15){
    V q=new V(.012,.065,.018);
    ColorOf(clump>0?0xffad42:0xc38de4,1);
    Tri(tip-q,tip+q,tip+Z*.12);
    ColorOf(clump>0?0xffed94:0xf6cbff,1);Tri(tip-q,tip-Z*.047,tip+q);
   }
  }
  glEnd();glEndList();glNewList(541,4864);glBegin(4);
 }
 V Ribbon(double x,double y){
  return new V(x,y+Math.Sin(x*.103+y*.07)*3.5+Math.Sin(x*.2)*1.6,.009);
 }
 void Flecks(V s,V u){
  for(int i=0;i<300;i++){
   V w=new V(i*32.71+time*.27,i*7.374+time*.055,i*8.91+.24*Math.Sin(time+i));
   V d=w-pos;
   V p=w-new V(Math.Round(d.x/13),Math.Round(d.y/13),Math.Round(d.z/13))*13;
   if(p.z<.05||p.z>7||d.Len==0)continue;
   double size=.002+.005*(1+Math.Sin(i+time*1.65));
   ColorOf(0xffeea9,1,.64);Tri(p-s*size,p+s*size,p+u*size*1.8);
  }
 }
}

