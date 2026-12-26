using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
partial class Flight {
 [DllImport("opengl32")]static extern void glTexCoord4d(double x,double y,double z,double w);
 [DllImport("opengl32")]static extern void glNormal3d(double x,double y,double z);
 int windLoc,worldShader,worldWeather,worldLight,nearCount,furCount,leafCount;
 bool worldActive;
 double focusDistance,cruise;
 static readonly HashSet<string> coats=new HashSet<string>("mouse wolf fox dog cat squirrel bear deer rabbit ibex snowfox pika fennec jerboa".Split(' '));
 int eastStop;
 static readonly V[] eastViews={new V(84,68,9.2),new V(112,6,3.3),new V(133,25,14),new V(-99,2,2.37),new V(-107.24,34,.79),new V(86,24,5),new V(85,-71,5),new V(4.23,-11.7,1.63),new V(78.52,15.33,.164),new V(-18,49,3)};
 static readonly V[] eastLooks={new V(97,77,2.2),new V(121,13,1.59),new V(147,5,9),new V(-111,2,.73),new V(-103,35,.22),new V(51,13,1.1),new V(96,-66,1.25),new V(3.46,-11.736,1.48),new V(78.56,15.56,.022),new V(-18,53,.54)};
 static readonly string[] eastNames={"Shoreline villas","Market Street","Skyline Avenue","Cypress Fen","Bullfrog Pool","School junction","Foothill cottages","Wild honey","Worm patch","Fishing bend"};
 void VisitEast(){
  int i=eastStop;eastStop=(i+1)%eastViews.Length;
  PondTour();zoom=0;boom=0;space=armed=tap=false;pos=eastViews[i];
  V d=eastLooks[i]-pos;heading=new V(d.x,d.y,0).Unit;pitch=Math.Asin(d.Unit.z);
  UpdateNearby();ShowNote(eastNames[i]+"    /    Insert next",1.75);
 }
 void EastPhotos(){
  gallery=true;heat=false;cones=senses=false;ClientSize=new System.Drawing.Size(1440,900);fov.Value=77;
  Init();PeopleTick(0,true);Animate();WeatherTick();
  hourOffset=1050;PeopleTick(0,true);Animate();WeatherTick();
  for(int i=0;i<eastViews.Length;i++){
   VisitEast();foreach(var b in nearby){V n;Check(b.Gap(pos,out n)>R,"east view "+i+" blocked by "+b.kind);}
   Draw();glFinish();Check(glGetError()==0,"east render");
   System.IO.File.Copy("capture0-77.png","East"+i+".png",true);
  }
  pos=new V(122.1,9.14,1.61);heading=new V(1,.78,0).Unit;pitch=-.116;
  Draw();System.IO.File.Copy("capture0-77.png","Counter.png",true);
  var bear=motions[967].parts[0];
  pos=bear.p+new V(.62,1.62,.74);heading=new V(-.62,-1.62,0).Unit;pitch=-.34;heat=true;UpdateNearby();
  Draw();System.IO.File.Copy("capture0-77.png","RiverBear.png",true);heat=false;
  Console.WriteLine("Town, fen and wildlife viewpoints passed");
 }
 void WorldPhotos(){
  gallery=true;instant=true;heat=false;cones=senses=false;ClientSize=new System.Drawing.Size(1440,900);fov.Value=77;
  Init();Check(worldShader!=0,"macro surface program");PeopleTick(0,true);Animate();WeatherTick();
  var dog=yard.Find(b=>b.material==2&&b.track==196);
  var human=yard.Find(b=>b.material==1&&b.track==61);
  var leaf=yard.Find(b=>b.material==3);
  var crown=yard.Find(b=>b.material==4&&b.track==2);
  foreach(var b in yard)if(b.material==4&&Math.Abs(b.p.x)<12&&Math.Abs(b.p.y)<14&&b.p.z>crown.p.z)crown=b;
  var tree=yard.Find(b=>b.kind=="wood"&&b.radius>.2);
  int i=0;
  foreach(var b in new[]{human,dog,leaf,crown,tree}){
   V dir=i==0?new V(-1,.66,.12):i==1?new V(-1,.64,.31):i==2?new V(-.6,.32,1):i==3?new V(.4,.18,1):new V(-1,.18,.2);
   V point=b.p;
   if(i==1)point+=new V(-.27,0,.13);
   pos=point+dir.Unit*(i==0?.32:i==1?.52:i==2?.14:i==3?b.h.z+1.24:.69);
   pitch=-Math.Asin(dir.Unit.z);heading=new V(-dir.x,-dir.y,0).Unit;
   for(int k=0;k<=1;k++){
    macro=k==1;Draw();glFinish();Check(glGetError()==0,"world draw");
    Console.WriteLine(i+" "+b.kind+" "+nearCount+" near "+furCount+" coats "+leafCount+" crowns");
    System.IO.File.Copy("capture0-77.png",(macro?"World":"Low")+i+".png",true);
    if(k==1&&i==1)Check(furCount>0,"moving fur");
    if(k==1&&i==3)Check(leafCount>0,"moving leaves");
   }
   i++;
  }
  // Photograph a real in-flight gesture without changing the authored wing pose.
  for(int tick=1;tick<160;tick++){
   flightClock=tick*.05;Animate();WeatherTick();
   foreach(var c in life){
    if(!c.flyingBird||Math.Abs(motions[c.track+1].gesture.bank)<.08)continue;
    var body=motions[c.track].current;
    if(body.delta.z<2||c.radius<.16)continue;
    V direction=body.Rotate(new V(1.5,1.41,1.04)).Unit;
    pos=body.delta+direction*(c.radius*5.2);
    heading=new V(-direction.x,-direction.y,0).Unit;pitch=-Math.Asin(direction.z);
    Draw();glFinish();Check(glGetError()==0,"wing render");
    Console.WriteLine("Gesture photo "+c.kind+" "+flightClock);
    System.IO.File.Copy("capture0-77.png","Wing.png",true);return;
   }
  }
  Check(false,"no active bird");
 }
 void WorldSetup(){
  if(useShader==null||macroShader==0)return;
  worldShader=MacroProgram("world.glsl","");
  if(worldShader==0)return;
  var locate=GLFunction<LocationGL>("glGetUniformLocation");
  windLoc=locate(worldShader,"breeze");worldWeather=locate(worldShader,"weather");worldLight=locate(worldShader,"light");
  var fur=new HashSet<int>();var plumage=new HashSet<int>();
  foreach(var c in life)if(c.flyingBird)for(int j=0;j<3;j++)plumage.Add(c.track+j);
  foreach(var c in life)if(coats.Contains(c.kind))fur.Add(c.track);
  foreach(var a in habitat.animals)if(coats.Contains(a.kind))for(int j=0;j<a.count;j++)fur.Add(a.id+j);
  foreach(var b in yard){
   switch(b.kind){
    case "grain":b.material=plumage.Contains(b.track)?13:9;break;
    case "host":b.material=1;break;
    case "pet":b.material=fur.Contains(b.track)?2:11;break;
    case "leaf":b.material=fur.Contains(b.track)?(b.h.Len<.05?12:2):plumage.Contains(b.track)?13:3;break;
    case "crown":b.material=4;break;
    case "wood":case "stem":b.material=5;break;
    case "water":case "flow":b.material=6;break;
    case "snake":case "skink":case "lizard":case "glider":b.material=11;break;
    case "bat":case "bird":b.material=13;break;
    case "detail":
     Person human;
     b.material=owner.TryGetValue(b.track,out human)&&!human.prone&&b.color==motions[human.baseId+1].parts[0].color?1:fur.Contains(b.track)&&b.h.Len<.06?12:9;
     if(human!=null&&!human.prone&&b.track==human.baseId+1){
      if(b.h.z>.06)b.material=2;
      else if(b.h.y>.012&&b.h.y<.019&&b.h.z>.009&&b.rest.x<-.1)b.material=14;
     }
     break;
    default:b.material=9;break;
   }
  }
  for(int level=0;level<2;level++){
   var unit=new Body("leaf,ffffff,0,0,0,2,2,2");int n=level==0?40:80;
   glNewList(7100+level,4864);glBegin(4);
   for(int i=0;i<n;i++)for(int j=0;j<n/2;j++){
    double step=2*Pi/n,a=i*step,t=j*step-Pi*.5;
    V p=PointOn(unit,a,t),q=PointOn(unit,a+step,t),r=PointOn(unit,a+step,t+step),s=PointOn(unit,a,t+step);
    Tri(p,q,r);Tri(p,r,s);
   }
   glEnd();glEndList();
   for(int type=0;type<2;type++){
    var rng=new Random(374+type);
    glNewList(7110+level+type*2,4864);glBegin(4);
    int total=type==0?12000:1600;
    for(int i=0;i<(level==1?total:total/4);i++){
     V p=PointOn(unit,rng.NextDouble()*Pi*2,Math.Asin(2*rng.NextDouble()-1));
     V tangent=p.Cross(Z).Unit,across=p.Cross(tangent);
     if(type==0){
      V root=p*.996,tip=p*(1.017+.046*rng.NextDouble())+tangent*(.022+.06*rng.NextDouble())-Z*.022;
      Tri(root-across*.0038,root+across*.0038,tip);
     }else{
      double t=rng.NextDouble()*Pi;
      V blade=tangent*Math.Cos(t)+across*Math.Sin(t);
      V wing=p.Cross(blade)*(.018+.036*rng.NextDouble());
      V root=p*.97,tip=p*1.047+blade*.163,mid=(root+tip)*.5;
      Tri(root,mid+wing,tip);Tri(root,tip,mid-wing);
     }
    }
    glEnd();glEndList();
   }
  }
 }
 void WorldBegin(V eye,V right,V above,V forwardAxis){
  worldActive=macro&&worldShader!=0;
  nearCount=furCount=leafCount=0;focusDistance=100;
  if(!worldActive)return;
  cruise=Math.Min(1,Math.Max(0,(vel.Len-3)/10));
  V sun=new V(-sky.sunX,-sky.sunY,Math.Max(.36,sky.altitude)).Unit;
  activeTexture(33984);glBindTexture(3553,101);useShader(worldShader);
  set4(windLoc,0,0,0,0);
  set4(worldLight,(float)sun.Dot(right),(float)sun.Dot(above),(float)-sun.Dot(forwardAxis),1);
  set4(worldWeather,(float)(1-.78*cruise),(float)(1-cruise),(float)flightClock,0);
  glTexCoord4d(0,0,0,9);glNormal3d(1,1,1);
 }
 void WorldEnd(){
  if(!worldActive)return;
  useShader(0);glBindTexture(3553,0);glTexCoord4d(0,0,0,1);glNormal3d(0,0,1);
 }
 void BindSurface(Body b){
  glTexCoord4d(b.p.x,b.p.y,b.p.z,b.material);
  glNormal3d(b.h.x,b.h.y,b.h.z);
 }
 void CloseParts(List<Body> parts,bool moving){
  if(!worldActive||cruise>=.99)return;
  foreach(var b in parts){
   V v=b.p-cullEye;
   double z=v.Dot(cullForward),radius=b.h.Len;
   if(z< -radius||z>radius+4||Math.Abs(v.Dot(cullRight))>Math.Max(0,z)*tanX+radius*secX||Math.Abs(v.Dot(cullUp))>Math.Max(0,z)*tanY+radius*secY)continue;
   double gap=Math.Max(0,v.Len-Math.Max(b.h.x,Math.Max(b.h.y,b.h.z)));
   if(gap<focusDistance&&z>0&&(v-cullForward*z).Len<radius+.13)focusDistance=gap;
   int k=b.material;
   if(k!=1&&k!=2&&k!=3&&k!=4&&k!=11&&k!=12&&k!=13&&k!=14)continue;
   double limit=Math.Min(2.6,radius*10)*(1-.87*cruise);
   if(gap>limit||nearCount>=160||radius<.008)continue;
   V p=moving?b.rest:b.p;
   int level=gap<Math.Min(.39,limit*.46)&&cruise<.2?1:0;
   double fade=Math.Min(1,(1-gap/limit)*4)*(1-cruise);
   glPushMatrix();glTranslated(p.x,p.y,p.z);glScaled(b.h.x*1.001,b.h.y*1.001,b.h.z*1.001);
   glNormal3d(b.h.x,b.h.y,b.h.z);glTexCoord4d(0,0,0,-k);
   ColorOf(b.color,.87);glCallList(7100+level);nearCount++;
   if(k==2||k==4){
    double shrink=1-(1-fade)*.13;
    glScaled(shrink,shrink,shrink);
    glTexCoord4d(0,0,0,k==2?-7:-8);
    ColorOf(b.color,1.04);glCallList((k==2?7110:7112)+level);
    if(k==2)furCount++;else leafCount++;
   }
   glPopMatrix();
  }
 }
}
