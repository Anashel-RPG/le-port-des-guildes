Shader "Port/Grève" {
 Properties {
   _GrainCalcaire("Calcaire coquillier", 2D) = "white" {}
   _FailleCalcaire("Relief de la pierre", 2D) = "bump" {}
   _Reflet("Reflets de la rade",2D)="black" {}
   _Veine("Coupe du calcaire",2D)="white" {}
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Cull Off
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
   sampler2D _GrainCalcaire,_FailleCalcaire,_Reflet,_Veine;
   float _Pluie,_Soir,_Verre,_Temps,_EchelleReflet;
   float4 _Joueuse,_PiedG,_PiedD,_CaissePosee;
   struct VO {
     float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1;
     float4 screen:TEXCOORD2; float4 alb:COLOR0;
     SHADOW_COORDS(3)
     float3 coupe:TEXCOORD4;
   };
   VO vert(appdata_full v){
     VO o;
     o.coupe=float3(v.texcoord1.xy,frac(v.texcoord.x)*2.5);
     o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
     o.pos=UnityObjectToClipPos(v.vertex); o.screen=ComputeScreenPos(o.pos);
     o.n=UnityObjectToWorldNormal(v.normal); o.alb=float4(v.color.rgb,v.texcoord.y);
     TRANSFER_SHADOW(o)
     return o;
   }
   float graine(float2 x){
     float3 p=frac(float3(x.xyx)*float3(.104,.11369,.13787));
     p+=dot(p,p.yzx+19.19);return frac((p.x+p.y)*p.z);
   }
   float grain(float2 a){
     float2 p=floor(a),g=frac(a);g=g*g*(3-2*g);
     return lerp(lerp(graine(p),graine(p+float2(1,0)),g.x),
                 lerp(graine(p+float2(0,1)),graine(p+1),g.x),g.y);
   }
   float contact(float2 p,float3 q){
     float2 d=(p-q.xz)*float2(1.18,.91);
     return (1-smoothstep(.002,.051,dot(d,d)))*(1-smoothstep(.025,.21,q.y));
   }
   float sousObjets(float2 p){
     float2 riv=float2(abs(p.x),p.y);
     float baril=length(p-float2(-4.32,1.61))-.283;
     baril=min(baril,length(p-float2(-4.32,3.63))-.225);
     baril=min(baril,length(p-float2(4.23,-1.18))-.28);
     baril=min(baril,length(p-float2(4.33,4.29))-.214);
     baril=min(baril,length(p-float2(-4.49,-1.47))-.211);
     baril=min(baril,length(p-float2(-4.32,-2.16))-.129);
     baril=min(baril,length(p-float2(-4.80,-1.84))-.29);
     baril=min(baril,length(p-float2(-4.79,.37))-.39);
     baril=min(baril,length(p-float2(4.264,-2.89))-.216);
     baril=min(baril,length(p-float2(-4.4,5.812))-.155);
     baril=min(baril,length(p-float2(-4.4,2.945))-.155);
     baril=min(baril,length(max(0.,abs(p-float2(-4.44,4.79))-float2(.309,.707))));
     baril=min(baril,length(max(0.,abs(p-float2(-5.27,4.35))-float2(.37,1.495))));
     baril=min(baril,length(max(0,abs(p-float2(-5.19,-.71))-float2(.23,1.11))));
     baril=min(baril,length(float2(abs(p.x-1.78)-.57,p.y-5.98))-.085);
     float caisse=length(max(0,abs(p-_CaissePosee.xz)-.326));
     float ombre=1-.56*(1-smoothstep(0,.225,caisse))*_CaissePosee.w;
     ombre*=.51+.49*smoothstep(-.024,.215,baril);
     ombre*=1.-.35*smoothstep(4.238,4.69,p.x);
     ombre*=1.-.237*smoothstep(3.98,4.96,-p.x);
     float2 j=p-_Joueuse.xz;
     ombre*=.69+.31*smoothstep(.003,.26,dot(j,j));
     ombre*=1-.48*max(contact(p,_PiedG.xyz),contact(p,_PiedD.xyz));
     return ombre;
   }
   // Une onde par cellule décalée pour chaque impact de goutte.
   float2 onde(float2 x,float temps){
     float2 cellule=floor(x);
     float a=graine(cellule);
     float phase=frac(temps*(1.37+a*.81)+a*14.);
     float2 d=frac(x)-.5-.28*float2(a-.5,graine(cellule+3.)-.5);
     float r=length(d);
     float couronne=r-phase*.34;
     return d/(.001+r)*sin(couronne*115.)*(1-smoothstep(0,.071,abs(couronne)))*(1-phase);
   }
   float4 frag(VO i):SV_Target {
     float2 p=i.p.xz;
     float3 n=normalize(i.n),oeil=normalize(_WorldSpaceCameraPos-i.p);
     float3 l=normalize(_WorldSpaceLightPos0.xyz);
     float ombre=SHADOW_ATTENUATION(i);
     float d=distance(_WorldSpaceCameraPos,i.p);
     float2 r=float2(.88*p.x+.475*p.y,.88*p.y-.475*p.x);
     float2 deforme=float2(grain(p*2.19),grain(p*1.47+3.1))-.5;
     float tache=grain(r*1.35+deforme*.4);
     float strie=grain(r*float2(3.5,12)+.83*deforme);
     float2 q=r+deforme*.076;
     // Repli sur la seule face supérieure de la pierre dépliée. Jamais de joint peint sur la tranche.
     float2 pli=frac(q*float2(.49,.817))*2.-1.;
     float2 uv=.044+abs(pli)*float2(.758,.552);
     float3 roche=tex2D(_GrainCalcaire,uv).rgb;
     float2 fissure=(tex2D(_FailleCalcaire,uv).xy*2.-1.)*sign(pli);
     float2 pente=float2(.88*fissure.x-.475*fissure.y,.475*fissure.x+.88*fissure.y);
     float grainFin=dot(roche,float3(.29,.57,.14));
     float detail=grain(26.3*q+strie*.49)*.65+grain(81.*p)*.35;
     float proche=1.-smoothstep(6.,18.,d);
     float mineral=(grainFin-.856)*1.14+(.47-strie)*.147+(detail-.5)*.24*proche;
     float ecaille=smoothstep(.72,.93,detail+.39*(strie-.38));
     float creux=1-smoothstep(-.032,.001,i.p.y);
     float bord=smoothstep(.007,.34,1.-n.y);
     float levre=smoothstep(.004,.045,1.-n.y);
     float rive=smoothstep(2.55,4.7,abs(p.x));
     float passage=1.-smoothstep(.16,.61,abs(abs(p.x+deforme.x*.16)-.974));
     float3 ton=i.alb.rgb;
     float2 uvPierre=1.-abs(frac(i.coupe.xy*.5)*2.-1.);
     float3 pigment=tex2D(_Veine,uvPierre).rgb;
     float3 cristal=pigment-float3(.815,.69,.608);
     ton+=cristal*(.696+.229*proche);
     float marbre=smoothstep(.22,.86,.69*tache+.31*strie);
     ton*=lerp(float3(1.095,1.047,.977),float3(.855,.884,.996),marbre);
     ton*=1.+mineral*.72-.148*ecaille+.024*passage;
     // Traces du ciseau sur les lèvres, salissures en nappes vers le joint.
     float bordDalle=1.-smoothstep(.009,.175,i.coupe.z+.097*(strie-.5)+.036*(detail-.5));
     float pigmentSec=floor((.53*tache+.37*strie+.25*detail)*8.)*.125-.50;
     ton+=float3(.238,.183,.145)*pigmentSec;
     ton+=float3(.119,.083,.031)*bordDalle*step(.50,detail)*(1.-creux);
     // Les lèvres cassées restent claires, l'humidité assombrit le pied de la pierre.
     ton+=float3(.158,.13,.091)*levre*(1.-creux)*(.45+.84*detail);
     ton+=float3(.082,.073,.055)*smoothstep(.78,.89,grain(q*54.)+.15*(strie-.4))*proche;
     float mousse=grain(p*4.91+deforme*.51)*.51+detail*.33+strie*.16;
     float plaque=grain(p*1.91+deforme*.41);
     float colonie=smoothstep(.345,.764,plaque+.14*(detail-.5));
     float vert=smoothstep(.605,.781,mousse+.081*rive+.195*creux+.076*levre+.087*bordDalle+.416*(plaque-.49));
     float3 pousse=lerp(float3(.175,.205,.058),float3(.609,.681,.193),smoothstep(.18,.89,detail+.09*strie));
     ton=lerp(ton,pousse,saturate(vert*(.091+.34*levre+.448*creux+.48*bordDalle+.07*rive+.123*colonie)));
     ton*=1.+.078*(tache-.44)+.063*(detail-.5)-.115*creux;
     ton+=float3(.039,.012,-.009)*(.42+.58*marbre)*(1.-_Pluie);
     float ao=(1.-.264*creux-.081*bordDalle+.022*bord)*sousObjets(p)*i.alb.w;
     float profondeur=saturate((.011-i.p.y)*21.);
     float humidite=saturate(grain(p*.945+deforme*.52)*.78+.26*tache+.46*profondeur-.13*passage);
     float flaque=smoothstep(.48,.74,humidite)*smoothstep(.43,.98,_Pluie)*smoothstep(.51,.93,n.y);
     float mouille=saturate(_Pluie*(.69+.5*humidite)+.15*creux+.05*rive);
     float3 relief=normalize(n+float3(pente.x,0,pente.y)*.73);
     float2 choc=0;
     if(_Pluie>.04)choc=onde(p*3.6,_Temps)*_Pluie;
     n=normalize(lerp(relief,float3(0,1,0),flaque*.87)+float3(choc.x,0,choc.y)*.082*flaque);
     float incidence=saturate(dot(n,l));
     float3 direct=lerp(float3(1.,.863,.638),float3(1.,.455,.188),_Soir);
     float3 ciel=lerp(float3(.445,.531,.764),float3(.52,.59,.684),_Pluie);
     float3 diffusion=lerp(ciel*.61,ciel,saturate(.47+.53*n.y));
     float3 illum=diffusion+direct*(.862*incidence+.043)*ombre*(1.-.88*_Pluie);
     ton=poser(ton,empreinte(p*1.126,r),0.,1.,.761*(1.-smoothstep(10.,25.,d)));
     float3 couleur=ton*illum*float3(1.008,.932,.921);
     couleur*=lerp(float3(1,1,1),float3(.694,.765,.848),mouille);
     couleur*=lerp(float3(1,1,1),float3(1.13,.91,.84),_Soir);
     float fres=pow(1.-saturate(dot(oeil,n)),4.);
     float luisant=pow(saturate(dot(normalize(oeil+l),n)),lerp(22.,88.,mouille));
     couleur+=direct*ombre*luisant*(.047+.033*passage+.42*mouille);
     couleur+=float3(.82,.885,1.)*fres*(.016+.086*mouille);
     if(_Verre>.5){
       float2 coord=i.screen.xy/i.screen.w+(.039*n.xz+.022*choc)*proche;
       float3 reflet=tex2D(_Reflet,saturate(coord*float2(1.,_EchelleReflet))).rgb;
       float intensite=(.23+.47*fres)*flaque+(.036+.25*fres)*_Pluie;
       couleur=lerp(couleur,reflet,intensite*(1-.43*creux));
     }
     couleur*=ao;
     couleur*=lerp(float3(1.042,1.064,.986),float3(1.,1.,1.),max(_Soir,_Pluie));
     float brouillard=saturate((d-3)*(.007+_Pluie*.013));
     float3 brume=lerp(float3(.61,.76,.97),float3(1,.71,.51),_Soir);
     return float4(lerp(couleur,brume,brouillard),1);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
