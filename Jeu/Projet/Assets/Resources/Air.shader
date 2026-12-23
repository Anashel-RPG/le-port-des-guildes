Shader "Port/Air" {
 SubShader { Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Pluie,_Soir;float4 _Astre;
 struct O {float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
 O vert(appdata_base v){O o;o.pos=UnityObjectToClipPos(v.vertex);o.ray=v.vertex.xyz;return o;}
 float pointAir(float2 p){
  float3 t=frac(float3(p.xyx)*float3(.1043,.1031,.0973));
  t+=dot(t,t.yxz+31.14);return frac((t.x+t.y)*t.z);
 }
 float mousse(float2 p){
  float2 i=floor(p),u=frac(p);u=u*u*(3.-2.*u);
  return lerp(lerp(pointAir(i),pointAir(i+float2(1,0)),u.x),lerp(pointAir(i+float2(0,1)),pointAir(i+1),u.x),u.y);
 }
 float nuage(float2 u){
  float2x2 rot=float2x2(1.61,1.24,-1.24,1.61);
  float w=.53*mousse(u);u=mul(rot,u);
  w+=.26*mousse(u);u=mul(rot,u);
  w+=.134*mousse(u);u=mul(rot,u);
  return w+.066*mousse(u)+.034*mousse(mul(rot,u));
 }
 // Les cumulus sont plus hauts au-dessus des reliefs. Deux projections
 // cylindriques se recouvrent à l'horizon, sans couture dans le panorama.
 float banc(float2 q){
    float hauteur=q.y;
    float2 p=float2(q.x*6.8,hauteur*6.45);
    float petites=nuage(p*3.76+float2(0,1.1));
    p+=float2(.177,.146)*(petites-.5);
    float forme=nuage(p)+.189*(petites-.5);
    return forme-.868*abs(hauteur-.183)-1.3*max(0.,.114-hauteur);
 }
 float4 frag(O i):SV_Target {
 float3 v=normalize(i.ray);float y=saturate(v.y*1.45);
 float3 c=lerp(float3(.78,.93,1),float3(.013,.42,.886),pow(y,.41));
 c=lerp(c,lerp(float3(1,.78,.47),float3(.32,.36,.69),y),_Soir);
 c=lerp(c,lerp(float3(.63,.76,.86),float3(.20,.32,.48),y),_Pluie);
 float2 u=v.xz/(.17+max(.01,v.y))*2.51+float2(_Time.y*.016,18.5);
 float a=nuage(u);
 float densite=smoothstep(.521,.564,a)*smoothstep(.0,.092,v.y);
 float bord=saturate(.38+(a-nuage(u+float2(.08,-.21)))*3.3);
 float3 blanc=lerp(float3(.612,.763,.98),float3(1,.99,.96),smoothstep(.12,.69,bord));
 blanc+=float3(.13,.112,.068)*(1.-smoothstep(.537,.588,a))*bord;
 c=lerp(c,blanc*lerp(float3(1,1,1),float3(1,.697,.50),_Soir),densite*(1-.8*_Pluie));
 if(v.y>.009&&v.y<.74&&_Pluie<.96){
    float2 direction=normalize(v.xz);
    float2 meridien=float2(dot(direction,float2(.906,.423)),v.y);
    float2 levant=float2(dot(direction,float2(-.423,.906)),v.y);
    float vent=_Time.y*.00184;
    float melange=smoothstep(.39,.91,abs(meridien.x));
    float champ=lerp(banc(meridien+float2(vent+2.28,0)),
                     banc(levant+float2(vent+4.92,0)),melange);
    float ligne=smoothstep(.532,.564,champ)*smoothstep(.024,.121,v.y);
    float coton=saturate(.65-(champ-.54)*1.56+.37*(bord-.54)+.568*(v.y-.22));
    float3 relief=lerp(float3(.544,.701,.972),float3(1.149,1.123,1.05),coton);
    relief+=.068*(1.-smoothstep(.533,.581,champ));
    c=lerp(c,relief*lerp(float3(1,1,1),float3(.983,.723,.58),_Soir),ligne*(1.-smoothstep(.0,.96,_Pluie))*(1.-smoothstep(.55,.74,v.y)));
 }
 float k=saturate(dot(v,_Astre.xyz));c+=(1-_Pluie)*(pow(k,48)*.4+pow(k,900)*1.3+smoothstep(.998,.999,k))*float3(1,.87,.6);
 return float4(c,1);
 }
 ENDCG
 }}
}
