#version 120
varying vec3 p;
varying vec3 pigment;
varying vec2 uv;
uniform sampler2D surface;
uniform sampler2D palm;
uniform vec4 view;
uniform vec4 sun;
uniform vec4 options;
float hash(vec2 v){
 vec3 f=fract(v.xyx*vec3(.1031,.103,.0973));
 f+=dot(f,f.yzx+33.33);return fract((f.x+f.y)*f.z);
}
float grain(vec2 v){
 vec2 q=floor(v),f=fract(v);f=f*f*(3.-2.*f);
 return mix(mix(hash(q),hash(q+vec2(1,0)),f.x),mix(hash(q+vec2(0,1)),hash(q+1.),f.x),f.y);
}
float spot(vec2 v,vec2 extent){v/=extent;return exp(-dot(v,v));}
vec3 sky(vec3 r){
 vec3 hue=mix(vec3(.94,.75,.52),vec3(.32,.67,.95),smoothstep(.03,.88,r.z));
 float horizon=.08+.18*grain(r.xy*9.)+.085*grain(r.xy*42.);
 return mix(vec3(.07,.155,.09),hue,smoothstep(horizon,horizon+.052,r.z));
}
void main(){
 int id=int(view.w+.5);
 vec3 E=normalize(view.xyz-p),L=normalize(sun.xyz),H=normalize(E+L);
 vec3 N=normalize(cross(dFdx(p),dFdy(p)));
 float d=length(view.xyz-p),detail=1.-smoothstep(.55,3.4,d);
 vec3 raw=texture2D(surface,uv).rgb;
 vec3 c=raw*pigment;
 float diffuse=dot(N,L),fresnel=pow(1.-abs(dot(N,E)),3.);
 float sparkle=pow(max(0.,dot(N,H)),23.);
 float time=options.x;
 if(id==0||id==1){

  float fibers=grain(uv*vec2(31.,820.));
  c*=.68+.29*abs(diffuse)+.15*detail*fibers+.09*grain(uv*vec2(8,65));
  c+=vec3(1.,.52,.25)*(.065*abs(diffuse)+.11*sparkle+.18*fresnel);
  if(id==0){
   float radius=length(p-vec3(-2,-.74,.73));
   if(radius<.047)c*=.75+.38*abs(diffuse);
   else c*=.72+.28*smoothstep(.043,.097,radius);
  }
 }else if(id==2){
  vec2 v=vec2(atan(p.y+1.6,p.x)*.39,p.z);
  float bark=grain(v*vec2(900,147))+grain(v*vec2(320,52))+.42*grain(v*2200.);
  float lichen=smoothstep(.78,1.05,grain(v*12.)+.31*grain(v*100.)+.15*grain(v*460.));
  c=mix(c,vec3(.56,.65,.29)*(.23+.62*bark),lichen*.76);
  c*=.72+.27*max(diffuse,0.)+.38*(bark-1.)*detail;
  c+=vec3(.14,.102,.053)*sparkle;
 }else if(id==4){
  float relief=dot(raw,vec3(.3,.5,.2));
  float pores=grain(p.xy*3300.);
  c*=.93+.10*diffuse+detail*(.073*(pores-.5)+.14*(relief-.56));
  c+=vec3(1.,.81,.66)*(.055*sky(reflect(-E,N)).b+.07*sparkle)*relief;
 }else if(id==5){
  vec2 v=vec2(p.x,p.y+p.z);
  float rings=sin(v.y*1790.+grain(v*vec2(7.,55.))*11.+sin(v.x*64.));
  if(p.z<.319&&p.z>.31)c*=.88+.061*rings+.15*grain(v*vec2(4.,270.))+.072*grain(v*920.);
  if(p.z<.318){
   vec2 at=vec2(.5+(p.y-1.1)/.19,.75*(.5-(p.x+1.81)/.284));
   float penumbra=0.;
   for(int j=0;j<9;j++){
    float a=float(j)*2.399;
    vec2 v=at+vec2(.024,-.021)+.011*sqrt(float(j))*vec2(cos(a),sin(a));
    if(v.x>0.&&v.x<1.&&v.y>0.&&v.y<.75)penumbra+=texture2D(palm,v).a/9.;
   }
   c*=1.-.52*penumbra;
   c*=1.-.48*spot(p.xy-vec2(-1.8,1.107),vec2(.117,.067));
  }
 }else if(id==6){
  float shag=grain(uv*vec2(120.,480.))-.5;
  vec2 strands=vec2(p.x*129.,p.y*670.+p.z*822.+24.*sin(p.x*14.)+5.*sin(p.z*119.));
  c*=.86+.17*shag*detail+.14*max(diffuse,0.)+.42*detail*(grain(strands)-.45);
  c*=1.-.45*spot(p.xy-vec2(1.51,-1.11),vec2(.155,.08));
  if(p.x<1.261&&p.z>.166&&p.z<.213)c+=.17*sparkle;
  c+=vec3(.95,.45,.19)*fresnel*.14;
  c*=.68+.32*smoothstep(.08,.245,p.z);
 }else if(id==7){
  if(pigment.b>.39&&pigment.r<.9){
   vec3 r=reflect(-E,N);
   c=mix(c,sky(r),.42)+vec3(.42,.49,.52)*pow(max(0.,dot(r,L)),9.)+fresnel*.3;
  }
 }else if(id==8){
  vec2 q=p.xy-vec2(1.35,1.16);
  if(p.z<.096&&pigment.g>pigment.r*1.4&&pigment.b>pigment.r*1.3){
   float a=length(q)*146.-time*4.;
   vec2 ripples=.035*vec2(sin(77.*p.y+time)+sin(129.*p.x+time),sin(p.x*90.-time)+sin(p.y*133.));
   vec3 W=normalize(vec3(ripples+.076*cos(a)*normalize(q+.00001)*exp(-2.*length(q)),1.));
   vec3 refl=reflect(-E,W);
   float f=.09+.81*pow(1.-max(0.,dot(E,W)),3.);
   c=mix(c*.82,sky(refl),f);
   c+=vec3(1.,.88,.55)*pow(max(0.,dot(refl,L)),280.);
   c*=1.-.79*spot(q,vec2(.11,.109));
  }else{
   c*=.73+.25*abs(diffuse)+.09*grain(p.xy*750.);
   if(pigment.r>.85)c=mix(c,vec3(.99,.54,.55),.39*smoothstep(.018,.077,p.z-.095));
  }
 }else if(id==9){
  float ao=spot(p.xy-vec2(.12,-1.47),vec2(.71,.81))+.7*spot(p.xy-vec2(-2,-.74),vec2(.17,.21))+.6*spot(p.xy-vec2(1.7,-1.16),vec2(.6,.38));
  c*=max(.29,1.-ao*.72)*(.86+.21*grain(p.xy*355.));
 }
 float lightpatch=grain(p.xy*2.8+p.z*1.4+sin(time*.37)*.09)+.31*grain(p.xy*13.+p.z*.9);
 c*=mix(vec3(.63,.71,.81),vec3(1.14,1.057,.956),smoothstep(.27,.81,lightpatch+.12));
 c=mix(c,vec3(1.,.748,.58),1.-exp(-pow(gl_Fog.density*d,2.)));
 gl_FragColor=vec4(c,1.);
}
