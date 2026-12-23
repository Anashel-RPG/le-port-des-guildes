Shader "Port/Tonnellerie" {
 Properties {
    _Chene("Chêne et cordage",2D)="white"{}
    _Gravure("Relief du bois",2D)="bump"{}
    _Fer("Cerclage, rugosité",2D)="white"{}
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass {
   Tags { "LightMode"="ForwardBase" }
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #pragma multi_compile_fwdbase
   #include "UnityCG.cginc"
   #include "Lighting.cginc"
   #include "AutoLight.cginc"
   #include "../Gouache.cginc"
   sampler2D _Chene,_Gravure,_Fer;
   float _Soir,_Pluie;
   struct VO {
     float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;
     float2 uv:TEXCOORD2;float3 tangent:TEXCOORD3;float3 bitangent:TEXCOORD4;
     SHADOW_COORDS(5)
   };
   VO vert(appdata_full v){
     VO o;
     o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
     o.n=UnityObjectToWorldNormal(v.normal);o.uv=v.texcoord.xy;
     o.tangent=UnityObjectToWorldDir(v.tangent.xyz);
     o.bitangent=cross(o.n,o.tangent)*v.tangent.w*unity_WorldTransformParams.w;
     TRANSFER_SHADOW(o)
     return o;
   }
   float4 frag(VO i):SV_Target {
     float3 detail=tex2D(_Gravure,i.uv).xyz*2-1;
     float3 n=normalize(i.n*max(.21,detail.z)+i.tangent*detail.x+i.bitangent*detail.y);
     float3 v=normalize(_WorldSpaceCameraPos-i.p),l=normalize(_WorldSpaceLightPos0.xyz);
     float3 base=tex2D(_Chene,i.uv).rgb;
     float2 surface=tex2D(_Fer,i.uv).rg;
     float metal=surface.x,rough=saturate(surface.y*(1-.48*_Pluie));
     float light=SHADOW_ATTENUATION(i);
     float diffuse=saturate((dot(n,l)+.14)*.91);
     float3 amb=lerp(float3(.38,.316,.39),float3(.73,.83,.99),saturate(.53+.47*n.y));
     float3 soleil=lerp(float3(1,.87,.68),float3(1,.55,.26),_Soir);
     float shine=pow(saturate(dot(n,normalize(v+l))),lerp(94.,13.,rough*rough));
     float3 rgb=base*(amb+soleil*light*diffuse*.74*(1.-.83*_Pluie));
     rgb+=soleil*light*shine*lerp(.11+.19*_Pluie,.9,metal)*(1-.59*rough);
     rgb+=pow(1.-saturate(dot(v,n)),3.)*float3(.52,.69,.95)*(.074+.24*metal);
     rgb*=.53+.47*smoothstep(0,.22,i.p.y);
     rgb=poser(rgb,empreinte(i.uv*1.84,i.uv.yx*2.76),1.-metal,0.,.55);
     rgb*=lerp(float3(1,1,1),float3(.62,.76,.88),_Pluie);
     rgb*=lerp(float3(1,1,1),float3(1,.84,.8),_Soir);
     float fog=saturate((distance(_WorldSpaceCameraPos,i.p)-3)*(.007+_Pluie*.011));
     return float4(lerp(rgb,lerp(float3(.6,.76,.97),float3(1,.74,.54),_Soir),fog),1);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
