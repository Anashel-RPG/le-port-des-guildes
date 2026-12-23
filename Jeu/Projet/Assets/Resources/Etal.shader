Shader "Port/Primeurs" {
 Properties {
    _Finition("Couches de finition",Range(0,2))=2
    _Peinture("Vues orthographiques",2D)="white"{}
    _Matiere("Bois, calcaire, enduit et tuiles",2D)="white"{}
 }
 SubShader {
  Tags {"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  // Sur le FBX, le lin de l'enseigne est le seul tissu de cet étage.
  // Le drap indépendant crée lui-même son ombre.
  bool ancienDrap(float mat,float3 p){return abs(mat-4)<.1 && p.y>2.8 && abs(p.x+5.8)<.06;}
  ENDCG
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
   #include "../Tissage.cginc"
   #include "../Gouache.cginc"
   sampler2D _Peinture,_Matiere;
   float _Pluie,_Soir,_Finition;
   struct VI {
     float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;
     float2 uv:TEXCOORD0;float2 detail:TEXCOORD1;float2 materiau:TEXCOORD2;
   };
   struct VO {
     float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;
     float3 base:COLOR0;float2 uv:TEXCOORD2;float2 detail:TEXCOORD3;float2 grain:TEXCOORD4;
     SHADOW_COORDS(5)
   };
   VO vert(VI v){
     VO o;
     o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.pos=UnityObjectToClipPos(v.vertex);
     o.n=UnityObjectToWorldNormal(v.normal);o.base=v.color.rgb;
     o.uv=v.uv;o.detail=v.detail;o.grain=v.materiau;
     TRANSFER_SHADOW(o)
     if(ancienDrap(v.uv.x,o.p))o.pos=float4(0,0,0,1);
     return o;
   }
   float4 frag(VO i):SV_Target {
     float3 N=normalize(i.n),V=normalize(_WorldSpaceCameraPos-i.p);
     float3 L=normalize(_WorldSpaceLightPos0.xyz);
     float t=round(i.uv.x);
     float occ=saturate(i.uv.y);
     float bois=t==1||t==5||t==8;
     float pierre=t==2,platre=t==13,tuile=t==14,verre=t==9,metal=t==3,feuille=t==6;
     float2 cell=float2(pierre+tuile,bois+pierre)*.5;
     float2 rep=lerp(float2(.84,1.5),float2(.68,2.1),bois);
     float2 g=abs(1.-2.*frac(.5*i.grain*rep+float2(.25,.47)));
     float3 patine=tex2D(_Matiere,cell+.018+.464*g).rgb;
     float3 couleur=i.base;
     float3 surf=patine;
     if(bois)surf*=lerp(float3(.47,.45,.52),float3(1.17,1.07,1.14),saturate(i.base.r));
     if(pierre||tuile)surf*=.81+i.base.r*.25;
     float3 b=lerp(couleur,surf,.74*saturate(bois+pierre+tuile+platre)*saturate(_Finition));
     float3 photo=tex2D(_Peinture,i.detail).rgb;
     float valid=step(.02,i.detail.x);
     // Les projections s'arrêtent sur les faces qui passent le test de visibilité dans Blender.
     float paint=valid*(t==4?.84:pierre?.74:bois?.64:.78);
     b=lerp(b,photo,paint*saturate(_Finition-1.));
     if(_Finition>.5){
       if(bois)b*=1.+.877*(lumiereMatiere(chene(i.grain))-.433);
       if(pierre)b*=1.+.916*(lumiereMatiere(ciseau(i.grain))-.755);
       if(tuile){
           // Chaque tuile du FBX garde son ton de cuisson et l'ombre de son recouvrement.
           // Les coordonnées suivent le rampant de 344 mm de recul pour 189 mm de montée.
           float rampant=dot(float2(-5.599-i.p.x,i.p.y-5.462),float2(.87645,.48150));
           float2 pos=float2(-i.p.z/.9,rampant);
           float2 calepin=pos/float2(.275,.3925);
           float rang=floor(calepin.y+.55);
           float joint=(pos.x+2.335+.066*fmod(abs(rang),2.))/.275;
           float numero=floor(joint+.5);
           float teinte=frac(sin(dot(float2(numero,rang),float2(13.181,72.809)))*347.623);
           float2 bord=frac(float2(joint+.5,calepin.y+.55));
           float queue=smoothstep(.567,.99,bord.y);
           float nez=1.-smoothstep(.017,.132,bord.y);
           float relief=smoothstep(.0,.114,min(bord.x,1.-bord.x));
           float3 pate=lerp(float3(.695,.244,.122),float3(1.,.533,.194),teinte);
           float3 glacure=terreCuite(pos*float2(1.76,1.23));
           float3 terre=lerp(pate,glacure,.24);
           terre*=.92+.12*relief-.30*queue+.126*nez;
           terre*=.79+.208*saturate(N.y*1.81);
           terre+=float3(.104,.074,.036)*smoothstep(.701,.83,lumiereMatiere(glacure));
           b=lerp(b,terre,.78);
       }
       if(platre)b*=1.+.92*(lumiereMatiere(enduit(i.grain))-.854);
       if(t==4)b*=.974+.66*(lumiereMatiere(lin(i.grain))-.766);
     }
     float sunVis=SHADOW_ATTENUATION(i);
     float diffuse=saturate(dot(N,L)*.85+.15);
     float3 sun=lerp(float3(1,.87,.67),float3(1,.55,.295),_Soir);
     float3 ciel=lerp(float3(.62,.48,.45),float3(.85,.90,1.03),saturate(.51+.49*N.y));
     float3 ambiant=lerp(ciel,float3(.79,.69,.64),.16);
     float3 eclairage=ambiant*lerp(.74,1.,occ)+sun*sunVis*diffuse*.71*(1.-.82*_Pluie);
     float3 c=b*eclairage;
     float abri=(1.-smoothstep(.35,.75,i.p.z))*(1.-smoothstep(-6.36,-5.35,i.p.x))*(1.-smoothstep(1.95,2.55,i.p.y));
     c*=lerp(float3(1,1,1),float3(.64,.61,.71),abri);
     c+=float3(.022,.014,.008)*(1.-sunVis)*occ;
     c*=.56+.46*occ;
     if(t==10||feuille)c*=1.22;
     if(t==5)c*=.84;
     if(t==2)c*=1.06;
     float s=pow(saturate(dot(normalize(L+V),N)),metal?24.:46.);
     c+=s*sun*(metal?.69:feuille?.12:.063+.15*_Pluie)*sunVis;
     c+=pow(1.-saturate(dot(V,N)),3.)*sun*(metal?.17:.05);
     c=lerp(c,lerp(b*1.18,float3(1,.71,.25),.3),verre);
     if(verre&&_Finition>.5&&i.p.y>3.58){
         float2 vitre=float2(i.p.z,i.p.y);
         float reflet=1.-smoothstep(.023,.111,abs(frac(vitre.x*1.391-vitre.y*.59)-.274));
         float chaleur=saturate(.359+.61*i.base.g+.114*sin(9.7*vitre.y+3.76*vitre.x));
         c=lerp(float3(1.06,.392,.064),float3(1.197,.958,.412),chaleur);
         c+=float3(.171,.203,.17)*reflet*(1.-.65*_Pluie);
     }
     if(_Finition>.5)c=glacisSurface(c,i.p,N,bois?1.:platre?14.:tuile?15.:t,distance(i.p,_WorldSpaceCameraPos));
     c*=lerp(float3(1,1,1),float3(.71,.79,.91),_Pluie);
     c*=lerp(float3(1,1,1),float3(1.02,.84,.78),_Soir);
     float fog=saturate((distance(_WorldSpaceCameraPos,i.p)-3)*(.008+_Pluie*.013));
     c+=(c-dot(c,float3(.28,.58,.14)))*.093;
     return float4(lerp(c,lerp(float3(.6,.76,.97),float3(1,.74,.54),_Soir),fog),1);
   }
   ENDCG
  }
  Pass {
   Tags {"LightMode"="ShadowCaster"} ZWrite On ZTest LEqual
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   #include "UnityCG.cginc"
   struct v2f { V2F_SHADOW_CASTER; };
   v2f vert(appdata_base v){
     v2f o; TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
     if(ancienDrap(v.texcoord.x,mul(unity_ObjectToWorld,v.vertex).xyz))o.pos=float4(0,0,0,1);
     return o;
   }
   float4 frag(v2f i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
