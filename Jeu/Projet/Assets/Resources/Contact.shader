Shader "Port/Contact" {
 Properties { _MainTex("Vue",2D)="white"{} }
 SubShader {
  Cull Off ZWrite Off ZTest Always
  CGINCLUDE
  #include "UnityCG.cginc"
  sampler2D _MainTex,_Proximite;
  float4 _MainTex_TexelSize,_Cone,_Loupe;
  float _Portrait;
  float4 _ZoneMaelle;
  UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
  float profondeur(float2 uv){
    return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));
  }
  float3 pt(float2 u){
    return float3((u-.5)*_Cone.xy,1.)*profondeur(u);
  }
  // Choisir la dérivée qui reste sur la même face au bord d'une silhouette.
  float3 direction(float3 p,float2 u,float2 d){
    float3 a=pt(u+d)-p, b=p-pt(u-d);
    return abs(a.z)<abs(b.z)?a:b;
  }
  float2 obscur(v2f_img i):SV_Target {
    float2 u=i.uv;
    float3 p=pt(u);
    if(p.z>27.)return float2(0,p.z);
    float3 a=direction(p,u,float2(_Cone.z,0));
    float3 b=direction(p,u,float2(0,_Cone.w));
    float3 nn=cross(b,a);
    float3 n=nn*rsqrt(max(1.e-18,dot(nn,nn)));
    float empreinte=max(p.z*_Cone.y*_Cone.w,.00016);
    float rayon=clamp(.168/empreinte,5.,49.);
    float angle=6.283185*frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711056,.00583715))));
    float2 rayonUV=float2(cos(angle),sin(angle));
    float ao=0.;
    [unroll] for(int k=0;k<16;k++){
        float t=(k+.64)/16.;
        float2 delta=round(rayonUV*(1.36+rayon*t*t))*_Cone.zw;
        float3 v=pt(u+delta)-p;
        float d2=dot(v,v);
        float directionnel=saturate((dot(n,v)-.31*empreinte)*rsqrt(max(1.e-9,d2))-.061);
        // Les silhouettes éloignées ne doivent pas ombrer les surfaces du premier plan.
        float attenuation=1./(1.+d2*(46.+430.*(1.-t)*(1.-t)));
        ao+=directionnel*attenuation;
        rayonUV=float2(-.7373689*rayonUV.x-.6754903*rayonUV.y,.6754903*rayonUV.x-.7373689*rayonUV.y);
    }
    float3 ecart=(p-_ZoneMaelle.xyz)/float3(.145,.141,.139);
    float visage=(1.-smoothstep(.71,1.22,length(ecart)))*_ZoneMaelle.w;
    ao*=.229*(1.-smoothstep(12.,27.,p.z))*(1.-.776*visage);
    return float2(min(.82,ao),p.z);
  }
  float2 uvZ(float2 u){
    #if UNITY_UV_STARTS_AT_TOP
       if(_MainTex_TexelSize.y<0)u.y=1.-u.y;
    #endif
    return u;
  }
  float4 ombre(v2f_img i):SV_Target {
    float2 u=uvZ(i.uv);
    float2 centre=tex2D(_Proximite,u).rg;
    float biais=.0028+centre.y*(.00175+_Cone.y*_Cone.w*1.7);
    float somme=0.,poids=0.;
    [unroll] for(int k=-1;k<=1;k++)[unroll] for(int j=-1;j<=1;j++){
        float2 m=tex2D(_Proximite,u+float2(k,j)*_Cone.zw).rg;
        float diff=(centre.y-m.y)/biais;
        float f=(1.-.21*(k*k+j*j))/(1.+diff*diff);
        somme+=m.x*f;poids+=f;
    }
    float occlusion=min(.61,somme/max(poids,.001));
    float4 c=tex2D(_MainTex,i.uv);
    c.rgb*=1.-float3(.805,.883,.765)*occlusion;
    return c;
  }
  float4 objectif(v2f_img i):SV_Target {
    float2 u=i.uv;
    float z=tex2D(_Proximite,uvZ(u)).g;
    float defaut=_Loupe.x/max(.174,z)-1.;
    float rayon=min(5.3,7.38*max(0.,defaut-.716)+.61*max(0.,-defaut-.26))*_Loupe.y;
    if(_Portrait>.5){
        // L'arrière-plan se défait progressivement au-delà des épaules.
        // À cette passe la couleur a déjà été résolue dans la texture intermédiaire.
        z=profondeur(uvZ(u));
        float eloigne=1.-_Loupe.x/max(_Loupe.x,z);
        rayon=2.79*smoothstep(.233,.818,eloigne)*_Loupe.y;
    }
    float4 c=tex2D(_MainTex,u);
    UNITY_BRANCH if(rayon<.279)return c;
    float2 pas=float2(1,0);
    float poids=1.;
    [unroll] for(int j=0;j<16;j++){
        float2 voisin=u+pas*(rayon/810.)*float2(_Loupe.z/_Loupe.w,1.)*sqrt((j+.77)/16.);
        float zv=tex2D(_Proximite,uvZ(voisin)).g;
        float w=1.-.91*smoothstep(.052,.28,abs(z-zv));
        if(_Portrait>.5){
            // Une voile et son mât lointains appartiennent au même flou.
            // Empêcher les cheveux, les bras et les galons de déborder dans le décor.
            w=smoothstep(.18,.4,1.-_Loupe.x/max(_Loupe.x,zv));
        }
        c+=tex2D(_MainTex,voisin)*w;
        poids+=w;
        pas=float2(-.7373689*pas.x-.6754903*pas.y,.6754903*pas.x-.7373689*pas.y);
    }
    return c/poids;
  }
  ENDCG
  Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert_img
   #pragma fragment obscur
   ENDCG
  }
  Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert_img
   #pragma fragment ombre
   ENDCG
  }
  Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert_img
   #pragma fragment objectif
   ENDCG
  }
 }
 Fallback Off
}
