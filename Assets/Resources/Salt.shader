Shader "Salt/Grain" {
 Properties { _Color("Tint",Color)=(1,1,1,1) }
 SubShader {
 Tags { "RenderType"="Opaque" }
 CGPROGRAM
 #pragma surface surf Lambert fullforwardshadows addshadow
 #pragma target 3.0
 fixed4 _Color;
 struct Input { float4 color:COLOR; float3 worldPos; float3 worldNormal; };
 float noise(float3 a){a=frac(a*float3(.1031,.11369,.13787));a+=dot(a,a.yzx+19.19);return frac((a.x+a.y)*a.z);}
 void surf(Input i,inout SurfaceOutput o){
 float3 p=i.worldPos;
 float grit=noise(floor(p*38.0));
 float grain=noise(floor(p*13.0));
 float3 c=_Color.rgb*i.color.rgb*(.91+.11*grain+.08*grit);
 o.Albedo=c;
 o.Emission=c*(i.color.a<.4?1.25:.025);
 }
 ENDCG
 }
 FallBack "Diffuse"
}
