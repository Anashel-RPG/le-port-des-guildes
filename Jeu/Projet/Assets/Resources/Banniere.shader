Shader "Port/Banniere" {
 SubShader {
 Tags {"RenderType"="Opaque" "Queue"="Geometry"}
 Cull Off
 CGINCLUDE
 #include "UnityCG.cginc"
 float _Vent,_Pluie,_Soir;
 float3 drap(float2 p){
    float u=p.x,v=-p.y;
    float t=_Vent+unity_ObjectToWorld._m23*1.86;
    float vent=sin(t-v*2.9+u*1.8)+.34*sin(1.72*t-v*4.3-u*3);
    float onde=.55*sin(17*u+v*1.6-.37*vent)+.41*sin(31*u-v*.95)+.18*sin(42*u+v*1.77);
    float a=smoothstep(.065,.32,v);
    // Sept brides pincent la soie. Les plis obliques se détendent sous le blason.
    float pince=sin(43.3323*u+v*3.7*sin(9.*u)+1.42);
    float biais=sin(21.*(u+.28*v)+1.7*sin(v*4.-.25*t));
    float arc=sqrt(u*u+.008);
    float nappes=sin(v*18.+arc*14.8+vent*.47+.9*sin(6.*u+.38*t));
    float tension=sin(v*13.+arc*20.5-.7*vent)*(.87-smoothstep(.31,.73,v)*.76);
    onde=.574*onde+.321*biais+(.19+.361*smoothstep(.89,1.42,v))*nappes+.676*tension+.72*pince*(1.-smoothstep(.03,.46,v));
    float z=a*(.053*onde+v*(.066+.023*_Pluie)*vent+.038*sin(v*6.6+u-t));
    float x=u+a*.01*v*v*sin(t*1.25-v*2.13);
    return float3(x,-v+a*(.016*v*vent*vent+.007*onde),z);
 }
 ENDCG
 Pass {
  Tags {"LightMode"="ForwardBase"}
  CGPROGRAM
  #pragma target 3.0
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_fwdbase
  #include "AutoLight.cginc"
  #include "../Tissage.cginc"
  #include "../Gouache.cginc"
  struct App {float4 vertex:POSITION;float3 normal:NORMAL;float2 mat:TEXCOORD0;float4 tint:COLOR;};
  struct Out {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 norm:TEXCOORD1;float3 world:TEXCOORD2;float4 cordon:TEXCOORD4;SHADOW_COORDS(3)};
  Out vert(App v){
    Out o; float2 p=v.vertex.xy;
    float3 du=drap(p+float2(.002,0))-drap(p-float2(.002,0));
    float3 dv=drap(p+float2(0,.002))-drap(p-float2(0,.002));
    o.cordon=float4(v.tint.rgb,1.-step(3.5,v.mat.x));
    v.vertex.xyz=drap(p)+float3(0.,0.,v.vertex.z);
    o.norm=UnityObjectToWorldNormal(normalize(lerp(cross(dv,du)*62500.,v.normal,o.cordon.a)));
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.uv=float2(p.x,-p.y);
    TRANSFER_SHADOW(o)
    return o;
  }
  float bord(float2 a,float2 b,float2 p){
    float2 d=b-a; return dot(p-a,float2(-d.y,d.x));
  }
  float motif(float2 a,float2 b,float2 c,float2 p){
    float3 d=float3(bord(a,b,p),bord(b,c,p),bord(c,a,p));
    return max(min(min(d.x,d.y),d.z),-max(max(d.x,d.y),d.z));
  }
  // Distance au contour extérieur ou au bord d'une ouverture pour les yeux.
  float filet(float2 a,float2 b,float2 p){
    float2 d=b-a;
    float2 ecart=p-a-d*saturate(dot(p-a,d)/dot(d,d));
    return dot(ecart,ecart);
  }
  // Coordonnées du renard de Forme.Ecusson dans l'espace du fil.
  float renard(float2 p,out float lisiere){
    float2 h=float2(0,.28), n=float2(0,-.55), f=float2(.23,.2),o=float2(.455,.53);
    float2 j=float2(.316,-.015),e=float2(.081,-.056),c=float2(.231,.039);
    float2 b=float2(.124,-.129),a=float2(.37,-.181);
    float2 menton=float2(.21,-.168);
    float tour=min(min(filet(h,f,p),filet(f,o,p)),min(filet(o,j,p),filet(j,a,p)));
    tour=min(tour,min(filet(a,b,p),min(filet(b,menton,p),filet(menton,n,p))));
    float oeil=min(filet(e,c,p),min(filet(c,b,p),filet(b,e,p)));
    lisiere=sqrt(min(tour,oeil));
    float r=max(motif(h,f,e,p),motif(h,e,n,p));
    r=max(r,max(motif(e,f,c,p),motif(o,j,f,p)));
    r=max(r,max(motif(j,c,f,p),motif(j,c,b,p)));
    r=max(r,max(motif(j,a,b,p),motif(b,n,e,p)));
    return step(0,max(r,motif(n,b,float2(.21,-.168),p)));
  }
  float chanvre(float2 q) {
    float2 x=floor(q),f=frac(q);
    f=f*f*(3.-2.*f);
    float4 v=frac(sin(dot(x,float2(19.34,37.47))+float4(0,19.34,37.47,56.81))*2871.19);
    return lerp(lerp(v.x,v.y,f.x),lerp(v.z,v.w,f.x),f.y);
  }
  float4 frag(Out i):SV_Target {
    float3 N=normalize(i.norm),V=normalize(_WorldSpaceCameraPos-i.world);
    N*=dot(N,V)<0?-1:1;
    float3 L=normalize(_WorldSpaceLightPos0.xyz);
    float u=abs(i.uv.x),v=i.uv.y;
    float bordure=min(.5-u,min(v*1.53,(1.725-.68*u-v)*.78));
    float2 uv=i.uv;
    float usure=.47*chanvre(uv*8.26)+.34*chanvre(uv*39.7)+.19*chanvre(uv*float2(226,87));
    float3 base=lerp(float3(.415,.065,.149),float3(.759,.142,.185),smoothstep(.02,.245,bordure));
    base+=float3(.112,.081,.062)*(usure-.49+smoothstep(.94,1.75,v)*.42);
    // Broder à proportions constantes, quelle que soit la coupe du drap.
    float largeur=length(mul((float3x3)unity_ObjectToWorld,float3(1,0,0)));
    float hauteur=length(mul((float3x3)unity_ObjectToWorld,float3(0,1,0)));
    float2 p=float2(1.04*u*largeur,.87*(.751-v)*hauteur)/(.79*min(largeur,hauteur));
    float pixel=max(.0001,max(fwidth(u),fwidth(v)));
    float visible=1.-smoothstep(.004,.012,pixel);
    float phase=abs(frac(v*5.95+.47)-.5);
    float losange=abs(u-.474)+.044*phase;
    float galon=1.-smoothstep(.046,.05,bordure);
    float ornement=max(galon,1.-smoothstep(.003,.006,abs(bordure-.066)));
    float lisere=1.-smoothstep(.001,.004,min(abs(bordure-.046),abs(bordure-.007)));
    float3 orFin=lerp(float3(.76,.39,.133),float3(1,.816,.45),
                      saturate(.16+.75*lisere+.19*usure));
    orFin+=float3(.275,.245,.137)*(1.-smoothstep(.015,.019,losange));
    orFin+=visible*.077*sin(629.*(uv.x+v*.56));
    float ourlet=(1.-smoothstep(.001,.004,abs(bordure-.084)))*visible;
    base+=float3(.362,.273,.125)*ourlet*step(.34,frac(44.*(v+u*.6)));
    base=lerp(base,orFin,ornement);
    float marge;
    float signe=renard(p,marge)*2.-1.;
    float couture=marge*signe;
    float masque=smoothstep(-.73*pixel,.73*pixel,couture);
    float surjet=1.-smoothstep(.002,.006,abs(couture-.009));
    float piqure=step(.31,frac(39.*p.x+53.*p.y));
    float3 ivoire=lerp(float3(.91,.723,.51),float3(1.,.895,.708),usure);
    ivoire+=.108*(1.-smoothstep(0.,.006,marge));
    ivoire-=surjet*visible*(.088+.23*piqure)*float3(.71,.95,1.);
    base*=1.-.34*(1.-smoothstep(.002,.019,marge));
    base=lerp(base,ivoire,masque);
    base=lerp(base,i.cordon.rgb,i.cordon.a);
    float fil=.051*sin(u*746)*sin(v*890)*saturate(1-160*fwidth(v));
    float soleil=saturate(dot(N,L)*.65+.35)*SHADOW_ATTENUATION(i);
    float3 couleur=base*(float3(.685,.658,.768)+float3(.538,.456,.316)*soleil*(1.-.76*_Pluie));
    couleur*=.97+.09*N.y+.081*N.x+fil+.158*(usure-.5);
    couleur*=1.+.264*(lumiereMatiere(lin(uv*float2(.812,.52)+.5))-.758);
    couleur*=.67+.33*smoothstep(.004,.122,v);
    couleur*=lerp(1,float3(1,.81,.74),_Soir*.65);
    couleur+=pow(saturate(dot(N,normalize(V+L))),18)*float3(.12,.072,.034)*saturate(ornement);
    float2 face=uv*float2(13.,7.)+float2(1.4*sin(v*6.),0.);
    float pli=sin(face.x+.31*face.y-.41*sin(_Vent-v*3.2));
    couleur*=1.+.129*pli+.07*N.x-.083*pow(saturate(-N.y),2.);
    couleur+=float3(.051,.019,.014)*pow(saturate(dot(N,V)),6.)*soleil;
    couleur*=float3(.904,.931,.949)*(1.-.066*masque*(1.-i.cordon.a));
    float distanceVue=distance(_WorldSpaceCameraPos,i.world);
    couleur=poser(couleur,empreinte(uv,uv.yx),0.,0.,.369*(1.-smoothstep(4.,16.,distanceVue)));
    float brume=saturate((distanceVue-3.0)*(.008+_Pluie*.013));
    return float4(lerp(couleur*(1-.22*_Pluie),lerp(float3(.61,.76,.97),float3(1,.71,.51),_Soir),brume),1);
  }
  ENDCG
 }
 Pass {
  Tags {"LightMode"="ShadowCaster"}
  CGPROGRAM
  #pragma multi_compile_shadowcaster
  #pragma vertex ombre
  #pragma fragment ombreFrag
  struct Ombre {V2F_SHADOW_CASTER;};
  Ombre ombre(appdata_base v){
    Ombre o;
    v.vertex.xyz=drap(v.vertex.xy)+float3(0.,0.,v.vertex.z);
    TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
    return o;
  }
  float4 ombreFrag(Ombre i):SV_Target {SHADOW_CASTER_FRAGMENT(i)}
  ENDCG
 }
 }
}

