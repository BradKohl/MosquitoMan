#version 120
varying vec3 base,local,axis,eye,norm;
varying float kind;
uniform vec4 breeze;
void main(){
 vec4 tag=gl_MultiTexCoord0;
 kind=abs(tag.w);
 vec3 size=max(abs(gl_Normal),vec3(.0001));
 bool shell=tag.w<0.;
 local=shell?gl_Vertex.xyz*size:gl_Vertex.xyz-tag.xyz;
 axis=local/size;
 norm=gl_NormalMatrix*(shell?axis:axis/size);
 base=gl_Color.rgb;
 eye=(gl_ModelViewMatrix*gl_Vertex).xyz;
 if(breeze.w>0.){
  vec4 p=gl_Vertex;
  float phase=dot(p.xy,vec2(.71,.39));
  float gust=1.+.32*sin(phase-breeze.z*2.35)+.13*sin(phase*2.4-breeze.z*4.1);
  p.xy+=breeze.xy*(breeze.w*gust*max(0.,p.z));
  gl_Position=gl_ModelViewProjectionMatrix*p;
 }else gl_Position=ftransform();
}
