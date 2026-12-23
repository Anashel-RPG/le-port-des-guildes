Shader "Port/Habit" {
 Properties {
    _Regard ("Iris, paupières et sourire", Vector)=(0,0,0,0)
    _Teinte ("Garance",Color)=(.694,.14,.216,1)
    _FinitionGarde ("Patine du métal",Vector)=(1,1,1,1)
    _PierreFine ("Gemme",Color)=(.071,.788,.792,1)
    [NoScaleOffset] _Sceaux ("Emblèmes du port", 2D)="black" {}
    [NoScaleOffset] _PatineAcier ("Acier brossé", 2D)="gray" {}
    _Dessin ("Sceau", Float)=3
    _Ramasse ("Nuque relevée",Float)=0
    _Racine ("Racine", Vector)=(0,0,0,0)
    _Meche ("Mèche", Vector)=(0,0,0,0)
    _RefletCheveu ("Pointes", Vector)=(0,0,0,0)
    _ReliefLocal ("Occlusion du costume", Range(0,1))=1
 }
 SubShader {
  Tags {"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
   float4 _Regard;
   float _Ramasse;
   float3 _CentreTete;
   float4 _AnglePortrait; // Face, trois quarts, profil et côté signé.
   float3 dessinerMachoire(float3 p){
       float face=_AnglePortrait.x, biais=_AnglePortrait.y, profil=_AnglePortrait.z;
       float x=abs(p.x), y=-p.y;
       float bas=smoothstep(.064,.119,y);
       float front=smoothstep(.037,.099,p.z);
       float menton=smoothstep(.103,.141,y)*front;
       float arriere=(1.-smoothstep(.033,.11,p.z))*bas;
       float angle=smoothstep(.042,.094,x)*smoothstep(.065,.103,y);
       float proche=smoothstep(-.018,.042,p.x*_AnglePortrait.w);
       // Le contour file de l’oreille au menton et reste continu de face.
       float crete=smoothstep(.074,.109,y)*(1.-smoothstep(.11,.144,y));
       p.y-=.004*angle*proche*biais+.002*crete*(biais+profil);
       p.x*=1.+face*(-.024*bas+.035*menton)-.033*angle*biais;
       p.x-=.0056*menton*biais*_AnglePortrait.w;
       p.z+=-.002*menton*biais+.001*profil*menton+.008*arriere*biais;
       return p;
   }
   // Même déformation pour l'image et l'ombre. Les coordonnées sont celles
   // de la tête ou de la cornée, indépendamment de la pose du corps.
   float3 animerVisage(float3 p,float mat,float2 pliFerme){
       if(mat>=41. && mat<=44.)p.yz+=pliFerme*_Regard.z;
       if(mat==45. || mat==50.){
           p=dessinerMachoire(p);
           float2 coin=float2((abs(p.x)-.048)/.03,(p.y+.085)/.024);
           float2 joue=float2((abs(p.x)-.071)/.032,(p.y+.049)/.028);
           float pli=exp(-dot(coin,coin))*smoothstep(.068,.118,p.z)*_Regard.w;
           float cote=lerp(.48,1.,smoothstep(-.021,.021,p.x));
           p.xy+=float2(tanh(88.*p.x)*.00237,.00405)*pli*cote;
           p.yz+=float2(.00217,.00116)*cote*exp(-dot(joue,joue))*_Regard.w*smoothstep(.04,.1,p.z);
       }
       if(mat==8.&&_Ramasse>.5){
           float releve=smoothstep(.058,.15,-p.z)*(1.-smoothstep(.013,.143,p.y));
           p.xz*=1.-.064*releve;
           p.y+=.028*releve;
       }
       if(mat==48.){
           float lever=(_Regard.w-.4)*(.91+.66*sign(p.x))-.36*_Regard.z;
           p.y+=.00348*lever;
           p.z+=.0008*lever;
       }
       return p;
   }
  ENDCG
  Pass {
   Tags {"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fwdbase
   #pragma target 3.0
   #include "UnityCG.cginc"
   #include "Lighting.cginc"
   #include "AutoLight.cginc"
   #include "../Gouache.cginc"
   #include "../Tissage.cginc"
   sampler2D _Sceaux, _PatineAcier;
   float _Dessin;
   float4 _Racine, _Meche, _RefletCheveu;
   float4 _Teinte, _FinitionGarde, _PierreFine;
   float _Pluie, _Soir, _ReliefLocal;
   struct InPort {
       float4 vertex:POSITION;
       float3 normal:NORMAL;
       float4 color:COLOR;
       float2 uv:TEXCOORD0;
       float2 boucle:TEXCOORD1;
       float4 patron:TEXCOORD2;
   };
   struct Vue {
       float4 pos:SV_POSITION;
       float3 monde:TEXCOORD0;
       float3 n:TEXCOORD1;
       float4 tissu:TEXCOORD2;
       float3 local:TEXCOORD3;
       float3 base:COLOR0;
       SHADOW_COORDS(4)
       float4 patron:TEXCOORD5;
   };
   Vue vert(InPort v){
       Vue o;
       v.vertex.xyz=animerVisage(v.vertex.xyz,v.uv.x,v.boucle);
       o.pos=UnityObjectToClipPos(v.vertex);
       o.monde=mul(unity_ObjectToWorld,v.vertex).xyz;
       o.n=UnityObjectToWorldNormal(v.normal);
       o.tissu=float4(v.uv,v.boucle);
       o.local=v.vertex.xyz;
       o.base=v.color.rgb;
       o.patron=v.patron;
       TRANSFER_SHADOW(o)
       return o;
   }
   // Deux rangs de maillons en quinconce. L'arc du haut passe dans le rang précédent.
   float2 anneau(float2 p,float torsion,float aa){
       p.y=1.22*p.y+torsion*.19*p.x;
       float arc=length(p)-.437;
       float fil=1.-smoothstep(.057-aa,.092+aa,abs(arc));
       float refletFil=saturate(.52+.70*p.y-.46*p.x+arc*3.6);
       return float2(fil,refletFil*refletFil);
   }
   // Une seule surface par cornée. L'iris reste derrière la paupière,
   // y compris quand l'ouverture ne mesure plus que quelques pixels.
   float3 regard(float3 local,float cote,float jour,float soleil){
       float2 q=local.xy*1000.;
       float t=q.x*cote/33.35;
       float bord=saturate(1.-t*t);
       float haut=3.98*t+.15+.65*cote*bord+lerp(14.13*pow(bord,.651)*(1.-.19*t-.12*t*t),-4.87*bord,_Regard.z);
       float ombre=smoothstep(0.,8.8,haut-q.y);
       // À trois quarts la perspective comprime l’œil éloigné. Recentrer
       // l’iris de cet œil de quelques millimètres, en douceur, avant le profil.
       float3 versCamera=normalize(mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1.)).xyz);
       float loin=smoothstep(.21,.68,-cote*versCamera.x);
       float2 centreIris=float2(-cote*(1.19+5.8*loin+2.3*_AnglePortrait.y),2.07+.65*cote)+_Regard.xy;
       centreIris.x-=1.67*_AnglePortrait.w*_AnglePortrait.y;
       float2 p=(q-centreIris)/float2(13.1+1.28*loin,14.2);
       float r=length(p);
       float aa=clamp(fwidth(r)*.65,.024,.122);
       float bas=saturate(.47-p.y*.69);
       float iris=1.-smoothstep(1.-aa,1.+aa,r);
       float pupille=1.-smoothstep(.438-aa,.438+aa,r);
       float limbe=1.-smoothstep(.79,.98,r);
       float angle=atan2(p.y,p.x+.00001);
       float stries=.044*sin(angle*33.+r*6.)+.06*sin(angle*17.-r*4.);
       // Iris vert mousse, ombre du cil et deux reflets qui suivent le regard.
       float centre=smoothstep(.39,.59,r)*(1.-smoothstep(.61,.83,r));
       float eclairage=saturate(.19+bas*.93+stries*saturate(1.-aa*6.));
       float3 vert=lerp(float3(.179,.222,.095),float3(.632,.694,.368),eclairage);
       vert+=float3(.123,.075,.012)*centre;
       vert=lerp(float3(.119,.148,.066),vert,limbe);
       vert=lerp(vert,float3(.068,.05,.039),pupille);
       float3 blanc=lerp(float3(.867,.64,.52),float3(.991,.92,.807),smoothstep(.01,.49,bord));
       float3 c=lerp(blanc,vert,iris)*lerp(float3(.677,.543,.512),float3(1.,.992,1.),ombre);
       float fenetre=1.-smoothstep(.071-aa*.4,.127+aa*.4,length(p-float2(.225,.248)));
       float etincelle=1.-smoothstep(.039-aa*.48,.072+aa*.48,length(p-float2(-.46,-.32)));
       float reflet=pow(saturate(1.-length((p-float2(.07,.49))*float2(.85,1.9))),2.3);
       c+=iris*(float3(.113,.16,.118)*reflet+float3(.118,.125,.039)*pow(bas,5.)*limbe);
       c*=.945+.051*soleil;
       c+=float3(1.,.962,.847)*(fenetre+.79*etincelle)*(.78+.37*jour);
       return c;
   }
   float4 frag(Vue i):SV_Target {
       float3 N=normalize(i.n+float3(0,.00001,0));
       float3 vue=_WorldSpaceCameraPos-i.monde;
       float d=length(vue);
       float3 V=vue/max(.01,d);
       float3 L=normalize(_WorldSpaceLightPos0.xyz);
       float3 H=normalize(V+L);
       float soleil=SHADOW_ATTENUATION(i)*(1.-.83*_Pluie);
       float3 chaud=lerp(float3(1,.875,.711),float3(1,.586,.328),_Soir);
       float3 at=i.local;
       float source=round(i.tissu.x);
       float peau=source==7 || source==43 || source==50 || source==51 || source==45 || source==47,crin=source==8,cuir=source==5,orfevre=source==3;
       float etoffe=source==4||source==11;
       float fard=source==0||source==44||source==48;
       float3 col=i.base;
       if(source==11)col*=_Teinte.rgb;
       // Les coups de pinceau suivent les pièces et non le déplacement sur le quai.
       float2 uv=float2(at.x+.65*at.z,at.y-.37*at.z);
       float2 cheveu=i.tissu.zw;
       float groupe=crin?floor(cheveu.y*.5):0.;
       cheveu.y-=2.*groupe;
       float4 m=empreinte(uv*3.94,uv*float2(3.9,2.63));
       float finesse=1.-smoothstep(4.,9.,d);
       float patine=finesse*(1.-_Temoin);
       float grain=1.;
       if(cuir){
           float ton=lumiereMatiere(basane(uv*1.48));
           grain=clamp(1.+1.09*(ton-.295),.71,1.35);
           col*=float3(1.091,1.049,1.016);
       }
       if(orfevre){
           float laque=lumiereMatiere(laiton(uv*1.47));
           grain=clamp(1.+.78*(laque-.478)+.12*m.x,.8,1.22);
       }
       if(etoffe){
           float linFin=lumiereMatiere(lin(uv*2.1));
           float tissage=sin(uv.x*693.+sin(uv.y*87.))*sin(uv.y*849.);
           grain=.994+clamp(.7*(linFin-.74),-.13,.13)+.052*tissage*saturate(2.2-d);
       }
       col*=lerp(1.,grain,patine);
       col=poser(col,m,cuir,0,patine*min(1.,.89*cuir+.38*orfevre+.53*etoffe+.051*peau));
       // Éclat peint le long de chaque mèche. Réduire les filaments trop fins à distance.
       float sillon=cheveu.x*67.+2.45*sin(cheveu.y*8.1+cheveu.x*2.3)+2.3*m.x;
       float filFin=1.-saturate(.14*fwidth(sillon));
       float largeur=fwidth(sillon);
       float fibre=.072*cos(sillon)*filFin+.048*sin(sillon*2.18)*saturate(1.-.59*largeur);
       fibre+=.055*sin(cheveu.x*18.+3.2*sin(cheveu.y*3.45)+.7*m.y);
       float bande=pow(saturate(1.-abs(cheveu.y-.412+.037*cheveu.x)*6.4),2.);
       col*=1.+crin*patine*(fibre+.053*bande+.22*m.x);
       float cosL=dot(N,L);
       float cosV=saturate(dot(N,V));
       float eclat=saturate(dot(N,H));
       float intensite=saturate((cosL+.165)/1.12);
       float modele=lerp(intensite,.66*intensite+.34*smoothstep(-.025,.19,cosL),.52);
       float3 ciel=lerp(float3(.409,.322,.376),float3(.672,.735,.873),saturate(.5+.5*N.y));
       float3 clair=ciel+chaud*.68*soleil*modele;
       // La lumière renvoyée par les pavés garde les carnations chaudes à contre-jour.
       float3 retour=normalize(.72*V+float3(.35,.43,.16));
       float rebond=saturate(.36+.64*dot(N,retour));
       float3 chair=float3(.463,.334,.379)+float3(.319,.333,.375)*rebond+
            chaud*.456*soleil*saturate((cosL+.44)/1.39);
       float3 lumiere=lerp(clair,chair,peau);
       lumiere+=fard*.18*rebond;
       // Deux seuils très doux découpent les aplats. Les touches changent
       // de valeur avec la lumière, mais restent attachées au vêtement.
       float valeur=cosL+.058*m.x;
       float plan=.19+.46*smoothstep(-.13,.069,valeur)+.35*smoothstep(.46,.66,valeur);
       float3 c=col*lumiere;
       c*=1.+(plan-modele)*patine*(.131*etoffe+.108*cuir+.118*orfevre);
       c+=peau*float3(.059,.019,.012)*(1.-modele)*rebond;
       float lisere=pow(1.-cosV,2.65);
       float spec=pow(eclat,orfevre?32.:44.);
       float brillance=.038+.664*orfevre+.124*cuir+.025*peau;
       c+=chaud*soleil*spec*brillance;
       if(orfevre){
           float reflet=pow(saturate(dot(N,normalize(V+float3(-.39,.69,-.3)))),17.);
           c+=float3(.19,.118,.044)*reflet+float3(.26,.16,.061)*pow(saturate(N.y),4.);
       }
       if(crin){
           float soie=pow(eclat,10.)*soleil+.4*bande*patine*rebond;
           c+=float3(.186,.081,.022)*soie*(.78+fibre);
           c+=float3(.023,.015,.023)*rebond;
       }
       c+=lisere*(.051+.22*orfevre+.08*crin+.032*peau)*
          lerp(float3(.68,.697,.85),chaud,saturate(cosL+.67));
       // Le soleil fait ressortir les boucles, le liseré de cuivre et la joue
       // tournée vers le ciel. La bande suit les mèches jusqu’à leur pointe.
       float3 oeil=mul((float3x3)UNITY_MATRIX_V,N);
       float contre=saturate(dot(oeil,float3(-.762,.633,.105)));
       float biais=pow(contre,5.);
       float refletHaut=pow(saturate(dot(oeil,float3(-.404,.657,.635))),13.);
       float jour=(1.-_Pluie*.86)*(.48+.52*soleil)*patine;
       // La grande forme prime sur chaque petit relief. Les cassures suivent le
       // volume et la direction du jour. Le grain est ancré dans chaque pièce.
       float pinceau=.131*m.x+.062*m.y+.072*(m.z-.33);
       float coteLum=dot(oeil,float3(.68,.55,.34))+.23*(cosL-.08)+pinceau;
       float rayonJour=(1.-.62*_Pluie)*(.81+.19*soleil);
       float rehaut=smoothstep(.6,.66,coteLum)*rayonJour;
       float papier=clamp(m.x*.19+.083*m.y,-.062,.062);
       if(crin){
           // Les mèches d'une même zone partagent l'éclairage de la masse.
           // Donne aux boucles animées le même repère que la coiffure fixe.
           float3 haut=normalize(lerp(float3(0,1,0),N,.21));
           float3 crane=normalize(i.monde-_CentreTete+.009*haut);
           float3 masse=mul((float3x3)UNITY_MATRIX_V,crane);
           float detache=step(1.5,groupe);
           float fin=step(.55,groupe);
           float travers=cheveu.x+.038*sin(13.*cheveu.y+7.*cheveu.x);
           float s=travers*17.+.85*sin(6.7*cheveu.y)+m.y;
           float w=clamp(fwidth(s),.001,2.);
           float sec=(1.-smoothstep(.46,1.68,w))*sin(s)*(.14+.31*sin(7.*cheveu.y));
           float brosse=.145*m.x+.107*m.y+.063*sec;
           // La trace de la brosse suit la torsion de la mèche. Les stries
           // s’effacent dès qu’elles occupent moins d’un pixel.
           float geste=cheveu.x+.077*sin(6.2*cheveu.y+2.34*cheveu.x)+.011*m.y;
           float nettete=1.-smoothstep(.028,.108,fwidth(geste));
           float traces=sin(geste*35.+.59*m.x)+.45*sin(geste*61.+2.7*cheveu.y);
           float pince=traces*nettete*(.48+.5*sin(10.*cheveu.y+5.2*geste));
           float incidence=dot(masse,float3(.31,.224,.081))+.189*oeil.y+.14*oeil.x+
                            .131*cosL+.146*soleil+brosse+.051*fin;
           float soleilMeche=smoothstep(.36,.434,incidence);
           float baseRousse=smoothstep(.031,.104,incidence+.046*travers);
           float3 teinte=lerp(float3(.266,.083,.043),float3(.539,.16,.071),baseRousse);
           teinte=lerp(teinte,float3(.841,.291,.114),soleilMeche*.673);
           float contour=abs(cheveu.x);
           float raie=smoothstep(.023,.19,cheveu.y)*(1.-smoothstep(.61,.93,cheveu.y));
           float ruban=.48+.52*sin(4.85*cheveu.x+6.41*cheveu.y+.78*sec);
           float planCrin=smoothstep(.16,.3,ruban+.17*sec+.55*m.x);
           teinte*=.859+.16*col.r+.41*fibre+.29*sec+.26*papier+.073*planCrin-.036*contour*contour;
           teinte+=float3(.141,.074,.029)*raie*ruban*soleilMeche;
           teinte*=1.+pince*float3(.153,.211,.209);
           teinte+=float3(.139,.074,.023)*saturate(pince-.39)*raie;
           teinte*=1.-.108*contour*contour*(1.-.74*fin);
           float meche=cheveu.x-.105*sin(5.8*cheveu.y+2.1*cheveu.x)-.19*sec;
           float eclatCuivre=smoothstep(.31,.68,masse.x+.49*masse.y+.52*masse.z+.29*oeil.y);
           // Des touches effilées croisent la largeur. Le reflet ne suit jamais
           // la mèche de la racine à la pointe comme une lisière en plastique.
           float croissant=cheveu.y-.346+.075*meche+.055*meche*meche+.029*sec;
           float refletCourt=1.-smoothstep(.015,.087,abs(croissant));
           float refletFin=1.-smoothstep(.012,.026,abs(croissant+.085));
           float surface=saturate(.71+.168*sin(17.*meche)+.262*sin(39.*meche)*saturate(1.-w));
           float tache=smoothstep(-.46,.2,meche+.35*sec)*(1.-smoothstep(.75,1.,meche));
           teinte+=float3(.312,.198,.085)*eclatCuivre*surface*tache*rayonJour*(refletCourt+.64*refletFin);
           float refletMeche=smoothstep(.41,.49,incidence+.181*travers+.038*sec)*smoothstep(.16,.81,cheveu.y);
           float flash=1.-smoothstep(.08,.20,abs(cheveu.y-.45-.078*travers-.063*sin(s*.37)));
           float arete=smoothstep(.61,.78,.48*masse.x+.44*masse.y+.48*oeil.x+.41*oeil.y+.084*sec);
           teinte+=float3(.244,.139,.049)*(refletMeche*(.22+detache*.39)+arete*(.71+detache*.66)+flash*soleilMeche*.32)*rayonJour;
           float cuivre=detache*smoothstep(.57,.98,cheveu.y)*smoothstep(.27,.73,.42*masse.y+.55*masse.x+.24+.26*oeil.y);
           teinte+=float3(.314,.202,.091)*cuivre*rayonJour;
           teinte+=float3(.267,.139,.069)*smoothstep(.79,1.12,masse.x+.21*masse.y+.3*oeil.y)*rayonJour;
           float secFin=(1.-smoothstep(.25,1.6,w))*smoothstep(.68,.935,sin(s*1.83+4.3*cheveu.y));
           float contreJour=smoothstep(.66,.96,masse.x+.43*masse.y);
           float eclaire=smoothstep(.355,.939,masse.x+.237*masse.y+.318*oeil.y);
           teinte+=float3(.403,.236,.099)*rayonJour*contreJour*(.22+.39*secFin+.41*fin)*(.63+.37*ruban);
           float bordClair=pow(saturate(1.-cosV),1.6);
           teinte+=float3(.492,.293,.163)*eclaire*rayonJour*(bordClair*.42+detache*.32+.5*secFin*planCrin);
           teinte+=float3(.163,.092,.049)*rayonJour*smoothstep(.39,.96,masse.x-.25*masse.y+.056*m.x);
           c=lerp(c,teinte,.94*patine);
           if(_Racine.a>.5){
               // Conserver le détail des stries, la contre-lumière et les ombres d'une boucle à l'autre.
               float valeur=dot(c,float3(.471,.431,.098));
               float3 nuance=lerp(_Racine.rgb,_Meche.rgb,saturate((valeur-.131)*2.99));
               nuance=lerp(nuance,_RefletCheveu.rgb,saturate((valeur-.465)*2.16));
               c=nuance*clamp(.36+valeur*4.5,.4,1.)*(1.+.29*max(0.,valeur-.73));
           }
       }
       if(peau){
           // Une demi-teinte chaude unit le cou, les bras et le visage.
           float renvoi=smoothstep(-.26,.14,oeil.x+.38*oeil.y);
           float3 peint=col*lerp(float3(.862,.747,.703),float3(1.068,1.02,.919),
                                saturate(.43*renvoi+.44*plan+.24*rebond));
           c=lerp(c,peint,.29*patine);
           c+=float3(.264,.138,.053)*jour*(biais+refletHaut*.315);
           c+=float3(.063,.033,.012)*max(0.,oeil.y)*jour;
       }
       if(orfevre){
           float micro=smoothstep(.14,.42,abs(m.x+.21*m.y));
           c*=.923+.089*micro;
           c+=float3(.52,.367,.165)*jour*pow(saturate(contre+.111*m.x),9.);
       }
       c+=(etoffe+cuir)*float3(.137,.084,.04)*jour*(biais+.19*refletHaut);
       // Utiliser le repère de la peau, sans décalage de la teinte à l'animation.
       float couverture=min(12.,.55*fwidth(i.tissu.w));
       if(source==45){
           float3 p=at*1000.;
           float2 joue=(float2(abs(p.x),p.y)-float2(75.,-33.))/float2(39.,27.);
           float chaleur=exp(-dot(joue,joue))*smoothstep(.04,.09,at.z);
           // Reflet du quai sous la joue et demi-teinte chaude côté ombre.
           float aile=smoothstep(.04,.098,at.z)*(1.-smoothstep(.104,.14,abs(at.x)));
           float2 nez=float2((p.x+3.)/11.,(p.y+42.)/5.);
           float pointe=exp(-dot(nez,nez))*aile;
           float lumierePeau=saturate(.45+.41*oeil.y-.37*oeil.x);
           c*=lerp(float3(.928,.873,.887),float3(1.19,1.19,1.11),lumierePeau);
           c+=float3(.053,.023,.008)*aile*(1.-smoothstep(-.125,-.085,at.y))*rebond;
           float2 bouche=float2(p.x/37.,(p.y+68.)/12.);
           c+=float3(.077,.039,.025)*exp(-dot(bouche,bouche))*aile;
           float2 bout=float2(p.x/21.,(p.y+39.)/18.);
           c*=1.-float3(.155,.178,.148)*exp(-dot(bout,bout))*aile;
           c+=float3(.117,.073,.029)*smoothstep(.42,.79,-oeil.x)*aile*jour;
           c*=1.+(.039*m.x+.021*m.y)*patine;
           float2 centreBouche=float2(p.x/69.,(p.y+69.)/38.);
           float2 centreNez=float2(p.x/25.,(p.y+54.)/12.);
           float diffusion=exp(-dot(centreBouche,centreBouche))*aile;
           float narine=exp(-dot(centreNez,centreNez))*aile;
           float2 ailes=float2((abs(p.x)-15.6)/10.8,(p.y+51.)/7.8);
           float accent=exp(-dot(ailes,ailes))*aile;
           c+=accent*float3(.096,.045,.028)*saturate(.64+.82*oeil.y);
           c*=1.-narine*float3(.104,.151,.118)*saturate(.58-.69*oeil.y);
           c+=float3(.098,.044,.028)*(diffusion+.06*narine)*(1.-saturate(.86*oeil.y));
           c=lerp(c,col*float3(.947,.825,.81),.234*aile);
           float2 joueBasse=float2((abs(p.x)-87.)/44.,(p.y+75.)/46.);
           float coteClair=exp(-dot(joueBasse,joueBasse))*smoothstep(.031,.09,at.z);
           c+=float3(.173,.094,.033)*coteClair*saturate(.315-.924*oeil.x)*(.66+.67*jour);
           c+=float3(.039,.028,.009)*smoothstep(.022,.098,at.z)*(.4+.6*jour);
           c+=float3(.138,.097,.062)*pow(saturate(dot(oeil,float3(.73,.489,.477))),7.)
              *exp(-dot(bout,bout));
           c+=float3(.083,.033,.012)*chaleur*(.77+.23*soleil);
           float2 feu=float2(p.x/94.,(p.y+38.)/21.);
           c*=1.-float3(.007,.075,.058)*exp(-dot(feu,feu))*aile;
           c+=float3(.078,.054,.041)*pointe*(.58+.56*jour);
           c+=float3(.064,.034,.012)*chaleur*refletHaut;
           c+=jour*float3(.262,.154,.06)*pow(saturate(contre+.065),7.);
           // Retour du ciel et lumière rase sur la joue. Pas de ligne de maquillage.
           float bordDroit=smoothstep(.58,.82,oeil.x+.24*oeil.y+.048*m.y);
           float3 refletPeau=float3(.998,.764,.568)*(.96+.04*rebond);
           c=lerp(c,refletPeau,.174*aile);
           c+=float3(.168,.145,.102)*bordDroit*jour*(.337+.79*aile);
           c+=float3(.046,.038,.014)*(1.-smoothstep(.11,.155,abs(at.x)))*jour;
           // Le visage a de grands plans de couleur. Une bande de roux
           // relie les pommettes au nez et reste en place sous le sourire.
           float3 teint=col*float3(1.01,1.017,.977);
           float g=clamp(.021+.54*fwidth(coteLum),.022,.097);
           // La joue demeure claire jusqu'à sa limite anatomique même si la
           // caméra tourne. L'ombre principale se loge sous la mâchoire.
           float joueAvant=smoothstep(.021,.117,at.z);
           float limite=-.28-.12*joueAvant;
           float soleilDoux=smoothstep(limite-g-.096,limite+g+.082,coteLum+.18*joueAvant);
           float3 creux=teint*float3(.854,.743,.732);
           float3 aplat=lerp(creux,teint,soleilDoux);
           aplat+=rehaut*float3(.066,.072,.058)*smoothstep(.01,.17,oeil.x);
           float bandeRousse=exp(-pow(abs((p.y+38.-.086*abs(p.x)+3.1*m.x)/25.6),2.))
                              *smoothstep(.052,.123,at.z);
           aplat*=1.-float3(.024,.174,.143)*bandeRousse;
           aplat+=float3(.025,.012,.008)*bandeRousse+papier*float3(.375,.281,.218);
           float dessous=smoothstep(.142,.208,-oeil.y+.29*oeil.x+.54*pinceau);
           float narines=exp(-dot(ailes,ailes)*.49)+.97*narine;
           aplat*=1.-saturate(narines)*dessous*float3(.126,.252,.196)*aile;
           float2 joueClaire=(float2(abs(p.x),p.y)-float2(54.,-86.))/float2(85.,53.);
           aplat+=float3(.043,.044,.035)*exp(-dot(joueClaire,joueClaire))*aile;
           // Quelques plans géométriques, dont le reflet ras sur l'arête du nez.
           float2 nezClair=float2((p.x-5.2)/6.3,(p.y+42.1+.23*p.x)/2.26);
           float eclatNez=(1.-smoothstep(.43,1.39,dot(nezClair,nezClair)+pinceau))*aile;
           float lumiereBord=smoothstep(.57,.65,oeil.x+.26*oeil.y+pinceau)
                            *smoothstep(.29,.73,1.-cosV);
           aplat+=float3(.298,.273,.209)*(lumiereBord+.63*eclatNez)*rayonJour;
           float2 aileNez=float2(p.x/23.,(p.y+46.)/15.);
           float boutNez=exp(-dot(aileNez,aileNez))*aile;
           aplat*=1.-float3(.019,.168,.131)*boutNez;
           float trait=smoothstep(.51,.68,oeil.x)*smoothstep(-46.,-31.,p.y)*(1.-smoothstep(-17.,-6.,p.y));
           aplat+=float3(.171,.148,.106)*trait*(1.-smoothstep(7.,13.,abs(p.x)))*aile*rayonJour;
           aplat*=.96+.04*soleil;
           // Plan d'ombre commun à la joue, à l’arrière de la mandibule et au cou.
           // La cassure part du lobe avant de rejoindre le menton, en coordonnées de tête.
           float hauteur=-p.y, profondeur=p.z;
           float angleCou=38.+.51*(hauteur-72.);
           float ligneCou=55.+2.07*(hauteur-111.);
           float sousJoue=smoothstep(-1.1,3.9,max(angleCou,ligneCou)-profondeur+1.57*m.x);
           float masqueCou=smoothstep(51.,67.,hauteur)*(1.-smoothstep(134.,146.,hauteur));
           float cassure=masqueCou*sousJoue*smoothstep(.32,.76,abs(_AnglePortrait.w));
           aplat=lerp(aplat,float3(.765,.419,.265)+.24*papier,.88*cassure);
           // Le soleil découpe la pointe du menton et la tranche de la pommette.
           float rive=smoothstep(.18,.87,oeil.x-.43*oeil.y)*smoothstep(.083,.115,at.z);
           float bris=smoothstep(.46,.65,1.-cosV+.15*m.x);
           aplat+=float3(.287,.247,.18)*rive*bris*rayonJour;
           // Aplats tendres sur la moitié éclairée du visage. La joue reste mate.
           float devant=smoothstep(41.,95.,p.z);
           float peche=exp(-pow(abs((p.y+28.-.09*abs(p.x))/27.),2.));
           float3 chairDouce=float3(.98,.689,.489)+papier*.302;
           float2 creuxOeil=float2((abs(p.x)-57.)/41.,(p.y-6.)/22.);
           float fardOeil=exp(-dot(creuxOeil,creuxOeil));
           chairDouce*=1.-float3(.017,.166,.111)*peche;
           chairDouce*=1.-float3(.15,.218,.24)*fardOeil;
           float noz=smoothstep(138.,164.,p.z)*(1.-smoothstep(15.,36.,abs(p.y+47.)));
           chairDouce*=1.-float3(.053,.361,.236)*noz;
           float clairVisage=1.-smoothstep(.01,.72,cassure);
           aplat=lerp(aplat,chairDouce,.603*devant*clairVisage);
           float reflet=rayonJour*smoothstep(.41,.71,oeil.x+.18*oeil.y)*(1.-smoothstep(.36,.78,cosV));
           aplat+=float3(.327,.303,.207)*reflet*clairVisage*devant;
           // Un croissant doux sous chaque aile, tracé sur la peau elle-même.
           // Sa largeur est atténuée à distance pour éviter le scintillement.
           float an=(abs(p.x)-14.5)/6.26;
           float largeurNez=saturate(1.-an*an);
           float pliNez=p.y+56.78-.17*an-1.27*largeurNez;
           float flou=clamp(fwidth(pliNez)*.46,.41,2.7);
           float gorgeNez=(1.-smoothstep(.22,1.82+flou,abs(pliNez)))*saturate(2.38*largeurNez);
           float dessousNez=1.-smoothstep(1.7,6.,abs(pliNez));
           float bordNez=saturate(1.-abs(an)*.64)*dessousNez;
           aplat=lerp(aplat,float3(.694,.234,.152),.62*bordNez*aile);
           aplat=lerp(aplat,float3(.416,.105,.057),.92*gorgeNez*aile);
           c=lerp(c,aplat,.977*patine);
           // La pigmentation se dissipe dans le teint. Seul le contact est sombre.
           float t=abs(i.tissu.z), h=i.tissu.w;
           float w=saturate(1.-t*t);
           float arc=exp(-pow(abs(t-.265)/.219,2.));
           float haut=w*(8.03+2.4*arc);
           float bas=w*(13.43-1.58*t);
           float ep=1.07+.33*couverture;
           float corps=(1.-smoothstep(haut-ep,haut+ep+1.85,h))*
                       smoothstep(-bas-ep-3.36,-bas+ep+1.,h)*aile*(1.-smoothstep(.71,1.,t));
           float voile=smoothstep(-1.9,.71,h);
           float3 pigment=lerp(float3(.931,.587,.599),float3(.827,.508,.461),voile);
           c*=lerp(float3(1,1,1),pigment,corps);
           float demi=.53+.141*arc+.223*t-.115*exp(-46.*(t-.55)*(t-.55));
           float largeur=sqrt(demi*demi+couverture*couverture);
           float ligne=exp(-h*h/(largeur*largeur))*(demi/largeur)*(1.-smoothstep(.865,1.019,t));
           float coin=exp(-140.*(t-.946)*(t-.946)-.156*h*h);
           c*=1.-aile*float3(.389,.495,.428)*saturate(ligne+.79*coin);
           float retourCiel=exp(-.174*(h+5.39)*(h+5.39)-16.*(i.tissu.z-.085)*(i.tissu.z-.085));
           c+=corps*retourCiel*float3(.16,.134,.072)*(.55+.45*jour);
           float pointeSourire=exp(-289.*(i.tissu.z-.973)*(i.tissu.z-.973)-.326*h*h);
           c*=1.-pointeSourire*aile*float3(.21,.32,.24);
       }
       if(source==44&&col.r>.54)c=lerp(c,float3(.76,.421,.283),.875*patine);
       if(source==43){
           float bas=smoothstep(.004,.011,-at.y);
           c=lerp(c,col*(1.-.031*bas),(.42+.52*bas)*patine);
       }
       if(source==48){
           float trace=sin(at.x*2156.+at.y*1093.);
           c*=1.+.123*trace*patine;
           c+=float3(.018,.008,.004)*max(0.,oeil.y);
           c=lerp(c,c*.39+.57*_Racine.rgb,.77*_Racine.a);
       }
       if(source==51){
           // Repère de l'oreille. La pente de l’hélix vient du maillage.
           float2 q=float2((abs(at.x)-.145)*.67-(at.z-.010)*.7424,at.y+.036)*1000.;
           q=float2(q.x-.428*q.y,q.y+.065*q.x)/1.02782;
           float soleilOreille=smoothstep(.16,.53,oeil.y+.18*oeil.x+.19*cosL+.61*pinceau);
           float3 corail=lerp(float3(.953,.487,.321),float3(1.,.655,.44),soleilOreille);
           // Repli brisé à l’arrière, très fin vers le lobe. La chair claire
           // passe devant le creux du cartilage au raccord de la joue.
           float bord=q.x-29.+.018*(q.y-6.)*(q.y-6.);
           float toit=q.y-26.+.38*abs(q.x-9.)-.12*q.x;
           float ouverture=smoothstep(-10.,-3.,q.y+.18*q.x)*smoothstep(-25.,-10.,q.x+.22*q.y);
           float epaisseur=1.6+6.3*smoothstep(-6.,26.,q.y-.12*q.x);
           float aa=clamp(.47*fwidth(q.y)+.38*fwidth(q.x),.6,3.8);
           float sillon=(1.-smoothstep(epaisseur*.32,epaisseur+aa,abs((.5*(bord+toit+sqrt((bord-toit)*(bord-toit)+59.)))+pinceau*9.)))*ouverture;
           float pli=smoothstep(-14.,-6.,q.x)*(1.-smoothstep(12.,19.,q.x))*
              (1.-smoothstep(.9,3.9+aa,abs(q.y-13.+.22*q.x-.022*q.x*q.x)));
           float2 fond=float2((q.x+8.3-.34*q.y)/14.8,(q.y+5.)/13.1);
           float abri=max(abs(fond.x)*.83+.27*abs(fond.y),abs(fond.y)+.31*abs(fond.x));
           float conque=(1.-smoothstep(.68,1.12,abri+pinceau))*(.79+.21*saturate(-q.x*.1));
           float2 lobe=float2((q.x+23.-.34*q.y)/10.2,(q.y+11.)/9.7);
           float retour=1.-smoothstep(.44,1.13,dot(lobe,lobe));
           float ombre=max(max(.93*sillon,.7*pli),conque*(1.-retour));
           float3 oreille=lerp(corail,float3(.669,.256,.158),ombre);
           oreille+=float3(.087,.067,.046)*(.31*retour+smoothstep(25.,33.,q.y)+.55*smoothstep(13.,27.,-q.y));
           oreille+=.41*papier;
           c=lerp(c,oreille,.978*patine);
       }
       if(source==47){
           // Ombre franche sous la mâchoire, lumière renvoyée par le col.
           float hauteurCou=at.y+.033*smoothstep(.535,.642,at.y);
           float dessous=hauteurCou-.48*abs(at.x)-.082*at.x+.54*(at.z-.057)-.006*_Regard.w+.002*pinceau;
           float sousMenton=smoothstep(.604,.621,dessous)*smoothstep(.564,.589,hauteurCou);
           float3 cou=lerp(float3(.999,.716,.518),float3(.763,.424,.272),sousMenton);
           // Le cou s'élargit sur les clavicules. La lumière est commune aux
           // anneaux voisins, y compris dans le mouvement de respiration.
           float gorgeHaute=smoothstep(.542,.616,hauteurCou);
           float portDuCou=lerp(.65*oeil.x+.05*oeil.y,coteLum,gorgeHaute);
           cou*=lerp(.966,1.009,smoothstep(-.58,-.21,portDuCou));
           float refletCou=smoothstep(.44,.75,portDuCou)*rayonJour;
           cou+=float3(.053,.052,.036)*refletCou+papier*.19;
           float creuxClavicule=exp(-pow(abs((at.y-.534-.173*abs(at.x))/.014),2.));
           cou*=1.-float3(.032,.076,.092)*creuxClavicule*smoothstep(.021,.059,abs(at.x));
           float colSoleil=smoothstep(.64,.827,oeil.x-.06*oeil.y+.037*m.y);
           cou+=float3(.219,.178,.093)*colSoleil*rayonJour*smoothstep(.554,.611,hauteurCou);
           c=lerp(c,cou,.996*patine);
       }
       if(source==41||source==42)c=regard(at,source==41?-1.:1.,jour,soleil);
       // Un coefficient par sommet, uniquement pour les creux de moins de 38 mm.
       float cavite=(1.-saturate(i.tissu.y))*_ReliefLocal*(1.-_Temoin);
       float force=.456-.194*peau-.309*fard-.196*crin;
       if(source==41||source==42)force=.045;
       if(source==45||source==51)force=.119;
       if(source==51||source==43)force=.037;
       if(source==47)force=.019+.053*smoothstep(.576,.617,at.y);
       if(source==50)c=lerp(c,float3(.841,.426,.253),.612*patine);
       if(source==7||etoffe||cuir||orfevre){
           float marche=smoothstep(-.073,-.013,coteLum+.16*cosL);
           float3 tons=lerp(float3(.727,.612,.644),float3(1.04,.978,.938),marche);
           tons+=float3(.238,.195,.126)*rehaut;
           float3 gouache=col*(tons+papier);
           if(orfevre)gouache+=float3(.457,.396,.276)*smoothstep(.492,.539,refletHaut+.42*biais+.16*eclat);
           c=lerp(c,gouache,patine*(.48+.096*etoffe+.093*peau));
       }
       // Reflets découpés dans le métal bleui, l'or et les anneaux des manches.
       if((source>=52.&&source<=54.)||source==56.){
           float3 refletGarde=reflect(-V,N);
           float cielGarde=refletGarde.y+.24*refletGarde.x+.058*m.x;
           float horizonGarde=smoothstep(-.14,.014,cielGarde);
           float bandeGarde=smoothstep(.24,.31,cielGarde)*(1.-smoothstep(.35,.58,cielGarde));
           float soleilGarde=pow(eclat,62.)*soleil;
           float oblique=dot(uv,float2(138.,-96.))+.017*m.y;
           float traceFine=1.-smoothstep(.19,.56,fwidth(oblique));
           float usure=traceFine*smoothstep(.45,.491,abs(frac(oblique)-.5))*saturate(m.x+.18);
           float martelage=1.+.13*m.x+.064*m.y+.021*m.w;
           float3 metal;
           if(source==53.){
               // Le nombre entier d'anneaux ferme la couture. La dérivée du vecteur circulaire
               // reste continue au passage de -pi à +pi, même sur la manche animée.
               float tour=i.patron.w*.15915494;
               float2 maille=float2(atan2(i.patron.x,i.patron.y+.000001)*tour,i.patron.z*.5);
               float empreinte=max(length(fwidth(i.patron.xy))*tour,fwidth(i.patron.z));
               float aa=clamp(.49*empreinte,.012,.21);
               float2 pointA=frac(maille+.5)-.5,pointB=frac(maille)-.5;
               float2 aFil=anneau(pointA,1.,aa),bFil=anneau(pointB,-1.,aa);
               float clairA=aFil.x*(.73+aFil.y*1.28);
               float clairB=bFil.x*(.73+bFil.y*1.28);
               float proche=1.-smoothstep(.22,.62,empreinte);
               float brillance=lerp(clairA+clairB*(1.-aFil.x),clairB+clairA*(1.-bFil.x),step(0.,pointB.y));
               float3 fond=col*(lumiere+.16*rebond)+float3(.036,.045,.064);
               metal=fond*lerp(1.015,.44+.84*brillance,proche)*martelage;
               metal+=float3(.177,.19,.211)*lerp(.08,pow(saturate(brillance-.94),2.),proche)*rayonJour;
           }else if(source==52.||source==56.){
               float3 bleui=col*float3(.86,.9,.875)*(.26+.26*plan+.198*rebond+.34*horizonGarde);
               // Un glacis gris, interrompu par les facettes et les marques du marteau.
               float coupe=dot(oeil,float3(.739,.624,.393))+.052*m.x+.023*m.y;
               float refletLong=smoothstep(.47,.585,coupe)*(1.-smoothstep(.644,.78,coupe));
               float brisure=smoothstep(-.4,.36,m.x+m.z-.22);
               float3 brosse=float3(.92,.94,.97)*(.083*refletLong+.184*bandeGarde)*(.66+.4*brisure);
               float3 cielBleu=float3(.294,.407,.58)*(.16*horizonGarde+.16*bandeGarde+.5*refletHaut);
               float3 pave=chaud*(.058*(1.-horizonGarde)*plan+.081*saturate(-cielGarde));
               float3 acier=(bleui+.71*cielBleu+pave)*_FinitionGarde.rgb;
               float griffure=usure*.161*smoothstep(-.31,.26,m.z);
               metal=(acier+(.12*cielBleu+brosse)*_FinitionGarde.a)*martelage*(.73+.27*rayonJour);
               metal+=float3(.97,.827,.692)*griffure;
               metal+=float3(.875,.925,1.)*(.251*lisere+.18*biais+.22*usure)*rayonJour;
               metal+=chaud*(.49*soleilGarde+.17*pow(eclat,9.)*soleil);
               // Patine Sunburst en coordonnées de la pièce. La lumière reste celle du port.
               float2 forge=uv*float2(2.83,5.03)+float2(.49,.21);
               float3 oxide=tex2D(_PatineAcier,forge).rgb;
               float grain=dot(oxide,float3(.28,.56,.16));
               float poli=smoothstep(.39,.56,grain);
               metal*=1.+clamp((grain-.311)*2.36,-.35,.41);
               metal+=((oxide-grain)-float3(-.044,0.,.052))*.32;
               metal+=poli*chaud*(.065+.18*soleil+.056*refletLong);
               if(source==56.){
                   // Les trois pochoirs sont imprimés sur le galbe. Aucun plan rapporté.
                   float2 p=i.patron.xy;
                   float2 bord=min(p,1.-p);
                   float cache=saturate(52.*min(bord.x,bord.y))*(1.-step(2.5,_Dessin));
                   float2 encrage=clamp(p,.014,.986);
                   encrage.x=(encrage.x+_Dessin)/3.;
                   float empreinte=tex2D(_Sceaux,encrage).r;
                   float decal=cache*saturate((empreinte-.037)*1.15);
                   float3 pigment=lerp(_PierreFine.rgb,float3(.996,.756,.354),
                       .1+.79*smoothstep(.583,.827,p.y)+.68*(1.-smoothstep(.17,.33,p.y)));
                   pigment*=.83+.24*plan+.13*soleil+.09*m.x+1.05*(grain-.31);
                   pigment+=chaud*(.054+.12*bandeGarde+.27*soleilGarde);
                   metal=lerp(metal,pigment+.115*metal,decal*.974);
               }
           }else{
               float eclisse=.68+.18*plan+.24*horizonGarde+.28*bandeGarde;
               metal=col*eclisse*martelage*(.61+.18*rebond+.28*soleil);
               metal+=chaud*(.32*refletHaut+.38*soleilGarde+.23*lisere+.14*usure);
               metal+=float3(.94,.78,.46)*.28*smoothstep(.57,.61,coteLum);
           }
           c=lerp(c,metal,patine);
           force=.648;
       }
       if(source==57.){
           // On regarde à travers la table vers un pavillon plus sombre.
           // Les éclats changent de côté au passage de la caméra devant le serti.
           float2 uvPierre=(at.xy-float2(0.,.476))/float2(.031,.039);
           float3 vueLocale=normalize(mul((float3x3)unity_WorldToObject,V));
           float2 q=uvPierre+.203*vueLocale.xy;
           float2 carat=uvPierre-.35*vueLocale.xy;
           float taille=length(q),bord=length(uvPierre);
           float inc=dot(oeil,float3(-.64,.54,.53));
           float angle=atan2(q.y+.00001,q.x+.00001);
           float pli=cos(6.*angle+.43);
           float coin=smoothstep(.29,.54,taille+.12*pli);
           float faille=smoothstep(.12,.32,cos(9.*angle-1.7*taille))*.23*coin;
           float feu=1.-smoothstep(.07,.68,length((q-float2(-.117,-.449))*float2(.94,1.37)));
           float plagePierre=smoothstep(.055,.21,carat.y-.48*carat.x);
           float reflet=smoothstep(.76,.892,inc)+.29*smoothstep(.50,.6,inc);
           float3 pierre=_PierreFine.rgb;
           float3 ombrePierre=.1*pierre+float3(.014,.032,.093);
           float3 eau=lerp(pierre,float3(.94,1.,.94),.34);
           float lum=.33-.23*q.y+feu*.55+coin*(.055+.14*pli)+faille;
           float3 fond=lerp(ombrePierre,pierre,saturate(lum));
           fond=lerp(fond,eau,.55*feu);
           fond+=plagePierre*(.145*eau+.1*pierre);
           fond*=lerp(.69,1.21,col.r)*(.79+.22*rebond+.15*plan);
           float2 pointClair=q-float2(-.225,.302);
           float aa=min(.19,length(fwidth(pointClair)));
           float vitre=1.-smoothstep(.06,.125+aa*.5,length(pointClair*float2(1.,1.24)));
           vitre+=.56*(1.-smoothstep(.022,.049+aa,length(pointClair-float2(.177,-.09))));
           float2 liseret=abs(pointClair);
           vitre+=.49*exp(-liseret.x*liseret.y*382.-dot(liseret,liseret)*17.);
           c=fond+eau*(.34*reflet+.14*lisere)+float3(.95,1.,1.)*vitre*rayonJour;
           c+=chaud*(.1+.32*soleil)*smoothstep(.91,.98,inc);
           c*=1.-.56*smoothstep(.85,1.,bord);
           force=.31;
       }
       if(source==55.){
           // Reflets brefs sur la table et les facettes du cabochon.
           float3 facette=reflect(-V,N);
           float caustique=smoothstep(.38,.44,dot(facette,float3(.24,-.82,.51))+.053*m.y);
           float rayon=smoothstep(.56,.63,dot(oeil,float3(-.39,.78,.49)));
           float3 couleurPierre=_PierreFine.rgb*col;
           c=couleurPierre*(.42+.57*rebond+.146*modele+.53*caustique+.089*m.x);
           c+=float3(.57,.92,1.)*(.17*lisere+.36*refletHaut+.169*rayon);
           c+=chaud*(.88*pow(eclat,78.)*soleil+.36*biais);
           force=.22;
       }
       c*=1.-float3(.896,1.,.98)*cavite*force*(1.-.31*soleil*modele);
       // Fin trait ocre sur les silhouettes, avec atténuation à distance.
       float encre=(1.-smoothstep(.024,.131,cosV))*patine;
       if(source==47)encre*=smoothstep(.558,.598,at.y);
       c*=1.-encre*float3(.68,.816,.765)*((source==43?.012:.163)*peau+.275*etoffe+.29*cuir+.089*crin+.142*orfevre);
       c=lerp(c,c*float3(.68,.807,.917)+float3(.019,.02,.033),_Pluie);
       c=lerp(c,c*float3(1,.84,.807)+float3(.038,.019,.025),_Soir);
       if(source==9)c=i.base*1.13;
       float brume=saturate((d-3.)*(.007+.011*_Pluie));
       c=lerp(c,lerp(float3(.61,.76,.97),float3(.99,.76,.54),_Soir),1.-pow(1.-brume,1.24));
       return float4(c,1);
   }
   ENDCG
  }
  Pass {
   Tags {"LightMode"="ShadowCaster"} ZWrite On ZTest LEqual
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #pragma multi_compile_shadowcaster
   #include "UnityCG.cginc"
   struct v2f { V2F_SHADOW_CASTER; };
   v2f vert(appdata_full v){
       v.vertex.xyz=animerVisage(v.vertex.xyz,v.texcoord.x,v.texcoord1.xy);
       v2f o; TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
       return o;
   }
   float4 frag(v2f i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}

