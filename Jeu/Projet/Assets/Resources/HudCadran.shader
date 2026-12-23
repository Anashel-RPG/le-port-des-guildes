// Le plan du port, tourné autour de Maëlle et découpé en rond.
Shader "Port/HudCadran" {
    Properties { _MainTex("Plan",2D)="white"{} _Lieu("Lieu, sinus et cosinus",Vector)=(8,8,0,1) }
    SubShader {
        Tags { "Queue"="Overlay" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _Lieu;
            struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            v2f vert(appdata_img v){ v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord; return o; }
            fixed4 frag(v2f i):SV_Target {
                // Mesures en pixels du briefing, avec y vers le bas.
                float2 q=float2(i.uv.x-.5,.5-i.uv.y)*192;
                float2 d=q-float2(8,8);
                float2 m=_Lieu.xy+float2(d.x*_Lieu.w-d.y*_Lieu.z,d.x*_Lieu.z+d.y*_Lieu.w);
                fixed4 c=tex2D(_MainTex,float2(m.x,-m.y)/360+.5);
                c.a=saturate((95.8-length(q))*1.5);
                return c;
            }
            ENDCG
        }
    }
}
