#version 120
varying vec2 uv;
uniform sampler2D scene;
uniform sampler2D depth;
uniform vec4 optics;
float distanceAt(vec2 v){return optics.z/max(.00001,1.-texture2D(depth,v).r);}
void main(){
 float d=distanceAt(uv);
 float focus=clamp(distanceAt(vec2(.5)),.045,4.);
 float blur=optics.w*(1.-smoothstep(.54,3.75,focus))*smoothstep(.23,1.24,(d-focus)/focus);
 vec3 color=texture2D(scene,uv).rgb;
 if(blur>.025){
  vec3 sum=color;float weight=1.;
  vec2 offset=vec2(.98,.19);
  for(int j=1;j<=24;j++){
   offset=mat2(-.73737,.67549,-.67549,-.73737)*offset;
   vec2 at=uv+offset*sqrt(float(j)/24.)*blur*optics.xy;
   vec3 tap=texture2D(scene,at).rgb;
   float f=smoothstep(.03,.55,(distanceAt(at)-focus)/focus)*(1.+dot(tap,tap));
   sum+=tap*f;weight+=f;
  }
  color=sum/weight;
 }
 gl_FragColor=vec4(color,1.);
}
