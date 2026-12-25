#version 120
varying vec3 base,local,axis,eye,norm;
varying float kind;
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
 gl_Position=ftransform();
}
