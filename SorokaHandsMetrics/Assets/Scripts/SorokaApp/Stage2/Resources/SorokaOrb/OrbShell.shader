Shader "Soroka/Magical Orb Shell" {
 Properties {
  _Tint ("Orb color", Color) = (0.06,0.45,0.8,1)
  _Grab ("Grabbed", Range(0,1)) = 0
  _Charge ("Hold charge", Range(0,1)) = 0
  _Collect ("Collect", Range(0,1)) = 0
  _MeshCenter ("Mesh center", Vector) = (0,0,0,0)
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  LOD 200
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows vertex:vert
  #pragma target 3.0
  #pragma multi_compile_instancing
  fixed4 _Tint;
  half _Grab, _Charge, _Collect;
  float4 _MeshCenter;
  struct Input { float3 orbDirection; float3 viewDir; };
  void vert(inout appdata_full v, out Input o) {
   UNITY_INITIALIZE_OUTPUT(Input,o);
   o.orbDirection=normalize(v.vertex.xyz-_MeshCenter.xyz);
   v.vertex.xyz=_MeshCenter.xyz+(v.vertex.xyz-_MeshCenter.xyz)*(1.0-0.96*_Collect);
  }
  void surf(Input IN, inout SurfaceOutputStandard o) {
   clip(0.995-_Collect);
   float3 p=normalize(IN.orbDirection);
   float t=_Time.y*0.35;
   float flow=sin(p.y*13+p.x*4+sin(p.z*8+t)*1.3-t*2);
   float vein=pow(saturate(flow),22);
   float whorl=0.5+0.5*sin(p.z*9-p.x*5+sin(p.y*7+t));
   float rim=pow(1-saturate(dot(normalize(IN.viewDir),float3(0,0,1))),3);
   o.Albedo=_Tint.rgb*(0.15+0.22*whorl)+vein*0.07;
   o.Metallic=0.28;
   o.Smoothness=0.92;
   o.Emission=_Tint.rgb*(0.2+vein*2.3+rim*0.65)*(1+_Grab*0.6+_Charge*0.8);
   o.Emission+=float3(0.25,0.7,0.65)*vein*_Charge+_Collect*float3(0.4,0.8,1.0);
   o.Alpha=1;
  }
  ENDCG
 }
 FallBack "Standard"
}
