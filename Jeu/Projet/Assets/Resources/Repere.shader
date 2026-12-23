Shader "Port/Repere" {
 Properties { _Signal ("Temps, visibilité, altitude",Vector)=(0,1,.2,0) }
 SubShader {
  Tags { "Queue"="Transparent+40" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
  Pass {
   Cull Off ZWrite Off ZTest LEqual
   Blend One OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   float4 _Signal;
   struct Donnee {float4 vertex:POSITION; float2 uv:TEXCOORD0;};
   struct Image {float4 pos:SV_POSITION;float3 plan:TEXCOORD0;};
   Image vert(Donnee v){
       Image o;
       float3 p=v.vertex.xyz;
       if(v.uv.x>.5){
           float3 centre=UnityObjectToViewPos(float3(0,_Signal.z,0));
           centre.xy+=p.xy*length(unity_ObjectToWorld._m00_m10_m20);
           o.pos=mul(UNITY_MATRIX_P,float4(centre,1));
           o.plan=float3(p.xy,1.);
       }else{
           o.pos=UnityObjectToClipPos(v.vertex);
           o.plan=float3(p.xz,0.);
       }
       return o;
   }
   float trait(float d,float largeur,float aa){
       return 1.-smoothstep(max(0.,largeur-aa*.55),largeur+aa*.64,abs(d));
   }
   float4 frag(Image i):SV_Target{
       float t=_Signal.x, pulse=.5+.5*cos(5.1*t), appel=exp(-5.8*t);
       float2 p=i.plan.xy;
       float r=length(p),aa=max(.0006,.75*length(fwidth(p)));
       float3 orFin=float3(1.,.721,.282),aube=float3(1.,.924,.68);
       float3 lagon=float3(.08,.94,.884),clair=float3(.78,1.,.96);
       float3 rgb=0;
       float opacite=0;
       if(i.plan.z<.5){
           // Le bord sombre reste lisible sur les pavés au soleil.
           float rayon=.182+.011*pulse;
           float arc=trait(r-rayon,.0044,aa);
           float bague=trait(r-rayon-.024,.0027,aa);
           float2 axes=abs(p);
           float pointes=max(axes.x,axes.y),e=min(axes.x,axes.y);
           float losange=abs(pointes-rayon-.023)+e*2.05;
           float nord=1.-smoothstep(.042-aa,.042+aa,losange);
           float lacet=trait(r-rayon,.016,aa)*.57+.16*(1.-smoothstep(.16,.218,r));
           float onde=1.-exp(-7.*t);
           float disque=trait(r-.054-.36*onde,.008,aa)*(1.-onde*onde);
           float halo=exp(-r*r*48.)*(.3+.21*pulse+.8*appel)+.29*exp(-abs(r-rayon)*52.);
           float trace=max(arc,max(nord,bague*.81));
           rgb=float3(.022,.13,.163)*lacet+lagon*(halo+.39*disque);
           rgb=lerp(rgb,lerp(lagon,aube,max(nord,bague))+.1,trace)+clair*disque*.84;
           opacite=saturate(.22*halo+max(lacet,trace)+.46*disque);
       }else{
           // Facettes internes et filet d'or en forme de rose des vents.
           float d=abs(p.x)+abs(p.y)*.596;
           float forme=1.-smoothstep(.062-aa,.062+aa,d);
           float contour=trait(d-.056,.005,aa);
           float corps=1.-smoothstep(.045-aa,.045+aa,d);
           float facette=saturate(.67+.19*sign(p.y)+.13*sign(p.x)*sign(p.y)+.12*p.y/.12);
           float lueur=exp(-r*r*85.)*(.56+.19*pulse+.75*appel);
           rgb=lagon*lueur;
           rgb=lerp(rgb,float3(.019,.185,.22),forme);
           rgb=lerp(rgb,lerp(float3(.009,.15,.38),lagon,facette),corps);
           rgb=lerp(rgb,lerp(orFin,aube,saturate(.65+p.y*7.)),contour);
           float2 etoile=abs(p);
           float e=etoile.x*etoile.y*4400.+length(etoile*float2(34.,22.));
           float braise=1.-smoothstep(.82,1.13+26.*aa,e);
           rgb+=clair*(braise+.72*exp(-r*r*1195.));
           float feu=exp(-abs(p.y-.026)*182.-abs(p.x)*23.)*(pulse*.37+1.96*appel);
           rgb+=aube*feu;
           opacite=max(forme,.31*lueur);
           [unroll] for(int k=0;k<6;k++){
               float h=frac(.44*t+.166667*k);
               float2 q=p-float2((k%2==0?1.:-1.)*(.092+.06*sin(4*h+float(k))+.04*appel),h*.37-.165);
               float scintille=sin(3.141593*h);
               float a=abs(q.x)+.62*abs(q.y);
               float poussiere=trait(a,.005*scintille,aa)*scintille;
               rgb+=aube*(poussiere+.23*scintille*exp(-a*96.));
               opacite=max(opacite,poussiere);
           }
       }
       return float4(rgb,saturate(opacite))*_Signal.y;
   }
   ENDCG
  }
 }
 Fallback Off
}
