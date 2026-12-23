Shader "Port/Accueil" {
 Properties {
    _MainTex("Vue",2D)="white"{}
    _Gravure("Enseigne",2D)="black"{}
 }
 SubShader {
  Cull Off ZWrite Off ZTest Always
  Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   sampler2D _MainTex,_Gravure;
   float4 _MainTex_TexelSize,_Pose,_Eclat;
   float4 frag(v2f_img i):SV_Target {
      float3 scene=tex2D(_MainTex,i.uv).rgb;
      float2 uv=i.uv;
      #if UNITY_UV_STARTS_AT_TOP
        if(_MainTex_TexelSize.y<0)uv.y=1.-uv.y;
      #endif
      float2 p=float2(uv.x*_Pose.w,uv.y);
      float t=_Eclat.x;
      float2 q=(p-_Pose.xy)/_Pose.z;
      // Un lavis bleu nuit sur la gauche, transparent au-dessus des voiles.
      float encre=1.-smoothstep(.08,.835,uv.x-.06*uv.y);
      if(_Pose.w<1.13)encre=1.-smoothstep(.28,.89,length(q));
      float cadre=dot(uv-.5,uv-.5);
      float voile=saturate(encre*.92+cadre*.58);
      float3 bleu=lerp(float3(.013,.053,.10),float3(.055,.184,.237),saturate(uv.y*.83+.35*uv.x));
      #ifndef UNITY_COLORSPACE_GAMMA
         bleu=GammaToLinearSpace(bleu);
         voile=1.-pow(1.-voile,2.);
      #endif
      float3 c=lerp(scene,bleu,voile);
      float2 local=q/(1.+.042*(1.-_Eclat.y))+.5;
      float bouton=1.-smoothstep(.183,.207,local.y);
      float2 pos=local-float2(.5,.099);
      local-=pos*bouton*(.026*_Eclat.z+.005*sin(t*2.3));
      float4 logo=tex2D(_Gravure,local);
      float lueur=1.-smoothstep(.002,.078,abs(local.x-.21*local.y-frac(t*.129+.19)*1.96+.5));
      logo.rgb+=float3(.26,.22,.14)*lueur*(1.-bouton);
      logo.rgb+=float3(.067,.147,.131)*bouton*(_Eclat.z+.14+.12*sin(t*2.3));
      c=lerp(c,logo.rgb,logo.a);
      return float4(lerp(scene,c,_Eclat.y),1);
   }
   ENDCG
  }
 }
}
