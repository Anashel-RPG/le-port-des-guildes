Shader "Port/Pigment" {
 Properties {
 _Gonfle ("Vent dans la toile",Float)=0
 _Bois ("Bois et pierre", 2D) = "white" {}
 _Paves ("Calcaire", 2D) = "white" {}
 _Relief ("Relief", 2D) = "bump" {}
 _Teinte ("Teinture", Color) = (0.77,0.06,0.13,1) }
 SubShader {
 Tags {"RenderType"="Opaque" "Queue"="Geometry"}
 Cull Off
 CGINCLUDE
 #include "UnityCG.cginc"
 float _Gonfle;
 float3 courseDuVent(float3 v){
   if(_Gonfle<.5)return v;
   float t=_Time.y*2.31+unity_ObjectToWorld._m03*.39;
   float poids=saturate(-v.y*.88);
   float vague=sin(v.x*3.5+v.y*3.14+t)+.39*sin(v.x*6.2-v.y*2.-t*1.65);
   v.z+=poids*(.067*vague-.074*sin(t*.63-v.y));
   v.x+=poids*.042*sin(v.y*2.45+t);
   v.y+=poids*.038*vague;
   return v;
 }
 ENDCG
 Pass {
  Tags { "LightMode"="ForwardBase" }
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_fwdbase
  #pragma target 3.0
  #include "UnityCG.cginc"
  #include "Lighting.cginc"
  #include "AutoLight.cginc"
  #include "../Tissage.cginc"
  #include "../Gouache.cginc"
  float4 _Teinte;
  sampler2D _Bois;
  sampler2D _Paves, _Relief;
  float _Pluie, _Soir;
  struct VI {float4 vertex:POSITION;float3 normal:NORMAL; float4 color:COLOR;float2 uv:TEXCOORD0;};
  struct VO {float4 pos:SV_POSITION;float3 p:TEXCOORD0; float3 n:TEXCOORD1;float3 base:COLOR0;float2 uv:TEXCOORD2; float3 local:TEXCOORD3;SHADOW_COORDS(4)};
  VO vert (VI v){
   float3 local=v.vertex.xyz;
   v.vertex.xyz=courseDuVent(local);
   VO o; o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.pos=UnityObjectToClipPos(v.vertex);
   o.n=UnityObjectToWorldNormal(v.normal);o.base=v.color.rgb;o.uv=v.uv;o.local=local;
   TRANSFER_SHADOW(o)
   return o;
  }
  float hashP(float2 a){float3 p=frac(float3(a.xyx)*float3(.1031,.1030,.0973));p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
  float noiseP(float2 p){
   float2 f=frac(p),q=floor(p);f=f*f*(3-2*f);
   return lerp(lerp(hashP(q),hashP(q+float2(1,0)),f.x),lerp(hashP(q+float2(0,1)),hashP(q+1),f.x),f.y);
  }
  #include "../Echoppe.cginc"
  #include "../Fenestrage.cginc"
  #include "../Reliefs.cginc"
  float4 frag(VO i):SV_Target {
   float3 N=normalize(i.n),V=normalize(_WorldSpaceCameraPos-i.p),L=normalize(_WorldSpaceLightPos0.xyz);
   float s=SHADOW_ATTENUATION(i);
   float t=round(i.uv.x);
   float3 b=i.base;
   if(t>10.5 && t<11.5)b*=_Teinte.rgb;
   // Au-delà du parcours, la texture de Blender sert de niveau de détail éloigné.
   if(t==12){
    float2 coords=i.p.xz*.25;
    b=tex2D(_Paves,coords).rgb*float3(.886,.904,.939);
    float3 g=tex2D(_Relief,coords).rgb*2-1;
    N=normalize(float3(g.x*.85,max(.18,g.z),g.y*.85));
   }
   float3 at=i.local;
   float2 uv=abs(N.y)>.62?at.xz:(abs(N.x)>.65?at.zy:at.xy);
   float macro=noiseP(uv*3.7+at.y*.13);
   float grain=noiseP(uv*60);
   float paint=1+.1*(macro-.5)+.047*(grain-.5);
   if(t>.5 && t<1.5){
    float2 q=uv*float2(2.8,57); q.y+=1.75*noiseP(uv*2.4)+.28*sin(uv.x*9);
    paint+=.22*(noiseP(q)-.55)+.08*(noiseP(q*2.64)-.5);
   }
   if(t>1.5 && t<2.5){
    paint+=.12*(noiseP(uv*14)-.5)+.084*(noiseP(uv*34)-.5);
    if(i.p.y<.51&&abs(N.y)<.8){
     b*=lerp(float3(.49,.64,.68),float3(1,1,1),smoothstep(-.69,.18,i.p.y+.17*macro));
     b*=.75+.37*noiseP(uv*7.6);
    }
   }
   if(t>3.5 && t<4.5 || (t>10.5 && t<11.5))paint+=.035*sin(uv.x*58+.65*sin(uv.y*8));
   if(t>5.5 && t<6.5)paint+=.08*(grain-.5);
   if(t==14 || t==15){
     float2 cell=(t==14)?float2(0,0):float2(.5,0);
     float2 q=abs(1-2*frac(uv*float2(.177,.325)+float2(.23,.417)));
     float3 pat=tex2D(_Bois,cell+.022+.456*q).rgb;
     float eclat=dot(pat,float3(.27,.62,.11));
     float niveau=(t==14?.786:.433);
     b*=clamp(.94+(eclat-niveau)*.85,.51,1.27);
     b=lerp(b,pat,t==14?.12:.31);
     float3 glaise=t==14?enduit(uv+.127*macro):terreCuite(uv);
     b*=1.+(lumiereMatiere(glaise)-(t==14?.85:.502))*.91;
     if(t==15)b=lerp(b,glaise,.31);
     b*=.88+.22*noiseP(uv*2.41);
     if(t==14){
        float assise=1-smoothstep(-.08,.83,i.p.y-.26*macro);
        b*=1.-.34*assise;
        b*=1.-.081*smoothstep(.51,.73,noiseP(uv*float2(7.,.8)));
     }
   }
   if(t==2){
     if(i.p.x>4.5&&i.p.x<6.46&&i.p.y<.29&&i.p.z<15.){
        float2 clapot=float2(i.p.z,i.p.y*1.71+i.p.x*.4);
        float chaux=noiseP(clapot*4.83+macro)*.57+noiseP(clapot*28.7)*.25+.18*grain;
        float hauteur=i.p.y+.191*(chaux-.48);
        float sel=1.-smoothstep(-.91,-.24,hauteur);
        float algue=smoothstep(.43,.739,chaux+.128*sel)*(1.-smoothstep(-.25,.13,hauteur));
        b*=lerp(float3(1,1,1),float3(.49,.726,.77),sel);
        b=lerp(b,float3(.284,.349,.143)*(.56+chaux),.87*algue);
        b+=float3(.139,.14,.098)*smoothstep(.72,.736,chaux)*sel;
     }
   }
   if(t==1 || t==2 || t==4){
     float bois=t==1;
     float2 rep=bois?float2(.58,1.14):float2(.42,.50);
     float2 cell=bois?float2(0,.5):float2(.5,.5);
     float2 uvBois=uv;
     if(bois && abs(N.y)<.63){
        float h=abs(N.x)>.65?at.z:at.x;
        float bande=floor((h+.17)*6.45);
        float randBois=hashP(float2(bande,3));
        if(i.p.y<1.05&&i.p.x< -3.4&&i.p.z>1.4||abs(N.y)<.25&&i.p.y>1.27&&i.p.z<11.9)
          uvBois=float2(at.y*1.21+randBois,h*1.69+randBois);
     }
     if(bois&&abs(N.y)>.68)uvBois=uv*1.46;
     float2 q=abs(1-2*frac(.5*uvBois*rep+float2(.25,.468)));
     float3 pat=tex2D(_Bois,cell+.022+.456*q).rgb;
     float lum=dot(pat,float3(.22,.70,.08));
     if(bois){
       float3 veine=pat*lerp(float3(.69,.59,.64),float3(1.27,1.24,1.27),i.base.r);
       b=lerp(b,veine,.44);
       float marine=smoothstep(4.09,4.78,i.p.x);
       float2 fibre=uvBois+float2(.233,.187)*macro;
       float3 brut=chene(fibre);
       float3 brutMer=pieu(fibre);
       float ecorce=lerp(lumiereMatiere(brut)-.434,lumiereMatiere(brutMer)-.26,marine);
       b*=.899+.21*lum+1.055*ecorce;
       b=lerp(b,brut*(.63+.42*i.base.r),.183*(1-marine));
       if(i.p.x>4.5 && i.p.y<1.29)
         b=lerp(b,brutMer*.74,.69*(1.-smoothstep(-.43,.39,i.p.y)));
     }else{
       if(t==2){
          float3 taille=ciseau(uv+.041*macro);
          b*=.54+.582*lum+.83*(lumiereMatiere(taille)-.753);
          b+=.22*(taille-float3(.81,.74,.671));
       }
       if(t==4)b*=.914+.171*lum+.685*(lumiereMatiere(lin(uv))-.756);
     }
   }
   if(t==2 && abs(i.p.y+.04)<.0015 && i.p.x> -5.16&&i.p.x<4.61 && abs(i.p.z)<11.94){
        float2 p=i.p.xz;
        float sel=noiseP(p*13.8+noiseP(p*5.1));
        b=lerp(float3(.384,.303,.238),float3(.669,.534,.384),sel)*(.75+.34*noiseP(p*54)+.18*noiseP(p*182));
        b=lerp(b,float3(.335,.356,.083),smoothstep(.6,.83,noiseP(p*6.1)+.28*(sel-.5)));
        b*=1.-.32*_Pluie;
   }
   // Les accents dépendent des UV locaux du vêtement, même pendant la foulée.
   float cuir=t==5,cheveux=t==8;
   float2 localUV=float2(at.x+at.z*.478,at.y-.27*at.z);
   float sillon=noiseP(localUV*float2(108,19));
   if(cuir){
     paint*=.977+.18*(noiseP(localUV*87.)-.44)+.16*(noiseP(localUV*21.)-.51);
     float3 flanc=basane(localUV);
     paint*=1.+1.097*(lumiereMatiere(flanc)-.295);
     b*=float3(1.074,1.047,1.046);
   }
   if(cheveux){
     float2 m=localUV*float2(172,13);
     m.x+=1.9*sin(m.y*.94)+noiseP(m*.21);
     paint*=.97+.42*(noiseP(m)-.48)+.21*(sillon-.5);
   }
   if(t==11 || t==4){
     float fil=sin(at.x*877.+sin(at.z*98.))*sin(at.y*786.);
     paint*=.971+.036*fil*saturate(1.-154.*fwidth(at.y))+.063*(sillon-.5);
     if(t==11)paint*=1.+.064*noiseP(localUV*54.)+.782*(lumiereMatiere(lin(localUV))-.766);
   }
   float gold=(t>2.5 && t<3.5);
   float skin=(t>6.5 && t<7.5);
   float leaf=(t>5.5 && t<6.5);
   float glows=(t>8.5 && t<9.5);
   float n=dot(N,L);
   float diff=saturate((n+.19)/1.15);
   diff=lerp(diff,smoothstep(-.08,.22,n)*.45+diff*.55,.42);
   float3 ambient=lerp(float3(.34,.289,.39),float3(.65,.74,.925),saturate(.48+.52*N.y));
   ambient=lerp(ambient,float3(.89,.66,.51),.18*saturate(-N.y));
   float3 sun=lerp(float3(1,.873,.695),float3(1,.59,.31),_Soir);
   float3 col=b*paint*(ambient*(.89+skin*.06)+sun*(.675+.14*skin)*diff*s*(1-_Pluie*.86));
   if(_Gonfle>.5){
      float contre=pow(saturate(dot(-L,N)),1.36);
      float plis=sin(at.x*9.+at.y*1.71+.525*sin(_Time.y+at.y*2.))*.067;
      col+=b*float3(.277,.15,.17)*(1.+contre)*(.73+.2*macro)*(1.-.74*_Pluie);
      col*=1.+plis-.16*smoothstep(.18,.55,at.y+.55);
   }
   float fres=pow(1-saturate(dot(N,V)),3.5);
   float shine=pow(saturate(dot(normalize(L+V),N)),gold?29:43);
   float k=gold?.84:skin?.062:leaf?.11:.042;
   if(cuir)k=.132;
   if(t<2.5||t==12||t==15)k+=.36*_Pluie;
   if(cheveux){
      float reflet=pow(saturate(dot(N,normalize(L+V))),9);
      col+=float3(.224,.127,.087)*(.46+.66*sillon)*reflet*s;
      col+=float3(.114,.062,.039)*pow(1-saturate(dot(N,V)),2.)*saturate(N.y+.46);
   }
   if(gold){
      col+=sun*.19*pow(saturate(dot(N,normalize(L+V))),6.)*s;
      float3 patine=laiton(localUV);
      col*=.923+.156*grain+.697*(lumiereMatiere(patine)-.464);
   }
   if(skin)col+=float3(.081,.024,.014)*(1.-diff)*saturate(.27+N.y);
   if(leaf)col+=float3(.065,.093,.018)*saturate(dot(-N,L))*s;
   col+=sun*k*shine*s+fres*(gold?.43:.09)*lerp(float3(.53,.63,.86),sun,saturate(n+.76));
   col+=fres*pow(saturate(dot(-V,L)+.4),4)*sun*.28*(1-_Pluie);
   col*=i.uv.y;
   if((t>=17&&t<=28)||(i.p.x< -4.45&&i.p.y<3.05&&(t==1||t==3)))
      col=halle(col,t,i.p,i.base,N,V,s,i.uv.y);
   float d=distance(_WorldSpaceCameraPos,i.p);
   if((t>=29&&t<=33)||(t==6&&((i.p.x< -3.79&&i.p.y>2.7)||i.p.y<.38||i.p.z>15.)))
      col=matiereHaute(col,i.base,t,i.p,N,V,s,d,i.uv.y);
   if(t==34)col=toitPeint(col,i.base,i.p,N,V,i.uv.y,s,d);
   if(t==39){
      float3 vert=i.base*float3(.93,1.,.969);
      col=vert*(float3(.572,.609,.728)+sun*(.47*diff+.068)*s*(1.-_Pluie*.69));
      col*=.91+.147*noiseP(i.p.xz*83.+i.p.y*23.1);
   }
   if((t>=35&&t<=38)||t==40)col=remparts(col,i.base,i.p,N,V,t,d,s);
   col=glacisSurface(col,i.local,normalize(mul(N,(float3x3)unity_ObjectToWorld)),t,d);
   col=lerp(col,col*float3(.63,.78,.91)+float3(.025,.02,.04),_Pluie);
   col=lerp(col,col*float3(1,.85,.85)+float3(.033,.01,.02),_Soir);
   if(t==1 || t==2 || t==14 || t==15){
     float hauteur=max(0.,i.p.y);
     float pied=1.-smoothstep(.0,.43,hauteur);
     col*=1.-.24*pied;
   }
   float vitrail=noiseP(at.xy*float2(6.31,3.88)+at.z*.52);
   float3 ambre=lerp(float3(.846,.421,.143),float3(1.,.964,.673),saturate(.43*macro+.75*vitrail));
   col=lerp(col,b*1.24*ambre,glows);
   float fog=saturate((d-3)*(.007+_Pluie*.011));
   if(t==35||t==36||t==37||t==40||(i.p.z>21.&&t==6))fog*=.647+.353*_Pluie;
   float3 haze=lerp(float3(.60,.76,.97),float3(.99,.76,.54),_Soir);
   haze=lerp(haze,float3(.50,.66,.77),_Pluie);
   float3 c=lerp(col,haze,1-pow(1-fog,1.24));
   c+=(c-dot(c,float3(.28,.57,.15)))*.075;
   return float4(c,1);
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
  v2f vert(appdata_base v){v2f o; v.vertex.xyz=courseDuVent(v.vertex.xyz); TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) return o;}
  float4 frag(v2f i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
  ENDCG
 }
 }
}
