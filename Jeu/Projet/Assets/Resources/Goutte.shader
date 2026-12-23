Shader "Port/Goutte" {
  SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"}
   Pass{ Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off
    CGPROGRAM
    #include "UnityCG.cginc"
    #pragma vertex vert
    #pragma fragment frag
    struct O {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
    float _Pluie;
    O vert(appdata_base v){O o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
    float4 frag(O i):SV_Target{
       float a=1-abs(i.uv.x*2-1);
       return float4(.82,.92,1,a*i.uv.y*.58*_Pluie);
    }
    ENDCG
   }
  }
}
