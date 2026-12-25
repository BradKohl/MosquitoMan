#version 120
varying vec3 base,local,axis,eye,norm;
varying float kind;
uniform sampler2D photo;
uniform vec4 weather,light;
float hash(vec2 p){
 vec3 a=fract(p.xyx*vec3(.1031,.103,.0973));
 a+=dot(a,a.yzx+33.33);return fract((a.x+a.y)*a.z);
}
float noise(vec2 p){
 vec2 a=floor(p),b=fract(p);b=b*b*(3.-2.*b);
 return mix(mix(hash(a),hash(a+vec2(1,0)),b.x),mix(hash(a+vec2(0,1)),hash(a+1.),b.x),b.y);
}
void main(){
 float d=length(eye);
 float fog=exp(-pow(abs(eye.z)*gl_Fog.density,2.));
 float farFade=(1.-smoothstep(6.5,19.5,d))*weather.x;
 vec3 c=base;
 if(farFade>.001){
  int k=int(kind+.5);
  vec3 N=normalize(norm),E=normalize(-eye),L=light.xyz;
  vec3 face=normalize(cross(dFdx(eye),dFdy(eye)));
  if(k==0||k==5||k==6||k==9||k==10)N=face;
  float rim=pow(clamp(1.-abs(dot(N,E)),0.,1.),3.);
  float nl=dot(N,L);
  float spec=pow(max(0.,dot(N,normalize(E+L))),22.);
  float fine=(1.-smoothstep(.39,2.6,d))*weather.y;
  float mid=1.-smoothstep(2.6,6.5,d);
  vec2 v=vec2(local.x+.61*local.y,local.z-.72*local.y);
  float footprint=max(length(dFdx(v)),length(dFdy(v)));
  float micro=fine*(1.-smoothstep(.00035,.0025,footprint));
  vec3 tint=vec3(1,.81,.59);
  if(k==1){
   // Mirror a continuous patch of the project's photographic palm.
   vec2 dermis=v+vec2(noise(v*17.),noise(v*29.))*.009;
   vec2 patch=.5-abs(fract(dermis*4.)-.5);
   vec3 skin=texture2D(photo,vec2(.33,.39)+patch*vec2(.48,.28)).rgb;
   float detail=dot(skin,vec3(.29,.56,.15));
   float flush=noise(v*51.)-.5;
   float pore=noise(dermis*1450.);
   float crease=noise(v*vec2(115.,570.)+flush*4.);
   c*=.92+.15*nl+.12*mid*(noise(v*112.)-.5)+fine*.36*(detail-.49)+micro*(.14*(pore-.5)+.18*(crease-.5));
   c+=vec3(.13,.036,.019)*(rim+mid*flush)+tint*spec*(.04+.115*micro*pore);
  }else if(k==2||k==7){
   vec2 comb=vec2(local.x+.72*local.y-.74*local.z,local.z+.57*local.y+.51*local.x);
   comb.y+=.015*noise(v*13.)+.004*noise(v*57.)+.00071*noise(v*235.);
   float tuft=noise(comb*vec2(31,244));
   float strand=noise(comb*vec2(110,1970));
   c*=.93+.16*nl+.36*mid*(tuft-.5)+micro*.39*(strand-.5);
   c+=tint*(.125*rim+.055*spec)*(.45+tuft);
   if(k==7)c*=.72+.46*noise(v*670.);
  }else if(k==3||k==8||k==4){
   vec2 leaf=axis.xy;
   float rib=abs(leaf.x);
   float veins=abs(fract((leaf.y-rib*.63)*8.+.5)-.5);
   float vein=1.-smoothstep(.012,.048,rib);
   vein+=.6*(1.-smoothstep(.014,.065,veins));
   float mottled=noise(v*23.)+.48*noise(v*105.);
   c*=.78+.24*abs(nl)+.39*(mottled-.64)+.19*mid*vein+.22*micro*(noise(v*1100.)-.5);
   c+=vec3(.88,1,.4)*(.08*rim+.11*max(-nl,0.)+.07*spec);
  }else if(k==5){
   float warp=noise(v*12.);
   vec2 b=vec2(local.x+.81*local.y+.014*warp,local.z);
   float ridge=noise(b*vec2(106,14))+.5*noise(b*vec2(385,59));
   c*=.82+.38*(ridge-.5)+.29*micro*(noise(b*1150.)-.5);
   c=mix(c,vec3(.37,.44,.19)*ridge,.53*mid*smoothstep(.75,1.,warp+.17*noise(v*96.)));
  }else if(k==6){
   float wave=noise(local.xy*22.+weather.z*.47);
   c+=vec3(.29,.58,.83)*(.3*rim+.23*wave)+vec3(.7)*spec*wave;
  }else if(k==14){
   float radius=length(axis.yz*vec2(1.,.71));
   vec3 iris=mix(vec3(.24,.129,.071),vec3(.06,.034,.02),smoothstep(.22,.5,radius));
   iris*=.8+.5*noise(axis.yz*32.);
   iris=mix(vec3(.034,.018,.03),iris,smoothstep(.17,.23,radius));
   c=mix(iris,vec3(.84,.77,.66),smoothstep(.48,.51,radius))*(.83+.17*nl-.43*max(0.,axis.z));
   c+=vec3(.91,.93,1.)*spec*.84;
  }else if(k==13){
   float vane=noise(vec2(local.x+abs(local.y)*.37,local.y)*vec2(900,35));
   c*=.94+.12*abs(nl)+.3*fine*(vane-.5);c+=vec3(.11,.16,.19)*rim;
  }else if(k==12){
   c*=.64+.24*nl;c+=vec3(.82,.93,1.)*(.94*spec+.15*rim);
  }else if(k==11){
   vec2 scale=vec2(v.x*78.,v.y*113.);
   scale.x+=.5*floor(scale.y);
   float scales=length(fract(scale)-.5);
   c*=.9+.2*nl+.31*mid*(.5-scales);
   c+=vec3(.11,.17,.18)*(spec+rim);
  }else{
   c*=.91+.18*noise(v*11.)+.17*mid*(noise(v*90.)-.5)+.21*micro*(noise(v*900.)-.5);
  }
  c=mix(base,c,farFade);
 }
 gl_FragColor=vec4(mix(gl_Fog.color.rgb,c,fog),1.);
}
