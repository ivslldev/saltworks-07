Shader "Salt/Dawn"{
SubShader { Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
v vert(float4 p:POSITION){v o;o.pos=UnityObjectToClipPos(p);o.dir=p.xyz;return o;}
float hash(float2 p){return frac(sin(dot(p,float2(25.1,67.3)))*4654.31);}
float clouds(float2 p){float2 a=floor(p);float2 f=smoothstep(0,1,frac(p));return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);}
float4 frag(v i):SV_Target{
float3 d=normalize(i.dir);float h=saturate(d.y);
float3 c=lerp(float3(1,.84,.65),float3(.21,.54,.72),pow(saturate(h*1.35),.62));
float2 p=d.xz/(.08+h)*float2(1.5,3);
float cloud=clouds(p)*.65+clouds(p*3)*.25+clouds(p*10)*.1;
c=lerp(c,float3(1,.94,.81),smoothstep(.54,.76,cloud)*smoothstep(0,.24,h)*.83);
float sun=saturate(dot(d,normalize(float3(-.55,.68,-1))));
return float4(c+float3(1,.79,.44)*(pow(sun,15)*.42+pow(sun,350)*.6+step(.9996,sun)),1);}
ENDCG
}}}
