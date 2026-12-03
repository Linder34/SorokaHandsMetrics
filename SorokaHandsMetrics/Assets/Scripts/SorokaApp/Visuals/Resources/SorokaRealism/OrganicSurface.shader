Shader "Soroka/Organic Surface" {
 Properties {
  _Color ("Surface color", Color) = (0.5,0.1,0.03,1)
  _Secondary ("Natural variation", Color) = (0.7,0.25,0.04,1)
  _Glossiness ("Smoothness", Range(0,1)) = 0.4
  _Kind ("Rattan", Float) = 0
  _Center ("Mesh center", Vector) = (0,0,0,0)
  _BoundsSize ("Mesh size", Vector) = (1,1,1,0)
 }
 SubShader {
  Tags { "RenderType"="Opaque" }
  LOD 200
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows vertex:vert
  #pragma target 3.0
  #pragma multi_compile_instancing
  fixed4 _Color,_Secondary;
  half _Glossiness,_Kind;
  float4 _Center,_BoundsSize;
  struct Input { float3 position; };
  void vert(inout appdata_full v,out Input o) {
   UNITY_INITIALIZE_OUTPUT(Input,o);
   o.position=(v.vertex.xyz-_Center.xyz)/max(_BoundsSize.xyz,float3(.001,.001,.001));
  }
  float hash(float3 p) { return frac(sin(dot(p,float3(127.1,311.7,74.7)))*43758.5453); }
  float noise(float3 p) {
   float3 i=floor(p), f=frac(p); f=f*f*(3-2*f);
   return lerp(lerp(lerp(hash(i),hash(i+float3(1,0,0)),f.x),lerp(hash(i+float3(0,1,0)),hash(i+float3(1,1,0)),f.x),f.y),
    lerp(lerp(hash(i+float3(0,0,1)),hash(i+float3(1,0,1)),f.x),lerp(hash(i+float3(0,1,1)),hash(i+float3(1,1,1)),f.x),f.y),f.z);
  }
  void surf(Input IN,inout SurfaceOutputStandard o) {
   float3 p=IN.position;
   float broad=noise(p*7);
   float pores=noise(p*165);
   float fleck=step(.77,pores)*.17;
   float fibres=sin((p.y+p.x*.07)*1600)*.018;
   o.Albedo=lerp(_Color.rgb,_Secondary.rgb,broad*.48)*(0.9+pores*.17-fleck+fibres*_Kind);
   o.Smoothness=saturate(_Glossiness+(pores-.5)*.12);
   o.Metallic=0;
   o.Alpha=_Color.a;
  }
  ENDCG
 }
 FallBack "Standard"
}
